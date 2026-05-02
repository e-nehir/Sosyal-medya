namespace hak_Model.Data
{
    public class Video : Base
    {
        public string Ad { get; set; }
        public string Goruntu { get; set; }
        public string Ses { get; set; }
        public string Sure { get; set; }
        public int KategoriId { get; set; }
        public virtual Kategori kategorisi { get; set; }
        public int KullaniciId { get; set; }
        public virtual Kullanici kullanan { get; set; }
        public string Logo { get; set; }
        public int KKullaniciId { get; set; }
        public int DKullaniciId { get; set; }
        public Enum.durum hali;
    }
}
