using System;
using System.Collections.Generic;
using System.Text;

namespace Finanzas_Sanas.Models
{
    public class Gasto : Transaccion
    {
        public bool GastoFijo { get; set; }

        public override string TipoMovimiento => "Gasto";

        public override decimal CalcularSaldo() => -Monto;

        public override string Detalle()
        {
            string etiqueta = GastoFijo ? "Fijo" : "Variable";
            return $"-{Monto:C} | {Descripcion} [{etiqueta}]";
        }
    }
}
