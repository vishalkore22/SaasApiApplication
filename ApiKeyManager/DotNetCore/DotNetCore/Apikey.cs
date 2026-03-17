using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotNetCore
{
    public class Apikey
    {
        public Guid Id { get; set; }

        public string? key { get; set; }

        public int? ApplicationId { get; set; }        

        public bool IsRevoked { get; set; }

        public DateTime CreatedAt { get; set; }

        public Application Application { get; set; }
    }
}
