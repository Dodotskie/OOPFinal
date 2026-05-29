using System;
using System.Collections.Generic;

namespace MiniEcoMarket
{
    class Program
    {
        // Collections
        static List<Product>  inventory = new List<Product>();
        static List<Order>    sales     = new List<Order>();
        static List<Farmer>   growers   = new List<Farmer>();
        static List<Customer> buyers    = new List<Customer>();

        static int nextPersonId = 1;
        static int nextItemId   = 1;
        static int nextSaleId   = 1;

        static User activeUser = null;

        // ─────────────────────────────────────────────────────────────────────
        static void Main(string[] args)
        {
            LoadData();

            bool running = true;
            while (running)
            {
                if (activeUser == null)
                    running = MainMenu();
                else if (activeUser is Farmer)
                    FarmerMenu();
                else
                    CustomerMenu();
            }

            SaveData();
            Console.WriteLine("\nThank you for using Mini EcoMarket! Goodbye.");
        }

        //  Load & Save 
        static void LoadData()
        {
            FileManager.LoadUsers(growers, buyers);
            inventory = FileManager.LoadProducts();
            sales     = FileManager.LoadOrders();

            // Set ID counters so new records don't overwrite old ones
            foreach (Farmer f   in growers)   if (f.Id > nextPersonId - 1) nextPersonId = f.Id + 1;
            foreach (Customer c in buyers)    if (c.Id > nextPersonId - 1) nextPersonId = c.Id + 1;
            foreach (Product p  in inventory) if (p.Id > nextItemId - 1)   nextItemId   = p.Id + 1;
            foreach (Order o    in sales)      if (o.OrderId > nextSaleId-1) nextSaleId  = o.OrderId + 1;

            // Reattach sales to matching customers
            foreach (Order o in sales)
            {
                foreach (Customer c in buyers)
                {
                    if (c.Name == o.CustomerName)
                    {
                        c.Orders.Add(o);
                        break;
                    }
                }
            }
        }

        static void SaveData()
        {
            FileManager.SaveUsers(growers, buyers);
            FileManager.SaveProducts(inventory);
            FileManager.SaveOrders(sales);
        }

        static void DisplayHeader(string title)
        {
            Console.Clear();
            Console.WriteLine("===================================");
            Console.WriteLine(title);
            Console.WriteLine("===================================\n");
        }

        static void Pause(string message = "Press Enter to return to the menu...")
        {
            Console.WriteLine();
            Console.Write(message);
            Console.ReadLine();
        }

        //  Main Menu 
        static bool MainMenu()
        {
            DisplayHeader("        MINI ECO-MARKET MENU       ");
            Console.WriteLine("1 -  Register as Farmer");
            Console.WriteLine("2 -  Register as Customer");
            Console.WriteLine("3 -  Login");
            Console.WriteLine("4 -  Browse Products");
            Console.WriteLine("0 -  Exit");
            Console.Write("Choice: ");
            string choice = Console.ReadLine()?.Trim() ?? "";

            if (choice == "1") { RegisterFarmer(); Pause(); }
            else if (choice == "2") { RegisterCustomer(); Pause(); }
            else if (choice == "3") Login();
            else if (choice == "4") { ShowAllProducts(); Pause(); }
            else if (choice == "0") return false;
            else { Console.WriteLine("Invalid choice."); Pause(); }

            return true;
        }

