using WEBAPI_CRUD_Collections.Models;

namespace WEBAPI_CRUD_Collections.Repository.StudentRepo
{
    public interface IStudentRepository
    {
        List<Student> GetStudents();
        Student? GetStudentById(int id);
        void Add(Student student);
        void Update(Student student);
        void Delete(int rollNo);
        void DeleteAll();
        void Patch(int rollNo, string name, int age);
        bool Exists(int id);
    }
}
