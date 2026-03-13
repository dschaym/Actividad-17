//Recibir el radio de un circulo y devolver el area
double Area (double Radio)
{
    double Area = ((Radio * Radio) * 3.1416);
    return Area;
}
Console.WriteLine("Ingrese el radio del circulo");
double Radio = double.Parse(Console.ReadLine());
Console.WriteLine($"El area del circulo es: {Area(Radio)}");