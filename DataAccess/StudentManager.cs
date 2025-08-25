using System.Collections.Generic;

namespace DataAccess
{
    public class StudentManager
    {
        private static int studentId = 1;
        public static int StudentId { get => studentId; set => studentId = value; }

        private static StudentManager instance;

        public static StudentManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new StudentManager();
                }
                return instance;
            }
            set => instance = value;
        }
        public List<Student> Students { get; set; }

        public StudentManager()
        {
            Students = new List<Student>();
        }
    }
}
