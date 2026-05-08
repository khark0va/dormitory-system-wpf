using System;

namespace DormitorySystemWPF.Models
{
    public static class UserSession
    {
        public static int? UserId { get; set; }
        public static string Login { get; set; }
        public static string Role { get; set; }
        public static int? StudentId { get; set; }

        public static bool IsAuthenticated => !string.IsNullOrEmpty(Role);

        public static void Clear()
        {
            UserId = null;
            Login = null;
            Role = null;
            StudentId = null;
        }

        public static bool IsKomendant => Role == "Komendant";
        public static bool IsBuhgalter => Role == "Buhgalter";
        public static bool IsStudent => Role == "Student";
    }
}