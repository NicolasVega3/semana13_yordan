using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace principal
{
    public class estudiante
    {
        string[] nombres = new string[0];
        byte[] edades = new byte[0];
        int pos = 0;

        public void insertar()
        {
            string seguir;
            do
            {
                Array.Resize(ref nombres, nombres.Length + 1);
                Array.Resize(ref edades, edades.Length + 1);
                Console.Write("\nIngrese nombre: ");
                nombres[pos] = Console.ReadLine();
                Console.Write("Ingrese edad: ");
                edades[pos] = byte.Parse(Console.ReadLine());
                pos++;



                while (true)
                {
                    Console.WriteLine("\nPara seguir registrando (s/n): ");
                    seguir = Console.ReadLine().ToLower();
                    if (seguir == "s" || seguir == "n") break;
                    else Console.WriteLine("Opción incorrecta\n");
                }
            } while (seguir == "s");
        }

        public void mostrar()
        {
            Console.WriteLine("\nPOS\tNOMBRE\tEDAD");
            for (int i = 0; i < nombres.Length; i++)
            {
                Console.WriteLine($"{i}\t{nombres[i]}\t{edades[i]}");
            }
        }

        public int buscar(string nom)
        {
            int indice = -1;
            for (int i = 0; i < nombres.Length; i++)
            {
                if (nom == nombres[i])
                    indice = i;
            }
            return indice;
        }

        public void modificar()
        {
            Console.Write("\nIngrese nombre a modificar: ");
            string nom = Console.ReadLine();

            int indice = buscar(nom);

            if (indice != -1)
            {
                Console.Write("\nIngrese el nuevo nombre: ");
                nombres[indice] = nom;
                Console.Write("Ingrese la nueva edad: ");
                edades[indice] = byte.Parse(Console.ReadLine());
            }
            else Console.WriteLine("\nNo existe");
        }

        public void eliminar()
        {
            Console.Write("\nIngrese nombre a eliminar: ");
            string nom = Console.ReadLine();

            int indice = buscar(nom);

            if (indice != -1)
            {
                for (int i = indice; i < nombres.Length - 1; i++) //se puede usar los nombres o edades, porque los 2 arreglos tienen los mismo tamaños en el arreglo
                {
                    nombres[i] = nombres[i + 1];
                    edades[i] = edades[i + 1];
                }
                Array.Resize(ref nombres, nombres.Length - 1);
                Array.Resize(ref edades, edades.Length - 1);
            }
            else Console.WriteLine("\nNo existe");
        }

        public void ordenar()
        {
            for (int i = 0; i < nombres.Length - 1; i++)
            {
                for (int j = 0; j < nombres.Length - 1; j++)
                {
                    if (string.Compare(nombres[i], nombres[i + 1]) > 0)
                    {
                        string temp = nombres[i];
                        nombres[i] = nombres[i + 1];
                        nombres[i + 1] = temp;

                        byte temp2 = edades[i];
                        edades[i] = edades[i + 1];
                        edades[i + 1] = temp2;
                    }
                }
            }
        }
    }
}
