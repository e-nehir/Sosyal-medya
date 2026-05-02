using hak_dal.Absract;
using hak_Model.Data;
using hak_veri.Concore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace hak_dal.concoret
{
    public class SMQuestionPlatformRepo : BaseRepository<SosyalDb, SMQuestionPlatform>, IQuestionPlatformRepo
    {
        public SMQuestionPlatformRepo(SosyalDb _context) : base(_context)
        {
            context = _context;
        }

        public ResultMessage<ICollection<SMQuestionPlatform>> SoruListe()
        {
            return context.kategoriler.Where(x => x.AktifMi == true)
                             .ToList() is ICollection<SMQuestionPlatform> data
                    ? new ResultMessage<ICollection<SMQuestionPlatform>> { BasariliMi = true, Data = data, Mesaj = "QuestionPlatform listesi başarıyla getirildi." }
                    : new ResultMessage<ICollection<SMQuestionPlatform>>
                    {
                        BasariliMi = false,
                        Data = null,
                        Mesaj = "QuestionPlatform listesi bulunamadı."
                    };
        }
    }
      
    }
