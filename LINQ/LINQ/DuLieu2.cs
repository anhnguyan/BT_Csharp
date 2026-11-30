using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ
{
    public class DuLieu2
    {
        public static List<He> DS_He()
        {
            return new List<He>
            {
                new He
                {
                    MaHe = "KTV",
                    TenHe = "Kỹ thuật viên"
                },
                new He
                {
                    MaHe = "CD",
                    TenHe = "Chuyên đề"
                },
                new He
                {
                    MaHe = "QT",
                    TenHe = "Chứng chỉ quốc tế"
                }
            };
        }
    }
}
