//using PMT.EMS.Entity;
//using System;

//namespace demo_wf
//{
//    public class Student : EntityBase
//    {
//        private int id;
//        public int Id { get => id; set => id = value; }

//        private string name;
//        public string Name { get => name; set => name = value; }

//        private string gender;
//        public string Gender { get => gender; set => gender = value; }

//        private DateTime birthday;
//        public DateTime Birthday { get => birthday; set => birthday = value; }

//        private string userName;

//        public string UserName { get => userName; set => userName = value; }

//        private string password;

//        public string Password { get => password; set => password = value; }

//        public override bool Equals(object obj)
//        {
//            if (obj == null || GetType() != obj.GetType())
//                return false;

//            Student other = (Student)obj;
//            return Id == other.Id;
//        }

//        public override int GetHashCode()
//        {
//            return Id.GetHashCode();
//        }

//        public Student() { }

//        public Student(string name, string gender, DateTime birthDay, string userName, string password)
//        {
//            Id = StudentManager.StudentId++;
//            Name = name;
//            Gender = gender;
//            Birthday = birthDay;
//            UserName = userName;
//            Password = password;
//        }

//        public override EntityBase Clone()
//        {
//            return new Student
//            {
//                Id = this.Id,
//                Name = this.Name,
//                Gender = this.Gender,
//                Birthday = this.Birthday,
//                UserName = this.UserName,
//                State = this.State,
//            };
//        }
//    }
//}
