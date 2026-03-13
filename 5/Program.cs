//Recibir base y altura de un rectangulo y devolver su area
double Area (double bas, double altura)
{
    double Area = bas * altura;
    return Area;
}

Console.WriteLine("Ingrese la base del rectangulo");
double bas = double.Parse(Console.ReadLine());
Console.WriteLine("Ingrese la altura del rectangulo");
double altura = double.Parse(Console.ReadLine());
Console.WriteLine($"El area del rectangulo es de: {Area(bas, altura)}");