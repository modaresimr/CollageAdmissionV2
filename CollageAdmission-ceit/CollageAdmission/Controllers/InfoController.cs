using CollageAdmission.DataModel;
using CollageAdmission.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CollageAdmission.Controllers {
    [Authorize(Roles = "Manager")]
    public class InfoController : BaseController {
        public virtual ActionResult Index() {
            var users=Database.Users.Include(p=>p.Field).Where(p => p.Status == 1);
            
            /*users.Where(p=>p.Field)*/
            return View(users);
        }
        public virtual ActionResult Config() {

            /*users.Where(p=>p.Field)*/
            return View(Database.Configs);
        }
        [HttpGet]
        public virtual ActionResult EditConfig(int id) {

            /*users.Where(p=>p.Field)*/
            return View(Database.Configs.FirstOrDefault(p=>p.Id==id));
        }

        [HttpPost]
        public virtual ActionResult EditConfig(Config config) {
            DateTime.ParseExact(config.Value, "d/M/yyyy H:m:s", CultureInfo.InvariantCulture);

            var config2 = Database.Configs.FirstOrDefault(p => p.Id == config.Id);
            config2.Value = config.Value;
            Database.SaveChanges();
            Utils.FlushCache();

            /*users.Where(p=>p.Field)*/
            //eturn Content();
            TempData["Message"] = "عملیات با موفقیت انجام شد. " +Utils.GetPersianTime(Utils.GetSubmitTime(config2.Name));
            return View(config2);
        }
    }

}