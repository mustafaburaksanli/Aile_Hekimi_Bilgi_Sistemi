using System.ComponentModel.DataAnnotations.Schema;
using MHRS.Model.Il;
namespace MHRS.Model.Ilce
{
    public class Ilce
    {
        public int ilceID { get; set; }
        public string ad { get; set; }

        [ForeignKey("Il")]
        public int ilID { get; set; } // Bu özellik, ilçenin hangi il (province) kaydına ait olduğunu belirtir

        public virtual Il.Il Il { get; set; } // Bu özellik, ilçenin ilişkili olduğu il (province) kaydını temsil eder
    }
}
