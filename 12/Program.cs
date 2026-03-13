//Edad a mensaje
int Mensaje (int edad)
{
    int Mensaje = edad;
    return Mensaje;
}
Console.WriteLine("Ingrese su edad en numeros");
int edad = int.Parse(Console.ReadLine());
Console.WriteLine($"Usted tiene {Mensaje(edad)} años");