using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C969Proj.Models
{
    public class City : BaseEntity
    {
        public City() { }

        public string CityName { get; set; }
       
        public int CountryId { get; set; }
    }
}
