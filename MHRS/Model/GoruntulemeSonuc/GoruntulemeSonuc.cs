using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHRS.Model.GoruntulemeSonuc
{
    public class GoruntulemeSonuc
    {
        [Key]
        public int goruntuID { get; set; }
        public int? hastaID { get; set; }
        public int? personelID { get; set; }
        public string goruntuDosya { get; set; }
        public DateTime goruntuTarih { get; set; }
        public int goruntuTur { get; set; }




    }
}
