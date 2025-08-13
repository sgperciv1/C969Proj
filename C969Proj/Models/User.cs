using Org.BouncyCastle.Bcpg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C969Proj.Models
{
    public class User : BaseEntity
    {
        public int userID {  get; set; }
        
        public string userName { get; set; }

        public string password { get; set; }

        public int active { get; set; }

    }
}
