using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.SqlClient;
using FavoriGidaWebApp.Models;
using System.IO;

public class SiparisEkraniController : Controller
{
    [HttpGet]
    public ActionResult Index()
    {
        ViewBag.BSList = GetBSList();
        ViewBag.UnSorumlulari = GetUnSorumlulari();
        ViewBag.Ureticiler = GetUreticiler();
        ViewBag.Tuketiciler = GetTuketiciler();
        return View();
    }

    [HttpPost]
    public ActionResult Index(SiparisModel model, HttpPostedFileBase SiparisFotografi)
    {
        if (ModelState.IsValid)
        {
            string connStr = "Data Source=YUSUF;Initial Catalog=FavoriGida;Integrated Security=True;";
            //string connStr = "Server=RAPOR;Database=FVRRAPORDB_yedek;User Id=DATAUP;Password=dataset01;Encrypt=True;TrustServerCertificate=True;";

            string fotoYolu = null;

            // Fotoğraf yüklendiyse işlemi yap
            if (SiparisFotografi != null && SiparisFotografi.ContentLength > 0)
            {
                // Dosya isimleri çakışmasın diye başına benzersiz bir kod (Guid) ekliyoruz
                string dosyaAdi = Guid.NewGuid().ToString() + "_" + Path.GetFileName(SiparisFotografi.FileName);

                // DİKKAT: Ağ yolu için Server.MapPath KULLANILMAZ. Doğrudan yolu yazıyoruz.
                // Başına @ koyuyoruz ki ters slashlar (\) C# tarafında hata vermesin.
                string klasorYolu = @"C:\fotoyolu\";
                // Ağda bu klasör yoksa oluşturmayı dener
                if (!Directory.Exists(klasorYolu))
                {
                    Directory.CreateDirectory(klasorYolu);
                }

                // Dosyayı ağdaki sunucuya kaydet
                string tamYol = Path.Combine(klasorYolu, dosyaAdi);
                SiparisFotografi.SaveAs(tamYol);

                // Veritabanına yazılacak yol (İleride resmi çekerken kullanacaksın)
                //  fotoYolu = @"\\companysrv\YONETIM\YusufFotoYolu\" + dosyaAdi;
                fotoYolu = @"C:\fotoyolu\" + dosyaAdi;
            }
            using (SqlConnection con = new SqlConnection(connStr))
            {
                // Ekrandaki tüm alanları yeni Siparisler tablosuna INSERT ediyoruz
                string query = @"INSERT INTO Siparisler 
                 (SiparisTuru, SiparisNo, SiparisTarihi, BSAdi, UnSorumlulari, Adres, UreticiAdi, TuketiciAdi, NetsisStokKarsiligi, AlisFiyati, SatisFiyati, Miktar, Vade, UnFirmasiStokAdi, NakliyeDurumu, NakliyeDetayi, FotografYolu) 
                 VALUES 
                 (@SiparisTuru, @SiparisNo, @SiparisTarihi, @BSAdi, @UnSorumlulari, @Adres, @UreticiAdi, @TuketiciAdi, @NetsisStokKarsiligi, @AlisFiyati, @SatisFiyati, @Miktar, @Vade, @UnFirmasiStokAdi, @NakliyeDurumu, @NakliyeDetayi, @FotografYolu)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // Parametreleri modele bağlıyoruz (null gelirse patlamasın diye DBNull kontrolü ekliyoruz)
                    cmd.Parameters.AddWithValue("@SiparisTuru", (object)model.SiparisTuru ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SiparisNo", (object)model.SiparisNo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SiparisTarihi", (object)model.SiparisTarihi ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@BSAdi", (object)model.BSAdi ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@UnSorumlulari", (object)model.UnSorumlulari ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Adres", (object)model.Adres ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@UreticiAdi", (object)model.UreticiAdi ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@NetsisStokKarsiligi", (object)model.NetsisStokKarsiligi ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@AlisFiyati", model.AlisFiyati);
                    cmd.Parameters.AddWithValue("@SatisFiyati", model.SatisFiyati);
                    cmd.Parameters.AddWithValue("@Miktar", model.Miktar);
                    cmd.Parameters.AddWithValue("@Vade", (object)model.Vade ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@UnFirmasiStokAdi", (object)model.UnFirmasiStokAdi ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@NakliyeDurumu", (object)model.NakliyeDurumu ?? "Yok");
                    cmd.Parameters.AddWithValue("@NakliyeDetayi", (object)model.NakliyeDetayi ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@FotografYolu", (object)fotoYolu ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TuketiciAdi", (object)model.TuketiciAdi ?? DBNull.Value);

                    try
                    {
                        con.Open();
                        cmd.ExecuteNonQuery();

                        // BAŞARILI DURUM: Json Döner
                        return Json(new { basarili = true, mesaj = "Sipariş başarıyla kaydedildi!" });
                    }
                    catch (Exception ex)
                    {
                        // HATA DURUMU
                        return Json(new { basarili = false, mesaj = "Kayıt hatası: " + ex.Message });
                    }
                }
            }
        }

