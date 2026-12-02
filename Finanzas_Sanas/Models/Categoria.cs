using Finanzas_Sanas.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Finanzas_Sanas.Models
{
    public class Categoria : Entidad, IValidar
    {

        private string _nombre = string.Empty;
        private string _tipo = "Gasto";
        private string _error = string.Empty;

        [Required]
        [MaxLength(60)]
        public string Nombre
        {
            get => _nombre;
            set => _nombre = value?.Trim() ?? string.Empty;
        }

        [Required]
        [MaxLength(20)]
        public string Tipo
        {
            get => _tipo;
            set => _tipo = value?.Trim() ?? "Gasto";
        }
        public ICollection<Transaccion> Transacciones { get; set; } = new List<Transaccion>();
        public bool Validar()
        {
            if (string.IsNullOrWhiteSpace(Nombre))
            {
                _error = "El nombre de la categoria no debe estar vacio";
                return false;
            }
            _error = string.Empty;
            return true;
        }
        public string Error() => _error;
        public override string Resumen() => $"{Nombre} ({Tipo})";

    }
}
