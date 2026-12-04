using AccountRegister.DTO;

namespace AccountRegister.DAL
{
    public class AccountDAL
    {
        private readonly List<AccountDTO> _accounts = new()
        {
            new AccountDTO
            {
                Username = "admin",
                Password = "******",
                BirthDate = new DateTime(2000, 1, 1),
                Gender = "Nam",
                AcceptedTerms = true
            }
        };

        public bool Exists(string username)
        {
            return _accounts.Any(a => string.Equals(a.Username, username, StringComparison.OrdinalIgnoreCase));
        }

        public void Insert(AccountDTO account)
        {
            _accounts.Add(account);
        }

        public int Count() => _accounts.Count;
    }
}
