using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TraSuaDamTra.Models
{
    [Table("UserDB")]
    public class UserDB
    {
        [Key]
        [StringLength(50)]
        public string Account { get; set; }

        [Required]
        [StringLength(50)]
        public string Password { get; set; }

        [Required]
        [StringLength(100)]
        public string UserName { get; set; }

        public int Age { get; set; }
        public string IsNewlyAccount { get; set; }
        public string IsActivated { get; set; }
        public string IsDeleted { get; set; }
    }
}
