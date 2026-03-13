//Varios productos y su total
double producto = 0;
double contador = 0;
int cantidadProductos;
double Resultado (int cantidadProductos, double contador, double producto)

{
    for (int i = 1; i <= cantidadProductos; i++)
    {
        Console.WriteLine($"Ingrese el precio del producto {i}");
        producto = double.Parse(Console.ReadLine());
        contador = contador + producto;
    }
    return contador;
}

Console.WriteLine("Ingrese la cantidad de productos que va a comprar");
cantidadProductos = int.Parse(Console.ReadLine());
Console.WriteLine($"El total de su compra es de Q{Resultado(cantidadProductos, contador, producto)}");