using EVALUACION_SEMANA_13;
using System;

namespace EVALUACION_SEMANA_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string conti = "s";
            CLASE_MENU lib = new CLASE_MENU();

            while (conti == "s")
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA DE LIBROS ===\n");
                Console.WriteLine("1. Registrar libro");
                Console.WriteLine("2. Mostrar libros");
                Console.WriteLine("3. Modificar libro");
                Console.WriteLine("4. Eliminar libro");
                Console.WriteLine("0. Salir\n");

                int opc;
                while (true)
                {
                    Console.Write("Ingrese una opción: ");
                    string s = Console.ReadLine();
                    if (int.TryParse(s, out opc) && opc >= 0 && opc <= 4) break;
                }

                if (opc == 0) return;
                if (opc == 1) lib.registrar();
                if (opc == 2) lib.mostrar();
                if (opc == 3) lib.modificar();
                if (opc == 4) lib.eliminar();

                while (true)
                {
                    Console.Write("\n¿Desea continuar? (s/n): ");
                    conti = Console.ReadLine().ToLower();
                    if (conti == "s" || conti == "n") break;
                }
            }
        }
    }
}
