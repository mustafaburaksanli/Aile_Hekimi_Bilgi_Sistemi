using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHRS.Model.Recete
{
    [Table("Recete")]
    public class HastaRecete
    {
        [Key]
        public int receteID { get; set; }
        public int hastaID { get; set; }
        public int personelID { get; set; }
        public string ilacAd { get; set; }
        public string dozaj { get; set; }
        public DateTime tarih{ get; set; }
    }
}
