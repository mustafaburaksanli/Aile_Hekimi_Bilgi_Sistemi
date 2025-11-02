using System.Text;
using System.Security.Cryptography;

namespace MHRS.Model.Giris
{
    public static class Globals
    {
        public static int personel { get; set; }
    }

    public class GirisManager
    {
        private readonly VeritabaniContext _context;

        public GirisManager()
        {
            _context = new VeritabaniContext();
        }
        public static string GenerateSalt(int size = 16)
        {
            var rng = new RNGCryptoServiceProvider();
            var buffer = new byte[size];
            rng.GetBytes(buffer);
            return Convert.ToBase64String(buffer);
        }

        public static string HashPassword(string password, string salt)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + salt));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString().ToUpper();
            }
        }

        public bool GirisKontrolEt(string kullaniciAd, string sifre)
        {
            using (var context = new VeritabaniContext())
            {
                var kullanici = context.Kullanici.FirstOrDefault(g => g.kullaniciAd == kullaniciAd);

                if (kullanici != null)
                {
                    string hashedPassword = HashPassword(sifre, kullanici.salt);
                    if (hashedPassword == kullanici.sifre)
                    {
                        Globals.personel = kullanici.personelID;
                        return true;
                    }
                }
                return false;
            }
        }
        public void YeniKullaniciEkle(string kullaniciAd, string sifre,int personel)
        {
            try
            {
                if (Globals.personel == 1)
            {
                string salt = GenerateSalt();

            string hashedPassword = HashPassword(sifre, salt);

            Giris yeniKullanici = new Giris
            {
                kullaniciAd = kullaniciAd,
                sifre = hashedPassword,
                salt = salt,
                personelID = personel
            };

            using (var context = new VeritabaniContext())
            {
                context.Kullanici.Add(yeniKullanici);
                context.SaveChanges();
            }
            }
            else
            {
                MessageBox.Show("Böyle Bir Yetkiniz Bulunmamakta");
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}
    