using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen_2do_parcial.Clase;

namespace Examen_2do_parcial
{
    internal class Program
    {
        /// <summary>
        /// ASA
        /// 17/03/2026
        /// Aqui se me muestra el menu interactivo de una empresa
        /// para llevar un orden de sus empleados con diversas opciones en el menu
        /// </summary>
        
        static void Main(string[] args)
        {
            Empleado[] empleadosPrecargados = new Empleado[3]
            {
            new Empleado { Id = 1, Nombre = "Mauro", Departamento = "Ventas", Sueldo = 2500 },
            new Empleado { Id = 2, Nombre = "Maikol", Departamento = "Recursos Humanos", Sueldo = 3000 },
            new Empleado { Id = 3, Nombre = "Carlos", Departamento = "Secretario", Sueldo = 4000 }
            };

            List<Empleado> listaEmpleados = new List<Empleado>();
            int siguienteId = 4; 

            bool salir = false;

            while (!salir)
            {
                Console.WriteLine("Menu de empleados");
                Console.WriteLine("1:Mostrar empleados predefinidos");
                Console.WriteLine("2:Agregar nuevo empleado");
                Console.WriteLine("3:Buscar empleado por ID");
                Console.WriteLine("4:Buscar empleados por Departamento");
                Console.WriteLine("5:Mostrar todos los empleados de la lista");
                Console.WriteLine("6:Salir");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();
                Console.WriteLine();

                switch (opcion)
                {
                    case "1":
                        MostrarEmpleadosPredefinidos(empleadosPrecargados);
                        break;
                    case "2":
                        AgregarEmpleado(listaEmpleados, ref siguienteId);
                        break;
                    case "3":
                        BuscarEmpleadoPorId(listaEmpleados);
                        break;
                    case "4":
                        BuscarEmpleadoPorDepartamento(listaEmpleados);
                        break;
                    case "5":
                        MostrarTodosEmpleadosLista(listaEmpleados);
                        break;
                    case "6":
                        salir = true;
                        Console.WriteLine("Saliendo");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente nuevamente.");
                        break;
                }
            }
        }

        static void MostrarEmpleadosPredefinidos(Empleado[] arreglo)
        {
            Console.WriteLine("Empleados predefinidos:");
            foreach (var emp in arreglo)
            {
                emp.MostrarInfo();
            }
        }

        static void AgregarEmpleado(List<Empleado> lista, ref int id)
        {
            Console.Write("Ingrese nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Ingrese departamento: ");
            string depto = Console.ReadLine();

            Console.Write("Ingrese sueldo: ");
            double sueldo;
            while (!double.TryParse(Console.ReadLine(), out sueldo))
            {
                Console.Write("Sueldo inválido. Ingrese nuevamente: ");
            }
            Empleado nuevo = new Empleado
            {
                Id = id,
                Nombre = nombre,
                Departamento = depto,
                Sueldo = sueldo
            };

            lista.Add(nuevo);
            Console.WriteLine($"Empleado agregado con Id {id}.");
            id++;
        }

        static void BuscarEmpleadoPorId(List<Empleado> lista)
        {
            if (lista.Count == 0)
            {
                Console.WriteLine("La lista de empleados está vacía.");
                return;
            }

            Console.Write("Ingrese Id a buscar: ");
            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.Write("Id inválido. Ingrese nuevamente: ");
            }

            Empleado encontrado = lista.Find(e => e.Id == id);
            if (encontrado != null)
            {
                encontrado.MostrarInfo();
            }
            else
            {
                Console.WriteLine("Empleado no encontrado.");
            }
        }

        static void BuscarEmpleadoPorDepartamento(List<Empleado> lista)
        {
            if (lista.Count == 0)
            {
                Console.WriteLine("La lista de empleados está vacía.");
                return;
            }

            Console.Write("Ingrese departamento a buscar: ");
            string depto = Console.ReadLine();

            List<Empleado> encontrados = lista.FindAll(e => e.Departamento.Equals(depto, StringComparison.OrdinalIgnoreCase));

            if (encontrados.Count > 0)
            {
                Console.WriteLine($"Empleados en {depto}:");
                foreach (var emp in encontrados)
                {
                    emp.MostrarInfo();
                }
            }
            else
            {
                Console.WriteLine("No se encontraron empleados en ese departamento.");
            }
        }

        static void MostrarTodosEmpleadosLista(List<Empleado> lista)
        {
            if (lista.Count == 0)
            {
                Console.WriteLine("La lista de empleados está vacía.");
                return;
            }

            Console.WriteLine("Todos los empleados en la lista:");
            foreach (var emp in lista)
            {
                emp.MostrarInfo();
            }
        }
    }
 }

