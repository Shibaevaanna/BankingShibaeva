using BankingShibaeva.Models;

namespace BankingShibaeva.Services
{
    public class AuthService : IAuthService
    {
        private readonly List<User> _users;
        public User? CurrentUser { get; private set; }

        public AuthService()
        {
            // Хардкодные пользователи
            _users = new List<User>
            {
                new User
                {
                    UserId = 1,
                    Username = "user",
                    PasswordHash = "user123",
                    UserRole = "User",
                    ClientId = 1,
                    IsActive = true,
                    Email = "user@bank.ru"
                },
                new User
                {
                    UserId = 2,
                    Username = "admin",
                    PasswordHash = "admin123",
                    UserRole = "Admin",
                    IsActive = true,
                    Email = "admin@bank.ru"
                }
            };
        }

        public User? Authenticate(string username, string password)
        {
            var user = _users.FirstOrDefault(u =>
                u.Username == username && u.PasswordHash == password && u.IsActive == true);

            CurrentUser = user;
            return user;
        }

        public bool Register(User user)
        {
            if (_users.Any(u => u.Username == user.Username))
                return false;

            user.UserId = _users.Count + 1;
            user.IsActive = true;
            user.CreatedDate = DateTime.Now;
            _users.Add(user);

            return true;
        }

        public void Logout()
        {
            CurrentUser = null;
        }
    }
}