        //  Register 
        static void RegisterFarmer()
        {
            DisplayHeader("       REGISTER AS FARMER         ");
            try
            {
                Console.Write("Name: ");
                string name = Console.ReadLine();

                Console.Write("Password: ");
                string pass = Console.ReadLine();

                Console.Write("Farm Name: ");
                string farm = Console.ReadLine();

                Farmer f = new Farmer(nextPersonId++, name, pass, farm);
                growers.Add(f);
                Console.WriteLine("Registered successfully!");
                f.DisplayInfo();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        static void RegisterCustomer()
        {
            DisplayHeader("       REGISTER AS CUSTOMER        ");
            try
            {
                Console.Write("Name: ");
                string name = Console.ReadLine();

                Console.Write("Password: ");
                string pass = Console.ReadLine();

                Customer c = new Customer(nextPersonId++, name, pass);
                buyers.Add(c);
                Console.WriteLine("Registered successfully!");
                c.DisplayInfo();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        //  Login 
        static void Login()
        {
            DisplayHeader("              LOGIN              ");
            Console.Write("Name: ");
            string name = Console.ReadLine();
            Console.Write("Password: ");
            string pass = Console.ReadLine();

            foreach (Farmer f in growers)
            {
                if (f.Name == name && f.Password == pass)
                {
                    activeUser = f;
                    Console.WriteLine("Welcome, Farmer " + f.Name + "!");
                    return;
                }
            }

            foreach (Customer c in buyers)
            {
                if (c.Name == name && c.Password == pass)
                {
                    activeUser = c;
                    Console.WriteLine("Welcome, " + c.Name + "!");
                    return;
                }
            }

            Console.WriteLine("Invalid name or password.");
            Pause();
        }

        //  Farmer Menu 
        static void FarmerMenu()
        {
            Farmer owner = (Farmer)activeUser;

            Console.Clear();
            Console.WriteLine("===================================");
            Console.WriteLine("        FARMER DASHBOARD           ");
            Console.WriteLine("===================================");
            Console.WriteLine("Farmer: " + owner.Name);
            Console.WriteLine("[1] Add Product");
            Console.WriteLine("[2] View My Products");
            Console.WriteLine("[3] Update Product");
            Console.WriteLine("[4] My Profile");
            Console.WriteLine("[5] Logout");
            Console.Write("Choice: ");
            string choice = Console.ReadLine()?.Trim() ?? "";

            if (choice == "1") { AddProduct(owner); Pause(); }
            else if (choice == "2") { ViewFarmerProducts(owner); Pause(); }
            else if (choice == "3") { UpdateProduct(owner); Pause(); }
            else if (choice == "4") { owner.DisplayInfo(); Pause(); }
            else if (choice == "5")
            {
                SaveData();
                activeUser = null;
                Console.WriteLine("Logged out.");
                Pause();
            }
            else { Console.WriteLine("Invalid choice."); Pause(); }
        }

        static void AddProduct(Farmer owner)
        {
            Console.WriteLine("\n-- Add Product --");
            try
            {
                Console.Write("Product Name: ");
                string name = Console.ReadLine();

                Console.Write("Price: ");
                double price = double.Parse(Console.ReadLine());

                Console.Write("Stock: ");
                int stock = int.Parse(Console.ReadLine());

                Console.Write("Category (e.g. Vegetables, Fruits): ");
                string category = Console.ReadLine();

                Product p = new Product(nextItemId++, name, price, stock, category, owner.Name);
                inventory.Add(p);
                Console.WriteLine("Product added!");
            }
            catch (FormatException)
            {
                // Exception handling: non-numeric input
                Console.WriteLine("Error: Price and stock must be numbers.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        static void ViewFarmerProducts(Farmer farmer)
        {
            Console.WriteLine("\n-- My Products --");
            bool found = false;
            foreach (Product p in inventory)
            {
                if (p.FarmerName == farmer.Name)
                {
                    p.Display();
                    found = true;
                }
            }
            if (!found) Console.WriteLine("You have no products listed.");
        }

        static void UpdateProduct(Farmer farmer)
        {
            ViewFarmerProducts(farmer);
            Console.Write("Enter Product ID to update: ");
            try
            {
                int id = int.Parse(Console.ReadLine());
                Product target = null;

                foreach (Product p in inventory)
                {
                    if (p.Id == id && p.FarmerName == farmer.Name)
                    {
                        target = p;
                        break;
                    }
                }

                // Exception handling: invalid product ID
                if (target == null)
                    throw new Exception("Product ID " + id + " not found.");

                Console.Write("New Price (press Enter to keep " + target.Price + "): ");
                string priceInput = Console.ReadLine();
                if (priceInput != "") target.Price = double.Parse(priceInput);

                Console.Write("New Stock (press Enter to keep " + target.Stock + "): ");
                string stockInput = Console.ReadLine();
                if (stockInput != "") target.Stock = int.Parse(stockInput);

                Console.WriteLine("Product updated!");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter valid numbers.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        // Customer Menu
        static void CustomerMenu()
        {
            Customer client = (Customer)activeUser;

            Console.Clear();
            Console.WriteLine("===================================");
            Console.WriteLine("       CUSTOMER DASHBOARD          ");
            Console.WriteLine("===================================");
            Console.WriteLine("Customer: " + client.Name);
            Console.WriteLine("[1] Browse All Products");
            Console.WriteLine("[2] Buy a Product");
            Console.WriteLine("[3] View My Orders");
            Console.WriteLine("[4] My Profile");
            Console.WriteLine("[5] Logout");
            Console.Write("Choice: ");
            string choice = Console.ReadLine()?.Trim() ?? "";

            if (choice == "1") { ShowAllProducts(); Pause(); }
            else if (choice == "2") { BuyProduct(client); Pause(); }
            else if (choice == "3") { ViewOrders(client); Pause(); }
            else if (choice == "4") { client.DisplayInfo(); Pause(); }
            else if (choice == "5")
            {
                SaveData();
                activeUser = null;
                Console.WriteLine("Logged out.");
                Pause();
            }
            else { Console.WriteLine("Invalid choice."); Pause(); }
        }

        static void ShowAllProducts()
        {
            Console.WriteLine("\n-- Available Products --");
            if (inventory.Count == 0)
            {
                Console.WriteLine("No products available.");
                return;
            }
            foreach (Product p in inventory)
                p.Display();
        }

        static void BuyProduct(Customer customer)
        {
            ShowAllProducts();
            Console.Write("\nEnter Product ID to buy: ");
            try
            {
                int id = int.Parse(Console.ReadLine());
                Product target = null;

                foreach (Product p in inventory)
                {
                    if (p.Id == id)
                    {
                        target = p;
                        break;
                    }
                }

                // Exception handling: invalid product ID
                if (target == null)
                    throw new Exception("Product ID " + id + " not found.");

                Console.Write("Quantity (available: " + target.Stock + "): ");
                int qty = int.Parse(Console.ReadLine());

                // Exception handling: buying more than stock
                if (qty <= 0)
                    throw new Exception("Quantity must be at least 1.");
                if (qty > target.Stock)
                    throw new Exception("Not enough stock. Only " + target.Stock + " left.");

                double total = qty * target.Price;
                target.Stock -= qty;

                Order order = new Order(nextSaleId++, customer.Name, target.Name, qty, total);
                sales.Add(order);
                customer.Orders.Add(order);

                Console.WriteLine("Purchase successful! (no payment needed)");
                order.Display();
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter a valid number.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        static void ViewOrders(Customer customer)
        {
            Console.WriteLine("\n-- My Order History --");
            if (customer.Orders.Count == 0)
            {
                Console.WriteLine("No orders yet.");
                return;
            }
            foreach (Order o in customer.Orders)
                o.Display();
        }
    }
}
