using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Spectre.Console;

class Community_Waste_Collection_Management
{
    // FILE LOCATIONS
    static readonly string DataFolder = "Data";
    static readonly string UsersFile = Path.Combine(DataFolder, "Users.txt");
    static readonly string HouseholdsFile = Path.Combine(DataFolder, "Households.txt");
    static readonly string RecordsFile = Path.Combine(DataFolder, "WasteRecords.txt");
    static readonly string SchedulesFile = Path.Combine(DataFolder, "Schedules.txt");
    static readonly string BarangaysFile = Path.Combine(DataFolder, "Barangays.txt");

    // INFORMATION STORED WHILE THE PROGRAM IS RUNNING
    static List<User> users = new();
    static List<Household> households = new();
    static List<WasteRecord> records = new();
    static List<CollectionSchedule> schedules = new();
    static List<string> barangays = new();


    // Illustrative estimates for the 20 selected barangays (kilograms).
    // 2025 and 2024 are calculated using an assumed 5.39% annual growth rate.
    // These are NOT official or verified barangay-level collection figures.
    static readonly (string Name, decimal Kg2026)[] SampleWaste2026 =
    {
        ("Apas", 7604545m), ("Bacayan", 1875820m), ("Banilad", 1706211m),
        ("Basak Pardo", 4828787m), ("Basak San Nicolas", 9577169m),
        ("Busay", 1333929m), ("Calamba", 4182939m), ("Capitol Site", 10952894m),
        ("Ermita", 6313656m), ("Guadalupe", 20560280m), ("Inayawan", 8120316m),
        ("Kasambagan", 5762177m), ("Labangon", 7591403m), ("Lahug", 2430388m),
        ("Mabolo", 1607019m), ("Mambaling", 10130176m), ("Pasil", 3706597m),
        ("Punta Princesa", 47608m), ("Talamban", 4436798m), ("Tisa", 9560523m)
    };
    const decimal AssumedAnnualGrowth = 1.0539m;

