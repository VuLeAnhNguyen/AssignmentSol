using System.Collections.Concurrent;

class Q2
{
    /*
     * Bài 2: Hệ Thống Theo Dõi Chỉ Số BMI & Đánh Giá Tình Trạng Sức Khỏe
Tình huống thực tế: Một ứng dụng theo dõi sức khỏe cá nhân cần tính chỉ số khối cơ thể (BMI - Body Mass
Index) dựa trên chiều cao và cân nặng do người dùng cung cấp, đồng thời đưa ra lời khuyên về cân nặng lý
tưởng.
Kiến thức trọng tâm: Kiểu double, ép kiểu, Math.Pow(), định dạng số thập phân ({0:F2}), cấu trúc rẽ nhánh.
Yêu cầu bài toán:
• Nhập vào chiều cao (tính bằng mét, ví dụ 1.72) và cân nặng (tính bằng kg, ví dụ 68.5).
• Tính chỉ số BMI theo công thức: BMI = Cân nặng / (Chiều cao ^ 2).
• Phân loại tình trạng sức khỏe theo chuẩn WHO dành cho người châu Á:
• + BMI < 18.5: Gầy (Thiếu cân)
• + 18.5 <= BMI < 23.0: Bình thường (Lý tưởng)
• + 23.0 <= BMI < 25.0: Thừa cân (Tiền béo phì)
• + BMI >= 25.0: Béo phì
• Tính dải cân nặng lý tưởng cho chiều cao đó (Cân nặng tối thiểu = 18.5 * Chiều cao^2; Cân nặng tối đa =
22.9 * Chiều cao^2).
• Xuất ra chỉ số BMI (lấy 2 chữ số thập phân), phân loại và khoảng cân nặng lý tưởng.
Ví dụ minh họa Input / Output:
--- INPUT ---
Chiều cao (m): 1.68
Cân nặng (kg): 72.0
--- OUTPUT ---
Chỉ số BMI của bạn: 25.51
Phân loại sức khỏe: Béo phì
Khuyên dùng: Cân nặng lý tưởng của bạn nên từ 52.21 kg đến 64.63 kg.
Gợi ý lập trình: Chiều cao và cân nặng nên dùng double. Dùng Math.Round(bmi, 2) hoặc định dạng {bmi:F2} khi in
ra màn hình.
    */
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Write("Height(m): ");
        double height;
        while(true)
        {
            if (!double.TryParse(Console.ReadLine(), out height ))
            {
                Console.WriteLine("Invalid Input, try again");
            }
            else if (height <= 0)
            {
                Console.WriteLine("Height must be positive, try again");
            }
            else
            {
                break;
            }
            Console.Write("Height(m): ");
        }

        Console.Write("Weight(kg): ");
        double weight;
        while (true)
        {
            if (!double.TryParse(Console.ReadLine(), out weight))
            {
                Console.WriteLine("Invalid Input, try again");
            }
            else if (weight <= 0)
            {
                Console.WriteLine("Weight must be positive, try again");
            }
            else
            {
                break;
            }
            Console.Write("Weight(kg): ");
        }

        double bmiIndex = weight / Math.Pow(height, 2);
        string bodyType;
        if (bmiIndex<18.5)
        {
            bodyType = "Thiếu cân";
        }
        else if (bmiIndex <23)
        {
            bodyType = "Bình Thường (Lý tưởng)";
        }
        else if (bmiIndex <25)
        {
            bodyType = "Thừa cân (Tiền béo phì)";
        }
        else
        {
            bodyType = "Béo phì";
        }

        double minIdeaWeight = 18.5 * Math.Pow(height, 2);
        double maxIdeaWeight = 22.9 * Math.Pow(height, 2);

        //output
        Console.WriteLine($"BMI index: {bmiIndex:N}");
        Console.WriteLine($"Classification: {bodyType}");
        Console.WriteLine($"Idea weight: {minIdeaWeight:N} - {maxIdeaWeight:N}");
    }
}