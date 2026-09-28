
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P114Morse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool choix = true;
            while (choix == true)
            {
                Console.WriteLine("=== Couteau Suisse - Utilitaires ===");
                Console.WriteLine("1. Convertir du texte en code Morse");
                Console.WriteLine("2. Convertir des nombres entre différentes bases (Décimal <> Binaire <> Octal)");
                Console.WriteLine("3. Sténographie");

                Console.Write("Veuillez entrer votre choix : ");

                string userchoice = Console.ReadLine();
                
                bool isInvalidCharacter = true;


                if (userchoice == "1")
                {
                    while (isInvalidCharacter == true)
                    {
                        Console.WriteLine(" ");
                        Console.WriteLine("=== Convertisseur de texte en code Morse ===");
                        Console.WriteLine("Entrez un mot ou une phrase(sans accents, lettres A - Z)  :");

                        String usertext = Console.ReadLine();
                        string usertext_majuscule = usertext.ToUpper();

                        Console.WriteLine("Résultat en Morse :");

                        foreach (char letter in usertext_majuscule)
                        {
                            if (letter == 'A')
                            {
                                Console.Write(".- ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'B')
                            {
                                Console.Write("-... ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'C')
                            {
                                Console.Write("-.-. ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'D')
                            {
                                Console.Write("-.. ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'E')
                            {
                                Console.Write(". ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'F')
                            {
                                Console.Write("..-. ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'G')
                            {
                                Console.Write("--. ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'H')
                            {
                                Console.Write(".... ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'I')
                            {
                                Console.Write(".. ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'J')
                            {
                                Console.Write(".--- ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'K')
                            {
                                Console.Write("-.- ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'L')
                            {
                                Console.Write(".-.. ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'M')
                            {
                                Console.Write("-- ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'N')
                            {
                                Console.Write("-. ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'O')
                            {
                                Console.Write("--- ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'P')
                            {
                                Console.Write(".--. ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'Q')
                            {
                                Console.Write("--.- ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'R')
                            {
                                Console.Write(".-. ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'S')
                            {
                                Console.Write("... ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'T')
                            {
                                Console.Write("- ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'U')
                            {
                                Console.Write("..- ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'V')
                            {
                                Console.Write("...- ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'W')
                            {
                                Console.Write("-..- ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'X')
                            {
                                Console.Write("-..- ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'Y')
                            {
                                Console.Write("-.-- ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'Z')
                            {
                                Console.Write("--.. ");
                                isInvalidCharacter = false;
                            }
                            else if (letter == ' ')
                            {
                                Console.Write("/");
                                isInvalidCharacter = false;
                            }
                            else
                            {

                                ConsoleColor save = Console.ForegroundColor;
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.Write("#");
                                Console.ForegroundColor = save;
                                isInvalidCharacter = true;

                            }
                        }
                    }
                    break;
                }
                if (userchoice == "2")
                {
                    bool bonchoix2 = true;
                    while (bonchoix2 == true)
                    {
                        Console.WriteLine("=== Convertisseur de bases ===");
                        Console.WriteLine("1. Décimal > Binaire");
                        Console.WriteLine("2. Binaire > Décimal");
                        Console.WriteLine("3. Binaire > Octal");
                        Console.WriteLine("4. Octal > Binaire");
                        Console.WriteLine(" ");

                        Console.Write("Veuillez entrer votre choix : ");
                        Console.WriteLine(" ");
                        String choixbases = Console.ReadLine();
                        if (choixbases == "1")
                        {

                        }
                        if (choixbases == "2")
                        {

                        }
                        if (choixbases == "3")
                        {

                        }
                        if (choixbases == "4")
                        {

                        }
                        else
                        {
                            Console.WriteLine("Choix inéxistant");
                            Console.WriteLine(" ");
                            bonchoix2 = true;
                        }

                    }

                }
                if (userchoice == "3")
                {

                }
                else
                {
                    Console.WriteLine("Choix inéxistant");
                    Console.WriteLine("");
                    choix = true;
                    Console.Clear();
                }
            }

            

            
            
        }
    }
}

