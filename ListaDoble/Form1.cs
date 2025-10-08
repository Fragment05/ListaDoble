using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ListaDoble
{
    public partial class Form1 : Form
    {
        Lista lista = new Lista();
        Nodo actual;

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

            private void btnAgregarInicio_Click(object sender, EventArgs e)
            {
                if (txtValor.Text != "")
                {
                    lista.InsertarInicio(int.Parse(txtValor.Text));
                    txtValor.Clear();
                    MostrarLista();
                }
            }

            private void btnAgregarFinal_Click(object sender, EventArgs e)
            {
                if (txtValor.Text != "")
                {
                    lista.InsertarFinal(int.Parse(txtValor.Text));
                    txtValor.Clear();
                    MostrarLista();
                }
            }

            private void btnAvanzar_Click(object sender, EventArgs e)
            {
            if (actual != null && actual.siguiente != null)
            {
                actual = actual.siguiente;
                SeleccionarNodoActual();
            }
            else
            {
                MessageBox.Show("Ya estás en el último nodo.");
            }
        }
            

            private void btnRetroceder_Click(object sender, EventArgs e)
            {
            if (actual != null && actual.anterior != null)
            {
                actual = actual.anterior;
                SeleccionarNodoActual();
            }
            else
            {
                MessageBox.Show("Ya estás en el primer nodo.");
            }
        }

            private void MostrarLista()
            {
                lstArreglo.Items.Clear();
                Nodo aux = lista.primero;
                while (aux != null)
                {
                    lstArreglo.Items.Add(aux.dato);
                    aux = aux.siguiente;
                }
                actual = lista.primero; // Reinicia el recorrido
            SeleccionarNodoActual();
        }

        private void SeleccionarNodoActual()//el ítem seleccionado cambia mostrando el nodo actual.
        {
            int index = 0;
            Nodo temp = lista.primero;

            while (temp != null)
            {
                if (temp == actual)
                {
                    lstArreglo.SelectedIndex = index; //  resalta el nodo actual
                    break;
                }
                temp = temp.siguiente;
                index++;
            }
        }

        private void txtValor_TextChanged(object sender, EventArgs e)
        {

        }
    }
    }
