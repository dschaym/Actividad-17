// Recibir un numero y devolver su doble
double Doble (double numero)
{
    return numero * 2;
}
Console.WriteLine("Ingrese un numero para saber su doble");
double numero = double.Parse(Console.ReadLine());
Console.WriteLine($"El resultado es de: {Doble(numero)}");