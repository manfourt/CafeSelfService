namespace CafeSelfService.DTO
{
    public class CardDetailsDto
    {
        public CardDetailsDto(string number, string expiry, string securityCode)
        {
            Number = number;
            Expiry = expiry;
            SecurityCode = securityCode;
        }

        public string Number { get; }
        public string Expiry { get; }
        public string SecurityCode { get; }
    }
}
