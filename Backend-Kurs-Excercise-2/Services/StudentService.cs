using Backend_Kurs_Excercise_2.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;

namespace Backend_Kurs_Excercise_2.Services
{
    public class StudentService : IStudentService
    {

        private readonly List<Student> _students = new();
        private int _nextId = 0;

        public IEnumerable<Student> GetAll() => _students;


        public Student? GetById(int id) => _students.FirstOrDefault(student => student.Id == id);

        public Student Create(string name, int age)
        {
            var student = new Student(_nextId++, name, age);
            if (name == null || age <= 0)
            {
                return null;
            }
            else
            {
                _students.Add(student);
                return student;
            }
        }

        public Student? Update(int id, string name, int age)
        {
            if (name == null || age <= 0)
                return null;

            var index = _students.FindIndex(student => student.Id == id);
            if (index == -1)
                return null;

            var updatedStudent = new Student(id, name, age);
            _students[index] = updatedStudent;
            return updatedStudent;
        }
        public Student? UpdateName(int id, string name) 
        {
            if (name == null)
                return null;

            var index = _students.FindIndex(student => student.Id == id);
            if (index == -1)
                return null;

            var existingStudent = _students[index];
            var updatedStudent = existingStudent with { Name = name };
            _students[index] = updatedStudent;
            return updatedStudent;
        }

        public bool Delete(int id)
        {
            var student = _students.FirstOrDefault(student => student.Id == id);
            if (student is null)
             return false;

            _students.Remove(student);
            return true;
        }






    }
}
