using BankingShibaeva.Models;

namespace BankingShibaeva.Extensions
{
    public static class ClientExtensions
    {
        public static string FullName(this Client client)
        {
            if (client == null) return string.Empty;

            var fullName = $"{client.LastName} {client.FirstName}";
            if (!string.IsNullOrWhiteSpace(client.Patronymic))
                fullName += $" {client.Patronymic}";

            return fullName.Trim();
        }
    }
}
