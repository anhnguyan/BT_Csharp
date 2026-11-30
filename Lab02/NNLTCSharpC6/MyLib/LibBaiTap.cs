using System;

namespace MyLib
{
    public class LibBaiTap
    {
        public static int GiaiPTBac2(
            double a,
            double b,
            double c,
            ref double x1,
            ref double x2)
        {
            int sn;

            // Trường hợp a = 0
            // Khi đó phương trình trở thành bx + c = 0
            if (a == 0)
            {
                // b = 0
                if (b == 0)
                {
                    // c = 0
                    // => 0 = 0
                    // => vô số nghiệm
                    if (c == 0)
                    {
                        sn = -1;
                    }
                    else
                    {
                        // c khác 0
                        // => c = 0 là sai
                        // => vô nghiệm
                        sn = 0;
                    }
                }
                else
                {
                    // Phương trình bậc nhất:
                    // bx + c = 0
                    sn = 1;

                    x1 = -c / b;
                }
            }
            else
            {
                // Tính delta
                double delta = b * b - 4 * a * c;

                // Delta < 0
                // => vô nghiệm
                if (delta < 0)
                {
                    sn = 0;
                }

                // Delta = 0
                // => nghiệm kép
                else if (delta == 0)
                {
                    sn = 1;

                    x1 = -b / (2 * a);
                }

                // Delta > 0
                // => hai nghiệm phân biệt
                else
                {
                    sn = 2;
                    x1 = (-b - Math.Sqrt(delta))
                         / (2 * a);
                    x2 = (-b + Math.Sqrt(delta))
                         / (2 * a);
                    // Đảm bảo x1 <= x2
                    if (x1 > x2)
                    {
                        double tmp = x1;
                        x1 = x2;
                        x2 = tmp;
                    }
                }
            }
            return sn;
        }
    }
}