using BankingShibaeva.Models;

namespace BankingShibaeva.Services
{
    public interface IAuthService
    {
        User Authenticate(string username, string password);
        bool Register(User user);
        void Logout();
        User CurrentUser { get; }
    }
}