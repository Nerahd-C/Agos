using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp2
{

    class Info
    {
        static public string currentuser;
        

    }
    //testing 
    //tesinpdjfoignpdfg
    class format
    {
        public static void form()
        {
            
            bool again = false;
            while (!again)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                string[] banner =
{
    @"   ###     ######    #######   ######  ########     ###    ##    ##    ###    ##    ## ",
    @"  ## ##   ##    ##  ##     ## ##    ## ##     ##   ## ##    ##  ##    ## ##   ###   ## ",
    @" ##   ##  ##        ##     ## ##       ##     ##  ##   ##    ####    ##   ##  ####  ## ",
    @"##     ## ##   #### ##     ##  ######  ########  ##     ##    ##    ##     ## ## ## ## ",
    @"######### ##    ##  ##     ##       ## ##     ## #########    ##    ######### ##  #### ",
    @"##     ## ##    ##  ##     ## ##    ## ##     ## ##     ##    ##    ##     ## ##   ### ",
    @"##     ##  ######    #######   ######  ########  ##     ##    ##    ##     ## ##    ## "
};
                Console.ResetColor();
                int uiWidth5 = banner[0].Length;                              // width of the logo
                int leftPad4 = Math.Max(0, (Console.WindowWidth - uiWidth5) / 2);
                string pad7 = new string(' ', leftPad4);
                foreach (string line in banner) Console.WriteLine(pad7 + line);
                int uiWidth = 30;
                int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
                string pad2 = new string(' ', leftPad);
                Console.WriteLine(pad7 + new string('=', uiWidth5));
                Console.WriteLine(pad2 + "╔══════════════════════════════╗");
                Console.WriteLine(pad2 + "║                              ║");
                Console.WriteLine(pad2 + "║          [1]  LOGIN          ║");
                Console.WriteLine(pad2 + "║                              ║");
                Console.WriteLine(pad2 + "╚══════════════════════════════╝");
                Console.WriteLine();
                Console.WriteLine(pad2 + "╔══════════════════════════════╗");
                Console.WriteLine(pad2 + "║                              ║");
                Console.WriteLine(pad2 + "║          [2]  EXIT           ║");
                Console.WriteLine(pad2 + "║                              ║");
                Console.WriteLine(pad2 + "╚══════════════════════════════╝");
                Console.Write(pad2 + "Enter Choice: ");
                string insert = Console.ReadLine();
                switch (insert)
                {
                    case "1":
                        Console.Clear();
                        loadingscreen.loading();
                        Console.Clear();
                        login.log();
                        break;
                    case "2":
                        Console.Clear();
                        loadingscreen.exit();
                        Environment.Exit(0);
                        break;


                    default:
                        Console.Clear();
                        UII.ShoWarning("Erorr!!", "Input Invalid");
                        Console.ReadKey();
                        Console.Clear();
                        continue;

                }
                Console.ReadKey();
            }
        }
    }
    class LoadUi
    {
        public static void loadUI(string message = "")
        {
            int uiWidth = 69;
            int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
            string pad2 = new string(' ', leftPad);
            Console.WriteLine(pad2 + @"                        /\");
            Console.WriteLine(pad2 + @"                       /  \");
            Console.WriteLine(pad2 + @"                      /    \");
            Console.WriteLine(pad2 + @"                     /      \");
            Console.WriteLine(pad2 + @"                    /        \");
            Console.WriteLine(pad2 + @"                   /          \");
            Console.WriteLine(pad2 + @"                  /            \");
            Console.WriteLine(pad2 + @"                 /              \");
            Console.WriteLine(pad2 + @"                /                \");
            Console.WriteLine(pad2 + @"               /__________________\");
            Console.WriteLine(pad2 + @"               |                  |");
            Console.WriteLine(pad2 + @"               |  [ ]        [ ]  |");
            Console.WriteLine(pad2 + @"               |        __        |");
            Console.WriteLine(pad2 + @"               |       |  |       |");
            Console.WriteLine(pad2 + @"               |       |  |       |");
            Console.WriteLine(pad2 + @"               |_______|__|_______|");
            Console.WriteLine();
            Console.WriteLine(pad2 + $"          {message}");
        }

        public static void Mail(string message = "")
        {
            int uiWidth = 69;
            int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
            string pad = new string(' ', leftPad);
            Console.WriteLine(pad + @" ______________________________________ ");
            Console.WriteLine(pad + @"|\                                    /|");
            Console.WriteLine(pad + @"| \                                  / |");
            Console.WriteLine(pad + @"|  \                                /  |");
            Console.WriteLine(pad + @"|   \                              /   |");
            Console.WriteLine(pad + @"|    \                            /    |");
            Console.WriteLine(pad + @"|     \                          /     |");
            Console.WriteLine(pad + @"|      \________________________/      |");
            Console.WriteLine(pad + @"|                                      |");
            Console.WriteLine(pad + @"|                                      |");
            Console.WriteLine(pad + @"|                                      |");
            Console.WriteLine(pad + @"|                                      |");
            Console.WriteLine(pad + @"|______________________________________|");
            Console.WriteLine(pad + $"          {message}");

        }
    }
    class loadingscreen : Info
    {
        public static void loading()
        {
            Console.CursorVisible = false;
            int uiWidth = 50;
            int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
            int topPad = Math.Max(0, Console.WindowHeight / 2);
            Console.SetCursorPosition(0, topPad);
            string pad = new string(' ', leftPad);
            for (int i = 0; i <= 100; i += 5)
            {

                int filled = i / 5;
                Console.ForegroundColor = ConsoleColor.Green;
                string bar = new string('█', filled) + new string('░', 20 - filled);

                Console.Write($"\r{pad}Loading: [{bar}] {i}%");
                Console.ResetColor();

                Thread.Sleep(150);
            }

            Console.CursorVisible = true;
            Console.WriteLine(pad + "\nDone!");
        }
        public static void logout()
        {
            int uiWidth = 50;
            int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
            int topPad = Math.Max(0, Console.WindowHeight / 2);
            Console.SetCursorPosition(0, topPad);
            string pad = new string(' ', leftPad);
            for (int i = 0; i <= 100; i += 5)
            {

                int filled = i / 5;
                Console.ForegroundColor = ConsoleColor.Red;
                string bar = new string('█', filled) + new string('░', 20 - filled);

                Console.Write($"\r {pad}Logging out: [{bar}] {i}%");
                Console.ResetColor();

                Thread.Sleep(150);
            }

            Console.CursorVisible = true;
            Console.WriteLine(pad + "\nDone!");
        }
        public static void exit()
        {
            int uiWidth = 50;
            int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
            int topPad = Math.Max(0, Console.WindowHeight / 2);
            Console.SetCursorPosition(0, topPad);
            string pad = new string(' ', leftPad);
            for (int i = 0; i <= 100; i += 5)
            {
                int filled = i / 5;
                Console.ForegroundColor = ConsoleColor.Yellow;
                string bar = new string('█', filled) + new string('░', 20 - filled);

                Console.Write($"\r{pad}Exiting: [{bar}] {i}%");
                Console.ResetColor();
                Thread.Sleep(150);
            }
            Console.CursorVisible = true;
            Console.WriteLine(pad + "\nDone!");
        }
    }
    class accountdata
    {
        protected static string[] lines;
        protected static string[] lines1;
        protected static string[] lines2;
        public static void load()
        {
            lines = File.ReadAllLines("Customer.txt");
            lines1 = File.ReadAllLines("Admin.txt");
            lines2 = File.ReadAllLines("Employee.txt");
        }
    }
    class login : accountdata
    {

        public static void log()
        {

            bool again = false;
            while (!again)
            {
                string[] banner =
{
    @"   ###     ######    #######   ######  ########     ###    ##    ##    ###    ##    ## ",
    @"  ## ##   ##    ##  ##     ## ##    ## ##     ##   ## ##    ##  ##    ## ##   ###   ## ",
    @" ##   ##  ##        ##     ## ##       ##     ##  ##   ##    ####    ##   ##  ####  ## ",
    @"##     ## ##   #### ##     ##  ######  ########  ##     ##    ##    ##     ## ## ## ## ",
    @"######### ##    ##  ##     ##       ## ##     ## #########    ##    ######### ##  #### ",
    @"##     ## ##    ##  ##     ## ##    ## ##     ## ##     ##    ##    ##     ## ##   ### ",
    @"##     ##  ######    #######   ######  ########  ##     ##    ##    ##     ## ##    ## "
};

                int uiWidth5 = banner[0].Length;                              // width of the logo
                int leftPad4 = Math.Max(0, (Console.WindowWidth - uiWidth5) / 2);
                string pad7 = new string(' ', leftPad4);
                foreach (string line in banner) Console.WriteLine(pad7 + line);
                int uiWidth = 30;
                int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
                string pad2 = new string(' ', leftPad);
                Console.WriteLine(pad7 + new string('=', uiWidth5));

                Console.Write(pad2 + "Enter Username: ");
                string usern = Console.ReadLine();
                Console.Write(pad2 + "Enter Password: ");
                string pass = "";
                ConsoleKeyInfo key;
                while ((key = Console.ReadKey(true)).Key != ConsoleKey.Enter)
                {
                    if (key.Key == ConsoleKey.Backspace && pass.Length > 0)
                    {
                        pass = pass.Substring(0, pass.Length - 1);
                        Console.Write("\b \b");
                    }
                    else if (!char.IsControl(key.KeyChar))
                    {
                        pass += key.KeyChar;
                        Console.Write('*');
                    }
                }

                accountdata.load();
                string userRole = "";

                foreach (string line in lines1)
                {
                    if (line == "")
                        continue;

                    string[] parts = line.Split(',');

                    if (parts.Length >= 2 && parts[0] == usern && parts[1] == pass)
                    {
                        userRole = "admin";
                        break;
                    }
                }

                if (userRole == "")
                {
                    foreach (string line in lines2)
                    {
                        if (line == "")
                            continue;

                        string[] parts = line.Split(',');

                        if (parts.Length >= 2 && parts[0] == usern && parts[1] == pass)
                        {
                            userRole = "employee";
                            break;
                        }
                    }
                }

                if (userRole == "")
                {
                    foreach (string line in lines)
                    {
                        if (line == "")
                            continue;

                        string[] parts = line.Split(',');

                        if (parts.Length >= 2 && parts[0] == usern && parts[1] == pass)
                        {
                            userRole = "customer";
                            break;
                        }
                    }
                }

                if (userRole == "admin")
                {
                    Info.currentuser = usern;
                    Console.Clear();
                    Admin.admin();
                }
                else if (userRole == "employee")
                {
                    Info.currentuser = usern;
                    Console.Clear();
                    Employee.employee();
                }
                else if (userRole == "customer")
                {
                    Info.currentuser = usern;
                    Console.Clear();
                    Customer.customer();
                }
                else
                {
                    Console.Clear();
                    UII.ShoWarning("Invalid", "username or password.");
                    Console.ReadKey();
                    again = false;
                    Console.Clear();
                }
            }

        }

    }


    class Admin : accountdata
    {

        public static void admin()
        {
            bool again = false;
            while (!again)
            {
                // ── Centering helper ────────────────────────────────────────────
                int uiWidth = 69;
                int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
                string pad = new string(' ', leftPad);
                //------------------------------------------------------------
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(pad + "Current User: " + Info.currentuser);
                Console.WriteLine(pad + @"╔═════════════════════════════════════════════════════════════════════════╗");
                Console.WriteLine(pad + @"║                                                                         ║");
                Console.WriteLine(pad + @"║     _    ___   __  __  ___  _  _       _     ___   ___  ___  ___  ___   ║");
                Console.WriteLine(pad + @"║    /_\  |   \ |  \/  ||_ _|| \| |     /_\   / __| / __|| __|/ __|/ __|  ║");
                Console.WriteLine(pad + @"║   / _ \ | |) || |\/| | | | | .` |    / _ \ | (__ | (__ | _| \__ \\__ \  ║");
                Console.WriteLine(pad + @"║  /_/ \_\|___/ |_|  |_||___||_|\_|   /_/ \_\ \___| \___||___||___/|___/  ║");
                Console.WriteLine(pad + @"║                                                                         ║");
                Console.WriteLine(pad + @"╠════════════════════╦════════════════════════════════════════════════════╣");
                Console.WriteLine(pad + @"║       _____        ║          [ 1 ]  > Create Account                   ║");
                Console.WriteLine(pad + @"║      /  _  \       ║          [ 2 ]  > Remove Account                   ║");
                Console.WriteLine(pad + @"║     |  | |  |      ║          [ 3 ]  > Register Household Info          ║");
                Console.WriteLine(pad + @"║   .-+--+-+--+-.    ║          [ 4 ]  > Search HouseID                   ║");
                Console.WriteLine(pad + @"║   |           |    ║          [ 5 ]  > View Requests                    ║");
                Console.WriteLine(pad + @"║   |     |     |    ║          [ 6 ]  > View Records                     ║");
                Console.WriteLine(pad + @"║   '-----------'    ║          [ 7 ]  > Delivery                         ║");
                Console.WriteLine(pad + @"║                    ║          [ 0 ]  > Log Out                          ║");
                Console.WriteLine(pad + @"╚════════════════════╩════════════════════════════════════════════════════╝");
                Console.WriteLine();
                Console.Write(pad + "Enter your choice: ");
                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    Console.Clear();
                    accountmanager.createAccount();
                }
                else if (choice == "2")
                {
                    Console.Clear();
                    accountmanager.removeAccount();
                }
                else if (choice == "3")
                {
                    Console.Clear();
                    RegisterHouseholdInfo.Regishouseinfo();
                }
                else if (choice == "4")
                {
                    Console.Clear();
                    houseid.searchHouseID();

                }
                else if (choice == "5")
                {
                    Console.Clear();
                    viewRequest.viewreq();
                }
                else if (choice == "6")
                {
                    Console.Clear();
                    viewreco.viewrecord();
                }
                else if (choice == "7")
                {
                    Console.Clear();
                    delivery.deliveryMenu();
                }
                else if (choice == "0")
                {
                    Console.Clear();
                    Info.currentuser = " ";
                    loadingscreen.logout();
                    Console.Clear();
                    again = true;
                    format.form();
                    break;
                }
                else
                {
                    Console.Clear();
                    UII.ShoWarning("Invalid Input", "Please try again");
                }
            }

        }
    }
    class viewreco
    {
        public static void viewrecord()
        {
            WaterRequestStore.Load();
            var records = WaterRequestStore.All
                .Where(r => r.Status == "Pending" || r.Status == "Delivered")
                .ToList();

            int uiWidth = 69;
            int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
            string pad = new string(' ', leftPad);

            Console.Clear();
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + "                          WATER REQUEST RECORDS                          ");
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + "  Req ID       House ID   User ID    Status      Delivery Date");
            bool any = false;
            foreach (WaterRequest r in records)
            {
                any = true;
                Console.WriteLine(pad + "  " + r.Id.PadRight(13) + r.HouseId.PadRight(11) + r.UserId.PadRight(11) + r.Status.PadRight(12) + r.DeliveryDate);
            }
            if (!any) Console.WriteLine(pad + "  (no records)");
            Console.WriteLine(pad + "===========================================================================");

            Console.Write(pad + "Enter Request ID to open (0 = back): ");
            string id = Console.ReadLine();
            if (id == "0")
            {
                Console.Clear();
                return;
            }

            WaterRequest req = WaterRequestStore.Get(id);
            if (req == null)
            {
                UII.ShoWarning("Not Found", "No request with ID " + id);
                return;
            }

            ShowWaterRequest(req);
            Console.Write(pad + "Press any key to go back...");
            Console.ReadKey();
            Console.Clear();
        }

        public static void ShowWaterRequest(WaterRequest r)
        {
            int uiWidth = 69;
            int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
            string pad = new string(' ', leftPad);

            Console.Clear();
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + "                  Water Request " + r.Id + "  (" + r.Status + ")");
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + "House ID:        " + r.HouseId);
            Console.WriteLine(pad + "User ID:         " + r.UserId);
            Console.WriteLine(pad + "Current Owner:   " + r.Owner);
            Console.WriteLine(pad + "Address:         " + r.Address);
            Console.WriteLine(pad + "Member Count:    " + r.Members);
            Console.WriteLine(pad + "Water Amount:    " + r.WaterAmount() + " L");
            Console.WriteLine(pad + "Schedule ID:     " + r.ScheduleId);
            Console.WriteLine(pad + "Delivery Date:   " + r.DeliveryDate);
            Console.WriteLine(pad + "Delivery Status: " + r.Status);
            Console.WriteLine(pad + "Delivery Info:   " + r.Info);
            Console.WriteLine(pad + "Date Requested:  " + r.DateRequested);
            Console.WriteLine(pad + "Date Delivered:  " + r.DateDelivered);
            Console.WriteLine(pad + "Type:            " + "Water Request"); 
            Console.WriteLine(pad + "===========================================================================");
        }
    }
    
    class viewRequest
    {
        public static void viewreq()
        {
            int boxWidth = 54;
            int leftPad = Math.Max(0, (Console.WindowWidth - boxWidth) / 2);
            string pad = new string(' ', leftPad);
            string border = "+" + new string('=', boxWidth - 2) + "+";
            string divider = "+" + new string('-', boxWidth - 2) + "+";

            void Row(string text = "")
            {
                int inner = boxWidth - 4; // room between "| " and " |"
                Console.WriteLine(pad + "| " + text.PadRight(inner) + " |");
            }

            string[] logo =
            {
    @" ____                            _       ",
    @"|  _ \ ___  __ _ _   _  ___  ___| |_ ___ ",
    @"| |_) / _ \/ _` | | | |/ _ \/ __| __/ __|",
    @"|  _ <  __/ (_| | |_| |  __/\__ \ |_\__ \",
    @"|_| \_\___|\__, |\__,_|\___||___/\__|___/",
    @"              |_|                        "
};

            Console.WriteLine(pad + border);
            foreach (string line in logo)
                Row("    " + line.TrimEnd());   // 4-space indent centers the 41-wide logo
            Console.WriteLine(pad + divider);
            Row("      Choose what type of request to view:");
            Row();
            Row("          [1] Pending Requests");
            Row("          [2] Approved Requests");
            Row("          [3] Declined Requests");
            Console.WriteLine(pad + border);
            Console.Write(pad + "Enter your choice: ");

            string choice = Console.ReadLine();
            if (choice == "1")
            {
                pendrequest.viewPendingRequests();
            }
            else if (choice == "2")
            {
                Approvedreq.viewapproved();
            }
            else if (choice == "3")
            {
                Declinedreq.viewdeclined();
            }
        }
    }
    class Approvedreq
    {
        public static void viewapproved()
        {
            ViewRequests("Approved.txt", "APPROVED REQUESTS");
        }

        public static void ViewRequests(string file, string title)
        {
            var requests = File.ReadAllLines(file)
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Select(l => l.Split(','))
                .Where(p => p.Length >= 14)
                .ToList();

            int uiWidth = 69;
            int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
            string pad = new string(' ', leftPad);

            Console.Clear();
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + "                            " + title);
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + "  Request ID   House ID   User ID");
            bool any = false;
            foreach (var p in requests)
            {
                any = true;
                Console.WriteLine(pad + "  " + p[0].PadRight(13) + p[1].PadRight(11) + p[2]);
            }
            if (!any) Console.WriteLine(pad + "  (no requests)");
            Console.WriteLine(pad + "===========================================================================");

            Console.Write(pad + "Enter Request ID to open (0 = back): ");
            string id = Console.ReadLine();
            if (id == "0")
            {
                Console.Clear();
                return;
            }

            var req = requests.FirstOrDefault(p => p[0].Equals(id, StringComparison.OrdinalIgnoreCase));
            if (req == null)
            {
                UII.ShoWarning("Not Found", "No request with ID " + id);
                return;
            }

            pendrequest.ShowRequest(req);
            Console.Write(pad + "Press any key to go back...");
            Console.ReadKey();
            Console.Clear();
        }
    }
    class Declinedreq
    {
        public static void viewdeclined()
        {
            Approvedreq.ViewRequests("Denied.txt", "DECLINED REQUESTS");
        }
    }
    class RegisterHouseholdInfo
    {
        static private string houseID;
        static private string userID;
        static private string currentOwner;
        static private string address;
        static private string waterStatus;
        static private string memberCount;
        static private string containerID;

        public static string registerHouseID()
        {
            // preview only, nothing is saved yet
            return accountmanager.PeekId("HouseIDcount.txt", "H");
        }

        public static void Regishouseinfo()
        {
            bool again = false;
            int boxWidth = 40;
            int leftPad = Math.Max(0, (Console.WindowWidth - boxWidth) / 2);
            string pad = new string(' ', leftPad);
            while (!again)
            {
                Console.WriteLine(pad + "╔════════════════════════════════════════════════╗");
                Console.WriteLine(pad + "║                                                ║");
                Console.WriteLine(pad + "║              HOUSEHOLD INFORMATION             ║");
                Console.WriteLine(pad + "║                                                ║");
                Console.WriteLine(pad + "╠════════════════════════════════════════════════╣");
                Console.WriteLine(pad + "║                                                ║");
                Console.WriteLine(pad + "║                                                ║");
                Console.WriteLine(pad + "║        Enter Household Information:            ║");
                Console.WriteLine(pad + "║                                                ║");
                Console.WriteLine(pad + "║                                                ║");
                Console.WriteLine(pad + "╚════════════════════════════════════════════════╝");
                Console.Write(pad + "User ID or press 0 to exit: ");
                userID = Console.ReadLine();
                if (userID == "0")
                {
                    Console.Clear();
                    return;
                }
                if (string.IsNullOrEmpty(userID) || userID[0] != 'C' || !int.TryParse(userID.Substring(1), out int idNum) || userID[1] == '0')
                {
                    Console.Clear();
                    UII.ShoWarning("Invalid", "User ID only customer accounts can register");
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }
                bool userExists = false;
                foreach (string line in File.ReadAllLines("Customer.txt"))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split(',');
                    if (parts[0] == userID)
                    {
                        userExists = true;
                        break;
                    }
                }

                if (!userExists)
                {
                    UII.ShoWarning("Error", "User does not exist");
                    Console.Clear();
                    return;
                }

                bool userDuplicate = false;
                foreach (string line in File.ReadAllLines("HouseholdInfo.txt"))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split(',');
                    if (parts.Length >= 2 && parts[1] == userID)
                    {
                        userDuplicate = true;
                        break;
                    }
                }
                if (userDuplicate)
                {
                    Console.WriteLine("User ID cannot have more than one household.");
                    Console.ReadKey();
                    Console.Clear();
                    return;
                }

                Console.WriteLine(pad + "Creating House ID...");
                houseID = registerHouseID();
                Console.WriteLine(pad + "Your House ID is: " + houseID);

                Console.Write(pad + "Current Owner: ");
                currentOwner = Console.ReadLine();
                Console.Write(pad + "Address: ");
                address = Console.ReadLine();
                Console.Write(pad + "Water Status: ");
                waterStatus = Console.ReadLine();
                Console.Write(pad + "Member count: ");
                memberCount = Console.ReadLine();
                containerID = accountmanager.PeekId("ContainerID.txt", "L");

                Console.Clear();
                readhouseinfo();
                Console.WriteLine(pad + "Save Household Information? (Y/N)");
                string decision = Console.ReadLine();
                if (decision == "Y" || decision == "y")
                {
                    savehousedata();
                    again = true;
                }
                else
                {
                    Console.Clear();
                    LoadUi.loadUI(pad + "Household Information not saved.");
                    Console.ReadKey();
                    Console.Clear();
                    break;
                }
            }
        }

        public static void savehousedata()
        {
            Console.Clear();

            houseID = accountmanager.CreateId("HouseIDcount.txt", "H");
            containerID = accountmanager.CreateId("ContainerID.txt", "L");

            // Save to HouseID.txt
            string housefile = "HouseID.txt";
            List<string> ids = File.Exists(housefile)
                ? File.ReadAllLines(housefile).Where(l => !string.IsNullOrWhiteSpace(l)).ToList()
                : new List<string>();
            ids.Add(houseID + ",");
            File.WriteAllLines(housefile, ids);

            // Save to HouseholdInfo.txt
            List<string> lines = File.Exists("HouseholdInfo.txt")
                ? File.ReadAllLines("HouseholdInfo.txt").Where(l => !string.IsNullOrWhiteSpace(l)).ToList()
                : new List<string>();
            lines.Add(houseID + "," + userID + "," + currentOwner + "," + address + "," + waterStatus + "," + memberCount + "," + containerID);
            File.WriteAllLines("HouseholdInfo.txt", lines);

            loadingscreen.loading();
            Console.Clear();
            LoadUi.loadUI("Household Information registered successfully!\nYour House ID is: " + houseID);
            Console.ReadKey();
            Console.Clear();
        }

        public static void readhouseinfo()
        {
            int uiWidth = 69;
            int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
            string pad = new string(' ', leftPad);
            Console.Clear();
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + "                            Household Information                         ");
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + "House ID: " + houseID.PadRight(50) + "|");
            Console.WriteLine(pad + "User ID: " + userID.PadRight(50) + "|");
            Console.WriteLine(pad + "Current Owner: " + currentOwner.PadRight(50) + "|");
            Console.WriteLine(pad + "Address: " + address.PadRight(50) + "|");
            Console.WriteLine(pad + "Water Status: " + waterStatus.PadRight(50) + "|");
            Console.WriteLine(pad + "Member Count: " + memberCount.PadRight(50) + "|");
            Console.WriteLine(pad + "Container ID: " + containerID.PadRight(50) + "|");
            Console.WriteLine(pad + "===========================================================================");
        }
    }
    class houseid
    {

        public static void searchHouseID()
        {
            int uiWidth = 69;
            int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
            string pad5 = new string(' ', leftPad);
            Console.WriteLine(pad5 + "╔════════════════════════════════════════════════╗");
            Console.WriteLine(pad5 + "║                                                ║");
            Console.WriteLine(pad5 + "║                   FIND RECORD                  ║");
            Console.WriteLine(pad5 + "║                                                ║");
            Console.WriteLine(pad5 + "╠════════════════════════════════════════════════╣");
            Console.WriteLine(pad5 + "║                                                ║");
            Console.WriteLine(pad5 + "║        Enter a HouseID or a UserID             ║");
            Console.WriteLine(pad5 + "║                                                ║");
            Console.WriteLine(pad5 + "╚════════════════════════════════════════════════╝");
            Console.Write(pad5 + "  Input HouseID or UserID: ");
            string houseID = Console.ReadLine();
            Console.Clear();
            string[] houseIDs = File.ReadAllLines("HouseholdInfo.txt");

            for (int i = 0; i < houseIDs.Length; i++)
            {
                int uiWidth2 = 69;
                int leftPad1 = Math.Max(0, (Console.WindowWidth - uiWidth2) / 2);
                string pad = new string(' ', leftPad1);
                string[] parts = houseIDs[i].Split(',');
                if (parts.Length < 7) continue;
                if (parts[0] != houseID && parts[1] != houseID) continue;
                File.ReadAllLines("WaterDelivery.txt");
                {
                    foreach(string lines in File.ReadAllLines("WaterDelivery.txt"))
                    {
                        string[] part2 = lines.Split(',');
                        if ( part2[9] == "Delivered")
                        {
                            foreach(string op in File.ReadAllLines("HouseholdInfo.txt"))
                            {
                                string[] part3 = op.Split(',');
                                part3[4] = "Claimed";
                                
                            }
                       }
                    }
                }
                if (parts.Length >= 1 && parts[0] == houseID || parts[1] == houseID)
                {
                    Console.WriteLine(pad + "|===========================================================================|");
                    Console.WriteLine(pad + "|                           Household Information                           |");
                    Console.WriteLine(pad + "|===========================================================================|");
                    Console.WriteLine(pad + "|" + " House Found!!".PadRight(75) + "|");
                    Console.WriteLine(pad + "|" + (" House ID: " + parts[0]).PadRight(75) + "|");
                    Console.WriteLine(pad + "|" + (" User ID: " + parts[1]).PadRight(75) + "|");
                    Console.WriteLine(pad + "|" + (" [1]Current Owner: " + parts[2]).PadRight(75) + "|");
                    Console.WriteLine(pad + "|" + (" [2]Address: " + parts[3]).PadRight(75) + "|");
                    Console.WriteLine(pad + "|" + (" [3]Water Status: " + parts[4]).PadRight(75) + "|");
                    Console.WriteLine(pad + "|" + (" [4]Member Count: " + parts[5]).PadRight(75) + "|");
                    Console.WriteLine(pad + "|" + (" Container ID: " + parts[6]).PadRight(75) + "|");
                    Console.WriteLine(pad + "|===========================================================================|");
                    Console.Write(pad + "[E]. Edit        [D]. Delete     [B]. Back");
                    Console.WriteLine();
                    Console.Write(pad + "Enter Choice: ");
                    string deci = Console.ReadLine().ToUpper();

                    if (deci == "E")
                    {
                        edithouseinfo(parts[0]);
                    }
                    else if (deci == "D")
                    {
                        deletehousehold(i, parts[0]);
                    }
                    Console.ReadKey();
                    Console.Clear();
                    return;
                }

            }
            UII.ShoWarning("House ID not found!", "Pls Register HouseID First");
            Console.ReadKey();
            Console.Clear();
            return;


        }

        static void edithouseinfo(string houseID)
        {
            string[] lines = File.ReadAllLines("HouseholdInfo.txt");
            int row = -1;
            string[] parts = null;
            /* if (row == -1)
             {
                 UII.ShoWarning("Not Found", "No household with ID " + houseID);
                 return;
             }*/

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                string[] parts1 = lines[i].Split(',');
                if (parts1.Length >= 7 && parts1[0].Equals(houseID, StringComparison.OrdinalIgnoreCase))
                {
                    row = i;
                    parts = parts1;
                    break;
                }
            }



            int uiWidth = 69;
            int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
            string pad = new string(' ', leftPad);

            void ShowHousehold(string[] parts1)
            {
                Console.Clear();
                Console.WriteLine(pad + "|===========================================================================|");
                Console.WriteLine(pad + "|                           Household Information                           |");
                Console.WriteLine(pad + "|===========================================================================|");
                Console.WriteLine(pad + "|" + " House Found!!".PadRight(75) + "|");
                Console.WriteLine(pad + "|" + (" House ID: " + parts1[0]).PadRight(75) + "|");
                Console.WriteLine(pad + "|" + (" User ID: " + parts1[1]).PadRight(75) + "|");
                Console.WriteLine(pad + "|" + (" [1]Current Owner: " + parts1[2]).PadRight(75) + "|");
                Console.WriteLine(pad + "|" + (" [2]Address: " + parts1[3]).PadRight(75) + "|");
                Console.WriteLine(pad + "|" + (" [3]Water Status: " + parts1[4]).PadRight(75) + "|");
                Console.WriteLine(pad + "|" + (" [4]Member Count: " + parts1[5]).PadRight(75) + "|");
                Console.WriteLine(pad + "|" + (" Container ID: " + parts1[6]).PadRight(75) + "|");
                Console.WriteLine(pad + "|===========================================================================|");
            }

            ShowHousehold(parts);

            string[] editParts = (string[])parts.Clone();
            bool changed = false;

            while (true)
            {
                Console.Write("Enter number to edit (0 = done): ");
                string field = Console.ReadLine();
                if (field == "0") break;

                int index;
                switch (field)
                {
                    case "1": index = 2; break;
                    case "2": index = 3; break;
                    case "3": index = 4; break;
                    case "4": index = 5; break;
                    case "5": index = 6; break;
                    default:
                        UII.ShoWarning("Erorr!!", "Input Invalid");
                        continue;
                }

                Console.Write("New value: ");
                editParts[index] = Console.ReadLine().Replace(",", ";");
                changed = true;
            }

            if (changed)
            {
                lines[row] = string.Join(",", editParts);
                File.WriteAllLines("HouseholdInfo.txt", lines);

                ShowHousehold(editParts);
                Console.WriteLine("Updated! Press any key to continue...");
                Console.ReadKey();
            }
        }
        public static void deletehousehold(int i, string houseID)
        {

            Console.Write("Delete this household? (Y/N): ");
            if (Console.ReadLine().ToUpper() == "Y")
            {
                List<string> lines = File.ReadAllLines("HouseholdInfo.txt").ToList();

                if (i >= 0 && i < lines.Count)
                {
                    lines.RemoveAt(i);
                    File.WriteAllLines("HouseholdInfo.txt", lines);
                }



                Console.WriteLine("Household deleted.");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    class accountmanager : accountdata
    {
        public static void removeAccount()
        {

            int uiWidth = 30;
            int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
            string pad = new string(' ', leftPad);
            bool again = false;
            while (!again)
            {
                Console.WriteLine(pad + "╔════════════════════════════════════════════════╗");
                Console.WriteLine(pad + "║                                                ║");
                Console.WriteLine(pad + "║                 REMOVE ACCOUNT                 ║");
                Console.WriteLine(pad + "║                                                ║");
                Console.WriteLine(pad + "╠════════════════════════════════════════════════╣");
                Console.WriteLine(pad + "║                                                ║");
                Console.WriteLine(pad + "║                                                ║");
                Console.WriteLine(pad + "║        Type the username to delete             ║");
                Console.WriteLine(pad + "║                                                ║");
                Console.WriteLine(pad + "║                                                ║");
                Console.WriteLine(pad + "╚════════════════════════════════════════════════╝");
                Console.Write(pad + "  Enter the username to remove: ");
                string usernameToRemove = Console.ReadLine();
                if (usernameToRemove == "")
                {
                    Console.Clear();
                    UII.ShoWarning("Invalid Input", "Username cannot be empty.");
                    again = false;
                    Console.Clear();
                    continue;
                }
                if(usernameToRemove == "0")
                {
                    Console.Clear();
                    return;
                }
                if (usernameToRemove == "111")
                {
                    Console.Clear();
                    UII.ShoWarning("Invalid Request", "You cannot remove the default admin account.");
                    again = false;
                    continue;
                }
                // To load the account data from fils 
                accountdata.load();
                
                // just a checker to see if username exists in any of the files
                bool found = false;
                string[] updatedLines1 = lines1.Where(line => !line.StartsWith(usernameToRemove + ",")).ToArray();
                string[] updatedLines2 = lines2.Where(line => !line.StartsWith(usernameToRemove + ",")).ToArray();
                string[] updatedLines3 = lines.Where(line => !line.StartsWith(usernameToRemove + ",")).ToArray();
                if (updatedLines1.Length < lines1.Length || updatedLines2.Length < lines2.Length || updatedLines3.Length < lines.Length)
                {
                    found = true;
                    // Write the updated data back to the files
                    Console.Write("Do you want to delete this account(Y/N)");
                    string deci = Console.ReadLine().ToUpper();
                    if (deci == "Y")
                    {
                        File.WriteAllLines("Admin.txt", updatedLines1);
                        File.WriteAllLines("Employee.txt", updatedLines2);
                        File.WriteAllLines("Customer.txt", updatedLines3);
                    }
                    else if(deci == "N")
                    {
                        Console.Clear();
                        UII.ShoWarning("Account not removed", "Returning to menu");
                        again = true;
                        return;
                    }

                }
                if (found)
                {
                    Console.WriteLine(pad + $"Account with username '{usernameToRemove}' has been removed.");
                    again = true;
                    Console.ReadKey();
                    return;
                }
                else
                {
                    UII.ShoWarning(pad + "No account found with username:  ", $"{usernameToRemove}");
                    again = false;
                }
            }

        }
        public static string PeekId(string countFile, string letter)
        {
            int number = 0;
            if (File.Exists(countFile))
            {
                string text = File.ReadAllText(countFile);
                if (text != "")
                    number = Convert.ToInt32(text);
            }
            number = number + 1;

            string zeros = "";
            if (number < 10) zeros = "000";
            else if (number < 100) zeros = "00";
            else if (number < 1000) zeros = "0";

            return letter + zeros + number;
        }
        public static string CreateId(string countFile, string letter)
        {
            int number = 0;

            if (File.Exists(countFile))
            {
                string text = File.ReadAllText(countFile);

                if (text != "")
                {
                    number = Convert.ToInt32(text);
                }
            }
            number = number + 1;
            File.WriteAllText(countFile, number + "");

            string zeros = "";

            if (number < 10)
                zeros = "000";
            else if (number < 100)
                zeros = "00";
            else if (number < 1000)
                zeros = "0";

            return letter + zeros + number;
        }
        public static void createAccount()
        {
            bool again = false;
            while (!again)
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8; // needed for the box characters

                int uiWidth = 30;
                int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
                string pad = new string(' ', leftPad);

                Console.WriteLine(pad + "╔════════════════════════════════════════════════╗");
                Console.WriteLine(pad + "║                                                ║");
                Console.WriteLine(pad + "║                 CHOOSE A ROLE                  ║");
                Console.WriteLine(pad + "║                                                ║");
                Console.WriteLine(pad + "╠════════════════════════════════════════════════╣");
                Console.WriteLine(pad + "║                                                ║");
                Console.WriteLine(pad + "║        [1]  Admin                              ║");
                Console.WriteLine(pad + "║        [2]  Employee                           ║");
                Console.WriteLine(pad + "║        [3]  Customer                           ║");
                Console.WriteLine(pad + "║                                                ║");
                Console.WriteLine(pad + "║        [0]  Back                               ║");
                Console.WriteLine(pad + "║                                                ║");
                Console.WriteLine(pad + "╚════════════════════════════════════════════════╝");
                Console.Write(pad + "  Enter your choice: ");
                string roleChoice = Console.ReadLine();
                string usern = "";
                string datafile = "";
                string countFile = "";
                string letter = "";
                if (roleChoice == "0")
                {
                    Console.Clear();

                    return;
                }
                if (roleChoice == "1")
                {
                    countFile = "AdminCount.txt";
                    letter = "A";
                    datafile = "Admin.txt";
                    again = true;
                }
                else if (roleChoice == "2")
                {
                    countFile = "EmployeeCount.txt";
                    letter = "E";
                    datafile = "Employee.txt";
                    again = true;
                }
                else if (roleChoice == "3")
                {
                    countFile = "CustomerCount.txt";
                    letter = "C";
                    datafile = "Customer.txt";
                    again = true;
                }
                else
                {
                    Console.Clear();
                    UII.ShoWarning("Invalid choice","Please try again.");
                    again = false;
                    continue;
                }
                Console.Write("Enter new password: ");
                string newpass = Console.ReadLine();
                Console.WriteLine();
                Console.Write("Confirm Password: ");
                string confpass = Console.ReadLine();

                if (string.IsNullOrEmpty(newpass) || string.IsNullOrEmpty(confpass))
                {
                    Console.WriteLine("Username or Password cannot be empty.");
                    again = false;
                    return;
                }
                if (confpass != newpass)
                {
                    UII.ShoWarning("SECURITY ALERT: ", "Passwords do not match! Please try again.");
                    continue;
                }
                else
                {
                    usern = CreateId(countFile, letter);
                    List<string> accountLines = File.Exists(datafile)
                        ? File.ReadAllLines(datafile)
                              .Where(l => !string.IsNullOrWhiteSpace(l)).ToList()
                        : new List<string>();
                    accountLines.Add(usern + "," + newpass);
                    File.WriteAllLines(datafile, accountLines);
                    Console.WriteLine("Account created successfully! Your username is: " + usern);
                    Console.ReadKey();
                }


            }
        }
    }

    class Employee : Info
    {
        public static void employee()
        {
            int uiWidth = 69;
            int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
            string pad = new string(' ', leftPad);
            bool again = false;

            while (!again)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(pad + @"╔═════════════════════════════════════════════════════════════════════════╗");
                Console.WriteLine(pad + @"║                                                                         ║");
                Console.WriteLine(pad + @"║              ___  __  __  ___  _      ___  __   __ ___  ___             ║");
                Console.WriteLine(pad + @"║             | __||  \/  || _ \| |    / _ \ \ \ / /| __|| __|            ║");
                Console.WriteLine(pad + @"║             | _| | |\/| ||  _/| |__ | (_) | \ V / | _| | _|             ║");
                Console.WriteLine(pad + @"║             |___||_|  |_||_|  |____| \___/   |_|  |___||___|            ║");
                Console.WriteLine(pad + @"║                                                                         ║");
                Console.WriteLine(pad + @"╠════════════════════╦════════════════════════════════════════════════════╣");
                Console.WriteLine(pad + @"║                    ║                                                    ║");
                Console.WriteLine(pad + @"║      .-----.       ║                                                    ║");
                Console.WriteLine(pad + @"║     /       \      ║          [ 1 ]  >  Register HouseHold info         ║");
                Console.WriteLine(pad + @"║    |  o   o  |     ║          [ 2 ]  >  Search HouseID                  ║");
                Console.WriteLine(pad + @"║    |    <    |     ║          [ 3 ]  >  View Requests                   ║");
                Console.WriteLine(pad + @"║    |  \___/  |     ║          [ 4 ]  >  View Records                    ║");
                Console.WriteLine(pad + @"║     \       /      ║          [ 5 ]  >  Delivery                        ║");
                Console.WriteLine(pad + @"║      '-----'       ║          [ 0 ]  >  Logout                          ║");
                Console.WriteLine(pad + @"║                    ║                                                    ║");
                Console.WriteLine(pad + @"╚════════════════════╩════════════════════════════════════════════════════╝");
                Console.WriteLine();
                Console.ResetColor();

                Console.Write(pad + "Enter your choice: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Clear();
                    RegisterHouseholdInfo.Regishouseinfo();
                }

                else if (choice == "2")
                {
                    Console.Clear();
                    houseid.searchHouseID();
                }
                else if (choice == "3")
                {
                    Console.Clear();
                    pendrequest.viewPendingRequests();
                }
                else if (choice == "4")
                {
                    Console.Clear();
                    viewreco.viewrecord();
                }
                else if (choice == "5")
                {
                    Console.Clear();
                    delivery.deliveryMenu();
                }
                else if (choice == "0")
                {
                    Console.Clear();
                    again = true;
                    Info.currentuser = " ";
                    loadingscreen.logout();
                    Console.Clear();
                    format.form();
                    break;
                }
                else
                {
                    UII.ShoWarning("Invalid Input", "Please choose 3 or 0");
                }
            }
        }


    }
    class pendrequest
    {
        public static void viewPendingRequests()
        {
            var requests = File.ReadAllLines("Pending.txt")
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Select(l => l.Split(','))
                .Where(p => p.Length >= 14 && p[13] == "Pending")
                .ToList();

            int uiWidth = 69;
            int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
            string pad = new string(' ', leftPad);

            Console.Clear();
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + "                            PENDING REQUESTS                             ");
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + "  Request ID   House ID   User ID");
            bool any = false;
            
           foreach (var p in requests)
            {
                any = true;
                Console.WriteLine(pad + "  " + p[0].PadRight(13) + p[1].PadRight(11) + p[2]);
            }
            if (!any) Console.WriteLine(pad + "  (no pending requests)");
            Console.WriteLine(pad + "===========================================================================");

            Console.Write(pad + "Enter Request ID to open (0 = back): ");
            string id = Console.ReadLine();
            if (id == "0")
            {
                Console.Clear();
                return;
            }

            var req = requests.FirstOrDefault(p => p[0].Equals(id, StringComparison.OrdinalIgnoreCase));
            if (req == null)
            {
                UII.ShoWarning("Not Found", "No request with ID " + id);
                return;
            }

            ShowRequest(req);
            Console.Write(pad + "[E]dit new values   [A]pprove   [D]eny   [B]ack: ");
            string choice = Console.ReadLine().ToUpper();

            if (choice == "E")
            {
                while (true)
                {
                    Console.Write("Enter number to edit (0 = done): ");
                    string field = Console.ReadLine();
                    if (field == "0") break;

                    int index;
                    switch (field)
                    {
                        case "1": index = 8; break;
                        case "2": index = 9; break;
                        case "3": index = 10; break;
                        case "4": index = 11; break;
                        case "5": index = 12; break;
                        default:
                            UII.ShoWarning("Erorr!!", "Input Invalid");
                            continue;
                    }

                    Console.Write("New value: ");
                    req[index] = Console.ReadLine().Replace(",", ";");
                }
                UpdateRequest(req);
                ShowRequest(req);
                Console.Write(pad + "[A]pprove   [D]eny   [B]ack: ");
                choice = Console.ReadLine().ToUpper();
            }

            if (choice == "A" || choice == "D")
            {
                if (choice == "D")
                {
                    Console.Write(pad + "Reason for decline: ");
                    string reason = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(reason)) reason = "-";
                    Array.Resize(ref req, 15);
                    req[14] = reason.Replace(",", ";");
                }

                req[13] = (choice == "A") ? "Approved" : "Denied";
                UpdateRequest(req);

                if (choice == "A")
                {
                    string[] hh = File.ReadAllLines("HouseholdInfo.txt");
                    for (int i = 0; i < hh.Length; i++)
                    {
                        string[] hp = hh[i].Split(',');
                        if (hp.Length >= 7 && hp[0] == req[1])
                        {
                            hh[i] = string.Join(",", req[1], req[2], req[8], req[9], req[10], req[11], req[12]);
                            break;
                        }
                    }
                    File.WriteAllLines("HouseholdInfo.txt", hh);
                    AppendLine("Approved.txt", string.Join(",", req));
                }
                else
                {
                    AppendLine("Denied.txt", string.Join(",", req));
                }

                Console.Clear();
                LoadUi.Mail(pad + "Request " + req[0] + " " + req[13]);
                Console.ReadKey();
            }
            else
            {
                Console.Clear();
            }
        }

        static void UpdateRequest(string[] req)
        {
            string[] lines = File.ReadAllLines("Pending.txt");
            for (int i = 0; i < lines.Length; i++)
            {
                string[] p = lines[i].Split(',');
                if (p.Length >= 14 && p[0].Equals(req[0], StringComparison.OrdinalIgnoreCase))
                {
                    lines[i] = string.Join(",", req);
                }
            }
            File.WriteAllLines("Pending.txt", lines);
        }

        static void AppendLine(string file, string line)
        {
            List<string> list = File.Exists(file)
                ? File.ReadAllLines(file).Where(l => !string.IsNullOrWhiteSpace(l)).ToList()
                : new List<string>();
            list.Add(line);
            File.WriteAllLines(file, list);
        }

        public static void ShowRequest(string[] r)
        {
            int uiWidth = 69;
            int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
            string pad = new string(' ', leftPad);

            string Cut(string s, int w)
            {
                if (s == null) s = "";
                return s.Length > w ? s.Substring(0, w - 3) + "..." : s.PadRight(w);
            }

            void Row(string label, string before, string after)
            {
                Console.WriteLine(pad + label.PadRight(15) + Cut(before, 30) + Cut(after, 30));
            }

            Console.Clear();
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + "                Request " + r[0] + "  (" + r[13] + ")");
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + new string(' ', 15) + "BEFORE".PadRight(30) + "AFTER");
            Console.WriteLine(pad + "===========================================================================");
            Row("[1]Owner:", r[3], "|" + r[8]);
            Row("[2]Address:", r[4], "|" + r[9]);
            Row("[3]Status:", r[5], "|" + r[10]);
            Row("[4]Member Count:", r[6], "|" + r[11]);
            Row("[5]Container ID:", r[7], "|" + r[12]);
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + "House ID: " + r[1] + "    User ID: " + r[2]);
            if (r.Length > 14 && r[13] == "Denied")
                Console.WriteLine(pad + "Decline Reason: " + r[14]);
        }
        public static void waterrequest(string[] r) 
        {
            var requests = File.ReadAllLines("WaterRequest.txt")
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Select(l => l.Split(','))
                .Where(p => p.Length >= 14 && p[13] == "Pending" || p[13] == "Delivered")
                .ToList();

            int uiWidth = 69;
            int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
            string pad = new string(' ', leftPad);

            string Cut(string s, int w)
            {
                if (s == null) s = "";
                return s.Length > w ? s.Substring(0, w - 3) + "..." : s.PadRight(w);
            }

            void Row(string label, string before, string after)
            {
                Console.WriteLine(pad + label.PadRight(15) + Cut(before, 30) + Cut(after, 30));
            }

            Console.Clear();
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + "                Request " + r[0] + "  (" + r[13] + ")");
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + new string(' ', 15) + "BEFORE".PadRight(30) + "AFTER");
            Console.WriteLine(pad + "===========================================================================");
            Row("Owner:", r[3], "|" + r[8]);
            Row("Address:", r[4], "|" + r[9]);
            Row("Status:", r[5], "|" + r[10]);
            Row("Member Count:", r[6], "|" + r[11]);
            Row("Container ID:", r[7], "|" + r[12]);
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + "House ID: " + r[1] + "    User ID: " + r[2]);
        }
    }



    
    
    class delivery
    {
        public static string GetDeliveryDate(int cap)
        {
            DateTime day = DateTime.Today;
            while (true)
            {
                int count = 0;
                if (File.Exists("WaterDelivery.txt"))
                {
                    foreach (string line in File.ReadAllLines("WaterDelivery.txt"))
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        string[] p = line.Split(',');
                        if (p.Length >= 10 && p[8] == day.ToString("yyyy-MM-dd")) count++;
                    }
                }
                if (count < cap) return day.ToString("yyyy-MM-dd");
                day = day.AddDays(1);
            }
        }

        public static void deliveryMenu()
        {
            bool back = false;
            while (!back)
            {
                int uiWidth = 69;
                int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
                string pad = new string(' ', leftPad);

                Console.Clear();
                Console.WriteLine(pad + "===========================================================================");
                Console.WriteLine(pad + "                              DELIVERY MENU                                ");
                Console.WriteLine(pad + "===========================================================================");
                Console.WriteLine(pad + "  [1] View Pending Water Requests");
                Console.WriteLine(pad + "  [0] Back");
                Console.WriteLine(pad + "===========================================================================");
                Console.Write(pad + "Enter your choice: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    viewDeliveries();
                }
                else if (choice == "0")
                {
                    back = true;
                }
                else
                {
                    UII.ShoWarning("Invalid Input", "Please choose 1 or 0");
                }
            }
            Console.Clear();
        }

        public static void viewDeliveries()
        {
            var requests = File.ReadAllLines("WaterDelivery.txt")
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Select(l => l.Split(','))
                .Where(p => p.Length >= 11 && p[9] == "Pending")
                .ToList();

            int uiWidth = 69;
            int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
            string pad = new string(' ', leftPad);

            string Cut(string s, int w)
            {
                if (s == null) s = "";
                return s.Length > w ? s.Substring(0, w - 3) + "..." : s.PadRight(w);
            }

            Console.Clear();
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + "                         PENDING WATER REQUESTS                          ");
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + "  Req ID       House ID   Current Owner       Address");
            bool any = false;
            foreach (var p in requests)
            {
                any = true;
                Console.WriteLine(pad + "  " + p[0].PadRight(13) + p[1].PadRight(11) + Cut(p[3], 20) + Cut(p[4], 22));
            }
            if (!any) Console.WriteLine(pad + "  (no pending water requests)");
            Console.WriteLine(pad + "===========================================================================");

            Console.Write(pad + "Enter Request ID to open (0 = back): ");
            string id = Console.ReadLine();
            if (id == "0")
            {
                Console.Clear();
                return;
            }

            var req = requests.FirstOrDefault(p => p[0].Equals(id, StringComparison.OrdinalIgnoreCase));
            if (req == null)
            {
                UII.ShoWarning("Not Found", "No request with ID " + id);
                return;
            }

            ShowDelivery(req);
            Console.Write(pad + "[D]elivered   [B]ack: ");
            string choice = Console.ReadLine().ToUpper();

            if (choice == "D")
            {
                string[] lines = File.ReadAllLines("WaterDelivery.txt");
                for (int i = 0; i < lines.Length; i++)
                {
                    string[] p = lines[i].Split(',');
                    if (p.Length >= 11 && p[0].Equals(req[0], StringComparison.OrdinalIgnoreCase))
                    {
                        p[9] = "Delivered";
                        if (p.Length < 13) Array.Resize(ref p, 13);
                        if (p[11] == null) p[11] = "-";
                        p[12] = DateTime.Today.ToString("yyyy-MM-dd");
                        lines[i] = string.Join(",", p);
                    }
                }
                File.WriteAllLines("WaterDelivery.txt", lines);

                string[] hh = File.ReadAllLines("HouseholdInfo.txt");
                for (int j = 0; j < hh.Length; j++)
                {
                    string[] hp = hh[j].Split(',');
                    if (hp.Length >= 7 && hp[0].Equals(req[1], StringComparison.OrdinalIgnoreCase))
                    {
                        hp[4] = "Claimed";
                        hh[j] = string.Join(",", hp);
                    }
                }
                File.WriteAllLines("HouseholdInfo.txt", hh);

                Console.Clear();
                LoadUi.Mail("Water Request " + req[0] + " Delivered");
                Console.ReadKey();
            }
            else
            {
                Console.Clear();
            }
        }

        public static void ShowDelivery(string[] d)
        {
            int uiWidth = 69;
            int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
            string pad = new string(' ', leftPad);

            Console.Clear();
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + "                  Water Request " + d[0] + "  (" + d[9] + ")");
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + "House ID:        " + d[1]);
            Console.WriteLine(pad + "User ID:         " + d[2]);
            Console.WriteLine(pad + "Current Owner:   " + d[3]);
            Console.WriteLine(pad + "Address:         " + d[4]);
            Console.WriteLine(pad + "Member Count:    " + d[5]);
            Console.WriteLine(pad + "Water Amount:    " + d[6] + " L");
            Console.WriteLine(pad + "Schedule ID:     " + d[7]);
            Console.WriteLine(pad + "Delivery Date:   " + d[8]);
            Console.WriteLine(pad + "Delivery Status: " + d[9]);
            Console.WriteLine(pad + "Delivery Info:   " + d[10]);
            Console.WriteLine(pad + "Date Requested:  " + (d.Length > 11 ? d[11] : "-"));
            Console.WriteLine(pad + "Date Delivered:  " + (d.Length > 12 ? d[12] : "-"));
            Console.WriteLine(pad + "===========================================================================");
        }
    }
    class Customer : Info
    {

        public static void customer()
        {
            int uiWidth = 69;
            int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
            string pad = new string(' ', leftPad);
            bool again = false;
            while (!again)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(pad + @"╔═════════════════════════════════════════════════════════════════════════╗");
                Console.WriteLine(pad + @"║                                                                         ║");
                Console.WriteLine(pad + @"║              ___  _   _  ___  _____   ___   __  __  ___  ___            ║");
                Console.WriteLine(pad + @"║             / __|| | | |/ __||_   _| / _ \ |  \/  || __|| _ \           ║");
                Console.WriteLine(pad + @"║            | (__ | |_| |\__ \  | |  | (_) || |\/| || _| |   /           ║");
                Console.WriteLine(pad + @"║             \___| \___/ |___/  |_|   \___/ |_|  |_||___||_|_\           ║");
                Console.WriteLine(pad + @"║                                                                         ║");
                Console.WriteLine(pad + @"╠════════════════════╦════════════════════════════════════════════════════╣");
                Console.WriteLine(pad + @"║                    ║                                                    ║");
                Console.WriteLine(pad + @"║                    ║                                                    ║");
                Console.WriteLine(pad + @"║     .-------.      ║          [ 1 ]  >  View House Details              ║");
                Console.WriteLine(pad + @"║   .'  .---.  '.    ║          [ 2 ]  >  Submit a Request                ║");
                Console.WriteLine(pad + @"║  <   ( (O) )   >   ║          [ 3 ]  >  View Requests Made              ║");
                Console.WriteLine(pad + @"║   '.  '---'  .'    ║          [ 0 ]  >  Exit                            ║");
                Console.WriteLine(pad + @"║     '-------'      ║                                                    ║");
                Console.WriteLine(pad + @"║                    ║                                                    ║");
                Console.WriteLine(pad + @"║                    ║                                                    ║");
                Console.WriteLine(pad + @"╚════════════════════╩════════════════════════════════════════════════════╝");
                Console.WriteLine();
                Console.Write(pad + "Enter your choice: ");
                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    Console.Clear();
                    editHouseholdRequest();
                    // viewhousedetails();
                    Console.Clear();
                }
                else if (choice == "2")
                {
                    Console.Clear();
                    SubmitRequest();
                }
                else if (choice == "3")
                {
                    Console.Clear();
                    viewRequest();
                }
                else if (choice == "0")
                {
                    again = true;
                    Info.currentuser = " ";
                    Console.Clear();
                    loadingscreen.logout();
                    Console.Clear();
                    format.form();
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid Input Pls choose 1, 2 or 0!");
                    Console.ReadKey();
                }
            }




        }
        public static void viewRequest()
        {
            WaterRequestStore.Load();
            var water = WaterRequestStore.All
                .Where(r => r.UserId == currentuser)
                .ToList();

            var household = File.Exists("Pending.txt")
                ? File.ReadAllLines("Pending.txt")
                    .Where(l => !string.IsNullOrWhiteSpace(l))
                    .Select(l => l.Split(','))
                    .Where(p => p.Length >= 14 && p[2] == currentuser)
                    .ToList()
                : new List<string[]>();

            int uiWidth = 69;
            int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
            string pad = new string(' ', leftPad);

            Console.Clear();
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + "                            YOUR REQUESTS                                ");
            Console.WriteLine(pad + "===========================================================================");
            Console.WriteLine(pad + "  " + "Req ID".PadRight(13) + "Type".PadRight(13) + "House ID".PadRight(11) + "Status");
            bool any = false;
            foreach (var p in household)
            {
                any = true;
                Console.WriteLine(pad + "  " + p[0].PadRight(13) + "Household".PadRight(13) + p[1].PadRight(11) + p[13]);
            }
            foreach (WaterRequest r in water)
            {
                any = true;
                Console.WriteLine(pad + "  " + r.Id.PadRight(13) + "Water".PadRight(13) + r.HouseId.PadRight(11) + r.Status);
            }
            if (!any) Console.WriteLine(pad + "  (no requests found)");
            Console.WriteLine(pad + "===========================================================================");

            Console.Write(pad + "Enter Request ID to view details (0 = back): ");
            string id = Console.ReadLine();
            if (id == "0" || string.IsNullOrWhiteSpace(id))
            {
                Console.Clear();
                return;
            }

            WaterRequest req = WaterRequestStore.Get(id);
            if (req != null && req.UserId == currentuser)
            {
                viewreco.ShowWaterRequest(req);
                Console.Write(pad + "Press any key to go back...");
                Console.ReadKey();
                Console.Clear();
                return;
            }

            string[] hreq = household.FirstOrDefault(p => p[0].Equals(id, StringComparison.OrdinalIgnoreCase));
            if (hreq != null)
            {
                pendrequest.ShowRequest(hreq);
                Console.Write(pad + "Press any key to go back...");
                Console.ReadKey();
                Console.Clear();
                return;
            }

            UII.ShoWarning("Not Found", "No request with ID " + id);
        }   
        public static void viewhousedetails()
        {
            File.ReadAllLines("HouseholdInfo.txt");
            foreach (string line in File.ReadAllLines("HouseholdInfo.txt"))
            {
                string[] parts = line.Split(',');
                if (currentuser == parts[1])
                {
                    int uiWidth = 69;
                    int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
                    string pad = new string(' ', leftPad);
                    Console.Clear();
                    Console.WriteLine(pad + "===========================================================================");
                    Console.WriteLine(pad + "                            Household Information                         ");
                    Console.WriteLine(pad + "===========================================================================");
                    Console.WriteLine(pad + "|House ID: " + parts[0].PadRight(75) + "|");
                    Console.WriteLine(pad + "|User ID: " + parts[1].PadRight(75) + "|");
                    Console.WriteLine(pad + "|[1].Current Owner: " + parts[2].PadRight(75) + "|");
                    Console.WriteLine(pad + "|[2].Address: " + parts[3].PadRight(75) + "|");
                    Console.WriteLine(pad + "|Status: " + parts[4].PadRight(75) + "|");
                    Console.WriteLine(pad + "|[3].Member Count: " + parts[5].PadRight(75) + "|");
                    Console.WriteLine(pad + "|Container ID: " + parts[6].PadRight(75) + "|");
                    Console.WriteLine(pad + "===========================================================================");
                    Console.WriteLine("Press any key to go back");
                    Console.ReadKey();
                    return;
                }

            }
        }
        public static void SubmitRequest()
        {
            bool again = false;
            while (!again)
            {
                Console.Clear();
                int uiWidth = 75;
                int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
                string pad = new string(' ', leftPad);

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(pad + @"╔═════════════════════════════════════════════════════════════════════════╗");
                Console.WriteLine(pad + @"║                                                                         ║");
                Console.WriteLine(pad + @"║                 ___  ___   ___   _   _  ___  ___  _____                 ║");
                Console.WriteLine(pad + @"║                | _ \| __| / _ \ | | | || __|/ __||_   _|                ║");
                Console.WriteLine(pad + @"║                |   /| _| | (_) || |_| || _| \__ \  | |                  ║");
                Console.WriteLine(pad + @"║                |_|_\|___| \__\_\ \___/ |___||___/  |_|                  ║");
                Console.WriteLine(pad + @"║                                                                         ║");
                Console.WriteLine(pad + @"╠════════════════════╦════════════════════════════════════════════════════╣");
                Console.WriteLine(pad + @"║                    ║                                                    ║");
                Console.WriteLine(pad + @"║     .--------.     ║                                                    ║");
                Console.WriteLine(pad + @"║     | ====== |     ║        [1]. Edit Household Information             ║");
                Console.WriteLine(pad + @"║     | ====== |     ║                                                    ║");
                Console.WriteLine(pad + @"║     | ====== |     ║        [2]. Water Request                          ║");
                Console.WriteLine(pad + @"║     | ==     |     ║                                                    ║");
                Console.WriteLine(pad + @"║     '--------'     ║        [0]. Back                                   ║");
                Console.WriteLine(pad + @"║                    ║                                                    ║");
                Console.WriteLine(pad + @"╚════════════════════╩════════════════════════════════════════════════════╝");
                Console.ResetColor();
                Console.WriteLine();
                Console.Write(pad + "Enter your choice: ");
                string choice = Console.ReadLine().ToUpper();

                if (choice == "1")
                {
                    Console.Clear();
                    editHouseholdRequest();
                }
                else if (choice == "2")
                {
                    Console.Clear();
                    waterRequest();
                }
                else if (choice == "0")
                {
                    Console.Clear();
                    again = true;
                }
                else
                {
                    UII.ShoWarning("Invalid Input", "Please choose 1, 2 or 0");
                }
            }
        }
        public static void waterRequest()
        {
            string[] lines = File.ReadAllLines("HouseholdInfo.txt");
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split(',');
                if (parts.Length < 7) continue;
                if (currentuser != parts[1]) continue;

                if (parts[4] == "Claimed")
                {
                    UII.ShoWarning("Already Claimed", "This household already received water.");
                    Console.ReadKey();
                    return;
                }

                // avoid duplicate pending water request for same house
                if (File.Exists("WaterDelivery.txt"))
                {
                    foreach (string wl in File.ReadAllLines("WaterDelivery.txt"))
                    {
                        if (string.IsNullOrWhiteSpace(wl)) continue;
                        string[] wp = wl.Split(',');
                        if (wp.Length >= 10 && wp[1] == parts[0] && wp[9] == "Pending")
                        {
                            UII.ShoWarning("Request Exists", "You already have a pending water request.");
                            Console.ReadKey();
                            return;
                        }
                    }
                }

                int members = 0;
                int.TryParse(parts[5], out members);

                string requestId = accountmanager.CreateId("WaterRequestCount.txt", "W");
                string scheduleId = accountmanager.CreateId("ScheduleCount.txt", "S");
                string deliveryDate = delivery.GetDeliveryDate(5);

                WaterRequestStore.Load();
                HouseholdWaterRequest request = new HouseholdWaterRequest(requestId, parts[0], parts[1], members);
                request.Owner = parts[2];
                request.Address = parts[3];
                request.ScheduleId = scheduleId;
                request.DeliveryDate = deliveryDate;
                WaterRequestStore.Add(request);
                WaterRequestStore.Save();

                Console.Clear();
                LoadUi.Mail("Water Request " + requestId + " submitted\nDelivery Date: " + deliveryDate);
                Console.ReadKey();
                return;
            }

            UII.ShoWarning("No Household", "No household record found for your account.");
            Console.ReadKey();
        }
        public static void editHouseholdRequest()
        {
            Console.Clear();
            string[] lines = File.ReadAllLines("HouseholdInfo.txt");
            bool found = false;
            bool loop = false;
            foreach (string line in lines)
            {

                string[] parts = line.Split(',');
                if (parts.Length < 7) continue;
                if (currentuser != parts[1]) continue;
                found = true;

                int uiWidth = 69;
                int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
                string pad = new string(' ', leftPad);
                Console.Clear();
                Console.WriteLine(pad + "===========================================================================");
                Console.WriteLine(pad + "                            Household Information                         ");
                Console.WriteLine(pad + "===========================================================================");
                Console.WriteLine(pad + "House ID: " + parts[0].PadRight(50) + "|");
                Console.WriteLine(pad + "User ID: " + parts[1].PadRight(50) + "|");
                Console.WriteLine(pad + "[1].Current Owner: " + parts[2].PadRight(50) + "|");
                Console.WriteLine(pad + "[2].Address: " + parts[3].PadRight(50) + "|");
                Console.WriteLine(pad + "Status: " + parts[4].PadRight(50) + "|");
                Console.WriteLine(pad + "[3].Member Count: " + parts[5].PadRight(50) + "|");
                Console.WriteLine(pad + "Container ID: " + parts[6].PadRight(50) + "|");
                Console.WriteLine(pad + "===========================================================================");
                Console.WriteLine(pad + "[E]. Edit     [D]. Delete     [B]. Back");
                Console.Write(pad + "Enter your choice: ");
                string choice = Console.ReadLine().ToUpper();

                switch (choice)
                {
                    case "E":
                        {
                            string requestId = accountmanager.CreateId("RequestCount.txt", "R");
                            string[] editParts = (string[])parts.Clone();
                            bool changed = false;
                            if (File.Exists("Pending.txt"))
                            {
                                foreach (string wl in File.ReadAllLines("Pending.txt"))
                                {
                                    if (string.IsNullOrWhiteSpace(wl)) continue;
                                    string[] wp = wl.Split(',');
                                    if (wp.Length >= 10 && wp[1] == parts[0] && wp[10] == "Pending")
                                    {
                                        UII.ShoWarning("Request Exists", "You already have a pending edit request.");
                                        Console.ReadKey();
                                        return;
                                    }
                                }
                            }
                            while (true)
                            {
                                Console.Write("Enter number to edit (0 = done): ");
                                string field = Console.ReadLine();
                                if (field == "B") return;
                                if (field == "0") break;
                                
                                int index;
                                switch (field)
                                {
                                    case "1": index = 2; break;
                                    case "2": index = 3; break;
                                    case "3": index = 5; break;
                                    default:
                                        UII.ShoWarning("Erorr!!", "Input Invalid");
                                        continue;
                                }

                                Console.Write("New value: ");
                                editParts[index] = Console.ReadLine().Replace(",", ";");
                                changed = true;
                            }

                            if (changed)
                            {
                                string requestLine = string.Join(",",
                                    requestId, parts[0], parts[1],
                                    parts[2], parts[3], parts[4], parts[5], parts[6],
                                    editParts[2], editParts[3], editParts[4], editParts[5], editParts[6],
                                    "Pending");

                                string[] existing = File.Exists("Pending.txt")
                                    ? File.ReadAllLines("Pending.txt").Where(l => !string.IsNullOrWhiteSpace(l)).ToArray()
                                    : new string[0];
                                File.WriteAllLines("Pending.txt", existing.Concat(new[] { requestLine }));
                                Console.Clear();
                                LoadUi.Mail("Request " + requestId + " submitted");
                                Console.ReadKey();
                            }
                            return;
                        }

                    case "D":
                        return;

                    case "B":
                        return;
                }

                if (!found)
                    Console.Clear();
                UII.ShoWarning("No Household", "No household record found for your account.");
                loop = true;
                Console.ReadKey();
                return;
            }


        }
    }


    class UII
    {
        public static void ShoWarning(string title, string detail)
        {


            const int W = 56;
            int margin = 0;
            try { margin = Math.Max(0, (Console.WindowWidth - (W + 10)) / 2); } catch { }
            string indent = new string(' ', margin) + "        ";

            void Row(string text, ConsoleColor color = ConsoleColor.Red)
            {
                int left = Math.Max(0, (W - text.Length) / 2);
                int right = Math.Max(0, W - left - text.Length);

                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write(indent + "║");
                Console.ForegroundColor = color;
                Console.Write(new string(' ', left) + text + new string(' ', right));
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("║");
            }

            Console.WriteLine("\n\n");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(indent + "╔" + new string('═', W) + "╗");
            Row("[ W A R N I N G ]");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(indent + "╠" + new string('═', W) + "╣");
            Row("");
            Row(@"   _________   ");
            Row(@"  /         \  ");
            Row(@" |     !     | ");
            Row(@"  \_________/  ");
            Row("");
            Row(title, ConsoleColor.Yellow);
            Row(detail, ConsoleColor.White);
            Row("");
            Row("[  Press any key to continue  ]");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(indent + "╚" + new string('═', W) + "╝");
            Console.ResetColor();

            Console.ReadKey(true);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {

            format.form();

        }
    }

}


