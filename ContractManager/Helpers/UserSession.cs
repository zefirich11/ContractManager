namespace ContractManager.Helpers
{
    public static class UserSession
    {
        public static string CurrentUser { get; set; }
        public static string CurrentRole { get; set; }

        public static bool IsAdmin => CurrentRole == "Admin";
        public static bool IsHROfficer => CurrentRole == "HROfficer";

        public static void Logout()
        {
            CurrentUser = null;
            CurrentRole = null;
        }
    }
}