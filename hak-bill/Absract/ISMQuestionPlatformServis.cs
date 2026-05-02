using hak_Model.Data;
using hak_veri.Concore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace hak_bill.Absract
{
   public interface ISMQuestionPlatformServis
    {
        ResultMessage<SMQuestionPlatform> Add(SMQuestionPlatform data);
        ResultMessage<SMQuestionPlatform> Update(SMQuestionPlatform data);
        ResultMessage<SMQuestionPlatform> SoftDelete(int id);
        ResultMessage<SMQuestionPlatform> Delete(int id);
        ResultMessage<SMQuestionPlatform> GetById(int id);
        ResultMessage<ICollection<SMQuestionPlatform>> GetAll(Expression<Func<SMQuestionPlatform, bool>> filter = null);
    }
}
