// Chương trình quản lý trường học cực kỳ BAD CODE
// Lưu ý: code này chỉ để sinh viên phân tích, KHÔNG nên dùng thật
// Tất cả dữ liệu lưu trữ trong ArrayList<String> dạng "id|name|field1|field2|..."

import java.util.*;

public class BadSchoolProgram {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        // Danh sách dữ liệu: lưu sinh viên, giáo viên, môn học, đăng ký, điểm...
        ArrayList<String> students = new ArrayList<String>();
        ArrayList<String> teachers = new ArrayList<String>();
        ArrayList<String> courses = new ArrayList<String>();
        ArrayList<String> enrollments = new ArrayList<String>();
        ArrayList<String> grades = new ArrayList<String>();

        int menu = 0;
        while (menu != 9) {
            showMainMenu();
            menu = readInt("Chọn: ");

            switch (menu) {
                case 1 -> manageStudents();
                case 2 -> manageTeachers();
                case 3 -> manageCourses();
                case 4 -> manageEnrollments();
                case 5 -> manageGrades();
                case 6 -> showReport();
                case 9 -> System.out.println("Thoát chương trình.");
                default -> System.out.println("Lựa chọn không hợp lệ.");
            }
        }
    }

    // ================= MENU CHÍNH =================
    private static void showMainMenu() {
        System.out.println("=== MENU CHÍNH ===");
        System.out.println("1. Quản lý sinh viên");
        System.out.println("2. Quản lý giáo viên");
        System.out.println("3. Quản lý môn học");
        System.out.println("4. Quản lý đăng ký học");
        System.out.println("5. Quản lý điểm");
        System.out.println("6. Báo cáo tổng hợp");
        System.out.println("9. Thoát");
    }

    // ================= QUẢN LÝ GIÁO VIÊN =================
    private static void manageTeachers() {
        int tmenu = 0;
        while (tmenu != 9) {
            System.out.println("--- QUẢN LÝ GIÁO VIÊN ---");
            System.out.println("1. Thêm GV");
            System.out.println("2. Xóa GV");
            System.out.println("3. Cập nhật GV");
            System.out.println("4. Hiển thị GV");
            System.out.println("9. Quay lại");
            tmenu = readInt("Chọn: ");

            switch (tmenu) {
                case 1 -> addTeacher();
                case 2 -> removeTeacher();
                case 3 -> updateTeacher();
                case 4 -> showTeachers();
            }
        }
    }

    private static void addTeacher() {
        String id = readLine("Nhập id GV: ");
        String name = readLine("Nhập tên GV: ");
        String major = readLine("Nhập chuyên môn: ");
        teachers.add(id + "|" + name + "|" + major);
    }

    private static void removeTeacher() {
        String id = readLine("Nhập id GV cần xóa: ");
        teachers.removeIf(t -> t.split("\\|")[0].equals(id));
    }

    private static void updateTeacher() {
        String id = readLine("Nhập id GV cập nhật: ");
        for (int i = 0; i < teachers.size(); i++) {
            String[] p = teachers.get(i).split("\\|");
            if (p[0].equals(id)) {
                String name = readLine("Nhập tên mới: ");
                String major = readLine("Nhập chuyên môn mới: ");
                teachers.set(i, id + "|" + name + "|" + major);
            }
        }
    }

    private static void showTeachers() {
        teachers.forEach(t -> {
            String[] p = t.split("\\|");
            System.out.println("ID:" + p[0] + " Name:" + p[1] + " Major:" + p[2]);
        });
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

    static void manageTeachers()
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

    static void addTeacher()
    {
        System.out.print("Nhap id GV: ");
        String id = sc.nextLine();
        System.out.print("Nhap ten GV: ");
        String name = sc.nextLine();
        System.out.print("Nhap chuyen mon: ");
        String major = sc.nextLine();
        teachers.add(id + "|" + name + "|" + major);
    }

    static void removeTeacher()
    {
        System.out.print("Nhap id GV can xoa: ");
        String id = sc.nextLine();
        for (int i = 0; i < teachers.size(); i++)
        {
            String[] p = teachers.get(i).split("\\|");
            if (p[0].equals(id))
            {
                teachers.remove(i);
                break;
            }
        }
    }

    static void updateTeacher()
    {
        System.out.print("Nhap id GV cap nhat: ");
        String id = sc.nextLine();
        for (int i = 0; i < teachers.size(); i++)
        {
            String[] p = teachers.get(i).split("\\|");
            if (p[0].equals(id))
            {
                System.out.print("Nhap ten moi: ");
                String name = sc.nextLine();
                System.out.print("Nhap chuyen mon moi: ");
                String major = sc.nextLine();
                teachers.set(i, id + "|" + name + "|" + major);
            }
        }
    }

    static void getAllTeacher()
    {
        foreach (var s in students)
        {
            string[] p = s.Split('|');
            Console.WriteLine("ID:" + p[0] + " Name:" + p[1] + " Age:" + p[2] + " GPA:" + p[3]);
        }
    }
}
