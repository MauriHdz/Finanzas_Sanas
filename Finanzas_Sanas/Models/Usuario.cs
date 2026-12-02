using Finanzas_Sanas.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.RegularExpressions;

namespace Finanzas_Sanas.Models
{
    public class Usuario : Entidad, IValidar
    {
        private string _nombre = string.Empty;
        private string _correo = string.Empty;
        private string _contrasena = string.Empty;
        private string _error = string.Empty;


        [Required]
        [MaxLength(100)]
        public string Nombre
        {
            get => _nombre;
            set => _nombre = value?.Trim() ?? string.Empty;
        }

        [Required]
        [MaxLength(100)]
        public string Correo
        {
            get => _correo;
            set => _correo = value?.Trim().ToLower() ?? string.Empty;
        }

        [Required]
        [MaxLength(255)]
        public string Contrasena
        {
            get => _contrasena;
            set => _contrasena = value ?? string.Empty;
        }

        public bool Validar()
        {
            if (string.IsNullOrWhiteSpace(Correo) || !Regex.IsMatch(Correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                _error = "Ingresa un correo valido";
                return false;
            }
            if (string.IsNullOrWhiteSpace(Contrasena) || Contrasena.Length < 4)
            {
                _error = "La contraseña debe ser mínimo de 8 caracteres";
                return false;
            }
            _error = string.Empty;
            return true;
        }

        public string Error() => _error;
        public override string Resumen() => $"Usuario #{Id}: {Nombre} ({Correo})";

        string IValidar.Error()
        {
            throw new NotImplementedException();
        }

    }
}
