using System.ComponentModel.DataAnnotations;
using Enum = hak_Model.Data.Enum;
namespace Sosyal.Models
{
    public class KayitModel
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string EMail { get; set; }
        public Enum.yetki yetkiler { get; set; }
    }
}
