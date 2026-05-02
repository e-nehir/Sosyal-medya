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
    public interface IQuestionPlatformRepo : IRepo<SMQuestionPlatform>
    {

     ResultMessage<ICollection<SMQuestionPlatform>> SoruListe();
    }
}
