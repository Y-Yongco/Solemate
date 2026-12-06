using System;
using System.Windows.Forms;
using SolemateDeliverySystem;

namespace SolemateSystem
{
    internal static class DeliveryIntegration
    {
        public static void OpenDelivery(IWin32Window owner, SessionUser currentUser)
        {
            if (currentUser == null)
            {
                throw new UnauthorizedAccessException("Active user session is required.");
            }

            string normalizedRole = string.IsNullOrWhiteSpace(currentUser.Role)
                ? "Staff"
                : currentUser.Role.Trim();

            SolemateDeliverySystem.SessionContext.SetUser(
                currentUser.EmployeeId,
                currentUser.FullName,
                normalizedRole);

            using (var deliveryForm = new MainDeliveryForm())
            {
                deliveryForm.ShowDialog(owner);
            }
        }
    }
}