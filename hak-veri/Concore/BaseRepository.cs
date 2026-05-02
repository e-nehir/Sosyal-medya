using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

using hak_veri.Absract;
namespace hak_veri.Concore
{
    

public class BaseRepository<TContext, T> : IRepo<T>
                  where T : class,  new()
                  where TContext : DbContext
    {
        protected TContext context;

        public BaseRepository(TContext _context)
        {
            context = _context;
        }

        public ResultMessage<T> Add(T data)
        {
            try
            {
                context.Add(data);
                context.SaveChanges();
                return new ResultMessage<T>
                {
                    BasariliMi = true,
                    Data = data,
                    Mesaj = "Veri başarıyla eklendi."
                };
            }
            catch (Exception ex)
            {
                return new ResultMessage<T>
                {
                    BasariliMi = false,
                    Data = null,
                    Mesaj = $"Ekleme işlemi başarısız: {ex.Message}"
                };
            }
        }

        public ResultMessage<T> Delete(int id)
        {
            try
            {
                var data = context.Set<T>().Find(id);
                if (data == null)
                {
                    return new ResultMessage<T>
                    {
                        BasariliMi = false,
                        Data = null,
                        Mesaj = "Kayıt bulunamadı."
                    };
                }
                context.Remove(data);
                context.SaveChanges();
                return new ResultMessage<T>
                {
                    BasariliMi = true,
                    Data = data,
                    Mesaj = "Kayıt başarıyla silindi."
                };
            }
            catch (Exception ex)
            {
                return new ResultMessage<T>
                {
                    BasariliMi = false,
                    Data = null,
                    Mesaj = ex.Message
                };
            }
        }

        public ResultMessage<T> SoftDelete(int id)
        {
            try
            {
                var data = context.Set<T>().Find(id);
                if (data == null)
                {
                    return new ResultMessage<T>
                    {
                        BasariliMi = false,
                        Data = null,
                        Mesaj = "Kayıt bulunamadı."
                    };
                }
              
                context.Update(data);
                context.SaveChanges();
                return new ResultMessage<T>
                {
                    BasariliMi = true,
                    Data = data,
                    Mesaj = "Kayıt başarıyla silindi."
                };
            }
            catch (Exception ex)
            {
                return new ResultMessage<T>
                {
                    BasariliMi = false,
                    Data = null,
                    Mesaj = ex.Message
                };
            }
        }

        public ResultMessage<T> Update(T data)
        {
            try
            {
                context.Update(data);
                context.SaveChanges();
                return new ResultMessage<T>
                {
                    BasariliMi = true,
                    Data = data,
                    Mesaj = "Kayıt başarıyla güncellendi."
                };
            }
            catch (Exception ex)
            {
                return new ResultMessage<T>
                {
                    BasariliMi = false,
                    Data = null,
                    Mesaj = ex.Message
                };
            }
        }

        public ResultMessage<T> Get(Expression<Func<T, bool>> filter)
        {
            try
            {
                var entity = context.Set<T>().FirstOrDefault(filter);
                if (entity != null)
                {
                    return new ResultMessage<T>
                    {
                        BasariliMi = true,
                        Data = entity,
                        Mesaj = "Veri başarıyla getirildi."
                    };
                }
                return new ResultMessage<T>
                {
                    BasariliMi = false,
                    Data = null,
                    Mesaj = "Veri bulunamadı."
                };
            }
            catch (Exception ex)
            {
                return new ResultMessage<T>
                {
                    BasariliMi = false,
                    Data = null,
                    Mesaj = $"Getirme işlemi başarısız: {ex.Message}"
                };
            }
        }

        public ResultMessage<ICollection<T>> GetAll(Expression<Func<T, bool>> filter = null)
        {
            try
            {
                var data = filter != null
                    ? context.Set<T>().Where(filter).ToList()
                    : context.Set<T>().ToList();

                return new ResultMessage<ICollection<T>>
                {
                    BasariliMi = true,
                    Data = data,
                    Mesaj = "Veriler başarıyla getirildi."
                };
            }
            catch (Exception ex)
            {
                return new ResultMessage<ICollection<T>>
                {
                    BasariliMi = false,
                    Data = null,
                    Mesaj = $"Getirme işlemi başarısız: {ex.Message}"
                };
            }
        }
    }
}
