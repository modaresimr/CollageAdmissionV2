using System;
using System.Collections.Generic;
using System.Linq;
using CollageAdmission.DataModel;

namespace CollageAdmission.Helpers
{
    public class Admission
    {
        private readonly List<User> _students;
        private readonly List<User> _professors;

        private const int PartnerNone = -1;
        private const int RankNone = -1;
        public int Numstudents, Numprofessors; // number of couples for this problem.
        public int MaxValence = 0;
        public double[] ProfessorsValence;
        public int[,] StudentsPreferences, ProfessorsPreferences;
        private readonly Partner[] _studentsPartners;		// current partners.
        private readonly Partner[,] _professorsPartners; // current partners list for professors

        private class Partner
        {
            // Id of the partner.
            public int Id = PartnerNone;

            // for students, rank of the partner considered so far.
            // For professors, rank of the partner so far (the one in _id).
            public int Rank = RankNone;
        }
        public Admission(List<User> students, List<User> professors)
        {
            _students = students;
            _professors = professors;
            Numstudents = students.Count;
            Console.WriteLine("Please Enter number of students:" + Numstudents);
            //Set number of professors
            int numprofessors = professors.Count;
            Console.WriteLine("Please Enter number of Professors:" + numprofessors);

            var professorsValence = new double[numprofessors * numprofessors];
            int maxValence = 0;
            //set valence of each professor
            Console.WriteLine("Please enter valence of each professor");
            for (int i = 0; i < numprofessors; i++)
            {

                professorsValence[i] = professors[i].Valence;
                Console.WriteLine("valence of professor " + professors[i].Name + " " + professors[i].Family + ":" + professorsValence[i]);
            }
            //    	//find common professors
            //    	
            var halfValence = 0;
            for (var i = 0; i < numprofessors; i++)
            {
                if (Math.Abs(professorsValence[i] % 1 - 0.5) < .1)
                {
                    halfValence++;
                    professorsValence[i] = (float)(professorsValence[i] - 0.5);
                }
            }
            //find max valence
            for (var i = 0; i < professorsValence.Count(); i++)
            {
                if (professorsValence[i] > maxValence)
                    maxValence = (int)professorsValence[i];
            }

            var numOfCommons = halfValence * (halfValence - 1) / 2;
            numprofessors = numprofessors + numOfCommons;
            for (var i = numprofessors - numOfCommons; i < numprofessors; i++)
            {
                professorsValence[i] = 1;
            }
            //Initialization of global parameters after determining final numprofessors
            Numprofessors = numprofessors;
            MaxValence = maxValence;

            _studentsPartners = new Partner[Numstudents];
            _professorsPartners = new Partner[Numprofessors, MaxValence];
            ProfessorsValence = new double[Numprofessors];
            ProfessorsValence = professorsValence;

            for (int i = 0; i < Numstudents; i++)
            {
                _studentsPartners[i] = new Partner();
            }
            for (var i = 0; i < Numprofessors; i++)
            {
                for (var j = 0; j < (int)ProfessorsValence[i]; j++)
                {
                    _professorsPartners[i, j] = new Partner();
                }
            }

            StudentsPreferences = new int[Numstudents, Numprofessors];
            ProfessorsPreferences = new int[Numprofessors, Numstudents];
            for (var i = 0; i < Numstudents; i++)
            {
                for (var j = 0; j < Numprofessors; j++)
                {
                    StudentsPreferences[i, j] = 0;
                }
            }
            //set list of preferences for each student
            Console.WriteLine("Please Enter preferences for students.first Prof.ID is 0; seperate them numbers using comma.");
            for (var i = 0; i < Numstudents; i++)
            {

                int[] studentsPreferences = new int[Numprofessors];
                var studentsPreferencesString = students[i].UserPrefrences.OrderBy(p => p.Order).ToList();
                if (Numprofessors != studentsPreferencesString.Count())
                    Console.Error.WriteLine("config error!");
                Console.WriteLine("student " + i + " : " + studentsPreferencesString);
                for (var j = 0; j < studentsPreferences.Count(); j++)
                {
                    studentsPreferences[j] = professors.IndexOf(studentsPreferencesString[j].PreferenceUser);
                }
                SetstudentPreferences(i, studentsPreferences);
            }
            //Set list of preferences for each professor
            Console.WriteLine("Please Enter preferences for professors. first Stu.ID is 0; seperate them numbers using comma");
            for (var i = 0; i < Numprofessors; i++)
            {
                int[] professorsPreferences = new int[Numstudents];
                var professorsPreferencesString = professors[i].UserPrefrences.OrderBy(p => p.Order).ToList();
                if (Numstudents != professorsPreferencesString.Count)
                    Console.Error.WriteLine("config error!");
                Console.WriteLine("professors" + i + " : " + professorsPreferencesString);
                for (var j = 0; j < professorsPreferences.Count(); j++)
                {
                    professorsPreferences[j] = students.IndexOf(professorsPreferencesString[j].PreferenceUser);
                }
                SetprofessorPreferences(i, professorsPreferences);
            }
        }

