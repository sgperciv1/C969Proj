using Org.BouncyCastle.Bcpg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C969Proj.Models
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public DateTime createDate { get; set; }

        public string createdBy { get; set; }

        public DateTime lastUpdate {  get; set; }

        public string lastUpdatedBy { get; set; }
    }
}
