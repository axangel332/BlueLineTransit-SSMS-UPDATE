using BlueLineTransit_FinalProject.Models;

namespace BlueLineTransit_FinalProject.Services
{
    public static class UserSessionService
    {
        public static User? CurrentUser { get; set; }

        public static void SetCurrentUser(User user)
        {
            CurrentUser = user;
        }

        public static void Clear()
        {
            CurrentUser = null;
        }
    }
}

