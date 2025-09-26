using System;
using Listas;

ListaEnlazada<Tienda> tiendas = new ListaEnlazada<Tienda>();

bool salir = false;

while (!salir)
{
    Console.WriteLine("\n===== MENU PRINCIPAL =====");
    Console.WriteLine("1. Agregar tienda");
    Console.WriteLine("2. Listar tiendas");
    Console.WriteLine("3. Borrar tienda");
    Console.WriteLine("4. Gestionar productos de una tienda");
    Console.WriteLine("5. Volver");
    Console.WriteLine("6. Salir");
    Console.Write("Seleccione una opcion: ");
    string opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            Console.Write("Ingrese el nombre de la tienda: ");
            string nombreTienda = Console.ReadLine();
            Console.Write("Ingrese el NIT de la tienda: ");
            string nitTienda = Console.ReadLine();
            Console.Write("Ingrese la direccion de la tienda: ");
            string direccionTienda = Console.ReadLine();
            Console.Write("Ingrese el telefono de la tienda: ");
            string telefonoTienda = Console.ReadLine();
            Tienda nuevaTienda = new Tienda(nombreTienda, nitTienda, direccionTienda, telefonoTienda);
            tiendas.Agregar(nuevaTienda);
            Console.WriteLine("Tienda agregada correctamente.");
            break;

        case "2":
            Console.WriteLine("\n--- Lista de tiendas ---");
            Nodo<Tienda> actualTienda = tiendas.Cabeza;
            if (actualTienda == null)
            {
                Console.WriteLine("No hay tiendas.");
            }
            else
            {
                int idx = 1;
                while (actualTienda != null)
                {
                    Console.WriteLine($"{idx}. {actualTienda.Valor.Nombre}");
                    actualTienda = actualTienda.Siguiente;
                    idx++;
                }
            }

            break;

        case "3":
            Console.Write("Ingrese el nombre de la tienda a borrar: ");
            string tiendaBorrar = Console.ReadLine();
            int indexTienda = BuscarIndexTienda(tiendas, tiendaBorrar);
            if (indexTienda == -1)
            {
                Console.WriteLine("La tienda no existe.");
            }
            else
            {
                
                int posToDelete = (indexTienda == 0) ? 0 : indexTienda + 1;
                tiendas.EliminarPosicion(posToDelete);
                Console.WriteLine("Tienda borrada (si existia).");
            }
            break;

        case "4":
            Console.Write("Ingrese el nombre de la tienda a gestionar: ");
            string tiendaGestion = Console.ReadLine();
            int indexTiendaGestion = BuscarIndexTienda(tiendas, tiendaGestion);
            if (indexTiendaGestion == -1)
            {
                Console.WriteLine("La tienda no existe.");
            }
            else
            {
                Nodo<Tienda> nodoTienda = tiendas.Cabeza;
                for (int i = 0; i < indexTiendaGestion; i++)
                    nodoTienda = nodoTienda.Siguiente;

                GestionarProductos(nodoTienda.Valor);
            }
            break;

        case "5":
            break;
        case "6":
            salir = true;
            break;

        default:
            Console.WriteLine("Opcion no valida.");
            break;
    }
}

static int BuscarIndexTienda(ListaEnlazada<Tienda> lista, string nombre)
{
    Nodo<Tienda> actual = lista.Cabeza;
    int index = 0;
    while (actual != null)
    {
        if (actual.Valor.Nombre == nombre) return index;
        actual = actual.Siguiente;  
        index++;
    }
    return -1;
}

static int BuscarIndexProducto(ListaEnlazada<Producto> lista, string nombre)
{
    Nodo<Producto> actual = lista.Cabeza;
    int index = 0;
    while (actual != null)
    {
        if (actual.Valor.Nombre == nombre) return index;
        actual = actual.Siguiente;
        index++;
    }
    return -1;
}

static void GestionarProductos(Tienda tienda)
{
    bool regresar = false;
    while (!regresar)
    {
        Console.WriteLine($"\n--- Gestion de productos para {tienda.Nombre} ---");
        Console.WriteLine("1. Agregar producto");
        Console.WriteLine("2. Listar productos");
        Console.WriteLine("3. Borrar producto");
        Console.WriteLine("4. Regresar al menu principal");
        Console.Write("Seleccione una opcion: ");
        string opcion = Console.ReadLine();

        switch (opcion)
        {
            case "1":
                Console.Write("Ingrese el nombre del producto: ");
                string nombreProducto = Console.ReadLine();
                Console.Write("Ingrese el ID del producto: ");
                string idProducto = Console.ReadLine();
                Console.Write("Ingrese el precio del producto: ");
                decimal precioProducto = decimal.Parse(Console.ReadLine());
                Producto nuevoProducto = new Producto(nombreProducto, idProducto, precioProducto);
                tienda.Productos.Agregar(nuevoProducto);
                Console.WriteLine("Producto agregado.");
                break;

            case "2":
                Console.WriteLine("\n--- Lista de productos ---");
                Nodo<Producto> actualP = tienda.Productos.Cabeza;
                int idxP = 0;
                while (actualP != null)
                {
                    Console.WriteLine($"{idxP}. {actualP.Valor.Nombre}");
                    actualP = actualP.Siguiente;
                    idxP++;
                }
                break;

            case "3":
                Console.Write("Ingrese el nombre del producto a borrar: ");
                string productoBorrar = Console.ReadLine();
                int indexProd = BuscarIndexProducto(tienda.Productos, productoBorrar);
                if (indexProd == -1)
                {
                    Console.WriteLine("Producto no encontrado.");
                }
                else
                {
                    int posToDeleteProd = (indexProd == 0) ? 0 : indexProd + 1;
                    tienda.Productos.EliminarPosicion(posToDeleteProd);
                    Console.WriteLine("Producto borrado (si existia).");
                }
                break;

            case "4":
                regresar = true;
                break;

            default:
                Console.WriteLine("Opcion no valida.");
                break;
        }
    }
}


