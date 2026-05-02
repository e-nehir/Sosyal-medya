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
   public interface ISMQuestionServis
    {
        ResultMessage<SMQuestion> Add(SMQuestion data);
        ResultMessage<SMQuestion> Update(SMQuestion data);
        ResultMessage<SMQuestion> SoftDelete(int id);
        ResultMessage<SMQuestion> Delete(int id);
        ResultMessage<SMQuestion> GetById(int id);
        ResultMessage<ICollection<SMQuestion>> GetAll(Expression<Func<SMQuestion, bool>> filter = null);
    }
}
