using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("==================================");
            Console.WriteLine("       PRACTICA PROGRAMACION II");
            Console.WriteLine("==================================");
            Console.WriteLine("1. Calculo de ganancias");
            Console.WriteLine("2. Clasificacion de productos");
            Console.WriteLine("3. Registro diario de ventas");
            Console.WriteLine("4. Analisis de ventas semanales");
            Console.WriteLine("5. Busqueda de productos");
            Console.WriteLine("6. Ordenamiento de productos");
            Console.WriteLine("7. Matriz de ventas");
            Console.WriteLine("8. Simulador de descuentos");
            Console.WriteLine("9. Gestion de inventario");
            Console.WriteLine("10. Optimizacion de presupuesto");
            Console.WriteLine("0. Salir");
            Console.WriteLine("==================================");

            opcion = LeerEntero("Seleccione una actividad: ");

            Console.Clear();

            switch (opcion)
            {
                case 1: Actividad1(); break;
                case 2: Actividad2(); break;
                case 3: Actividad3(); break;
                case 4: Actividad4(); break;
                case 5: Actividad5(); break;
                case 6: Actividad6(); break;
                case 7: Actividad7(); break;
                case 8: Actividad8(); break;
                case 9: Actividad9(); break;
                case 10: Actividad10(); break;
                case 0:
                    Console.WriteLine("Programa finalizado.");
                    break;
                default:
                    Console.WriteLine("Opcion incorrecta.");
                    break;
            }

            if (opcion != 0)
            {
                Console.WriteLine("\nPresione una tecla para volver al menu...");
                Console.ReadKey();
            }

        } while (opcion != 0);
    }

    // METODOS PARA LEER DATOS

    static int LeerEntero(string mensaje)
    {
        int valor;

        Console.Write(mensaje);

        while (!int.TryParse(Console.ReadLine(), out valor))
        {
            Console.Write("Ingrese un numero entero valido: ");
        }

        return valor;
    }

    static double LeerDouble(string mensaje)
    {
        double valor;

        Console.Write(mensaje);

        while (!double.TryParse(Console.ReadLine(), out valor))
        {
            Console.Write("Ingrese un numero valido: ");
        }

        return valor;
    }

    // ACTIVIDAD 1: CALCULO DE GANANCIAS

    static void Actividad1()
    {
        Console.WriteLine("ACTIVIDAD 1 - CALCULO DE GANANCIAS\n");

        Console.Write("Nombre del producto: ");
        string producto = Console.ReadLine();

        int cantidad = LeerEntero("Cantidad adquirida: ");
        double costo = LeerDouble("Costo unitario (Bs): ");
        double precio = LeerDouble("Precio de venta (Bs): ");

        if (cantidad <= 0 || costo <= 0 || precio < 0)
        {
            Console.WriteLine("Error: revise los datos ingresados.");
            return;
        }

        double inversion = cantidad * costo;
        double ingreso = cantidad * precio;
        double ganancia = ingreso - inversion;
        double rentabilidad = (ganancia / inversion) * 100;

        Console.WriteLine("\nRESULTADOS");
        Console.WriteLine("Producto: " + producto);
        Console.WriteLine("Inversion: Bs " + inversion.ToString("F2"));
        Console.WriteLine("Ingreso potencial: Bs " + ingreso.ToString("F2"));
        Console.WriteLine("Ganancia bruta: Bs " + ganancia.ToString("F2"));
        Console.WriteLine("Rentabilidad: " + rentabilidad.ToString("F2") + "%");
    }

    // ACTIVIDAD 2: CLASIFICACION DE PRODUCTOS

    static void Actividad2()
    {
        Console.WriteLine("ACTIVIDAD 2 - CLASIFICACION DE PRODUCTOS\n");

        Console.Write("Nombre del producto: ");
        string nombre = Console.ReadLine();

        double costo = LeerDouble("Costo del producto: ");
        double precio = LeerDouble("Precio de venta: ");

        if (costo <= 0 || precio < 0)
        {
            Console.WriteLine("Datos incorrectos.");
            return;
        }

        double rentabilidad = ((precio - costo) / costo) * 100;

        string clasificacion;

        if (rentabilidad < 0)
            clasificacion = "Perdida";
        else if (rentabilidad < 15)
            clasificacion = "Baja";
        else if (rentabilidad < 30)
            clasificacion = "Media";
        else
            clasificacion = "Alta";

        Console.WriteLine("\nProducto: " + nombre);
        Console.WriteLine("Rentabilidad: " + rentabilidad.ToString("F2") + "%");
        Console.WriteLine("Clasificacion: " + clasificacion);
    }

    // ACTIVIDAD 3: REGISTRO DIARIO DE VENTAS

    static void Actividad3()
    {
        Console.WriteLine("ACTIVIDAD 3 - REGISTRO DIARIO DE VENTAS\n");

        double total = 0;
        double mayor = 0;
        double menor = 0;
        int cantidad = 0;

        while (true)
        {
            double venta = LeerDouble("Ingrese una venta (0 para terminar): ");

            if (venta == 0)
                break;

            if (venta < 0)
            {
                Console.WriteLine("No se permiten ventas negativas.");
                continue;
            }

            if (cantidad == 0)
            {
                mayor = venta;
                menor = venta;
            }
            else
            {
                if (venta > mayor)
                    mayor = venta;

                if (venta < menor)
                    menor = venta;
            }

            total += venta;
            cantidad++;
        }

        if (cantidad == 0)
        {
            Console.WriteLine("No se registraron ventas.");
            return;
        }

        Console.WriteLine("\nRESULTADOS");
        Console.WriteLine("Cantidad de ventas: " + cantidad);
        Console.WriteLine("Total vendido: Bs " + total.ToString("F2"));
        Console.WriteLine("Promedio: Bs " + (total / cantidad).ToString("F2"));
        Console.WriteLine("Venta mayor: Bs " + mayor.ToString("F2"));
        Console.WriteLine("Venta menor: Bs " + menor.ToString("F2"));
    }

    // ACTIVIDAD 4: ANALISIS DE VENTAS SEMANALES

    static void Actividad4()
    {
        Console.WriteLine("ACTIVIDAD 4 - VENTAS SEMANALES\n");

        string[] dias =
        {
            "Lunes", "Martes", "Miercoles", "Jueves",
            "Viernes", "Sabado", "Domingo"
        };

        double[] ventas = { 150, 200, 180, 250, 320, 450, 300 };

        double total = 0;
        double mayor = ventas[0];
        double menor = ventas[0];
        int posMayor = 0;
        int posMenor = 0;

        for (int i = 0; i < ventas.Length; i++)
        {
            total += ventas[i];

            if (ventas[i] > mayor)
            {
                mayor = ventas[i];
                posMayor = i;
            }

            if (ventas[i] < menor)
            {
                menor = ventas[i];
                posMenor = i;
            }
        }

        double promedio = total / ventas.Length;

        Console.WriteLine("VENTAS POR DIA");

        for (int i = 0; i < ventas.Length; i++)
        {
            Console.WriteLine(dias[i] + ": Bs " + ventas[i]);
        }

        Console.WriteLine("\nTotal semanal: Bs " + total);
        Console.WriteLine("Promedio: Bs " + promedio.ToString("F2"));
        Console.WriteLine("Mayor venta: " + dias[posMayor] + " - Bs " + mayor);
        Console.WriteLine("Menor venta: " + dias[posMenor] + " - Bs " + menor);

        Console.WriteLine("\nDias superiores al promedio:");

        for (int i = 0; i < ventas.Length; i++)
        {
            if (ventas[i] > promedio)
                Console.WriteLine(dias[i] + ": Bs " + ventas[i]);
        }
    }

    // ACTIVIDAD 5: BUSQUEDA DE PRODUCTOS

    static void Actividad5()
    {
        Console.WriteLine("ACTIVIDAD 5 - BUSQUEDA DE PRODUCTOS\n");

        string[] codigos = { "P001", "P002", "P003", "P004", "P005" };
        string[] nombres = { "Poleras", "Pantalones", "Medias", "Chamarras", "Gorras" };
        double[] precios = { 40, 90, 10, 150, 25 };
        int[] stocks = { 20, 10, 30, 5, 15 };

        Console.Write("Ingrese el codigo del producto: ");
        string codigo = Console.ReadLine().ToUpper();

        int posicion = -1;

        for (int i = 0; i < codigos.Length; i++)
        {
            if (codigos[i] == codigo)
            {
                posicion = i;
                break;
            }
        }

        if (posicion == -1)
        {
            Console.WriteLine("Producto no encontrado.");
        }
        else
        {
            double valor = precios[posicion] * stocks[posicion];

            Console.WriteLine("\nProducto encontrado");
            Console.WriteLine("Codigo: " + codigos[posicion]);
            Console.WriteLine("Nombre: " + nombres[posicion]);
            Console.WriteLine("Precio: Bs " + precios[posicion]);
            Console.WriteLine("Stock: " + stocks[posicion]);
            Console.WriteLine("Valor potencial: Bs " + valor);
        }
    }

    // ACTIVIDAD 6: ORDENAMIENTO BURBUJA

    static void Actividad6()
    {
        Console.WriteLine("ACTIVIDAD 6 - ORDENAMIENTO DE PRODUCTOS\n");

        string[] codigos = { "P001", "P002", "P003", "P004", "P005" };
        string[] nombres = { "Poleras", "Pantalones", "Medias", "Chamarras", "Gorras" };
        double[] precios = { 40, 90, 10, 150, 25 };
        int[] stocks = { 20, 10, 30, 5, 15 };

        for (int i = 0; i < precios.Length - 1; i++)
        {
            for (int j = 0; j < precios.Length - 1 - i; j++)
            {
                if (precios[j] > precios[j + 1])
                {
                    double tempPrecio = precios[j];
                    precios[j] = precios[j + 1];
                    precios[j + 1] = tempPrecio;

                    string tempCodigo = codigos[j];
                    codigos[j] = codigos[j + 1];
                    codigos[j + 1] = tempCodigo;

                    string tempNombre = nombres[j];
                    nombres[j] = nombres[j + 1];
                    nombres[j + 1] = tempNombre;

                    int tempStock = stocks[j];
                    stocks[j] = stocks[j + 1];
                    stocks[j + 1] = tempStock;
                }
            }
        }

        Console.WriteLine("PRODUCTOS ORDENADOS POR PRECIO");

        for (int i = 0; i < precios.Length; i++)
        {
            Console.WriteLine(
                codigos[i] + " - " + nombres[i] +
                " - Bs " + precios[i] +
                " - Stock: " + stocks[i]);
        }
    }

    // ACTIVIDAD 7: MATRIZ DE VENTAS

    static void Actividad7()
    {
        Console.WriteLine("ACTIVIDAD 7 - MATRIZ DE VENTAS\n");

        string[] productos = { "Poleras", "Pantalones", "Medias", "Gorras" };
        string[] dias = { "Lun", "Mar", "Mie", "Jue", "Vie" };

        int[,] matriz =
        {
            { 5, 3, 8, 4, 6 },
            { 2, 4, 1, 3, 5 },
            { 10, 8, 12, 9, 15 },
            { 3, 2, 5, 4, 6 }
        };

        int totalGeneral = 0;
        int[] totalProductos = new int[4];
        int[] totalDias = new int[5];

        for (int f = 0; f < 4; f++)
        {
            for (int c = 0; c < 5; c++)
            {
                totalProductos[f] += matriz[f, c];
                totalDias[c] += matriz[f, c];
                totalGeneral += matriz[f, c];
            }
        }

        Console.WriteLine("TOTAL POR PRODUCTO");

        for (int f = 0; f < 4; f++)
        {
            Console.WriteLine(productos[f] + ": " + totalProductos[f] + " unidades");
        }

        Console.WriteLine("\nTOTAL POR DIA");

        for (int c = 0; c < 5; c++)
        {
            Console.WriteLine(dias[c] + ": " + totalDias[c] + " unidades");
        }

        int mayorProducto = 0;

        for (int f = 1; f < 4; f++)
        {
            if (totalProductos[f] > totalProductos[mayorProducto])
                mayorProducto = f;
        }

        int mayorDia = 0;

        for (int c = 1; c < 5; c++)
        {
            if (totalDias[c] > totalDias[mayorDia])
                mayorDia = c;
        }

        Console.WriteLine("\nProducto mas vendido: " + productos[mayorProducto]);
        Console.WriteLine("Dia de mayor venta: " + dias[mayorDia]);
        Console.WriteLine("Total general: " + totalGeneral + " unidades");
    }

    // ACTIVIDAD 8: SIMULADOR DE DESCUENTOS

    static void Actividad8()
    {
        Console.WriteLine("ACTIVIDAD 8 - SIMULADOR DE DESCUENTOS\n");

        string[] nombres = { "Poleras", "Pantalones", "Medias", "Chamarras", "Gorras" };
        double[] costos = { 25, 60, 5, 100, 15 };
        double[] precios = { 40, 90, 10, 150, 25 };
        int[] descuentos = { 5, 10, 20, 30, 40 };

        double[,] ganancias = new double[5, 5];

        for (int i = 0; i < nombres.Length; i++)
        {
            for (int j = 0; j < descuentos.Length; j++)
            {
                double precioFinal = precios[i] * (1 - descuentos[j] / 100.0);
                ganancias[i, j] = precioFinal - costos[i];
            }
        }

        Console.WriteLine("GANANCIA UNITARIA POR PRODUCTO");

        for (int i = 0; i < nombres.Length; i++)
        {
            Console.WriteLine("\n" + nombres[i]);

            for (int j = 0; j < descuentos.Length; j++)
            {
                Console.WriteLine(
                    "Descuento " + descuentos[j] + "%: Bs " +
                    ganancias[i, j].ToString("F2"));
            }

            double descuentoMaximo = ((precios[i] - costos[i]) / precios[i]) * 100;

            Console.WriteLine("Descuento maximo sin perdida: " +
                descuentoMaximo.ToString("F2") + "%");
        }

        Console.WriteLine("\nPRODUCTOS QUE GENERAN PERDIDA");

        for (int j = 0; j < descuentos.Length; j++)
        {
            Console.WriteLine("\nDescuento de " + descuentos[j] + "%:");
            bool hayPerdida = false;

            for (int i = 0; i < nombres.Length; i++)
            {
                if (ganancias[i, j] < 0)
                {
                    Console.WriteLine(nombres[i]);
                    hayPerdida = true;
                }
            }

            if (!hayPerdida)
                Console.WriteLine("Ninguno");
        }
    }

    // ACTIVIDAD 9: GESTION DE INVENTARIO

    class Producto
    {
        public string Codigo;
        public string Nombre;
        public int Stock;
        public double Costo;
        public double Precio;
    }

    static List<Producto> inventario = new List<Producto>();

    static int BuscarProducto(string codigo)
    {
        for (int i = 0; i < inventario.Count; i++)
        {
            if (inventario[i].Codigo == codigo)
                return i;
        }

        return -1;
    }

    static void Actividad9()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("ACTIVIDAD 9 - GESTION DE INVENTARIO");
            Console.WriteLine("1. Registrar producto");
            Console.WriteLine("2. Listar productos");
            Console.WriteLine("3. Buscar producto");
            Console.WriteLine("4. Modificar producto");
            Console.WriteLine("5. Eliminar producto");
            Console.WriteLine("6. Mostrar stock bajo");
            Console.WriteLine("7. Valor del inventario");
            Console.WriteLine("0. Volver al menu principal");

            opcion = LeerEntero("Seleccione una opcion: ");

            switch (opcion)
            {
                case 1: RegistrarProducto(); break;
                case 2: ListarProductos(); break;
                case 3: BuscarProductoMenu(); break;
                case 4: ModificarProducto(); break;
                case 5: EliminarProducto(); break;
                case 6: MostrarStockBajo(); break;
                case 7: ValorInventario(); break;
                case 0: break;
                default: Console.WriteLine("Opcion incorrecta."); break;
            }

            if (opcion != 0)
            {
                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            }

        } while (opcion != 0);
    }

    static void RegistrarProducto()
    {
        Console.Write("Codigo: ");
        string codigo = Console.ReadLine().ToUpper();

        if (BuscarProducto(codigo) != -1)
        {
            Console.WriteLine("Ese codigo ya existe.");
            return;
        }

        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();

        int stock = LeerEntero("Stock: ");
        double costo = LeerDouble("Costo unitario: ");
        double precio = LeerDouble("Precio de venta: ");

        if (stock < 0 || costo < 0 || precio < 0)
        {
            Console.WriteLine("No se permiten valores negativos.");
            return;
        }

        Producto nuevo = new Producto();

        nuevo.Codigo = codigo;
        nuevo.Nombre = nombre;
        nuevo.Stock = stock;
        nuevo.Costo = costo;
        nuevo.Precio = precio;

        inventario.Add(nuevo);

        Console.WriteLine("Producto registrado correctamente.");
    }

    static void ListarProductos()
    {
        if (inventario.Count == 0)
        {
            Console.WriteLine("Inventario vacio.");
            return;
        }

        foreach (Producto p in inventario)
        {
            Console.WriteLine(
                p.Codigo + " - " + p.Nombre +
                " - Stock: " + p.Stock +
                " - Costo: Bs " + p.Costo +
                " - Precio: Bs " + p.Precio);
        }
    }

    static void BuscarProductoMenu()
    {
        Console.Write("Ingrese el codigo: ");
        string codigo = Console.ReadLine().ToUpper();

        int posicion = BuscarProducto(codigo);

        if (posicion == -1)
        {
            Console.WriteLine("Producto no encontrado.");
        }
        else
        {
            Producto p = inventario[posicion];

            Console.WriteLine("Codigo: " + p.Codigo);
            Console.WriteLine("Nombre: " + p.Nombre);
            Console.WriteLine("Stock: " + p.Stock);
            Console.WriteLine("Costo: Bs " + p.Costo);
            Console.WriteLine("Precio: Bs " + p.Precio);
        }
    }

    static void ModificarProducto()
    {
        Console.Write("Codigo del producto: ");
        string codigo = Console.ReadLine().ToUpper();

        int posicion = BuscarProducto(codigo);

        if (posicion == -1)
        {
            Console.WriteLine("Producto no encontrado.");
            return;
        }

        Console.Write("Nuevo nombre: ");
        string nombre = Console.ReadLine();

        int stock = LeerEntero("Nuevo stock: ");
        double costo = LeerDouble("Nuevo costo: ");
        double precio = LeerDouble("Nuevo precio: ");

        if (stock < 0 || costo < 0 || precio < 0)
        {
            Console.WriteLine("No se permiten valores negativos.");
            return;
        }

        inventario[posicion].Nombre = nombre;
        inventario[posicion].Stock = stock;
        inventario[posicion].Costo = costo;
        inventario[posicion].Precio = precio;

        Console.WriteLine("Producto modificado correctamente.");
    }

    static void EliminarProducto()
    {
        Console.Write("Codigo del producto a eliminar: ");
        string codigo = Console.ReadLine().ToUpper();

        int posicion = BuscarProducto(codigo);

        if (posicion == -1)
        {
            Console.WriteLine("Producto no encontrado.");
        }
        else
        {
            inventario.RemoveAt(posicion);
            Console.WriteLine("Producto eliminado correctamente.");
        }
    }

    static void MostrarStockBajo()
    {
        bool encontrado = false;

        foreach (Producto p in inventario)
        {
            if (p.Stock < 5)
            {
                Console.WriteLine(p.Nombre + " - Stock: " + p.Stock);
                encontrado = true;
            }
        }

        if (!encontrado)
            Console.WriteLine("No hay productos con stock bajo.");
    }

    static void ValorInventario()
    {
        double total = 0;

        foreach (Producto p in inventario)
        {
            total += p.Stock * p.Costo;
        }

        Console.WriteLine("Valor del inventario al costo: Bs " +
            total.ToString("F2"));
    }

    // ACTIVIDAD 10: OPTIMIZACION DE PRESUPUESTO

    static void Actividad10()
    {
        Console.WriteLine("ACTIVIDAD 10 - OPTIMIZACION DE PRESUPUESTO\n");

        double presupuesto = LeerDouble("Ingrese el presupuesto en Bs: ");

        if (presupuesto < 0)
        {
            Console.WriteLine("El presupuesto no puede ser negativo.");
            return;
        }

        double costoPolera = 25;
        double precioPolera = 40;

        double costoMedia = 5;
        double precioMedia = 10;

        double mejorGanancia = -1;
        int mejorPoleras = 0;
        int mejorMedias = 0;
        double mejorInversion = 0;

        for (int poleras = 2;
             poleras * costoPolera <= presupuesto;
             poleras++)
        {
            for (int medias = 5;
                 poleras * costoPolera + medias * costoMedia <= presupuesto;
                 medias++)
            {
                double inversion =
                    poleras * costoPolera + medias * costoMedia;

                double ganancia =
                    poleras * (precioPolera - costoPolera) +
                    medias * (precioMedia - costoMedia);

                if (ganancia > mejorGanancia)
                {
                    mejorGanancia = ganancia;
                    mejorPoleras = poleras;
                    mejorMedias = medias;
                    mejorInversion = inversion;
                }
            }
        }

        if (mejorGanancia == -1)
        {
            Console.WriteLine("Presupuesto insuficiente.");
        }
        else
        {
            Console.WriteLine("\nMEJOR COMBINACION");
            Console.WriteLine("Cantidad de poleras: " + mejorPoleras);
            Console.WriteLine("Cantidad de medias: " + mejorMedias);
            Console.WriteLine("Inversion: Bs " + mejorInversion);
            Console.WriteLine("Saldo: Bs " + (presupuesto - mejorInversion));
            Console.WriteLine("Ganancia potencial: Bs " + mejorGanancia);
        }
    }
}