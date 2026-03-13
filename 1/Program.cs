//Suma de dos numeros
double Suma(double numero1, double numero2)
{
    return numero1 + numero2;
}

Console.WriteLine("Ingrese el primer numero");
double numero1 = double.Parse(Console.ReadLine());
Console.WriteLine("Ingrese el segundo numero");
double numero2 = double.Parse(Console.ReadLine());
Console.WriteLine($"El resultado de la suma es de: {Suma(numero1, numero2)}");