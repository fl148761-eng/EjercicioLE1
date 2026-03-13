using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EjercicioLE1
{
    public partial class Form1 : Form
    {
        //ESta ayuda a  crear una instacia de una Lista enlazada
        Lista lista = new Lista();
        public Form1()
        {
            InitializeComponent();
        }
        //Evento del Formulario
        private void Form1_Load(object sender, EventArgs e)
        {
            //Columnas del DataGridView para mostrar los datos
            dgvDatos.Columns.Add("Nombre", "Nombre");
            dgvDatos.Columns.Add("FechaNacimiento", "Fecha de nacimiento");
            dgvDatos.Columns.Add("Edad", "Edad");
           //Ayuda que al momneto de seleccionar un registro se seleccione toda la fila
            dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        //Metodo que ayuda a mostrar todos los registros en el DataGridView
        void MostrarDatos()
        {
            dgvDatos.Rows.Clear(); //Limpia las filas en el DataGridView

            Nodo actual = lista.primero; //Nodo principal que apunta al primer nodo de la lista
            //Recorre la lista donde existen los nodos
            while (actual != null)
            {
                //Agrega una nuevo registro (fila) al DataGridView con los datos del nodo actual
                dgvDatos.Rows.Add(actual.Nombre, actual.FechaNacimiento, actual.Edad);
                //Avanza al siguiente nodo
                actual = actual.Siguiente;
            }
        }
        //Evento Clcik del boton Insertar al Inicio
        private void btnInsertarI_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text; //Obtiene el nombre de su respectivo TextBox
            string fecha = dtpFechaNacimiento.Value.ToShortDateString(); //Obtiene la fecha en su respectivo DateTimePicker
            string edad = txtEdad.Text; //Obtiene la edad de su respectivo TextBox

            lista.InsertarInicio(nombre, fecha, edad); //Iserta el nuevo registro al inicio del listado
            MostrarDatos(); //Muestra los datos 
        }
        //Evento Click del boton Insertar al final 
        private void btnInsertarF_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text; //Obtiene el nombre de su respectivo TextBox
            string fecha = dtpFechaNacimiento.Value.ToShortDateString(); //Obtiene la fecha en su respectivo DateTimePicker
            string edad = txtEdad.Text; //Obtiene la edad de su respectivo TextBox

            lista.InsertarFinal(nombre, fecha, edad); //Iserta el nuevo registro al final del listado
            MostrarDatos(); //Muetsra los datos en el DataGridView

        }
        //Evento Clcik del boton Insertar en Medio
        private void btnInsertarM_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text; //Obtiene el nombre de su respectivo TextBox
            string fecha = dtpFechaNacimiento.Value.ToShortDateString(); //Obtiene la fecha en su respectivo DateTimePicker
            string edad = txtEdad.Text; //Obtiene la edad de su respectivo TextBox

            lista.InsertarMedio(nombre, fecha, edad); //Iserta el nuevo registro en el medio del listado
            MostrarDatos(); //Muetsra los datos en el DataGridView
        }
        //Evento Click del Boton de BUscar 
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Nodo actual = lista.primero; //Nodo auxiliar que rrecorre la lista
            int index = 0; //Variable para llevar la posicion ene le listado
            bool encontrado = false; //Variable que ayuda a evr si se encontro el dato

            dgvDatos.ClearSelection(); //Deselecciona todo primero

            while (actual != null) //Recorre toda la lista si hay un nodo 
            {
                //Compara el nombre del nodo con el texto ingresado en el cuadro de búsqueda
                if (actual.Nombre.ToLower() == txtBuscar.Text.ToLower())
                {
                    //Selecciona la fila correspondiente en el DataGridView
                    dgvDatos.Rows[index].Selected = true; 
                    //Muetsra un mesaje con la informacipn  
                    MessageBox.Show(
                        "Registro encontrado:\n\n" +
                        "Nombre: " + actual.Nombre + "\n" +
                        "Fecha de nacimiento: " + actual.FechaNacimiento + "\n" +
                        "Edad: " + actual.Edad
                    );
                    encontrado = true; //Cambia la variable para indicar q el registro fue allado 
                    break; //Sale del ciclo
                }

                actual = actual.Siguiente; //Avanza al siguiente nodo
                index++; //Aumenta el indice para concidir con la lista del DataGridview
            }
            //Muetsra este mensaje al no encontrar el registro
            if (!encontrado)
            {
                MessageBox.Show("No se encontró el registro");
            }
        }
        //Evento Click del Boton de eliminar 
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            //Verifica si el usuario seleccionó alguna fila
            if (dgvDatos.SelectedRows.Count == 0)
            {
                //Mensaje q se ejecuta al no seleccionar una fila 
                MessageBox.Show("Seleccione un registro para eliminar");
                return;
            }

            int index = dgvDatos.SelectedRows[0].Index; //Obtiene el indice de la fila seleccinada 

            //Recorrer la lista hasta el índice
            Nodo actual = lista.primero; //Nodo auxiliar q recorre la lista
            Nodo anterior = null; //Nodo q aguarada el nodo anterior
            //Recorre la lista hasta llegar al índice seleccionado
            for (int i = 0; i < index; i++)
            {
                anterior = actual;
                actual = actual.Siguiente;
            }
            //Verifica si el nodo existe
            if (actual != null)
            {
                //Si el nodo a eliminar es el primero
                if (anterior == null)
                    lista.primero = actual.Siguiente; //Elimina el primero
                else
                    //Si el nodo a eliminar es el de e medio o el del final 
                    anterior.Siguiente = actual.Siguiente; //elimina el nodo seleccionado
            }
            //Actualiza el registro de los datos 
            MostrarDatos();
        }
    }
}
