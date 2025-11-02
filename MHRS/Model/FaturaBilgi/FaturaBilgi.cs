using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHRS.Model.FaturaBilgi
{
    public class FaturaBilgi
    {
        [Key]
        public int faturaID { get; set; }
        public int hastaID { get; set; }
        public int personelID { get; set; }
        public DateTime faturaTarih { get; set; }
        public decimal faturaTutar { get; set; }
        public string odemeDurum { get; set; }
        public string aciklama { get; set; }
    }
}
