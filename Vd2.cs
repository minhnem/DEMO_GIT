// BadSchoolProgram.cs
// Chương trình quản lý trường học bằng C# cực kỳ BAD CODE
// Gồm: Sinh viên, Giáo viên, Môn học, Đăng ký, Điểm
// Tất cả lưu bằng List<string> kiểu "id|field1|field2|..."

using System;
using System.Collections.Generic;

public class BadSchoolProgram
{
    public static void Main(string[] args)
    {
        List<string> students = new List<string>();
        List<string> teachers = new List<string>();
        List<string> courses = new List<string>();
        List<string> enrollments = new List<string>();
        List<string> grades = new List<string>();

        int menu = 0;
        while (menu != 99)
        {
            Console.WriteLine("============= MENU CHINH =============");
            Console.WriteLine("1. Quan ly Sinh vien");
            Console.WriteLine("2. Quan ly Giao vien");
            Console.WriteLine("3. Quan ly Mon hoc");
            Console.WriteLine("4. Quan ly Dang ky hoc");
            Console.WriteLine("5. Quan ly Diem");
            Console.WriteLine("6. Bao cao tong hop");
            Console.WriteLine("99. Thoat");
            Console.Write("Nhap lua chon: ");
            menu = int.Parse(Console.ReadLine());

            if (menu == 1)
            {
               manageStudents();
            }
            
        }
    }

    static void manageStudents()
    {
        int smenu = 0;
        while (smenu != 9)
        {
            Console.WriteLine("--- QUAN LY SINH VIEN ---");
            Console.WriteLine("1. Them SV");
            Console.WriteLine("2. Xoa SV");
            Console.WriteLine("3. Cap nhat SV");
            Console.WriteLine("4. Hien thi tat ca SV");
            Console.WriteLine("5. Tim SV theo ten");
            Console.WriteLine("6. Tim SV GPA > 8");
            Console.WriteLine("7. Sap xep theo ten");
            Console.WriteLine("8. Sap xep theo GPA");
            Console.WriteLine("9. Quay lai");
            smenu = int.Parse(Console.ReadLine());

            switch (smenu)
            {
                case 1: addStudent(); break;
                case 2: removeStudent(); break;
                case 3: removeStudent(); break;
                case 4: getAllStudent(); break;
                case 5: findStudentByName(); break;
                case 6: findStudentGood(); break;
                case 7: sortStudentByName(); break;
                case 8: sortStudentByGPA(); break;
            }
        }
    }

    static void addStudent()
    {
        Console.Write("Nhap id: ");
        string id = Console.ReadLine();
        Console.Write("Nhap ten: ");
        string name = Console.ReadLine();
        Console.Write("Nhap tuoi: ");
        int age = int.Parse(Console.ReadLine());
        Console.Write("Nhap GPA: ");
        double gpa = double.Parse(Console.ReadLine());
        students.Add(id + "|" + name + "|" + age + "|" + gpa);
    }

    static void removeStudent()
    {
        Console.Write("Nhap id can xoa: ");
        string id = Console.ReadLine();
        for (int i = 0; i < students.Count; i++)
        {
            string[] parts = students[i].Split('|');
            if (parts[0] == id)
            {
                students.RemoveAt(i);
                break;
            }
        }
    }

    static void updateStudent()
    {
        Console.Write("Nhap id can cap nhat: ");
        string id = Console.ReadLine();
        for (int i = 0; i < students.Count; i++)
        {
            string[] parts = students[i].Split('|');
            if (parts[0] == id)
            {
                Console.Write("Nhap ten moi: ");
                string name = Console.ReadLine();
                Console.Write("Nhap tuoi moi: ");
                int age = int.Parse(Console.ReadLine());
                Console.Write("Nhap GPA moi: ");
                double gpa = double.Parse(Console.ReadLine());
                students[i] = id + "|" + name + "|" + age + "|" + gpa;
            }
        }
    }

    static void getAllStudent()
    {
        foreach (var s in students)
        {
            string[] p = s.Split('|');
            Console.WriteLine("ID:" + p[0] + " Name:" + p[1] + " Age:" + p[2] + " GPA:" + p[3]);
        }
    }

    static void findStudentByName()
    {
        Console.Write("Nhap ten: ");
        string name = Console.ReadLine();
        foreach (var s in students)
        {
            string[] p = s.Split('|');
            if (p[1] == name)
            {
                Console.WriteLine("Tim thay: " + s);
            }
        }
    }

    static void findStudentGood()
    {
        foreach (var s in students)
        {
            string[] p = s.Split('|');
            if (double.Parse(p[3]) > 8.0)
            {
                Console.WriteLine("Sinh vien gioi: " + s);
            }
        }
    }

    static void sortStudentByName()
    {
        for (int i = 0; i < students.Count; i++)
        {
            for (int j = 0; j < students.Count - 1; j++)
            {
                string[] p1 = students[j].Split('|');
                string[] p2 = students[j + 1].Split('|');
                if (p1[1].CompareTo(p2[1]) > 0)
                {
                    string tmp = students[j];
                    students[j] = students[j + 1];
                    students[j + 1] = tmp;
                }
            }
        }
        Console.WriteLine("Da sap xep theo ten.");
    }

    static void sortStudentByGPA()
    {
        for (int i = 0; i < students.Count; i++)
        {
            for (int j = 0; j < students.Count - 1; j++)
            {
                string[] p1 = students[j].Split('|');
                string[] p2 = students[j + 1].Split('|');
                if (double.Parse(p1[3]) < double.Parse(p2[3]))
                {
                    string tmp = students[j];
                    students[j] = students[j + 1];
                    students[j + 1] = tmp;
                }
            }
        }
        Console.WriteLine("Da sap xep theo GPA.");
    }

}
