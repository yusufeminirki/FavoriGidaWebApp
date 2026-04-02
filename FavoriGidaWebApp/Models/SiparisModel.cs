using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FavoriGidaWebApp.Models
{
    public class SiparisModel
    {
        public string SiparisTuru { get; set; }
        public string SiparisNo { get; set; } // Otomatik hesaplanan gizli input'tan gelecek
        public DateTime SiparisTarihi { get; set; }
        public string BSAdi { get; set; }
        public string UnSorumlulari { get; set; }
        public string Adres { get; set; }
        public string UreticiAdi { get; set; }
        public string TuketiciAdi { get; set; }
        public string NetsisStokKarsiligi { get; set; }
        public decimal AlisFiyati { get; set; }
        public decimal SatisFiyati { get; set; }
        public int Miktar { get; set; }
        public string Vade { get; set; }
        public string UnFirmasiStokAdi { get; set; }

        ///////////////////
        ///// YENİ EKLENENLER
        public string Durum { get; set; }
        public string SiparisNotu { get; set; }
        // Diğer özelliklerin altına ekle:
        public DateTime? SonDegistirmeTarihi { get; set; }


        public string NakliyeDurumu { get; set; }
        public string NakliyeDetayi { get; set; }
        public string FotografYolu { get; set; }




        public DateTime? TeslimTarihi { get; set; }
        public DateTime? FaturaTarihi { get; set; }
        public string FaturaNo { get; set; }
        public DateTime? OdemeTarihi { get; set; }
        public int? TeslimAdedi { get; set; }
    }
}