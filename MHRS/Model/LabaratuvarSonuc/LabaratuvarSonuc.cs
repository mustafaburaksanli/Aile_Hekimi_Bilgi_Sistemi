using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHRS.Model.LabaratuvarSonuc
{
    public class LabaratuvarSonuc
    {
        [Key]
        public int labaratuvarID { get; set; }
        public int hastaID { get; set; }
        public int personelID { get; set; }
        public string testTip { get; set; }
        public string sonuc { get; set; }
        public DateTime tarih { get; set; }
    }
}
