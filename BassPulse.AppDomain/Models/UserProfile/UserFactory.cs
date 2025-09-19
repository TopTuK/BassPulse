using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BassPulse.AppDomain.Models.UserProfile
{
    public static class UserFactory
    {
        private class User : IUserProfile
        {
            public int Id { get; }
            public string FirstName { get; }
            public string LastName { get; }
            public string Email { get; }
            public AccountType AccountType { get; }
            public DateTime CreatedDate { get; }

            public User(
                int id,
                string firstName,
                string lastName,
                string email,
                AccountType accountType,
                DateTime createdDate)
            {
                Id = id;
                FirstName = firstName;
                LastName = lastName;
                Email = email;
                AccountType = accountType;
                CreatedDate = createdDate;
            }
        } // User class

        public static IUserProfile CreateUser(int id, string firstName, string lastName, string email,
            AccountType accountType, DateTime? createdDate = null)
        {
            return new User(id, firstName, lastName, email, accountType, createdDate ?? DateTime.UtcNow);
        }
    }
}
