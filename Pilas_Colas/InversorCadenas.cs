using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pilas_Colas
{
    public class InversorCadenas
    {
        public string InvertirCadena(string texto)
        {
            Stack<char> pila = new Stack<char>();

            foreach (char c in texto)
            {
                pila.Push(c);
            }

            string invertida = "";
            while (pila.Count > 0)
            {
                invertida += pila.Pop();
            }

            return invertida;
        }
    }
}
