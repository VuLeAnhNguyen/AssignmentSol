class Q1
{
    /* Tình huống thực tế: Tập đoàn Điện lực Việt Nam (EVN) áp dụng biểu giá điện sinh hoạt bậc thang lũy tiến
để khuyến khích người dân tiết kiệm điện. Hãy viết chương trình tính hóa đơn tiền điện hàng tháng cho một
hộ gia đình.
Kiến thức trọng tâm: Kiểu decimal, ép kiểu dữ liệu, định dạng tiền tệ ({0:C} hoặc #,##0 VNĐ), tính toán toán
học.
Yêu cầu bài toán:
• Nhập vào chỉ số điện cũ (kWh) và chỉ số điện mới (kWh). Kiểm tra điều kiện chỉ số mới phải lớn hơn hoặc
bằng chỉ số cũ.
• Tính lượng điện tiêu thụ trong tháng = Chỉ số mới - Chỉ số cũ.
• Tính tiền điện theo các bậc giá chưa thuế (Giá giả định năm 2026):
• + Bậc 1: Cho 50 kWh đầu tiên (từ 0 - 50 kWh): 1.806 VNĐ/kWh
• + Bậc 2: Cho 50 kWh tiếp theo (từ 51 - 100 kWh): 1.866 VNĐ/kWh
• + Bậc 3: Cho 100 kWh tiếp theo (từ 101 - 200 kWh): 2.167 VNĐ/kWh
• + Bậc 4: Cho 100 kWh tiếp theo (từ 201 - 300 kWh): 2.729 VNĐ/kWh
• + Bậc 5: Cho toàn bộ kWh từ 301 kWh trở lên: 3.050 VNĐ/kWh
• Cộng thêm 8% Thuế Giá trị gia tăng (VAT).
• In hóa đơn chi tiết gồm: Số kWh tiêu thụ, Tiền điện chưa thuế, Tiền thuế VAT và Tổng tiền phải thanh toán
(làm tròn đến hàng đơn vị decimal). */
    static void Main()
    {
        decimal oldElectricMeter;
        Console.Write("Old electric meter readings (kWh): ");

        while (!decimal.TryParse(Console.ReadLine(), out oldElectricMeter))
        {
            Console.WriteLine("Invalid input, try again ");
            Console.Write("Old electric meter readings (kWh): ");
        }

        decimal newElectricMeter;
        Console.Write("New electric meter readings (kWh): ");

        while (true)
        {
            if (!decimal.TryParse(Console.ReadLine(), out newElectricMeter))
            {
                Console.WriteLine("Invalid input, try again.");
            }
            else if (newElectricMeter < oldElectricMeter)
            {
                Console.WriteLine("New meter reading must be greater than or equal to old meter.");
            }
            else
            {
                break;
            }
            Console.Write("New electric meter readings (kWh): ");
        }
        decimal electricConsumption = newElectricMeter - oldElectricMeter;

        decimal t1Rate = 1806m, t1Hold = 50, t1Cost = t1Rate * t1Hold;
        decimal t2Rate = 1866m, t2Hold = 100, t2Cost = t2Rate * (t2Hold - t1Hold);
        decimal t3Rate = 2167m, t3Hold = 200, t3Cost = t3Rate * (t3Hold - t2Hold);
        decimal t4Rate = 2729m, t4Hold = 300, t4Cost = t4Rate * (t4Hold - t3Hold);
        decimal t5Rate = 3050m;

        decimal electricBillBeforeVat;

        if (electricConsumption <= t1Hold)
        {
            electricBillBeforeVat = t1Rate * electricConsumption;
        }
        else if (electricConsumption <= t2Hold)
        {
            electricBillBeforeVat = t1Cost + t2Rate * (electricConsumption - t1Hold);
        }
        else if (electricConsumption <= t3Hold)
        {
            electricBillBeforeVat = t1Cost + t2Cost + t3Rate * (electricConsumption - t2Hold);
        }
        else if (electricConsumption <= t4Hold)
        {
            electricBillBeforeVat = t1Cost + t2Cost + t3Cost + t4Rate * (electricConsumption - t3Hold);
        }
        else
        {
            electricBillBeforeVat = t1Cost + t2Cost + t3Cost + t4Cost + t5Rate * (electricConsumption - t4Hold);
        }

        decimal Vat = 0.08m;
        decimal electricBillAfterVat = electricBillBeforeVat * (1 + Vat);

        //output
        Console.WriteLine($"kWh Consumption: {electricConsumption:N2}");
        Console.WriteLine($"Electric bill before VAT: {electricBillBeforeVat:N2}");
        Console.WriteLine($"VAT pay: {electricBillBeforeVat * Vat:N2}");
         Console.WriteLine($"Electric bill pay {electricBillAfterVat:N2}");
    }
}