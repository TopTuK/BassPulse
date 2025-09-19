using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BassPulse.AppDomain.Models.UserProfile
{
    public interface IUserProfile
    {
        int Id { get; }
        string FirstName { get; }
        string LastName { get; }

        [EmailAddress]
        string Email { get; }

        AccountType AccountType { get; }

        DateTime CreatedDate { get; }
    }
}
