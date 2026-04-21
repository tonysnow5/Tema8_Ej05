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
    public partial class FormDisenyador : Form
    {
        ListaProfesionales listaProfesionales;

        public FormDisenyador(ListaProfesionales listaProfesionales)
        {
            InitializeComponent();

            this.listaProfesionales = listaProfesionales;
        }        

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double tarifaHora;

                string dni = txtDni.Text;
                string nombre = txtNombre.Text;
                string email = txtEmail.Text;
                if (!email.Contains("@") || !email.Contains("."))
                {
                    MessageBox.Show("Email no válido.");
                    return;
                }

                string telefono = txtTelefono.Text;
                string especialidad = txtEspecialidad.Text;
                if(!double.TryParse(txtTarifaHora.Text, out tarifaHora))
                {
                    MessageBox.Show("Tarifa no válida.");
                    return;
                }

                Profesional p = new Disenyador(dni, nombre, email, telefono, especialidad, tarifaHora);

                listaProfesionales.AnyadirProfesionales(p);
                MessageBox.Show("Diseñador añadido correctamente.");

                Close();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }          

        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
