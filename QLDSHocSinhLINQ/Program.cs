using System;
using System.Collections.Generic;
using System.Linq;

namespace QLDSHS
{
   
    internal class Student
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        public Student() { ID = 0; Name = ""; Age = 0; }
        public Student(int id, string name, int age) { ID = id; Name = name; Age = age; }
    }

    internal static class Extensions
    {
 
        public static void PrintEach(this IEnumerable<Student> list, Action<Student> printOne)
        {
            if (list == null) return;
            foreach (var s in list)
            {
                printOne(s);
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
         
            var students = new List<Student>
            {
                new Student(1, "An", 15),
                new Student(2, "Hùng", 18),
                new Student(3, "Cường", 22),
                new Student(4, "Bình", 21),
                new Student(5, "Tân", 20)
            };

         
            void PrintRow(Student s) =>
                Console.WriteLine($"| {s.ID,2} | {s.Name,-10} | {s.Age,3} |");

           
            void PrintHeader(string title)
            {
                Console.WriteLine();
                Console.WriteLine("=== " + title + " ===");
                Console.WriteLine("+----+------------+-----+");
                Console.WriteLine("| ID | Name       | Age |");
                Console.WriteLine("+----+------------+-----+");
            }

            // a
            PrintHeader("a) Toàn bộ học sinh");
            students.PrintEach(PrintRow);

            // b
            var age15to18 = students.Where(s => s.Age >= 15 && s.Age <= 18);
            PrintHeader("b) Học sinh tuổi từ 15 đến 18");
            if (age15to18.Any()) age15to18.PrintEach(PrintRow);
            else Console.WriteLine("Không có học sinh thỏa điều kiện.");

            // c
            var startsWithA = students.Where(s =>
                !string.IsNullOrWhiteSpace(s.Name) &&
                s.Name.StartsWith("A", StringComparison.CurrentCultureIgnoreCase));
            PrintHeader("c) Tên bắt đầu bằng 'A'");
            if (startsWithA.Any()) startsWithA.PrintEach(PrintRow);
            else Console.WriteLine("Không có học sinh có tên bắt đầu bằng 'A'.");

            // d
            int totalAge = students.Sum(s => s.Age);
            Console.WriteLine();
            Console.WriteLine($"d) Tổng tuổi tất cả học sinh: {totalAge}");

            // e
            int maxAge = students.Max(s => s.Age);
            var oldest = students.Where(s => s.Age == maxAge);
            PrintHeader("e) Học sinh có tuổi lớn nhất");
            Console.WriteLine($"Tuổi lớn nhất = {maxAge}");
            oldest.PrintEach(PrintRow);

            // f
            var sorted = students.OrderBy(s => s.Age).ThenBy(s => s.Name);
            PrintHeader("f) Danh sách sắp xếp theo tuổi (tăng dần)");
            sorted.PrintEach(PrintRow);

            Console.WriteLine();
            Console.WriteLine("Nhấn phím bất kỳ để kết thúc...");
            Console.ReadKey();
        }
    }
}
