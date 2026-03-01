using Backend_Kurs_Excercise_2.Models;

namespace Backend_Kurs_Excercise_2.Services
{
    
    public interface IStudentService
    {
        Student Create(string name, int id);
        Student GetById(int id);
        IEnumerable<Student> GetAll();
        Student? Update(int id, string name, int age);
        Student? UpdateName(int id, string name);
        bool Delete(int id);
        
    }
}
