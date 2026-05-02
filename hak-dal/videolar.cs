namespace hak_dal
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("videolar")]
    public partial class videolar
    {
        public int Id { get; set; }

        public bool SilinsinMi { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime KTarih { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? DTarih { get; set; }

        public string Ad { get; set; }

        public string Goruntu { get; set; }

        public string Ses { get; set; }

        public string Sure { get; set; }

        public int KategoriId { get; set; }

        public int KullaniciId { get; set; }

        public string Logo { get; set; }

        public int KKullaniciId { get; set; }

        public int DKullaniciId { get; set; }

        public virtual kategoriler kategoriler { get; set; }

        public virtual kullanicilar kullanicilar { get; set; }
    }
}
