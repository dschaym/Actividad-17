// De minutos a horas
double Horas (double minutos)
{
    double Horas = minutos / 60;
    return Horas;
}
Console.WriteLine("Ingrese los minutos para saber su hora");
int minutos = int.Parse(Console.ReadLine());
Console.WriteLine($"Los minutos son de {Horas(minutos)} horas");