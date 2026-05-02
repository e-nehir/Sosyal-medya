using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hak_Model.Data
{
public class Enum
    {
        public enum durum
        {
            Beklemede = 1,
            ListeyeAlindi = 2,
           Cevaplandi = 3,
           iletildi=4,
           Ulasilamadi=5

        }
        public enum yetki
        {
            admin=1,

            yazar=2,

            kullanici=3

        }

    }
}
