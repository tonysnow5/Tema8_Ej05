using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tema8_Ej05
{
    public class ListaProyectos
    {
        private List<Proyecto> _lista;

        public ListaProyectos()
        {
            _lista = new List<Proyecto>();
        }

        public void AnyadirProyecto(Proyecto p)
        {
            _lista.Add(p);
        }

        public int ConteoProyectos()
        {
            int conteo = 0;

            foreach(Proyecto proyectos in _lista)
            {
                conteo++;
            }

            return conteo;
        }

        public bool ExisteCodigo(int codigo)
        {
            bool existe = false;
            Proyecto proyecto;

            for(int i = 0; i < _lista.Count && !existe; i++)
            {
                proyecto = _lista[i];

                if(codigo == proyecto.Codigo)
                {
                    existe = true;
                }
            }

            return existe;
        }

        public int BuscarProyecto(int codigo)
        {
            int pos = -1;
            bool encontrado = false;
            Proyecto proyecto;

            for(int i = 0; i < _lista.Count && !encontrado; i++)
            {
                proyecto = _lista[i];

                if(codigo == proyecto.Codigo)
                {
                    pos = i;
                    encontrado = true;
                }
            }

            return pos;
        }     

        public List<Proyecto> ObtenerLista()
        {
            return _lista;
        }
    }
}
