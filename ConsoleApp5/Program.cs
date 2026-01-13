namespace ConsoleApp5
{
    class Calculator
    {
        public int Add(int a, int b)
        {
            return a + b;
        }

        public int Sub(int a, int b)
        {
            return a - b;
        }

        public int Mul(int a, int b)
        {
            return a * b;
        }

        public int Div(int a, int b)
        {
            if (b == 0)
                throw new Exception("Division by zero is not allowed");

            return a / b;
        }
        internal class Program
    {
        static void Main(string[] args)
        {
                Calculator calc = new Calculator();

                try
                {
                    Console.Write("Enter first number: ");
                    int a = int.Parse(Console.ReadLine()!);

                    Console.Write("Enter second number: ");
                    int b = int.Parse(Console.ReadLine()!);

                    Console.WriteLine("Choose operation:");
                    Console.WriteLine("1 - Add");
                    Console.WriteLine("2 - Subtract");
                    Console.WriteLine("3 - Multiply");
                    Console.WriteLine("4 - Divide");

                    int choice = int.Parse(Console.ReadLine()!);
                    int result = 0;

                    if (choice == 1)
                        result = calc.Add(a, b);
                    else if (choice == 2)
                        result = calc.Sub(a, b);
                    else if (choice == 3)
                        result = calc.Mul(a, b);
                    else if (choice == 4)
                        result = calc.Div(a, b);
                    else
                        throw new Exception("Invalid operation");

                    Console.WriteLine("Result: " + result);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
    }
}
