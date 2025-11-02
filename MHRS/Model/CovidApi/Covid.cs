using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace MHRS.Model.CovidApi
{
    public class ApiResponse
    {
        public bool Success { get; set; }
        public List<CountryData> Result { get; set; }
    }

    public class CountryData
    {
        [Key]
        public int Id { get; set; } 
        public string Country { get; set; }
        public string TotalCases { get; set; }
        public string NewCases { get; set; }
        public string TotalDeaths { get; set; }
        public string NewDeaths { get; set; }
        public string TotalRecovered { get; set; }
        public string ActiveCases { get; set; }
        public DateTime Date { get; set; }
    }

}
