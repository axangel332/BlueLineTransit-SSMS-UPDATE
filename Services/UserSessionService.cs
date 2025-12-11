using BlueLineTransit_FinalProject.Models;

namespace BlueLineTransit_FinalProject.Services
{
    public static class UserSessionService
    {
        private static User? _currentUser;

        public static User? CurrentUser
        {
            get => _currentUser;
            private set => _currentUser = value;
        }

        public static void SetCurrentUser(User user)
        {
            _currentUser = user;
        }

        public static void ClearCurrentUser()
        {
            _currentUser = null;
        }

        public static void Clear()
        {
            _currentUser = null;
        }

        public static bool IsLoggedIn => _currentUser != null;
        public static bool IsAdmin => _currentUser?.Role == "Admin";
        public static bool IsStaff => _currentUser?.Role == "Staff";
        public static bool IsDispatcher => _currentUser?.Role == "Dispatcher";
    }
}