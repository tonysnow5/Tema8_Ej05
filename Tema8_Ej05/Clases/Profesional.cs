using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tema8_Ej05
{
    public abstract class Profesional
    {
        private string _dni;
        private string _nombre;
        private string _email;
        private string _telefono;
        private List<Proyecto> _listaProyectos;

        public string Dni
        {
            get { return _dni; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("El DNI no puede estar vacío");
                }                   

                _dni = value;
            }
        }

        public string Nombre
        {
            get { return _nombre; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("El nombre no puede estar vacío");
                }

                _nombre = value;
            }
        }

        public string Email
        {
            get { return _email; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("El email no puede estar vacío");
                }             

                _email = value;
            }
        }

        public string Telefono
        {
            get { return _telefono; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("El teléfono no puede estar vacío");
                }

                _telefono = value;
            }
        }


        public Profesional(string dni, string nombre, string email, string telefono)
        {
            Dni = dni;
            Nombre = nombre;
            Email = email;
            Telefono = telefono;
            _listaProyectos = new List<Proyecto>();
        }

        public void AnyadirProyectos(Proyecto p)
        {
            if(!_listaProyectos.Contains(p))
            {
                _listaProyectos.Add(p);
            }
        }

        public string ObtenerResumen()
        {
            string resumen = $"{Nombre} participa en: \n";
            
            foreach(Proyecto proyecto in _listaProyectos)
            {
                resumen += $"- {proyecto.Nombre}\n";
            }

            return resumen;
        }

        public override string ToString()
        {
            return $"{Nombre} - DNI: {Dni} - Email: {Email} - Teléfono: {Telefono}";
        }


        public abstract double CalcularPresupuesto(int horas);        

    }
}
