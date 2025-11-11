using CollageAdmission.DataModel;
using CollageAdmission.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebMatrix.WebData;

namespace CollageAdmission.Controllers
{
    //[AllowAnonymous]
    [Authorize(Users ="alim1369@gmail.com")]
    public class PrivateController : BaseController
    {
        // GET: Private
        public ActionResult Index()
        {
            return View();
        }


        public string DefaultUser() {

            var fieldrow = Database.Fields.FirstOrDefault(p => p.Name == "تست");
            if (fieldrow == null) {
                fieldrow = new Field() { Name ="هیچ" };
                Database.Fields.Add(fieldrow);
                Database.SaveChanges();
            }
            

            WebSecurity.CreateUserAndAccount("alim1369@gmail.com", "pass_word", new {
                    Name = "علی ",
                    Family = "مدرسی",
                    FieldId = fieldrow.Id,
                    Valence = 0,
                    Status = 0,
                    WebPage = "http://ceit.aut.ac.ir/~",
                    Email = "alim1369@gmail.com"
                });
            System.Web.Security.Roles.AddUserToRole("alim1369@gmail.com","Admin" );
            System.Web.Security.Roles.AddUserToRole("alim1369@gmail.com", "Manager");
            WebSecurity.CreateUserAndAccount("master", "Iran@Aut2021", new {
                    Name = "کارشناس",
                    Family = "آموزش",
                    FieldId = fieldrow.Id,
                    Valence = 0,
                    Status = 0,
                    WebPage = "http://ceit.aut.ac.ir/~",
                    Email = "alim1369@gmail.com"
                });

            System.Web.Security.Roles.AddUserToRole("master", "Manager");

            return "Finished";
        }


        public virtual string BulkChangePassword()
        {
            var result = "";
            var random = new Random();
            var teachers = Database.webpages_Roles.Single(p => p.RoleName == "Teacher").Users;
            foreach (var user in teachers)
            {
                var token = WebSecurity.GeneratePasswordResetToken(user.UserName);
                var pass = random.Next(99999999) + "";
                var change = WebSecurity.ResetPassword(token, pass);
                result += change;
                user.Hash = pass;

            }
            Database.SaveChanges();
            return result + "finished!";
        }

        
        public string bulkrole()
        {
            foreach (var entity in Database.Users)
            {
                if (!System.Web.Security.Roles.IsUserInRole(entity.UserName,
                                                        entity.UserName.StartsWith("P") ? "Teacher" : "Student"))
                    System.Web.Security.Roles.AddUserToRole(entity.UserName,
                                                            entity.UserName.StartsWith("P") ? "Teacher" : "Student");
            }

            return "Finished";

        }


        public string fix()
        {
            var result = "";
            foreach (var entity in Database.daneshjoos.ToList())
            {
                if (WebSecurity.GetPasswordChangedDate(entity.Daneshjooii + "") <= WebSecurity.GetCreateDate(entity.Daneshjooii + ""))
                { 

                var token = WebSecurity.GeneratePasswordResetToken(entity.Daneshjooii+"");
                var pass = entity.CodeMelli;
                while (pass.Length < 10) pass = "0" + pass;
                var change = WebSecurity.ResetPassword(token, pass);
                result += change;
                }
            }
                return result;
        }
        
        public string BulkRegisterDaneshjoo()
        {
            var field2id = new Dictionary<string, int>();
            var Database2 = new DataModel.Entities();
            foreach (var entity in Database.daneshjoos.ToList())
            {
                if (!field2id.ContainsKey(entity.Reshte.Trim()))
                {
                    var fieldrow = Database.Fields.FirstOrDefault(p => p.Name == entity.Reshte.Trim());
                    if (fieldrow == null)
                    {
                        fieldrow = new Field() { Name = entity.Reshte.Trim() };
                        Database.Fields.Add(fieldrow);
                        Database.SaveChanges();
                    }
                    field2id.Add(entity.Reshte.Trim(), fieldrow.Id);
                }

                int field = field2id[entity.Reshte.Trim()];

                var pass = entity.CodeMelli;
                while (pass.Length < 10) pass = "0" + pass;
                WebSecurity.CreateUserAndAccount(entity.Daneshjooii + "", "" + pass, new
                {
                    Name = entity.FamilyName.Split('،')[1].Trim(),
                    Family = entity.FamilyName.Split('،')[0].Trim(),
                    FieldId = field,
                    Valence = 1,
                    Status = 1,
                    WebPage = "http://ceit.aut.ac.ir/~" + entity.Daneshjooii,
                    Email = entity.EmailUni + "," + entity.Email2
                });
                System.Web.Security.Roles.AddUserToRole(entity.Daneshjooii + "", "Student");
            }
            return "Finished";
        }

        
        public string BulkRegisterAsatid()
        {
            var field2id = new Dictionary<string, int>();
            //var Database2 = new DataModel.Entities();

            foreach (var entity in Database.asatids.ToList())
            {
                if (!field2id.ContainsKey(entity.Reshte.Trim()))
                {
                    var fieldrow = Database.Fields.FirstOrDefault(p => p.Name == entity.Reshte.Trim());
                    if (fieldrow == null)
                    {
                        throw new Exception(entity.Reshte + " is not exist");
                        fieldrow = new Field() { Name = entity.Reshte };
                        Database.Fields.Add(fieldrow);
                        Database.SaveChanges();
                    }
                    field2id.Add(entity.Reshte.Trim(), fieldrow.Id);
                }

                int field = field2id[entity.Reshte.Trim()];


                WebSecurity.CreateUserAndAccount("P" + entity.Id, "" + entity.Id, new
                {
                    Name = "استاد",
                    Family = entity.Family,
                    FieldId = field,
                    Valence = entity.Zarfiat,
                    Status = 1,
                    WebPage = "http://ceit.aut.ac.ir/~",
                    Email = entity.Email
                });


            }

            return "Finished";
        }
        

