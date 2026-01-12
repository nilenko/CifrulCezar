using System;

class Program
{
    static string Criptare(string text)
    {
        char[] rezultat = text.ToCharArray();

        for (int i = 0; i < rezultat.Length; i++)
        {
            char c = rezultat[i];

            if (c >= 'a' && c <= 'z')
                rezultat[i] = (char)('a' + (c - 'a' + 3) % 26);
            else if (c >= 'A' && c <= 'Z')
                rezultat[i] = (char)('A' + (c - 'A' + 3) % 26);
        }

        return new string(rezultat);
    }

    static string Decriptare(string text)
    {
        char[] rezultat = text.ToCharArray();

        for (int i = 0; i < rezultat.Length; i++)
        {
            char c = rezultat[i];

            if (c >= 'a' && c <= 'z')
                rezultat[i] = (char)('a' + (c - 'a' - 3 + 26) % 26);
            else if (c >= 'A' && c <= 'Z')
                rezultat[i] = (char)('A' + (c - 'A' - 3 + 26) % 26);
        }

        return new string(rezultat);
    }

    static void Criptanaliza(string text)
    {
        for (int k = 1; k <= 25; k++)
        {
            char[] rezultat = text.ToCharArray();

            for (int i = 0; i < rezultat.Length; i++)
            {
                char c = rezultat[i];

                if (c >= 'a' && c <= 'z')
                    rezultat[i] = (char)('a' + (c - 'a' - k + 26) % 26);
                else if (c >= 'A' && c <= 'Z')
                    rezultat[i] = (char)('A' + (c - 'A' - k + 26) % 26);
            }

            Console.WriteLine("Cheie k = " + k + " : " + new string(rezultat));
        }
    }

    static void Main()
    {
        Console.WriteLine("Introduceti textul si apasati enter:");
        string text = Console.ReadLine();
        /*
          Micul Print este povestea unui baiat venit de pe o planeta mica, care calatoreste prin 
          Univers si intalneste diferite personaje simbolice. Prin experientele sale, el descopera 
          importanta prieteniei, a responsabilitatii si a lucrurilor esentiale, care nu pot fi 
          vazute cu ochii. Povestea este relatata prin intalnirea sa cu un pilot prabusit in desert.
        */

        Console.WriteLine("\nText criptat:");
        string criptat = Criptare(text);
        Console.WriteLine(criptat);

        Console.WriteLine("\nText decriptat:");
        Console.WriteLine(Decriptare(criptat));

        Console.WriteLine("\nCriptanaliza (forta bruta):");
        Criptanaliza(criptat);
    }
}

