using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hak_Model.Data
{
    public class Base
    {
       public int Id { get; set; }
        public bool AktifMi { get; set; }
        public DateTime KTarih { get; set; }
        public DateTime? DTarih { get; set; }
       
    }
}
