// jako první si připravíme smyčku pro opakování programu
Console.Clear();

// celkové součty musí být deklarované PŘED smyčkou, aby se při opakování programu nenulovaly
decimal totalIncome = 0;
decimal totalExpenses = 0;

// jednorozměrné pole s názvy kategorií výdajů (nemění se, proto ho máme před smyčkou)
string[] categories = { "Jídlo", "Doprava", "Bydlení", "Zábava", "Oblečení", "Ostatní" };

// historie transakcí - tři pole stejné délky, stejný index = jedna transakce
// pole mají pevnou velikost, proto si zároveň hlídáme počet zapsaných transakcí
bool[] histIsIncome = new bool[100];   // true = příjem, false = výdaj
int[] histCategory = new int[100];     // index kategorie (u příjmu -1)
decimal[] histAmount = new decimal[100]; // částka transakce
int histCount = 0;                     // kolik transakcí je zatím zapsáno

string again ="a";
//.ToLower() převede vstup na malá písmena, takže program bude pokračovat při zadávání "a" tak i "A".
while(again.ToLower() == "a")
{
    Console.WriteLine();
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("**********************************************");
    Console.WriteLine("******* Správce osobních financí *************");
    Console.WriteLine("**********************************************");
    Console.WriteLine("************** František Malý ****************");
    Console.WriteLine("**********************************************");
    Console.WriteLine("**********************************************");
    Console.ResetColor();

    // aktuální stav financí - zelený, pokud je zůstatek kladný nebo nulový, jinak červený
    if(totalIncome - totalExpenses >= 0)
    {
        Console.ForegroundColor = ConsoleColor.Green;
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
    }
    Console.WriteLine($"Příjmy: {totalIncome} Kč; Výdaje: {totalExpenses} Kč; Zůstatek: {totalIncome - totalExpenses} Kč");
    Console.ResetColor();
    Console.WriteLine();

    // menu - výběr akce
    Console.WriteLine("1. Přidat příjem");
    Console.WriteLine("2. Přidat výdaj");
    Console.WriteLine("3. Zobrazit historii transakcí");
    Console.WriteLine("4. Zobrazit výdaje podle kategorií");
    Console.Write("Vyberte možnost (1-4):");
    int choice;
    while(!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 4)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("Neplatná volba! Zadejte číslo od 1 do 4:");
        Console.ResetColor();
    }
    Console.WriteLine();


    if(choice == 3)
    {
        // výpis historie
        Console.WriteLine("==============================");
        Console.WriteLine("Historie transakcí:");

        if(histCount == 0)
        {
            Console.WriteLine("Zatím nejsou zadané žádné transakce.");
        }
        else
        {
            // projdeme jen zapsané transakce (histCount), ne celé pole
            for(int i = 0; i < histCount; i++)
            {
                if(histIsIncome[i])
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"{i + 1}. Příjem +{histAmount[i]} Kč");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"{i + 1}. Výdaj  -{histAmount[i]} Kč ({categories[histCategory[i]]})");
                }
                Console.ResetColor();
            }
        }
        Console.WriteLine("==============================");
    }
    else if(choice == 4)
    {
        // součty výdajů podle kategorií - počítáme je z historie
        // pole categorySums má stejnou délku jako pole categories, stejný index = stejná kategorie
        decimal[] categorySums = new decimal[categories.Length];
        for(int i = 0; i < histCount; i++)
        {
            // do součtu patří jen výdaje (příjem má kategorii -1 a do pole by se nevešel)
            if(!histIsIncome[i])
            {
                categorySums[histCategory[i]] += histAmount[i];
            }
        }

        Console.WriteLine("==============================");
        Console.WriteLine("Výdaje podle kategorií:");
        for(int c = 0; c < categories.Length; c++)
        {
            // kategorie s nějakými výdaji zvýrazníme červeně
            if(categorySums[c] > 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
            Console.WriteLine($"{categories[c].PadRight(10)} {categorySums[c]} Kč");
            Console.ResetColor();
        }
        Console.WriteLine("------------------------------");
        Console.WriteLine($"Celkem     {totalExpenses} Kč");
        Console.WriteLine("==============================");
    }
    else if(histCount >= histAmount.Length)
    {
        // pole je plné, další transakci už nelze zapsat
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Historie je plná ({histAmount.Length} transakcí), další transakci nelze přidat.");
        Console.ResetColor();
    }
    else
    {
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
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write($"Neplatná volba! Zadejte číslo od 1 do {categories.Length}:");
                Console.ResetColor();
            }
        }


        //vstup částky (musí být kladné číslo)
        Console.Write("Zadejte částku v Kč:");
        decimal amount;
        while(!decimal.TryParse(Console.ReadLine(), out amount) || amount <= 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Nezadali jste kladné číslo! Zadejte částku znovu:");
            Console.ResetColor();
        }


        //Jádro algoritmu

        // přičtení částky k příslušnému součtu a zápis do historie
        histAmount[histCount] = amount;
        if(choice == 1)
        {
            totalIncome += amount;
            histIsIncome[histCount] = true;
            histCategory[histCount] = -1;
        }
        else
        {
            totalExpenses += amount;
            histIsIncome[histCount] = false;
            // kategorie je číslovaná od 1, pole se indexuje od 0, proto "category - 1"
            histCategory[histCount] = category - 1;
        }
        histCount++; // další transakce se zapíše na další volné místo

        // Konec jádra algoritmu


        //Rekapitulace zadané transakce
        Console.WriteLine();
        Console.WriteLine("==============================");

        if(choice == 1)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Přidán příjem: {amount} Kč;");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Přidán výdaj: {amount} Kč; Kategorie: {categories[category - 1]};");
        }
        Console.ResetColor();

        // stav financí po přidání transakce
        if(totalIncome - totalExpenses >= 0)
        {
            Console.ForegroundColor = ConsoleColor.Green;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }
        Console.WriteLine($"Příjmy: {totalIncome} Kč; Výdaje: {totalExpenses} Kč; Zůstatek: {totalIncome - totalExpenses} Kč");
        Console.ResetColor();
        Console.WriteLine("==============================");
        Console.WriteLine();
    }


     //dotaz směrem k uživateli na opkování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stisknete klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakoukoli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu?");
    again = Console.ReadLine() ?? "";



}