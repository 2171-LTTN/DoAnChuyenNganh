using Microsoft.AspNetCore.Http;

namespace QNT_Bus.Helpers
{
    public static class SessionHelper
    {
        public static bool IsLoggedIn(ISession session)
        {
            return session.GetString("UserId") != null || session.GetString("EmployeeId") != null;
        }

        public static string? GetUserRole(ISession session)
        {
            return session.GetString("UserRole");
        }

        public static bool IsAdmin(ISession session)
        {
            return session.GetString("UserRole") == "Admin";
        }

        public static bool IsCustomer(ISession session)
        {
            return session.GetString("UserRole") == "Customer";
        }

        public static int? GetUserId(ISession session)
        {
            var userIdStr = session.GetString("UserId");
            if (int.TryParse(userIdStr, out int userId))
            {
                return userId;
            }
            return null;
        }

        public static int? GetEmployeeId(ISession session)
        {
            var employeeIdStr = session.GetString("EmployeeId");
            if (int.TryParse(employeeIdStr, out int employeeId))
            {
                return employeeId;
            }
            return null;
        }
    }
}

