namespace SolemateDeliverySystem
{
    public static class SessionContext
    {
        public static int CurrentUserId { get; set; } = 1;
        public static string CurrentUserName { get; set; } = "System Admin";
        public static string CurrentRole { get; set; } = "Admin";

        public static bool IsAdmin
        {
            get { return string.Equals(CurrentRole, "Admin", System.StringComparison.OrdinalIgnoreCase); }
        }

        public static void SetUser(int userId, string fullName, string roleName)
        {
            CurrentUserId = userId;
            CurrentUserName = fullName;
            CurrentRole = roleName;
        }
    }
}