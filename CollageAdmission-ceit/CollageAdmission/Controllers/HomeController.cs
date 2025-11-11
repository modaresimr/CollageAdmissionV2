using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CollageAdmission.Controllers
{

    public partial class HomeController : BaseController
    {
        //
        // GET: /Home/

        public virtual ActionResult Index()
        {
            if (Request.Browser.Browser == "InternetExplorer")
                return Redirect("/NotSupported");

            if (GetCurrentUser() != null)
            {
                var username=GetCurrentUser().UserName;
                if (System.Web.Security.Roles.IsUserInRole(username, "Student"))
                    return Redirect("/Student");
                if (System.Web.Security.Roles.IsUserInRole(username, "Teacher"))
                    return Redirect("/Professor");
                if (System.Web.Security.Roles.IsUserInRole(username, "Manager"))
                    return Redirect("/Info");

                if (System.Web.Security.Roles.IsUserInRole(username, "Admin"))
                    return Redirect("/SimpleMembershipAdministration/Main/");
            }
            return View();
        }

    }
}
