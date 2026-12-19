class Q3
{
    /*
     * Bài 3: Ứng Dụng Quy Đổi Tiền Tệ Ngoại Tệ Đa Tỷ Giá Ngân Hàng
Tình huống thực tế: Một quầy đổi tiền tại sân bay cần ứng dụng tính toán nhanh số tiền khách hàng nhận
được khi đổi từ Việt Nam Đồng (VND) sang các loại ngoại tệ phổ biến (USD, EUR, JPY, GBP) có tính phí dịch
vụ.
Kiến thức trọng tâm: Kiểu decimal, enum (CurrencyType), switch-case, định dạng tiền tệ quốc tế.
Yêu cầu bài toán:BÀI TẬP LẬP TRÌNH C# | CHỦ ĐỀ: KIỂU DỮ LIỆU (DATA TYPES)
Trang 4 / 13
• Tạo một enum tên CurrencyType gồm: USD, EUR, JPY, GBP.
• Khai báo tỷ giá cố định (Ví dụ: 1 USD = 25,400 VNĐ; 1 EUR = 27,200 VNĐ; 1 JPY = 165 VNĐ; 1 GBP =
32,100 VNĐ).
• Nhập vào số tiền VNĐ cần đổi (decimal) và chọn loại ngoại tệ muốn đổi.
• Phí dịch vụ quy đổi là 0.5% trên tổng số tiền VNĐ.
• Tính số tiền VNĐ thực tế sau khi trừ phí, sau đó quy đổi ra ngoại tệ tương ứng.
• In kết quả chính xác đến 2 chữ số thập phân kèm ký hiệu tiền tệ.
Ví dụ minh họa Input / Output:
--- INPUT ---
Nhập số tiền VNĐ: 10,000,000
Chọn ngoại tệ (1-USD, 2-EUR, 3-JPY, 4-GBP): 1
--- OUTPUT ---
Phí dịch vụ (0.5%): 50,000 VNĐ
Số tiền VNĐ tính đổi: 9,950,000 VNĐ
Số tiền USD nhận được: 391.73 USD
Gợi ý lập trình: Bắt buộc dùng decimal cho tất cả các phép tính liên quan đến tiền tệ để tránh sai lệch số lẻ.
    */
    enum CurrencyType
    {
        USD=1,
        EUR,
        JPY,
        GBP
    }
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        decimal usdRate = 25_400m;
        decimal eurRate = 27_200m;
        decimal jpyRate = 165m;
        decimal gbpRate = 32_100m;

        decimal[] rates = { usdRate, eurRate, jpyRate, gbpRate};
        Console.Write("Số tiền (VNĐ) cần đổi: ");
        decimal amount;
        while (!(decimal.TryParse(Console.ReadLine(), out amount)&& amount >0))
        {
            Console.Write("Không hợp lệ, thử lại: ");
        }

        Console.WriteLine("Bảng quy đổi ngoại tệ");
        for (int i = 1; i <= 4; i++)
        {
            Console.WriteLine($"1 {(CurrencyType)i} = {rates[i-1]:N0} VNĐ");
        }

        Console.Write("Chọn ngoại tệ (1-USD, 2-EUR, 3-JPY, 4-GBP): ");
        int choice;
        while(!(int.TryParse(Console.ReadLine(), out choice) && choice >0 && choice <=4))
        {
            Console.Write("Không hợp lệ, thử lại: ");
        }

        decimal rate = choice switch
        {
            1 => usdRate,
            2 => eurRate,
            3 => jpyRate,
            4 => gbpRate,
            _ => 0
        };

        decimal fee = 0.005m;
        decimal amountAfterFee = amount * (1 - fee);
        decimal convertedAmount = amountAfterFee/rate;

        Console.WriteLine($"Phí dịch vụ: {amount*fee:N0} VNĐ");
        Console.WriteLine($"Số tiền VNĐ được đổi: {amountAfterFee:N0} VNĐ");
        Console.WriteLine($"Số tiền {(CurrencyType)choice} sau đổi: {convertedAmount:N} {(CurrencyType)choice}");
    }
}