        public void SetstudentPreferences(int student, int[] preferences)
        {
            if ((preferences != null) && (preferences.Count() == Numprofessors))
            {
                for (var i = 0; i < preferences.Count(); i++)
                {
                    StudentsPreferences[student, i] = preferences[i];
                }

            }
            else
            {
                throw new Exception("Wrong size for preferences for student " + student + ": expected: " + Numprofessors + ", actual: " + (preferences == null ? 0 : preferences.Count()));
            }
        }

        public void SetprofessorPreferences(int professor, int[] preferences)
        {
            if ((preferences != null) && (preferences.Count() == Numstudents))
            {
                for (int i = 0; i < preferences.Count(); i++)
                {
                    ProfessorsPreferences[professor, i] = preferences[i];
                }

            }
            else
            {
                throw new Exception("Wrong size for preferences for professor " + professor + ": expected: " + Numstudents + ", actual: " + (preferences == null ? 0 : preferences.Count()));
            }
        }

        // Solves the stable marriage problem.
        public void Solve()
        {
            // Randomly order students and pick them in that order.
            var studentsOrder = new List<int>(Numstudents);
            for (var i = 0; i < Numstudents; i++)
            {
                studentsOrder.Add(i);
            }
            studentsOrder.Shuffle();
            // We now have a random ordering of students.

            var done = false;
            while (!done)
            {
                // Find the first unengaged student.
                var student = -1;
                for (var i = 0; i < Numstudents; i++)
                {
                    if (_studentsPartners[i].Id == PartnerNone)
                    {
                        student = i;
                        break;
                    }
                }

                if (student >= 0)
                {
                    // Propose to the highest preference professor,
                    // that this student has not proposed to yet.
                    var partner = _studentsPartners[student];

                    for (var i = partner.Rank + 1; i < Numprofessors; i++)
                    {
                        if (Propose(student, StudentsPreferences[student, i]))
                        {
                            // Proposal accepted. No longer unengaged.
                            // Congratulations!
                            partner.Rank = i;
                            break;
                        }
                    }
                }
                else
                {
                    // No unengaged student found. We are done!
                    done = true;
                }
            }
            
        }

