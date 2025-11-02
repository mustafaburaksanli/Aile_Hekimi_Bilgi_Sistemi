using System.ComponentModel.DataAnnotations;

namespace MHRS.Model.Giris
{
    public class Giris
    {
        [Key] 
        public int kullaniciID { get; set; }
        public string kullaniciAd { get; set; }
        public string sifre { get; set; }
        public string salt { get; set; }
        public int personelID { get; set; }
    }
}
