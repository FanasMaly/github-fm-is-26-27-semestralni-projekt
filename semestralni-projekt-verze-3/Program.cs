using System.Globalization; // potřebujeme pro CultureInfo a NumberStyles (zápis a čtení čísel ze souboru)

// nastavení kódování konzole, aby se správně zobrazoval znak bloku (█) v grafu
Console.OutputEncoding = System.Text.Encoding.UTF8;

// jako první si připravíme smyčku pro opakování programu
Console.Clear();

// názvy souborů, do kterých se data ukládají (vzniknou ve složce, odkud se program spouští)
const string fileName = "finance.txt";
const string limitFileName = "limit.txt";

// celkové součty musí být deklarované PŘED smyčkou, aby se při opakování programu nenulovaly
decimal totalIncome = 0;
decimal totalExpenses = 0;

// měsíční limit výdajů (0 = limit není nastaven), při spuštění se načte ze souboru
decimal monthlyLimit = LoadLimit(limitFileName);

// jednorozměrná pole s názvy kategorií (nemění se, proto je máme před smyčkou)
string[] categories = { "Jídlo", "Doprava", "Bydlení", "Zábava", "Oblečení", "Ostatní" };
string[] incomeCategories = { "Výplata", "Brigáda", "Kapesné", "Dárek", "Ostatní" };
string[] monthNames = { "Leden", "Únor", "Březen", "Duben", "Květen", "Červen",
                        "Červenec", "Srpen", "Září", "Říjen", "Listopad", "Prosinec" };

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

    // aktuální stav financí a stav měsíčního limitu (výpis i barvu řeší vlastní metody)
    PrintBalance(totalIncome, totalExpenses);
    PrintLimitStatus(MonthSum(histIsIncome, histAmount, histDate, histCount, DateTime.Now.Year, DateTime.Now.Month, false), monthlyLimit);
    Console.WriteLine();

    // menu - výběr akce
    Console.WriteLine("1. Přidat příjem");
    Console.WriteLine("2. Přidat výdaj");
    Console.WriteLine("3. Zobrazit historii transakcí");
    Console.WriteLine("4. Zobrazit výdaje podle kategorií");
    Console.WriteLine("5. Nastavit měsíční limit");
    Console.WriteLine("6. Smazat poslední transakci");
    Console.WriteLine("7. Měsíční přehled s grafem");
    Console.WriteLine("8. Roční tabulka výdajů");
    int choice = ReadInt("Vyberte možnost (1-8):", 1, 8);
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
    else if(choice == 5)
    {
        // nastavení měsíčního limitu
        Console.WriteLine("==============================");
        if(monthlyLimit > 0)
        {
            Console.WriteLine($"Aktuální měsíční limit: {monthlyLimit} Kč");
        }
        else
        {
            Console.WriteLine("Měsíční limit zatím není nastaven.");
        }

        // nula je povolená, znamená vypnutí limitu
        monthlyLimit = ReadAmount("Zadejte nový měsíční limit v Kč (0 = vypnout):", true);
        SaveLimit(limitFileName, monthlyLimit);

        Console.ForegroundColor = ConsoleColor.Green;
        if(monthlyLimit > 0)
        {
            Console.WriteLine($"Měsíční limit byl nastaven na {monthlyLimit} Kč.");
        }
        else
        {
            Console.WriteLine("Měsíční limit byl vypnut.");
        }
        Console.ResetColor();
        Console.WriteLine("==============================");
    }
    else if(choice == 6)
    {
        // smazání poslední transakce
        Console.WriteLine("==============================");

        if(histCount == 0)
        {
            Console.WriteLine("Není co mazat, historie je prázdná.");
        }
        else
        {
            // poslední zapsaná transakce má index histCount - 1
            int last = histCount - 1;

            // výpis transakce, kterou chceme smazat
            if(histIsIncome[last])
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Poslední transakce: {histDate[last]:dd.MM.yyyy} Příjem +{histAmount[last]} Kč ({incomeCategories[histCategory[last]]})");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Poslední transakce: {histDate[last]:dd.MM.yyyy} Výdaj  -{histAmount[last]} Kč ({categories[histCategory[last]]})");
            }
            Console.ResetColor();

            // potvrzení, aby se transakce nesmazala omylem
            Console.Write("Opravdu ji chcete smazat? Zadejte a pro ano, cokoli jiného pro ne:");
            string answer = Console.ReadLine() ?? "";

            if(answer.ToLower() == "a")
            {
                // částku odečteme od příslušného součtu
                if(histIsIncome[last])
                {
                    totalIncome -= histAmount[last];
                }
                else
                {
                    totalExpenses -= histAmount[last];
                }

                // stačí zmenšit počítadlo, starý záznam v poli se později přepíše novou transakcí
                histCount--;
                SaveData(fileName, histIsIncome, histCategory, histAmount, histDate, histCount);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Transakce byla smazána.");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("Mazání bylo zrušeno.");
            }
        }
        Console.WriteLine("==============================");
    }
    else if(choice == 7)
    {
        // měsíční přehled: uživatel vybere měsíc a rok
        int month = ReadInt("Zadejte měsíc (1-12):", 1, 12);
        int year = ReadInt("Zadejte rok (např. 2027):", 2000, 2100);

        decimal monthIncome = MonthSum(histIsIncome, histAmount, histDate, histCount, year, month, true);
        decimal monthExpenses = MonthSum(histIsIncome, histAmount, histDate, histCount, year, month, false);

        // součty výdajů v tomto měsíci podle kategorií (stejný index = stejná kategorie)
        decimal[] monthSums = new decimal[categories.Length];
        for(int i = 0; i < histCount; i++)
        {
            if(!histIsIncome[i] && histDate[i].Year == year && histDate[i].Month == month)
            {
                monthSums[histCategory[i]] += histAmount[i];
            }
        }

        Console.WriteLine();
        Console.WriteLine("==============================");
        Console.WriteLine($"Přehled: {monthNames[month - 1]} {year}");
        Console.WriteLine("------------------------------");

        if(monthExpenses == 0)
        {
            Console.WriteLine("V tomto měsíci nejsou žádné výdaje.");
        }
        else
        {
            Console.WriteLine("Výdaje podle kategorií:");
            for(int c = 0; c < categories.Length; c++)
            {
                // délka sloupce grafu = podíl kategorie na všech výdajích měsíce (nejvýše 30 znaků)
                int barLength = (int)(monthSums[c] / monthExpenses * 30);

                string left = $"{categories[c].PadRight(10)} {monthSums[c]} Kč";
                Console.Write(left.PadRight(28) + " ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(new string('█', barLength));
                Console.ResetColor();
            }
        }

        Console.WriteLine("------------------------------");
        // příjmy, výdaje a zůstatek za vybraný měsíc
        PrintBalance(monthIncome, monthExpenses);
        PrintLimitStatus(monthExpenses, monthlyLimit);
        Console.WriteLine("==============================");
    }
    else if(choice == 8)
    {
        // roční tabulka výdajů: řádky = měsíce, sloupce = kategorie výdajů
        int year = ReadInt("Zadejte rok (např. 2027):", 2000, 2100);

        // vícerozměrné (dvourozměrné) pole: první index = měsíc (0-11), druhý index = kategorie
        decimal[,] table = new decimal[12, categories.Length];
        for(int i = 0; i < histCount; i++)
        {
            if(!histIsIncome[i] && histDate[i].Year == year)
            {
                // měsíc je číslovaný od 1, pole se indexuje od 0, proto "Month - 1"
                table[histDate[i].Month - 1, histCategory[i]] += histAmount[i];
            }
        }

        Console.WriteLine();
        Console.WriteLine($"Roční tabulka výdajů {year} (Kč)");

        // hlavička tabulky
        Console.Write("Měsíc".PadRight(10));
        for(int c = 0; c < categories.Length; c++)
        {
            Console.Write(categories[c].PadLeft(9));
        }
        Console.WriteLine("Celkem".PadLeft(10));
        Console.WriteLine(new string('-', 10 + 9 * categories.Length + 10));

        // řádky tabulky = měsíce; zároveň počítáme součty sloupců a celý rok
        decimal[] columnSums = new decimal[categories.Length];
        decimal yearTotal = 0;
        for(int m = 0; m < 12; m++)
        {
            Console.Write(monthNames[m].PadRight(10));
            decimal rowSum = 0;
            for(int c = 0; c < categories.Length; c++)
            {
                rowSum += table[m, c];
                columnSums[c] += table[m, c];

                // nulové hodnoty zobrazíme jako pomlčku, aby byla tabulka přehlednější
                string cell = "-";
                if(table[m, c] > 0)
                {
                    cell = table[m, c].ToString("F0");
                }
                Console.Write(cell.PadLeft(9));
            }
            yearTotal += rowSum;

            // celkový součet měsíce obarvíme podle limitu (červená = překročen, žlutá = alespoň 80 %)
            if(monthlyLimit > 0 && rowSum > monthlyLimit)
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
            else if(monthlyLimit > 0 && rowSum >= monthlyLimit * 0.8m)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
            }
            Console.WriteLine(rowSum.ToString("F0").PadLeft(10));
            Console.ResetColor();
        }

        // poslední řádek: součty jednotlivých kategorií za celý rok
        Console.WriteLine(new string('-', 10 + 9 * categories.Length + 10));
        Console.Write("Celkem".PadRight(10));
        for(int c = 0; c < categories.Length; c++)
        {
            Console.Write(columnSums[c].ToString("F0").PadLeft(9));
        }
        Console.WriteLine(yearTotal.ToString("F0").PadLeft(10));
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
        decimal amount = ReadAmount("Zadejte částku v Kč:", false);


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

        // po výdaji zkontrolujeme měsíční limit (u příjmu to nemá smysl)
        if(choice == 2)
        {
            PrintLimitStatus(MonthSum(histIsIncome, histAmount, histDate, histCount, DateTime.Now.Year, DateTime.Now.Month, false), monthlyLimit);
        }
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

// načte částku (nejvýše 1 miliarda), dokud uživatel nezadá platnou hodnotu
// allowZero = true povolí i nulu (použijeme u limitu, kde nula znamená "vypnuto")
decimal ReadAmount(string text, bool allowZero)
{
    decimal value;
    Console.Write(text);
    while(!decimal.TryParse(Console.ReadLine(), out value) || value < 0 || (value == 0 && !allowZero) || value > 1000000000)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        if(allowZero)
        {
            Console.Write("Nezadali jste nezáporné číslo (max. 1 miliarda)! Zadejte částku znovu:");
        }
        else
        {
            Console.Write("Nezadali jste kladné číslo (max. 1 miliarda)! Zadejte částku znovu:");
        }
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

// spočítá součet příjmů (wantIncome = true) nebo výdajů (wantIncome = false) v zadaném měsíci a roce
// transakce opačného typu a z jiných měsíců se přeskočí
decimal MonthSum(bool[] isIncome, decimal[] amount, DateTime[] date, int count, int year, int month, bool wantIncome)
{
    decimal sum = 0;
    for(int i = 0; i < count; i++)
    {
        if(isIncome[i] == wantIncome && date[i].Year == year && date[i].Month == month)
        {
            sum += amount[i];
        }
    }
    return sum;
}

// vypíše stav měsíčního limitu: zelená = v pořádku, žlutá = vyčerpáno alespoň 80 %, červená = překročeno
void PrintLimitStatus(decimal spent, decimal limit)
{
    if(limit <= 0)
    {
        Console.WriteLine("Měsíční limit: nenastaven");
        return; // příkaz return ukončí metodu, zbytek se už neprovede
    }

    // kolik procent limitu je vyčerpáno
    decimal percent = spent / limit * 100;

    if(spent > limit)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"POZOR: měsíční limit {limit} Kč je překročen o {spent - limit} Kč!");
    }
    else if(percent >= 80)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Varování: vyčerpáno {percent:F0} % limitu (zbývá {limit - spent} Kč).");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Měsíční limit: vyčerpáno {percent:F0} % ({spent} z {limit} Kč).");
    }
    Console.ResetColor();
}

// uloží měsíční limit do textového souboru (jedno číslo)
void SaveLimit(string file, decimal limit)
{
    try
    {
        File.WriteAllText(file, limit.ToString(CultureInfo.InvariantCulture));
    }
    catch(Exception)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Chyba: limit se nepodařilo uložit do souboru!");
        Console.ResetColor();
    }
}

// načte měsíční limit ze souboru; pokud soubor neexistuje nebo je poškozený, vrátí 0 (limit vypnutý)
decimal LoadLimit(string file)
{
    if(!File.Exists(file))
    {
        return 0;
    }

    try
    {
        string content = File.ReadAllText(file).Trim();
        if(decimal.TryParse(content, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal value) && value >= 0 && value <= 1000000000)
        {
            return value;
        }
    }
    catch(Exception)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Chyba: soubor s limitem se nepodařilo načíst.");
        Console.ResetColor();
    }
    return 0;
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
