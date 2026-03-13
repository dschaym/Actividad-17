//Precio de un producto y mostrar precio con descuento
double precio;
double descuento;

Console.WriteLine("Ingrese el precio");
precio = double.Parse(Console.ReadLine());
Console.WriteLine("Descuento del 10%...");
Resultado(precio);
void Resultado(double precio)
{
    Console.WriteLine($"El total es de: Q{precio - (precio * (0.10))}");
}