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
    public partial class FormAnalisis : Form
    {
        ListaProfesionales listaProfesionales;
        ListaProyectos listaProyectos;


        public FormAnalisis(ListaProfesionales listaProfesionales, ListaProyectos listaProyectos)
        {
            InitializeComponent();

            this.listaProyectos = listaProyectos;
            this.listaProfesionales = listaProfesionales;
        }

        public void ActualizarProfesionales()
        {
            lstBoxAnalisis.Items.Clear();

            foreach(Profesional p in listaProfesionales.ObtenerLista())
            {
                lstBoxAnalisis.Items.Add(p);
            }
        }

        private void ActualizarCombos()
        {
            cmbProfesional.Items.Clear();
            cmbProyecto.Items.Clear();

            foreach (Proyecto proyecto in listaProyectos.ObtenerLista())
            {
                cmbProyecto.Items.Add(proyecto);
            }

            foreach (Profesional profesional in listaProfesionales.ObtenerLista())
            {
                cmbProfesional.Items.Add(profesional);
            }
        }

        private void btnTotalProfProy_Click(object sender, EventArgs e)
        {
            int numProfesionales = listaProfesionales.ConteoProfesionales();
            int numProyectos = listaProyectos.ConteoProyectos();

            MessageBox.Show($"El número de proyectos actual es: {numProyectos} con un total de {numProfesionales} profesionales.");
        }

        private void btnMostrarProf_Click(object sender, EventArgs e)
        {
            lstBoxAnalisis.Items.Clear();

            bool encontrado = false;

            foreach(Profesional profesional in listaProfesionales.ObtenerLista())
            {
                encontrado = false;

                foreach(Proyecto proyecto in listaProyectos.ObtenerLista())
                {
                    if(proyecto.ObtenerListaProfesionalesProyecto().Contains(profesional) && !encontrado)
                    {
                        lstBoxAnalisis.Items.Add(profesional);
                        encontrado = true;
                    }
                }
            }

            if(!encontrado)
            {
                MessageBox.Show("Existen uno o varios profesionales que no tienen proyectos asignados.");
            }
        }

        private void btbMostrarDeUnTipoProfesionales_Click(object sender, EventArgs e)
        {
            if(cmbTipoProfesional.SelectedItem == null)
            {
                MessageBox.Show("Por favor selecciona un tipo de profesional.");
            }

            else
            {
                bool encontrado = false;               
                string tipo = cmbTipoProfesional.SelectedItem.ToString();

                lstBoxAnalisis.Items.Clear();

                foreach(Profesional p in listaProfesionales.ObtenerLista())
                {
                    if((tipo == "Diseñador" && p is Disenyador) || 
                       (tipo == "Desarrollador" && p is Desarrollador) ||
                       (tipo == "Redactor" && p is Redactor))
                    {
                        bool existeEnProyecto = false;

                        foreach(Proyecto proyecto in listaProyectos.ObtenerLista())
                        {
                            if(proyecto.ObtenerListaProfesionalesProyecto().Contains(p))
                            {
                                
                                existeEnProyecto = true;
                            }
                        }

                        if(existeEnProyecto)
                        {
                            lstBoxAnalisis.Items.Add(p);
                            encontrado = true;
                        }
                    }
                }

                if(!encontrado)
                {
                    MessageBox.Show("No hay profesionales de ese tipo trabajando en proyectos.");
                }                            
            }
        }

        private void btnCalcularGananciasProf_Click(object sender, EventArgs e)
        {
            if(cmbProfesional.SelectedItem == null)
            {
                MessageBox.Show("Selecciona a un profesional.");
            }

            else
            {
                var profesionalSeleccionado = (Profesional)cmbProfesional.SelectedItem;

                double total = 0;
                bool encontrado = false;

                foreach(Proyecto proyecto in listaProyectos.ObtenerLista())
                {
                    if(proyecto.ObtenerListaProfesionalesProyecto().Contains(profesionalSeleccionado))
                    {
                        total += profesionalSeleccionado.CalcularPresupuesto(proyecto.Duracion);
                        encontrado = true;
                    }
                }

                if(!encontrado)
                {
                    MessageBox.Show("Este profesional no trabaja en ningún proyecto.");
                }

                else
                {
                    MessageBox.Show($"El profesional seleccionado obtiene ganancias de un total de: {total:F2}€");
                }
            }
        }

        private void btnCosteTotalProyecto_Click(object sender, EventArgs e)
        {
            if(cmbProyecto.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un proyecto.");
            }

            else
            {
                var proyectoSeleccionado = (Proyecto)cmbProyecto.SelectedItem;              

                if(proyectoSeleccionado.ObtenerListaProfesionalesProyecto().Count == 0)
                {
                    MessageBox.Show("Este proyecto no tiene profesionales asignados.");                  
                }

                else
                {
                    double total = proyectoSeleccionado.CalcularCosteTotal();
                    MessageBox.Show($"El coste total estimado es: {total:F2}€ ");
                }                                    
                   
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(cmbProfesional.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un profesional.");
            }

            else
            {
                var profesionalSeleccionado = (Profesional)cmbProfesional.SelectedItem;
                string resumen = profesionalSeleccionado.ObtenerResumen();

                MessageBox.Show(resumen);
            }
        }

        private void cmbProyecto_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FormAnalisis_Load(object sender, EventArgs e)
        {
            ActualizarCombos();         
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}