using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHRS.Model.KanGrubu
{
    public class KanGrubu
    {
        [Key]
        public int kanGrubuID { get; set; }
        public string kanGrubuAdi { get; set; }
    }
}
