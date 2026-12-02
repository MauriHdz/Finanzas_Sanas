using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Finanzas_Sanas.Models
{
   public abstract class Entidad
    {
        private int _id;
        private DateTime _fechaCreacion = DateTime.Now;

        [Key]
        public int Id
        {
            get => _id;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("El ID no debe ser menor a 0");
                    _id = value;
                }
            }
        }

            public DateTime FechaCreacion
        {
            get => _fechaCreacion;
            set
            {
                if (value > DateTime.Now.AddDays(1))
                {
                    throw new ArgumentException("La fecha de creación no debe ser posterior a la actual");
                    _fechaCreacion = value;
                }
            }
        }
            public abstract string Resumen();
        }
    }

