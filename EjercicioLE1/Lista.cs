using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioLE1
{
    internal class Lista
    {
        //Nodo que representa el primer elemento de la lista
        public Nodo primero;
        //Constructor de la clase Lista
        public Lista()
        {
            primero = null; //Inicaliza las listas vacias
        }

        //Metodo para insertar un registro al inico
        public void InsertarInicio(string nombre, string fechaNacimiento, string edad)
        {
            //nuevo nodo con los datos recibidos
            Nodo nuevo = new Nodo(nombre, fechaNacimiento, edad);
            //nuevo nodo apunta al nodo que actualmente es el primero
            nuevo.Siguiente = primero;
            //Nuevo nodo pasa a ser el primer nodo de la lista
            primero = nuevo;
        }

        //Metodo para insertar un registro al final 
        public void InsertarFinal(string nombre, string fechaNacimiento, string edad)
        {
            Nodo nuevo = new Nodo(nombre, fechaNacimiento, edad); //Nuevo nodo con los datos
            //Si la lista esta vacía 
            if (primero == null)
            {
                primero = nuevo; //El nuevo nodo se convierte en el primero
                return; //Finaliza el metodo 
            }

            Nodo actual = primero; //Nodo auxiliar para recorrer la lista
            //Recorre la lista hasta llegar al último nodo
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }

            actual.Siguiente = nuevo; //El último nodo apunta al nuevo nodo
        }

        //Metodo para insertar un registro al medio
        public void InsertarMedio(string nombre, string fechaNacimiento, string edad)
        {
            Nodo nuevo = new Nodo(nombre, fechaNacimiento, edad); //Se crea el nuevo nodo
            //Si la lista esta vacia 
            if (primero == null)
            {
                primero = nuevo; //El nuevo nodo se convierto en el primero
                return;
            }

            //Nodo auxiliar para recorrer la lista
            Nodo actual = primero;
            int contador = 0; //Contador para saber cuántos nodos tiene la lista
            //Recorre la lista contando los nodos
            while (actual != null) 
            {
                contador++;
                actual = actual.Siguiente;
            }

            int medio = contador / 2; //Ayuda a calcluar a posición media en la lista 

            actual = primero; //Reinicia el recorrido desde el inicio
            Nodo anterior = null; //Nodo que guardará el nodo anterior
            //Recorre la lista hasta llegar a la posición media
            for (int i = 0; i < medio; i++)
            {
                anterior = actual;
                actual = actual.Siguiente;
            }

            anterior.Siguiente = nuevo; //El nodo anterior apunta al nuevo nodo
            nuevo.Siguiente = actual; //El nuevo nodo apunta al nodo que estaba en esa posición
        }
    }
}
