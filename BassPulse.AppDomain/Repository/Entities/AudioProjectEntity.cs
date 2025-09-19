using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BassPulse.AppDomain.Repository.Entities
{
    [Table("AudioProjects")]
    public class AudioProjectEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required] // Grain Id (GUID)
        public required string ProjectId { get; set; } = Guid.NewGuid().ToString("N");

        [Required]
        public required string Title { get; set; }

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Today;

        [Required]
        public required string FileName { get; set; }

        [Required]
        public required string FilePath { get; set; }

        [Required]
        public required string WebPath { get; set; }

        public int UserId { get; set; }
        public UserProfileEntity User { get; set; } = null!;
    }
}