    static void Main()
    {
        InitializeSystem();
        bool isRunning = true;

        while (isRunning)
        {
            Console.Clear();
            Console.WriteLine(">>>>>>>>>>>>>>> COMMUNITY WASTE COLLECTION MANAGEMENT <<<<<<<<<<<<<<<");
            Console.WriteLine();
            Console.WriteLine("     MAIN MENU");
            Console.WriteLine();
            Console.WriteLine("[1] Login");
            Console.WriteLine("[2] About the System");
            Console.WriteLine("[0] Exit");
            Console.WriteLine();
            string choice = Read("Enter your choice: ");

            switch (choice)
            {
                case "1":
                    User? user = Login();
                    if (user != null)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Login successful!");
                        Console.WriteLine("Welcome! " + user.Role);
                        if (user.Role == "Barangay Official")
                        {
                            Console.WriteLine("Assigned Barangay: " + user.AssignedBarangay);
                            Console.WriteLine("You can only access your assigned barangay.");
                        }
                        Pause();
                        OpenDashboard(user);
                    }
                    else
                    {
                        Message("Invalid username or password.");
                    }
                    break;

                case "2":
                    Console.WriteLine();
                    Console.WriteLine("This system manages Cebu City barangays, household accounts,");
                    Console.WriteLine("waste collection records, collection schedules, and reports.");
                    Pause();
                    break;

                case "0":
                    isRunning = false;
                    Console.WriteLine();
                    Console.WriteLine("Thank you for using the system! See you again!");
                    break;

                default:
                    Message("Invalid choice! Please try again.");
                    break;
            }
        }
    }

    static void InitializeSystem()
    {
        Directory.CreateDirectory(DataFolder);

        // The barangay list is saved in a text file so it can be updated.
        barangays = new List<string>
        {
            "Adlaon", "Agsungot", "Apas", "Babag", "Basak Pardo", "Bacayan",
            "Banilad", "Basak San Nicolas", "Binaliw", "Bonbon", "Budla-an",
            "Buhisan", "Bulacao", "Buot-Taup Pardo", "Busay", "Calamba",
            "Cambinocot", "Capitol Site", "Carreta", "Central", "Cogon Ramos",
            "Cogon Pardo", "Day-as", "Duljo", "Ermita", "Guadalupe", "Guba",
            "Hippodromo", "Inayawan", "Kalubihan", "Kalunasan", "Kamagayan",
            "Camputhaw", "Kasambagan", "Kinasang-an Pardo", "Labangon",
            "Lahug", "Lorega", "Lusaran", "Luz", "Mabini", "Mabolo",
            "Malubog", "Mambaling", "Pahina Central", "Pahina San Nicolas",
            "Pamutan", "Pardo", "Pari-an", "Paril", "Pasil", "Pit-os",
            "Pulangbato", "Pung-ol-Sibugay", "Punta Princesa", "Quiot Pardo",
            "Sambag I", "Sambag II", "San Antonio", "San Jose",
            "San Nicolas Central", "San Roque", "Santa Cruz", "Sawang Calero",
            "Sinsin", "Sirao", "Suba Pob.", "Sudlon I", "Sapangdaku",
            "T. Padilla", "Tabunan", "Tagbao", "Talamban", "Taptap", "Tejero",
            "Tinago", "Tisa", "To-ong Pardo", "Zapatera", "Sudlon II"
        };

        if (File.Exists(BarangaysFile))
        {
            List<string> savedBarangays = File.ReadAllLines(BarangaysFile)
                .Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
            if (savedBarangays.Count > 0)
                barangays = savedBarangays;
        }
        else
        {
            SaveBarangays();
        }

        users = LoadUsers();
        if (users.Count == 0)
        {
            // Default demonstration accounts. Change these passwords after setup.
            users.Add(new User("mayor", "mayor1", "Mayor", ""));
            users.Add(new User("official_guadalupe", "guadalupe", "Barangay Official", "Guadalupe"));
            users.Add(new User("official_punta", "punta", "Barangay Official", "Punta Princesa"));
            users.Add(new User("official_apas", "apas", "Barangay Official", "Apas"));
            users.Add(new User("official_lahug", "lahug", "Barangay Official", "Lahug"));
            users.Add(new User("official_talamban", "talamban", "Barangay Official", "Talamban"));
            users.Add(new User("household", "household1", "Household", ""));
            SaveUsers();
        }

        households = LoadHouseholds();
        records = LoadRecords();
        schedules = LoadSchedules();
    }

    // LOGIN
    static User? Login()
    {
        Console.Clear();
        Header("LOGIN");
        string username = Read("Enter Username: ");
        string password = Read("Enter Password: ");
        User? user = users.FirstOrDefault(u =>
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
            u.Password == password);

        return user;
    }

    // DASHBOARDS
    static void OpenDashboard(User user)
    {
        bool loggedIn = true;

        while (loggedIn)
        {
            Console.Clear();
            Header("USER DASHBOARD");
            Console.WriteLine("Logged in as: " + user.Role);

            if (user.Role == "Barangay Official")
                Console.WriteLine("Assigned Barangay: " + user.AssignedBarangay);
            else if (user.Role == "Household")
                Console.WriteLine("Household account: " + user.Username);

            Console.WriteLine();

            if (user.Role == "Mayor")
            {
                Console.WriteLine("[1] Manage barangays");
                Console.WriteLine("[2] View all waste records");
                Console.WriteLine("[3] Add a waste collection record");
                Console.WriteLine("[4] Manage collection schedules");
                Console.WriteLine("[5] Manage household accounts");
                Console.WriteLine("[6] View waste collection reports");
                Console.WriteLine("[7] Create a Barangay Official account");
                Console.WriteLine("[8] Delete a waste collection record");
                Console.WriteLine("[9] Search barangays");
                Console.WriteLine("[10] View estimated waste chart and table");
            }
            else if (user.Role == "Barangay Official")
            {
                Console.WriteLine("[1] View my barangay information");
                Console.WriteLine("[2] Add a waste collection record");
                Console.WriteLine("[3] View my barangay waste records");
                Console.WriteLine("[4] Edit a waste collection record");
                Console.WriteLine("[5] Manage my barangay collection schedule");
                Console.WriteLine("[6] View my barangay report");
                Console.WriteLine("[7] Delete a waste collection record");
                Console.WriteLine("[8] Search barangays");
                Console.WriteLine("[9] View my barangay estimated waste chart and table");
            }
            else
            {
                Console.WriteLine("[1] Register household information");
                Console.WriteLine("[2] View my household information");
                Console.WriteLine("[3] View my waste collection records");
                Console.WriteLine("[4] View my barangay collection schedule");
                Console.WriteLine("[5] Search barangays");
            }

            Console.WriteLine("[0] Logout");
            string choice = Read("Enter your choice: ");

            if (choice == "0")
            {
                loggedIn = false;
                continue;
            }

            if (user.Role == "Mayor")
            {
                switch (choice)
                {
                    case "1": ManageBarangays(); break;
                    case "2": ViewRecords(null); break;
                    case "3": AddWasteRecord(null); break;
                    case "4": ManageSchedule(null); break;
                    case "5": ManageHouseholds(); break;
                    case "6": ShowReport(null); break;
                    case "7": CreateOfficialAccount(); break;
                    case "8": DeleteWasteRecord(null); break;
                    case "9": SearchBarangays(user); break;
                    case "10": ShowEstimatedWasteChart(null); break;
                    default: Message("Invalid choice."); break;
                }
            }
            else if (user.Role == "Barangay Official")
            {
                // The official's assigned barangay is passed to each function.
                // This prevents the official from selecting another barangay.
                string scope = user.AssignedBarangay;
                switch (choice)
                {
                    case "1": ViewMyBarangay(scope); break;
                    case "2": AddWasteRecord(scope); break;
                    case "3": ViewRecords(scope); break;
                    case "4": EditWasteRecord(scope); break;
                    case "5": ManageSchedule(scope); break;
                    case "6": ShowReport(scope); break;
                    case "7": DeleteWasteRecord(scope); break;
                    case "8": SearchBarangays(user); break;
                    case "9": ShowEstimatedWasteChart(scope); break;
                    default: Message("Invalid choice."); break;
                }
            }
            else if (user.Role == "Household")
            {
                switch (choice)
                {
                    case "1": RegisterHousehold(user); break;
                    case "2": ViewOwnHousehold(user); break;
                    case "3": ViewRecordsForHousehold(user); break;
                    case "4": ViewOwnSchedule(user); break;
                    case "5": SearchBarangays(user); break;
                    default: Message("Invalid choice."); break;
                }
            }
        }
    }

    // BARANGAY SEARCH
    // Everyone can search the complete barangay name list. Search results do not
    // grant permission to view another barangay's private records.
    static void SearchBarangays(User user)
    {
        Console.Clear();
        Header("SEARCH CEBU CITY BARANGAYS");
        string query = Read("Enter all or part of a barangay name: ").Trim();

        if (query == "")
        {
            Message("Please enter a search term.");
            return;
        }

        List<string> matches = barangays
            .Where(b => b.Contains(query, StringComparison.OrdinalIgnoreCase))
            .OrderBy(b => b)
            .ToList();

        if (matches.Count == 0)
        {
            Message("No matching barangay was found.");
            return;
        }

        var table = new Table();
        table.AddColumn("No.");
        table.AddColumn("Barangay");
        foreach (var item in matches)
            table.AddRow((matches.IndexOf(item) + 1).ToString(), item);

        AnsiConsole.Write(table);
        Console.WriteLine();

        string selected = Read("Enter the exact barangay name to open it, or press Enter to return: ").Trim();
        if (selected == "") return;

        string? barangay = matches.FirstOrDefault(b =>
            b.Equals(selected, StringComparison.OrdinalIgnoreCase));

        if (barangay == null)
        {
            Message("Please enter one of the barangay names shown in the search results.");
            return;
        }

        if (user.Role == "Mayor")
        {
            ViewRecords(barangay);
        }
        else if (user.Role == "Barangay Official")
        {
            if (!barangay.Equals(user.AssignedBarangay, StringComparison.OrdinalIgnoreCase))
            {
                Message("Access denied. You may search all barangay names, but you can only view records for your assigned barangay.");
                return;
            }
            ViewRecords(user.AssignedBarangay);
        }
        else if (user.Role == "Household")
        {
            Household? household = households.FirstOrDefault(h =>
                h.Username.Equals(user.Username, StringComparison.OrdinalIgnoreCase));

            if (household == null)
            {
                Message("Please register your household profile first. You can search barangay names, but household information requires a registered profile.");
                return;
            }

            if (!barangay.Equals(household.Barangay, StringComparison.OrdinalIgnoreCase))
            {
                Message("Access denied. Household accounts can only access their own household information and their own barangay's public collection schedule.");
                return;
            }

            ViewOwnSchedule(user);
        }
    }

    // ESTIMATED WASTE COLLECTION REPORT
    // The report starts with one compact comparison table. The user can then
    // choose one year at a time instead of displaying three large charts together.
    static void ShowEstimatedWasteChart(string? restrictedBarangay)
    {
        var selectedData = SampleWaste2026
            .Where(x => restrictedBarangay == null ||
                        x.Name.Equals(restrictedBarangay, StringComparison.OrdinalIgnoreCase))
            .OrderBy(x => x.Name)
            .ToList();

        if (selectedData.Count == 0)
        {
            Message("No estimated chart data is available for this barangay.");
            return;
        }

        while (true)
        {
            Console.Clear();
            Header("WASTE COLLECTION REPORT (2024-2026)");
            Console.WriteLine("ESTIMATED COLLECTION SUMMARY — KILOGRAMS");
            Console.WriteLine();

            var table = new Table();
            table.AddColumn("Barangay");
            table.AddColumn(new TableColumn("2024 (kg)").RightAligned());
            table.AddColumn(new TableColumn("2025 (kg)").RightAligned());
            table.AddColumn(new TableColumn("2026 (kg)").RightAligned());

            foreach (var item in selectedData)
            {
                decimal y2025 = item.Kg2026 / AssumedAnnualGrowth;
                decimal y2024 = y2025 / AssumedAnnualGrowth;
                table.AddRow(
                    item.Name,
                    Math.Round(y2024, 0).ToString("N0", CultureInfo.InvariantCulture),
                    Math.Round(y2025, 0).ToString("N0", CultureInfo.InvariantCulture),
                    Math.Round(item.Kg2026, 0).ToString("N0", CultureInfo.InvariantCulture));
            }

            AnsiConsole.Write(table);
            Console.WriteLine();

            Console.WriteLine("CHOOSE A CHART TO VIEW");
            Console.WriteLine("[1] View 2024 chart");
            Console.WriteLine("[2] View 2025 chart");
            Console.WriteLine("[3] View 2026 chart");
            Console.WriteLine("[4] Refresh comparison table");
            Console.WriteLine("[0] Back");
            string choice = Read("Enter your choice: ").Trim();

            switch (choice)
            {
                case "1":
                    WriteYearBarChart("2024 ESTIMATED WASTE COLLECTION (kg)", selectedData, 2024);
                    Pause();
                    break;
                case "2":
                    WriteYearBarChart("2025 ESTIMATED WASTE COLLECTION (kg)", selectedData, 2025);
                    Pause();
                    break;
                case "3":
                    WriteYearBarChart("2026 ESTIMATED WASTE COLLECTION (kg)", selectedData, 2026);
                    Pause();
                    break;
                case "4":
                    // The loop redraws the comparison table.
                    break;
                case "0":
                    return;
                default:
                    Message("Invalid choice. Please select 0, 1, 2, 3, or 4.");
                    break;
            }
        }
    }

    static void WriteYearBarChart(
        string title,
        List<(string Name, decimal Kg2026)> data,
        int year)
    {
        Console.Clear();
        Header(title);

        var orderedData = data
            .Select(item =>
            {
                decimal value = item.Kg2026;

                if (year == 2025)
                    value /= AssumedAnnualGrowth;

                if (year == 2024)
                    value /= (AssumedAnnualGrowth * AssumedAnnualGrowth);

                return (item.Name, Value: Math.Round(value, 0));
            })
            .OrderByDescending(item => item.Value)
            .ToList();

        if (orderedData.Count == 0)
        {
            Console.WriteLine("No estimated collection data available.");
            return;
        }

        Console.WriteLine("RANKED BARANGAY WASTE COLLECTION");
        Console.WriteLine("All values are measured in kilograms.");
        Console.WriteLine();

        // Each barangay gets a different color.
        // The palette contains 20 colors for the 20 selected barangays.
        var barangayColors = new Color[]
        {
            new Color(46, 204, 113),   // Green
            new Color(52, 152, 219),   // Blue
            new Color(241, 196, 15),   // Yellow
            new Color(231, 76, 60),    // Red
            new Color(155, 89, 182),   // Purple
            new Color(26, 188, 156),   // Turquoise
            new Color(230, 126, 34),   // Orange
            new Color(236, 112, 99),   // Coral
            new Color(52, 73, 94),     // Dark blue-gray
            new Color(22, 160, 133),   // Teal
            new Color(142, 68, 173),   // Violet
            new Color(211, 84, 0),     // Burnt orange
            new Color(41, 128, 185),   // Strong blue
            new Color(192, 57, 43),    // Dark red
            new Color(39, 174, 96),    // Emerald
            new Color(243, 156, 18),   // Gold
            new Color(127, 140, 141),  // Gray
            new Color(189, 195, 199),  // Silver
            new Color(104, 109, 224),  // Indigo
            new Color(255, 105, 180)   // Pink
        };

        var chart = new BarChart()
            .Width(75)
            .Label("[bold white]Waste Collection Comparison[/]")
            .CenterLabel()
            .HideValues();

        for (int i = 0; i < orderedData.Count; i++)
        {
            var item = orderedData[i];

            string label =
                $"{item.Name} | {item.Value.ToString("N0", CultureInfo.InvariantCulture)} kg";

            chart.AddItem(
                label,
                (double)item.Value,
                barangayColors[i % barangayColors.Length]);
        }

        AnsiConsole.Write(chart);

        Console.WriteLine();
        Console.WriteLine("Note: Figures are illustrative estimates.");
    }

    // BARANGAY MANAGEMENT
    static void ManageBarangays()
    {
        bool back = false;
        while (!back)
        {
            Console.Clear();
            Header("BARANGAY MANAGEMENT");
            Console.WriteLine("[1] View all barangays");
            Console.WriteLine("[2] Add a barangay");
            Console.WriteLine("[3] Rename a barangay");
            Console.WriteLine("[0] Back");
            string choice = Read("Choice: ");

            switch (choice)
            {
                case "1":
                    ViewBarangays();
                    break;
                case "2":
                    string newName = Read("Enter new barangay name: ").Trim();
                    if (newName == "" || barangays.Any(b => b.Equals(newName, StringComparison.OrdinalIgnoreCase)))
                        Message("Invalid or duplicate barangay name.");
                    else
                    {
                        barangays.Add(newName);
                        SaveBarangays();
                        Message("Barangay added.");
                    }
                    break;
                case "3":
                    int index = SelectBarangayIndex();
                    if (index >= 0)
                    {
                        string oldName = barangays[index];
                        string replacement = Read("Enter new name for " + oldName + ": ").Trim();
                        if (replacement == "" || barangays.Any(b => b.Equals(replacement, StringComparison.OrdinalIgnoreCase)))
                            Message("Invalid or duplicate barangay name.");
                        else
                        {
                            barangays[index] = replacement;
                            // Update matching records, schedules, household profiles and official accounts.
                            foreach (var h in households.Where(x => x.Barangay == oldName)) h.Barangay = replacement;
                            foreach (var r in records.Where(x => x.Barangay == oldName)) r.Barangay = replacement;
                            foreach (var s in schedules.Where(x => x.Barangay == oldName)) s.Barangay = replacement;
                            foreach (var u in users.Where(x => x.AssignedBarangay == oldName)) u.AssignedBarangay = replacement;
                            SaveBarangays(); SaveHouseholds(); SaveRecords(); SaveSchedules(); SaveUsers();
                            Message("Barangay renamed and related information updated.");
                        }
                    }
                    break;
                case "0": back = true; break;
                default: Message("Invalid choice."); break;
            }
        }
    }

    static void ViewBarangays()
    {
        Console.Clear();
        Header("ALL CEBU CITY BARANGAYS");

        var table = new Table();
        table.AddColumn("No.");
        table.AddColumn("Barangay");

        for (int i = 0; i < barangays.Count; i++)
            table.AddRow((i + 1).ToString(), barangays[i]);

        AnsiConsole.Write(table);
        Console.WriteLine("\nTotal barangays listed: " + barangays.Count);
        Pause();
    }

    static void ViewMyBarangay(string barangay)
    {
        Console.Clear();
        Header("MY BARANGAY INFORMATION");
        Console.WriteLine("Barangay: " + barangay);
        Console.WriteLine("You can only manage records and schedules for this barangay.");
        Pause();
    }

    static int SelectBarangayIndex()
    {
        ViewBarangayListWithoutPause();
        string input = Read("Enter barangay number: ");
        if (int.TryParse(input, out int number) && number >= 1 && number <= barangays.Count)
            return number - 1;
        Message("Invalid barangay selection.");
        return -1;
    }

    static void ViewBarangayListWithoutPause()
    {
        Console.WriteLine();

        var table = new Table();
        table.AddColumn("No.");
        table.AddColumn("Barangay");

        for (int i = 0; i < barangays.Count; i++)
            table.AddRow((i + 1).ToString(), barangays[i]);

        AnsiConsole.Write(table);
    }

    static string ChooseBarangay()
    {
        int index = SelectBarangayIndex();
        return index >= 0 ? barangays[index] : "";
    }

    // WASTE COLLECTION RECORDS
    static void AddWasteRecord(string? restrictedBarangay)
    {
        Console.Clear();
        Header("ADD WASTE COLLECTION RECORD");

        string barangay = restrictedBarangay ?? ChooseBarangay();
        if (barangay == "") return;

        string householdUsername = Read("Household username (leave blank for barangay-level record): ").Trim();
        if (householdUsername != "" && !households.Any(h => h.Username == householdUsername && h.Barangay == barangay))
        {
            Message("That household account was not found in this barangay.");
            return;
        }

        string date = Read("Collection date (YYYY-MM-DD): ");
        if (!DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            Message("Invalid date. Use YYYY-MM-DD.");
            return;
        }

        string amountText = Read("Waste collected in kilograms (kg): ");
        if (!decimal.TryParse(amountText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount) || amount < 0)
        {
            Message("Enter a valid non-negative amount.");
            return;
        }

        records.Add(new WasteRecord(Guid.NewGuid().ToString("N"), barangay, householdUsername, date, amount));
        SaveRecords();
        Message("Waste collection record saved.");
    }

    static void ViewRecords(string? restrictedBarangay)
    {
        Console.Clear();
        Header("WASTE COLLECTION RECORDS");

        List<WasteRecord> list = restrictedBarangay == null
            ? records
            : records.Where(r => r.Barangay == restrictedBarangay).ToList();

        if (list.Count == 0)
        {
            Console.WriteLine("No records found.");
        }
        else
        {
            var table = new Table();
            table.AddColumn("Record ID");
            table.AddColumn("Date");
            table.AddColumn("Barangay");
            table.AddColumn(new TableColumn("Amount (kg)").RightAligned());
            table.AddColumn("Household");

            foreach (var r in list.OrderByDescending(x => x.Date))
                table.AddRow(
                    r.Id.Substring(0, 8),
                    r.Date,
                    r.Barangay,
                    r.AmountKg.ToString("N2", CultureInfo.InvariantCulture),
                    r.HouseholdUsername == "" ? "N/A" : r.HouseholdUsername);

            AnsiConsole.Write(table);
        }
        Pause();
    }

    static void EditWasteRecord(string? restrictedBarangay)
    {
        Console.Clear();
        Header("EDIT WASTE COLLECTION RECORD");

        List<WasteRecord> list = restrictedBarangay == null
            ? records
            : records.Where(r => r.Barangay == restrictedBarangay).ToList();

        if (list.Count == 0)
        {
            Message("No records available to edit.");
            return;
        }

        var table = new Table();
        table.AddColumn("Record ID");
        table.AddColumn("Date");
        table.AddColumn("Barangay");
        table.AddColumn(new TableColumn("Amount (kg)").RightAligned());

        foreach (var r in list)
            table.AddRow(
                r.Id.Substring(0, 8),
                r.Date,
                r.Barangay,
                r.AmountKg.ToString("N2", CultureInfo.InvariantCulture));

        AnsiConsole.Write(table);

        string idPart = Read("Enter the first 8 characters of the record ID: ").Trim();
        WasteRecord? selected = list.FirstOrDefault(r => r.Id.StartsWith(idPart, StringComparison.OrdinalIgnoreCase));
        if (selected == null)
        {
            Message("Record not found.");
            return;
        }

        string newDate = Read("New date (YYYY-MM-DD, blank to keep current): ");
        if (newDate != "")
        {
            if (!DateTime.TryParseExact(newDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                Message("Invalid date.");
                return;
            }
            selected.Date = newDate;
        }

        string newAmount = Read("New amount in kg (blank to keep current): ");
        if (newAmount != "")
        {
            if (!decimal.TryParse(newAmount, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount) || amount < 0)
            {
                Message("Invalid amount.");
                return;
            }
            selected.AmountKg = amount;
        }

        SaveRecords();
        Message("Waste collection record updated.");
    }

    static void DeleteWasteRecord(string? restrictedBarangay)
    {
        Console.Clear();
        Header("DELETE WASTE COLLECTION RECORD");

        List<WasteRecord> list = restrictedBarangay == null
            ? records
            : records.Where(r => r.Barangay == restrictedBarangay).ToList();

        if (list.Count == 0)
        {
            Message("No records available to delete.");
            return;
        }

        var table = new Table();
        table.AddColumn("Record ID");
        table.AddColumn("Date");
        table.AddColumn("Barangay");
        table.AddColumn(new TableColumn("Amount (kg)").RightAligned());

        foreach (var r in list)
            table.AddRow(
                r.Id.Substring(0, 8),
                r.Date,
                r.Barangay,
                r.AmountKg.ToString("N2", CultureInfo.InvariantCulture));

        AnsiConsole.Write(table);

        string idPart = Read("Enter the first 8 characters of the record ID: ").Trim();
        WasteRecord? selected = list.FirstOrDefault(r =>
            r.Id.StartsWith(idPart, StringComparison.OrdinalIgnoreCase));

        if (selected == null)
        {
            Message("Record not found.");
            return;
        }

        string confirm = Read("Are you sure you want to delete this record? (Y/N): ").Trim();

        if (confirm.Equals("Y", StringComparison.OrdinalIgnoreCase))
        {
            records.Remove(selected);
            SaveRecords();
            Message("Waste collection record deleted.");
        }
        else
        {
            Message("Delete cancelled.");
        }
    }

    // COLLECTION SCHEDULES
    static void ManageSchedule(string? restrictedBarangay)
    {
        string barangay = restrictedBarangay ?? ChooseBarangay();
        if (barangay == "") return;

        bool back = false;
        while (!back)
        {
            Console.Clear();
            Header("COLLECTION SCHEDULES - " + barangay);
            List<CollectionSchedule> list = schedules.Where(s => s.Barangay == barangay).ToList();

            if (list.Count == 0)
            {
                Console.WriteLine("No schedule has been entered yet.");
            }
            else
            {
                var table = new Table();
                table.AddColumn("Schedule ID");
                table.AddColumn("Day / Date");
                table.AddColumn("Time");
                table.AddColumn("Notes");

                foreach (var s in list)
                    table.AddRow(s.Id.Substring(0, 8), s.Day, s.Time, s.Notes);

                AnsiConsole.Write(table);
            }

            Console.WriteLine();
            Console.WriteLine("[1] Add schedule");
            Console.WriteLine("[2] Edit schedule");
            Console.WriteLine("[0] Back");
            string choice = Read("Choice: ");

            switch (choice)
            {
                case "1":
                    string day = Read("Collection day/date (e.g. Monday or 2026-12-01): ").Trim();
                    string time = Read("Collection time (e.g. 7:00 AM - 9:00 AM): ").Trim();
                    string notes = Read("Notes (e.g. street/area or verified pickup point): ").Trim();
                    if (day == "" || time == "")
                    {
                        Message("Day/date and time are required.");
                        break;
                    }
                    schedules.Add(new CollectionSchedule(Guid.NewGuid().ToString("N"), barangay, day, time, notes));
                    SaveSchedules();
                    Message("Schedule saved. Enter only schedules verified by the barangay.");
                    break;

                case "2":
                    if (list.Count == 0)
                    {
                        Message("There is no schedule to edit.");
                        break;
                    }
                    string scheduleId = Read("Enter first 8 characters of schedule ID: ").Trim();
                    CollectionSchedule? selected = list.FirstOrDefault(s => s.Id.StartsWith(scheduleId, StringComparison.OrdinalIgnoreCase));
                    if (selected == null)
                    {
                        Message("Schedule not found.");
                        break;
                    }
                    string changedDay = Read("New day/date (blank to keep current): ").Trim();
                    string changedTime = Read("New time (blank to keep current): ").Trim();
                    string changedNotes = Read("New notes (blank to keep current): ").Trim();
                    if (changedDay != "") selected.Day = changedDay;
                    if (changedTime != "") selected.Time = changedTime;
                    if (changedNotes != "") selected.Notes = changedNotes;
                    SaveSchedules();
                    Message("Schedule updated.");
                    break;

                case "0": back = true; break;
                default: Message("Invalid choice."); break;
            }
        }
    }

    // HOUSEHOLD MANAGEMENT
    static void ManageHouseholds()
    {
        bool back = false;
        while (!back)
        {
            Console.Clear();
            Header("HOUSEHOLD MANAGEMENT");
            if (households.Count == 0)
            {
                Console.WriteLine("No household profiles registered.");
            }
            else
            {
                var table = new Table();
                table.AddColumn("Username");
                table.AddColumn("Full Name");
                table.AddColumn("Barangay");
                table.AddColumn("Address");

                foreach (var h in households)
                    table.AddRow(h.Username, h.FullName, h.Barangay, h.Address);

                AnsiConsole.Write(table);
            }

            Console.WriteLine();
            Console.WriteLine("[1] Create household login");
            Console.WriteLine("[2] Edit household profile");
            Console.WriteLine("[0] Back");
            string choice = Read("Choice: ");

            switch (choice)
            {
                case "1": CreateHouseholdAccount(); break;
                case "2": EditHouseholdProfile(); break;
                case "0": back = true; break;
                default: Message("Invalid choice."); break;
            }
        }
    }

    static void CreateHouseholdAccount()
    {
        string username = Read("New username: ").Trim();
        if (username == "" || users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
        {
            Message("Username is blank or already exists.");
            return;
        }

        string password = Read("Temporary password: ");
        if (password == "")
        {
            Message("Password cannot be blank.");
            return;
        }

        users.Add(new User(username, password, "Household", ""));
        SaveUsers();
        Message("Household login created. The user can now log in and register a profile.");
    }

    static void RegisterHousehold(User user)
    {
        Console.Clear();
        Header("HOUSEHOLD REGISTRATION");

        if (households.Any(h => h.Username == user.Username))
        {
            Message("A household profile is already registered for this account.");
            return;
        }

        string name = Read("Household representative/full name: ").Trim();
        string barangay = ChooseBarangay();
        if (barangay == "") return;
        string address = Read("House number/street or address: ").Trim();

        if (name == "" || address == "")
        {
            Message("Name and address are required.");
            return;
        }

        households.Add(new Household(user.Username, name, barangay, address));
        SaveHouseholds();
        Message("Household profile saved.");
    }

    static void ViewOwnHousehold(User user)
    {
        Console.Clear();
        Header("MY HOUSEHOLD INFORMATION");
        Household? h = households.FirstOrDefault(x => x.Username == user.Username);

        if (h == null)
            Console.WriteLine("No household profile registered yet.");
        else
        {
            Console.WriteLine("Name: " + h.FullName);
            Console.WriteLine("Barangay: " + h.Barangay);
            Console.WriteLine("Address: " + h.Address);
        }
        Pause();
    }

    static void EditHouseholdProfile()
    {
        string username = Read("Enter household username: ").Trim();
        Household? h = households.FirstOrDefault(x => x.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        if (h == null)
        {
            Message("Household profile not found.");
            return;
        }

        string name = Read("New full name (blank to keep current): ").Trim();
        string address = Read("New address (blank to keep current): ").Trim();
        if (name != "") h.FullName = name;
        if (address != "") h.Address = address;

        string changeBarangay = Read("Change barangay? (Y/N): ").Trim();
        if (changeBarangay.Equals("Y", StringComparison.OrdinalIgnoreCase))
        {
            string newBarangay = ChooseBarangay();
            if (newBarangay != "") h.Barangay = newBarangay;
        }

        SaveHouseholds();
        Message("Household profile updated.");
    }

    static void ViewRecordsForHousehold(User user)
    {
        Console.Clear();
        Header("MY WASTE COLLECTION RECORDS");
        List<WasteRecord> list = records.Where(r => r.HouseholdUsername == user.Username).ToList();

        if (list.Count == 0)
        {
            Console.WriteLine("No household waste records found.");
        }
        else
        {
            var table = new Table();
            table.AddColumn("Date");
            table.AddColumn("Barangay");
            table.AddColumn(new TableColumn("Amount (kg)").RightAligned());

            foreach (var r in list.OrderByDescending(x => x.Date))
                table.AddRow(
                    r.Date,
                    r.Barangay,
                    r.AmountKg.ToString("N2", CultureInfo.InvariantCulture));

            AnsiConsole.Write(table);
        }
        Pause();
    }

    static void ViewOwnSchedule(User user)
    {
        Household? h = households.FirstOrDefault(x => x.Username == user.Username);
        if (h == null)
        {
            Message("Please register your household information first.");
            return;
        }

        Console.Clear();
        Header("MY BARANGAY COLLECTION SCHEDULE");
        List<CollectionSchedule> list = schedules.Where(s => s.Barangay == h.Barangay).ToList();

        if (list.Count == 0)
        {
            Console.WriteLine("No schedule has been entered for " + h.Barangay + ".");
        }
        else
        {
            var table = new Table();
            table.AddColumn("Day / Date");
            table.AddColumn("Time");
            table.AddColumn("Notes");

            foreach (var s in list)
                table.AddRow(s.Day, s.Time, s.Notes);

            AnsiConsole.Write(table);
        }
        Pause();
    }

    // REPORTS
    static void ShowReport(string? restrictedBarangay)
    {
        Console.Clear();
        Header("WASTE COLLECTION REPORT");

        List<WasteRecord> list = restrictedBarangay == null
            ? records
            : records.Where(r => r.Barangay == restrictedBarangay).ToList();

        if (restrictedBarangay != null)
            Console.WriteLine("Barangay: " + restrictedBarangay);

        if (list.Count == 0)
        {
            Console.WriteLine("No waste collection records are available for this report.");
        }
        else
        {
            Console.WriteLine("\nTOTAL WASTE COLLECTED BY YEAR (kg)");
            var yearlyTable = new Table();
            yearlyTable.AddColumn("Year");
            yearlyTable.AddColumn(new TableColumn("Total Collected (kg)").RightAligned());

            foreach (var group in list.GroupBy(r => r.Date.Substring(0, 4)).OrderBy(g => g.Key))
                yearlyTable.AddRow(
                    group.Key,
                    group.Sum(r => r.AmountKg).ToString("N2", CultureInfo.InvariantCulture));

            AnsiConsole.Write(yearlyTable);

            Console.WriteLine("\nTOTAL WASTE BY BARANGAY (kg)");
            var barangayTable = new Table();
            barangayTable.AddColumn("Barangay");
            barangayTable.AddColumn(new TableColumn("Total Collected (kg)").RightAligned());

            foreach (var group in list.GroupBy(r => r.Barangay).OrderBy(g => g.Key))
                barangayTable.AddRow(
                    group.Key,
                    group.Sum(r => r.AmountKg).ToString("N2", CultureInfo.InvariantCulture));

            AnsiConsole.Write(barangayTable);
        }

        Pause();
    }

    // CREATE BARANGAY OFFICIAL ACCOUNT
    static void CreateOfficialAccount()
    {
        Console.Clear();
        Header("CREATE BARANGAY OFFICIAL ACCOUNT");

        string username = Read("Username: ").Trim();
        if (username == "" || users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
        {
            Message("Username is blank or already exists.");
            return;
        }

        string password = Read("Temporary password: ");
        if (password == "")
        {
            Message("Password cannot be blank.");
            return;
        }

        string barangay = ChooseBarangay();
        if (barangay == "") return;

        users.Add(new User(username, password, "Barangay Official", barangay));
        SaveUsers();
        Message("Barangay Official account created for " + barangay + ".");
    }

    // GENERAL HELPER METHODS
    static string Read(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? "";
    }

    static void Header(string title)
    {
        Console.WriteLine("============================================================");
        Console.WriteLine(" " + title);
        Console.WriteLine("============================================================");
        Console.WriteLine();
    }

    static void Pause()
    {
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
    }

    static void Message(string message)
    {
        Console.WriteLine("\n" + message);
        Pause();
    }

    // TEXT FILE HANDLING
    static List<User> LoadUsers()
    {
        if (!File.Exists(UsersFile)) return new List<User>();
        List<User> result = new();

        foreach (string line in File.ReadAllLines(UsersFile))
        {
            string[] p = line.Split('|');
            if (p.Length >= 4)
                result.Add(new User(p[0], p[1], p[2], p[3]));
        }
        return result;
    }

    static List<Household> LoadHouseholds()
    {
        if (!File.Exists(HouseholdsFile)) return new List<Household>();
        List<Household> result = new();

        foreach (string line in File.ReadAllLines(HouseholdsFile))
        {
            string[] p = line.Split('|');
            if (p.Length >= 4)
                result.Add(new Household(p[0], p[1], p[2], p[3]));
        }
        return result;
    }

    static List<WasteRecord> LoadRecords()
    {
        if (!File.Exists(RecordsFile)) return new List<WasteRecord>();
        List<WasteRecord> result = new();

        foreach (string line in File.ReadAllLines(RecordsFile))
        {
            string[] p = line.Split('|');
            if (p.Length >= 5 &&
                decimal.TryParse(p[4], NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount))
                result.Add(new WasteRecord(p[0], p[1], p[2], p[3], amount));
        }
        return result;
    }
    static List<CollectionSchedule> LoadSchedules()
    {
        if (!File.Exists(SchedulesFile)) return new List<CollectionSchedule>();
        List<CollectionSchedule> result = new();

        foreach (string line in File.ReadAllLines(SchedulesFile))
        {
            string[] p = line.Split('|');
            if (p.Length >= 5)
                result.Add(new CollectionSchedule(p[0], p[1], p[2], p[3], p[4]));
        }
        return result;
    }

    static void SaveUsers()
    {
        File.WriteAllLines(UsersFile,
            users.Select(u => $"{Clean(u.Username)}|{u.Password}|{Clean(u.Role)}|{Clean(u.AssignedBarangay)}"));
    }

    static void SaveHouseholds()
    {
        File.WriteAllLines(HouseholdsFile,
            households.Select(h => $"{Clean(h.Username)}|{Clean(h.FullName)}|{Clean(h.Barangay)}|{Clean(h.Address)}"));
    }

    static void SaveRecords()
    {
        File.WriteAllLines(RecordsFile,
            records.Select(r => $"{r.Id}|{Clean(r.Barangay)}|{Clean(r.HouseholdUsername)}|{r.Date}|{r.AmountKg.ToString(CultureInfo.InvariantCulture)}"));
    }

    static void SaveSchedules()
    {
        File.WriteAllLines(SchedulesFile,
            schedules.Select(s => $"{s.Id}|{Clean(s.Barangay)}|{Clean(s.Day)}|{Clean(s.Time)}|{Clean(s.Notes)}"));
    }

    static void SaveBarangays()
    {
        File.WriteAllLines(BarangaysFile, barangays);
    }

    static string Clean(string value)
    {
        return value.Replace("|", "/").Replace("\r", " ").Replace("\n", " ");
    }

    // DATA CLASSES
    class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string AssignedBarangay { get; set; }

        public User(string username, string password, string role, string assignedBarangay)
        {
            Username = username;
            Password = password;
            Role = role;
            AssignedBarangay = assignedBarangay;
        }
    }

    class Household
    {
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Barangay { get; set; }
        public string Address { get; set; }

        public Household(string username, string fullName, string barangay, string address)
        {
            Username = username;
            FullName = fullName;
            Barangay = barangay;
            Address = address;
        }
    }

    class WasteRecord
    {
        public string Id { get; set; }
        public string Barangay { get; set; }
        public string HouseholdUsername { get; set; }
        public string Date { get; set; }
        public decimal AmountKg { get; set; }

        public WasteRecord(string id, string barangay, string householdUsername, string date, decimal amountKg)
        {
            Id = id;
            Barangay = barangay;
            HouseholdUsername = householdUsername;
            Date = date;
            AmountKg = amountKg;
        }
    }

    class CollectionSchedule
    {
        public string Id { get; set; }
        public string Barangay { get; set; }
        public string Day { get; set; }
        public string Time { get; set; }
        public string Notes { get; set; }

        public CollectionSchedule(string id, string barangay, string day, string time, string notes)
        {
            Id = id;
            Barangay = barangay;
            Day = day;
            Time = time;
            Notes = notes;
        }
    }
}