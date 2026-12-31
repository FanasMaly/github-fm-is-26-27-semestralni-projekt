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
    Console.WriteLine("**********************************************");
    Console.WriteLine("******* Správce osobních financí *************");
    Console.WriteLine("**********************************************");
    Console.WriteLine("************** František Malý ****************");
    Console.WriteLine("**********************************************");
    Console.WriteLine("**********************************************");

    // aktuální stav financí
    Console.WriteLine($"Příjmy: {totalIncome} Kč; Výdaje: {totalExpenses} Kč; Zůstatek: {totalIncome - totalExpenses} Kč");
    Console.WriteLine();

    // menu - výběr akce
    Console.WriteLine("1. Přidat příjem");
    Console.WriteLine("2. Přidat výdaj");
    Console.WriteLine("3. Zobrazit historii transakcí");
    Console.Write("Vyberte možnost (1-3):");
    int choice;
    while(!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 3)
    {
        Console.Write("Neplatná volba! Zadejte číslo od 1 do 3:");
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
                    Console.WriteLine($"{i + 1}. Příjem +{histAmount[i]} Kč");
                }
                else
                {
                    Console.WriteLine($"{i + 1}. Výdaj  -{histAmount[i]} Kč ({categories[histCategory[i]]})");
                }
            }
        }
        Console.WriteLine("==============================");
    }
    else if(histCount >= histAmount.Length)
    {
        // pole je plné, další transakci už nelze zapsat
        Console.WriteLine($"Historie je plná ({histAmount.Length} transakcí), další transakci nelze přidat.");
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
            Console.WriteLine($"Přidán příjem: {amount} Kč;");
        }
        else
        {
            Console.WriteLine($"Přidán výdaj: {amount} Kč; Kategorie: {categories[category - 1]};");
        }

        Console.WriteLine($"Příjmy: {totalIncome} Kč; Výdaje: {totalExpenses} Kč; Zůstatek: {totalIncome - totalExpenses} Kč");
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