using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.Mvc;
using FavoriGidaWebApp.Models;
using System.IO;
using System.Web;
using System.Net;
using System.Net.Mail;
using System.IO;
namespace FavoriGidaWebApp.Controllers
{
    public class SiparislerController : Controller
    {
        string connStr = "Data Source=YUSUF;Initial Catalog=FavoriGida;Integrated Security=True;";
        //string connStr = "Server=RAPOR;Database=FVRRAPORDB_yedek;User Id=DATAUP;Password=dataset01;Encrypt=True;TrustServerCertificate=True;";

        public ActionResult Index()
        {
            List<SiparisModel> siparisler = new List<SiparisModel>();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM Siparisler ORDER BY Id DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            siparisler.Add(new SiparisModel
                            {
                                SiparisNo = reader["SiparisNo"] != DBNull.Value ? reader["SiparisNo"].ToString() : "",
                                SiparisTuru = reader["SiparisTuru"] != DBNull.Value ? reader["SiparisTuru"].ToString() : "",
                                BSAdi = reader["BSAdi"] != DBNull.Value ? reader["BSAdi"].ToString() : "",
                                UnSorumlulari = reader["UnSorumlulari"] != DBNull.Value ? reader["UnSorumlulari"].ToString() : "",
                                Adres = reader["Adres"] != DBNull.Value ? reader["Adres"].ToString() : "",
                                UreticiAdi = reader["UreticiAdi"] != DBNull.Value ? reader["UreticiAdi"].ToString() : "",
                                // Eğer veritabanında TuketiciAdi da varsa onu da ekle
                                TuketiciAdi = reader["TuketiciAdi"] != DBNull.Value ? reader["TuketiciAdi"].ToString() : "",
                                NetsisStokKarsiligi = reader["NetsisStokKarsiligi"] != DBNull.Value ? reader["NetsisStokKarsiligi"].ToString() : "",
                                Vade = reader["Vade"] != DBNull.Value ? reader["Vade"].ToString() : "",
                                UnFirmasiStokAdi = reader["UnFirmasiStokAdi"] != DBNull.Value ? reader["UnFirmasiStokAdi"].ToString() : "",

                                Miktar = reader["Miktar"] != DBNull.Value ? Convert.ToInt32(reader["Miktar"]) : 0,
                                AlisFiyati = reader["AlisFiyati"] != DBNull.Value ? Convert.ToDecimal(reader["AlisFiyati"]) : 0,
                                SatisFiyati = reader["SatisFiyati"] != DBNull.Value ? Convert.ToDecimal(reader["SatisFiyati"]) : 0,
                                SiparisTarihi = reader["SiparisTarihi"] != DBNull.Value ? Convert.ToDateTime(reader["SiparisTarihi"]) : DateTime.Now,

                                Durum = reader["Durum"] != DBNull.Value ? reader["Durum"].ToString() : "Bekliyor",
                                SiparisNotu = reader["SiparisNotu"] != DBNull.Value ? reader["SiparisNotu"].ToString() : "",
                                SonDegistirmeTarihi = reader["SonDegistirmeTarihi"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["SonDegistirmeTarihi"]) : null,

                                // İŞTE EKSİK OLAN VE PDF'İN "YOK" YAZMASINA SEBEP OLAN KISIM BURASI KANKA:
                                NakliyeDurumu = reader["NakliyeDurumu"] != DBNull.Value ? reader["NakliyeDurumu"].ToString() : "Yok",
                                NakliyeDetayi = reader["NakliyeDetayi"] != DBNull.Value ? reader["NakliyeDetayi"].ToString() : ""
                            });
                        }
                    }

                }
            }
            return View(siparisler);
        }

        private void DoldurBsList()
        {
            List<SelectListItem> liste = new List<SelectListItem>();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT DISTINCT BSAdi FROM Siparisler WHERE BSAdi IS NOT NULL AND BSAdi <> '' ORDER BY BSAdi";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            liste.Add(new SelectListItem
                            {
                                Value = reader["BSAdi"].ToString(),
                                Text = reader["BSAdi"].ToString()
                            });
                        }
                    }
                }
            }

            ViewBag.BSList = liste;
        }

        private void DoldurUnSorumlulari()
        {
            List<SelectListItem> liste = new List<SelectListItem>();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT DISTINCT UnSorumlulari FROM Siparisler WHERE UnSorumlulari IS NOT NULL AND UnSorumlulari <> '' ORDER BY UnSorumlulari";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            liste.Add(new SelectListItem
                            {
                                Value = reader["UnSorumlulari"].ToString(),
                                Text = reader["UnSorumlulari"].ToString()
                            });
                        }
                    }
                }
            }

            ViewBag.UnSorumlulari = liste;
        }

        private void DoldurUreticiler()
        {
            List<SelectListItem> liste = new List<SelectListItem>();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT DISTINCT UreticiAdi FROM Siparisler WHERE UreticiAdi IS NOT NULL AND UreticiAdi <> '' ORDER BY UreticiAdi";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            liste.Add(new SelectListItem
                            {
                                Value = reader["UreticiAdi"].ToString(),
                                Text = reader["UreticiAdi"].ToString()
                            });
                        }
                    }
                }
            }

            ViewBag.Ureticiler = liste;
        }

        private void DoldurTuketiciler()
        {
            List<SelectListItem> liste = new List<SelectListItem>();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT DISTINCT TuketiciAdi FROM Siparisler WHERE TuketiciAdi IS NOT NULL AND TuketiciAdi <> '' ORDER BY TuketiciAdi";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            liste.Add(new SelectListItem
                            {
                                Value = reader["TuketiciAdi"].ToString(),
                                Text = reader["TuketiciAdi"].ToString()
                            });
                        }
                    }
                }
            }

            ViewBag.Tuketiciler = liste;
        }
        [HttpGet]
        public ActionResult Duzenle(string siparisNo)
        {
            if (string.IsNullOrEmpty(siparisNo))
                return RedirectToAction("Index");

            SiparisModel model = null;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM Siparisler WHERE SiparisNo = @SiparisNo";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@SiparisNo", siparisNo);
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            model = new SiparisModel
                            {
                                SiparisNo = reader["SiparisNo"] != DBNull.Value ? reader["SiparisNo"].ToString() : "",
                                SiparisTuru = reader["SiparisTuru"] != DBNull.Value ? reader["SiparisTuru"].ToString() : "",
                                SiparisTarihi = reader["SiparisTarihi"] != DBNull.Value ? Convert.ToDateTime(reader["SiparisTarihi"]) : DateTime.Now,

                                BSAdi = reader["BSAdi"] != DBNull.Value ? reader["BSAdi"].ToString() : "",
                                UnSorumlulari = reader["UnSorumlulari"] != DBNull.Value ? reader["UnSorumlulari"].ToString() : "",
                                Adres = reader["Adres"] != DBNull.Value ? reader["Adres"].ToString() : "",
                                UreticiAdi = reader["UreticiAdi"] != DBNull.Value ? reader["UreticiAdi"].ToString() : "",
                                TuketiciAdi = reader["TuketiciAdi"] != DBNull.Value ? reader["TuketiciAdi"].ToString() : "",
                                NetsisStokKarsiligi = reader["NetsisStokKarsiligi"] != DBNull.Value ? reader["NetsisStokKarsiligi"].ToString() : "",

                                AlisFiyati = reader["AlisFiyati"] != DBNull.Value ? Convert.ToDecimal(reader["AlisFiyati"]) : 0,
                                SatisFiyati = reader["SatisFiyati"] != DBNull.Value ? Convert.ToDecimal(reader["SatisFiyati"]) : 0,
                                Miktar = reader["Miktar"] != DBNull.Value ? Convert.ToInt32(reader["Miktar"]) : 0,

                                Vade = reader["Vade"] != DBNull.Value ? reader["Vade"].ToString() : "",
                                UnFirmasiStokAdi = reader["UnFirmasiStokAdi"] != DBNull.Value ? reader["UnFirmasiStokAdi"].ToString() : "",

                                Durum = reader["Durum"] != DBNull.Value ? reader["Durum"].ToString() : "",
                                SiparisNotu = reader["SiparisNotu"] != DBNull.Value ? reader["SiparisNotu"].ToString() : "",
                                SonDegistirmeTarihi = reader["SonDegistirmeTarihi"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["SonDegistirmeTarihi"]) : null,

                                NakliyeDurumu = reader["NakliyeDurumu"] != DBNull.Value ? reader["NakliyeDurumu"].ToString() : "",
                                NakliyeDetayi = reader["NakliyeDetayi"] != DBNull.Value ? reader["NakliyeDetayi"].ToString() : "",
                                FotografYolu = reader["FotografYolu"] != DBNull.Value ? reader["FotografYolu"].ToString() : "",

                                TeslimTarihi = reader["TeslimTarihi"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["TeslimTarihi"]) : null,
                                FaturaTarihi = reader["FaturaTarihi"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["FaturaTarihi"]) : null,
                                FaturaNo = reader["FaturaNo"] != DBNull.Value ? reader["FaturaNo"].ToString() : "",
                                OdemeTarihi = reader["OdemeTarihi"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["OdemeTarihi"]) : null,
                                TeslimAdedi = reader["TeslimAdedi"] != DBNull.Value ? (int?)Convert.ToInt32(reader["TeslimAdedi"]) : null
                            };
                        }
                    }
                }
            }

            if (model == null)
                return RedirectToAction("Index");

            DoldurBsList();
            DoldurUnSorumlulari();
            DoldurUreticiler();
            DoldurTuketiciler();

            return View(model);
        }


        [HttpPost]
        public JsonResult Guncelle(SiparisModel form, HttpPostedFileBase SiparisFotografi)
        {
            try
            {
                // SORUNUN ÇÖZÜMÜ: Ondalıklı sayıları (Nokta/Virgül) güvenli şekilde Decimal'e çevirmek için 
                // formdan (Request) ham string değerleri çekiyoruz.
                string alisFiyatiStr = Request.Form["AlisFiyati"];
                string satisFiyatiStr = Request.Form["SatisFiyati"];

                decimal alisFiyati = 0;
                decimal satisFiyati = 0;

                // Virgülleri noktaya veya noktaları virgüle çevirme karmaşasını önleyen güvenli Parse işlemi
                if (!string.IsNullOrEmpty(alisFiyatiStr))
                {
                    alisFiyatiStr = alisFiyatiStr.Replace(".", ",");
                    decimal.TryParse(alisFiyatiStr, out alisFiyati);
                }

                if (!string.IsNullOrEmpty(satisFiyatiStr))
                {
                    satisFiyatiStr = satisFiyatiStr.Replace(".", ",");
                    decimal.TryParse(satisFiyatiStr, out satisFiyati);
                }

                string fotoYolu = null;

                if (SiparisFotografi != null && SiparisFotografi.ContentLength > 0)
                {
                    var klasor = Server.MapPath("~/Uploads/");
                    if (!Directory.Exists(klasor))
                        Directory.CreateDirectory(klasor);

                    var dosyaAdi = form.SiparisNo + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + Path.GetExtension(SiparisFotografi.FileName);
                    var tamYol = Path.Combine(klasor, dosyaAdi);

                    SiparisFotografi.SaveAs(tamYol);
                    fotoYolu = "/Uploads/" + dosyaAdi;
                }

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = @"
UPDATE Siparisler SET
    BSAdi = @BSAdi,
    UnSorumlulari = @UnSorumlulari,
    Adres = @Adres,
    UreticiAdi = @UreticiAdi,
    TuketiciAdi = @TuketiciAdi,
    NetsisStokKarsiligi = @NetsisStokKarsiligi,
    AlisFiyati = @AlisFiyati,
    SatisFiyati = @SatisFiyati,
    Miktar = @Miktar,
    Vade = @Vade,
    UnFirmasiStokAdi = @UnFirmasiStokAdi,
    NakliyeDurumu = @NakliyeDurumu,
    NakliyeDetayi = @NakliyeDetayi,
    TeslimTarihi = @TeslimTarihi,
    FaturaTarihi = @FaturaTarihi,
    FaturaNo = @FaturaNo,
    OdemeTarihi = @OdemeTarihi,
    TeslimAdedi = @TeslimAdedi,
    Durum = @Durum,
    SiparisNotu = @SiparisNotu,
    SonDegistirmeTarihi = GETDATE()"
            + (fotoYolu != null ? ", FotografYolu = @FotografYolu " : " ")
            + @"WHERE SiparisNo = @SiparisNo";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@SiparisNo", form.SiparisNo);
                        cmd.Parameters.AddWithValue("@BSAdi", (object)form.BSAdi ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@UnSorumlulari", (object)form.UnSorumlulari ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Adres", (object)form.Adres ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@UreticiAdi", (object)form.UreticiAdi ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@TuketiciAdi", (object)form.TuketiciAdi ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@NetsisStokKarsiligi", (object)form.NetsisStokKarsiligi ?? DBNull.Value);

                        // YENİ: Güvenli parse edilmiş decimal değerleri yolluyoruz
                        cmd.Parameters.AddWithValue("@AlisFiyati", alisFiyati);
                        cmd.Parameters.AddWithValue("@SatisFiyati", satisFiyati);

                        cmd.Parameters.AddWithValue("@Miktar", form.Miktar);
                        cmd.Parameters.AddWithValue("@Vade", (object)form.Vade ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@UnFirmasiStokAdi", (object)form.UnFirmasiStokAdi ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@NakliyeDurumu", (object)form.NakliyeDurumu ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@NakliyeDetayi", (object)form.NakliyeDetayi ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@TeslimTarihi", (object)form.TeslimTarihi ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@FaturaTarihi", (object)form.FaturaTarihi ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@FaturaNo", (object)form.FaturaNo ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@OdemeTarihi", (object)form.OdemeTarihi ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@TeslimAdedi", (object)form.TeslimAdedi ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Durum", (object)form.Durum ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@SiparisNotu", (object)form.SiparisNotu ?? DBNull.Value);

                        if (fotoYolu != null)
                            cmd.Parameters.AddWithValue("@FotografYolu", fotoYolu);

                        con.Open();
                        int etkilenenSatir = cmd.ExecuteNonQuery();

                        if (etkilenenSatir == 0)
                        {
                            return Json(new { basarili = false, mesaj = "Güncellenecek kayıt bulunamadı." });
                        }
                    }
                }

                return Json(new { basarili = true, mesaj = "Sipariş başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                return Json(new { basarili = false, mesaj = ex.Message });
            }
        }

        //[HttpPost]
        //public JsonResult PdfMailGonder(string siparisNo, string tip, string pdfBase64)
        //{
        //    try
        //    {
        //        // 1. JavaScript'ten gelen Base64 formatındaki PDF verisini Byte dizisine çeviriyoruz
        //        byte[] pdfBytes = Convert.FromBase64String(pdfBase64);

        //        // 2. Mail Mesajını Hazırlıyoruz
        //        MailMessage mail = new MailMessage();
        //        mail.From = new MailAddress("raporsistem@favorigida.com", "Favori Gıda Sipariş Sistemi");

        //        // Mail kime gidecek? (Halil Beye ve istersen portal'a)
        //        mail.To.Add("halil@favorigida.com");
        //        // mail.To.Add("portal@favorigida.com"); // Gerekirse başındaki // işaretini kaldırıp aktif edebilirsin
        //        // mail.Bcc.Add("rapor@favorigida.com"); // Test veya rapor mailini gizli kopyaya ekleyebilirsin

        //        // Hangi formun indirildiğini başlıkta belirtelim
        //        string formTipi = tip.ToUpper() == "FIRIN" ? "ÜRETİCİ ONAY" : (tip.ToUpper() == "AMB" ? "UN ONAY" : "FVR ONAY");

        //        mail.Subject = $"Sipariş Formu - Sipariş No: {siparisNo} [{formTipi}]";
        //        mail.Body = $"Merhaba,\n\n{siparisNo} numaralı siparişe ait {formTipi} dökümü PDF olarak ektedir.\n\nİyi çalışmalar dileriz.";

        //        // 3. Byte dizisini PDF dosyası olarak (Attachment) maile ekliyoruz
        //        using (MemoryStream ms = new MemoryStream(pdfBytes))
        //        {
        //            Attachment ek = new Attachment(ms, $"Siparis_{tip.ToUpper()}_{siparisNo}.pdf", "application/pdf");
        //            mail.Attachments.Add(ek);

        //            // 4. Verdiğin SMTP Bilgileriyle Gönderim Yapıyoruz
        //            using (SmtpClient smtp = new SmtpClient("mail.favorigida.com", 587))
        //            {
        //                smtp.Credentials = new NetworkCredential("raporsistem@favorigida.com", "Rpr@75@12");

        //                // NOT: Özel sunucularda (mail.alanadi.com) 587 portu bazen SSL istemez. 
        //                // Eğer mail gönderiminde "Güvenli bağlantı kurulamadı" hatası alırsan burayı 'true' yaparsın.
        //                smtp.EnableSsl = false;

        //                smtp.Send(mail);
        //            }
        //        }

        //        return Json(new { basarili = true, mesaj = "PDF başarıyla mail atıldı." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { basarili = false, mesaj = "Mail Hatası: " + ex.Message });
        //    }
        //}





        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        








        //[HttpPost]
        //public ActionResult Guncelle(string siparisNo, string durum, string not)
        //{
        //    try
        //    {
        //        using (SqlConnection con = new SqlConnection(connStr))
        //        {
        //            // Sadece Durum, Not ve Son Değiştirme Tarihini güncelliyoruz
        //            string query = "UPDATE Siparisler SET Durum = @Durum, SiparisNotu = @Not, SonDegistirmeTarihi = GETDATE() WHERE SiparisNo = @SiparisNo";
        //            using (SqlCommand cmd = new SqlCommand(query, con))
        //            {
        //                cmd.Parameters.AddWithValue("@Durum", (object)durum ?? DBNull.Value);
        //                cmd.Parameters.AddWithValue("@Not", (object)not ?? DBNull.Value);
        //                cmd.Parameters.AddWithValue("@SiparisNo", siparisNo);

        //                con.Open();
        //                cmd.ExecuteNonQuery();
        //            }
        //        }
        //        return Json(new { basarili = true, mesaj = "Güncellendi!" });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { basarili = false, mesaj = ex.Message });
        //    }
        //}
        //[HttpGet]
        //public ActionResult Duzenle(string siparisNo)
        //{
        //    if (string.IsNullOrEmpty(siparisNo)) return RedirectToAction("Index");

        //    SiparisModel model = new SiparisModel();

        //    using (SqlConnection con = new SqlConnection(connStr))
        //    {
        //        string query = "SELECT * FROM Siparisler WHERE SiparisNo = @SiparisNo";
        //        using (SqlCommand cmd = new SqlCommand(query, con))
        //        {
        //            cmd.Parameters.AddWithValue("@SiparisNo", siparisNo);
        //            con.Open();
        //            using (SqlDataReader reader = cmd.ExecuteReader())
        //            {
        //                if (reader.Read())
        //                {
        //                    // Modeli dolduruyoruz
        //                    model.SiparisNo = reader["SiparisNo"].ToString();
        //                    model.SiparisTuru = reader["SiparisTuru"].ToString();
        //                    model.BSAdi = reader["BSAdi"].ToString();
        //                    model.UnSorumlulari = reader["UnSorumlulari"].ToString();
        //                    model.Adres = reader["Adres"].ToString();
        //                    model.UreticiAdi = reader["UreticiAdi"].ToString();
        //                    model.NetsisStokKarsiligi = reader["NetsisStokKarsiligi"].ToString();
        //                    model.Vade = reader["Vade"].ToString();
        //                    model.UnFirmasiStokAdi = reader["UnFirmasiStokAdi"].ToString();
        //                    model.Durum = reader["Durum"].ToString();
        //                    model.SiparisNotu = reader["SiparisNotu"].ToString();

        //                    model.Miktar = reader["Miktar"] != DBNull.Value ? Convert.ToInt32(reader["Miktar"]) : 0;
        //                    model.AlisFiyati = reader["AlisFiyati"] != DBNull.Value ? Convert.ToDecimal(reader["AlisFiyati"]) : 0;
        //                    model.SatisFiyati = reader["SatisFiyati"] != DBNull.Value ? Convert.ToDecimal(reader["SatisFiyati"]) : 0;
        //                    model.SiparisTarihi = reader["SiparisTarihi"] != DBNull.Value ? Convert.ToDateTime(reader["SiparisTarihi"]) : DateTime.Now;
        //                }
        //                else
        //                {
        //                    return RedirectToAction("Index"); // Kayıt yoksa listeye geri at
        //                }
        //            }
        //        }
        //    }

        //    // DİKKAT: Dropdownların çalışması için buraya tıpkı kayıt ekranında yaptığın gibi 
        //    // ViewBag.BSList, ViewBag.UnSorumlulari ve ViewBag.Ureticiler listelerini dolduracak kodları eklemelisin!

        //    return View(model);
        //}


    }
}