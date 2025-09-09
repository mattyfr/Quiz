int a = 0;
int antalRätt = 0;
static int fråga(string fråga, string svar1, string svar2, string svar3, string rättSvar)
{
    string gissning = "";
    Console.WriteLine($"{fråga} \n 1. {svar1} \n 2. {svar2} \n 3, {svar3}");
    gissning = Console.ReadLine();
    if (gissning == rättSvar)
    {
        Console.WriteLine("Rätt svar");
        return 1;
    }
    else
    {
        Console.WriteLine("Fel svar");
        return 0;
    }
}

while (a == 0)
{
    antalRätt += fråga("När startade Hypixel skyblock", "2019", "2020", "2021", "2");
    antalRätt += fråga("Vad är Hypixel högsta player count", "216k", "256k", "271k", "1");
    antalRätt += fråga("Vilket är det bästa vapnet i Hypixel skyblock", "Terminator", "giant's sword", "hyperion", "1");
    a += 1;
}
if (a == 1)
{
    if (antalRätt == 0)
    {
        Console.WriteLine("Du fick tyvärr inga rätt");
    }
    else if (antalRätt == 1)
    {
        Console.WriteLine("Du fick ett rätt. Bättre lycka nästa gång");
    }
    else if (antalRätt == 2)
    {
        Console.WriteLine("2/3 bra jobbat");
    }
    else
    {
        Console.WriteLine("Alla rätt bra jobbat!!!");
    }
}
else
{
    
}

Console.ReadLine();
