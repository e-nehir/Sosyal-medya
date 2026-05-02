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
    public class UserRepo : BaseRepository<SosyalDb, User>, IUserRepo
    {
        public UserRepo(SosyalDb _context) : base(_context)
        {
            context = _context;
        }

        public ResultMessage<User> KullaniciGetir(string sifre, string eposta)
        {
            return context.kullanicilar
                .Where(x => x.Password == sifre && x.EMail == eposta)
                .Select(x => new ResultMessage<User>
                {
                    BasariliMi = true,
                    Data = x,
                    Mesaj = "Kullanıcı başarıyla getirildi."
                })
                .FirstOrDefault() ?? new ResultMessage<User>
                {
                    BasariliMi = false,
                    Data = null,
                    Mesaj = "Kullanıcı bulunamadı."
                };
        }

        public ResultMessage<ICollection<User>> Kullanicilar()
        {
            return context.kullanicilar.Where(x => x.AktifMi == true)

                .ToList() is ICollection<User> data
                ? new ResultMessage<ICollection<User>> { BasariliMi = true, Data = data, Mesaj = "Kullanıcı listesi başarıyla getirildi." }
                : new ResultMessage<ICollection<User>>
                {
                    BasariliMi = false,
                    Data = null,
                    Mesaj = "Kullanıcı listesi bulunamadı."
                };
                }
    }
}
