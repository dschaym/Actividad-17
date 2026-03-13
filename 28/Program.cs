//Solicitud de 3 notas del estudiante y mostar promedio
double calificaciones = 0;
double contador = 0;

Console.WriteLine("Ingrese el nombre del estudiante");
    string nombre = Console.ReadLine();

Console.WriteLine("Notas");
resultado(calificaciones, contador);

void resultado(double calificaciones, double contador)
{
    for (int i = 1; i <= 3; i++)
    {
        Console.WriteLine($"Ingrese la nota {i}");
        calificaciones = double.Parse(Console.ReadLine());
        contador = calificaciones + contador;
    }
    Console.WriteLine($"EL promedio del estudiante {nombre} es de: {contador / 3}");
}