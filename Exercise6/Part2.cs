using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise6
{
    internal class Part2
    {
        
        /// Hàm tập trung quản lý và in kết quả cho các bài tập từ 6 đến 20
        
        public static void Main (string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("====================== PHẦN 2: LUYỆN TẬP THAM CHIẾU ======================\n");

            // --- Bài 6 ---
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine($"Bài 6 (Số nguyên tố): 7 -> {KiemTraNguyenTo(7)} | 10 -> {KiemTraNguyenTo(10)}");

            // --- Bài 7 ---
            Console.Write("Bài 7 (Dãy Fibonacci): 6 số đầu tiên -> ");
            InFibonacci(6);

            // --- Bài 8 ---
            Console.WriteLine($"Bài 8 (Đếm nguyên âm): \"Hello World\" -> {DemNguyenAm("Hello World")} nguyên âm");

            // --- Bài 9 ---
            Console.WriteLine($"Bài 9 (Tính lũy thừa): 2^3 = {TinhLuyThua(2, 3)}");

            // --- Bài 10 ---
            int[] mangB10 = { 4, 5, 6, 7 };
            Console.WriteLine($"Bài 10 (Trung bình mảng): [4, 5, 6, 7] -> {TinhTrungBinh(mangB10)}");

            // --- Bài 11 ---
            Console.WriteLine($"Bài 11 (Chuỗi đối xứng): \"radar\" -> {KiemTraDoiXung("radar")} | \"hello\" -> {KiemTraDoiXung("hello")}");

            // --- Bài 12 ---
            Console.WriteLine($"Bài 12 (Đổi nhiệt độ): 25°C -> {CelsiusToFahrenheit(25)}°F");

            // --- Bài 13 ---
            int[] mangB13 = { 10, 5, 8, 2, 9 };
            Console.WriteLine($"Bài 13 (Tìm Min mảng): [10, 5, 8, 2, 9] -> Min = {TimMin(mangB13)}");

            // --- Bài 14 ---
            Console.WriteLine($"Bài 14 (Tổng các chữ số): Số 1234 -> Tổng = {TongCacChuSo(1234)}");

            // --- Bài 15 ---
            int[] mangB15 = { 3, 1, 4, 2 };
            Console.Write("Bài 15 (Sắp xếp tăng dần): Mảng gốc [3, 1, 4, 2] -> Đã xếp: ");
            SapXepMang(mangB15);

            // --- Bài 16 ---
            Console.WriteLine($"Bài 16 (Xóa ký tự trùng): \"programming\" -> \"{XoaTrungLap("programming")}\"");

            // --- Bài 17 ---
            Console.WriteLine($"Bài 17 (Ước chung LN): UCLN của 12 và 18 là: {UCLN(12, 18)}");

            // --- Bài 18 ---
            Console.WriteLine($"Bài 18 (Thập phân -> Nhị phân): Số 10 -> Hệ nhị phân: {DecimalToBinary(10)}");

            // --- Bài 19 ---
            Console.WriteLine($"Bài 19 (Năm nhuận): Năm 2024 -> {KiemTraNamNhuan(2024)} | Năm 2023 -> {KiemTraNamNhuan(2023)}");

            // --- Bài 20 ---
            string cauB20 = "Học lập trình C# rất thú vị";
            Console.WriteLine($"Bài 20 (Đếm số từ): \"{cauB20}\" -> Có {DemSoTu(cauB20)} từ");

            Console.WriteLine("\n==========================================================================");
        }

        // ==========================================================================
        // KHU VỰC ĐỊNH NGHĨA CÁC HÀM XỬ LÝ (BÀI 6 - BÀI 20)
        // ==========================================================================

            // Bài 6: Kiểm tra số nguyên tố
        static bool KiemTraNguyenTo(int n)
            {
                if (n < 2) return false;
                for (int i = 2; i <= Math.Sqrt(n); i++)
                {
                    if (n % i == 0) return false;
                }
                return true;
            }

            // Bài 7: In dãy Fibonacci
            static void InFibonacci(int n)
            {
                if (n <= 0) return;
                int t1 = 0, t2 = 1;
                for (int i = 1; i <= n; i++)
                {
                    Console.Write(t1 + " ");
                    int next = t1 + t2;
                    t1 = t2;
                    t2 = next;
                }
                Console.WriteLine();
            }

            // Bài 8: Đếm số lượng nguyên âm
            static int DemNguyenAm(string s)
            {
                int count = 0;
                string nguyenAm = "aeiouAEIOU";
                foreach (char c in s)
                {
                    if (nguyenAm.Contains(c)) count++;
                }
                return count;
            }

            // Bài 9: Tính lũy thừa x^y
            static double TinhLuyThua(double x, int y)
            {
                double ketQua = 1;
                int soMu = y < 0 ? -y : y;
                for (int i = 0; i < soMu; i++)
                {
                    ketQua *= x;
                }
                return y < 0 ? 1 / ketQua : ketQua;
            }

            // Bài 10: Tính điểm trung bình của mảng
            static double TinhTrungBinh(int[] arr)
            {
                if (arr.Length == 0) return 0;
                double tong = 0;
                foreach (int num in arr) tong += num;
                return tong / arr.Length;
            }

            // Bài 11: Kiểm tra chuỗi đối xứng
            static bool KiemTraDoiXung(string s)
            {
                int dau = 0, cuoi = s.Length - 1;
                while (dau < cuoi)
                {
                    if (s[dau] != s[cuoi]) return false;
                    dau++;
                    cuoi--;
                }
                return true;
            }

            // Bài 12: Chuyển đổi nhiệt độ C sang F
            static double CelsiusToFahrenheit(double c)
            {
                return (c * 9 / 5) + 32;
            }

            // Bài 13: Tìm giá trị nhỏ nhất trong mảng
            static int TimMin(int[] arr)
            {
                int min = arr[0];
                for (int i = 1; i < arr.Length; i++)
                {
                    if (arr[i] < min) min = arr[i];
                }
                return min;
            }

            // Bài 14: Tính tổng các chữ số
            static int TongCacChuSo(int n)
            {
                int tong = 0;
                n = Math.Abs(n);
                while (n > 0)
                {
                    tong += n % 10;
                    n /= 10;
                }
                return tong;
            }

            // Bài 15: Sắp xếp mảng tăng dần (Đã sửa thuật toán logic j = i + 1 chuẩn xác)
            static void SapXepMang(int[] arr)
            {
                for (int i = 0; i < arr.Length - 1; i++)
                {
                    for (int j = i + 1; j < arr.Length; j++)
                    {
                        if (arr[i] > arr[j])
                        {
                            int temp = arr[i];
                            arr[i] = arr[j];
                            arr[j] = temp;
                        }
                    }
                }
                foreach (int item in arr) Console.Write(item + " ");
                Console.WriteLine();
            }

            // Bài 16: Xóa ký tự trùng lặp
            static string XoaTrungLap(string s)
            {
                string ketQua = "";
                foreach (char c in s)
                {
                    if (!ketQua.Contains(c)) ketQua += c;
                }
                return ketQua;
            }

            // Bài 17: Tìm ước chung lớn nhất
            static int UCLN(int a, int b)
            {
                while (b != 0)
                {
                    int r = a % b;
                    a = b;
                    b = r;
                }
                return Math.Abs(a);
            }

            // Bài 18: Chuyển đổi hệ thập phân sang nhị phân
            static string DecimalToBinary(int n)
            {
                if (n == 0) return "0";
                string binary = "";
                while (n > 0)
                {
                    binary = (n % 2) + binary;
                    n /= 2;
                }
                return binary;
            }

            // Bài 19: Kiểm tra năm nhuận
            static bool KiemTraNamNhuan(int year)
            {
                return (year % 400 == 0) || (year % 4 == 0 && year % 100 != 0);
            }

            // Bài 20: Đếm số từ trong câu
            static int DemSoTu(string sentence)
            {
                if (string.IsNullOrWhiteSpace(sentence)) return 0;
                string[] tu = sentence.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                return tu.Length;
            }
        }
    }
    
