
using System.Runtime.CompilerServices;

Console.WriteLine("Välkommen vågar du på dig denna åktur på Gröna Lund? (Du svarar bara med Ja/Nej)");

String name = Console.ReadLine();

if (name == "Nej")
{
    Console.WriteLine("Du går bort från åkturen och går hem.");
}

if (name == "Ja")
{
    Console.WriteLine("Du går in på berg och dalbanan MONSTER");
    Console.WriteLine("Du närmar dig din tur, är du säker på att du vågar?");
    string vågar = Console.ReadLine();
    if (vågar == "Nej")
    {
        Console.WriteLine("Du Lämnar attraktionen och går");
    }
    if (vågar == "Ja")
        {
            Console.WriteLine("Du sätter dig i berg och dalbanan MONSTER");
            Console.WriteLine("Vill du sätta på säkerhetsbältet?");
            string bälte = Console.ReadLine();
        if (bälte == "Nej")
        {
            Console.WriteLine("Du sätter inte på dig säkerhetsbälte. Och säkerhetsbygeln går upp så flyger du av berg och dalbanan : / ");
            }
            if (bälte == "Ja")
            {
                Console.WriteLine("Vill du sätta på säkerhetsbygeln?");
                string bygel = Console.ReadLine();
            if (bygel == "Nej")
            {
                Console.WriteLine("Du sätter inte på säkerhetsbygeln och du blir utkastad.");
                }
                if (bygel == "ja")
                {
                    Console.WriteLine("Du åker MONSTER och har det roligt!");
                }
            }

        }
    
}
Console.ReadLine();
