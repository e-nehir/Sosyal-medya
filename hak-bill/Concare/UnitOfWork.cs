using hak_bill.Absract;
using hak_dal;
using hak_dal.Absract;
using hak_dal.concoret;
using hak_veri.Concore;
using System;


namespace hak_bill.Concare
{

    public class UnitOfWork : IUnitOfWork
    {
        private readonly SosyalDb context;
        private ISMQuestionPlatformServis kategori;
        private ISMQuestionServis sorular;
        private ISMQuestionTypesServis sorutip;
        private IUserServis Kullanici;

        public UnitOfWork(SosyalDb _context)
        {
            context = _context;
        }

        public ISMQuestionPlatformServis Kategoris => kategori ?? (kategori = new QuestionPlatformServis(new SMQuestionPlatformRepo(context)));

        public ISMQuestionServis sorulars => sorular ?? (sorular = new QuestionServis(new QuestionRepo(context)));
        public ISMQuestionTypesServis sorutips => sorutip ?? (sorutip = new QuestionTypeServis(new QuestionTypeRepo(context)));
        
        public IUserServis kullanicis => Kullanici ?? (Kullanici = new UserServis(new UserRepo(context)));
        //IUnitOfWork sınıfında  tek isim özelliğini ekleyin
        // UnitOfWork sınıfında çift isim özelliğini ekleyin.
        public void Dispose()
        {
            context.Dispose(); // Implement Dispose to properly release resources
        }

        public ResultMessage<int> SaveChanges()
        {
            try
            {
                int result = context.SaveChanges(); // Ensure HakDb inherits from DbContext
                return new ResultMessage<int> { BasariliMi = true, Data = result, Mesaj = "İşlem başarılı." };
            }
            catch (Exception ex)
            {
                return new ResultMessage<int> { BasariliMi = false, Data = -1, Mesaj = ex.Message };
            }
        }
    }
}