        public Dictionary<User, User> GetResult()
        {
            Dictionary<User,User> result=new Dictionary<User, User>();
            for (int i = 0; i < Numstudents; i++)
            {
                
                int professor = _studentsPartners[i].Id;
                if (professor == PartnerNone)
                {
                    result.Add(_students[i],null);
                 
                }
                else
                {
                    result.Add(_students[i], _professors[_studentsPartners[i].Id]);
                    //sb += ("Professor[" + (char)(_studentsPartners[i].Id + 'A') + "]");
                    int studentsPreferenceOfprofessor = Rank(i, professor, true);
                    int professorsPreferenceOfstudent = Rank(i, professor, false);
                    Console.WriteLine("\t[Student-gets-preference: " + studentsPreferenceOfprofessor + ", Professor-gets-preference : " + professorsPreferenceOfstudent + "]");
                }
                
            }
            return result;
        }
        // Given student bends down on one knee and proposes to the given professor.
        // Returns true if the professor accepts the proposal, false otherwise.
        // This method has the side effect of storing the proposal, if accepted.
        private bool Propose(int student, int professor)
        {
            bool proposalAccepted = false;

            var professorsCurrentPartners = new Partner[MaxValence];
            for (var i = 0; i < professorsCurrentPartners.Count(); i++)
            {
                professorsCurrentPartners[i] = _professorsPartners[professor, i];
            }
            //professorsCurrentPartners = _professorsPartners[professor];
            var professorsPreferenceForstudent = Rank(student, professor, false); // lower value means higher preference.

            for (var i = 0; i < professorsCurrentPartners.Count(); i++)
            {
                if (professorsCurrentPartners[i].Id == PartnerNone)
                {
                    //        		professors partners are less than valence. so accepts the proposal
                    professorsCurrentPartners[i].Id = student;
                    professorsCurrentPartners[i].Rank = professorsPreferenceForstudent;
                    proposalAccepted = true;
                    break;
                }
                if (professorsPreferenceForstudent < professorsCurrentPartners[i].Rank)
                {
                    // professor accepts proposal since it is better than her current one.
                    // Her current fiancee becomes unengaged.
                    _studentsPartners[professorsCurrentPartners[i].Id].Id = PartnerNone;
                    // Accept the new proposal.
                    professorsCurrentPartners[i].Id = student;
                    professorsCurrentPartners[i].Rank = professorsPreferenceForstudent;
                    proposalAccepted = true;
                    break;
                }
            }

            if (proposalAccepted)
            {
                // Update student's partner status, since proposal was accepted.
                var studentsCurrentPartner = _studentsPartners[student];
                studentsCurrentPartner.Id = professor;
                studentsCurrentPartner.Rank = Rank(student, professor, true);
            }

            return proposalAccepted;
        }

        // Gets the rank of the given student/professor for the given professor/student.
        // O(n) runtime complexity.
        private int Rank(int student, int professor, bool rankOfprofessorForstudent)
        {
            if (rankOfprofessorForstudent)
            {
                //int[] preferenceList = StudentsPreferences[student];
                for (var i = 0; i < Numprofessors; i++)
                {
                    if (StudentsPreferences[student, i] == professor)
                    {
                        return i;
                    }
                }
            }
            else
            {

                for (int i = 0; i < Numstudents; i++)
                {
                    if (ProfessorsPreferences[professor, i] == student)
                    {
                        return i;
                    }
                }
            }
            return -1; // Never executed.
        }

        // Verifies that the given solution is a stable marriage.
        // Returns true if marriage is stable, false otherwise.
        public void Verify()
        {
            for (var i = 0; i < Numstudents; i++)
            {
                if (!Verifystudent(i))
                {
                    return;
                }
            }
            for (var i = 0; i < Numprofessors; i++)
            {
                if (!Verifyprofessor(i))
                {
                    return;
                }
            }

            Console.WriteLine("Marriage is STABLE.");
        }

        // For the guy M1, there should be no professor W2
        // higher than his current fiancee W1,
        // such that W2 prefers M1 over her fiancee M2.
        private bool Verifystudent(int student)
        {
            Partner fiancee = _studentsPartners[student]; // W1


            // Get fiancee's rank for the student.
            int fianceeRank = Rank(student, fiancee.Id, true);

            // Get all professors preferred over current fiancee.
            for (int i = 0; i < fianceeRank; i++)
            {
                int w2 = StudentsPreferences[student, i]; // W2
                int rankOfM1ForW2 = Rank(student, w2, false);
                for (int j = 0; j < ProfessorsValence[w2]; j++)
                {
                    Partner m2 = _professorsPartners[w2, j]; // M2
                    int rankOfM2ForW2 = Rank(m2.Id, w2, false);
                    if (rankOfM1ForW2 < rankOfM2ForW2)
                    { // M1 preferred over M2
                        Console.Error.WriteLine("student[" + student + "]-professor[" + fiancee.Id + "] ");
                        Console.Error.WriteLine("student[" + m2.Id + "]-professor[" + w2 + "] - UNSTABLE!");
                        Console.Error.WriteLine("student[" + student + "] prefers professor[" + w2 + "] (" + i + ") over professor[" + fiancee.Id + "] (" + fianceeRank + ")");
                        Console.Error.WriteLine("professor[" + w2 + "] prefers student[" + student + "] (" + rankOfM1ForW2 + ") over student[" + m2.Id + "] (" + rankOfM2ForW2 + ")");
                        Console.Error.WriteLine();
                        return false;
                    }
                }

            }

            // No instability detected for this student.
            return true;
        }

