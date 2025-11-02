using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHRS.Model.TedaviPlan
{
    [Table("TedaviPlan")]
    public class TedaviPlan
    {
        [Key]
        public int TedaviID { get; set; }

        public int hastaID { get; set; }

        public int personelID { get; set; }

        public DateTime baslangicTarih { get; set; }

        public DateTime bitisTarih { get; set; }

        public string tani { get; set; }

        public string semptom { get; set; }

        public string fizikMuayeneBulgu { get; set; }

        public string labaratuvarTest { get; set; }

        public string tedaviPlan { get; set; }

        public string ilacDoz { get; set; }

    }
}
