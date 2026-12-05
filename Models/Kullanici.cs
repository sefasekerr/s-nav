using System.ComponentModel.DataAnnotations;

namespace sınav.Models
{
    public class Kullanici
    {
        public int Kod { get; set; } 
        [Key]
        public int Id { get; set; } 
        public bool Durum { get; set; } 
        [Required]
        [MaxLength(50)]
        public string Email { get; set; } = string.Empty;
        [Required]
        [MaxLength(250)]
        public string SifreHash { get; set; } = string.Empty;
    }
}
