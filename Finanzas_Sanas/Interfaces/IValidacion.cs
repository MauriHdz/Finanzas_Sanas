using System;
using System.Collections.Generic;
using System.Text;

namespace Finanzas_Sanas.Interfaces
{
    public interface IValidar
    {
        bool Validar();
        string Error();
    }
}
