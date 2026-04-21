using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tema8_Ej05.Clases
{
    public partial class FormIntroduccion : Form
    {
        public FormIntroduccion()
        {
            InitializeComponent();
        }

        private void FormIntroduccion_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void FormIntroduccion_Click(object sender, EventArgs e)
        {
            FormPrincipal formPrincipal = new FormPrincipal();

            formPrincipal.Show();
            this.Hide(); // busco información para como poder ocultar el formulario y aplico esta función.                         
          
        }
    }
}