        public string addRandomChoices()
        {
            //   var Database2 = new Entities();
            foreach (var field in Database.Fields.ToList())
            {
                var teachers = Database.webpages_Roles.Single(q => q.RoleName == "Teacher").Users.Where(p => p.FieldId == field.Id).ToList(); ;
                var students = Database.webpages_Roles.Single(q => q.RoleName == "Student").Users.Where(p => p.FieldId == field.Id).ToList();

                foreach (var user in students)
                {
                    if (user.UserPrefrences.Count() != teachers.Count())
                    {
                        foreach (var up in user.UserPrefrences.ToList())
                        {
                            Database.UserPrefrences.Remove(up);
                        }
                        teachers.Shuffle();
                        var i = 1;
                        foreach (var teacher in teachers)
                        {
                            Database.UserPrefrences.Add(new UserPrefrence() { UserId = user.UserId, PreferenceUserId = teacher.UserId, Order = i++ });
                        }

                    }
                }
                foreach (var user in teachers)
                {
                    if (user.UserPrefrences.Count() != students.Count())
                    {
                        foreach (var up in user.UserPrefrences.ToList())
                        {
                            Database.UserPrefrences.Remove(up);
                        }
                        students.Shuffle();
                        int i = 1;
                        foreach (var student in students)
                        {
                            Database.UserPrefrences.Add(new UserPrefrence() { UserId = user.UserId, PreferenceUserId = student.UserId, Order = i++ });
                        }

                    }
                }

            }
            Database.SaveChanges();
            return "Finished";
        }





        public void sendPasswordEmail()
        {
            var all = "";
            var teachers=Database.webpages_Roles.Single(q => q.RoleName == "Teacher").Users.Where(p=>p.Status==1).ToList(); ;
            HttpContext.Response.Clear();
            HttpContext.Response.ContentType = "text/html";
            foreach (var user in teachers)
            {
                var text = "<div dir='rtl' style='font-family: \"B Nazanin\", tahoma;font-size: 18px;'>به نام خدا\n" +
$"استاد محترم دکتر<b>{user.Family}</b>\n"+
"با سلام و احترام\n" +
"نام کاربری و گذرواژه جنابعالی برای ورود به سامانه انتخاب اولویت دانشجویان کارشناسی ارشد ورودی 1400 به آدرس اینترنتی https://ce.aut.ac.ir/msc به شرح ذیل است.\n" +
$"خواهشمند است تا قبل از <b>{Utils.GetPersianTime(Utils.GetSubmitTime("prof_date_end"))}</b> اولویت‌های خود را از طریق سامانه ثبت نمایید.\n\n" +
$"<table><tr><th colspan='2'>{user.Field.Name}</th></tr><tr><th>نام کاربری</th><td>{user.UserName}</td></tr><tr><th>گذرواژه</th><td>{user.Hash}</td></tr><tr><th>ظرفیت</th><td>{user.Valence}</td></tr></table>\n\n" +
"با آرزوی توفیق\nاز طرف دکتر سلیمان فلاح</div>";


                text=text.Replace("\n", "<br/>");
                Utils.SendEmail($"انتخاب استاد راهنما- {user.Field.Name}", user.Email, text);
                //return text;

                HttpContext.Response.Write(text);
                HttpContext.Response.Flush();
                HttpContext.Response.Write("<br/>====<br/>");
                //Response.Write(text);
/**/                //break;
            }
            HttpContext.Response.Close();
            //Response.Close();

            //return all;
        }
        
    }
}