using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P3U3242310348ED3A
{

    internal class ListaEnlazada
    {
        public Nodo inicio;
        public ListaEnlazada()
        {
            inicio = null;
        }

        #region InsertarInicio

        // Insertar al inicio
        public void InsertarInicio(int cedula, string nombre, DateTime fecha, double sueldo)
        {
            Nodo nuevo = new Nodo();
            nuevo.NumDeCedula = cedula;
            nuevo.NombreEmpleado = nombre;
            nuevo.FechaIngreso = fecha;
            nuevo.SueldoDiario = sueldo;
            nuevo.siguiente = null;

            if (inicio == null)
            {
                inicio = nuevo;
            }
            else
            {
                nuevo.siguiente = inicio;
                inicio = nuevo;
            }

            MessageBox.Show(" Nuevo empleado agregado al inicio del turno a atender a taquilla:\n\n" + "ID del trabajador: " + cedula + "\n" +  "Nombre: " + nombre + "\n" + "Fecha de ingreso: " + fecha.ToShortDateString() + "\n" + "Sueldo diario: $" + sueldo,"Cine - Registro de empleados");
        }
        #endregion

        #region InsertarFinal
        // Insertar al final
        public void InsertarFinal(int cedula, string nombre, DateTime fecha, double sueldo)
        {
            Nodo nuevo = new Nodo();
            nuevo.NumDeCedula = cedula;
            nuevo.NombreEmpleado = nombre;
            nuevo.FechaIngreso = fecha;
            nuevo.SueldoDiario = sueldo;
            nuevo.siguiente = null;

            if (inicio == null)
            {
                inicio = nuevo;
            }
            else
            {
                Nodo aux = inicio;
                while (aux.siguiente != null)
                {
                    aux = aux.siguiente;
                }
                aux.siguiente = nuevo;
            }
         
            MessageBox.Show(" Nuevo empleado agregado al final del turno:\n\n" + "ID del trabajador: " + cedula + "\n" +  "Nombre: " + nombre + "\n" + "Fecha de ingreso: " + fecha.ToShortDateString() + "\n" + "Cine - Registro de empleados");
        }
        #endregion

        #region EliminarInicio
        // Eliminar al inicio
        public void EliminarInicio()
        {
            if (inicio == null)
            {
                MessageBox.Show("No hay empleados en turno para eliminar.", "Cine - Aviso");
            }
            else
            {
                MessageBox.Show( "Empleado que termina su turno (inicio):\n\n" + "ID: " + inicio.NumDeCedula + "\n" + "Nombre: " + inicio.NombreEmpleado, "Cine - Fin de turno");
                inicio = inicio.siguiente;
            }
        }
        #endregion

        #region EliminarFinal
        // Eliminar al final
        public void EliminarFinal()
        {
            if (inicio == null)
            {
                MessageBox.Show("No hay empleados en turno para eliminar.", "Cine - Aviso");
            }
            else if (inicio.siguiente == null)
            {
                MessageBox.Show(" Empleado que termina su turno (final):\n\n" +  "ID: " + inicio.NumDeCedula + "\n" +   "Nombre: " + inicio.NombreEmpleado, "Cine - Fin de turno");
                inicio = null;
            }
            else
            {
                Nodo anterior = inicio;
                Nodo aux = inicio.siguiente;

                while (aux.siguiente != null)
                {
                    anterior = aux;
                    aux = aux.siguiente;
                }

                MessageBox.Show(" Empleado que termina su turno (final):\n\n" +
                                "ID: " + aux.NumDeCedula + "\n" + "Nombre: " + aux.NombreEmpleado, "Cine - Fin de turno");
                anterior.siguiente = null;
            }
        }
        #endregion

        #region ObtenerLista
        // Obtener lista para mostrar
        public List<Nodo> ObtenerLista()
        {
            List<Nodo> lista = new List<Nodo>();
            Nodo aux = inicio;
            while (aux != null)
            {
                lista.Add(aux);
                aux = aux.siguiente;
            }
            return lista;
        }
        #endregion
    }

}




