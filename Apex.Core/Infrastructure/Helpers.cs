using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace  Apex.Core.Infrastructure
{
    public static class Helpers
    {
        public static void SendEmailByGmail(string title,
            string bodyHtml, string senderEmailAddress, string senderEmailPassword, 
            IEnumerable<string> toList, IEnumerable<string> ccList, 
            IEnumerable<string> bccList)
        {
            var fromAddress = new MailAddress(senderEmailAddress, "QFinder Api");
            var smtp = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromAddress.Address, senderEmailPassword)
            };
            using var message = new MailMessage
            {
                Subject = title,
                Body = bodyHtml,
                IsBodyHtml = true,
                From = fromAddress
            };
            foreach (var item in toList)
                message.To.Add(item);
            foreach (var item in ccList)
                message.CC.Add(item);
            foreach (var item in bccList)
                message.Bcc.Add(item);
            smtp.Send(message);
        }
    }
}
