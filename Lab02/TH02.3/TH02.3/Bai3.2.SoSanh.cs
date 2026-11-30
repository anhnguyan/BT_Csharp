using System;
namespace TH02
{
    // Interface dùng để so sánh 2 đối tượng
    // T là kiểu dữ liệu cần so sánh

    internal interface ISoSanh<T>
    {
        // So sánh 2 đối tượng
        // Kết quả:
        // < 0  : a đứng trước b
        // = 0  : a bằng b
        // > 0  : a đứng sau b

        int SoSanh(T a, T b);
    }
}