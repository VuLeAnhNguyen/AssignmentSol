class Exercise_1
{
    static void Main() //runner
    {
        //Q1();
        //Q2();
        //Q3();
        //Q4();
        //Q5();
        //Q6();
        //Q7();
        //Q8();
        //Q9();
        //Q10();
    }
    //1.to Add / Sum Two Numbers.
    static void Q1()
    {
        Console.Write("a ="); decimal a = decimal.Parse(Console.ReadLine());
        Console.Write("b ="); decimal b = decimal.Parse(Console.ReadLine());
        Console.WriteLine("a + b = "+a+b);
    }

    //2.to Swap Values of Two Variables.
    static void Q2()
    {
        Console.Write("a ="); decimal a = decimal.Parse(Console.ReadLine());
        Console.Write("b ="); decimal b = decimal.Parse(Console.ReadLine());
        //
        Console.WriteLine("before a = "+a+",b = ",b);
        decimal temp;
        temp = a;
        a = b;
        b = temp;
        Console.WriteLine("after a = "+a+",b = ",b);
    }

    //3. to Multiply two Floating Point Numbers
    static void Q3()
    {
        Console.Write("a ="); float a = float.Parse(Console.ReadLine());
        Console.Write("b ="); float b = float.Parse(Console.ReadLine());
        Console.WriteLine("a*b"+a*b);
    }

    //4. to convert feet to meter
    static void Q4()
    {
        decimal FeetToMeter(decimal feet)
        {
            decimal meter = feet * 0.3048m;
            return meter;
        }
        Console.Write("a ="); decimal a = decimal.Parse(Console.ReadLine());
        Console.Write("b ="); decimal b = decimal.Parse(Console.ReadLine());
        Console.WriteLine($"{a} feet = {FeetToMeter(a)} meter");
    }

    //5. to convert Celsius to Fahrenheit and vice versa
    static void Q5()
    {
        decimal CelsiusToFahrenit(decimal c)
        {
            decimal f = c * 1.8m + 32;
            return f;
        }

        decimal FahrenitToCelsius(decimal f)
        {
            decimal c = (f - 32m)/1.8m;
            return c;
        }
        Console.Write("c ="); decimal c = decimal.Parse(Console.ReadLine());
        Console.Write("f ="); decimal f = decimal.Parse(Console.ReadLine());
        Console.WriteLine($"{c}C = {CelsiusToFahrenit(c)}F");
        Console.WriteLine($"{f}F = {FahrenitToCelsius(f)}C");
    }

    //6. to find the Size of data types
    static void Q6()
    {
         //SizeOf?
    }

    //7. to Print ASCII Value (tip: read character, print number of this char)
    static void Q7()
    {
        var a = Console.Read();
        Console.WriteLine("ASCII Value: "+a);
    }

    //8. to Calculate Area of Circle
    static void Q8()
    {
        Console.Write("radius: "); double r= double.Parse(Console.ReadLine());
        Console.WriteLine("Area of circle: "+Math.Pow(r,2)*Math.PI);
    }

    //9. to Calculate Area of Square
    static void Q9()
    {
        Console.Write("side ="); double s = double.Parse(Console.ReadLine());
        Console.WriteLine("Area of square: "+s*s);
    }

    //10. to convert days to years, weeks and days
    static void Q10()
    {
        Console.Write("days: ");
        int totalDays = int.Parse(Console.ReadLine());

        int years = totalDays / 365;
        int remainingDays = totalDays % 365;

        int weeks = remainingDays / 7;
        int days = remainingDays % 7;

        Console.WriteLine($"{totalDays} days = {years} year(s), {weeks} week(s), and {days} day(s)");
    }
}








