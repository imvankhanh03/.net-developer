using System;
using System.Collections.Generic;
using System.Text;

namespace bai13
{
    public class StudentManager
    {
        private readonly List<Student> _students = new();
        public IReadOnlyList<Student> Students => _students.AsReadOnly();

        public bool Add(Student student)
        {
            if (_students.Any(s => s.Id == student.Id)) return false;
            _students.Add(student);
            return true;
        }

        public Student? FindById(int id) => _students.FirstOrDefault(s => s.Id == id);

        public bool Remove(int id)
        {
            var s = FindById(id);
            return s is not null && _students.Remove(s);
        }

        public IEnumerable<Student> FilterByMinGpa(double minGpa)
            => _students.Where(s => s.Gpa >= minGpa).OrderByDescending(s => s.Gpa);
    }

}
