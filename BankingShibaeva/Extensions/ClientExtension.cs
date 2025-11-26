namespace BankingShibaeva.Extensions
{
    public static class ClientExtensions
    {
        public static string GetFullName(this Models.Client client)
        {
            return $"{client.LastName} {client.FirstName} {client.Patronymic}".Trim();
        }
    }
}
}