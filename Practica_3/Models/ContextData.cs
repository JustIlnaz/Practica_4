using Practica_3.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_3.Models
{
    internal class ContextData
    {
        static public Login selectedLogin1InMainWindow { get; set; } // доступ к одному выбранному пользователю

        static public Role selectedRole1InMainWindow { get; set; }
    }
}
