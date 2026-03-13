//Recibir el salario por hora y horas trabajadas para saber su total
double SalarioTotal (double salario, int horas)
{
    double SalarioTotal = salario * horas;
    return SalarioTotal;
}
Console.WriteLine("Ingrese cuanto le pagan por hora");
double salario = double.Parse(Console.ReadLine());
Console.WriteLine("Ingrese la cantidad de horas trabajadas");
int horas = int.Parse(Console.ReadLine());
Console.WriteLine($"Su salario total es de: Q{SalarioTotal(salario, horas)}");