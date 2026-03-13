//Edad de una persona y devolver año aproximado de nacimiento
double edad;
Console.WriteLine("Ingrese su edad");
edad = double.Parse(Console.ReadLine());
Resultado(edad);
void Resultado(double edad)
{
    Console.WriteLine($"Su año de nacimiento es: {2026 - edad}");
}