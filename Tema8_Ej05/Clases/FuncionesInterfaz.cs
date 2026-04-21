using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace Tema8_Ej05
{
    static class FuncionesInterfaz
    {
        static public int LeerEntero(string message)
        {
            bool correcto;
            int num;

            do
            {
                correcto = int.TryParse(Interaction.InputBox(message), out num);

                if (!correcto)
                    MessageBox.Show("El número no es correcto, por favor introduzca un entero.");

            } while (!correcto);

            return num;
        }


        static public string LeerTexto(string message)
        {
            bool correcto;
            string texto;

            do
            {
                correcto = true;

                texto = Interaction.InputBox(message, "Introduzca los datos requeridos:");

                if (string.IsNullOrWhiteSpace(texto))
                {
                    MessageBox.Show("Introduzca un texto válido.");
                    correcto = false;
                }          

            } while (!correcto);

            return texto;
        }

        static public void AutorrellenoDeDatosFicticios(ListaProfesionales listaProfesionales, ListaProyectos listaProyectos)
        {
            listaProfesionales.ObtenerLista().Clear();
            listaProyectos.ObtenerLista().Clear();

            //profesionales
            Desarrollador des1 = new Desarrollador("48245478E", "Juan García Fernández", "juan@gmail.com", "624785395", "C#", 25);
            Desarrollador des2 = new Desarrollador("22541558F", "Ana Soler Gómez", "ana@hotmail.com", "631451228", "Java", 30);
            Disenyador dis1 = new Disenyador("45874528V", "Luis Gimenez Blanco", "luis@gmail.com", "684334513", "UX/UI", 20);
            Redactor red1 = new Redactor("38451277N", "Marta Serrano Cifuentes", "marta@hotmail.com", "601454744", "Marketing", 0.05);

            listaProfesionales.AnyadirProfesionales(des1);
            listaProfesionales.AnyadirProfesionales(des2);
            listaProfesionales.AnyadirProfesionales(dis1);
            listaProfesionales.AnyadirProfesionales(red1);

            //proyectos
            Proyecto p1 = new Proyecto("Web Corporativa", 1541, 100);
            Proyecto p2 = new Proyecto("App Móvil", 2388, 150);
            Proyecto p3 = new Proyecto("Microsoft", 3478, 80);

            listaProyectos.AnyadirProyecto(p1);
            listaProyectos.AnyadirProyecto(p2);
            listaProyectos.AnyadirProyecto(p3);


            //asignaciones
            p1.AnyadirProfesional(des1);
            p1.AnyadirProfesional(dis1);

            p2.AnyadirProfesional(des1);
            p2.AnyadirProfesional(des2);
            p2.AnyadirProfesional(dis1);

            p3.AnyadirProfesional(red1);
            p3.AnyadirProfesional(dis1);
        }
    }
    
}
