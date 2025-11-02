using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHRS.Model.Personel
{
    [Table("Personel")]
    public class PersonelTable
    {
        [Key]
        public int personelID { get; set; }
        public string ad { get; set; }
        public string soyad { get; set; }
        public int cinsiyet { get; set; }
        public int dogumYeri { get; set; }
        public DateTime dogumTarih { get; set; }
        public string kimlik { get; set; }
        public string ePosta { get; set; }
        public string telefon { get; set; }
        public int unvan { get; set; }
    }
}
