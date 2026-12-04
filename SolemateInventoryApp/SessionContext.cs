using System;

namespace SolemateInventoryApp
{
    public static class SessionContext
    {
        public static int CurrentUserId { get; private set; }
        public static string CurrentUserName { get; private set; } = string.Empty;
        public static string CurrentRole { get; private set; } = string.Empty;

        public static bool IsLoggedIn => CurrentUserId > 0;
        public static bool IsAdmin => string.Equals(CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase);
        public static bool IsStaff => string.Equals(CurrentRole, "Staff", StringComparison.OrdinalIgnoreCase);

        public static void SignIn(int employeeId, string fullName, string roleName)
        {
            CurrentUserId = employeeId;
            CurrentUserName = fullName;
            CurrentRole = roleName;
        }

        public static void SignOut()
        {
            CurrentUserId = 0;
            CurrentUserName = string.Empty;
            CurrentRole = string.Empty;
        }
    }
}