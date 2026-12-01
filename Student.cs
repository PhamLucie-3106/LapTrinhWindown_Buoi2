using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    internal class Student
    {
        //Property
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        // Constructor mặc định
        public Student() { }

        // Constructor có tham số
        public Student(int id, string name, int age)
        {
            Id = id;
            Name = name;
            Age = age;
        }

        // Hàm Show 
        public void Show()
        {
            Console.WriteLine($"ID: {Id,-3} | Tên: {Name,-15} | Tuổi: {Age}");
        }
    }
}
