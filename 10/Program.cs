//El cubo de un numero
double Cubo (double numero)
{
    double Cubo = numero * numero * numero;
    return Cubo;
}

Console.WriteLine("Ingrese un numero para elevarlo al cubo");
double numero = double.Parse(Console.ReadLine());
Console.WriteLine($"El resultado es de: {Cubo(numero)}");