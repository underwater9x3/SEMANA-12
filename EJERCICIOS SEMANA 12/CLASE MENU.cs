using System;

namespace EVALUACION_SEMANA_13
{
    internal class CLASE_MENU
    {
        string[] nombres = new string[0];
        decimal[] precios = new decimal[0];

        public void registrar()
        {
            Console.Write("\nNombre del libro: ");
            string nombre = Console.ReadLine();

            if (nombre == "")
                return;

            for (int i = 0; i < nombres.Length; i++)
                if (nombres[i].ToLower() == nombre.ToLower())
                    return;

            Console.Write("Precio del libro: ");
            string p = Console.ReadLine();
            decimal precio;

            if (!decimal.TryParse(p, out precio))
                return;

            if (precio < 0 || precio > 1000)
                return;

            Array.Resize(ref nombres, nombres.Length + 1);
            Array.Resize(ref precios, precios.Length + 1);

            nombres[nombres.Length - 1] = nombre;
            precios[precios.Length - 1] = precio;
        }

        public void mostrar()
        {
            if (nombres.Length == 0)
                return;

            Console.WriteLine("\n--- LISTA DE LIBROS ---");

            for (int i = 0; i < nombres.Length; i++)
                Console.WriteLine(nombres[i] + " - S/ " + precios[i]);
        }

        public void modificar()
        {
            Console.Write("\nNombre del libro a modificar: ");
            string buscado = Console.ReadLine();

            if (buscado == "")
                return;

            int pos = -1;

            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == buscado.ToLower())
                {
                    pos = i;
                    break;
                }
            }

            if (pos == -1)
                return;

            Console.Write("Nuevo nombre: ");
            string nuevoNombre = Console.ReadLine();

            if (nuevoNombre == "")
                return;

            for (int i = 0; i < nombres.Length; i++)
                if (i != pos && nombres[i].ToLower() == nuevoNombre.ToLower())
                    return;

            Console.Write("Nuevo precio: ");
            string p = Console.ReadLine();
            decimal nuevoPrecio;

            if (!decimal.TryParse(p, out nuevoPrecio))
                return;

            if (nuevoPrecio < 0 || nuevoPrecio > 1000)
                return;

            nombres[pos] = nuevoNombre;
            precios[pos] = nuevoPrecio;
        }

        public void eliminar()
        {
            Console.Write("\nNombre del libro a eliminar: ");
            string buscado = Console.ReadLine();

            if (buscado == "")
                return;

            int pos = -1;

            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == buscado.ToLower())
                {
                    pos = i;
                    break;
                }
            }

            if (pos == -1)
                return;

            for (int i = pos; i < nombres.Length - 1; i++)
            {
                nombres[i] = nombres[i + 1];
                precios[i] = precios[i + 1];
            }

            Array.Resize(ref nombres, nombres.Length - 1);
            Array.Resize(ref precios, precios.Length - 1);
        }
    }
}
