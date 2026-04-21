using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tema8_Ej05
{
    public class Desarrollador: Profesional
    {
        private string _lenguajePrincipal;
        private double _tarifaHora;

        public string LenguajePrincipal
        {
            get { return _lenguajePrincipal; }
            set { _lenguajePrincipal = value; }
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

        public Desarrollador(string dni, string nombre, string email, string telefono, string lenguajePrincipal, double tarifaHora) : base(dni, nombre, email, telefono)
        {
            LenguajePrincipal = lenguajePrincipal;
            TarifaHora = tarifaHora;
        }

        public override double CalcularPresupuesto(int horas)
        {
            return TarifaHora * horas;
        }

    }
}
