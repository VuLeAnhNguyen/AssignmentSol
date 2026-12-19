using System.Globalization;

class Q4
{
    /*Bài 4: Tính Tuổi Chính Xác & Đếm Ngược Ngày Sinh Nhật
    Tình huống thực tế: Hệ thống chăm sóc khách hàng của một công ty bán lẻ cần tự động tính tuổi chính xác
    của khách hàng và đếm số ngày còn lại đến sinh nhật tiếp theo để gửi voucher ưu đãi.
    Kiến thức trọng tâm: Kiểu DateTime, TimeSpan, DateTime.ParseExact, toán tử trừ hai ngày, ép kiểu.
    Yêu cầu bài toán:
    • Nhập ngày tháng năm sinh của người dùng dưới dạng chuỗi 'dd/MM/yyyy' (ví dụ: '25/10/2002').
    • Chuyển đổi chuỗi thành DateTime sử dụng DateTime.TryParseExact để đảm bảo không bị lỗi định dạng.
    • Lấy ngày hiện tại hệ thống (now.Date).
    • Tính tuổi chính xác tính theo số năm.
    • Xác định ngày sinh nhật tiếp theo trong năm nay hoặc năm sau. Tính số ngày còn lại đến sinh nhật đó.
    • Hiển thị: Tuổi hiện tại, Tổng số ngày đã sống từ lúc sinh ra, và Số ngày còn lại đến sinh nhật kế tiếp.
    Ví dụ minh họa Input / Output:
    --- INPUT ---
    Nhập ngày sinh (dd/MM/yyyy): 15/09/2003
    --- OUTPUT ---
    Tuổi hiện tại: 22 tuổi
    Bạn đã sống tổng cộng: 8,376 ngày
 Sinh nhật tiếp theo còn: 25 ngày nữa
Gợi ý lập trình: Chênh lệch giữa 2 DateTime trả về một đối tượng TimeSpan. Dùng thuộc tính TotalDays của
TimeSpan.
    */
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Nhập ngày sinh (dd/MM/yyyy): ");

        DateTime birthDate;
        DateTime now = DateTime.Today;

        while (!(DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out birthDate) && birthDate < now))
        {
            Console.Write("Ngày sinh không hợp lệ, thử lại: ");
        }

        Console.WriteLine($"Ngày hiện tại {DateTime.Today:dd/MM/yyyy}");

        bool isFeb29 = birthDate.Day == 29 && birthDate.Month == 2;
        DateTime thisYearBirthDay = isFeb29 && !DateTime.IsLeapYear(now.Year) ?
            new DateTime(now.Year, 3, 1) : // temp only
            new DateTime(now.Year, birthDate.Month, birthDate.Day);


        bool isBirthdayPassed = now >= thisYearBirthDay;

        int age = isBirthdayPassed ?
            now.Year - birthDate.Year :
            now.Year - birthDate.Year - 1;

        Console.WriteLine($"Tuổi hiện tại: {age} tuổi");

        TimeSpan timeLived = now - birthDate;
        Console.WriteLine($"Đã sống được {timeLived.Days:N0} ngày");

        DateTime nextBirthDay;
        int daysToNextBirthDay;

        if (isFeb29)
        {
            if (DateTime.IsLeapYear(now.Year) && now < new DateTime(now.Year, birthDate.Month, birthDate.Day))
            {
                isBirthdayPassed = false;

                nextBirthDay = new DateTime(now.Year, 2, 29);
            }
            else
            {
                isBirthdayPassed = true;

                int leapYear = now.Year+1;
                while (!DateTime.IsLeapYear(leapYear))
                {
                    leapYear++;
                }
                nextBirthDay = new DateTime(leapYear, 2, 29);
            }
        }
        else
        {
            nextBirthDay = isBirthdayPassed?
                thisYearBirthDay.AddYears(1) :
                thisYearBirthDay;
        }
        daysToNextBirthDay = (nextBirthDay - now).Days;
        Console.WriteLine($"Sinh nhật tiếp theo còn {daysToNextBirthDay:N0}");
    }
}