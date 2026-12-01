using QuanLy.Data;
using QuanLy.Models;
using System.Collections.Generic;
using System.Linq;

namespace QuanLy.Services
{
    public class Authentication
    {
        private readonly List<User> _defaultUsers = new()
        {
            new User
            {
                Username = "clerk01",
                Password = "123",
                Role = UserRole.Clerk
            },
            new User
            {
                Username = "customer01",
                Password = "123",
                Role = UserRole.Customer
            }
        };

        public User? Login(string username, string password)
        {
            using (var context = new AppDbContext())
            {
                var dbUser = context.Users.FirstOrDefault(u =>
                    u.Username == username &&
                    u.Password == password);

                if (dbUser != null)
                    return dbUser;
            }

            return _defaultUsers.FirstOrDefault(u =>
                u.Username == username &&
                u.Password == password);
        }
    }
}