//Reporte de estudiante
string nombre = "";
string curso = "";
double contador = 0;
double calificaciones = 0;
Resultado(nombre, curso, calificaciones, contador);
void Resultado(string nombre, string curso, double calificaiones, double contador)

{
    Console.WriteLine("Ingrese el nombre del estudiante");
    nombre = Console.ReadLine();
    Console.WriteLine("Ingrese el nombre del curso");
    curso = Console.ReadLine();
    for (int i = 1; i <= 3; i++)
    {
        Console.WriteLine($"Ingrese la nota {i}");
        calificaciones = double.Parse(Console.ReadLine());
        contador = calificaciones + contador;
    }
    Console.WriteLine($"Estudiante {nombre} \n Curso {curso} \n Promedio de {contador / 3}");
}