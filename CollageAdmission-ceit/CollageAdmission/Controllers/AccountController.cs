using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using CollageAdmission.DataModel;
using CollageAdmission.Helpers;
using CollageAdmission.Models;
using WebMatrix.WebData;

namespace CollageAdmission.Controllers
{
    [Authorize]

    public partial class AccountController : BaseController
    {
        //
        // GET: /Account/Login

        [AllowAnonymous]
        public virtual ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        //
        // POST: /Account/Login

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public virtual ActionResult Login(LoginModel model)
        {
            //if (model.ReturnUrl == null || model.ReturnUrl.Length < 2)
            model.ReturnUrl = "/Home";

            if (ModelState.IsValid && WebSecurity.Login(model.UserName, model.Password, persistCookie: model.RememberMe))
            {
                //return PartialView("_LoginSuccess");
                //return JavaScript("window.top.location.href ='/User';");

                return Redirect(model.ReturnUrl);

            }

            // If we got this far, something failed, redisplay form
            model.ErrorMessage = "نام کاربری و یا گذرواژه شما اشتباه است.";
            //ModelState.AddModelError("", "ایمیل و یا گذرواژه شما اشتباه است.");
            //return PartialView("_LoginPartial",model);
            return View("Login", model);
        }

        //
        // POST: /Account/LogOff
        /*[HttpPost]
        [ValidateAntiForgeryToken]*/
        public virtual ActionResult LogOff()
        {
            WebSecurity.Logout();
            return Redirect("/");
            //return JavaScript("window.top.location.href ='/';");
            //return PartialView("_StatusPartial");
        }


        //
        // GET: /Account/Register

        [AllowAnonymous]
        public virtual ActionResult Register()
        {
            return View();
        }

        //
        // POST: /Account/Register

        [HttpPost]
        [AllowAnonymous]
        //[ValidateAntiForgeryToken]
        public virtual ActionResult Register(RegisterModel model)
        {
            if (model.ReturnUrl == null || model.ReturnUrl.Length < 2)
                model.ReturnUrl = "/User";
            if (ModelState.IsValid)
            {
                // Attempt to register the user
                try
                {
                    WebSecurity.CreateUserAndAccount(model.UserName, model.Password, new
                    {
                        Name = model.Name,
                        Family = model.Family,
                        Field = model.Field,
                        Valence = 1,
                        Status = 1,
                        WebPage = "http://ceit.aut.ac.ir/~"
                    });
                    WebSecurity.Login(model.UserName, model.Password);

                    return JavaScript("window.top.location.href ='" + model.ReturnUrl + "?RegisterSuccess=true';");
                    //return PartialView(MVC.Account.Views._RegisterSuccess);
                }
                catch (MembershipCreateUserException e)
                {
                    model.ErrorMessage = ErrorCodeToString(e.StatusCode);
                    //ModelState.AddModelError("", ErrorCodeToString(e.StatusCode));
                }
            }

            // If we got this far, something failed, redisplay form
            return PartialView("_RegisterPartial", model);
        }

        //
        [ChildActionOnly]
        public ActionResult Info2()
        {
            var prof_date= DateTime.Parse(Database.Configs.First(p => p.Name == "prof_date_end").Value);
            var student_date = DateTime.Parse(Database.Configs.First(p => p.Name == "student_date_end").Value);
            var prof_date_pers = prof_date.ToString("dddd d MMMM yyyy ساعت hh:mm", new CultureInfo("fa-IR"));
            var student_date_pers = student_date.ToString("dddd d MMMM yyyy ساعت hh:mm", new CultureInfo("fa-IR"));
            return PartialView("_Info2", new
            {
                prof_date = prof_date,
                student_date = student_date,
                prof_date_pers = prof_date_pers,
                student_date_pers = student_date_pers
            });
        }

        //
        // GET: /Account/Manage

        public virtual ActionResult Manage(ManageMessageId? message)
        {
            ViewBag.StatusMessage =
                message == ManageMessageId.ChangePasswordSuccess ? "گذرواژه با موفقیت تغییر یافت."
                : message == ManageMessageId.SetPasswordSuccess ? "گذرواژه با موفقیت تنظیم شد."
                : message == ManageMessageId.RemoveLoginSuccess ? "ورود خارجی حذف شد."
                : "";
            ViewBag.HasLocalPassword = true;
            ViewBag.ReturnUrl = Url.Action("Manage");
            return View();
        }

