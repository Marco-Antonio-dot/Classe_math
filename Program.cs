using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classe_math
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
         
                try
            {   
                Console.WriteLine("Enter the first number:");
                int a = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the second number:");
                int b = int.Parse(Console.ReadLine());

                Console.WriteLine("A soma é: " + Somme(a, b));
                Console.WriteLine("O produto é: " + Produit(a, b));
                Console.WriteLine("A divisão é: " + Quotient(a, b));

                

            }
            catch (FormatException ex)
            {
                Console.WriteLine("Input format error: " + ex.Message);
               
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Division error: " + ex.Message);
            } 
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine("Argument error: " + ex.Message);

            } 
            finally
            {
                Console.WriteLine("\n End of the program, press any key to exit...");
                Console.ReadLine();
            }

        }//end main

        static int Somme(int a, int b)
        {
            return a + b;

            
        }
         static int Produit(int a, int b)
        {
            return a * b;
        }
         static int Difference(int a, int b)
        {
            return a - b;
        }
         static double Quotient(int a, int b)
        {
            if (b != 0)
                return (double)a / b;
            else
                throw new DivideByZeroException("Cannot divide by zero.");
          
        }
         static double Puissance(int a, int b)
        {
            return Math.Pow(a, b);
        }
         static double RacineCarree(int a)
        {
            if (a >= 0)
                return Math.Sqrt(a);
            else
                throw new ArgumentOutOfRangeException("Cannot calculate the square root of a negative number.");
        }
         static double Logarithme(int a)
        {
            if (a > 0)
                return Math.Log(a);
            else
                throw new ArgumentOutOfRangeException("Cannot calculate the logarithm of zero or a negative number.");
        }
         static double Sinus(double angle)
        {
            return Math.Sin(angle);
        }
         static double Cosinus(double angle)
        {
            return Math.Cos(angle);
        }
         static double Tangente(double angle)
        {
            return Math.Tan(angle);
        }

    }//end class


}//end namespace
