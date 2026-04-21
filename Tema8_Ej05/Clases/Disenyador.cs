using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tema8_Ej05
{
    public class Disenyador: Profesional
    {
        private string _especialidad;
        private double _tarifaHora;

        public string Especialidad
        {
            get { return _especialidad; }
            set { _especialidad = value; }
        }

        public double TarifaHora
        {
            get { return _tarifaHora; }
            set
            {
                if (value <= 0)
                {
                    throw new Exception("La tarifa debe de ser mayor que 0");
                }

                _tarifaHora = value;
            }
        }

        public Disenyador(string dni, string nombre, string email, string telefono, string especialidad, double tarifaHora) : base(dni, nombre, email, telefono)
        {
            Especialidad = especialidad;
            TarifaHora = tarifaHora;
        }

        public override double CalcularPresupuesto(int horas)
        {
            return TarifaHora * horas;
        }
    }
}
