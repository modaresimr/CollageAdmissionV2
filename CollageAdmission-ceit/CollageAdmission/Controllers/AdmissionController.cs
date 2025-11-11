using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CollageAdmission.DataModel;
using CollageAdmission.Helpers;
namespace CollageAdmission.Controllers
{
    [Authorize(Roles = "Manager")]
    public partial class AdmissionController : BaseController
    {
        //
        // GET: /Admission/
        public bool isValid() {
            var time = Utils.GetSubmitTime("prof_date_end");
            if (DateTime.Now < time)
                return false;
             time = Utils.GetSubmitTime("student_date_end");
            if (DateTime.Now < time)
                return false;
            return true;
        }
        public virtual ActionResult Index(int? id,bool startFromStudent=false)
        {
            if (!isValid()) return (View("NotStarted"));
            id = id ?? 1;
            var students=Database.webpages_Roles.Single(p => p.RoleName == "Student").Users;
            //foreach (var student in students)
              //  ValidateUserTeachers(student);

            var teachers=Database.webpages_Roles.Single(p => p.RoleName == "Teacher").Users;
            //foreach (var teacher in teachers)
              //  ValidateTeacherStudents(teacher);
            
                var fieldStudents=students.Where(p => p.FieldId == id);
                var fieldTeachers=teachers.Where(p => p.FieldId == id);

            if (startFromStudent)
            {
                var ca = new CollageAdmission3(fieldStudents, fieldTeachers);
                ca.Solve();
                TempData["Log"] = ca.Log;
                return View(ca.GetResult());
            }
            else { 
                var ca=new CollageAdmission2(fieldStudents, fieldTeachers);
                ca.Solve();
                TempData["Log"] = ca.Log;
                return View(ca.GetResult());
            }


        }
        public class CharsetAttribute : ActionFilterAttribute
        {
            public override void OnActionExecuted(ActionExecutedContext filterContext)
            {
                filterContext.HttpContext.Response.Headers["Content-Type"] += ";charset=utf-8";
            }
        }
        
        [HttpGet]
        public virtual ActionResult GetPrefrencesUser(int Id)
        {
            var user = Database.Users.Single(p => p.UserId == Id);
            return PartialView(ProfessorController.GetModel(user));
        }
        private void ValidateTeacherStudents(User user)
        {
            
            var students = Database.webpages_Roles.Single(q => q.RoleName == "Student").Users.Where(p => p.Field == user.Field);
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
        private void ValidateUserTeachers(User user)
        {

            var teachers = Database.webpages_Roles.Single(q => q.RoleName == "Teacher").Users.Where(p => p.Field == user.Field);
            if (user.UserPrefrences.Count() != teachers.Count())
            {
                foreach (var up in user.UserPrefrences.ToList())
                {
                    Database.UserPrefrences.Remove(up);
                }
                teachers.ToList().Shuffle();
                int i = 1;
                foreach (var teacher in teachers)
                {
                    Database.UserPrefrences.Add(new UserPrefrence() { UserId = user.UserId, PreferenceUserId = teacher.UserId, Order = i++ });
                }
                Database.SaveChanges();
            }
        }

    }
}
