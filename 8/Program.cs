//Promedio de tres notas
double Promedio (double nota1,  double nota2, double nota3)
{
    double Promedio = (nota1 + nota2 + nota3) / 3;
    return Promedio;
}
Console.WriteLine("Ingrese la nota del estudiante 1");
double nota1 = double.Parse(Console.ReadLine());
Console.WriteLine("Ingrese la nota del estudiante 2");
double nota2 = double.Parse(Console.ReadLine());
Console.WriteLine("Ingrese la nota del estudiante 3");
double nota3 = double.Parse(Console.ReadLine());
Console.WriteLine($"El promedio de las 3 notas es de: {Promedio(nota1, nota2, nota3)}");