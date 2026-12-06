using System;
using System.Linq;
using System.Data;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace SolemateSystem
{
    // =====================================================
    // LOGGED-IN USER
    // =====================================================

    public class SessionUser
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }

        public bool IsAdmin
        {
            get { return Role == "Admin"; }
        }
    }

    // =====================================================
    // DATABASE BACKEND - LINQ TO SQL
    // =====================================================

    public static partial class Database
    {
        private const int HashIterations = 600000;

        // =================================================
        // TEST DATABASE CONNECTION
        // =================================================

        public static bool TestConnection()
        {
            using (SolemateDataContext db =
                new SolemateDataContext())
            {
                db.Connection.Open();
                return true;
            }
        }

        // =================================================
        // PASSWORD SECURITY
        // =================================================

        private static string GenerateSalt()
        {
            byte[] salt = new byte[32];

            using (RandomNumberGenerator rng =
                RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            return Convert.ToBase64String(salt);
        }

        private static string HashPassword(
            string password, string salt)
        {
            byte[] saltBytes =
                Convert.FromBase64String(salt);

            using (Rfc2898DeriveBytes pbkdf2 =
                new Rfc2898DeriveBytes(
                    password,
                    saltBytes,
                    HashIterations,
                    HashAlgorithmName.SHA256))
            {
                return Convert.ToBase64String(
                    pbkdf2.GetBytes(32));
            }
        }

        private static bool VerifyPassword(
            string password,
            string salt,
            string storedHash)
        {
            byte[] actual = Convert.FromBase64String(
                HashPassword(password, salt));

            byte[] expected =
                Convert.FromBase64String(storedHash);

            if (actual.Length != expected.Length)
                return false;

            int difference = 0;

            for (int i = 0; i < actual.Length; i++)
            {
                difference |= actual[i] ^ expected[i];
            }

            return difference == 0;
        }

        // =================================================
        // DATABASE TRANSACTIONS
        // =================================================

        private static void Transaction(
            Action<SolemateDataContext> action)
        {
            using (SolemateDataContext db =
                new SolemateDataContext())
            {
                db.Connection.Open();

                using (var transaction =
                    db.Connection.BeginTransaction(
                        IsolationLevel.Serializable))
                {
                    db.Transaction = transaction;

                    try
                    {
                        action(db);

                        db.SubmitChanges();

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // =================================================
        // ROLE VALIDATION
        // =================================================

        private static void RequireRole(
            SolemateDataContext db,
            SessionUser user,
            params string[] allowedRoles)
        {
            if (user == null)
            {
                throw new Exception(
                    "Please log in first.");
            }

            var employee = db.Employees
                .FirstOrDefault(x =>
                    x.EmployeeId == user.EmployeeId &&
                    x.IsActive);

            if (employee == null ||
                employee.RoleName != user.Role ||
                !allowedRoles.Contains(employee.RoleName))
            {
                throw new Exception("Access denied.");
            }
        }

        // =================================================
        // INITIALIZE DEFAULT DEMO ACCOUNTS
        // =================================================

        public static void InitializeAccounts()
        {
            Transaction(db =>
            {
                // Seed only on a fresh installation.

                if (db.SolemateAccounts.Any())
                    return;

                InsertAccount(
                    db,
                    "System Administrator",
                    "admin",
                    "Admin123!",
                    "Admin");

                InsertAccount(
                    db,
                    "System Staff",
                    "staff",
                    "Staff123!",
                    "Staff");
            });
        }

        // =================================================
        // CREATE ACCOUNT - INTERNAL METHOD
        // =================================================

        private static void InsertAccount(
            SolemateDataContext db,
            string fullName,
            string username,
            string password,
            string role)
        {
            fullName = (fullName ?? "").Trim();

            username = (username ?? "").Trim()
                .ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(fullName) ||
                fullName.Length > 120)
            {
                throw new Exception(
                    "Enter a valid full name.");
            }

            if (string.IsNullOrWhiteSpace(username) ||
                username.Length > 50)
            {
                throw new Exception(
                    "Enter a valid username.");
            }

            if (string.IsNullOrWhiteSpace(password) ||
                password.Length < 8)
            {
                throw new Exception(
                    "Password must have at least 8 characters.");
            }

            if (role != "Admin" &&
                role != "Staff")
            {
                throw new Exception("Invalid role.");
            }

            if (db.SolemateAccounts.Any(
                x => x.Username == username))
            {
                throw new Exception(
                    "Username already exists.");
            }

            Employee employee = new Employee
            {
                FullName = fullName,
                RoleName = role,
                IsActive = true
            };

            db.Employees.InsertOnSubmit(employee);

            db.SubmitChanges();

            string salt = GenerateSalt();

            SolemateAccount account =
                new SolemateAccount
                {
                    EmployeeId = employee.EmployeeId,
                    Username = username,
                    PasswordSalt = salt,
                    PasswordHash =
                        HashPassword(password, salt)
                };

            db.SolemateAccounts.InsertOnSubmit(account);

            db.SubmitChanges();

            Log(
                db,
                "UserManagement",
                "Account created: " + username);
        }

        // =================================================
        // ADMIN CREATE USER
        // =================================================

        public static void CreateAccount(
            SessionUser user,
            string fullName,
            string username,
            string password,
            string role)
        {
            Transaction(db =>
            {
                RequireRole(db, user, "Admin");

                InsertAccount(
                    db,
                    fullName,
                    username,
                    password,
                    role);
            });
        }

        // =================================================
        // LOGIN AUTHENTICATION
        // =================================================

        public static SessionUser Login(
            string username,
            string password)
        {
            username = (username ?? "").Trim()
                .ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new Exception(
                    "Enter your username and password.");
            }

            using (SolemateDataContext db =
                new SolemateDataContext())
            {
                var account = db.SolemateAccounts
                    .FirstOrDefault(x =>
                        x.Username == username);

                if (account == null)
                    return null;

                var employee = db.Employees
                    .FirstOrDefault(x =>
                        x.EmployeeId == account.EmployeeId &&
                        x.IsActive);

                if (employee == null)
                    return null;

                bool valid = VerifyPassword(
                    password,
                    account.PasswordSalt,
                    account.PasswordHash);

                if (!valid)
                    return null;

                if (employee.RoleName != "Admin" &&
                    employee.RoleName != "Staff")
                {
                    return null;
                }

                return new SessionUser
                {
                    EmployeeId = employee.EmployeeId,
                    FullName = employee.FullName,
                    Username = account.Username,
                    Role = employee.RoleName
                };
            }
        }

        // =================================================
        // WORKFLOW LOG
        // =================================================

        private static void Log(
            SolemateDataContext db,
            string moduleName,
            string description = "")
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                description = moduleName;
                moduleName = "Requisition";
            }

            db.SolemateWorkflowLogs.InsertOnSubmit(
                new SolemateWorkflowLog
                {
                    ModuleName = string.IsNullOrWhiteSpace(moduleName)
                        ? "Requisition"
                        : moduleName.Trim(),
                    Description = description,
                    CreatedAt = DateTime.Now
                });
        }

        // =================================================
        // NOTIFICATIONS
        // =================================================

        private static void Notify(
            SolemateDataContext db,
            int employeeId,
            string message)
        {
            db.SolemateAlerts.InsertOnSubmit(
                new SolemateAlert
                {
                    EmployeeId = employeeId,
                    Message = message,
                    CreatedAt = DateTime.Now
                });
        }

        private static void NotifyAdmin(
            SolemateDataContext db,
            string message)
        {
            var admins = db.Employees
                .Where(x =>
                    x.RoleName == "Admin" &&
                    x.IsActive &&
                    x.SolemateAccounts.Any())
                .ToList();

            foreach (var admin in admins)
            {
                Notify(
                    db,
                    admin.EmployeeId,
                    message);
            }
        }

        // =================================================
        // REQUEST VALIDATION
        // =================================================

        private static void ValidateRequest(
            int quantity,
            string reason)
        {
            if (quantity <= 0)
            {
                throw new Exception(
                    "Quantity must be greater than zero.");
            }

            if (string.IsNullOrWhiteSpace(reason))
            {
                throw new Exception(
                    "Please provide a reason.");
            }

            if (reason.Length > 255)
            {
                throw new Exception(
                    "Reason cannot exceed 255 characters.");
            }
        }

        // =================================================
        // CREATE REQUISITION - STAFF ONLY
        // =================================================

        public static void CreateRequisition(
            SessionUser user,
            int itemId,
            int quantity,
            string reason)
        {
            ValidateRequest(quantity, reason);

            Transaction(db =>
            {
                RequireRole(db, user, "Staff");

                var item = db.Items.FirstOrDefault(
                    x => x.ItemId == itemId);

                if (item == null)
                {
                    throw new Exception(
                        "Item not found.");
                }

                string reference =
                    "REQ-" + Guid.NewGuid().ToString("N");

                Requisition request =
                    new Requisition
                    {
                        RequisitionNumber = reference,
                        RequestDate = DateTime.Now,
                        RequestedById = user.EmployeeId,
                        ApprovedById = null,
                        Reason = reason.Trim(),
                        ApprovalStatus = "Pending",
                        FulfillmentStatus = "Open",
                        Remarks = null
                    };

                db.Requisitions.InsertOnSubmit(request);

                db.SubmitChanges();

                RequisitionItem detail =
                    new RequisitionItem
                    {
                        RequisitionId =
                            request.RequisitionId,

                        ItemId = itemId,

                        QtyRequested = quantity,

                        QtyReleased = 0,

                        StockAvailableFlag = false
                    };

                db.RequisitionItems.InsertOnSubmit(detail);

                Log(
                    db,
                    "Requisition",
                    reference + " created.");

                NotifyAdmin(
                    db,
                    "New requisition " + reference +
                    " submitted by " +
                    user.FullName + ".");
            });
        }

        // =================================================
        // ADMIN REVIEW REQUISITION
        // =================================================

        public static void ReviewRequisition(
            SessionUser user,
            int requisitionId,
            bool approved,
            string remarks)
        {
            remarks = (remarks ?? "").Trim();

            if (remarks.Length > 255)
            {
                throw new Exception(
                    "Remarks are too long.");
            }

            if (!approved &&
                string.IsNullOrWhiteSpace(remarks))
            {
                throw new Exception(
                    "Provide a reason for revision.");
            }

            Transaction(db =>
            {
                RequireRole(db, user, "Admin");

                var request = db.Requisitions
                    .FirstOrDefault(x =>
                        x.RequisitionId == requisitionId);

                if (request == null)
                {
                    throw new Exception(
                        "Request not found.");
                }

                // Prevent repeated approval and deduction.

                if (request.ApprovalStatus != "Pending")
                {
                    throw new Exception(
                        "Only pending requests can be reviewed.");
                }

                var detail = db.RequisitionItems
                    .Single(x =>
                        x.RequisitionId == requisitionId);

                // =========================================
                // DECISION: APPROVED? NO
                // =========================================

                if (!approved)
                {
                    request.ApprovalStatus =
                        "ReturnedForRevision";

                    request.FulfillmentStatus = "Closed";

                    request.ApprovedById = null;

                    request.Remarks = remarks;

                    Notify(
                        db,
                        request.RequestedById,
                        request.RequisitionNumber +
                        " returned for revision: " +
                        remarks);

                    Log(
                        db,
                        "Requisition",
                        request.RequisitionNumber +
                        " returned for revision.");

                    return;
                }

                // =========================================
                // DECISION: APPROVED? YES
                // =========================================

                request.ApprovalStatus = "Approved";

                request.ApprovedById = user.EmployeeId;

                request.Remarks = remarks;

                Log(
                    db,
                    "Requisition",
                    request.RequisitionNumber +
                    " approved.");

                // =========================================
                // REQUISITION-TO-INVENTORY INTEGRATION
                // =========================================

                // Read the current stock from the shared
                // inventory table during approval.

                var item = db.Items.Single(x =>
                    x.ItemId == detail.ItemId);

                if (item.CurrentStockQty < 0)
                {
                    throw new Exception(
                        "Invalid inventory stock quantity.");
                }

                if (detail.QtyRequested <= 0)
                {
                    throw new Exception(
                        "Invalid requested quantity.");
                }

                if (detail.QtyReleased != 0)
                {
                    throw new Exception(
                        "This request already has released items.");
                }

                bool available =
                    item.CurrentStockQty >=
                    detail.QtyRequested;

                detail.StockAvailableFlag = available;

                // =========================================
                // STOCK AVAILABLE? YES
                // =========================================

                if (available)
                {
                    // Record the requested item release.

                    detail.QtyReleased =
                        detail.QtyRequested;

                    // Deduct stock exactly once.

                    item.CurrentStockQty -=
                        detail.QtyRequested;

                    // Record the movement for the
                    // Inventory module.

                    InventoryLog(
                        db,
                        user.EmployeeId,
                        item,
                        "Releasing",
                        -detail.QtyRequested,
                        request.RequisitionNumber);

                    request.FulfillmentStatus =
                        "Completed";

                    Notify(
                        db,
                        request.RequestedById,
                        request.RequisitionNumber +
                        " approved and recorded as released.");

                    Log(
                        db,
                        "Requisition",
                        request.RequisitionNumber +
                        " released and completed.");
                }

                // =========================================
                // STOCK AVAILABLE? NO
                // =========================================

                else
                {
                    int shortage =
                        detail.QtyRequested -
                        item.CurrentStockQty;

                    // Prevent duplicate restock requests.

                    bool existingRestock =
                        db.SolemateRestocks.Any(x =>
                            x.RequisitionId == requisitionId &&
                            x.ItemId == item.ItemId);

                    if (existingRestock)
                    {
                        throw new Exception(
                            "A restock record already exists " +
                            "for this requisition.");
                    }

                    request.FulfillmentStatus =
                        "PendingRestock";

                    SolemateRestock restock =
                        new SolemateRestock
                        {
                            RequisitionId = requisitionId,

                            ItemId = item.ItemId,

                            QuantityNeeded = shortage,

                            QuantityReceived = 0,

                            Status = "PendingRestock"
                        };

                    db.SolemateRestocks
                        .InsertOnSubmit(restock);

                    // No inventory deduction occurs
                    // when stock is insufficient.

                    Notify(
                        db,
                        request.RequestedById,
                        request.RequisitionNumber +
                        " approved but awaiting restock.");

                    NotifyAdmin(
                        db,
                        "Restock required for " +
                        item.ItemName +
                        ". Shortage: " + shortage);

                    Log(
                        db,
                        "Requisition",
                        request.RequisitionNumber +
                        " stock unavailable. Restock initiated.");
                }
            });
        }

        // =================================================
        // REVISE AND RESUBMIT REQUISITION
        // =================================================

        public static void ReviseRequisition(
            SessionUser user,
            int requisitionId,
            int itemId,
            int quantity,
            string reason)
        {
            ValidateRequest(quantity, reason);

            Transaction(db =>
            {
                RequireRole(db, user, "Staff");

                var request = db.Requisitions
                    .FirstOrDefault(x =>
                        x.RequisitionId == requisitionId &&
                        x.RequestedById == user.EmployeeId);

                if (request == null)
                {
                    throw new Exception(
                        "Request not found or access denied.");
                }

                if (request.ApprovalStatus !=
                    "ReturnedForRevision")
                {
                    throw new Exception(
                        "This request cannot be revised.");
                }

                var item = db.Items.FirstOrDefault(
                    x => x.ItemId == itemId);

                if (item == null)
                {
                    throw new Exception(
                        "Item not found.");
                }

                var detail = db.RequisitionItems
                    .Single(x =>
                        x.RequisitionId == requisitionId);

                detail.Item = item;

                detail.QtyRequested = quantity;

                detail.QtyReleased = 0;

                detail.StockAvailableFlag = false;

                request.Reason = reason.Trim();

                request.ApprovalStatus = "Pending";

                request.FulfillmentStatus = "Open";

                request.Employee = null;

                request.Remarks = null;

                NotifyAdmin(
                    db,
                    request.RequisitionNumber +
                    " revised and resubmitted for review.");

                Log(
                    db,
                    "Requisition",
                    request.RequisitionNumber +
                    " resubmitted.");
            });
        }

        // =================================================
        // RESTOCK RECEIVING - RESERVED FOR INTEGRATION
        // =================================================

        public static void CompleteRestock(
            SessionUser user,
            int restockId,
            int quantityReceived)
        {
            using (SolemateDataContext db =
                new SolemateDataContext())
            {
                RequireRole(db, user, "Admin");

                // Receiving inventory belongs to the
                // Delivery and Inventory modules.
                //
                // This method is intentionally blocked
                // until the shared receiving workflow
                // is connected in Phase 12.
                //
                // This prevents duplicate stock additions.

                throw new InvalidOperationException(
                    "Restock receiving must be processed " +
                    "through the Delivery and Inventory modules.");
            }
        }

        // =================================================
        // RECORD INVENTORY MOVEMENT
        // REQUISITION INTEGRATION ONLY
        // =================================================

        private static void InventoryLog(
            SolemateDataContext db,
            int employeeId,
            Item item,
            string transactionType,
            int quantityChange,
            string reference)
        {
            InventoryTransaction record =
                new InventoryTransaction
                {
                    TransactionType = transactionType,

                    ItemId = item.ItemId,

                    QtyChange = quantityChange,

                    ReferenceNumber = reference,

                    PerformedById = employeeId,

                    TransactionTimestamp = DateTime.Now,

                    TriggeredRestockFlag =
                        item.CurrentStockQty <=
                        item.RestockThreshold
                };

            db.InventoryTransactions
                .InsertOnSubmit(record);
        }

        // =================================================
        // GET INVENTORY - READ ONLY
        // REQUIRED BY REQUISITION FORM
        // =================================================

        public static List<Item> GetInventory()
        {
            using (SolemateDataContext db =
                new SolemateDataContext())
            {
                db.DeferredLoadingEnabled = false;

                return db.Items
                    .OrderBy(item => item.ItemName)
                    .ToList();
            }
        }

        // =================================================
        // CONVERT RESULTS TO DATATABLE
        // =================================================

        private static DataTable ToTable<T>(
            IEnumerable<T> records)
        {
            DataTable table = new DataTable();

            var properties =
                typeof(T).GetProperties();

            foreach (var property in properties)
            {
                Type type = Nullable.GetUnderlyingType(
                    property.PropertyType)
                    ?? property.PropertyType;

                table.Columns.Add(
                    property.Name,
                    type);
            }

            foreach (var record in records)
            {
                DataRow row = table.NewRow();

                foreach (var property in properties)
                {
                    row[property.Name] =
                        property.GetValue(record, null)
                        ?? DBNull.Value;
                }

                table.Rows.Add(row);
            }

            return table;
        }

        // =================================================
        // GET USER ACCOUNTS - ADMIN ONLY
        // =================================================

        public static DataTable GetUsers(
            SessionUser user)
        {
            using (SolemateDataContext db =
                new SolemateDataContext())
            {
                RequireRole(db, user, "Admin");

                var records =
                    (from account in db.SolemateAccounts

                     join employee in db.Employees
                     on account.EmployeeId
                     equals employee.EmployeeId

                     where employee.RoleName == "Admin" ||
                           employee.RoleName == "Staff"

                     select new
                     {
                         ID = employee.EmployeeId,

                         Name = employee.FullName,

                         account.Username,

                         Role = employee.RoleName,

                         Active = employee.IsActive
                     }).ToList();

                return ToTable(records);
            }
        }

        // =================================================
        // GET REQUISITIONS
        // ADMIN: ALL REQUESTS
        // STAFF: OWN REQUESTS ONLY
        // =================================================

        public static DataTable GetRequests(
            SessionUser user)
        {
            using (SolemateDataContext db =
                new SolemateDataContext())
            {
                RequireRole(
                    db,
                    user,
                    "Admin",
                    "Staff");

                var records =
                    (from request in db.Requisitions

                     join detail in db.RequisitionItems
                     on request.RequisitionId
                     equals detail.RequisitionId

                     join item in db.Items
                     on detail.ItemId equals item.ItemId

                     join employee in db.Employees
                     on request.RequestedById
                     equals employee.EmployeeId

                     where user.IsAdmin ||
                           request.RequestedById ==
                           user.EmployeeId

                     orderby request.RequestDate descending

                     select new
                     {
                         ID = request.RequisitionId,

                         Reference =
                             request.RequisitionNumber,

                         Requester = employee.FullName,

                         ItemId = item.ItemId,

                         Item = item.ItemName,

                         Quantity = detail.QtyRequested,

                         Released = detail.QtyReleased,

                         request.Reason,

                         Approval =
                             request.ApprovalStatus,

                         Fulfillment =
                             request.FulfillmentStatus,

                         request.Remarks,

                         request.RequestDate

                     }).ToList();

                return ToTable(records);
            }
        }

        // =================================================
        // SYNCHRONIZE RESTOCK STATUS
        // REQUISITION INTEGRATION ONLY
        // =================================================
        public static DataTable GetRestocks(SessionUser user)
        {
            using (SolemateDataContext db =
                new SolemateDataContext())
            {
                RequireRole(db, user, "Admin");

                var records =
                    (from restock in db.SolemateRestocks

                     join item in db.Items
                     on restock.ItemId equals item.ItemId

                     join request in db.Requisitions
                     on restock.RequisitionId
                     equals request.RequisitionId

                     orderby restock.RestockId descending

                     select new
                     {
                         ID = restock.RestockId,

                         Reference = request.RequisitionNumber,

                         Item = item.ItemName,

                         CurrentStock = item.CurrentStockQty,

                         restock.QuantityNeeded,

                         restock.QuantityReceived,

                         restock.Status

                     }).ToList();

                return ToTable(records);
            }
        }

        public static string SynchronizeRestockStatus(
            SessionUser user,
            int restockId)
        {
            string result = "";

            Transaction(db =>
            {
                RequireRole(db, user, "Admin");

                // Retrieve the restock request.

                var restock = db.SolemateRestocks
                    .FirstOrDefault(x =>
                        x.RestockId == restockId);

                if (restock == null)
                {
                    throw new Exception(
                        "Restock request not found.");
                }

                // Retrieve the linked requisition.

                var request = db.Requisitions
                    .FirstOrDefault(x =>
                        x.RequisitionId ==
                        restock.RequisitionId);

                if (request == null)
                {
                    throw new Exception(
                        "Linked requisition not found.");
                }

                // Prevent repeated completion.

                if (restock.Status == "Completed" &&
                    request.FulfillmentStatus == "Closed")
                {
                    result =
                        "This restock request is already completed.";

                    return;
                }

                if (request.ApprovalStatus != "Approved")
                {
                    throw new Exception(
                        "The requisition has not been approved.");
                }

                if (request.FulfillmentStatus !=
                    "PendingRestock")
                {
                    throw new Exception(
                        "The requisition is not awaiting restock.");
                }

                if (restock.Status != "PendingRestock" &&
                    restock.Status != "Completed")
                {
                    throw new Exception(
                        "Invalid restock status.");
                }

                // Retrieve the associated inventory item.

                var item = db.Items
                    .FirstOrDefault(x =>
                        x.ItemId == restock.ItemId);

                if (item == null)
                {
                    throw new Exception(
                        "Inventory item not found.");
                }

                // Retrieve the requisition item.

                var detail = db.RequisitionItems
                    .Single(x =>
                        x.RequisitionId ==
                        request.RequisitionId);

                if (detail.ItemId != restock.ItemId)
                {
                    throw new Exception(
                        "The linked inventory item does not match.");
                }

                // Validate the recorded quantities.

                if (restock.QuantityNeeded <= 0 ||
                    restock.QuantityReceived < 0 ||
                    detail.QtyRequested <= 0 ||
                    item.CurrentStockQty < 0)
                {
                    throw new Exception(
                        "Invalid restock or inventory quantity.");
                }

                if (detail.QtyReleased != 0)
                {
                    throw new Exception(
                        "This requisition already contains " +
                        "released items.");
                }

                // =========================================
                // CHECK CONFIRMED RECEIVED QUANTITY
                // =========================================

                // QuantityReceived must be updated by
                // the authorized receiving integration.
                //
                // Current stock alone is not sufficient
                // evidence of a completed delivery.

                bool receiptComplete =
                    restock.QuantityReceived >=
                    restock.QuantityNeeded;

                bool stockSufficient =
                    item.CurrentStockQty >=
                    detail.QtyRequested;

                if (!receiptComplete)
                {
                    int remaining =
                        restock.QuantityNeeded -
                        restock.QuantityReceived;

                    result =
                        "Restock is still pending.\n\n" +
                        "Confirmed quantity received: " +
                        restock.QuantityReceived +
                        "\nRemaining restock quantity: " +
                        remaining;

                    return;
                }

                if (!stockSufficient)
                {
                    result =
                        "The received quantity is recorded, " +
                        "but current inventory is still insufficient." +
                        "\n\nCurrent stock: " +
                        item.CurrentStockQty +
                        "\nRequested quantity: " +
                        detail.QtyRequested;

                    return;
                }

                // =========================================
                // COMPLETE RESTOCK TRACKING
                // =========================================

                restock.Status = "Completed";

                detail.StockAvailableFlag = true;

                // Follow the restock branch of the
                // proposed requisition workflow.
                //
                // Do not record an item release that
                // has not physically occurred.

                request.FulfillmentStatus = "Closed";

                request.Remarks =
                    "Restock completed and verified.";

                // IMPORTANT:
                //
                // No stock addition.
                // No stock deduction.
                // No duplicate receiving transaction.
                //
                // Delivery and Inventory handle receiving.

                Notify(
                    db,
                    request.RequestedById,
                    request.RequisitionNumber +
                    " restock completed and verified.");

                Log(
                    db,
                    "Requisition",
                    request.RequisitionNumber +
                    " restock synchronized and closed by " +
                    user.FullName + ".");

                result =
                    "Restock successfully verified.\n\n" +
                    "Requisition: " +
                    request.RequisitionNumber +
                    "\nRestock status: Completed" +
                    "\nFulfillment status: Closed";
            });

            return result;
        }


        // =================================================
        // GET NOTIFICATIONS
        // =================================================

        public static DataTable GetNotifications(
            SessionUser user)
        {
            using (SolemateDataContext db =
                new SolemateDataContext())
            {
                RequireRole(
                    db,
                    user,
                    "Admin",
                    "Staff");

                var records = db.SolemateAlerts

                    .Where(x =>
                        x.EmployeeId == user.EmployeeId)

                    .OrderByDescending(x =>
                        x.CreatedAt)

                    .Select(x => new
                    {
                        ID = x.AlertId,
                        x.Message,
                        Date = x.CreatedAt
                    })

                    .ToList();

                return ToTable(records);
            }
        }

        // =================================================
        // GET WORKFLOW HISTORY - ADMIN ONLY
        // =================================================

        public static DataTable GetWorkflowLogs(
            SessionUser user)
        {
            using (SolemateDataContext db =
                new SolemateDataContext())
            {
                RequireRole(db, user, "Admin");

                var records = db.SolemateWorkflowLogs

                    .OrderByDescending(x =>
                        x.CreatedAt)

                    .Select(x => new
                    {
                        ID = x.LogId,
                        Module = x.ModuleName,
                        x.Description,
                        Date = x.CreatedAt
                    })

                    .ToList();

                return ToTable(records);
            }
        }
    }
}