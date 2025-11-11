using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CollageAdmission.DataModel;
using CollageAdmission.Helpers;
using CollageAdmission.Models;
using ThoughtWorks.QRCode.Codec;
using ThoughtWorks.QRCode.Codec.Util;
using WebMatrix.WebData;

namespace CollageAdmission.Controllers
{
    [Authorize(Roles = "Student")]
    public partial class StudentController : BaseController
    {
        //
        // GET: /Student/

        public virtual ActionResult Index()
        {
            if((Request.Browser.Browser == "IE"|| Request.Browser.Browser == "InternetExplorer") && ((Request.Browser.MajorVersion < 9)))
                return Redirect("/NotSupported");

            if (WebSecurity.GetPasswordChangedDate(GetCurrentUser().UserName) <= WebSecurity.GetCreateDate(GetCurrentUser().UserName))
                return RedirectToAction(MVC.Account.Manage());

            return RedirectToAction(MVC.Student.ChoosePrefrences());
        }
        private bool isStartedTime()
        {
            var time = Utils.GetSubmitTime("student_date_start");
            if (DateTime.Now > time)
                return true;
            return false;
        }
        private bool isValidTime()
        {
            var time=Utils.GetSubmitTime("student_date_end");
            if (DateTime.Now < time)
                return true;
            return false;
        }
        [HttpGet]
        public virtual ActionResult ChoosePrefrences()
        {
            //if (WebSecurity.GetPasswordChangedDate(GetCurrentUser().UserName) <= WebSecurity.GetCreateDate(GetCurrentUser().UserName))
            //  return RedirectToAction(MVC.Account.Manage());

            if (!isStartedTime()) return (View("NotStarted"));
            var user = GetCurrentUser();

            ValidateUserTeachers();

            return View(GetModel(user));
        }

        private UserPreferencesModel GetModel(DataModel.User user)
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
                     WebSite = user.WebPage
                 };
        }
        private int GetValidationCode(DataModel.User user)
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
            ValidateUserTeachers();

            return View(GetModel(user));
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
            var teachers = GetTeachers();
            if (user.UserPrefrences.Count() != teachers.Count() || teachers.Count() != model.UserPreferences.Count ||
                model.UserPreferences.Select(p => p.Order).Distinct().Count() != model.UserPreferences.Count)
            {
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

            return View("PrintPrefrences", GetModel(user));

        }
        private void ValidateUserTeachers()
        {
            var user = GetCurrentUser();
            if (user.Status == 2)
            {


                return;
            }
            var teachers = GetTeachers().ToList();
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
                Database.SaveChanges();
            }
        }

    }
}
