namespace Calculadora2Numeros;

/// <summary>
/// Lógica de la calculadora: suma, resta, multiplica y divide dos números.
/// La página web (index.html) usa exactamente estas mismas reglas.
/// </summary>
public static class Calculadora
{
    public static double Sumar(double a, double b) => a + b;

    public static double Restar(double a, double b) => a - b;

    public static double Multiplicar(double a, double b) => a * b;

    public static double Dividir(double a, double b)
    {
        if (b == 0)
            throw new DivideByZeroException("No se puede dividir entre cero.");
        return a / b;
    }

    public static double Calcular(double a, double b, char operacion) => operacion switch
    {
        '+' => Sumar(a, b),
        '-' => Restar(a, b),
        '*' => Multiplicar(a, b),
        '/' => Dividir(a, b),
        _ => throw new ArgumentException($"Operación no válida: {operacion}", nameof(operacion)),
    };
}
