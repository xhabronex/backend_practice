using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestProject.Item
{
    [Table("users")]
    public class testItem
    {
        public int id {  get; set; }
        [Required]
        [EmailAddress]
        public string email { get; set; } = string.Empty;
        [Required]
        public string password_hash { get; set; } = string.Empty;
    }
}
