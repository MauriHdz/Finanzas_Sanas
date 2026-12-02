using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Finanzas_Sanas.Models
{
    public class Ingreso : Transaccion
    {
        private string _fuenteIngreso = "Nómina";

        [MaxLength(80)]
        public string FuenteIngreso
        {
            get => _fuenteIngreso;
            set => _fuenteIngreso = string.IsNullOrWhiteSpace(value) ? "General" : value.Trim();
        }

        public override string TipoMovimiento => "Ingreso";

        public override decimal CalcularSaldo() => Monto;

        public override string Detalle()
        {
            return $"+{Monto:C} | {Descripcion} (Fuente: {FuenteIngreso})";
        }
    }
}
