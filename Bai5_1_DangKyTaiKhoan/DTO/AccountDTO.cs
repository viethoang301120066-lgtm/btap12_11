namespace AccountRegister.DTO
{
    public class AccountDTO
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string Gender { get; set; } = "Nam";
        public bool AcceptedTerms { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
