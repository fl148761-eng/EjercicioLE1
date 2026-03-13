using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioLE1
{
    internal class Nodo
    {
        public string Nombre; //Variable publica que almacena el nombre de la persona
        public string FechaNacimiento; //Variable publica que almacena la fecha de nacimiento de la persona
        public string Edad; //Variable publica que almacena la edad de la persona

        public Nodo Siguiente; //Referencia al siguiente nodo de la lista enlazada

        //Constructor de la clase Nodo

        public Nodo(string nombre, string fechaNacimiento, string edad)
        {
            Nombre = nombre; //Asigna el valor recibido al atributo Nombre
            FechaNacimiento = fechaNacimiento; //Asigna el valor recibido al atributo FechaNacimineto
            Edad = edad; //Asigna el valor recibido al atributo Edad
            Siguiente = null; //Inicializa la referencia al siguiente nodo como null
        }
    }
}
