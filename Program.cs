using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exemplo_cores
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //1° Passo//
            string cor;

            //2° Passo-entrada//
            Console.WriteLine("Digite uma cor em ingles:");
            cor = Console.ReadLine();



            {
                switch (cor.ToUpper())
                {
                    case "GREEN":
                        Console.Write("A cor digitada em PT-BE é VERDE");
                        break;

                    case "BLUE":
                        Console.Write("A cor digitada em PT-BE é AZUL");
                        break;

                    case "RED":
                        Console.Write("A cor digitada em PT-BE é VERMELHO");
                        break;
                    case "YELLOW":
                        Console.Write("A cor digitada em PT-BE é AMARELO");
                        break;

                    default:
                        Console.Write("Cor nao identificada");
                        break;
                }
            }
        }

    }
}