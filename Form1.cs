using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace P3U3242310348ED3A
{
    public partial class Form1 : Form
    {
        ListaEnlazada lista = new ListaEnlazada();
        public Form1()
        {
            InitializeComponent();
            dgvDatosS.ColumnCount = 4;
            dgvDatosS.Columns[0].Name = "Cedula";
            dgvDatosS.Columns[1].Name = "Nombre";
            dgvDatosS.Columns[2].Name = "Fecha";
            dgvDatosS.Columns[3].Name = "Sueldo";

            // Ajustar el tamaño de las columnas automaticamente
        }
        #region AgregarDatosInicio

        // Agregar al inicio de la lista enlazada
        private void btnAggInicio_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCedula.Text) ||
                    string.IsNullOrWhiteSpace(txtNombre.Text) ||
                    string.IsNullOrWhiteSpace(txtSueldo.Text))
                {
                    throw new Exception("Todos los campos deben estar llenos.");
                }

                int cedula;   //Declararlo  aqui para luego usarlo

                try
                {
                    cedula = int.Parse(txtCedula.Text);
                }
                catch (Exception ex)
                {
                    throw new Exception("La cédula debe ser un número entero.");
                }

                string nombre = txtNombre.Text;
                foreach (char c in nombre)
                {
                    if (c >= '0' && c <= '9') // si hay un numerpo en el nombre
                    {
                        throw new Exception("El nombre no puede contener números.");
                    }
                }

                DateTime fecha = dtpFecha.Value;
                double sueldo = double.Parse(txtSueldo.Text);

                if (cedula < 0 || sueldo < 0)
                {
                    throw new Exception("No se permiten valores negativos en cédula o sueldo.");
                }

                Nodo aux = lista.inicio;
                while (aux != null)
                {
                    if (aux.NumDeCedula == cedula)
                    {
                        throw new Exception("Ya existe un empleado con esa cédula.");
                    }
                    aux = aux.siguiente;
                }

                lista.InsertarInicio(cedula, nombre, fecha, sueldo);
                MessageBox.Show($"{nombre}\nTotal empleados: {lista.ObtenerLista().Count}",  "Cinepolis Programa de Empleados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mostrarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Cinepolis - Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
  
            }
        }
        #endregion

        #region AgregarDatosFinal

        // Agregar al final de la lista enlazada
        private void btnAggFinal_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCedula.Text) ||
                    string.IsNullOrWhiteSpace(txtNombre.Text) ||
                    string.IsNullOrWhiteSpace(txtSueldo.Text))
                {
                    throw new Exception("Todos los campos deben estar llenos.");
                }

                int cedula = int.Parse(txtCedula.Text);
                string nombre = txtNombre.Text;
                DateTime fecha = dtpFecha.Value;
                double sueldo = double.Parse(txtSueldo.Text);

                if (cedula < 0 || sueldo < 0)
                {
                    throw new Exception("No se permiten valores negativos en cédula o sueldo.");
                }

                Nodo aux = lista.inicio;
                while (aux != null)
                {
                    if (aux.NumDeCedula == cedula)
                    {
                        throw new Exception("Ya existe un empleado con esa cédula.");
                    }
                    aux = aux.siguiente;
                }

                lista.InsertarFinal(cedula, nombre, fecha, sueldo);
                MessageBox.Show($"Empleado ingresado:\nCédula: {cedula}\nNombre: {nombre}\nTotal empleados: {lista.ObtenerLista().Count}");
                mostrarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Cinepolis - Error",  MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region EliminarInicio

        // Eliminar al inicio de la lista enlazada
        private void btnElimInicio_Click(object sender, EventArgs e)
        {
            lista.EliminarInicio();
            mostrarDatos();
        }
        #endregion

        #region EliminarFinal

        // Eliminar al final de la lista enlazada
        private void btnElimFinal_Click(object sender, EventArgs e)
        {
            lista.EliminarFinal();
            mostrarDatos();
        }
        #endregion

        #region MostrarDatos

        // Mostrar datos en el DataGridView
        private void mostrarDatos()
        {
            dgvDatosS.Rows.Clear();
            foreach (Nodo n in lista.ObtenerLista())
            {
                dgvDatosS.Rows.Add(n.NumDeCedula, n.NombreEmpleado, n.FechaIngreso, "$" + n.SueldoDiario.ToString("F2"));
            }
        }
        #endregion

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvDatosS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
