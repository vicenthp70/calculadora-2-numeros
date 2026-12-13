using Calculadora2Numeros;

Console.WriteLine("Calculadora de dos números");
Console.Write("Primer número: ");
if (!double.TryParse(Console.ReadLine(), out double a))
{
    Console.WriteLine("Captura un número válido.");
    return;
}

Console.Write("Segundo número: ");
if (!double.TryParse(Console.ReadLine(), out double b))
{
    Console.WriteLine("Captura un número válido.");
    return;
}

Console.Write("Operación (+, -, *, /): ");
string? entrada = Console.ReadLine();
if (string.IsNullOrWhiteSpace(entrada))
{
    Console.WriteLine("Elige una operación.");
    return;
}

try
{
    double resultado = Calculadora.Calcular(a, b, entrada.Trim()[0]);
    Console.WriteLine($"{a} {entrada.Trim()[0]} {b} = {resultado}");
}
catch (Exception ex) when (ex is DivideByZeroException or ArgumentException)
{
    Console.WriteLine(ex.Message);
}
