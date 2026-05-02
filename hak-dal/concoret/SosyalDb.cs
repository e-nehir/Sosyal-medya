using hak_Model.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace hak_dal.concoret
{
    public class SosyalDb : DbContext
    {
        public SosyalDb() { }
        public SosyalDb(DbContextOptions<SosyalDb> options) : base(options)
        {
        }
        
        public DbSet<SMQuestionPlatform> kategoriler { get; set; }
        public DbSet<User> kullanicilar { get; set; }
        public DbSet<SMQuestion> sorular { get; set; }
        public DbSet<SMQuestionTypes> tipler { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)/* Data Source = DESKTOP - FUSUN26\NEHIR; Initial Catalog = HakDb; Integrated Security = True; Encrypt = False*/
            {
                optionsBuilder.UseSqlServer("Data Source=DESKTOP-FUSUN26\\NEHIR;Initial Catalog=SosyalDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
            }
            base.OnConfiguring(optionsBuilder);
        }
    }
   

}