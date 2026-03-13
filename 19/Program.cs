//Nombre del estudiante y sus tres calificaciones, devolver el promedio
double notas = 0;
string nombre;
double promedio = 0;

Console.WriteLine("Ingrese el nombre del estudiante: ");
nombre = Console.ReadLine();
Console.WriteLine($"El estudiante {nombre} tiene un promedio de {Promedio(notas)}");
double Promedio (double notas)
{
    for (int i = 1; i <= 3; i++)
    {
        Console.WriteLine($"Ingrese la nota {i}");
        notas = double.Parse(Console.ReadLine());
        promedio = promedio + notas;
    }
    return promedio / 3;
}
