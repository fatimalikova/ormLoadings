using Microsoft.EntityFrameworkCore;
using OrmConnection2.Data;
using OrmConnection2.Models;
using System;

AppDbContext context = new AppDbContext();
//var groups = new List<Group>
//{
//    new Group { Name = "Group A", Limit = 30 },
//    new Group { Name = "Group B", Limit = 25 }
//};
//context.Groups.AddRange(groups);
//context.SaveChanges();

//var students = new List<Student>
//{
//    new Student { Name = "Alice", Age = 20 },
//    new Student { Name = "Bob", Age = 22 },
//    new Student { Name = "Charlie", Age = 23 },
//    new Student { Name = "Diana", Age = 21 }
//};
//context.Students.AddRange(students);
//context.SaveChanges();

//var studentDetails = new List<StudentDetail>
//{
//    new StudentDetail { StudentId = 1, Address = "123 Main St", PhoneNumber = "555-1234" },
//    new StudentDetail { StudentId = 2, Address = "456 Oak Ave", PhoneNumber = "555-5678" },
//    new StudentDetail { StudentId = 3, Address = "789 Pine Rd", PhoneNumber = "555-9012" },
//    new StudentDetail { StudentId = 4, Address = "321 Maple Ln", PhoneNumber = "555-3456" }
//};
//context.StudentDetails.AddRange(studentDetails);
//context.SaveChanges();


var Groups = context.Groups
    .Include(g => g.Students)
    .ThenInclude(s => s.StudentDetails)
    .ToList();
foreach (var group in Groups)
    Console.WriteLine(group);


//var allStudents = context.Students.ToList();
//foreach (var student in allStudents)
//{
//    Console.WriteLine(student);
//}






