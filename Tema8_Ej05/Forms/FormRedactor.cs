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
    public partial class FormRedactor : Form
    {
        ListaProfesionales listaProfesionales;

        public FormRedactor(ListaProfesionales listaProfesionales)
        {
            InitializeComponent();

            this.listaProfesionales = listaProfesionales;
        }

        private void btnAnyadirDisenyador_Click(object sender, EventArgs e)
        {
            try
            {
                double precioPalabra;

                string dni = txtDni.Text;
                string nombre = txtNombre.Text;
                string email = txtEmail.Text;
                if (!email.Contains("@") || !email.Contains("."))
                {
                    MessageBox.Show("Email no válido.");
                    return;
                }

                string telefono = txtTelefono.Text;
                string tematica = txtTematica.Text;
                if (!double.TryParse(txtPrecioPalabra.Text, out precioPalabra))
                {
                    MessageBox.Show("Tarifa no válida.");
                    return;
                }

                Profesional p = new Redactor(dni, nombre, email, telefono, tematica, precioPalabra);

                listaProfesionales.AnyadirProfesionales(p);
                MessageBox.Show("Redactor añadido correctamente.");

                Close();
            }
            catch (Exception ex)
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
