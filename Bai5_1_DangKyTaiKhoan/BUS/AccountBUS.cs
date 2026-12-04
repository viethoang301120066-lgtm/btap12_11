using AccountRegister.DAL;
using AccountRegister.DTO;

namespace AccountRegister.BUS
{
    public class AccountBUS
    {
        private readonly AccountDAL _dal = new();

        public static int CalculateAge(DateTime birthDate, DateTime referenceDate)
        {
            int age = referenceDate.Year - birthDate.Year;
            if (birthDate.Date > referenceDate.Date.AddYears(-age))
            {
                age--;
            }
            return age;
        }

        public (bool Success, string Message) Register(AccountDTO account)
        {
            if (_dal.Exists(account.Username))
            {
                return (false, $"Tên đăng nhập '{account.Username}' đã được sử dụng.");
            }

            _dal.Insert(account);
            return (true, $"Đăng ký tài khoản '{account.Username}' thành công!");
        }
    }
}
