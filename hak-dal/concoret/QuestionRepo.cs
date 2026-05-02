using hak_dal.Absract;
using hak_Model.Data;
using hak_veri.Concore;
using Microsoft.JScript;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace hak_dal.concoret
{
    public class QuestionRepo : BaseRepository<SosyalDb, SMQuestion>, ISMQuestionRepo
    {
        public QuestionRepo(SosyalDb _context) : base(_context)
        {
            context = _context;
        }

        public ResultMessage<ICollection<SMQuestion>> SoruGetir()
        {
            return context.sorular.Where(x => x.kullanan == x.kullanan)
                    .ToList() is ICollection<SMQuestion> data
                    ? new ResultMessage<ICollection<SMQuestion>> { BasariliMi = true, Data = data, Mesaj = "Soru listesi başarıyla getirildi." }
                    : new ResultMessage<ICollection<SMQuestion>> { BasariliMi = false, Data = null, Mesaj = "Soru listesi bulunamadı." };
        }
       
    }
}