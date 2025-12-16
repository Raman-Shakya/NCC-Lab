using System.ComponentModel.DataAnnotations;

namespace NCCLab3.Models
{
    public class Contacts
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        [MaxLength(200)]
        public string Message { get; set; } = string.Empty;
    }
}
