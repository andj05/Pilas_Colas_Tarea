using Pilas_Colas;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        GestorPila gestorPila = new GestorPila();
        GestorCola gestorCola = new GestorCola();
        InversorCadenas inversor = new InversorCadenas();
        FilaBanco banco = new FilaBanco();

        bool salir = false;

        while (!salir)
        {
            MostrarMenuPrincipal();
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    MenuPila(gestorPila);
                    break;
                case "2":
                    MenuCola(gestorCola);
                    break;
                case "3":
                    MenuInvertirCadena(inversor);
                    break;
                case "4":
                    MenuFilaBanco(banco);
                    break;
                case "5":
                    salir = true;
                    Console.WriteLine("\n👋 ¡Gracias por usar el programa!");
                    break;
                default:
                    Console.WriteLine("❌ Opción inválida. Intente de nuevo.");
                    break;
            }
        }
    }

    static void MostrarMenuPrincipal()
    {
        Console.WriteLine("\n╔════════════════════════════════════════╗");
        Console.WriteLine("║   SISTEMA DE PILAS Y COLAS EN C#      ║");
        Console.WriteLine("╠════════════════════════════════════════╣");
        Console.WriteLine("║ 1. Trabajar con Pila (Stack)          ║");
        Console.WriteLine("║ 2. Trabajar con Cola (Queue)          ║");
        Console.WriteLine("║ 3. Invertir Cadena (Extra - Pila)     ║");
        Console.WriteLine("║ 4. Simular Fila de Banco (Extra)      ║");
        Console.WriteLine("║ 5. Salir                              ║");
        Console.WriteLine("╚════════════════════════════════════════╝");
        Console.Write("Seleccione una opción: ");
    }

    static void MenuPila(GestorPila gestor)
    {
        bool volver = false;
        while (!volver)
        {
            Console.WriteLine("\n--- MENÚ PILA ---");
            Console.WriteLine("1. Agregar elemento (Push)");
            Console.WriteLine("2. Ver elemento del tope (Peek)");
            Console.WriteLine("3. Eliminar elemento (Pop)");
            Console.WriteLine("4. Mostrar todos los elementos");
            Console.WriteLine("5. Volver al menú principal");
            Console.Write("Opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.Write("Ingrese un número entero: ");
                    if (int.TryParse(Console.ReadLine(), out int valor))
                    {
                        gestor.AgregarElemento(valor);
                    }
                    else
                    {
                        Console.WriteLine("❌ Valor inválido.");
                    }
                    break;
                case "2":
                    gestor.MostrarTope();
                    break;
                case "3":
                    gestor.EliminarElemento();
                    break;
                case "4":
                    gestor.MostrarTodosLosElementos();
                    Console.WriteLine($"Total de elementos: {gestor.ObtenerCantidad()}");
                    break;
                case "5":
                    volver = true;
                    break;
                default:
                    Console.WriteLine("❌ Opción inválida.");
                    break;
            }
        }
    }

    static void MenuCola(GestorCola gestor)
    {
        bool volver = false;
        while (!volver)
        {
            Console.WriteLine("\n--- MENÚ COLA ---");
            Console.WriteLine("1. Agregar elemento (Enqueue)");
            Console.WriteLine("2. Ver primer elemento (Peek)");
            Console.WriteLine("3. Atender/Eliminar elemento (Dequeue)");
            Console.WriteLine("4. Mostrar todos los elementos");
            Console.WriteLine("5. Volver al menú principal");
            Console.Write("Opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.Write("Ingrese un nombre/texto: ");
                    string texto = Console.ReadLine();
                    gestor.AgregarElemento(texto);
                    break;
                case "2":
                    gestor.MostrarPrimero();
                    break;
                case "3":
                    gestor.EliminarElemento();
                    break;
                case "4":
                    gestor.MostrarTodosLosElementos();
                    Console.WriteLine($"Total de elementos: {gestor.ObtenerCantidad()}");
                    break;
                case "5":
                    volver = true;
                    break;
                default:
                    Console.WriteLine("❌ Opción inválida.");
                    break;
            }
        }
    }

    static void MenuInvertirCadena(InversorCadenas inversor)
    {
        Console.WriteLine("\n--- INVERTIR CADENA CON PILA ---");
        Console.Write("Ingrese una cadena de texto: ");
        string texto = Console.ReadLine();

        string invertida = inversor.InvertirCadena(texto);
        Console.WriteLine($"\n📝 Texto original: {texto}");
        Console.WriteLine($"🔄 Texto invertido: {invertida}");

        Console.WriteLine("\nPresione cualquier tecla para continuar...");
        Console.ReadKey();
    }

    static void MenuFilaBanco(FilaBanco banco)
    {
        bool volver = false;
        while (!volver)
        {
            Console.WriteLine("\n--- SIMULACIÓN FILA DE BANCO ---");
            Console.WriteLine("1. Agregar cliente a la fila");
            Console.WriteLine("2. Atender siguiente cliente");
            Console.WriteLine("3. Ver fila de espera");
            Console.WriteLine("4. Volver al menú principal");
            Console.Write("Opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.Write("Nombre del cliente: ");
                    string nombre = Console.ReadLine();
                    banco.AgregarCliente(nombre);
                    break;
                case "2":
                    banco.AtenderCliente();
                    break;
                case "3":
                    banco.MostrarFila();
                    break;
                case "4":
                    volver = true;
                    break;
                default:
                    Console.WriteLine("❌ Opción inválida.");
                    break;
            }
        }
    }
}
