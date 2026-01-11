using Azure;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrmConnection2.Models
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Limit { get; set; }
        public List<Student> Students { get; set; } = null!;
        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Limit: {Limit}";
//, StudentName: { string.Join(","),Students.Select(s => s.Name).ToList()}
           
        }
    }
}
