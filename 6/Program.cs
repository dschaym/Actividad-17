// Grados Celsius a Fahrenheit
double Fa (double c)
{
    double Fa = ((c * 9 / 5) + 32);
    return Fa;
}
Console.WriteLine("De grados °C a °F ");
double c = double.Parse(Console.ReadLine());
Console.WriteLine($"El resultado es de: {Fa(c)}°F");