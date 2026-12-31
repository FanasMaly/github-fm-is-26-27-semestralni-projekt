
using System.Globalization; // potřebujeme pro CultureInfo a NumberStyles (zápis a čtení čísel ze souboru)
 
// Správce osobních financí a rozpočtu - ETAPA 2, krok 2
// Vylepšení: data se ukládají do souboru finance.txt a po spuštění programu se znovu načtou.
// U každé transakce se navíc automaticky uloží datum (využijeme ho u měsíčního limitu).
 
// jako první si připravíme smyčku pro opakování programu
Console.Clear();
 
// název souboru, do kterého se data ukládají (vznikne ve složce, odkud se program spouští)
const string fileName = "finance.txt";
 
// celkové součty musí být deklarované PŘED smyčkou, aby se při opakování programu nenulovaly
decimal totalIncome = 0;
decimal totalExpenses = 0;
 
// jednorozměrná pole s názvy kategorií (nemění se, proto je máme před smyčkou)
string[] categories = { "Jídlo", "Doprava", "Bydlení", "Zábava", "Oblečení", "Ostatní" };
string[] incomeCategories = { "Výplata", "Brigáda", "Kapesné", "Dárek", "Ostatní" };
 
// historie transakcí - čtyři pole stejné délky, stejný index = jedna transakce
// pole mají pevnou velikost, proto si zároveň hlídáme počet zapsaných transakcí
bool[] histIsIncome = new bool[100];   // true = příjem, false = výdaj
int[] histCategory = new int[100];     // index kategorie (v poli incomeCategories nebo categories podle typu)
decimal[] histAmount = new decimal[100]; // částka transakce
DateTime[] histDate = new DateTime[100]; // datum transakce
int histCount = 0;                     // kolik transakcí je zatím zapsáno
 
// načtení uložených dat ze souboru (pokud soubor neexistuje, metoda vrátí 0)
histCount = LoadData(fileName, histIsIncome, histCategory, histAmount, histDate, incomeCategories.Length, categories.Length);
 
// celkové součty dopočítáme z načtené historie
for(int i = 0; i < histCount; i++)
{
    if(histIsIncome[i])
    {
        totalIncome += histAmount[i];
    }
    else
    {
        totalExpenses += histAmount[i];
    }
}
 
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
 
    // aktuální stav financí (výpis i barvu řeší vlastní metoda PrintBalance)
    PrintBalance(totalIncome, totalExpenses);
    Console.WriteLine();
 
    // menu - výběr akce
    Console.WriteLine("1. Přidat příjem");
    Console.WriteLine("2. Přidat výdaj");
    Console.WriteLine("3. Zobrazit historii transakcí");
    Console.WriteLine("4. Zobrazit výdaje podle kategorií");
    int choice = ReadInt("Vyberte možnost (1-4):", 1, 4);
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
                    Console.WriteLine($"{i + 1}. {histDate[i]:dd.MM.yyyy} Příjem +{histAmount[i]} Kč ({incomeCategories[histCategory[i]]})");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"{i + 1}. {histDate[i]:dd.MM.yyyy} Výdaj  -{histAmount[i]} Kč ({categories[histCategory[i]]})");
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
            // do součtu patří jen výdaje (příjmy mají kategorie z jiného pole)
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
        // podle typu transakce vybereme, ze kterého pole kategorií budeme nabízet
        string[] list;
        if(choice == 1)
        {
            list = incomeCategories;
            Console.WriteLine("Kategorie příjmů:");
        }
        else
        {
            list = categories;
            Console.WriteLine("Kategorie výdajů:");
        }
 
        // výpis kategorií pomocí cyklu for
        for(int i = 0; i < list.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {list[i]}");
        }
 
        //vstup kategorie a částky - kontrolu vstupu řeší vlastní metody
        // kategorie je číslovaná od 1, pole se indexuje od 0, proto "- 1"
        int category = ReadInt($"Vyberte kategorii (1-{list.Length}):", 1, list.Length) - 1;
        decimal amount = ReadAmount("Zadejte částku v Kč:");
 
 
        //Jádro algoritmu
 
        // přičtení částky k příslušnému součtu a zápis do historie
        histAmount[histCount] = amount;
        histCategory[histCount] = category;
        histDate[histCount] = DateTime.Now; // datum se zapíše automaticky
        if(choice == 1)
        {
            totalIncome += amount;
            histIsIncome[histCount] = true;
        }
        else
        {
            totalExpenses += amount;
            histIsIncome[histCount] = false;
        }
        histCount++; // další transakce se zapíše na další volné místo
 
        // po každé změně uložíme celou historii do souboru
        SaveData(fileName, histIsIncome, histCategory, histAmount, histDate, histCount);
 
        // Konec jádra algoritmu
 
 
        //Rekapitulace zadané transakce
        Console.WriteLine();
        Console.WriteLine("==============================");
 
        if(choice == 1)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Přidán příjem: {amount} Kč; Kategorie: {list[category]};");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Přidán výdaj: {amount} Kč; Kategorie: {list[category]};");
        }
        Console.ResetColor();
 
        // stav financí po přidání transakce
        PrintBalance(totalIncome, totalExpenses);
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
 
 
// ============================================================
//  Vlastní metody
//  Metoda je pojmenovaný kus kódu, který můžeme zavolat na více místech.
// ============================================================
 
