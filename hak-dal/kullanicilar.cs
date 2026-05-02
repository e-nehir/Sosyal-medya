namespace hak_dal
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("kullanicilar")]
    public partial class kullanicilar
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public kullanicilar()
        {
            videolar = new HashSet<videolar>();
        }

        public int Id { get; set; }

        public bool SilinsinMi { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime KTarih { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? DTarih { get; set; }

        public string Ad { get; set; }

        public string yetki { get; set; }

        public string Sifre { get; set; }

        public string eMail { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<videolar> videolar { get; set; }
    }
}
