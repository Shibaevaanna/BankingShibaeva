namespace BankingShibaeva.Models
{
    public class RegistrationModel
    {
        public string CardNumber { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public DateOnly BirthDate { get; set; }
        public string? Email { get; set; }
    }
}
