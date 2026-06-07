using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp10
{
    internal class Program
    {
        // Hàm nhập ma trận dùng chung
        static int[,] NhapMaTran(out int m, out int n)
        {
            m = int.Parse(Console.ReadLine());
            n = int.Parse(Console.ReadLine());

            int[,] a = new int[m, n];

            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                    a[i, j] = int.Parse(Console.ReadLine());

            return a;
        }

        // Bài 31: Sắp xếp từng dòng tăng dần
        static void Bai31()
        {
            int m, n;
            int[,] a = NhapMaTran(out m, out n);

            for (int i = 0; i < m; i++)
            {
                int[] row = new int[n];

                for (int j = 0; j < n; j++)
                    row[j] = a[i, j];

                Array.Sort(row);

                for (int j = 0; j < n; j++)
                    a[i, j] = row[j];
            }

            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                    Console.Write(a[i, j] + " ");
                Console.WriteLine();
            }
        }

        // Bài 32: Đổi chỗ hai dòng
        static void Bai32()
        {
            int m, n;
            int[,] a = NhapMaTran(out m, out n);

            int r1 = int.Parse(Console.ReadLine());
            int r2 = int.Parse(Console.ReadLine());

            for (int j = 0; j < n; j++)
            {
                int temp = a[r1, j];
                a[r1, j] = a[r2, j];
                a[r2, j] = temp;
            }

            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                    Console.Write(a[i, j] + " ");
                Console.WriteLine();
            }
        }

        // Bài 33: Ma trận tam giác trên
        static void Bai33()
        {
            int n = int.Parse(Console.ReadLine());

            int[,] a = new int[n, n];

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    a[i, j] = int.Parse(Console.ReadLine());

            bool check = true;

            for (int i = 1; i < n; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    if (a[i, j] != 0)
                    {
                        check = false;
                        break;
                    }
                }
            }

            Console.WriteLine(check ? "YES" : "NO");
        }

        // Bài 34: Dòng có tổng lớn nhất
        static void Bai34()
        {
            int m, n;
            int[,] a = NhapMaTran(out m, out n);

            int maxSum = int.MinValue;
            int row = 0;

            for (int i = 0; i < m; i++)
            {
                int sum = 0;

                for (int j = 0; j < n; j++)
                    sum += a[i, j];

                if (sum > maxSum)
                {
                    maxSum = sum;
                    row = i;
                }
            }

            Console.WriteLine("Dong: " + row);
            Console.WriteLine("Tong: " + maxSum);
        }

        // Bài 35: Nhân hai ma trận
        static void Bai35()
        {
            int m = int.Parse(Console.ReadLine());
            int n = int.Parse(Console.ReadLine());
            int p = int.Parse(Console.ReadLine());

            int[,] A = new int[m, n];
            int[,] B = new int[n, p];
            int[,] C = new int[m, p];

            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                    A[i, j] = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
                for (int j = 0; j < p; j++)
                    B[i, j] = int.Parse(Console.ReadLine());

            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < p; j++)
                {
                    for (int k = 0; k < n; k++)
                        C[i, j] += A[i, k] * B[k, j];
                }
            }

            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < p; j++)
                    Console.Write(C[i, j] + " ");
                Console.WriteLine();
            }
        }

        // Bài 36: In ma trận xoắn ốc
        static void Bai36()
        {
            int m, n;
            int[,] a = NhapMaTran(out m, out n);

            int top = 0;
            int bottom = m - 1;
            int left = 0;
            int right = n - 1;

            while (top <= bottom && left <= right)
            {
                for (int j = left; j <= right; j++)
                    Console.Write(a[top, j] + " ");
                top++;

                for (int i = top; i <= bottom; i++)
                    Console.Write(a[i, right] + " ");
                right--;

                if (top <= bottom)
                {
                    for (int j = right; j >= left; j--)
                        Console.Write(a[bottom, j] + " ");
                    bottom--;
                }

                if (left <= right)
                {
                    for (int i = bottom; i >= top; i--)
                        Console.Write(a[i, left] + " ");
                    left++;
                }
            }
        }

        // Bài 37: Tạo ma trận xoắn ốc
        static void Bai37()
        {
            int n = int.Parse(Console.ReadLine());

            int[,] a = new int[n, n];

            int top = 0;
            int bottom = n - 1;
            int left = 0;
            int right = n - 1;
            int value = 1;

            while (top <= bottom && left <= right)
            {
                for (int j = left; j <= right; j++)
                    a[top, j] = value++;
                top++;

                for (int i = top; i <= bottom; i++)
                    a[i, right] = value++;
                right--;

                for (int j = right; j >= left; j--)
                    a[bottom, j] = value++;
                bottom--;

                for (int i = bottom; i >= top; i--)
                    a[i, left] = value++;
                left++;
            }

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    Console.Write(a[i, j] + " ");
                Console.WriteLine();
            }
        }

        // Bài 38: Xoay ma trận 90 độ
        static void Bai38()
        {
            int n = int.Parse(Console.ReadLine());

            int[,] a = new int[n, n];

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    a[i, j] = int.Parse(Console.ReadLine());

            // Chuyển vị
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    int temp = a[i, j];
                    a[i, j] = a[j, i];
                    a[j, i] = temp;
                }
            }

            // Đảo từng dòng
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n / 2; j++)
                {
                    int temp = a[i, j];
                    a[i, j] = a[i, n - 1 - j];
                    a[i, n - 1 - j] = temp;
                }
            }

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    Console.Write(a[i, j] + " ");
                Console.WriteLine();
            }
        }

        // Bài 39: Ma trận con k*k có tổng lớn nhất
        static void Bai39()
        {
            int m = int.Parse(Console.ReadLine());
            int n = int.Parse(Console.ReadLine());
            int k = int.Parse(Console.ReadLine());

            int[,] a = new int[m, n];

            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                    a[i, j] = int.Parse(Console.ReadLine());

            int maxSum = int.MinValue;

            for (int i = 0; i <= m - k; i++)
            {
                for (int j = 0; j <= n - k; j++)
                {
                    int sum = 0;

                    for (int x = i; x < i + k; x++)
                        for (int y = j; y < j + k; y++)
                            sum += a[x, y];

                    if (sum > maxSum)
                        maxSum = sum;
                }
            }

            Console.WriteLine(maxSum);
        }

        // Bài 40: Điểm yên ngựa
        static void Bai40()
        {
            int m, n;
            int[,] a = NhapMaTran(out m, out n);

            bool found = false;

            for (int i = 0; i < m; i++)
            {
                int minRow = a[i, 0];

                for (int j = 1; j < n; j++)
                    if (a[i, j] < minRow)
                        minRow = a[i, j];

                for (int j = 0; j < n; j++)
                {
                    if (a[i, j] == minRow)
                    {
                        bool largestInColumn = true;

                        for (int r = 0; r < m; r++)
                        {
                            if (a[r, j] > a[i, j])
                            {
                                largestInColumn = false;
                                break;
                            }
                        }

                        if (largestInColumn)
                        {
                            Console.WriteLine(a[i, j] +
                                " tai (" + i + "," + j + ")");
                            found = true;
                        }
                    }
                }
            }

            if (!found)
                Console.WriteLine("NONE");
        }

        static void Main(string[] args)
        {
            // Bai31();
            // Bai32();
            // Bai33();
            // Bai34();
            // Bai35();
            // Bai36();
            // Bai37();
            // Bai38();
            // Bai39();
            Bai40();

            Console.ReadKey();
        }
    }
}
