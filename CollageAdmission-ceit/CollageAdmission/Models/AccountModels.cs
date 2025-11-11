using System;
using System.Data.Entity;
using System.Web.Mvc;
using CollageAdmission.DataModel;
using CollageAdmission.Helpers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;

namespace CollageAdmission.Models
{
    public class UsersContext : DbContext
    {
        public UsersContext()
            : base("DefaultConnection")
        {
        }

        public DbSet<User> Users { get; set; }
    }

    [System.ComponentModel.DataAnnotations.Schema.Table("Users")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }
        public string UserName { get; set; }
        //public string Password { get; set; }
    }

    public class RegisterExternalLoginModel
    {
        [Required(ErrorMessage = " {0} الزامی است.")]
        [Display(Name = "ایمیل")]
        public string Email { get; set; }
        public string ExternalLoginData { get; set; }
    }

    public class LocalPasswordModel
    {

        [EmailValidation(ErrorMessage = "{0} باید در قالب مناسب باشد.")]
        [Required(ErrorMessage = " {0} الزامی است.")]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "ایمیل")]
        public string Email { get; set; }

        public string Name { get; set; }
        

        [Required(ErrorMessage = " {0} الزامی است.")]
        [DataType(DataType.Password)]
        [Display(Name = "گذرواژه فعلی")]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = " {0} الزامی است.")]
        [StringLength(100, ErrorMessage = "{0} باید حداقل  {2} کاراکتر باشد.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "گذرواژه جدید")]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "تکرار گذرواژه جدید")]
        
        public string ConfirmPassword { get; set; }
    }

    public class LoginModel
    {


        [StringLength(100, ErrorMessage = "{0} باید حداقل  {2} کاراکتر باشد.", MinimumLength = 2)]
        [Required(ErrorMessage = " {0} الزامی است.")]
        [DataType(DataType.Text)]
        [Display(Name = "نام کاربری")]
        public string UserName { get; set; }

//        [EmailValidation(ErrorMessage = "{0} باید در قالب مناسب باشد.")]
//        [Required(ErrorMessage = " {0} الزامی است.")]
//        [DataType(DataType.EmailAddress)]
//        [Display(Name = "ایمیل")]
//        public string Email { get; set; }

        [Required(ErrorMessage = " {0} الزامی است.")]
        [DataType(DataType.Password)]
        [Display(Name = "گذرواژه")]
        public string Password { get; set; }

        [Display(Name = "مرا به خاطر بسپار")]
        public bool RememberMe { get; set; }
        public string ErrorMessage { get; set; }

        public string ReturnUrl { get; set; }
    }

    public class RegisterModel
    {
        [StringLength(100, ErrorMessage = "{0} باید حداقل  {2} کاراکتر باشد.", MinimumLength = 6)]
        [Required(ErrorMessage = " {0} الزامی است.")]
        [DataType(DataType.Text)]
        [Display(Name = "نام کاربری")]
        public string UserName { get; set; }

//        [EmailValidation(ErrorMessage = "{0} باید در قالب مناسب باشد.")]
//        [Required(ErrorMessage = " {0} الزامی است.")]
//        [DataType(DataType.EmailAddress)]
//        [DisplayName("ایمیل")]
//        public string Email { get; set; }

        [Required(ErrorMessage = " {0} الزامی است.")]
        [StringLength(100, ErrorMessage = "{0} باید حداقل  {2} کاراکتر باشد.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [DisplayName("گذرواژه")]
        public string Password { get; set; }


        [DataType(DataType.Password)]
        [Display(Name = "تکرار گذرواژه")]
        
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = " {0} الزامی است.")]
        [StringLength(100, ErrorMessage = "{0} باید حداقل  {2} کاراکتر باشد.", MinimumLength = 3)]
        [DisplayName("نام")]
        public string Name { get; set; }

        [Required(ErrorMessage = " {0} الزامی است.")]
        [StringLength(100, ErrorMessage = "{0} باید حداقل  {2} کاراکتر باشد.", MinimumLength = 3)]
        [DisplayName("نام خانوادگی")]
        public string Family { get; set; }

        [Required(ErrorMessage = " {0} الزامی است.")]
        [DisplayName("گرایش")]
        public int Field { get; set; }


        public string ReturnUrl { get; set; }

        public string ErrorMessage { get; set; }
    }
    public class ForgetPasswordModel
    {
        [EmailValidation(ErrorMessage = "{0} باید در قالب مناسب باشد.")]
        [Required(ErrorMessage = " {0} الزامی است.")]
        [DataType(DataType.EmailAddress)]
        [DisplayName("ایمیل")]
        public string Email { get; set; }

        public string ErrorMessage { get; set; }
    }

    public class ResetPasswordModel
    {

        [DisplayName("کد فعال سازی")]
        [Required(ErrorMessage = " {0} الزامی است.")]
        public string ResetPasswordToken { get; set; }

        [Required(ErrorMessage = " {0} الزامی است.")]
        [StringLength(100, ErrorMessage = "{0} باید حداقل  {2} کاراکتر باشد.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [DisplayName("گذرواژه جدید")]
        public string Password { get; set; }


        [DataType(DataType.Password)]
        [Display(Name = "تکرار گذرواژه")]
        
        public string ConfirmPassword { get; set; }



    }

    public class ExternalLogin
    {
        public string Provider { get; set; }
        public string ProviderDisplayName { get; set; }
        public string ProviderUserId { get; set; }
    }
}