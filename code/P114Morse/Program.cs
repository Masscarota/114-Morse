using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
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


                Console.Write("Veuillez entrer votre choix : ");

                string userchoice = Console.ReadLine();

                bool isInvalidCharacter = true;


                if (userchoice == "1")
                {
                    choix = false;
                    Console.Clear();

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
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'B')
                            {
                                Console.Write("-... ");
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'C')
                            {
                                Console.Write("-.-. ");
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'D')
                            {
                                Console.Write("-.. ");
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'E')
                            {
                                Console.Write(". ");
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'F')
                            {
                                Console.Write("..-. ");
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'G')
                            {
                                Console.Write("--. ");
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'H')
                            {
                                Console.Write(".... ");
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'I')
                            {
                                Console.Write(".. ");
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'J')
                            {
                                Console.Write(".--- ");
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'K')
                            {
                                Console.Write("-.- ");
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'L')
                            {
                                Console.Write(".-.. ");
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'M')
                            {
                                Console.Write("-- ");
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'N')
                            {
                                Console.Write("-. ");
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'O')
                            {
                                Console.Write("--- ");
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'P')
                            {
                                Console.Write(".--. ");
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'Q')
                            {
                                Console.Write("--.- ");
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'R')
                            {
                                Console.Write(".-. ");
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'S')
                            {
                                Console.Write("... ");
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'T')
                            {
                                Console.Write("- ");
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'U')
                            {
                                Console.Write("..- ");
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'V')
                            {
                                Console.Write("...- ");
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'W')
                            {
                                Console.Write(".-- ");
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'X')
                            {
                                Console.Write("-..- ");
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'Y')
                            {
                                Console.Write("-.-- ");
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == 'Z')
                            {
                                Console.Write("--.. ");
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 300); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Console.Beep(800, 100); Thread.Sleep(100);
                                Thread.Sleep(200);
                                isInvalidCharacter = false;
                            }
                            else if (letter == ' ')
                            {
                                Console.Write("/");
                                Thread.Sleep(600);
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
                    Console.ReadKey();
                    break;
                }
                else if (userchoice == "2")
                {
                    choix = false;
                    Console.Clear();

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
                        string ChoiceBase = Console.ReadLine();

                        if (ChoiceBase == "1")
                        {
                            bonchoix2 = false;
                            bool validDecimal = false;

                            while (!validDecimal)
                            {
                                Console.Write("Entrez un nombre décimal : ");
                                string input = Console.ReadLine();

                                if (int.TryParse(input, out int decimalNumber))
                                {
                                    // Conversion décimal -> binaire (divisions successives par 2)
                                    string binary = "";
                                    long temp = Math.Abs((long)decimalNumber);

                                    if (temp == 0)
                                    {
                                        binary = "0";
                                    }
                                    else
                                    {
                                        while (temp > 0)
                                        {
                                            binary = (temp % 2) + binary;
                                            temp = temp / 2;
                                        }

                                        if (decimalNumber < 0)
                                        {
                                            binary = "-" + binary;
                                        }
                                    }

                                    Console.WriteLine($"Le nombre {decimalNumber} en binaire est : {binary}");
                                    validDecimal = true;
                                }
                                else
                                {
                                    Console.WriteLine("Erreur : veuillez entrer un entier valide.");
                                }
                            }

                            Console.ReadKey();
                        }
                        else if (ChoiceBase == "2")
                        {
                            bonchoix2 = false;
                            bool validBinary = false;

                            while (!validBinary)
                            {
                                Console.Write("Entrez un nombre binaire : ");
                                string binaryInput = Console.ReadLine();


                                if (!string.IsNullOrEmpty(binaryInput) && binaryInput.All(c => c == '0' || c == '1'))
                                {
                                    try
                                    {
                                        // Conversion binaire -> décimal (on multiplie par 2 à chaque chiffre)
                                        int decimalNumber = 0;
                                        foreach (char c in binaryInput)
                                        {
                                            checked
                                            {
                                                decimalNumber = decimalNumber * 2 + (c - '0');
                                            }
                                        }

                                        Console.WriteLine($"Le nombre binaire {binaryInput} en décimal est : {decimalNumber}");
                                        validBinary = true;
                                    }
                                    catch
                                    {
                                        Console.WriteLine("Erreur : conversion impossible.");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Erreur : veuillez entrer un nombre binaire valide (composé uniquement de 0 et 1).");
                                }
                            }

                            Console.ReadKey();


                        }
                        else if (ChoiceBase == "3")
                        {
                            bonchoix2 = false;
                            bool validBinary = false;

                            while (!validBinary)
                            {
                                Console.Write("Entrez un nombre binaire : ");
                                string binaryInput = Console.ReadLine();


                                if (!string.IsNullOrEmpty(binaryInput) && binaryInput.All(c => c == '0' || c == '1'))
                                {
                                    try
                                    {
                                        // Binaire -> décimal (à la main)
                                        int decimalNumber = 0;
                                        foreach (char c in binaryInput)
                                        {
                                            checked
                                            {
                                                decimalNumber = decimalNumber * 2 + (c - '0');
                                            }
                                        }

                                        // Décimal -> octal (divisions successives par 8)
                                        string octalNumber = "";
                                        int temp = decimalNumber;

                                        if (temp == 0)
                                        {
                                            octalNumber = "0";
                                        }
                                        else
                                        {
                                            while (temp > 0)
                                            {
                                                octalNumber = (temp % 8) + octalNumber;
                                                temp = temp / 8;
                                            }
                                        }

                                        Console.WriteLine($"Le nombre binaire {binaryInput} en octal est : {octalNumber}");
                                        validBinary = true;
                                    }
                                    catch
                                    {
                                        Console.WriteLine("Erreur : conversion impossible.");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Erreur : veuillez entrer un nombre binaire valide (composé uniquement de 0 et 1).");
                                }
                            }

                            Console.ReadKey();
                        }
                        else if (ChoiceBase == "4")
                        {
                            bonchoix2 = false;
                            bool validOctal = false;

                            while (!validOctal)
                            {
                                Console.Write("Entrez un nombre octal : ");
                                string octalInput = Console.ReadLine();


                                if (!string.IsNullOrEmpty(octalInput) && octalInput.All(c => c >= '0' && c <= '7'))
                                {
                                    try
                                    {
                                        // Octal -> décimal (on multiplie par 8 à chaque chiffre)
                                        int decimalNumber = 0;
                                        foreach (char c in octalInput)
                                        {
                                            checked
                                            {
                                                decimalNumber = decimalNumber * 8 + (c - '0');
                                            }
                                        }

                                        // Décimal -> binaire (divisions successives par 2)
                                        string binaryNumber = "";
                                        int temp = decimalNumber;

                                        if (temp == 0)
                                        {
                                            binaryNumber = "0";
                                        }
                                        else
                                        {
                                            while (temp > 0)
                                            {
                                                binaryNumber = (temp % 2) + binaryNumber;
                                                temp = temp / 2;
                                            }
                                        }

                                        Console.WriteLine($"Le nombre octal {octalInput} en binaire est : {binaryNumber}");
                                        validOctal = true;
                                    }
                                    catch
                                    {
                                        Console.WriteLine("Erreur : conversion impossible.");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Erreur : veuillez entrer un nombre octal valide (chiffres de 0 à 7 uniquement).");
                                }
                            }

                            Console.ReadKey();
                        }
                        else
                        {
                            Console.Clear();
                            bonchoix2 = true;
                            Console.WriteLine("Choix inéxistant");
                            Console.WriteLine(" ");
                        }

                    }

                }
                else
                {

                    choix = true;
                    Console.Clear();
                    Console.WriteLine("Choix inéxistant");
                    Console.WriteLine("");
                }
            }

        }
    }
}