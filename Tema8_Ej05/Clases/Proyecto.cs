using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Tema8_Ej05
{
    public class Proyecto
    {
        private string _nombre;
        private int _codigo;
        private int _duracion;
        
        public string Nombre
        {
            get { return _nombre; }
            set
            {
                if(string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("El nombre no puede estar vacío.");
                }

                _nombre = value;
            }
        }

        public int Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }

        public int Duracion
        {
            get { return _duracion; }
            set
            {
                if(value <= 0)
                {
                    throw new Exception("La duración debe ser mayor que 0.");
                }

                _duracion = value;
            }
        }

        private List<Profesional> _listaProfesionales;

        public Proyecto(string nombre, int codigo, int duracion)
        {
            Nombre = nombre;
            Codigo = codigo;
            Duracion = duracion;
            _listaProfesionales = new List<Profesional>();

        }

        public bool AnyadirProfesional(Profesional p)
        {
            bool anyadido = false;

            if(!_listaProfesionales.Contains(p))
            {
                _listaProfesionales.Add(p);
                p.AnyadirProyectos(this);
                anyadido = true;
            }

            return anyadido;            
        }

        public double CalcularCosteTotal()
        {
            double suma = 0;

            foreach (Profesional p in _listaProfesionales)
            {
                suma += p.CalcularPresupuesto(Duracion);
            }

            return suma;
        }


        public override string ToString()
        {
            return $"{Nombre} - Código: {Codigo} - Duración: {Duracion}";
        }

        public List<Profesional> ObtenerListaProfesionalesProyecto()
        {
            return _listaProfesionales;
        }
    }
}
