using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.Mvc;
using FavoriGidaWebApp.Models;

namespace FavoriGidaWebApp.Controllers
{
    public class SiparislerController : Controller
    {
        string connStr = "Data Source=YUSUF;Initial Catalog=FavoriGida;Integrated Security=True;";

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
                                NetsisStokKarsiligi = reader["NetsisStokKarsiligi"] != DBNull.Value ? reader["NetsisStokKarsiligi"].ToString() : "",
                                Vade = reader["Vade"] != DBNull.Value ? reader["Vade"].ToString() : "",
                                UnFirmasiStokAdi = reader["UnFirmasiStokAdi"] != DBNull.Value ? reader["UnFirmasiStokAdi"].ToString() : "",

                                Miktar = reader["Miktar"] != DBNull.Value ? Convert.ToInt32(reader["Miktar"]) : 0,
                                AlisFiyati = reader["AlisFiyati"] != DBNull.Value ? Convert.ToDecimal(reader["AlisFiyati"]) : 0,
                                SatisFiyati = reader["SatisFiyati"] != DBNull.Value ? Convert.ToDecimal(reader["SatisFiyati"]) : 0,
                                SiparisTarihi = reader["SiparisTarihi"] != DBNull.Value ? Convert.ToDateTime(reader["SiparisTarihi"]) : DateTime.Now,

                                Durum = reader["Durum"] != DBNull.Value ? reader["Durum"].ToString() : "Bekliyor",
                                SiparisNotu = reader["SiparisNotu"] != DBNull.Value ? reader["SiparisNotu"].ToString() : "",
                                SonDegistirmeTarihi = reader["SonDegistirmeTarihi"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["SonDegistirmeTarihi"]) : null
                            });
                        }
                    }
                }
            }
            return View(siparisler);
        }

        [HttpPost]
        public ActionResult Guncelle(string siparisNo, string durum, string not)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    // Sadece Durum, Not ve Son Değiştirme Tarihini güncelliyoruz
                    string query = "UPDATE Siparisler SET Durum = @Durum, SiparisNotu = @Not, SonDegistirmeTarihi = GETDATE() WHERE SiparisNo = @SiparisNo";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Durum", (object)durum ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Not", (object)not ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@SiparisNo", siparisNo);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return Json(new { basarili = true, mesaj = "Güncellendi!" });
            }
            catch (Exception ex)
            {
                return Json(new { basarili = false, mesaj = ex.Message });
            }
        }
        [HttpGet]
        public ActionResult Duzenle(string siparisNo)
        {
            if (string.IsNullOrEmpty(siparisNo)) return RedirectToAction("Index");

            SiparisModel model = new SiparisModel();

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
                            // Modeli dolduruyoruz
                            model.SiparisNo = reader["SiparisNo"].ToString();
                            model.SiparisTuru = reader["SiparisTuru"].ToString();
                            model.BSAdi = reader["BSAdi"].ToString();
                            model.UnSorumlulari = reader["UnSorumlulari"].ToString();
                            model.Adres = reader["Adres"].ToString();
                            model.UreticiAdi = reader["UreticiAdi"].ToString();
                            model.NetsisStokKarsiligi = reader["NetsisStokKarsiligi"].ToString();
                            model.Vade = reader["Vade"].ToString();
                            model.UnFirmasiStokAdi = reader["UnFirmasiStokAdi"].ToString();
                            model.Durum = reader["Durum"].ToString();
                            model.SiparisNotu = reader["SiparisNotu"].ToString();

                            model.Miktar = reader["Miktar"] != DBNull.Value ? Convert.ToInt32(reader["Miktar"]) : 0;
                            model.AlisFiyati = reader["AlisFiyati"] != DBNull.Value ? Convert.ToDecimal(reader["AlisFiyati"]) : 0;
                            model.SatisFiyati = reader["SatisFiyati"] != DBNull.Value ? Convert.ToDecimal(reader["SatisFiyati"]) : 0;
                            model.SiparisTarihi = reader["SiparisTarihi"] != DBNull.Value ? Convert.ToDateTime(reader["SiparisTarihi"]) : DateTime.Now;
                        }
                        else
                        {
                            return RedirectToAction("Index"); // Kayıt yoksa listeye geri at
                        }
                    }
                }
            }

            // DİKKAT: Dropdownların çalışması için buraya tıpkı kayıt ekranında yaptığın gibi 
            // ViewBag.BSList, ViewBag.UnSorumlulari ve ViewBag.Ureticiler listelerini dolduracak kodları eklemelisin!

            return View(model);
        }
    }
}