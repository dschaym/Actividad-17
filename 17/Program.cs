//Estudiantes y sus promedio
double notas = 0;
int estudiantes;
double contador = 0;

Console.WriteLine("Ingrese la cantidad de estudiantes a registrar");
estudiantes = int.Parse(Console.ReadLine());
Console.WriteLine($"El promedio del grupo es de: {Respuesta(notas, estudiantes)}");
double Respuesta(double notas, int estudiantes)
{
    for (int i = 1; i <= estudiantes; i++)
    {
        Console.WriteLine($"Ingrese la nota del alumno {i}");
        notas = double.Parse(Console.ReadLine());
        contador = contador + notas;
    }
    double resultado = contador / estudiantes;
    return resultado;
}