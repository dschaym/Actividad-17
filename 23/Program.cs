//Dos numero y su suma
Suma();
void Suma()
{
    Console.WriteLine("Ingrese el primer numero");
    double numero1 = double.Parse(Console.ReadLine());
    Console.WriteLine("Ingrese el segundo numero");
    double numero2 = double.Parse(Console.ReadLine());
    Console.WriteLine($"El resultado de su suma es de {numero1 + numero2}");
}