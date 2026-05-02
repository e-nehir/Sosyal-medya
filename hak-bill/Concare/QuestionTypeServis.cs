using hak_bill.Absract;
using hak_dal.Absract;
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

    public class QuestionTypeServis : ISMQuestionTypesServis
    {
        private readonly IQuestionTypeRepo repository;
        public QuestionTypeServis(IQuestionTypeRepo _repository) // Corrected constructor name
        {
            repository = _repository;
        }

        public ResultMessage<SMQuestionTypes> Add(SMQuestionTypes data)
        {
           return repository.Add(data);
        }

        public ResultMessage<SMQuestionTypes> Delete(int id)
        {
            return repository.Delete(id);
        }

        public ResultMessage<ICollection<SMQuestionTypes>> GetAll(Expression<Func<SMQuestionTypes, bool>> filter = null)
        {
           return repository.GetAll(filter);
        }

        public ResultMessage<SMQuestionTypes> GetById(int id)
        {
            return repository.Get(x=>x.Id==id);
        }

        public ResultMessage<SMQuestionTypes> SoftDelete(int id)
        {
           return repository.SoftDelete(id);
        }

        public ResultMessage<SMQuestionTypes> Update(SMQuestionTypes data)
        {
          return repository.Update(data);
        }
    }
}