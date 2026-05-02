using hak_dal.Absract;
using hak_Model.Data;
using hak_veri.Concore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hak_dal.concoret
{

    public class QuestionTypeRepo : BaseRepository<SosyalDb, SMQuestionTypes>, IQuestionTypeRepo
    {
        public QuestionTypeRepo(SosyalDb _context) : base(_context)
        {
            context = _context;
        }

        public ResultMessage<ICollection<SMQuestionTypes>> SoruTipi()
        {
         
            return context.tipler.Where(x=>x.AktifMi==true)
                            .ToList() is ICollection<SMQuestionTypes> data
                   ? new ResultMessage<ICollection<SMQuestionTypes>> { BasariliMi = true, Data = data, Mesaj = "QuestionType listesi başarıyla getirildi." }
                   : new ResultMessage<ICollection<SMQuestionTypes>>
                   {
                       BasariliMi = false,
                       Data = null,
                       Mesaj = "Soru Tipi listesi bulunamadı."
                   };
        }
    }
}