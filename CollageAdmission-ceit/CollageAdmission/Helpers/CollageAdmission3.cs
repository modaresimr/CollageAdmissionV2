using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CollageAdmission.DataModel;

namespace CollageAdmission.Helpers
{
    public class CollageAdmission3
    {
        public string Log { get; set; }
        private readonly List<StudentPartner> _studentsPartners;		// current partners.
        private readonly List<ProfessorPartners> _professorsPartners; // current partners list for professors

        public CollageAdmission3(IEnumerable<User> students, IEnumerable<User> professors)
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
                foreach (var s in _studentsPartners)
                {
                    ProfessorPartners p;
                    while ((p = s.GetNextPrefrencePartner()) != null)
                        if (Propose(s,p))
                        {
                            UnEngage(s);
                            Engage(p, s);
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

        private bool Propose(StudentPartner student,ProfessorPartners professor)
        {
            Log += "\n";
            if (professor.HasEmptyValence())
            {
                Log += student + " assigned to " + professor + " because it doesn't have any partner";
                return true;
            }

            var old=professor.CanPropose(student);
            if (old!=null)
            {
                Log += old + " remove assgnment to " + old.Partner;
                UnEngage(old);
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

            private int _last = -1;
            public ProfessorPartners GetNextPrefrencePartner()
            {
                if (IsEngaged())
                    return null;
                if (_prefrenceList.Count - 1 <= _last)
                    return null;

                return _prefrenceList[++_last];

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
            public bool HasEmptyValence()
            {
                return _partners.Count < Valence;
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

            public StudentPartner CanPropose(StudentPartner student)
            {



                foreach (var p in _partners)
                {
                    if (_prefrenceList.IndexOf(p) > _prefrenceList.IndexOf(student))
                    {
                        return p;
                    }
                } 
                return null;
                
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