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
    public partial class FormCrearProyecto : Form
    {
        ListaProyectos listaProyectos;

        public FormCrearProyecto(ListaProyectos listaProyectos)
        {
            InitializeComponent();

            this.listaProyectos = listaProyectos;
        }

        private void btnAnyadirDisenyador_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombre.Text;
                if (!int.TryParse(txtCodigo.Text, out int codigo))
                {
                    MessageBox.Show("Error. El código solo puede contener números.");
                    return;
                }
                if (!int.TryParse(txtDuracion.Text, out int duracion))
                {
                    MessageBox.Show("Error. La duración solo puede contener números.");
                    return;
                }

                bool existe = listaProyectos.ExisteCodigo(codigo);

                if (existe)
                {
                    MessageBox.Show("Error. El código introducido pertenece a otro proyecto.");
                }

                else
                {
                    Proyecto p = new Proyecto(nombre, codigo, duracion);
                    listaProyectos.AnyadirProyecto(p);

                    MessageBox.Show($"Proyecto con codigo {codigo} creado correctamente.");

                    Close();
                }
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
