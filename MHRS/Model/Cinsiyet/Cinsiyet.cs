using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHRS.Model.Cinsiyet
{
    [Table("Cinsiyet")]
    public class Cinsiyet
    {
        [Key]
        public int cinsiyetId { get; set; }
        public string ad {  get; set; }

    }
}
