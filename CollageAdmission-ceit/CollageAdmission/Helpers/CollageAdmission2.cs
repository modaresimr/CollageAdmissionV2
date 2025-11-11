using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CollageAdmission.DataModel;

namespace CollageAdmission.Helpers
{
    public class CollageAdmission2
    {
        public string Log { get; set; }
        private readonly List<StudentPartner> _studentsPartners;		// current partners.
        private readonly List<ProfessorPartners> _professorsPartners; // current partners list for professors

        public CollageAdmission2(IEnumerable<User> students, IEnumerable<User> professors)
        {
            _studentsPartners = students.Select(p => new StudentPartner(p)).ToList();
            _professorsPartners = professors.Select(p => new ProfessorPartners(p)).ToList();
            _professorsPartners.ForEach(q => q.SetPrefrences(_studentsPartners));
            _studentsPartners.ForEach(q => q.SetPrefrences(_professorsPartners));
        }

        // Solves the stable marriage problem.
        public void Solve()
        {

            var done = false;
            while (!done)
            {
                done = true;
                foreach (var professor in _professorsPartners)
                {
                    StudentPartner student;
                    while ((student = professor.GetNextPrefrencePartner()) != null)
                        if (Propose(professor, student))
                        {
                            UnEngage(student);
                            Engage(professor, student);
                            done = false;
                            break;
                        }

                }
            }
        }

        private void Engage(ProfessorPartners professor, StudentPartner student)
        {
            professor.AddPartner(student);
            student.Partner = professor;
        }

        private void UnEngage(StudentPartner student)
        {
            if (student.IsEngaged())
            {
                student.Partner.Unengage(student);
                student.Unengage();
            }
        }

        private bool Propose(ProfessorPartners professor, StudentPartner student)
        {
            Log += "\n";
            if (!student.IsEngaged())
            {
                Log += student + " assigned to " + professor + " because it doesn't have any partner";
                return true;
            }

            if (student.GetRank(professor) < student.GetRank(student.Partner))
            {
                Log += student + " remove assgnment to " + student.Partner + "(Rank:" + student.GetRank(student.Partner) + ") because "+ professor+"(Rank:"+student.GetRank(professor)+") has better rank.";
                return true;
            }
            Log += "Current is better. "+student + " " + student.Partner + "(Rank:" + student.GetRank(student.Partner) + ") proposed: " + professor + "(Rank:" + student.GetRank(professor) + ").";
            return false;
        }

        public Dictionary<User, User> GetResult()
        {
            Dictionary<User, User> result = new Dictionary<User, User>();
            foreach (var studentPartner in _studentsPartners)
            {
                var partner = studentPartner.Partner == null ? new User() : studentPartner.Partner.Mine;
                result.Add(studentPartner.Mine, partner);
            }
            return result;
        }








        //////////////////////////////////////////////
        private abstract class Partner
        {
            protected Partner(User mine)
            {
                Mine = mine;
            }
            public User Mine { get; private set; }
            public override string ToString()
            {
                return Name()+"("+Mine.Family+")";
            }

            protected abstract string Name();
        }

        private class StudentPartner : Partner
        {
            
            public StudentPartner(User mine)
                : base(mine)
            {

                var tmp = mine.UserPrefrences.OrderBy(p => p.Order);
            }


            public ProfessorPartners Partner { get; set; }

            public void Unengage()
            {
                Partner = null;
            }


            private List<ProfessorPartners> _prefrenceList;

            public void SetPrefrences(IEnumerable<ProfessorPartners> partners)
            {
                _prefrenceList = Mine.UserPrefrences.OrderBy(p => p.Order).Select(p => partners.Single(q => q.Mine.UserId == p.PreferenceUserId)).ToList();
            }

            public int GetRank(ProfessorPartners professor)
            {
                return _prefrenceList.IndexOf(professor);
            }

            public bool IsEngaged()
            {
                return Partner != null;
            }

            protected override string Name()
            {
                return "Student";
            }
        }

        private class ProfessorPartners : Partner
        {
            
            private List<StudentPartner> _prefrenceList;

            public ProfessorPartners(User mine)
                : base(mine)
            {
            }
            public void SetPrefrences(IEnumerable<StudentPartner> students)
            {
                _prefrenceList = Mine.UserPrefrences.OrderBy(p => p.Order).Select(p => students.Single(q => q.Mine.UserId == p.PreferenceUserId)).ToList();
            }

            private int _last = -1;
            public StudentPartner GetNextPrefrencePartner()
            {
                if (!HasEmptyValence())
                    return null;
                if (_prefrenceList.Count-1 <= _last)
                    return null;

                return _prefrenceList[++_last];

            }


            private int Valence
            {
                get { return Mine.Valence; }
            }
            public bool AddPartner(StudentPartner partner)
            {
                if (!HasEmptyValence())
                    return false;
                partner.Unengage();
                _partners.AddLast(partner);
                return true;
            }
            private readonly LinkedList<StudentPartner> _partners = new LinkedList<StudentPartner>();

            public bool HasEmptyValence()
            {
                return _partners.Count < Valence;
            }
            public void Unengage(StudentPartner studentPartner)
            {
                _partners.Remove(studentPartner);
                //studentPartner.Unengage();
            }
            protected override string Name()
            {
                return "Professor";
            }
        }
    }

}