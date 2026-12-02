using Finanzas_Sanas.Interfaces;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;
using System.Text;

namespace Finanzas_Sanas.Models
{
   public abstract class Transaccion : Entidad, IValidar, IResumen
    {
        public decimal _monto;
        public string _descripcion = string.Empty;
        public string _error = string.Empty;

        [Required]
        [Column(TypeName ="decimal(18,2)")]
        public decimal Monto
        {
            get => _monto;
            set
            {
                if (value < 0)
                    throw new ArgumentException("El monto no debe ser menor a 0");
                _monto = value;
            }
        }
        [Required]
        [MaxLength(150)]
        public string Descripcion
        {
            get => _descripcion;
            set => _descripcion = value?.Trim() ?? string.Empty;
        }

        public DateTime FechaMovimiento { get; set; } = DateTime.Now;

        public int UsuarioId { get; set; }
        [ForeignKey("UsuarioId")]
        public Usuario? Usuario { get; set; }

        public int CategoriaId { get; set; }
        [ForeignKey("CategoriaId")]
        public Categoria? Categoria { get; set; }

        public abstract string TipoMovimiento { get; }
        public abstract decimal CalcularSaldo();

        public virtual string Detalle()
        {
            return $"{FechaMovimiento: dd/MM/yyyy} - {Descripcion}: {CalcularSaldo():c}";
        }

        public virtual bool Validar()
        {
            if (Monto <= 0)
            {
                _error = "El monto debe ser mayor a 0 pesos";
                return false;
            }
            if (string.IsNullOrWhiteSpace(Descripcion))
            {
                _error = "La descrpcion no debe estar vacia";
                return false;
            }
            if(CategoriaId <= 0)
            {
                _error = "La categoria no debe ir vacia";
                return false;
            }
            _error = string.Empty;
            return true;
        }

        public string Error() => _error;
        public override string Resumen() => Detalle();
        public string Reporte()
        {
            return $"[{TipoMovimiento}] {FechaMovimiento:yyyy-MM-dd} | {Descripcion} | Impacto: {CalcularSaldo():c}";
        }
    }
}
