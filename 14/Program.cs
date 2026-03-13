//Distancia recorrida con el tiempo y devolver la velocidad promedio
double distancia;
double tiempo;
double Resultado(double distancia, double tiempo)
{
    double resultado = distancia / tiempo;
    return resultado;
}
Console.WriteLine("Ingrese la distancia recorrida en km");
distancia = double.Parse(Console.ReadLine());
Console.WriteLine("Ingrese el tiempo empleado en horas");
tiempo = double.Parse(Console.ReadLine());
Console.WriteLine($"La velocidad es de {Resultado(distancia, tiempo)}km/h");