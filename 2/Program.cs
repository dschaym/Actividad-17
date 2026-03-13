//Devolver el numero al cuadrado
double Cuadrado (double numero)
{
    return numero * numero;
}
Console.WriteLine("Ingrese un numero para saber su elevacion al cuadrado");
double numero = double.Parse(Console.ReadLine());
Console.WriteLine($"El resultado es: {Cuadrado(numero)}");