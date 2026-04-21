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
    public partial class FormGestionProyectos : Form
    {
        ListaProyectos listaProyectos;
        ListaProfesionales listaProfesionales;

        public FormGestionProyectos(ListaProyectos listaProyectos, ListaProfesionales listaProfesionales)
        {
            InitializeComponent();

            this.listaProyectos = listaProyectos;
            this.listaProfesionales = listaProfesionales;
        }
     

        private void ActualizarLista()
        {
            lstBoxProyectos.Items.Clear();

            foreach(Proyecto p in listaProyectos.ObtenerLista())
            {
                lstBoxProyectos.Items.Add(p);
            }
        }       

        private void ActualizarCombos()
        {
            cmbProfesional.Items.Clear();
            cmbProyecto.Items.Clear();
            
            foreach(Proyecto proyecto in listaProyectos.ObtenerLista())
            {
                cmbProyecto.Items.Add(proyecto);
            }

            foreach (Profesional profesional in listaProfesionales.ObtenerLista())
            {
                cmbProfesional.Items.Add(profesional);
            }            
        }

        private void btnCrearProyecto_Click(object sender, EventArgs e)
        {
            FormCrearProyecto formcrearProyecto = new FormCrearProyecto(listaProyectos);

            formcrearProyecto.ShowDialog();
            ActualizarCombos();
            ActualizarLista();
        }

        private void btnAsignarProfesionales_Click(object sender, EventArgs e)
        {
            try
            {               

                if(cmbProyecto.SelectedItem == null || cmbProfesional.SelectedItem == null)
                {
                    MessageBox.Show("Seleccione una de las opciones.");
                    return;
                }

                else
                {                  
                    var proyectoSeleccionado = (Proyecto)cmbProyecto.SelectedItem;
                    var profesionalSeleccionado = (Profesional)cmbProfesional.SelectedItem;

                    bool anyadido = proyectoSeleccionado.AnyadirProfesional(profesionalSeleccionado);

                    if(anyadido)
                    {

                        MessageBox.Show($"Profesional añadido al proyecto.");
                    }

                    else
                    {
                        MessageBox.Show("El profesional ya está asignado a este proyecto.");
                    }

                }                  
                
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }                       

        }

        private void btbListarProyectos_Click(object sender, EventArgs e)
        {
            ActualizarLista();
        }

        private void btnListaParticipantes_Click(object sender, EventArgs e)
        {
            if(cmbProyecto.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un proyecto.");                
            }

            else
            {               
                var proyectoSeleccionado = (Proyecto)cmbProyecto.SelectedItem;

                lstBoxProyectos.Items.Clear();

                var lista = proyectoSeleccionado.ObtenerListaProfesionalesProyecto();

                if(lista.Count == 0)
                {
                    MessageBox.Show("Este proyecto no tiene participantes.");
                    return;
                }

                foreach (Profesional p in lista)
                {
                    lstBoxProyectos.Items.Add(p);
                }

            }
        }

        private void cmbTipoProfesional_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FormGestionProyectos_Load(object sender, EventArgs e)
        {
            ActualizarLista();
            ActualizarCombos();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