        // For the professor W1, there should be no student M2
        // higher than her current fiancee M1,
        // such that M2 prefers W1 over his fiancee W2.
        private bool Verifyprofessor(int professor)
        {
            var fiancee = new Partner[(int)ProfessorsValence[professor]];
            var fianceeRank = new int[(int)ProfessorsValence[professor]];
            for (int i = 0; i < ProfessorsValence[professor]; i++)
            {

                fiancee[i] = _professorsPartners[professor, i]; // M1
                //var preferences = ProfessorsPreferences[professor];
                // Get fiancee's rank for the professor.
                fianceeRank[i] = Rank(fiancee[i].Id, professor, false);
                // Get all students preferred over current fiancee.
                for (int j = 0; j < fianceeRank[i]; j++)
                {
                    int m2 = ProfessorsPreferences[professor, j]; // M2
                    int rankOfW1ForM2 = Rank(m2, professor, true);
                    Partner w2 = _studentsPartners[m2]; // W2
                    int rankOfW2ForM2 = Rank(m2, w2.Id, true);
                    if (rankOfW1ForM2 < rankOfW2ForM2)
                    { // W1 preferred over W2

                        Console.Error.WriteLine("student[" + m2 + "]-professor[" + w2.Id + "]");
                        Console.Error.WriteLine("student[" + fiancee[i].Id + "]-professor[" + professor + "]");
                        Console.Error.WriteLine("student[" + m2 + "] prefers professor[" + professor + "] (" + rankOfW1ForM2 + ") over professor[" + w2.Id + "] (" + rankOfW2ForM2 + ")");
                        Console.Error.WriteLine("professor[" + professor + "] prefers student[" + m2 + "] (" + i + ") over student[" + fiancee[i].Id + "] (" + fianceeRank + ")");
                        return false;
                    }
                }
            }
            // No instability detected for this student.
            return true;
        }

        public static void Main(String[] args)
        {



            //                CollegeAdmission sm = new CollegeAdmission();
            //              var sm = new CollegeAdmission();
            //              Console.WriteLine("\n=================================SOLVING============================");
            //                sm.Solve();
            //                Console.WriteLine(sm);
            //                sm.Verify();

        }


        public override String ToString()
        {

            var sb = "";
            sb += ("Preferences for Students\n");
            for (var i = 0; i < Numstudents; i++)
            {
                sb += ("student[" + i + "]: ");
                for (int j = 0; j < Numprofessors; j++)
                {
                    sb += (StudentsPreferences[i, j]);
                    sb += (" ");
                }
                sb += ("\n");
            }

            sb += ("\nPreferences for Professors\n");
            for (int i = 0; i < Numprofessors; i++)
            {
                sb += ("professor[" + i + "]: ");
                for (int j = 0; j < Numstudents; j++)
                {
                    sb += (ProfessorsPreferences[i, j]);
                    sb += (" ");
                }
                sb += ("\n");
            }

            sb += ("\nSOLUTION\n");
            for (int i = 0; i < Numstudents; i++)
            {
                sb += ("Student[" + i + "]");
                sb += (" + ");
                int professor = _studentsPartners[i].Id;
                if (professor == PartnerNone)
                {
                    sb += ("NONE");
                }
                else
                {
                    sb += ("Professor[" + (char)(_studentsPartners[i].Id + 'A') + "]");
                    int studentsPreferenceOfprofessor = Rank(i, professor, true);
                    int professorsPreferenceOfstudent = Rank(i, professor, false);
                    sb += ("\t[Student-gets-preference: " + studentsPreferenceOfprofessor + ", Professor-gets-preference : " + professorsPreferenceOfstudent + "]");
                }
                sb += ("\n");
            }

            return sb;
        }

    }


}