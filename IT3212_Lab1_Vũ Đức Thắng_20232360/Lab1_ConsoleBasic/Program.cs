// See https://aka.ms/new-console-template for more information

using System;

namespace Lab1_ConsoleBasic
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== LAB 1 - LAP TRINH .NET =====");
            Console.WriteLine("1. Bai 1 - Thong tin sinh vien");
            Console.WriteLine("2. Bai 2 - Hello .NET");
            Console.WriteLine("3. Bai 3 - Bai tho");
            Console.WriteLine("4. Bai 4 - Hinh tron");
            Console.WriteLine("5. Bai 5 - Hinh tru");
            Console.WriteLine("6. Bai 6 - Debug loi");
            Console.Write("Chon bai can chay (1-6): ");
            string chon = Console.ReadLine();

            switch (chon)
            {
                case "1": Bai1(); break;
                case "2": Bai2(); break;
                case "3": Bai3(); break;
                case "4": Bai4(); break;
                case "5": Bai5(); break;
                case "6": Bai6(); break;
                default: Console.WriteLine("Lua chon khong hop le!"); break;
            }

            Console.ReadLine();
        }

        static void Bai1()
        {
            Console.WriteLine("TRUONG DAI HOC CONG NGHE DONG A");
            Console.WriteLine("KHOA CONG NGHE THONG TIN");
            Console.WriteLine("MON HOC: LAP TRINH .NET");
            Console.WriteLine("LAB 1: TONG QUAN .NET VA C# CONSOLE");
            Console.WriteLine("Ho ten sinh vien: Nguyen Van A");
            Console.WriteLine("Ma sinh vien: 2026xxxx");
            Console.WriteLine("Lop: CNTT...");
        }

        static void Bai2()
        {
            Console.WriteLine("Xin chao .NET");
            Console.WriteLine("Xin chao ngon ngu lap trinh C#");
            Console.WriteLine("Day la chuong trinh Console dau tien cua toi");
            Console.WriteLine("Ho ten: Nguyen Van A");
            Console.WriteLine("Ma sinh vien: 2026xxxx");
            Console.WriteLine("Ngay thuc hanh: 20/06/2026");
        }

        static void Bai3()
        {
            Console.WriteLine("Ram Thang Gieng");
            Console.WriteLine();
            Console.WriteLine("Ram xuan long long trang soi,");
            Console.WriteLine("Song xuan nuoc lan mau troi them xuan.");
            Console.WriteLine("Giua dong ban bac viec quan,");
            Console.WriteLine("Khuya ve bat ngat trang ngan day thuyen.");
            Console.WriteLine();
            Console.WriteLine("Ho Chi Minh");
        }

        static void Bai4()
        {
            const double PI = 3.14159;
            Console.Write("Nhap ban kinh r = ");
            double r = double.Parse(Console.ReadLine());

            if (r <= 0)
            {
                Console.WriteLine("Ban kinh khong hop le! Ban kinh phai lon hon 0.");
            }
            else
            {
                double chuVi = 2 * PI * r;
                double dienTich = PI * r * r;
                Console.WriteLine("Chu vi hinh tron = {0}", chuVi);
                Console.WriteLine("Dien tich hinh tron = {0}", dienTich);
            }
        }

        static void Bai5()
        {
            const double PI = 3.14159;
            Console.Write("Nhap ban kinh r = ");
            double r = double.Parse(Console.ReadLine());
            Console.Write("Nhap chieu cao h = ");
            double h = double.Parse(Console.ReadLine());

            if (r <= 0 || h <= 0)
            {
                Console.WriteLine("Du lieu khong hop le! r va h phai lon hon 0.");
            }
            else
            {
                double dienTichXungQuanh = 2 * PI * r * h;
                double theTich = PI * r * r * h;
                Console.WriteLine("Dien tich xung quanh = {0}", dienTichXungQuanh);
                Console.WriteLine("The tich hinh tru = {0}", theTich);
            }
        }

        static void Bai6()
        {
            Console.Write("Nhap ban kinh r = ");
            bool hopLe = double.TryParse(Console.ReadLine(), out double r);

            if (!hopLe)
            {
                Console.WriteLine("Du lieu nhap khong phai la so!");
            }
            else if (r <= 0)
            {
                Console.WriteLine("Ban kinh khong hop le!");
            }
            else
            {
                Console.WriteLine("Chu vi = {0}", 2 * 3.14159 * r);
            }
        }
    }
}