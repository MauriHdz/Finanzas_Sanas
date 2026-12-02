using Finanzas_Sanas.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Finanzas_Sanas.Models
{
   public class Deuda : Entidad, IValidar, IResumen
    {
        private string _acreedor = string.Empty;
        private decimal _saldoPendiente;
        private decimal _tasaAnual;
        private decimal _pagoMensual;
        private string _error = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Acreedor
        {
            get => _acreedor;
            set => _acreedor = value?.Trim() ?? string.Empty;
        }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SaldoPendiente
        {
            get => _saldoPendiente;
            set => _saldoPendiente = value < 0 ? 0 : value;
        }

        [Column(TypeName = "decimal(5,2)")]
        public decimal TasaAnual
        {
            get => _tasaAnual;
            set => _tasaAnual = value < 0 ? 0 : value;
        }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PagoMensual
        {
            get => _pagoMensual;
            set => _pagoMensual = value < 0 ? 0 : value;
        }

        public int UsuarioId { get; set; }
        [ForeignKey("UsuarioId")]
        public Usuario? Usuario { get; set; }

        public bool Validar()
        {
            if(string.IsNullOrWhiteSpace(Acreedor))
            {
                _error = "El nombre no debe ir vacio";
                return false;
            }
            if(SaldoPendiente <= 0)
            {
                _error = "El saldo no debe ser menor o igual a 0";
                return false;
            }
            if(_pagoMensual <=0)
            {
                _error = "El pago mensual no debe ser menor o igual a 0";
                return false;
            }
            _error = string.Empty;
            return true;
        }
        public string Error() => _error;

        public override string Resumen()
        {
            return $"{Acreedor} | Saldo: {SaldoPendiente:C} | Tasa: {TasaAnual}% | Mínimo: {PagoMensual:C}";
        }

        public string Reporte()
        {
            return $"[Deuda] {Acreedor} - Pendiente: {SaldoPendiente:C} (CAT/Tasa: {TasaAnual}%, Pago Mín: {PagoMensual:C})";
        }
    }
}
