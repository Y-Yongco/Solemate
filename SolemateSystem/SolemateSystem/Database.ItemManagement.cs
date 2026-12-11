using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Globalization;

namespace SolemateSystem
{
    public static partial class Database
    {
        internal static readonly string[] StandardItemUnits = { "Piece", "Pair", "Set", "Box", "Pack", "Dozen" };

        internal static string StandardUnit(string value)
        {
            switch ((value ?? "").Trim().ToLowerInvariant())
            {
                case "piece": case "pieces": case "pc": case "pcs": return "Piece";
                case "pair": case "pairs": return "Pair";
                case "set": case "sets": return "Set";
                case "box": case "boxes": return "Box";
                case "pack": case "packs": case "pkg": case "pkgs": return "Pack";
                case "dozen": case "dozens": case "dz": return "Dozen";
                default: return null;
            }
        }

        public sealed class ManagedItemRow
        {
            public ManagedItemRow() { }
            public int ItemId { get; set; }
            public string ItemName { get; set; }
            public string UnitOfMeasure { get; set; }
            public decimal DefaultUnitCost { get; set; }
            public int RestockThreshold { get; set; }
            public int CurrentStockQty { get; set; }
            public bool IsActive { get; set; }
            public string LifecycleStatus { get; set; }
            public string Status { get; set; }
        }

        public static DataTable GetManagedItems(SessionUser user)
        {
            using (var db = new SolemateDataContext(global::SolemateShared.SharedDatabase.ConnectionString))
            {
                RequireRole(db, user, "Admin");
                return ToTable(db.ExecuteQuery<ManagedItemRow>(@"SELECT ItemId,ItemName,UnitOfMeasure,DefaultUnitCost,
                    RestockThreshold,CurrentStockQty,IsActive,
                    CASE WHEN IsActive=1 THEN 'Active' ELSE 'Inactive' END AS LifecycleStatus,
                    CASE WHEN CurrentStockQty=0 THEN 'Out of stock' WHEN CurrentStockQty<=RestockThreshold THEN 'Low stock' ELSE 'In stock' END AS Status
                    FROM dbo.Items ORDER BY ItemName").ToList());
            }
        }

        private static bool ItemHasReferences(SolemateDataContext db, int id)
        {
            // Includes current RF documents as well as preserved historical records.
            // All these foreign keys are non-cascading in the existing schema.
            return db.ExecuteQuery<int>(@"SELECT CASE WHEN
                EXISTS(SELECT 1 FROM dbo.RequisitionItems WHERE ItemId={0}) OR
                EXISTS(SELECT 1 FROM dbo.PurchaseOrderItems WHERE ItemId={0}) OR
                EXISTS(SELECT 1 FROM dbo.DeliveryItems WHERE ItemId={0}) OR
                EXISTS(SELECT 1 FROM dbo.InventoryTransactions WHERE ItemId={0}) OR
                EXISTS(SELECT 1 FROM dbo.Notifications WHERE ItemId={0}) OR
                EXISTS(SELECT 1 FROM dbo.PurchaseEstimates WHERE ItemId={0}) OR
                EXISTS(SELECT 1 FROM dbo.SolemateRestocks WHERE ItemId={0}) OR
                EXISTS(SELECT 1 FROM dbo.RfLines WHERE ItemId={0}) OR
                EXISTS(SELECT 1 FROM dbo.RfPurchaseLines WHERE ItemId={0}) OR
                EXISTS(SELECT 1 FROM dbo.RfReceiptLines WHERE ItemId={0})
                THEN 1 ELSE 0 END", id).Single() == 1;
        }

        private static string ItemDescription(Item item)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0} / {1} / cost {2:F2} / reorder {3}",
                item.ItemName, item.UnitOfMeasure, item.DefaultUnitCost, item.RestockThreshold);
        }

        private static void LogItem(SolemateDataContext db, SessionUser user, string description)
        {
            db.SolemateWorkflowLogs.InsertOnSubmit(new SolemateWorkflowLog
            {
                ModuleName = "Item Management", PerformedById = user.EmployeeId,
                Description = description, CreatedAt = DateTime.Now
            });
        }

        // The original item is a detached snapshot from the grid, never a tracked entity.
        private static Item RequireUnchangedItem(SolemateDataContext db, Item original)
        {
            if (original == null || original.ItemId <= 0)
                throw new InvalidOperationException("Select an item first.");
            var item = db.Items.SingleOrDefault(i => i.ItemId == original.ItemId);
            if (item == null) throw new InvalidOperationException("The item no longer exists. Refresh the list.");
            if (item.ItemName != original.ItemName || item.UnitOfMeasure != original.UnitOfMeasure ||
                item.DefaultUnitCost != original.DefaultUnitCost || item.RestockThreshold != original.RestockThreshold)
                throw new InvalidOperationException("Another user changed this item. Refresh and try again.");
            return item;
        }

