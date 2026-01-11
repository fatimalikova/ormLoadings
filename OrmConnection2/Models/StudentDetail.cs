using System;
using System.Collections.Generic;
using System.Text;

namespace OrmConnection2.Models
{
    public class StudentDetail
    {
        public int Id { get; set; }
        public int? StudentId { get; set; }
        public string Address { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;    
        public Student Student { get; set; } = null!;

        override public string ToString()
        {
            return $"StudentDetail: Id={Id}, StudentId={StudentId}, Address={Address}, PhoneNumber={PhoneNumber}";
        }

    }
}
