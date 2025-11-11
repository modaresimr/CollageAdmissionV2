using Mehr;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;

namespace CollageAdmission.Helpers
{
    public class Utils
    {
        public static string GetConfig(string configKey)
        {
            return Cache.Instance().Get(configKey, p =>
            {
                var Database = new CollageAdmission.DataModel.Entities();
                return Database.Configs.First(q => q.Name == configKey).Value;
            });


        }
        public static DateTime GetSubmitTime(string configKey)
        {
            return Cache.Instance().Get("d"+configKey, p =>
            {
                
                return DateTime.ParseExact(GetConfig(configKey), "d/M/yyyy H:m:s", CultureInfo.InvariantCulture);
            });
        }
        public static void FlushCache() {
            var Database = new CollageAdmission.DataModel.Entities();
            foreach (var config in Database.Configs) {
                Cache.Instance().Remove(config.Name);
                Cache.Instance().Remove("d"+config.Name);
            }
        
        }
        public static string GetPersianTime(DateTime date)
        {
            return PersianDateTime.FromGorgian(date).ToString("dddd d MMMM yyyy ساعت hh:mm");
            //return string.Format(jc.GetDayOfWeek(date)+" {0:0000}/{1:00}/{2:00}", jc.GetYear(date), jc.GetMonth(date), jc.GetDayOfMonth(date));
            //return time.ToString("dddd d MMMM yyyy ساعت HH:mm", new CultureInfo("fa-IR"));
        }


        public static void SendEmail(string subject, string receiver, string body)
        {
            //receiver = "alim1369@gmail.com";
            MailMessage mailMessage = new MailMessage()
            {
                Body = body,
                BodyEncoding = Encoding.UTF8,
                IsBodyHtml = true,
                Subject = subject ,
                
            };
            mailMessage.From =new MailAddress("modaresi@aut.ac.ir", "S. Modaresi");
            foreach (var mail in receiver.Split(','))
                mailMessage.To.Add(mail);
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;


            SmtpClient client = new SmtpClient();
            client.Host = "webmail.aut.ac.ir";
            client.EnableSsl = true;

            client.Credentials = new System.Net.NetworkCredential("modaresi@aut.ac.ir", "pass_word");
            
            // client.SendCompleted +=
            client.Send(mailMessage);

        }
    }
}