using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Finanzas_Sanas.Models
{
    public class Ahorro : Transaccion
    {
        private decimal _metaObjetivo = 1000m;

        [Column(TypeName = "decimal(18,2)")]
        public decimal MetaObjetivo
        {
            get => _metaObjetivo;
            set => _metaObjetivo = value <= 0 ? 1000m : value;
        }

        public override string TipoMovimiento => "Ahorro";

        public override decimal CalcularSaldo() => -Monto;

        public decimal CalcularAvance()
        {
            return MetaObjetivo > 0 ? Math.Min(100m, Math.Round((Monto / MetaObjetivo) * 100m, 2)) : 0m;
        }

        public override string Detalle()
        {
            return $"Meta ({CalcularAvance()}%): {Descripcion} - Apartado: {Monto:C} de {MetaObjetivo:C}";
        }
    }
}
