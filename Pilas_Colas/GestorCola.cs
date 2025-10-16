using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pilas_Colas
{
    public class GestorCola
    {
        private Queue<string> cola;

        public GestorCola()
        {
            cola = new Queue<string>();
        }

        public void AgregarElemento(string valor)
        {
            cola.Enqueue(valor);
            Console.WriteLine($"✅ '{valor}' agregado a la cola.");
        }

        public void MostrarPrimero()
        {
            try
            {
                if (cola.Count == 0)
                {
                    Console.WriteLine("⚠️ La cola está vacía.");
                    return;
                }
                string primero = cola.Peek();
                Console.WriteLine($"👤 El primer elemento en la cola es: '{primero}'");
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("❌ Error: No se puede ver el primero de una cola vacía.");
            }
        }

        public void EliminarElemento()
        {
            try
            {
                if (cola.Count == 0)
                {
                    Console.WriteLine("⚠️ La cola está vacía. No hay elementos para atender.");
                    return;
                }
                string atendido = cola.Dequeue();
                Console.WriteLine($"✅ '{atendido}' ha sido atendido y eliminado de la cola.");
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("❌ Error: No se puede eliminar de una cola vacía.");
            }
        }

        public void MostrarTodosLosElementos()
        {
            if (cola.Count == 0)
            {
                Console.WriteLine("⚠️ La cola está vacía.");
                return;
            }

            Console.WriteLine("\n👥 Elementos en la cola (del primero al último):");
            int posicion = 1;
            foreach (string elemento in cola)
            {
                Console.WriteLine($"  {posicion}. {elemento}");
                posicion++;
            }
        }

        public int ObtenerCantidad()
        {
            return cola.Count;
        }
    }
}
