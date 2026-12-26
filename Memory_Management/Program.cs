using Memory_Management.DemoClasses;
using Memory_Management.Helpers;
using Memory_Management.StackAndHeap;
using System.Collections;
using System.Diagnostics.Tracing;
using System.Linq.Expressions;

namespace Memory_Management;

internal class Program
{
    // Dictionary: snabb uppslagning av produkter via produktkod (key = kod, value = produkt)
    static Dictionary<string, Product> products = new Dictionary<string, Product>();

    // List: enkel logg över vad som hänt i programmet — ordnad och växer dynamiskt
    static List<string> logMessages = new List<string>();

    // Queue: FIFO — kunder betjänas i den ordning de ställde sig i kön
    static Queue<Customer> customerQueue = new Queue<Customer>();

    // Stack: LIFO — används för att kunna ångra den senaste försäljningen
    static Stack<Sale> saleHistory = new Stack<Sale>();

    static string ReadLine => Console.ReadLine() ?? string.Empty;

    static void Main(string[] args)
    {
        //ToDo implementera 
        SeedProducts();

        bool running = true;

       do
        {
            PrintMenu();

            Console.Write("Välj: ");
            string choice = ReadLine;

            Console.WriteLine();

            switch (choice)
            {
                case MenuConstants.ShowProducts:
                    PrintProducts();
                    break;

                case MenuConstants.FindProduct:
                    FindProduct();
                    break;

                case MenuConstants.AddProduct:
                    AddProduct();
                    break;

                case MenuConstants.ChangeStock:
                    ChangeStock();
                    break;

                case MenuConstants.GetBetterPrice:
                    Console.Write("Ange produktkod: ");
                    GetPriceBetter(ReadLine.ToUpper());
                    break;

                case MenuConstants.AddCustomerToQueue:
                    AddCustomerToQueue();
                    break;

                case MenuConstants.ServeNextCustomer:
                    ServeNextCustomer();
                    break;

                case MenuConstants.PrintCustomerQueue:
                    PrintCustomerQueue();
                    break;

                case MenuConstants.SellProduct:
                    SellProduct();
                    break;

                case MenuConstants.UndoLastSale:
                    UndoLastSale();
                    break;

                case MenuConstants.PrintLog:
                    PrintLog();
                    break;

                case MenuConstants.ArrayLab:
                    ArrayLab();
                    break;

                case MenuConstants.ListLab:
                    ListLab();
                    break;

                case MenuConstants.ReverseTextLab:
                    ReverseTextLab();
                    break;

                case MenuConstants.WordCountLab:
                    WordCountLab();
                    break;

                case MenuConstants.ParenthesesLab:
                    ParenthesesLab();
                    break;

                case MenuConstants.MemoryLab:
                    MemoryLab();
                    break;

                case MenuConstants.RecursionLab:
                    RecursionLab();
                    break;

                case MenuConstants.SaveLogToFile:
                    SaveLogToFile();
                    break;

                case MenuConstants.Exit:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Felaktigt val.");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
            Console.Clear();
        }
        while(running);
    }

    static void PrintMenu()
    {
        Console.WriteLine(MenuConstants.Title);
        Console.WriteLine();

        foreach (MenuItem item in MenuConstants.Items)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();
    }

    #region Dictionary

    // ============================================================
    // DEL 1 - PRODUKTER OCH DICTIONARY
    // ============================================================

    static void SeedProducts()
    {
        // Exempel på hur du lägger till en produkt i dictionaryn:
        // products["KAFFE"] = new Product("KAFFE", "Kaffe", 15.00m, 50);
        //
        // Lägg till minst 10 produkter i products-dictionaryn.
        // Välj egna koder, namn, priser och lagersaldon.

        products["KAFFE"] = new Product("KAFFE", "Kaffe", 15.00m, 50);
        products["MJÖLK"] = new Product("MJÖLK", "Mjölk", 12.00m, 30);
        products["BRÖD"] = new Product("BRÖD", "Bröd", 8.00m, 20);
        products["ÄGG"] = new Product("ÄGG", "Ägg", 15.00m, 25);
        products["OST"] = new Product("OST", "Ost", 25.00m, 15);
        products["KÖTT"] = new Product("KÖTT", "Kött", 60.00m, 10);
        products["FISK"] = new Product("FISK", "Fisk", 40.00m, 12);
        products["FRUKT"] = new Product("FRUKT", "Frukt", 20.00m, 35);
        products["GRÖNSAKER"] = new Product("GRÖNSAKER", "Grönsaker", 18.00m, 28);
        products["JUICE"] = new Product("JUICE", "Juice", 12.00m, 40);
        products["VATTEN"] = new Product("VATTEN", "Vatten", 5.00m, 50);
        products["LÄSK"] = new Product("LÄSK", "Läsk", 10.00m, 45);
        products["SNACKS"] = new Product("SNACKS", "Snacks", 15.00m, 30);
    }

    static void PrintProducts()
    {
        Console.WriteLine("=== Produkter ===");

        // Loopa igenom dictionaryn products.
        // Skriv ut varje produkt.
        // Räkna även ut totalt lagervärde.
        // Lagervärde för en produkt:
        // product.Price * product.Stock

        decimal totalStockValue = 0;
        foreach (var product in products.Values)
        {
            Console.WriteLine(product);
            totalStockValue += product.Price * product.Stock;
        }
        Console.WriteLine();

        Console.WriteLine($"Totalt lagervärde: {totalStockValue:C}");

        // Fråga:
        // Varför passar Dictionary bra för ett produktregister?
        Console.WriteLine("Svar: Man kan snabbt slå upp produkter baserat på deras kod.");
    }

    static void FindProduct()
    {
        // Hämta produktens code
        // Gör koden till stora bokstäver med .ToUpper()
        // Slå upp produkten med TryGetValue
        // Om produkten finns, skriv ut den.
        // Om produkten saknas, skriv ett felmeddelande.

        string productCode = InputHelpers.ReadString("Ange produktkod: ").ToUpper();

        Product? product = TryGetProduct(productCode, products);
        if (product == null)
        {
            Console.WriteLine($"Produkten med kod '{productCode}' hittades inte.");
            return;
        }

        Console.WriteLine(product);
        Console.WriteLine();


        // Fråga:
        // Varför är TryGetValue bättre än att skriva products[code] direkt?
        Console.WriteLine("Svar: TryGetValue returnerar en bool som talar om nyckeln finns, vilket gör det möjligt att hantera fallen då nyckeln inte finns.");
    }

    static void AddProduct()
    {
        // Läs in produktkod.
        // Gör produktkoden till stora bokstäver med .ToUpper().
        // Kontrollera om koden redan finns i products — skriv felmeddelande om den gör det.
        // Läs in namn.
        // Läs in pris (använd InputHelpers.ReadDecimal).
        // Läs in lagersaldo (använd InputHelpers.ReadInt).
        // Skapa ett Product-objekt.
        // Lägg till produkten i products-dictionaryn.
        // Lägg till ett loggmeddelande i logMessages.

        string productCode = InputHelpers.ReadString("Ange ny produktkod: ").ToUpper();

        Product? existingProduct = TryGetProduct(productCode, products);
        if (existingProduct != null)
        {
            Console.WriteLine($"Produkten med kod '{productCode}' finns redan i registret.");
            return;
        }

        string productName = InputHelpers.ReadString("Ange produktnamn: ");

        decimal price = InputHelpers.ReadDecimal("Ange pris: ");

        int stock = InputHelpers.ReadInt("Ange lagersaldo: ");

        Product newProduct = new Product(productCode, productName, price, stock);
        products[productCode] = newProduct;

        // Update logMessages
        logMessages.Add($"Produkten '{productName}' med kod '{productCode}' har lagts till i registret. Pris: {price}, Lagersaldo: {stock}");

        Console.WriteLine($"Produkten '{productName}' med pris {price} och lagersaldo {stock} har lagts till i registret.");
        Console.WriteLine();

        // Fråga:
        // Vad är nyckeln och vad är värdet i products?
        Console.WriteLine("Svar: nyckeln är en unik identifierare för varje produkt av typ string, och värdet är en Product instans.");
    }

    static void ChangeStock()
    {
        // Läs in produktkod.
        // Slå upp produkten med TryGetValue.
        // Läs in nytt lagersaldo från användaren.
        // Validera
        // Ändra produktens Stock. Validera även i product
        // 
        // Logga ändringen.

        string productCode = InputHelpers.ReadString("Ange produktkoden: ").ToUpper();

        Product? product = TryGetProduct(productCode, products);
        if (product == null)
        {
            Console.WriteLine($"Produkten med kod '{productCode}' hittades inte.");
            return;
        }

        int newStock = InputHelpers.ReadInt($"Ange nytt lagersaldo för {product.Name}: ");

        if (newStock < 0)
        {
            Console.WriteLine("Lagersaldo kan inte vara negativt.");
            return;
        }

        int oldStock = product.Stock;
        product.Stock = newStock;

        Console.WriteLine($"Lagersaldo för produkten '{product.Name}' med kod '{product.Code}' har ändrats från {oldStock} till {product.Stock}.");

        // Update logMessages
        logMessages.Add($"Lagersaldo för produkten '{product.Name}' med kod '{product.Code}' har ändrats från {oldStock} till {product.Stock}.");
    }

    static decimal GetPriceBad(string code)
    {
        if (code == "KAF")
        {
            return 15;
        }
        else if (code == "TE")
        {
            return 12;
        }
        else if (code == "BUL")
        {
            return 18;
        }
        else if (code == "MCK")
        {
            return 35;
        }
        else
        {
            return -1;
        }
    }

    static decimal GetPriceBetter(string code)
    {
        // Skriv om GetPriceBad med en lokal Dictionary istället för if/else.
        // Samma fyra produkter och priser som i GetPriceBad ska finnas.
        // Använd TryGetValue för att slå upp priset.
        // Returnera priset om koden finns, annars -1.
        //
        // Jämför sedan de två metoderna — vad händer om du behöver lägga till
        // en femte produkt? Vilken metod är enklare att utöka?

        // Fråga:
        // Varför är Dictionary-lösningen bättre än många if/else-satser?
        Console.WriteLine("Svar: Dictionary lösningen är enklare att lägga till nya produkter, snabbare att söka i med stora mängder data samt skapar mindre kod.");

        Dictionary<string, decimal> priceLookup = new Dictionary<string, decimal>();
        priceLookup.Add("KAF", 15);
        priceLookup.Add("TE", 12);
        priceLookup.Add("BUL", 18);
        priceLookup.Add("MCK", 35);

        bool productExists = priceLookup.TryGetValue(code.ToUpper(), out decimal price);

        return productExists ? price : -1;
    }

    // Helper method to check if a product exists in the dictionary and return it if it does
    private static Product? TryGetProduct(string productCode, Dictionary<string, Product> products)
    {
        bool keyExists = products.TryGetValue(productCode.ToUpper(), out Product? product);

        if (!keyExists || product == null)
        {
            return null;
        }
        return product;
    }

    #endregion

    #region Queue

    // ============================================================
    // DEL 2 - QUEUE
    // ============================================================

    static void AddCustomerToQueue()
    {
        // Console.WriteLine("TODO: Implementera AddCustomerToQueue.");
        
        // Läs in kundens namn (använd InputHelpers.ReadString).
        // Skapa ett Customer-objekt med namnet.
        // Lägg kunden i customerQueue med Enqueue.
        // Skriv ut att kunden lagts till och vilken plats i kön de har.
        // Lägg till ett loggmeddelande i logMessages.

        string customerName = InputHelpers.ReadString("Ange kundens namn: ");

        Customer newCustomer = new Customer(customerName);

        customerQueue.Enqueue(newCustomer);

        int queuePosition = customerQueue.Count;

        string message = $"Kunden '{newCustomer.Name}' har lagts till i kön på plats nr. {queuePosition}.";
        Console.WriteLine(message);
        logMessages.Add(message);
        Console.WriteLine();

        // Fråga:
        // Vad betyder FIFO?
        Console.WriteLine("Svar: FIFO (First In, First Out) betyder att det första elementet som läggs till i kön är det första elementet som tas bort.");
    }

    static void ServeNextCustomer()
    {
        // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
        // Om den inte är tom:
        // Använd Dequeue för att ta bort och hämta den första kunden.
        // Skriv ut vilken kund som blev betjänad.
        // Lägg till ett loggmeddelande i logMessages.

        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kundkön är tom. Ingen kund att betjäna.");
            return;
        }

        Customer servedCustomer = customerQueue.Dequeue();
        Console.WriteLine($"Kunden '{servedCustomer.Name}' har blivit betjänad.");

        logMessages.Add($"Kunden '{servedCustomer.Name}' har blivit betjänad.");

        // Fråga:
        // Varför passar Queue bättre än Stack för en kundkö?
        Console.WriteLine("Svar: principen med Queue är samma som en kundkö, först i kön blir först servad (FIFO), med en Stack är det det sista elementet som lades till som tas bort");
    }

