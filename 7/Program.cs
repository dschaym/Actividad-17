//Precio y pocentaje de un producto, devolver precio final
double Precio(double precio, double porcentaje)
{
    double Precio = precio - (precio*(porcentaje/100));
    return Precio;
}
Console.WriteLine("Ingrese el precio del producto");
double precio = double.Parse(Console.ReadLine());
Console.WriteLine("Ingrese el porcentaje de descuento del producto");
double porcentaje = double.Parse(Console.ReadLine());
Console.WriteLine($"El Precio final es de: Q{Precio(precio, porcentaje)}");