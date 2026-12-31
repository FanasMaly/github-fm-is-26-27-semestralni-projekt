// jako první si připravíme smyčku pro opakování programu
Console.Clear();
string again ="a";
//.ToLower() převede vstup na malá písmena, takže program bude pokračovat při zadávání "a" tak i "A".
while(again.ToLower() == "a")
{
    Console.WriteLine();
    Console.Clear();
    Console.WriteLine("**********************************************");
    Console.WriteLine("********* Správce osobních financí ***********");
    Console.WriteLine("**********************************************");
    Console.WriteLine("************** František Malý ****************");
    Console.WriteLine("**********************************************");
    Console.WriteLine("**********************************************");

    // jednorozměrné pole s názvy kategorií výdajů
    string[] categories = { "Jídlo", "Doprava", "Bydlení", "Zábava", "Oblečení", "Ostatní" };

    // výpis kategorií pomocí cyklu for
    Console.WriteLine("Kategorie výdajů:");
    for(int i = 0; i < categories.Length; i++)
    {
        Console.WriteLine($"{i + 1}. {categories[i]}");
    }

   
    //vstup kategorie
    Console.Write($"Vyberte kategorii (1-{categories.Length}):");
    int category;
    while(!int.TryParse(Console.ReadLine(), out category) || category < 1 || category > categories.Length)
    {
        Console.Write($"Neplatná volba! Zadejte číslo od 1 do {categories.Length}:");
    }
 //vstup částky výdaje (musí být kladné číslo)
    Console.Write("Zadejte částku výdaje v Kč:");
    decimal amount;
    while(!decimal.TryParse(Console.ReadLine(), out amount) || amount <= 0)
    {
        Console.Write("Nezadali jste kladné číslo! Zadejte částku znovu:");
    }


    //Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine("==============================");

    //Výpis zadaných hodnot do jednoho řádku
    // kategorie je číslovaná od 1, pole se indexuje od 0, proto "category - 1"
    Console.WriteLine($"Kategorie: {categories[category - 1]}; Částka: {amount} Kč;");

    Console.WriteLine("==============================");
    Console.WriteLine();


    //Jádro algoritmu

    // sem v dalších krocích doplníme příjmy, součty a historii

    // Konec jádra algoritmu


     //dotaz směrem k uživateli na opkování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stisknete klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakoukoli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu?");
    again = Console.ReadLine() ?? "";



}
