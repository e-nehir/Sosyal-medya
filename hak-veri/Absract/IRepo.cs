using hak_veri.Concore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace hak_veri.Absract
{
    public interface IRepo<T> where T : class, new()
    {
        ResultMessage<T> Add(T data);
        ResultMessage<T> Update(T data);
        ResultMessage<T> Delete(int id);
        ResultMessage<T> SoftDelete(int id);
        ResultMessage<ICollection<T>> GetAll(Expression<Func<T, bool>> filter = null);
        ResultMessage<T> Get(Expression<Func<T, bool>> filter);
    }
}
