using SolematePurchasing.Data;
using SolematePurchasing.Forms;
using System;
using System.Windows.Forms;

namespace SolemateSystem
{
    internal static class PurchasingIntegration
    {
        public static EmployeeSession ToPurchasingSession(SessionUser user)
        {
            if (user == null)
            {
                throw new UnauthorizedAccessException("Active user session is required.");
            }

            return new EmployeeSession(user.EmployeeId)
            {
                // Only set properties that have public setters; IsAdmin is read-only
            };
        }

        public static void OpenPurchasing(IWin32Window owner, SessionUser user)
        {
            EmployeeSession purchasingSession = ToPurchasingSession(user);

            using (var form = new RfWorkspace(purchasingSession, true))
            {
                form.ShowDialog(owner);
            }
        }
    }
}