using System;
using System.Collections.Generic;
using System.Text;

namespace OrmConnection2.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Age { get; set; }
        public int? GroupId { get; set; }
        public Group Group { get; set; } = null!;

        public List<StudentDetail> StudentDetails { get; set; } = new();
        public override string ToString()
        {
            return $"Student: Id={Id}, Name={Name}, Age={Age}, GroupId={GroupId}";
        }

    }
}
