using BassPulse.AppDomain.Models.UserProfile;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BassPulse.AppDomain.Repository.Entities
{
    [Table("UserProfiles")]
    public class UserProfileEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public required string Email { get; set; }

        [Required]
        public required string FirstName { get; set; }
        [Required]
        public required string LastName { get; set; }

        public AccountType AccountType { get; set; } = AccountType.Free;

        public DateTime CreatedDate { get; set; } = DateTime.Now.Date;

        public ICollection<AudioProjectEntity> AudioProjects { get; set; } = new HashSet<AudioProjectEntity>();
    }
}
