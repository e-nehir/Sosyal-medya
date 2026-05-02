using hak_Model.Data;
using hak_veri.Absract;
using hak_veri.Concore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hak_dal.Absract
{
    public interface IUserRepo : IRepo<User>
    {
    ResultMessage<ICollection<User>> Kullanicilar();
     ResultMessage<User> KullaniciGetir(string sifre, string eposta);
    }
}
