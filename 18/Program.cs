//Productos comprados con su precio y devolver el total
double precios = 0;
int productos;
double contador = 0;

Console.WriteLine("Ingrese la cantidad de productos comprados");
productos = int.Parse(Console.ReadLine());
Console.WriteLine($"La cantidad de productos es de: {productos}\n El total es de: Q{Resultado(precios, productos)} ");
double Resultado(double precios, int productos)
{
    for (int i = 1; i <= productos; i++)
    {
        Console.WriteLine($"Ingrese el precio del producto {i}");
        precios = double.Parse(Console.ReadLine());
        contador = contador + precios;
    }
    return contador;
}