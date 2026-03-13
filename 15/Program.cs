//Base y altura de un triangulo y devolver sua area
double AreaTriangulo (double bas, double altura)
{
    double AreaTriangulo = (bas * altura) / 2;
    return AreaTriangulo;
}

Console.WriteLine("Ingrese la base del triángulo");
double bas = double.Parse(Console.ReadLine());
Console.WriteLine("Ingrese la altura del triángulo");
double altura = double.Parse(Console.ReadLine());
Console.WriteLine($"El área del triángulo es de {AreaTriangulo(bas, altura)}");