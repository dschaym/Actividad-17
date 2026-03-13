//Estudiantes por curso y mostar la cantidad de estudiantes en el aula
int estudiantes = 0;
resultado(estudiantes);
void resultado(int estudiantes)
{
    Console.WriteLine("Ingrese la cantidad de estudiantes");
    estudiantes = int.Parse(Console.ReadLine());
    Console.WriteLine($"La cantidad de estudiantes en el aula es de: {estudiantes}");
}