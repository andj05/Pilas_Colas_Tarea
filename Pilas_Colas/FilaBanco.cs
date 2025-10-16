using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pilas_Colas
{
    public class FilaBanco
    {
        private Queue<string> fila;
        private int numeroTicket;

        public FilaBanco()
        {
            fila = new Queue<string>();
            numeroTicket = 1;
        }

        public void AgregarCliente(string nombre)
        {
            string ticket = $"Ticket-{numeroTicket:D3}: {nombre}";
            fila.Enqueue(ticket);
            Console.WriteLine($"✅ {nombre} ha recibido el {ticket}");
            numeroTicket++;
        }

        public void AtenderCliente()
        {
            if (fila.Count == 0)
            {
                Console.WriteLine("⚠️ No hay clientes en espera.");
                return;
            }

            string clienteAtendido = fila.Dequeue();
            Console.WriteLine($"🏦 Atendiendo: {clienteAtendido}");
        }

        public void MostrarFila()
        {
            if (fila.Count == 0)
            {
                Console.WriteLine("⚠️ No hay clientes en la fila.");
                return;
            }

            Console.WriteLine($"\n👥 Clientes en espera ({fila.Count}):");
            foreach (string cliente in fila)
            {
                Console.WriteLine($"  → {cliente}");
            }
        }
    }
}
