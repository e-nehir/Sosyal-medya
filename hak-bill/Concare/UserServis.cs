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
    public class UserServis : IUserServis
    {
        private readonly IUserRepo repository;

        public UserServis(IUserRepo _repository) // Corrected constructor name
        {
            repository = _repository;
        }

        public ResultMessage<User> Add(User data)
        {
          return repository.Add(data);
        }

        public ResultMessage<User> Delete(int id)
        {
         return repository.Delete(id);
        }

        public ResultMessage<ICollection<User>> GetAll(Expression<Func<User, bool>> filter = null)
        {
            return repository.GetAll(filter);
        }

        public ResultMessage<User> GetById(int id)
        {
            return repository.Get(x => x.Id == id);
        }

        public ResultMessage<User> SoftDelete(int id)
        {
           return repository.SoftDelete(id);
        }

        public ResultMessage<User> Update(User data)
        {
            return repository.Update(data);
        }
    }

}