// načte celé číslo v rozsahu min až max, dokud uživatel nezadá platnou hodnotu
int ReadInt(string text, int min, int max)
{
    int value;
    Console.Write(text);
    while(!int.TryParse(Console.ReadLine(), out value) || value < min || value > max)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write($"Neplatná volba! Zadejte celé číslo od {min} do {max}:");
        Console.ResetColor();
    }
    return value;
}
 
// načte kladnou částku (nejvýše 1 miliarda), dokud uživatel nezadá platnou hodnotu
decimal ReadAmount(string text)
{
    decimal value;
    Console.Write(text);
    while(!decimal.TryParse(Console.ReadLine(), out value) || value <= 0 || value > 1000000000)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("Nezadali jste kladné číslo (max. 1 miliarda)! Zadejte částku znovu:");
        Console.ResetColor();
    }
    return value;
}
 
// vypíše příjmy, výdaje a zůstatek; zelená = kladný nebo nulový zůstatek, červená = záporný
void PrintBalance(decimal income, decimal expenses)
{
    if(income - expenses >= 0)
    {
        Console.ForegroundColor = ConsoleColor.Green;
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
    }
    Console.WriteLine($"Příjmy: {income} Kč; Výdaje: {expenses} Kč; Zůstatek: {income - expenses} Kč");
    Console.ResetColor();
}
 
// uloží všechny zapsané transakce do textového souboru, jedna transakce = jeden řádek
// formát řádku:  typ;kategorie;částka;datum   například  1;0;5000;2026-12-31   (typ: 1 = příjem, 0 = výdaj)
// pole se do metody předávají odkazem, metoda je jen čte
void SaveData(string file, bool[] isIncome, int[] category, decimal[] amount, DateTime[] date, int count)
{
    string[] lines = new string[count];
    for(int i = 0; i < count; i++)
    {
        string type = "0";
        if(isIncome[i])
        {
            type = "1";
        }
        // InvariantCulture zajistí, že se desetinné číslo i datum zapíšou vždy stejně (bez ohledu na nastavení Windows)
        lines[i] = $"{type};{category[i]};{amount[i].ToString(CultureInfo.InvariantCulture)};{date[i].ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}";
    }
 
    // zápis do souboru může selhat (např. soubor je zamčený), proto try-catch, aby program nespadl
    try
    {
        File.WriteAllLines(file, lines);
    }
    catch(Exception)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Chyba: data se nepodařilo uložit do souboru!");
        Console.ResetColor();
    }
}
 
// načte transakce ze souboru do polí a vrátí počet načtených transakcí
// pole jsou předávaná odkazem, takže je metoda naplní přímo (změny se projeví i v hlavním programu)
// chybné řádky (špatný formát, neplatná kategorie, záporná částka...) se přeskočí
int LoadData(string file, bool[] isIncome, int[] category, decimal[] amount, DateTime[] date, int incomeCatCount, int expenseCatCount)
{
    int count = 0;
 
    // pokud soubor ještě neexistuje (první spuštění), není co načítat
    if(!File.Exists(file))
    {
        return count;
    }
 
    try
    {
        string[] lines = File.ReadAllLines(file);
        for(int i = 0; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(';');
 
            // řádek musí mít 4 části a v poli musí být ještě místo
            if(parts.Length == 4 && count < amount.Length)
            {
                // počet kategorií závisí na typu transakce
                int catCount = expenseCatCount;
                if(parts[0] == "1")
                {
                    catCount = incomeCatCount;
                }
 
                if((parts[0] == "0" || parts[0] == "1")
                    && int.TryParse(parts[1], out int cat) && cat >= 0 && cat < catCount
                    && decimal.TryParse(parts[2], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal amt) && amt > 0 && amt <= 1000000000
                    && DateTime.TryParseExact(parts[3], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d))
                {
                    isIncome[count] = parts[0] == "1";
                    category[count] = cat;
                    amount[count] = amt;
                    date[count] = d;
                    count++;
                }
            }
        }
    }
    catch(Exception)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Chyba: soubor s daty se nepodařilo načíst.");
        Console.ResetColor();
    }
 
    return count;
}