        return Json(new { basarili = false, mesaj = "Lütfen zorunlu alanları doldurunuz." });
    }

    private List<SelectListItem> GetBSList()
    {
        var list = new List<SelectListItem>();

        string connStr = "Data Source=YUSUF;Initial Catalog=FavoriGida;Integrated Security=True;";
        //string connStr = "Server=RAPOR;Database=FVRRAPORDB_yedek;User Id=DATAUP;Password=dataset01;Encrypt=True;TrustServerCertificate=True;";
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            conn.Open();

            string query = "SELECT BS FROM BK_BM_BS";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new SelectListItem
                    {
                        Value = reader["BS"].ToString(),
                        Text = reader["BS"].ToString()
                    });
                }
            }
        }
        list.Insert(0, new SelectListItem
        {
            Text = "Seçiniz",
            Value = "",
            Disabled = true,
            Selected = true
        });
        return list;
    }

    private List<SelectListItem> GetUnSorumlulari()
    {
        var list = new List<SelectListItem>();
        string connStr = "Data Source=YUSUF;Initial Catalog=FavoriGida;Integrated Security=True;";
        //string connStr = "Server=RAPOR;Database=FVRRAPORDB_yedek;User Id=DATAUP;Password=dataset01;Encrypt=True;TrustServerCertificate=True;";

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            conn.Open();
            string query = "SELECT ISIM FROM TBLCARIPLASIYER WHERE ISIM LIKE 'un%'"; // Herkesi getirir

            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(new SelectListItem
                    {
                        Text = reader["ISIM"].ToString(),
                        Value = reader["ISIM"].ToString() // Arka plana value da gitsin ki boş dönmesin
                    });
                }
            }
        }

        return list;
    }

    private List<SelectListItem> GetUreticiler()
    {
        var list = new List<SelectListItem>();

        string connStr = "Data Source=YUSUF;Initial Catalog=FavoriGida;Integrated Security=True;";
        //string connStr = "Server=RAPOR;Database=FVRRAPORDB_yedek;User Id=DATAUP;Password=dataset01;Encrypt=True;TrustServerCertificate=True;";

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            conn.Open();

            string query = @"
        SELECT 
            f.Expr1 AS CARI_KOD,
            dbo.TRK(f.CARI_ISIM) AS CARI_ISIM,
            dbo.TRK(f.CARI_ADRES) AS CARI_ADRES,
            dbo.TRK(f.CARI_IL) AS CARI_IL,
            dbo.TRK(f.CARI_ILCE) AS CARI_ILCE,
            f.CARI_TEL,
            f.VERGI_NUMARASI,
            t.KT_CARIDURUM,
            ISNULL(f.BAKIYE, 0) AS BAKIYE -- Bakiyeyi çekiyoruz, boşsa 0 yapıyoruz
        FROM FVR_CARIANA_FVR f
        LEFT JOIN TBLCARISAHATABLOESLEME t 
            ON t.CARI_KOD = f.Expr1
        WHERE f.Expr1 LIKE '32044%'
        ORDER BY f.Expr1";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    // 👇 ÜRETİCİ BAKİYESİ BURADA METNE GÖMÜLÜYOR 👇
                    decimal bakiye = Convert.ToDecimal(reader["BAKIYE"]);
                    string formatliBakiye = bakiye.ToString("N2");

                    // Bakiye yazısını JavaScript'in okuyabileceği formata getirdik
                    string text = $"{reader["CARI_KOD"]}-{reader["BAKIYE"]} TL| {reader["CARI_ISIM"]} | {reader["CARI_IL"]}/{reader["CARI_ILCE"]}/{reader["CARI_ADRES"]}";

                    list.Add(new SelectListItem
                    {
                        Value = text,
                        Text = text
                    });
                }
            }
        }
        list.Insert(0, new SelectListItem
        {
            Text = "Seçiniz",
            Value = "",
            Disabled = true,
            Selected = true
        });
        return list;
    }

    private List<SelectListItem> GetTuketiciler()
    {
        var list = new List<SelectListItem>();

        string connStr = "Data Source=YUSUF;Initial Catalog=FavoriGida;Integrated Security=True;";
        //string connStr = "Server=RAPOR;Database=FVRRAPORDB_yedek;User Id=DATAUP;Password=dataset01;Encrypt=True;TrustServerCertificate=True;";

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            conn.Open();

            string query = @"
        SELECT 
            f.Expr1 AS CARI_KOD,
            dbo.TRK(f.CARI_ISIM) AS CARI_ISIM,
            dbo.TRK(f.CARI_ADRES) AS CARI_ADRES,
            dbo.TRK(f.CARI_IL) AS CARI_IL,
            dbo.TRK(f.CARI_ILCE) AS CARI_ILCE,
            f.CARI_TEL,
            f.VERGI_NUMARASI,
            t.KT_CARIDURUM,
            ISNULL(f.BAKIYE, 0) AS BAKIYE -- Bakiyeyi çekiyoruz, boşsa 0 yapıyoruz
        FROM FVR_CARIANA_FVR f
        LEFT JOIN TBLCARISAHATABLOESLEME t 
            ON t.CARI_KOD = f.Expr1
        WHERE f.Expr1 LIKE '32044%'
        ORDER BY f.Expr1";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    // Tüketici için de format bozulmasın diye ekliyoruz (veya aynı kalabilir, sorun yok)
                    decimal bakiye = Convert.ToDecimal(reader["BAKIYE"]);
                    string formatliBakiye = bakiye.ToString("N2");

                    string text = $"{reader["CARI_KOD"]}-{reader["CARI_ISIM"]} |   {reader["CARI_IL"]}/{reader["CARI_ILCE"]}/{reader["CARI_ADRES"]}|{reader["CARI_TEL"]}";

                    list.Add(new SelectListItem
                    {
                        Value = text,
                        Text = text
                    });
                }
            }
        }

        list.Insert(0, new SelectListItem
        {
            Text = "Seçiniz",
            Value = "",
            Disabled = true,
            Selected = true
        });

        return list;
    }

    [HttpGet]
    public ActionResult SiparisNoHesapla(string tur)
    {
        // 1. Gelen türe göre harfi (Prefix) belirle
        string prefix = "";
        switch (tur)
        {
            case "Un": prefix = "U"; break;
            case "Kalite": prefix = "K"; break;
            case "Ambalaj": prefix = "A"; break;
            case "Saha": prefix = "S"; break;
            default: return Json(new { basarili = false }, JsonRequestBehavior.AllowGet);
        }

        // 2. Eğer veritabanında hiç o türden kayıt yoksa varsayılan ilk numara bu olacak
        string yeniSiparisNo = prefix + "00000001";

        string connStr = "Data Source=YUSUF;Initial Catalog=FavoriGida;Integrated Security=True;";
        //string connStr = "Server=RAPOR;Database=FVRRAPORDB_yedek;User Id=DATAUP;Password=dataset01;Encrypt=True;TrustServerCertificate=True;";
        using (SqlConnection con = new SqlConnection(connStr))
        {
            // 3. Veritabanından o harfle başlayan EN BÜYÜK (son) sipariş numarasını getiriyoruz
            // Tablo adını yeni oluşturduğumuz 'Siparisler' olarak GÜNCELLEDİK
            string query = $"SELECT MAX(SiparisNo) FROM Siparisler WHERE SiparisNo LIKE '{prefix}%'";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                try
                {
                    con.Open();
                    object result = cmd.ExecuteScalar(); // Tek bir değer (MAX) döneceği için Scalar kullanıyoruz

                    // Eğer o harfle başlayan bir kayıt varsa
                    if (result != DBNull.Value && result != null)
                    {
                        string sonSiparis = result.ToString(); // Örn: "K00000010"

                        // Baştaki harfi at, sadece rakamları al ve int'e çevir
                        string sadeceRakamlar = sonSiparis.Substring(1);
                        if (int.TryParse(sadeceRakamlar, out int sonNumara))
                        {
                            // Rakamı 1 artır
                            int yeniNumara = sonNumara + 1;

                            // Tekrar 8 haneli formata çevirip (D8) başına harfi ekle
                            yeniSiparisNo = prefix + yeniNumara.ToString("D8");
                        }
                    }

                    // Numarayı Frontend'e yolla
                    return Json(new { basarili = true, siparisNo = yeniSiparisNo }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    return Json(new { basarili = false, hata = ex.Message }, JsonRequestBehavior.AllowGet);
                }
            }
        }
    }
}