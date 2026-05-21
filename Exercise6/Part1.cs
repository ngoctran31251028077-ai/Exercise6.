using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise6

{
    internal class Part1

    {
        
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("====================== BÀI TẬP VỀ MẢNG & THUẬT TOÁN ======================\n");

            // Tạo mảng ngẫu nhiên gồm 10 phần tử từ 1 đến 50 để làm data test cho Part 1
            int[] mangGoc = TaoMangNgauNhien(10, 1, 50);
            Console.WriteLine("Mảng ngẫu nhiên ban đầu được tạo: " + InMang(mangGoc));
            Console.WriteLine("------------------------------------------------------------------------");

            // ==========================================
            // PART 1
            // ==========================================
            Console.WriteLine("[PART 1]");

            // 1. Tính giá trị trung bình
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            double trungBinh = TinhTrungBinh(mangGoc);
            Console.WriteLine($"1. Giá trị trung bình của mảng: {trungBinh:F2}");

            // 2. Kiểm tra mảng có chứa một giá trị cụ thể không
            int giaTriCanTim = mangGoc[3];
            Console.WriteLine($"2. Mảng có chứa số {giaTriCanTim} không? -> {ChuaGiaTri(mangGoc, giaTriCanTim)}");
            Console.WriteLine($"   Mảng có chứa số 99 không? -> {ChuaGiaTri(mangGoc, 99)}");

            // 3. Tìm chỉ số (index) của phần tử
            Console.WriteLine($"3. Vị trí (index) đầu tiên của số {giaTriCanTim}: {TimIndex(mangGoc, giaTriCanTim)}");

            // 4. Xóa một phần tử cụ thể khỏi mảng (trả về mảng mới)
            int[] mangSauXoa = XoaPhanTu(mangGoc, giaTriCanTim);
            Console.WriteLine($"4. Mảng sau khi xóa số {giaTriCanTim}: {InMang(mangSauXoa)}");

            // 5. Tìm giá trị lớn nhất và nhỏ nhất
            TimMaxMin(mangGoc, out int max, out int min);
            Console.WriteLine($"5. Giá trị lớn nhất: {max} | Giá trị nhỏ nhất: {min}");

            // 6. Đảo ngược mảng
            int[] mangDaoNguoc = DaoNguocMang(mangGoc);
            Console.WriteLine($"6. Mảng sau khi đảo ngược: {InMang(mangDaoNguoc)}");

            // 7. Tìm các giá trị bị trùng lặp trong mảng

            int[] mangTestTrung = { 5, 12, 5, 8, 12, 3, 8 };
            Console.WriteLine($"7. Mảng test trùng: {InMang(mangTestTrung)}");
            Console.Write("   Các giá trị xuất hiện trùng lặp: ");
            InGiaTriTrungLap(mangTestTrung);

            // 8. Xóa các phần tử trùng lặp (chỉ giữ lại phần tử xuất hiện đầu tiên)
            int[] mangDocNhat = XoaPhanTuTrungLap(mangTestTrung);
            Console.WriteLine($"8. Mảng test sau khi lọc trùng: {InMang(mangDocNhat)}");

            Console.WriteLine("------------------------------------------------------------------------");


        }

        // ==========================================================================
        // KHU VỰC LOGIC CÁC HÀM XỬ LÝ CHUYÊN BIỆT
        // ==========================================================================

        // Hàm phụ: Tạo mảng số nguyên ngẫu nhiên
        static int[] TaoMangNgauNhien(int size, int min, int max)
        {
            Random rand = new Random();
            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
            {
                arr[i] = rand.Next(min, max + 1);
            }
            return arr;
        }

        // Hàm phụ: Biến mảng thành chuỗi để in ra cho đẹp
        static string InMang(int[] arr)
        {
            return "[" + string.Join(", ", arr) + "]";
        }

        // --- PART 1 ---

        // 1. Tính giá trị trung bình
        static double TinhTrungBinh(int[] arr)
        {
            if (arr.Length == 0) return 0;
            int tong = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                tong += arr[i];
            }
            return (double)tong / arr.Length;
        }

        // 2. Kiểm tra phần tử tồn tại
        static bool ChuaGiaTri(int[] arr, int value)
        {
            foreach (int item in arr)
            {
                if (item == value) return true;
            }
            return false;
        }

        // 3. Tìm index của phần tử
        static int TimIndex(int[] arr, int value)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == value) return i; // Trả về vị trí đầu tiên tìm thấy
            }
            return -1; // Trả về -1 nếu không có trong mảng
        }

        // 4. Xóa một phần tử cụ thể khỏi mảng
        static int[] XoaPhanTu(int[] arr, int value)
        {
            // Đếm xem có bao nhiêu phần tử trùng với giá trị cần xóa
            int count = 0;
            foreach (int item in arr)
            {
                if (item == value) count++;
            }

            // Nếu không tìm thấy, trả về mảng gốc
            if (count == 0) return arr;

            // Tạo mảng mới có kích thước nhỏ hơn
            int[] result = new int[arr.Length - count];
            int index = 0;

            foreach (int item in arr)
            {
                if (item != value)
                {
                    result[index] = item;
                    index++;
                }
            }
            return result;
        }

        // 5. Tìm cực đại và cực tiểu (Dùng out để trả về 2 giá trị cùng lúc)
        static void TimMaxMin(int[] arr, out int max, out int min)
        {
            max = arr[0];
            min = arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] > max) max = arr[i];
                if (arr[i] < min) min = arr[i];
            }
        }

        // 6. Đảo ngược mảng
        static int[] DaoNguocMang(int[] arr)
        {
            int[] result = new int[arr.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                result[i] = arr[arr.Length - 1 - i];
            }
            return result;
        }

        // 7. Tìm các giá trị trùng lặp
        static void InGiaTriTrungLap(int[] arr)
        {
            List<int> daIn = new List<int>();
            bool coTrung = false;

            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[i] == arr[j] && !daIn.Contains(arr[i]))
                    {
                        Console.Write(arr[i] + " ");
                        daIn.Add(arr[i]);
                        coTrung = true;
                    }
                }
            }
            if (!coTrung) Console.Write("Không có phần tử nào trùng");
            Console.WriteLine();
        }

        // 8. Xóa tất cả các phần tử trùng lặp
        static int[] XoaPhanTuTrungLap(int[] arr)
        {
            List<int> distinctList = new List<int>();
            foreach (int item in arr)
            {
                if (!distinctList.Contains(item))
                {
                    distinctList.Add(item);
                }
            }
            return distinctList.ToArray();
        }



    }
}