        public static void SaveManagedItem(SessionUser user, Item original, string name,
            string unit, decimal cost, int threshold)
        {
            name = (name ?? "").Trim();
            unit = (unit ?? "").Trim();
            if (name.Length == 0 || name.Length > 120) throw new ArgumentException("Enter an item name (1–120 characters).");
            string standard = StandardUnit(unit);
            if (standard == null) throw new ArgumentException("Select a standard unit of measure.");
            // Preserve an existing recognized spelling (e.g. pcs) when the unit is unchanged.
            unit = original != null && StandardUnit(original.UnitOfMeasure) == standard
                ? original.UnitOfMeasure : standard;
            if (cost < 0 || cost > 9999999999.99m || decimal.Round(cost, 2) != cost)
                throw new ArgumentException("Enter a nonnegative unit cost with at most two decimal places.");
            if (threshold < 0) throw new ArgumentException("Reorder level cannot be negative.");
            try
            {
                Transaction(db =>
                {
                    RequireRole(db, user, "Admin");
                    int id = original == null ? 0 : original.ItemId;
                    if (db.Items.Any(i => i.ItemId != id && i.ItemName == name))
                        throw new InvalidOperationException("An item with that name already exists.");
                    var item = original == null ? new Item { CurrentStockQty = 0 } : RequireUnchangedItem(db, original);
                    if (original != null && item.UnitOfMeasure != unit &&
                        (item.CurrentStockQty != 0 || ItemHasReferences(db, id)))
                        throw new InvalidOperationException("The unit of measure cannot change after an item has stock or linked records.");
                    string before = original == null ? null : ItemDescription(item);
                    item.ItemName = name;
                    item.UnitOfMeasure = unit;
                    item.DefaultUnitCost = cost;
                    item.RestockThreshold = threshold;
                    if (original == null) db.Items.InsertOnSubmit(item);
                    db.SubmitChanges();
                    LogItem(db, user, (original == null ? "Created item #" : "Edited item #") + item.ItemId +
                        (before == null ? ": " : ": " + before + " -> ") + ItemDescription(item));
                });
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new InvalidOperationException("An item with that name already exists.", ex);
            }
        }

        public static void SetManagedItemActive(SessionUser user, Item original, bool wasActive, bool makeActive)
        {
            Transaction(db =>
            {
                // Match the lock order used by RF/receiving/stock workflows.
                db.ExecuteCommand("EXEC dbo.usp_LockSharedWorkflow");
                RequireRole(db, user, "Admin");
                var item = RequireUnchangedItem(db, original);
                bool actual = db.ExecuteQuery<bool>("SELECT IsActive FROM dbo.Items WHERE ItemId={0}", item.ItemId).Single();
                if (actual != wasActive)
                    throw new InvalidOperationException("Item status changed. Refresh and try again.");
                if (actual == makeActive) return;
                if (!makeActive)
                {
                    if (item.CurrentStockQty != 0)
                        throw new InvalidOperationException("An item must have zero stock before deactivation. Complete authorized stock movements first.");
                    bool pending = db.ExecuteQuery<int>(@"SELECT CASE WHEN
                        EXISTS(SELECT 1 FROM dbo.RfLines l JOIN dbo.RfDocuments d ON d.RfId=l.RfId WHERE l.ItemId={0} AND d.Status NOT IN ('Cancelled','Fulfilled','Received')) OR
                        EXISTS(SELECT 1 FROM dbo.RfPurchaseLines l JOIN dbo.RfPurchaseOrders p ON p.PoId=l.PoId WHERE l.ItemId={0} AND p.Status<>'Received') OR
                        EXISTS(SELECT 1 FROM dbo.RequisitionItems l JOIN dbo.Requisitions q ON q.RequisitionId=l.RequisitionId WHERE l.ItemId={0} AND (q.ApprovalStatus IN ('Pending','ReturnedForRevision') OR (q.ApprovalStatus='Approved' AND q.FulfillmentStatus IN ('Open','PendingRestock','PartiallyReleased')))) OR
                        EXISTS(SELECT 1 FROM dbo.PurchaseOrderItems l JOIN dbo.PurchaseOrders p ON p.PurchaseOrderId=l.PurchaseOrderId WHERE l.ItemId={0} AND p.PoStatus IN ('Open','PartiallyReceived') AND p.ApprovalStatus IN ('Pending','Approved')) OR
                        EXISTS(SELECT 1 FROM dbo.SolemateRestocks WHERE ItemId={0} AND Status='PendingRestock')
                        THEN 1 ELSE 0 END", item.ItemId).Single() == 1;
                    if (pending) throw new InvalidOperationException("Complete or cancel outstanding requisitions, orders and restocks before deactivating this item.");
                }
                int affected = db.ExecuteCommand("UPDATE dbo.Items SET IsActive={0} WHERE ItemId={1} AND IsActive={2}", makeActive, item.ItemId, actual);
                if (affected != 1) throw new InvalidOperationException("Item status changed. Refresh and try again.");
                LogItem(db, user, (makeActive ? "Activated item #" : "Deactivated item #") + item.ItemId + ": " + ItemDescription(item));
            });
        }
    }
}
