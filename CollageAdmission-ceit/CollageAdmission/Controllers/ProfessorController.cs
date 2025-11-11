using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CollageAdmission.DataModel;
using CollageAdmission.Helpers;
using CollageAdmission.Models;
using ThoughtWorks.QRCode.Codec;

namespace CollageAdmission.Controllers
{
    [Authorize(Roles = "Teacher")]
    public partial class ProfessorController : BaseController
    {
        //
        // GET: /Student/

        public virtual ActionResult Index()
        {

            if ((Request.Browser.Browser == "IE" || Request.Browser.Browser == "InternetExplorer") && ((Request.Browser.MajorVersion < 9)))
                return Redirect("/NotSupported");

            return RedirectToAction(MVC.Professor.ChoosePrefrences());
        }
        [HttpGet]
        public virtual ActionResult ChoosePrefrences()
        {
            if(!isStartedTime())return(View("NotStarted"));
            var user = GetCurrentUser();

            ValidateTeacherStudents();

            return View(GetModel(user));
        }
        private bool isStartedTime()
        {
            var time = Utils.GetSubmitTime("prof_date_start");
            if (DateTime.Now > time)
                return true;
            return false;
        }
        private bool isValidTime()
        {
            var time = Utils.GetSubmitTime("prof_date_end");
            if (DateTime.Now < time)
                return true;
            return false;
        }
        public static UserPreferencesModel GetModel(DataModel.User user)
        {
            QRCodeEncoder qrCodeEncoder = new QRCodeEncoder
            {
                QRCodeEncodeMode = QRCodeEncoder.ENCODE_MODE.BYTE,
                QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.M,
                QRCodeScale = 4,
                QRCodeVersion = 13,
            };
            var data = user.UserId + "";
            var preferences = user.UserPrefrences;
            foreach (var userPreference in preferences)
            {
                data += ";" + userPreference.PreferenceId;

            }
            var validationCode = GetValidationCode(user);
            data += ";" + validationCode;
            var image = qrCodeEncoder.Encode(data);
            return new UserPreferencesModel(preferences)
            {
                ValidationCode = validationCode,
                QrCode = image,
                WebSite = user.WebPage,
                User=user

            };
        }
        private static int GetValidationCode(DataModel.User user)
        {
            var validationCodeString = "" + user.UserId;
            foreach (var userPreference in user.UserPrefrences)
            {
                validationCodeString += userPreference.PreferenceId;
            }

            return Math.Abs(validationCodeString.GetHashCode());
        }
        
        [HttpGet]
        public virtual ActionResult PrintPrefrences()
        {
            var user = GetCurrentUser();
            if (user.Status == 1)
                return RedirectToAction("ChoosePrefrences");
            ValidateTeacherStudents();

            return View(GetModel(user));
        }
        [HttpGet]
        public virtual ActionResult PrintPrefrencesUser(int Id)
        {
            var user = Database.Users.Single(p => p.UserId == Id);
            return View("PrintPrefrences",GetModel(user));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual ActionResult ChoosePrefrences(UserPreferencesModel model)
        {
            if (!isStartedTime()) return (View("NotStarted"));
            var user = GetCurrentUser();
            if (user.Status != 1 || !isValidTime())
            {
                TempData["Error"] = "شما اجازه تغییر در فرم را ندارید.";
                return RedirectToAction("ChoosePrefrences");
            }
            
            var students = GetStudents();
            if (user.UserPrefrences.Count() != students.Count() || students.Count() != model.UserPreferences.Count){
                
                TempData["Error"] = "خطایی رخ داده است! لطفا مجددا تلاش کنید.";
                return RedirectToAction("ChoosePrefrences");
            }
            
            foreach (var userPreference in user.UserPrefrences)
            {
                userPreference.Order =
                    model.UserPreferences.Single(p => p.PrefrenceId == userPreference.PreferenceUserId).Order;
            }
            TempData["Message"] = "عملیات با موفقیت انجام شد";
            user.Status = 2;
            Database.SaveChanges();

            return View("PrintPrefrences",GetModel(user));

        }
        private void ValidateTeacherStudents()
        {
            var user = GetCurrentUser();
            if (user.Status == 2)
                return;
            var students = GetStudents();
            if (user.UserPrefrences.Count() != students.Count())
            {
                foreach (var up in user.UserPrefrences.ToList())
                {
                    Database.UserPrefrences.Remove(up);
                }
                students.ToList().Shuffle();
                int i = 1;
                foreach (var student in students)
                {
                    Database.UserPrefrences.Add(new UserPrefrence() { UserId = user.UserId, PreferenceUserId = student.UserId, Order = i++ });
                }
                Database.SaveChanges();
            }
        }

        public ActionResult viewStudent(int id)
        {
            var userid=GetCurrentUser().UserId;
            var targetuser = Database.UserPrefrences.Single(p => p.UserId == id&&p.PreferenceUserId==userid).Order;
            var userstatus = Database.Users.Single(p => p.UserId == id ).Status;

            return Content("<meta charset='utf-8' /><center>اولیت انتخابی:" + targetuser+(userstatus!=2?" انتخاب تصادفی به علت عدم ثبت در موعد قانونی":"")+"</center>");
        }

    }
}