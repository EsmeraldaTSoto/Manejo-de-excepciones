using System;

public class OperadorInvalidoException : Exception
{
    public OperadorInvalidoException(string calculo)
        : base($"El operador '{calculo}' no es válido. Seleccione una opcion valida")
    { }
}

class Calculadora
{
    static void Main(string[] args)
    {
        Console.WriteLine("Calculadora\n");
        int num1 = 0, num2 = 0;
        string calculo;

        Console.Write("Ingrese la operacion: (+ , - , * , / )\n");
        calculo = Console.ReadLine().Trim();

        if (calculo != "+" && calculo != "-" && calculo != "*" && calculo != "/")
        {
            Console.WriteLine($"Error: El operador '{calculo}' no es válido. Seleccione una opcion valida");
            Console.ReadKey();
            return;
        }

        try
        {
            Console.WriteLine("Ingrese el primer numero: ");
            num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el segundo numero: ");
            num2 = int.Parse(Console.ReadLine());
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Debe ingresar un número válido.");
            return;
        }
        catch (OverflowException)
        {
            Console.WriteLine("Error: Numero fuera del rango permitido.");
            return;
        }

        try
        {
            int resultado = 0;
            switch (calculo)
            {
                case "+":
                    resultado = checked(num1 + num2);
                    break;
                case "-":
                    resultado = checked(num1 - num2);
                    break;
                case "*":
                    resultado = checked(num1 * num2);
                    break;
                case "/":
                    if (num2 == 0)
                        throw new DivideByZeroException();
                    resultado = num1 / num2;
                    break;
            }

            Console.WriteLine($"Resultado: {resultado}");
           
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Error: No se puede dividir entre cero.");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Error: El resultado está fuera del rango de int.");
        }
        finally
        {
            Console.WriteLine("Calculo Finalizado.");
            Console.ReadKey();
        }
    }
}