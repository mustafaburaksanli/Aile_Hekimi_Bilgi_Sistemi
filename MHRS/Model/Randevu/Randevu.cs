using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHRS.Model.Randevu
{
    public class Randevu
    {
        [Key]
        public int randevuID { get; set; }
        public int hastaID { get; set; }
        public int personelID { get; set; }
        public DateTime tarih { get; set; }
    }
}
