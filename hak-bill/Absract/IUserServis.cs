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
    public interface IUserServis
    {
        ResultMessage<User> Add(User data);
        ResultMessage<User> Update(User data);
        ResultMessage<User> SoftDelete(int id);
        ResultMessage<User> Delete(int id);
        ResultMessage<User> GetById(int id);
        ResultMessage<ICollection<User>> GetAll(Expression<Func<User, bool>> filter = null);
    }
}
