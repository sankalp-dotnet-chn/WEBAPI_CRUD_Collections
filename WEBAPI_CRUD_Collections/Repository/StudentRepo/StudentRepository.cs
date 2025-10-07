using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Xml.Linq;
using WEBAPI_CRUD_Collections.Models;

namespace WEBAPI_CRUD_Collections.Repository.StudentRepo
{
    public class StudentRepository : IStudentRepository
    {
        private static List<Student> _students = new List<Student>
        {
            new Student {  RollNo = 1, Name = "Stud1", Age = 30 },
            new Student { RollNo = 2, Name = "Stud2",  Age = 10 },
            new Student { RollNo = 3, Name = "Stud3", Age = 20 }
        };

        public void Add(Student student)
        {
            _students.Add(student);
        }

        public void Delete(int rollNo)
        {
            _students.Remove(GetStudentById(rollNo));
        }

        public void DeleteAll()
        {
            _students.Clear();
        }

        public bool Exists(int id)
        {
            Student? temp = _students.Find(s => s.RollNo == id);
            return temp != null;
        }

        public Student? GetStudentById(int id)
        {
            Student? temp = _students.Find(s => s.RollNo == id);
            return temp;
        }

        public List<Student> GetStudents()
        {
            return _students;
        }

        public void Patch(int rollNo, string name, int age)
        {
            Student? temp = _students.Find(s => s.RollNo == rollNo);
            if (temp != null) { 
                temp.Name = name;
                temp.Age = age;
            }
        }

        public void Update(Student student)
        {
            Student? temp = _students.Find(s => s.RollNo == student.RollNo);
            if (temp != null)
            {
                temp.Name = student.Name;
                temp.Age = student.Age; 
            }
        }
    }
}
