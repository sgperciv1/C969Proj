using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C969Proj.Models
{
    public class Address : BaseEntity
    {
        public string address1 {  get; set; }
        public string address2 { get; set; }

        public int cityId { get; set; }

        public string postalCode { get; set; }

        public string phone { get; set; }

    }
}
