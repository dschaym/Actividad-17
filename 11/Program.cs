//De kilogramos a libras
double Libras (double kilogramos)
{
    double Libras = kilogramos * 2.20462;
    return Libras;
}
Console.WriteLine("Ingrese su peso en kilogramoas para convertilo a libras");
double kilogramos = double.Parse(Console.ReadLine());
Console.WriteLine($"Su peso es de: {Libras(kilogramos)}libras");