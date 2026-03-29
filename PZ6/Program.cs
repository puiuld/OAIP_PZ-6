using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ6
{
    class RectParallelepiped
    {
        private double a, b, h;
        public double A
        {
            get { return a; }
            set
            {
                if (value <= 0) throw new ArgumentException("a > 0");
                a = value;
            }
        }
        public double B
        {
            get { return b; }
            set
            {
                if (value <= 0) throw new ArgumentException("b > 0");
                b = value;
            }
        }
        public double H
        {
            get { return h; }
            set
            {
                if (value <= 0) throw new ArgumentException("h > 0");
                h = value;
            }
        }
        public RectParallelepiped(double a, double b, double h)
        {
            A = a;
            B = b;
            H = h;
        }
        public void Print()
        {
            Console.WriteLine($"a={A}, b={B}, h={H}");
        }
        public double Volume()
        {
            return A * B * H;
        }
        public double SurfaceArea()
        {
            return 2 * (A * B + A * H + B * H);
        }
    }
    class Student
    {
        public string Group;
        public string Name;
        private int[] marks = new int[3];
        public Student(string group, string name, int m1, int m2, int m3)
        {
            Group = group;
            Name = name;

            marks[0] = m1;
            marks[1] = m2;
            marks[2] = m3;
        }
        // Индексатор
        public int this[int i]
        {
            get
            {
                if (i < 0 || i > 2) throw new IndexOutOfRangeException();
                return marks[i];
            }
            set
            {
                if (i < 0 || i > 2) throw new IndexOutOfRangeException();
                if (value < 2 || value > 5)
                    throw new ArgumentException("Оценка 2-5");

                marks[i] = value;
            }
        }
        public bool IsGood()
        {
            return marks[0] >= 4 && marks[1] >= 4 && marks[2] >= 4;
        }
        public void Print()
        {
            Console.WriteLine($"{Name}, группа {Group}, оценки: {marks[0]}, {marks[1]}, {marks[2]}");
        }
    }
    // ===================== MAIN =====================
    class Program
    {
        static void Main()
        {
            // ===== ЗАДАНИЕ 3 =====
            Console.Write("Введите N параллелепипедов: ");
            int n = int.Parse(Console.ReadLine());
            RectParallelepiped[] arr = new RectParallelepiped[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nПараллелепипед {i + 1}:");

                Console.Write("a: ");
                double a = double.Parse(Console.ReadLine());

                Console.Write("b: ");
                double b = double.Parse(Console.ReadLine());

                Console.Write("h: ");
                double h = double.Parse(Console.ReadLine());

                arr[i] = new RectParallelepiped(a, b, h);
            }
            int minV = 0;
            int maxS = 0;
            for (int i = 1; i < n; i++)
            {
                if (arr[i].Volume() < arr[minV].Volume())
                    minV = i;

                if (arr[i].SurfaceArea() > arr[maxS].SurfaceArea())
                    maxS = i;
            }
            Console.WriteLine($"\nМинимальный объем у № {minV + 1}");
            arr[minV].Print();
            Console.WriteLine($"\nМаксимальная площадь у № {maxS + 1}");
            arr[maxS].Print();
            // ===== ЗАДАНИЕ 4-5 =====
            Console.Write("\nВведите N студентов: ");
            int m = int.Parse(Console.ReadLine());
            Student[] students = new Student[m];
            for (int i = 0; i < m; i++)
            {
                Console.WriteLine($"\nСтудент {i + 1}:");
                Console.Write("ФИО: ");
                string name = Console.ReadLine();
                Console.Write("Группа: ");
                string group = Console.ReadLine();
                Console.Write("Оценка 1: ");
                int m1 = int.Parse(Console.ReadLine());
                Console.Write("Оценка 2: ");
                int m2 = int.Parse(Console.ReadLine());
                Console.Write("Оценка 3: ");
                int m3 = int.Parse(Console.ReadLine());
                students[i] = new Student(group, name, m1, m2, m3);
            }
            Console.WriteLine("\nСтуденты, сдавшие на 4 и 5:");
            foreach (var s in students)
            {
                if (s.IsGood())
                    s.Print();
            }
        }
    }
}
