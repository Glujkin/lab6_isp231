namespace lab6_isp231
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                try
                {
                    Console.Write("Введите первое число: ");
                    double number1 = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Введите второе число: ");
                    double number2 = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Введите операцию (+, -, *, /): ");
                    string op = Console.ReadLine();

                    double result = 0;

                    switch (op)
                    {
                        case "+":
                            result = Add(number1, number2);
                            break;
                        case "-":
                            result = Subtract(number1, number2);
                            break;
                        case "*":
                            result = Multiply(number1, number2);
                            break;
                        case "/":
                            result = Divide(number1, number2);
                            break;
                        default:
                            throw new Exception("Неизвестная операция!");
                    }

                    Console.WriteLine($"Результат: {result}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка: введите корректные числа!");
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("Ошибка: деление на ноль невозможно!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Произошла ошибка: {ex.Message}");
                }
                finally
                {
                    Console.WriteLine("Нажмите Enter для продолжения...");
                    Console.ReadLine();
                }
            }
        }

        static double Add(double a, double b) => a + b;

        static double Subtract(double a, double b) => a - b;

        static double Multiply(double a, double b) => a * b;

        static double Divide(double a, double b)
        {
            if (b == 0) throw new DivideByZeroException();
            return a / b;
        }
    }

}
