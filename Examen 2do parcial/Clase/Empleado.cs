using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_2do_parcial.Clase
{
    internal class Empleado
    {
        /// <summary>
        /// ASA
        /// 17/03/2026
        /// Aqui estan las clases de empleados
        /// con las propiedades que piden
        /// </summary>
        
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Departamento { get; set; }
        public double Sueldo { get; set; }

        public void MostrarInfo()
        {
            Console.WriteLine($"Id: {Id}, Nombre: {Nombre}, Departamento: {Departamento}, Sueldo: {Sueldo}");
        }

    }
}
