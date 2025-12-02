using BankingShibaeva.Models;

namespace BankingShibaeva.Services
{
    public class AuthService : IAuthService
    {
        private readonly List<User> _users;
        public User CurrentUser { get; private set; }

        public AuthService()
        {
            _users = new List<User>();

            // Хардкодные пользователи
            _users.Add(new User
            {
                UserId = 1,
                Username = "user",
                PasswordHash = "user123",
                UserRole = "User",
                ClientId = 1,
                IsActive = true,
                Email = "user@bank.ru"
            });
            _users.Add(new User
            {
                UserId = 2,
                Username = "admin",
                PasswordHash = "admin123",
                UserRole = "Admin",
                IsActive = true,
                Email = "admin@bank.ru"
            });

            CurrentUser = _users[0];
        }

        public User Authenticate(string username, string password)
        {
            var user = _users.FirstOrDefault(u =>
                u.Username == username && u.PasswordHash == password && u.IsActive == true);

            if (user != null)
                CurrentUser = user;

            return user;
        }

        public (bool success, string username, string password) Register(RegistrationModel model)
        {
            // Генерируем логин (6 цифр)
            var random = new Random();
            string username;
            do
            {
                username = random.Next(100000, 999999).ToString();
            } while (_users.Any(u => u.Username == username));

            // Генерируем временный пароль (6 цифр)
            string tempPassword = random.Next(100000, 999999).ToString();

            var newUser = new User
            {
                UserId = _users.Count + 1,
                Username = username,
                PasswordHash = tempPassword,
                UserRole = "User",
                ClientId = 1,
                IsActive = true,
                Email = model.Email ?? string.Empty,
                CreatedDate = DateTime.Now
            };

            _users.Add(newUser);
            return (true, username, tempPassword);
        }

        public bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            var user = _users.FirstOrDefault(u => u.Username == username && u.PasswordHash == oldPassword);
            if (user == null)
                return false;

            user.PasswordHash = newPassword;
            return true;
        }

        public void Logout()
        {
            CurrentUser = null;
        }
    }
}