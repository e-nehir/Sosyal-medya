using hak_veri.Absract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace hak_Model.Data
{
    public class User :Base
    {
       
        public string Name { get; set; }
        public string EMail { get; set; }
        public string Password { get; set; }
        public Enum.yetki yetkiler { get; set; } // Fixed naming rule violation  
    
    }
}


