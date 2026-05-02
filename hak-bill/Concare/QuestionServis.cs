using hak_bill.Absract;
using hak_dal.Absract;
using hak_dal.concoret;
using hak_Model.Data;
using hak_veri.Concore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace hak_bill.Concare
{
    public class QuestionServis : ISMQuestionServis
    {
        private readonly ISMQuestionRepo repository;

        public QuestionServis(ISMQuestionRepo _repository) // Corrected constructor name
        {
            repository = _repository;
        }

        public ResultMessage<SMQuestion> Add(SMQuestion data)
        {
          return repository.Add(data);
        }

        public ResultMessage<SMQuestion> Delete(int id)
        {
            return repository.Delete(id);
        }

        public ResultMessage<ICollection<SMQuestion>> GetAll(Expression<Func<SMQuestion, bool>> filter = null)
        {
           return repository.GetAll(filter);
        }

        public ResultMessage<SMQuestion> GetById(int id)
        {
            return repository.Get(x => x.Id == id);
        }

        public ResultMessage<SMQuestion> SoftDelete(int id)
        {
            return repository.SoftDelete(id);
        }

        public ResultMessage<SMQuestion> Update(SMQuestion data)
        {
          return repository.Update(data);
        }
    }
}
