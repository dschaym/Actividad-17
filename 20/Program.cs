//Dias trabajdos con pago diario y devolver el salario total
int dias;
double pago;

Console.WriteLine("Ingrese cuantos dias a trabajado");
dias = int.Parse(Console.ReadLine());
Console.WriteLine("Ingrese su pago diario");
pago = double.Parse(Console.ReadLine());
Console.WriteLine($"Su salario total es de Q{Salario(dias, pago)}");
double Salario (int dias, double pago)
{
    return pago * dias;
}