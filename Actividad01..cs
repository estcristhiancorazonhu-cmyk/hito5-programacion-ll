using System;

class Actividad01
{
    static void Main()
    {
        string producto;
        int cantidad;
        double costoUnitario, precioVenta;
        double inversion, ingreso, ganancia, rentabilidad;

        Console.WriteLine("=== ACTIVIDAD 1: CALCULO DE GANANCIAS ===");

        Console.Write("Ingrese el nombre del producto: ");
        producto = Console.ReadLine();

        Console.Write("Ingrese la cantidad: ");
        cantidad = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el costo unitario: ");
        costoUnitario = double.Parse(Console.ReadLine());

        Console.Write("Ingrese el precio de venta: ");
        precioVenta = double.Parse(Console.ReadLine());

        if (cantidad <= 0 || costoUnitario <= 0 || precioVenta < 0)
        {
            Console.WriteLine("Error: los datos ingresados no son validos.");
        }
        else
        {
            inversion = cantidad * costoUnitario;
            ingreso = cantidad * precioVenta;
            ganancia = ingreso - inversion;
            rentabilidad = (ganancia / inversion) * 100;

            Console.WriteLine("\n=== RESULTADOS ===");
            Console.WriteLine("Producto: " + producto);
            Console.WriteLine("Cantidad: " + cantidad);
            Console.WriteLine("Inversion: Bs " + inversion);
            Console.WriteLine("Ingreso potencial: Bs " + ingreso);
            Console.WriteLine("Ganancia bruta: Bs " + ganancia);
            Console.WriteLine("Rentabilidad: " + rentabilidad + "%");
        }

        Console.WriteLine("\nPresione una tecla para salir.");
        Console.ReadKey();
    }
}