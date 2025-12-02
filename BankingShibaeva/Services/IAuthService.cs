using BankingShibaeva.Models;

namespace BankingShibaeva.Services
{
    public interface IAuthService
    {
        User Authenticate(string username, string password);
        (bool success, string username, string password) Register(RegistrationModel model);
        void Logout();
        User CurrentUser { get; }
        bool ChangePassword(string username, string oldPassword, string newPassword);
    }
}