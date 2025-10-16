
namespace Pilas_Colas
{
    public class GestorPila
    {
        private Stack<int> pila;

        public GestorPila()
        {
            pila = new Stack<int>();
        }

        public void AgregarElemento(int valor)
        {
            pila.Push(valor);
            Console.WriteLine($"✅ Elemento {valor} agregado a la pila.");
        }

        public void MostrarTope()
        {
            try
            {
                if (pila.Count == 0)
                {
                    Console.WriteLine("⚠️ La pila está vacía.");
                    return;
                }
                int tope = pila.Peek();
                Console.WriteLine($"🔝 El elemento en el tope es: {tope}");
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("❌ Error: No se puede ver el tope de una pila vacía.");
            }
        }

        public void EliminarElemento()
        {
            try
            {
                if (pila.Count == 0)
                {
                    Console.WriteLine("⚠️ La pila está vacía. No hay elementos para eliminar.");
                    return;
                }
                int eliminado = pila.Pop();
                Console.WriteLine($"🗑️ Elemento {eliminado} eliminado de la pila.");
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("❌ Error: No se puede eliminar de una pila vacía.");
            }
        }

        public void MostrarTodosLosElementos()
        {
            if (pila.Count == 0)
            {
                Console.WriteLine("⚠️ La pila está vacía.");
                return;
            }

            Console.WriteLine("\n📚 Elementos en la pila (del tope al fondo):");
            foreach (int elemento in pila)
            {
                Console.WriteLine($"  → {elemento}");
            }
        }

        public int ObtenerCantidad()
        {
            return pila.Count;
        }
    }
}
