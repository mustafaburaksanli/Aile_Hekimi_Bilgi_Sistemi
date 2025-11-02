using MHRS.Model.TedaviPlan;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHRS.Model.Unvan
{
    [Table("Unvan")]
    public class Unvan
    {
        [Key]
        public int unvanID { get; set; }
        public string unvanAd { get; set; }

    }
}
