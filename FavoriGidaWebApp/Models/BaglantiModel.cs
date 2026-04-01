using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FavoriGidaWebApp.Models
{
    public class BaglantiModel
    {
        public int Id { get; set; } // Veritabanı birincil anahtarı (Primary Key)
        public string UnFirmasi { get; set; }
        public string UnStok { get; set; }
        public int Adet { get; set; }
        public decimal Fiyati { get; set; }
        public DateTime Tarihi { get; set; }
    }
}