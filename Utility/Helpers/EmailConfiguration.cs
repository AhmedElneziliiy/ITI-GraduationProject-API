using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utility.Helpers
{
    public class EmailConfiguration
    {
        public string ?From { get; set; }
        public int Port { get; set; }
        public string ?Username { get; set; }
        public string? Password { get; set; }
        public string? smtpServer { get; set; }
    }
}
