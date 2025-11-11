using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CollageAdmission.Controllers;
using CollageAdmission.Models;
using WebMatrix.WebData;
using System.Web.Security;



namespace CollageAdmission.Areas.SimpleMembershipAdministration.Controllers
{

    [Authorize(Roles = "Admin")]
    //[AllowAnonymous]
    public partial class MainController : BaseController
        {
            //
            // GET: /SimpleMembershipAdministration/Main/

            public virtual ActionResult Index()
            {

                return View();
            }



            public virtual ActionResult Users()
            {

                IEnumerable<User> users;
                using (UsersContext db = new UsersContext())
                {
                    users = db.Users.ToList();
                }

                ViewBag.Roles = System.Web.Security.Roles.GetAllRoles();

                return View(users);


            }

            public virtual ActionResult Roles()
            {
                var roles = System.Web.Security.Roles.GetAllRoles();

                return View(roles);
            }

            [HttpPost]
            public virtual ActionResult AddRole(string rolename)
            {
                System.Web.Security.Roles.CreateRole(rolename);
                var roles = System.Web.Security.Roles.GetAllRoles();

                return View("Roles", roles);
            }

            public virtual string ChangePassword(string username, string newpassword)
            {

                var token = WebSecurity.GeneratePasswordResetToken(username);

                var change = WebSecurity.ResetPassword(token, newpassword);
                Database.Users.Single(p => p.UserName == username).Hash = newpassword;
                Database.SaveChanges();
                return "Success!";
            }
            [HttpPost]
            public virtual ActionResult UserToRole(string rolename, string email, bool? ischecked)
            {
                if (ischecked.HasValue && ischecked.Value)
                {
                    System.Web.Security.Roles.AddUserToRole(email, rolename);
                }
                else
                {
                    System.Web.Security.Roles.RemoveUserFromRole(email, rolename);
                }

                return RedirectToAction("Users");
            }
        }

}
