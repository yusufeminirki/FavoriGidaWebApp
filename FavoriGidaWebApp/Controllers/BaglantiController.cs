using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.SqlClient;
using FavoriGidaWebApp.Models;

namespace FavoriGidaWebApp.Controllers
{
    public class BaglantiController : Controller
    {
        string connStr = "Data Source=YUSUF;Initial Catalog=FavoriGida;Integrated Security=True;";
        //   string connStr = "Server=RAPOR;Database=FVRRAPORDB_yedek;User Id=DATAUP;Password=dataset01;Encrypt=True;TrustServerCertificate=True;";

        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Index(BaglantiModel model)
        {
            if (ModelState.IsValid)
            {
                //string connStr = "Data Source=YUSUF;Initial Catalog=FavoriGida;Integrated Security=True;";
                string connStr = "Server=RAPOR;Database=FVRRAPORDB_yedek;User Id=DATAUP;Password=dataset01;Encrypt=True;TrustServerCertificate=True;";
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = "INSERT INTO TBLBaglanti (UnFirmasi, UnStok, Adet, Fiyati, Tarihi) VALUES (@UnFirmasi, @UnStok, @Adet, @Fiyati, @Tarihi)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UnFirmasi", model.UnFirmasi);
                        cmd.Parameters.AddWithValue("@UnStok", model.UnStok);
                        cmd.Parameters.AddWithValue("@Adet", model.Adet);
                        cmd.Parameters.AddWithValue("@Fiyati", model.Fiyati);
                        cmd.Parameters.AddWithValue("@Tarihi", model.Tarihi);

                        try
                        {
                            con.Open();
                            cmd.ExecuteNonQuery();

                            // ARTIK SAYFA YENİLEMİYORUZ, ARKA PLANA BİLGİ GÖNDERİYORUZ
                            return Json(new { basarili = true, mesaj = "Kayıt başarıyla tamamlandı!" });
                        }
                        catch (Exception ex)
                        {
                            return Json(new { basarili = false, mesaj = "Hata oluştu: " + ex.Message });
                        }
                    }
                }
            }

            return Json(new { basarili = false, mesaj = "Lütfen tüm alanları doldurun." });
        }
    }
}
