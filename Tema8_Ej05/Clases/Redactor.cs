using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tema8_Ej05
{
    public class Redactor : Profesional
    {
        private string _tematicaPrincipal;
        private double _precioPorPalabra;

        public string TematicaPrincipal
        {
            get { return _tematicaPrincipal; }
            set { _tematicaPrincipal = value; }
        }

        public double PrecioPorPalabra
        {
            get { return _precioPorPalabra; }
            set { _precioPorPalabra = value; }
        }

        public Redactor(string dni, string nombre, string email, string telefono, string tematicaPrincipal, double precioPalabra) : base(dni, nombre, email, telefono)
        {
            _tematicaPrincipal = tematicaPrincipal;
            _precioPorPalabra = precioPalabra;
        }

        public override double CalcularPresupuesto(int horas)
        {
            int palabrasEstimadas = horas * 200;
            return PrecioPorPalabra * palabrasEstimadas;
        }
    }
}
