using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaDoble
{
    public class Lista
    {
        
        
            public Nodo primero;
            public Nodo ultimo;

            public void InsertarInicio(int dato)
            {
                Nodo nuevo = new Nodo(dato);
                if (primero == null)
                    primero = ultimo = nuevo;
                else
                {
                    nuevo.siguiente = primero;
                    primero.anterior = nuevo;
                    primero = nuevo;
                }
            }

            public void InsertarFinal(int dato)
            {
                Nodo nuevo = new Nodo(dato);
                if (ultimo == null)
                    primero = ultimo = nuevo;
                else
                {
                    ultimo.siguiente = nuevo;
                    nuevo.anterior = ultimo;
                    ultimo = nuevo;
                }
            }
        }
    }


