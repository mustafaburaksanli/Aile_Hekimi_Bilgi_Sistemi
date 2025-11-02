using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHRS.Model.GoruntulemeTur
{
    public class goruntulemeTur
    {
        [Key] 
        public int goruntuTurID{ get; set; }
        public string goruntuTur { get; set; }
    }
}
