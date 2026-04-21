using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tema8_Ej05
{
    public class ListaProfesionales
    {
        private List<Profesional> _lista;

        public ListaProfesionales()
        {
            _lista = new List<Profesional>();
        }


        public void AnyadirProfesionales(Profesional p)
        {
            _lista.Add(p);
        }

        public int ConteoProfesionales()
        {
            int conteo = 0;

            foreach (Profesional profesionales in _lista)
            {
                conteo++;
            }

            return conteo;
        }

        public bool EliminarPorDni(string dni)
        {
            bool eliminado = false;
            Profesional profesional;

            for(int i = 0; i < _lista.Count && !eliminado; i++)
            {
                profesional = _lista[i];

                if(dni == profesional.Dni)
                {
                    _lista.RemoveAt(i);
                    eliminado = true;
                }
            }

            return eliminado;
        }

        public bool ExisteDni(string dni)
        {
            bool existe = false;
            Profesional profesional;

            for (int i = 0; i < _lista.Count && !existe; i++)
            {
                profesional = _lista[i];

                if (dni == profesional.Dni)
                {                   
                    existe = true;
                }
            }

            return existe;
        }

        public int BuscarDni(string dni)
        {
            int pos = -1;
            bool encontrado = false;
            Profesional profesional;

            for (int i = 0; i < _lista.Count && !encontrado; i++)
            {
                profesional = _lista[i];

                if (dni == profesional.Dni)
                {
                    pos = i;
                    encontrado = true;
                }
            }

            return pos;
        }


        public List<Profesional> ObtenerLista()
        {
            return _lista;
        }

    }
}
