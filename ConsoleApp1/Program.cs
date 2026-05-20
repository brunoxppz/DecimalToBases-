using ConvertBases;

namespace program
{
    class Programa
    {
        static void Main(string[] args)
        {
            var myValue = 756;
            Console.WriteLine("Decimal value " + myValue);

            ConvertBases.Convert convert = new ConvertBases.Convert();

            Console.WriteLine("Value "+ myValue + " Decimal to Hexa " + convert.convertBases(myValue,16));
            Console.WriteLine("Value "+ myValue + " Decimal to Octal " + convert.convertBases(myValue,8));
            Console.WriteLine("Value "+ myValue + " Decimal to Binary " + convert.convertBases(myValue,2));

            Console.WriteLine("HEXA 2F4 TO DECIMAL " + convert.BasesToDecimal("2F4", 16));
            Console.WriteLine("Octal 1364 TO DECIMAL " + convert.BasesToDecimal("1364", 8));
            Console.WriteLine("Binary 1011110100 TO DECIMAL " + convert.BasesToDecimal("1011110100", 2));
        }
    }
}