using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4
{
    internal class Exercise
    {
    }
    class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public int CourseId { get; set; }
    }

    class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = "";
    }
}
