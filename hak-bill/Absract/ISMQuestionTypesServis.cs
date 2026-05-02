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
    public interface ISMQuestionTypesServis
    {
        ResultMessage<SMQuestionTypes> Add(SMQuestionTypes data);
        ResultMessage<SMQuestionTypes> Update(SMQuestionTypes data);
        ResultMessage<SMQuestionTypes> SoftDelete(int id);
        ResultMessage<SMQuestionTypes> Delete(int id);
        ResultMessage<SMQuestionTypes> GetById(int id);
        ResultMessage<ICollection<SMQuestionTypes>> GetAll(Expression<Func<SMQuestionTypes, bool>> filter = null);
    }
}
