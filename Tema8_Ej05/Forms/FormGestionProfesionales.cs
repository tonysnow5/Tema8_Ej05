using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tema8_Ej05
{
    public partial class FormGestionProfesionales : Form
    {
        ListaProfesionales listaProfesionales;

        public FormGestionProfesionales(ListaProfesionales listaProfesionales)
        {
            InitializeComponent();

            this.listaProfesionales = listaProfesionales;
        }

        private void DatosProfesionales(out string dni, out string nombre, out string email, out string telefono)
        {
            dni = FuncionesInterfaz.LeerTexto("DNI: ");
            nombre = FuncionesInterfaz.LeerTexto("Nombre: ");
            email = FuncionesInterfaz.LeerTexto("Email: ");
            telefono = FuncionesInterfaz.LeerTexto("Teléfono: ");
        }       

        private void ActualizarProfesionales()
        {
            lstBoxProfesionales.Items.Clear();

            foreach(Profesional p in listaProfesionales.ObtenerLista())
            {
                lstBoxProfesionales.Items.Add(p);
            }
        }

        private bool ListarPorTipoProfesional(string tipoProfesional)
        {
            lstBoxProfesionales.Items.Clear();

            bool encontrado = false;

            foreach(Profesional p in listaProfesionales.ObtenerLista())
            {
                if(p is Disenyador disenyador && (tipoProfesional == "Diseñador" || tipoProfesional =="diseñador"))
                {
                    lstBoxProfesionales.Items.Add(p);
                    encontrado = true;
                }

                else if(p is Desarrollador desarrollador && (tipoProfesional == "Desarrollador" || tipoProfesional == "desarrollador"))
                {
                    lstBoxProfesionales.Items.Add(p);
                    encontrado = true;
                }

                else if(p is Redactor redactor && (tipoProfesional == "Redactor" || tipoProfesional == "redactor"))
                {
                    lstBoxProfesionales.Items.Add(p);
                    encontrado = true;
                }                
            }

            return encontrado;
            
        }

        private void btnAnyadirProfesionales_Click(object sender, EventArgs e)
        {
            if(cmbTipoProfesional.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un tipo de profesional.");
                return;
            }

            else
            {
                string tipo = cmbTipoProfesional.SelectedItem.ToString();

                switch (tipo)
                {
                    case "Diseñador":
                        FormDisenyador formDiseñador = new FormDisenyador(listaProfesionales);
                        formDiseñador.ShowDialog();
                        break;

                    case "Desarrollador":
                        FormDesarrollador formDesarrollador = new FormDesarrollador(listaProfesionales);
                        formDesarrollador.ShowDialog();
                        break;

                    case "Redactor":
                        FormRedactor formRedactor = new FormRedactor(listaProfesionales);
                        formRedactor.ShowDialog();
                        break;
                }

                ActualizarProfesionales();
            }               
            
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string dni = FuncionesInterfaz.LeerTexto("Introduce el dni del usuario que deseas eliminar: ");

            bool eliminado = listaProfesionales.EliminarPorDni(dni);

            if(!eliminado)
            {
                MessageBox.Show("El dni no existe.");
            }

            else
            {
                MessageBox.Show("Profesional eliminado.");
            }

            ActualizarProfesionales();
        }

        private void btbListar_Click(object sender, EventArgs e)
        {
            ActualizarProfesionales();
        }

        private void btnListarPorTipo_Click(object sender, EventArgs e)
        {
            if(cmbTipoProfesional.SelectedItem == null)
            {
                MessageBox.Show("Por favor seleccione algun tipo de profesional.");
            }

            else
            {
                lstBoxProfesionales.Items.Clear();

                string tipo = cmbTipoProfesional.SelectedItem.ToString();
                bool encontrado = false;

                foreach (Profesional p in listaProfesionales.ObtenerLista())
                {
                    if ((tipo == "Diseñador" && p is Disenyador) ||
                        (tipo == "Desarrollador" && p is Desarrollador) ||
                        (tipo == "Redactor" && p is Redactor))
                    {
                        lstBoxProfesionales.Items.Add(p);
                        encontrado = true;
                    }
                }

                if (!encontrado)
                {
                    MessageBox.Show("No hay profesionales de ese tipo.");
                }
            }
        }

        private void cmbTipoProfesional_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FormGestionProfesionales_Load(object sender, EventArgs e)
        {
            ActualizarProfesionales();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(lstBoxProfesionales.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un profesional de la lista para eliminarlo.");
            }

            else
            {
                var profesionalSeleccionado = (Profesional)lstBoxProfesionales.SelectedItem;

                listaProfesionales.ObtenerLista().Remove(profesionalSeleccionado);
                ActualizarProfesionales();
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