        //
        // POST: /Account/Manage

        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual ActionResult Manage(LocalPasswordModel model)
        {
            var hasLocalAccount = true;
            ViewBag.HasLocalPassword = true;
            ViewBag.ReturnUrl = Url.Action("Manage");
            if (hasLocalAccount)
            {
                if (ModelState.IsValid)
                {
                    // ChangePassword will throw an exception rather than return false in certain failure scenarios.
                    bool changePasswordSucceeded;
                    try
                    {
                        Database.Users.Single(p => p.UserName == User.Identity.Name).Email = model.Email;
                        Database.Users.Single(p => p.UserName == User.Identity.Name).Hash = model.NewPassword;
                        changePasswordSucceeded = WebSecurity.ChangePassword(User.Identity.Name, model.OldPassword, model.NewPassword);
                    }
                    catch (Exception)
                    {
                        changePasswordSucceeded = false;
                    }

                    if (changePasswordSucceeded)
                    {
                        return RedirectToAction(MVC.Home.Index());
                    }
                    else
                    {
                        ModelState.AddModelError("", "گذرواژه قبلی اشتباه است.");

                    }
                }
            }
            else
            {
                // User does not have a local password so remove any validation errors caused by a missing
                // OldPassword field
                ModelState state = ModelState["OldPassword"];
                if (state != null)
                {
                    state.Errors.Clear();
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        WebSecurity.CreateAccount(User.Identity.Name, model.NewPassword);
                        return RedirectToAction("Manage", new { Message = ManageMessageId.SetPasswordSuccess });
                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError("", e);
                    }
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }


        /*
        [AllowAnonymous]
        public virtual PartialViewResult ForgetPassword(ForgetPasswordModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var passwordToken = WebSecurity.GeneratePasswordResetToken(model.Email);

                    return PartialView("_ResetPasswordPartial",
                                       new ResetPasswordModel() { ResetPasswordToken = passwordToken });
                }
                catch (Exception e)
                {
                    model.ErrorMessage = "این ایمیل وجود ندارد.";
                    //ModelState.AddModelError("Email","این ایمیل وجود ندارد.");
                }
            }


            return PartialView("_ForgetPasswordPartial", model);


        }
        [AllowAnonymous]
        [HttpPost]
        public virtual ActionResult ResetPassword(ResetPasswordModel model)
        {
            if (WebSecurity.ResetPassword(model.ResetPasswordToken, model.Password))
                return PartialView("_TextInPartial", "رمز عبور با موفقیت تغییر یافت.");
            return PartialView("_TextInPartial", "خطا رمز عبور با موفقیت تغییر نیافت.");
        }
        */
        #region Helpers
        /*
        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
        */
        public enum ManageMessageId
        {
            ChangePasswordSuccess,
            SetPasswordSuccess,
            RemoveLoginSuccess,
        }


        private static string ErrorCodeToString(MembershipCreateStatus createStatus)
        {
            // See http://go.microsoft.com/fwlink/?LinkID=177550 for
            // a full list of status codes.
            switch (createStatus)
            {
                case MembershipCreateStatus.DuplicateUserName:
                    return
                        "شما قبلا ثبت نام نموده اید، در صورتی که رمز عبور خود را فراموش کرده اید لطفا از طریق گزینه بازیابی رمز عبور اقدام فرمایید.";

                case MembershipCreateStatus.DuplicateEmail:
                    return
                        "شما قبلا ثبت نام نموده اید، در صورتی که رمز عبور خود را فراموش کرده اید لطفا از طریق گزینه بازیابی رمز عبور اقدام فرمایید.";

                case MembershipCreateStatus.InvalidPassword:
                    return "رمز عبور مجار نیست.";

                case MembershipCreateStatus.InvalidEmail:
                    return "این ایمیل معتبر نیست.";

                case MembershipCreateStatus.InvalidAnswer:
                    return "The password retrieval answer provided is invalid. Please check the value and try again.";

                case MembershipCreateStatus.InvalidQuestion:
                    return "The password retrieval question provided is invalid. Please check the value and try again.";

                case MembershipCreateStatus.InvalidUserName:
                    return "نام کاربری معتبر نیست.";

                case MembershipCreateStatus.ProviderError:
                    return "سرویس ارایه دهنده با خطا مواجه شد. لطفا به مدیر سیستم اطلاع دهید.";

                case MembershipCreateStatus.UserRejected:
                    return "سرویس ارایه دهنده کاربر را نپذیرفت. لطفا به مدیر سیستم اطلاع دهید.";

                default:
                    return "خطایی رخ داده است. لطفا مجددا تلاش نمایید.";
            }
        }
        #endregion
    }

}
