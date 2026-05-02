using System.ComponentModel.DataAnnotations;

namespace Sosyal.Models
{
    public class GirisModel
    {
        [Required]
        public string EMail { get; set; } 
        [Required]
        public string Password { get; set; }
       
       
    }
}
