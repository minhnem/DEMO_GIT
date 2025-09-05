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
        while (menu != 99) {
            System.out.println("============= MENU CHINH =============");
            System.out.println("1. Quan ly Sinh vien");
            System.out.println("2. Quan ly Giao vien");
            System.out.println("3. Quan ly Mon hoc");
            System.out.println("4. Quan ly Dang ky hoc");
            System.out.println("5. Quan ly Diem");
            System.out.println("6. Bao cao tong hop");
            System.out.println("99. Thoat");
            System.out.print("Nhap lua chon: ");
            menu = sc.nextInt(); sc.nextLine();

            if (menu == 1) {
                manageStudents();

            } else if (menu == 2) {
                int tmenu = 0;
                while (tmenu != 9) {
                    System.out.println("--- QUAN LY GIAO VIEN ---");
                    System.out.println("1. Them GV");
                    System.out.println("2. Xoa GV");
                    System.out.println("3. Cap nhat GV");
                    System.out.println("4. Hien thi GV");
                    System.out.println("9. Quay lai");
                    tmenu = sc.nextInt(); sc.nextLine();
                    if (tmenu == 1) {
                        System.out.print("Nhap id GV: ");
                        String id = sc.nextLine();
                        System.out.print("Nhap ten GV: ");
                        String name = sc.nextLine();
                        System.out.print("Nhap chuyen mon: ");
                        String major = sc.nextLine();
                        teachers.add(id + "|" + name + "|" + major);
                    } else if (tmenu == 2) {
                        System.out.print("Nhap id GV can xoa: ");
                        String id = sc.nextLine();
                        for (int i = 0; i < teachers.size(); i++) {
                            String[] p = teachers.get(i).split("\\|");
                            if (p[0].equals(id)) {
                                teachers.remove(i);
                                break;
                            }
                        }
                    } else if (tmenu == 3) {
                        System.out.print("Nhap id GV cap nhat: ");
                        String id = sc.nextLine();
                        for (int i = 0; i < teachers.size(); i++) {
                            String[] p = teachers.get(i).split("\\|");
                            if (p[0].equals(id)) {
                                System.out.print("Nhap ten moi: ");
                                String name = sc.nextLine();
                                System.out.print("Nhap chuyen mon moi: ");
                                String major = sc.nextLine();
                                teachers.set(i, id + "|" + name + "|" + major);
                            }
                        }
                    } else if (tmenu == 4) {
                        for (int i = 0; i < teachers.size(); i++) {
                            String[] p = teachers.get(i).split("\\|");
                            System.out.println("ID:" + p[0] + " Name:" + p[1] + " Major:" + p[2]);
                        }
                    }
                }

            } else if (menu == 3) {
                // Quản lý môn học (copy-paste nữa)
                int cmenu = 0;
                while (cmenu != 9) {
                    System.out.println("--- QUAN LY MON HOC ---");
                    System.out.println("1. Them MH");
                    System.out.println("2. Xoa MH");
                    System.out.println("3. Cap nhat MH");
                    System.out.println("4. Hien thi MH");
                    System.out.println("9. Quay lai");
                    cmenu = sc.nextInt(); sc.nextLine();
                    if (cmenu == 1) {
                        System.out.print("Nhap id MH: ");
                        String id = sc.nextLine();
                        System.out.print("Nhap ten MH: ");
                        String name = sc.nextLine();
                        System.out.print("Nhap so tin chi: ");
                        int tc = sc.nextInt(); sc.nextLine();
                        courses.add(id + "|" + name + "|" + tc);
                    } else if (cmenu == 2) {
                        System.out.print("Nhap id MH can xoa: ");
                        String id = sc.nextLine();
                        for (int i = 0; i < courses.size(); i++) {
                            String[] p = courses.get(i).split("\\|");
                            if (p[0].equals(id)) {
                                courses.remove(i);
                                break;
                            }
                        }
                    } else if (cmenu == 3) {
                        System.out.print("Nhap id MH cap nhat: ");
                        String id = sc.nextLine();
                        for (int i = 0; i < courses.size(); i++) {
                            String[] p = courses.get(i).split("\\|");
                            if (p[0].equals(id)) {
                                System.out.print("Nhap ten moi: ");
                                String name = sc.nextLine();
                                System.out.print("Nhap tin chi moi: ");
                                int tc = sc.nextInt(); sc.nextLine();
                                courses.set(i, id + "|" + name + "|" + tc);
                            }
                        }
                    } else if (cmenu == 4) {
                        for (int i = 0; i < courses.size(); i++) {
                            String[] p = courses.get(i).split("\\|");
                            System.out.println("ID:" + p[0] + " Name:" + p[1] + " TinChi:" + p[2]);
                        }
                    }
                }
            }

            else if (menu == 4) {
                // Quản lý đăng ký học (spaghetti cực mạnh)
                int emenu = 0;
                while (emenu != 9) {
                    System.out.println("--- QUAN LY DANG KY HOC ---");
                    System.out.println("1. Dang ky mon hoc");
                    System.out.println("2. Huy dang ky");
                    System.out.println("3. Xem tat ca dang ky");
                    System.out.println("9. Quay lai");
                    emenu = sc.nextInt(); sc.nextLine();
                    if (emenu == 1) {
                        System.out.print("Nhap id SV: ");
                        String sid = sc.nextLine();
                        System.out.print("Nhap id MH: ");
                        String cid = sc.nextLine();
                        enrollments.add(sid + "|" + cid);
                    } else if (emenu == 2) {
                        System.out.print("Nhap id SV: ");
                        String sid = sc.nextLine();
                        System.out.print("Nhap id MH: ");
                        String cid = sc.nextLine();
                        for (int i = 0; i < enrollments.size(); i++) {
                            String[] p = enrollments.get(i).split("\\|");
                            if (p[0].equals(sid) && p[1].equals(cid)) {
                                enrollments.remove(i);
                                break;
                            }
                        }
                    } else if (emenu == 3) {
                        for (int i = 0; i < enrollments.size(); i++) {
                            String[] p = enrollments.get(i).split("\\|");
                            System.out.println("SV: " + p[0] + " dang ky MH: " + p[1]);
                        }
                    }
                }
            }

            else if (menu == 5) {
                // Quản lý điểm (trùng lặp vô hạn)
                int gmenu = 0;
                while (gmenu != 9) {
                    System.out.println("--- QUAN LY DIEM ---");
                    System.out.println("1. Nhap diem");
                    System.out.println("2. Cap nhat diem");
                    System.out.println("3. Hien thi diem");
                    System.out.println("9. Quay lai");
                    gmenu = sc.nextInt(); sc.nextLine();
                    if (gmenu == 1) {
                        System.out.print("Nhap id SV: ");
                        String sid = sc.nextLine();
                        System.out.print("Nhap id MH: ");
                        String cid = sc.nextLine();
                        System.out.print("Nhap diem: ");
                        double d = sc.nextDouble(); sc.nextLine();
                        grades.add(sid + "|" + cid + "|" + d);
                    } else if (gmenu == 2) {
                        System.out.print("Nhap id SV: ");
                        String sid = sc.nextLine();
                        System.out.print("Nhap id MH: ");
                        String cid = sc.nextLine();
                        for (int i = 0; i < grades.size(); i++) {
                            String[] p = grades.get(i).split("\\|");
                            if (p[0].equals(sid) && p[1].equals(cid)) {
                                System.out.print("Nhap diem moi: ");
                                double d = sc.nextDouble(); sc.nextLine();
                                grades.set(i, sid + "|" + cid + "|" + d);
                            }
                        }
                    } else if (gmenu == 3) {
                        for (int i = 0; i < grades.size(); i++) {
                            String[] p = grades.get(i).split("\\|");
                            System.out.println("SV:" + p[0] + " MH:" + p[1] + " Diem:" + p[2]);
                        }
                    }
                }
            }

            else if (menu == 6) {
                // Báo cáo tổng hợp (spaghetti cực đỉnh)
                System.out.println("=== BAO CAO ===");
                for (int i = 0; i < students.size(); i++) {
                    String[] s = students.get(i).split("\\|");
                    System.out.println("Sinh vien: " + s[1]);
                    for (int j = 0; j < enrollments.size(); j++) {
                        String[] e = enrollments.get(j).split("\\|");
                        if (e[0].equals(s[0])) {
                            for (int k = 0; k < courses.size(); k++) {
                                String[] c = courses.get(k).split("\\|");
                                if (c[0].equals(e[1])) {
                                    System.out.print(" - Mon hoc: " + c[1]);
                                    for (int m = 0; m < grades.size(); m++) {
                                        String[] g = grades.get(m).split("\\|");
                                        if (g[0].equals(s[0]) && g[1].equals(c[0])) {
                                            System.out.print(" | Diem: " + g[2]);
                                        }
                                    }
                                    System.out.println();
                                }
                            }
                        }
                    }
                }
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
