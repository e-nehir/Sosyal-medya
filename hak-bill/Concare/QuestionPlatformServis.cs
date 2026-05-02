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
    public class QuestionPlatformServis : ISMQuestionPlatformServis
    {
        private readonly IQuestionPlatformRepo repository;

        public QuestionPlatformServis(IQuestionPlatformRepo _repository) // Corrected constructor name
        {
            repository = _repository;
        }
        public ResultMessage<SMQuestionPlatform> Add(SMQuestionPlatform data)
        {
          return  repository.Add(data);
        }

        public ResultMessage<SMQuestionPlatform> Delete(int id)
        {
         return   repository.Delete(id);
        }

        public ResultMessage<ICollection<SMQuestionPlatform>> GetAll(Expression<Func<SMQuestionPlatform, bool>> filter = null)
        {
            return repository.GetAll(filter);
        }

        public ResultMessage<SMQuestionPlatform> GetById(int id)
        {
            return repository.Get(x => x.Id == id);
        }

        public ResultMessage<SMQuestionPlatform> SoftDelete(int id)
        {
           return repository.SoftDelete(id);
        }

        public ResultMessage<SMQuestionPlatform> Update(SMQuestionPlatform data)
        {
            return repository.Update(data);
        }
    }
}