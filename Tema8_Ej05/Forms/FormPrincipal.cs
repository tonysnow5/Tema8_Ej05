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
    public partial class FormPrincipal : Form
    {

        ListaProfesionales listaProfesionales = new ListaProfesionales();
        ListaProyectos listaProyectos = new ListaProyectos();

        public FormPrincipal()
        {
            InitializeComponent();
        }


        private void btnGestionProfesionales_Click(object sender, EventArgs e)
        {
            FormGestionProfesionales formGestionProfesionales = new FormGestionProfesionales(listaProfesionales);
            
            formGestionProfesionales.ShowDialog();                       
        }

        private void btnGestionProyectos_Click(object sender, EventArgs e)
        {
            FormGestionProyectos formGestionProyectos = new FormGestionProyectos(listaProyectos, listaProfesionales);

            formGestionProyectos.ShowDialog();
        }

        private void btnAnalisis_Click(object sender, EventArgs e)
        {
            FormAnalisis formAnalisis = new FormAnalisis(listaProfesionales, listaProyectos);

            formAnalisis.ShowDialog();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FuncionesInterfaz.AutorrellenoDeDatosFicticios(listaProfesionales, listaProyectos);
            MessageBox.Show("Datos cargados correctamente.");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

