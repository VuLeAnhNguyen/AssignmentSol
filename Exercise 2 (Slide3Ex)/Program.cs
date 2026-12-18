class Exercise2
{
    static void Main() //runner
    {
        //Q1();
       // Q2();
        //Q3();
    }
    //The Celsius scale is centigrade, 100 divisions separate the freezing point
    //from the boiling point of water. On the Fahrenheit scale of Anglo-Saxons,
    //these two points are 180 degrees apart. The Kelvin scale is an absolute
    //scale used in science.
    //▸Create a C# program to convert from degrees Celsius to Kelvin and
    //Fahrenheit. Request the user the number of degrees celsius to convert
    //them using the following conversion tables:
    //-kelvin = celsius + 273
    //- fahrenheit = celsius x 18 / 10 + 32
    //- Input
    //• 33
    //- Output
    //• kelvin= 306
    //• fahrenheit= 91
    static void Q1()
    {
        Console.Write("Celsius degree: ");
        double.TryParse(Console.ReadLine(), out double c);

        double k = c + 273,
               f = c * 1.8 + 32;

        Console.WriteLine("Kenvin: "+(int)k);
        Console.WriteLine("Fahrenheit: " + (int)f);
    }
//Create a program in C# for calculate the surface and volume of a sphere, given its
//radius.
//- surface= 4 * pi * radius squared
//- volume= 4 / 3 * pi * radius cubed
//- Input
//• 60
//- Output
//• Surface: 45238,93
//• Volume: 678584,1
    static void Q2()
    {
        double.TryParse(Console.ReadLine(), out double r);

        double surface = 4 * Math.PI * Math.Pow(r, 2);
        double volume = 4 / 3 * Math.PI * Math.Pow(r, 3);

        Console.WriteLine("Surface: "+surface);
        Console.WriteLine("Volume: "+volume);
    }

    /*
     * Write a program in C# that calculates the result of adding, subtracting,
multiplying and dividing two numbers entered by the user.
- In addition you should also calculate the rest of the division on the last line.
- Input
• 12
• 3
- Output
• 12 + 3 = 15
• 12 - 3 = 9
• 12 x 3 = 36
• 12 / 3 = 4
• 12 mod 3 = 0
    */
    static void Q3()
    {
        Console.Write("a ="); double.TryParse(Console.ReadLine(), out double a);
        Console.Write("b ="); double.TryParse(Console.ReadLine(), out double b);

        Console.WriteLine($"{a} + {b} = {a+b}");
        Console.WriteLine($"{a} - {b} = {a-b}");
        Console.WriteLine($"{a} x {b} = {a*b}");
        Console.WriteLine($"{a} / {b} = {a/b}");
        Console.WriteLine($"{a} mod {b} = {a%b}");
    }

}