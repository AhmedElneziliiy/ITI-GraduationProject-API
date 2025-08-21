using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MimeKit;

namespace Utility.Helpers
{
    public class Message
    {
        public List<MailboxAddress> To { get; set; }
        public string Subject { get; set; }
        public string Content{ get; set; }

        public Message(IEnumerable<string> to, string subject, string content, string? toName = null)
        {
            To = new List<MailboxAddress>();
            To.AddRange(to.Select(x => new MailboxAddress(toName ?? x, x)));
            Subject = subject;
            Content = content;
        }

    }
}
