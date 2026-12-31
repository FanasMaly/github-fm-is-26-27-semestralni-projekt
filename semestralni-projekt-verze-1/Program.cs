// jako první si připravíme smyčku pro opakování programu
Console.Clear();

// celkové součty musí být deklarované PŘED smyčkou, aby se při opakování programu nenulovaly
decimal totalIncome = 0;
decimal totalExpenses = 0;

// jednorozměrné pole s názvy kategorií výdajů (nemění se, proto ho máme před smyčkou)
string[] categories = { "Jídlo", "Doprava", "Bydlení", "Zábava", "Oblečení", "Ostatní" };

string again ="a";
//.ToLower() převede vstup na malá písmena, takže program bude pokračovat při zadávání "a" tak i "A".
while(again.ToLower() == "a")
{
    Console.WriteLine();
    Console.Clear();
    Console.WriteLine("**********************************************");
    Console.WriteLine("******* Správce osobních financí *************");
    Console.WriteLine("**********************************************");
    Console.WriteLine("************** František Malý ****************");
    Console.WriteLine("**********************************************");
    Console.WriteLine("**********************************************");

    // aktuální stav financí
    Console.WriteLine($"Příjmy: {totalIncome} Kč; Výdaje: {totalExpenses} Kč; Zůstatek: {totalIncome - totalExpenses} Kč");
    Console.WriteLine();

    // menu - výběr typu transakce
    Console.WriteLine("1. Přidat příjem");
    Console.WriteLine("2. Přidat výdaj");
    Console.Write("Vyberte možnost (1-2):");
    int choice;
    while(!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 2)
    {
        Console.Write("Neplatná volba! Zadejte 1 nebo 2:");
    }
    Console.WriteLine();


    // kategorii vybíráme jen u výdaje, příjem zatím kategorii nemá
    int category = 0;
    if(choice == 2)
    {
        // výpis kategorií pomocí cyklu for
        Console.WriteLine("Kategorie výdajů:");
        for(int i = 0; i < categories.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {categories[i]}");
        }

        //vstup kategorie (číslo musí být v rozsahu 1 až počet kategorií)
        Console.Write($"Vyberte kategorii (1-{categories.Length}):");
        while(!int.TryParse(Console.ReadLine(), out category) || category < 1 || category > categories.Length)
        {
            Console.Write($"Neplatná volba! Zadejte číslo od 1 do {categories.Length}:");
        }
    }


    //vstup částky (musí být kladné číslo)
    Console.Write("Zadejte částku v Kč:");
    decimal amount;
    while(!decimal.TryParse(Console.ReadLine(), out amount) || amount <= 0)
    {
        Console.Write("Nezadali jste kladné číslo! Zadejte částku znovu:");
    }


    //Jádro algoritmu

    // přičtení částky k příslušnému součtu
    if(choice == 1)
    {
        totalIncome += amount;
    }
    else
    {
        totalExpenses += amount;
    }

    // Konec jádra algoritmu


    //Rekapitulace zadané transakce
    Console.WriteLine();
    Console.WriteLine("==============================");

    if(choice == 1)
    {
        Console.WriteLine($"Přidán příjem: {amount} Kč;");
    }
    else
    {
        // kategorie je číslovaná od 1, pole se indexuje od 0, proto "category - 1"
        Console.WriteLine($"Přidán výdaj: {amount} Kč; Kategorie: {categories[category - 1]};");
    }

    Console.WriteLine($"Příjmy: {totalIncome} Kč; Výdaje: {totalExpenses} Kč; Zůstatek: {totalIncome - totalExpenses} Kč");
    Console.WriteLine("==============================");
    Console.WriteLine();


     //dotaz směrem k uživateli na opkování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stisknete klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakoukoli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu?");
    again = Console.ReadLine() ?? "";



}