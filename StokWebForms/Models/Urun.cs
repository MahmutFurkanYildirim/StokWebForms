using System;

namespace StokWebForms.Models
{
    public class Urun
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public int KategoriId { get; set; }
        public string KategoriAdi { get; set; }
        public decimal Fiyat { get; set; }
        public int StokMiktari { get; set; }
        public DateTime EklenmeTarihi { get; set; }
    }
}