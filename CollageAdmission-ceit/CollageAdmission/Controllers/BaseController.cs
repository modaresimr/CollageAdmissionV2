using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CollageAdmission.DataModel;
using CollageAdmission.Helpers;

namespace CollageAdmission.Controllers
{
    public abstract partial class BaseController : Controller
    {
        protected Entities Database = new DataModel.Entities();
        protected User GetCurrentUser()
        {
            var username = System.Web.HttpContext.Current.User.Identity.Name;
            return Database.Users.FirstOrDefault(p => p.UserName ==username);
        }
            [Authorize]
        protected IEnumerable<User> GetStudents()
        {
            return Database.webpages_Roles.Single(q => q.RoleName == "Student").Users.Where(p => p.FieldId == GetCurrentUser().FieldId);
        }
            [Authorize]
        protected IEnumerable<User> GetTeachers()
        {
            return Database.webpages_Roles.Single(q => q.RoleName == "Teacher").Users.Where(p => p.FieldId == GetCurrentUser().FieldId);
        } 
    }
}
