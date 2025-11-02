using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHRS.Model.İlacStok
{
    [Table("İlacStok")]
    public class İlac
    {
        [Key]
        public int ilacID { get; set; }
        public string ilacAd { get; set; }
        public DateTime tarih { get; set; }
        public int personelID { get; set; }
    }
}