    static void PrintCustomerQueue()
    {
        Console.WriteLine("=== Kundkö ===");
        // Om customerQueue är tom, skriv att kön är tom.
        // Annars: loopa igenom customerQueue med en räknare.
        // Skriv ut platsnummer, namn och tidsstämpel för varje kund.
        //
        // Exempel:
        // 1. Kalle (2026-05-26 10:01)
        // 2. Greta (2026-05-26 10:02)
        // 3. Stina (2026-05-26 10:03)
        //
        // Tips: foreach fungerar på Queue utan att ta bort elementen.

        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kundkön är tom. Ingen kund att betjäna.");
            return;
        }

        int position = 1;
        foreach (var customer in customerQueue)
        {
            Console.WriteLine($"{position}. {customer}");
            position++;
        }
    }

    #endregion

    #region Stack

    // ============================================================
    // DEL 3 - STACK OCH FÖRSÄLJNING
    // ============================================================

    static void SellProduct()
    {
        // TODO:
        // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
        // Använd Peek för att se vilken kund som står först (utan att ta bort dem).
        // Läs in produktkod.
        // Slå upp produkten med TryGetValue.
        // Kontrollera att produkten finns i lager (Stock > 0).
        // Minska produktens Stock med 1.
        // Skapa ett Sale-objekt med produktinfo och kundens namn.
        // Lägg Sale-objektet på saleHistory med Push.
        // Lägg till ett loggmeddelande i logMessages.
        //
        // Extra:
        // Bestäm om kunden ska tas bort från kön efter köp eller inte.
        // Motivera ditt val i kommentar.

        // Check if the queue is empty
        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kundkön är tom. Ingen kund att betjäna.");
            return;
        }

        Customer nextCustomer = customerQueue.Peek();

        // Ask for the product code and verify it exists
        string productCode = InputHelpers.ReadString("Ange en produktkod: ").ToUpper();
        Product? product = TryGetProduct(productCode, products);
        if (product == null)
        {
            Console.WriteLine($"Det finns ingen produkt med koden {productCode}");
            return;
        }

        // Check inventory balance and reduce by 1
        if (product.Stock == 0)
        {
            Console.WriteLine("Produkten är tyvärr slut i lager");
            return;
        }
        product.Stock--;

        // sell the product
        Sale sale = new Sale(product.Code, product.Name, product.Price, nextCustomer.Name);
        saleHistory.Push(sale);

        string message = $"Kunden {nextCustomer.Name} har köpt 1 {product.Name} för {product.Price}, lagersaldo after köp är {product.Stock}";
        Console.WriteLine(message);
        logMessages.Add(message);
        Console.WriteLine();

        //Det är rimligt att kunden tas bort från kön när köpet är klart så att nästa kund kan betjänas.
        customerQueue.Dequeue();

        // Fråga:
        // Varför sparar vi försäljningar i en Stack?
        Console.WriteLine("Svar: Om kunden ångrar köpet är det enkelt att ta bort");
    }

    static void UndoLastSale()
    {
        // Kontrollera om saleHistory är tom — skriv meddelande om den är det.
        // Om den inte är tom:
        // Använd Pop för att hämta och ta bort senaste försäljningen.
        // Slå upp produkten i products med försäljningens ProductCode.
        // Öka produktens Stock med 1.
        // Logga vad som ångrades i logMessages.

        if (saleHistory.Count == 0)
        {
            Console.WriteLine("No sales transactions have been made");
            return;
        }

        Sale lastTransaction = saleHistory.Pop();

        string productCode = lastTransaction.ProductCode;
        Product? product = TryGetProduct(productCode, products) ?? 
            throw new InvalidOperationException($"Product with code '{productCode}' was expected but not found.");
        product.Stock++;

        string message = $"Försäljningen av produkten {lastTransaction.ProductName} till {lastTransaction.CustomerName} är hävd, lagersaldo är nu {product.Stock}";
        logMessages.Add(message);
        Console.WriteLine(message);
        Console.WriteLine();

        // Fråga:
        // Vad betyder LIFO?
        Console.WriteLine("Svar: LIFO (Last In First Out) betyder att det sista elementet som las till är det som tas bort.");
    }

    static void ReverseTextLab()
    {
        Console.WriteLine("=== Stack-labb: vänd text ===");

        // Läs in en text från användaren.
        // Skriv ut texten bakofram använd en lämplig collektion.

        string text = InputHelpers.ReadString("Skriv en text du vill se bakofram: ");

        // We use a Stack to reverse the text
        Stack<char> charStack = new Stack<char>();

        foreach(char letter in text)
        {
            charStack.Push(letter);
        }

        string reversedText = string.Empty;
        while (charStack.Count > 0)
        {
            reversedText += charStack.Pop();
        }

        Console.WriteLine($"Bakofram blir det: {reversedText}");
    }

    #endregion

    #region List

    // ============================================================
    // DEL 4 - LIST
    // ============================================================

    static void PrintLog()
    {
        Console.WriteLine("=== Logg ===");

        // Om logMessages är tom, skriv "Inga loggmeddelanden finns."
        // Annars: loopa igenom logMessages och skriv ut varje meddelande.
        if (logMessages.Count == 0)
        {
            Console.WriteLine("Inga loggmeddelanden finns.");
        }
        else
        {
            foreach(string logMessage in logMessages)
            {
                Console.WriteLine(logMessage);
            }
        }
        Console.WriteLine();

        // Fråga:
        // Varför passar List bra för loggmeddelanden?
        Console.WriteLine("Svar: List passar bra för loggmeddelanden för de lagras i den ordningen de skapas.\n En List är dessutom dynamisk, storleken ändras när man lägger till nya meddelanden");
    }

    static void ListLab()
    {
        Console.WriteLine("=== List-labb ===");

        List<string> shoppingList = new List<string>();

        PrintListInfo(shoppingList, "Start");

        shoppingList.Add("Mjölk");
        PrintListInfo(shoppingList, "Efter Mjölk");

        shoppingList.Add("Bröd");
        PrintListInfo(shoppingList, "Efter Bröd");

        shoppingList.Add("Smör");
        PrintListInfo(shoppingList, "Efter Smör");

        shoppingList.Add("Ost");
        PrintListInfo(shoppingList, "Efter Ost");

        shoppingList.Add("Yoghurt");
        PrintListInfo(shoppingList, "Efter Yoghurt");

        shoppingList.Remove("Smör");
        PrintListInfo(shoppingList, "Efter Remove");

        // Lägg till minst 4 egna varor med en loop.
        // Skriv ut hela listan.

        int numberProductsAdded = 0;
        foreach (Product product in products.Values)
        {
            if (!shoppingList.Exists(productName => productName == product.Name))
            {
                shoppingList.Add(product.Name);
                numberProductsAdded++;
                PrintListInfo(shoppingList, $"Efter {product.Name}");
            }
            
            if (numberProductsAdded == 5)
                break;
        }
        Console.WriteLine();

        // Fråga 1:
        // Vad betyder Count?
        Console.WriteLine("Svar 1: Count är antalet element i Listan");

        // Fråga 2:
        // Vad betyder Capacity?
        Console.WriteLine("Svar 2: Totala antal element som listan kan innehålla vid någon tidpunkt innan den behöver allokera mer minne");

        // Fråga 3:
        // Varför ökar inte Capacity med exakt 1 varje gång?
        Console.WriteLine("Svar 3: Av prestandaskäl, varje gång Capacity ändras skapas en ny array dit befintliga element kopieras till");

        // Fråga 4:
        // Minskar Capacity automatiskt när element tas bort?
        Console.WriteLine("Svar 4: Nej inte automatiskt");
    }

    static void PrintListInfo(List<string> list, string message)
    {
        Console.WriteLine($"{message}: Count = {list.Count}, Capacity = {list.Capacity}");
    }

    #endregion

    #region Array

    // ============================================================
    // DEL 5 - ARRAY
    // ============================================================

    static void ArrayLab()
    {
        Console.WriteLine("=== Array-labb ===");

        string[] weekdays = ["Måndag", "Tisdag", "Onsdag", "Torsdag", "Fredag"];

        // Skriv ut alla veckodagar med en for-loop.
        // Tips: använd weekdays.Length för att veta hur många element det finns.
        Console.WriteLine("Veckodagar med for loop:");
        for (int i = 0; i < weekdays.Length; i++)
        {
            Console.WriteLine(weekdays[i]);
        }

        Console.WriteLine();

        // Skriv ut alla veckodagar med foreach.
        Console.WriteLine("Veckodagar med foreach loop:");
        foreach (string weekday in weekdays)
        {
            Console.WriteLine(weekday);
        }

        // Fråga 1:
        // När passar en array bättre än en List?
        Console.WriteLine("Svar 1: Array passar bättre när man vet exakt antal element man behöver ha i arryen och inte behöver ändra den dynamiskt.");

        // Fråga 2:
        // Vad händer om du försöker skriva weekdays[5]?
        Console.WriteLine("Svar 2: Man får ett fel, IndexOutOfRangeException kastas och programmet krashar");

        // Fråga 3:
        // Varför måste arrayens storlek anges från början?
        Console.WriteLine("Svar 3: För att en korrekt sammanahängande storlek på minne ska allokeras för arrayen. Storleken kan inte ändras efteråt");
    }

    #endregion

    #region Blandat_Stack_Heap_mm

    // ============================================================
    // DEL 6 - DICTIONARY SOM RÄKNARE
    // ============================================================

    static void WordCountLab()
    {
        Console.WriteLine("=== Dictionary-labb: räkna ord ===");

        Console.WriteLine("Skriv en mening:");
        string text = ReadLine;

        Dictionary<string, int> wordCounts = CountWords(text);

        Console.WriteLine("Resultat:");

        foreach (KeyValuePair<string, int> pair in wordCounts)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

        // Fråga:
        // Varför passar Dictionary bra när vi ska räkna ord?
        Console.WriteLine("Svar: Vi kan använda varje ord som en unik nyckel och värde som antal ord vi hittar i texten");
    }

    static Dictionary<string, int> CountWords(string text)
    {
        Dictionary<string, int> wordCounts = new Dictionary<string, int>();

        // Dela upp text i ord med string.Split.
        // Separera på: mellanslag (ett eller flera), punkt, !, ?, :, ;
        // Tips: string[] words = text.Split(new char[] { ' ', '.', '!', '?', ':', ';' },
        //                                   StringSplitOptions.RemoveEmptyEntries);
        //
        // Loopa igenom orden.
        // Gör varje ord till gemener med .ToLower() så att "Hej" och "hej" räknas som samma.
        // Om ordet redan finns i wordCounts → öka värdet med 1.
        // Annars → lägg till ordet med värdet 1.

        char[] delimiters = [' ', '.', ',' , '!', '?', ':', ';'];
        StringSplitOptions option = StringSplitOptions.RemoveEmptyEntries;
        string[] words = text.Split(delimiters, option);

        foreach (string word in words)
        {
            string wordLowerCase = word.ToLower();
            if (wordCounts.TryGetValue(wordLowerCase, out int wordCount))
            {
                wordCounts[wordLowerCase] = wordCount + 1;
            }
            else 
            {
                wordCounts.Add(wordLowerCase, 1);
            }
        }

        // Fråga:
        // Vad är nyckeln och vad är värdet i wordCounts?
        Console.WriteLine("Svar: nyckeln är ordet med små bokstäver och värdet är antal ord");

        return wordCounts;
    }

    // ============================================================
    // DEL 7 - PARENTESKONTROLL - Använd lämpliga datastrukturer
    // ============================================================

    static void ParenthesesLab()
    {
        Console.WriteLine("=== Kontrollera parenteser ===");

        // Testfall att prova:
        // ([{}])                         true
        // ({)}                           false
        // List<int> lista = new();       true
        // (]                             false
        // ((()))                         true
        // (()                            false
        // (                              false
        // )                              false
        Console.WriteLine("Skriv en kodrad eller parentessträng:");
        string input = ReadLine;

        //ToDo skriv koden för CheckParantheses
        bool isCorrect = CheckParentheses(input);

        if (isCorrect)
        {
            Console.WriteLine("Strängen är välformad.");
        }
        else
        {
            Console.WriteLine("Strängen är INTE välformad.");
        }

        
    }

    static bool CheckParentheses(string text)
    {
        // TODO:
        // Använd en Stack<char> och en Dictionary<char, char>.
        //
        // Tips Dictionary:
        // Låt dictionaryn mappa varje stängande parentes till sin matchande öppnare.
        // Det gör matchningskontrollen till en enkel uppslagning istället för flera if-satser.
        //
        // Tips Stack:
        // Stacken håller reda på vilka öppnare du sett men ännu inte stängt.
        // Tänk på vad LIFO innebär här — varför är det precis rätt egenskap för det här problemet?
        //
        // Fråga:
        // Varför är Dictionary + Stack bättre än bara Stack med if/else för matchningen?
        Console.WriteLine("Svar: TODO - skriv ditt svar här");

        return false;
    }

    // ============================================================
    // DEL 8 - STACKEN OCH HEAPEN
    // ============================================================

    static void MemoryLab()
    {
        Console.WriteLine("=== Value type: int ===");

        int number1 = 10;
        int number2 = number1;

        number2 = 99;

        Console.WriteLine($"number1: {number1}");
        Console.WriteLine($"number2: {number2}");

        Console.WriteLine();
        Console.WriteLine("=== Value type: struct ===");

        ScoreValue score1 = new ScoreValue(10);
        ScoreValue score2 = score1;

        score2.Points = 99;

        Console.WriteLine($"score1.Points: {score1.Points}");
        Console.WriteLine($"score2.Points: {score2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: class ===");

        ScoreReference refScore1 = new ScoreReference(10);
        ScoreReference refScore2 = refScore1;

        refScore2.Points = 99;

        Console.WriteLine($"refScore1.Points: {refScore1.Points}");
        Console.WriteLine($"refScore2.Points: {refScore2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: Product ===");

        Product product1 = new Product("KAF", "Kaffe", 15, 20);
        Product product2 = product1;

        product2.Stock = 0;

        Console.WriteLine(product1);
        Console.WriteLine(product2);

        // Fråga 1:
        // Varför ändras inte number1 när number2 ändras?
        Console.WriteLine("Svar 1: TODO - skriv ditt svar här");

        // Fråga 2:
        // Varför ändras inte score1.Points när score2.Points ändras?
        Console.WriteLine("Svar 2: TODO - skriv ditt svar här");

        // Fråga 3:
        // Varför ändras product1.Stock när product2.Stock ändras?
        Console.WriteLine("Svar 3: TODO - skriv ditt svar här");

        // Fråga 4:
        // Är Product en value type eller reference type?
        Console.WriteLine("Svar 4: TODO - skriv ditt svar här");

        // Fråga 5:
        // Vad ligger på heapen i Product-exemplet?
        Console.WriteLine("Svar 5: TODO - skriv ditt svar här");

        // Fråga 6:
        // Vad innebär det att två variabler kan peka på samma objekt?
        Console.WriteLine("Svar 6: TODO - skriv ditt svar här");

        // Fråga 7:
        // Vad är skillnaden mellan stacken i minnet och Stack<T> som datastruktur?
        Console.WriteLine("Svar 7: TODO - skriv ditt svar här");
    }

    #endregion

    #region ExtraUppgifter


    // ============================================================
    // DEL 9 - REKURSION OCH ITERATION EXTRA om tid finns
    // ============================================================

    static void RecursionLab()
    {
        Console.WriteLine("=== Rekursion och iteration ===");

        Console.Write("Ange n: ");

        if (!int.TryParse(ReadLine, out int n))
        {
            Console.WriteLine("Du måste skriva ett heltal.");
            return;
        }

        if (n <= 0)
        {
            Console.WriteLine("n måste vara större än 0.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"RecursiveOdd({n}) = {RecursiveOdd(n)}");

        // TODO:
        // När du har implementerat metoderna nedan kan du avkommentera raderna.

        // Console.WriteLine($"RecursiveEven({n}) = {RecursiveEven(n)}");
        // Console.WriteLine($"IterativeEven({n}) = {IterativeEven(n)}");
        // Console.WriteLine($"FactorialRecursive({n}) = {FactorialRecursive(n)}");
        // Console.WriteLine($"SumRecursive({n}) = {SumRecursive(n)}");
        // Console.WriteLine($"SumIterative({n}) = {SumIterative(n)}");
        // Console.WriteLine($"FibonacciRecursive({n}) = {FibonacciRecursive(n)}");
        // Console.WriteLine($"FibonacciIterative({n}) = {FibonacciIterative(n)}");

        Console.WriteLine();
        Console.WriteLine("Trace av rekursion:");
        RecursiveOddWithTrace(n);

        Console.WriteLine();
        Console.WriteLine("Trace med indrag (visar rekursionsdjup):");
        RecursiveOddWithDepth(n, 0);

        // Fråga 1:
        // Vad är ett basfall?
        Console.WriteLine("Svar 1: TODO - skriv ditt svar här");

        // Fråga 2:
        // Varför måste en rekursiv metod ha ett basfall?
        Console.WriteLine("Svar 2: TODO - skriv ditt svar här");

        // Fråga 3:
        // Vad händer på stacken när en metod anropar sig själv?
        Console.WriteLine("Svar 3: TODO - skriv ditt svar här");

        // Fråga 4:
        // Vilken version är mest minnesvänlig: rekursion eller iteration? Varför?
        Console.WriteLine("Svar 4: TODO - skriv ditt svar här");
    }

    static int RecursiveOdd(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0.");
        }

        if (n == 1)
        {
            return 1;
        }

        return RecursiveOdd(n - 1) + 2;
    }

    static int RecursiveEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException med meddelandet "n måste vara större än 0."
        // Om n == 1, returnera 2.
        // Annars returnera RecursiveEven(n - 1) + 2.
        //
        // Exempel:
        // RecursiveEven(1) = 2
        // RecursiveEven(2) = 4
        // RecursiveEven(3) = 6

        return 0;
    }

    static int IterativeEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException.
        // Använd en for-loop för att räkna fram det n:te jämna talet.
        //
        // Exempel:
        // IterativeEven(1) = 2
        // IterativeEven(2) = 4
        // IterativeEven(3) = 6

        return 0;
    }

    static int FactorialRecursive(int n)
    {
        // TODO:
        // Fakultet:
        // 5! = 5 * 4 * 3 * 2 * 1 = 120
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0 eller n == 1, returnera 1.
        // Annars returnera n * FactorialRecursive(n - 1).

        return 0;
    }

    static int SumRecursive(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med rekursion.
        //
        // SumRecursive(5)
        // = 5 + 4 + 3 + 2 + 1
        // = 15

        return 0;
    }

    static int SumIterative(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med en loop.

        return 0;
    }

    static int FibonacciRecursive(int n)
    {
        // TODO:
        // Fibonacci:
        // 0, 1, 1, 2, 3, 5, 8, 13 ...
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0, returnera 0.
        // Om n == 1, returnera 1.
        // Annars returnera FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2).

        return 0;
    }

    static int FibonacciIterative(int n)
    {
        // TODO:
        // Implementera Fibonacci med loop.
        // Denna version ska vara mer minnesvänlig än den rekursiva.

        return 0;
    }

    static int RecursiveOddWithTrace(int n)
    {
        Console.WriteLine($"Anropar RecursiveOddWithTrace({n})");

        if (n == 1)
        {
            Console.WriteLine("Basfall nått. Returnerar 1.");
            return 1;
        }

        int result = RecursiveOddWithTrace(n - 1) + 2;

        Console.WriteLine($"RecursiveOddWithTrace({n}) returnerar {result}");

        return result;
    }

    static int RecursiveOddWithDepth(int n, int depth)
    {
        string indentation = new string(' ', depth * 2);

        Console.WriteLine($"{indentation}RecursiveOddWithDepth({n})");

        // TODO:
        // Lägg till basfall: om n == 1, skriv ut med indrag att basfallet nåtts och returnera 1.
        // Annars: anropa RecursiveOddWithDepth(n - 1, depth + 1) rekursivt.
        // Spara resultatet, skriv ut med indrag vad metoden returnerar, och returnera resultatet.
        // Jämför utskriften med RecursiveOddWithTrace — vad tillför indraget?

        return 0;
    }

    // ============================================================
    // DEL 10 - FILHANTERING, EXTRA
    // ============================================================

    static void SaveLogToFile()
    {
        // TODO:
        // Kontrollera om logMessages är tom — skriv meddelande om den är det.
        // Annars: spara alla loggmeddelanden till en fil som heter "logg.txt".
        // Skriv ut hur många rader som sparades och var filen finns.
        //
        // Tips:
        // File.WriteAllLines("logg.txt", logMessages);
        // Console.WriteLine($"Sparade {logMessages.Count} rader till logg.txt");

        Console.WriteLine("TODO: Implementera SaveLogToFile.");
    }

    #endregion
}
