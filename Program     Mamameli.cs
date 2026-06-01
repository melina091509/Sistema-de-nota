using System;

namespace sistema_de_Registro_de_notas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {

                Console.Write("Ingrese su nombre: ");
                string nombre = Console.ReadLine();

                Console.Write("Ingrese su edad: ");
                int edad = int.Parse(Console.ReadLine());

                Console.Write("Ingrese su nota: ");
                double nota = double.Parse(Console.ReadLine());

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    throw new Exception("El nombre no puede estar vacío");
                }

                if (edad < 10 || edad > 100)
                {
                    throw new Exception("La edad debe estar entre 10 y 100");
                }

                if (nota < 0 || nota > 100)
                {
                    throw new Exception("La nota debe estar entre 0 y 100");
                }


                if (nota >= 70)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Felicidades " + nombre + ", aprobaste con " + nota);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Lo siento " + nombre + ", reprobaste con " + nota);
                }

                Console.ResetColor();
            }
            catch (FormatException)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Debes ingresar valores numéricos válidos");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Advertencia: " + ex.Message);
            }
            finally
            {
                Console.ResetColor();
                Console.WriteLine("Proceso finalizado");
            }

            Console.ReadKey();
        }
    }
}