using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>
            {
                new Student(1, "Nguyen Van Anh", 20),
                new Student(2, "Tran Thi Binh", 21),
                new Student(3, "Le Van Chanh", 22),
                new Student(4, "Pham Thi Dung", 23),
                new Student(5, "Hoang Van Em", 24),
                new Student(1, "Nguyen Thi An", 16),         
                new Student(2, "Tran Thi Binh", 21),
                new Student(3, "Tran Hoai Tung", 18),    
                new Student(4, "Pham Thi Diem", 15),  
                new Student(5, "Hoang Van Hoang", 24)
            };

            // a. In danh sách toàn bộ học sinh
            Console.WriteLine("Cau a:");
            foreach (var s in students)
            {
                Console.WriteLine($"ID: {s.Id} | Ten: {s.Name} | Tuoi: {s.Age}");
            }
            Console.WriteLine("\n");

            // b. Tìm và in ra danh sách học sinh có tuổi từ 15 đến 18
            Console.WriteLine("Cau b:");
            var Tuoi15Den18 = students.Where(s => s.Age >= 15 && s.Age <= 18);
            foreach (var s in Tuoi15Den18)
            {
                Console.WriteLine($"ID: {s.Id} | Ten: {s.Name} | Tuoi: {s.Age}");
            }
            Console.WriteLine("\n");

            // c. Tìm và in ra học sinh có tên bắt đầu bằng chữ "A"
            Console.WriteLine("Cau c:");
            var TenBatDauA = students.Where(s => s.Name.Split(' ').Last().StartsWith("A"));
            foreach (var s in TenBatDauA)
            {
                Console.WriteLine($"ID: {s.Id} | Ten: {s.Name} | Tuoi: {s.Age}");
            }
            Console.WriteLine("\n");

            // d. Tính tổng tuổi của tất cả học sinh
            Console.WriteLine("Cau d:");
            int TongTuoi = students.Sum(s => s.Age);
            Console.WriteLine($"Tong tuoi cua tat ca hoc sinh: {TongTuoi}");
            Console.WriteLine("\n");

            // e. Tìm và in ra học sinh có tuổi lớn nhất
            Console.WriteLine("Cau e:");
            int MaxAge = students.Max(s => s.Age);
            var LonTuoiNhat = students.Where(s => s.Age == MaxAge);
            foreach (var s in LonTuoiNhat)
            {
                Console.WriteLine($"ID: {s.Id} | Ten: {s.Name} | Tuoi: {s.Age}");
            }
            Console.WriteLine("\n");

            // f. Sắp xếp danh sách học sinh theo tuổi tăng dần và in ra
            Console.WriteLine("Cau f:");
            var SapXep = students.OrderBy(s => s.Age);
            foreach (var s in SapXep)
            {
                Console.WriteLine($"ID: {s.Id} | Ten: {s.Name} | Tuoi: {s.Age}");
            }

            Console.ReadKey();
        }
    }
}
