//Radio de un circulo y mostrar area
Area();
void Area()
{
    Console.WriteLine("Ingrese el radio del circulo");
    double radio = double.Parse(Console.ReadLine());
    Console.WriteLine($"El area del circulo es de {(3.1416*(radio*radio))}");
}