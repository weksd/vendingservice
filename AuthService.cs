using System.Linq;
using VendingFranchiser.Data;
using VendingFranchiser.Models;

namespace VendingFranchiser.Services
{
    public class AuthService
    {
        public User Login(string email, string password)
        {
            using var context = new AppDbContext();
            var user = context.Users.FirstOrDefault(u => u.Email == email && u.IsActive);

            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return null;

            return user;
        }
    }
}