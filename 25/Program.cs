//Base y altura de un reactandulo, devolver su area
AreaRectangulo();
void AreaRectangulo()
{
    Console.WriteLine("Ingrese la base del rectangulo");
    double bas = double.Parse(Console.ReadLine());
    Console.WriteLine("Ingrese la altura del rectangulo");
    double altura = double.Parse(Console.ReadLine());
    Console.WriteLine($"El area del rectangulo es de: {(bas * altura)}");
}
