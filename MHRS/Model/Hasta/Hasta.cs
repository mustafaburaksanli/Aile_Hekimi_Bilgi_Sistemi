using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MHRS.Model.Cinsiyet;
using MHRS.Model.Ilce;
using MHRS.Model.KanGrubu;

namespace MHRS.Model.Hasta
{
    public class Hasta
    {
        [Key]
        public int HastaID { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public int? Cinsiyet { get; set; }
        public DateTime? DogumTarihi { get; set; }
        public int? DogumYeri { get; set; }
        public string Kimlik { get; set; }
        public string Telefon { get; set; }
        public string Adres { get; set; }
        public int? KanGrubu { get; set; }
        public string Alerjiler { get; set; }
        public string KronikHastaliklar { get; set; }
        public string AcilDurumBilgisi { get; set; }
        public DateTime? KayitTarihi { get; set; }
        public int personelID { get; set; }
    }
}
