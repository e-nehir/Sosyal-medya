using hak_veri.Concore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace hak_bill.Absract
{
    public interface IUnitOfWork : IDisposable
    {
        ISMQuestionPlatformServis Kategoris { get; }
        ISMQuestionServis sorulars { get; }
        ISMQuestionTypesServis sorutips { get; }
        IUserServis kullanicis { get; }


        ResultMessage<int> SaveChanges();
    }
}
