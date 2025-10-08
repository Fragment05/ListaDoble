using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaDoble
{

    public class Nodo
    {
        public int dato;
        public Nodo siguiente;
        public Nodo anterior;

        public Nodo(int d)
        {
            dato = d;
            siguiente = null;
            anterior = null;
        }
    }


}
