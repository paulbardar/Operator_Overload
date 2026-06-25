namespace Shop_operators
{

    /*Task 7_1 Shop*/
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, New Shop!");

            Console.WriteLine("--- Create shop with uncorrect email ---");
            Shop wrongEmailShop = new Shop("First Shop", "Underfined city", "Desc about profile",
                "1234455", "uncorrect_email_com", 120.5);
            Console.WriteLine(wrongEmailShop);

            Console.WriteLine("\n--- Create interactive Shop ---");
            Shop shop1 = new Shop();
            shop1.InputData();
            Console.WriteLine(shop1);

            Console.WriteLine("\n--- Create 3 shop with correct data ---");
            Shop shop3 = new Shop("Great", "Kharkiv city", "IT shop", "+380751122335", "great_it@victory.ua", 250.0);
            Console.WriteLine("\n--- Result ---");
            Console.WriteLine(shop3);

            Shop shop4 = new Shop();

            Console.WriteLine("------ Step-by-step store data entry ------");

            // Виклик кожного методу окремо
            shop4.InputName();
            shop4.InputAddress();
            shop4.InputProfile();
            shop4.InputPhone();
            shop4.InputEmail();

            // Виведення результату
            Console.WriteLine("\n------ Result ------");
            Console.WriteLine(shop4);

            Console.WriteLine("\n--------- Testing Operators --------");
            Console.WriteLine($"Initial area of shop3: {shop3.Area} sq.m.");
            shop3 = shop3 + 50.5;
            Console.WriteLine($"Area shop3 after adding (+ 50.5): {shop3.Area} sq.m.");

            shop3 = shop3 - 100.0;
            Console.WriteLine($"Area shop3 after substracting (- 100.0): {shop3.Area} sq.m.");

            Console.WriteLine($"\nComparison shop3 (area {shop3.Area}) to shop4 (area {shop4.Area}):");
            Console.WriteLine($"shop3 == shop4: {shop3 == shop4}");
            Console.WriteLine($"shop3 != shop4: {shop3 != shop4}");
            Console.WriteLine($"shop3 > shop4: {shop3 > shop4}");
            Console.WriteLine($"shop3 < shop4: {shop3 < shop4}");
            Console.WriteLine($"shop3.Equals(shop4): {shop3.Equals(shop4)}");
        }
    }
    public class Shop
    {
        private string email;
        public string Name { get; set; }
        public string Address { get; set; }
        public string ProfileDescription { get; set; }
        public string Phone { get; set; }

        // Adding property Area with getter and setter
        public double Area { get; set; }

        public string Email
        {
            get
            {
                return email;
            }
            set
            {
                if (value != null && value.Contains("@"))
                {
                    email = value;
                }
                else
                {
                    Console.WriteLine("Uncorrect email. Default value is set.");
                    email = "unknown@shop.com";
                }
            }
        }

        public Shop()
        {
            Name = "Underfined";
            Address = "Underfined";
            ProfileDescription = "No Desc";
            Phone = "+380000000000";
            Email = "info@shop.com";
            Area = 0.0;
        }

        public Shop(string name, string address, string profile, string phone, string email, double area = 0.0)
        {
            Name = name;
            Address = address;
            ProfileDescription = profile;
            Phone = phone;
            Email = email;
            Area = area;
        }

        public void InputName()
        {
            Console.Write("Input name of shop: ");
            Name = Console.ReadLine();
        }
        public void InputAddress()
        {
            Console.Write("Input address: ");
            Address = Console.ReadLine();
        }
        public void InputProfile()
        {
            Console.Write("Input profile desc: ");
            ProfileDescription = Console.ReadLine();
        }

        public void InputPhone()
        {
            Console.Write("Input phone: ");
            Phone = Console.ReadLine();
        }
        public void InputEmail()
        {
            string inputEmail;
            do
            {
                Console.Write("Enter Email (have to contain '@'): ");
                inputEmail = Console.ReadLine();
                if (!inputEmail.Contains("@"))
                {
                    Console.WriteLine("Error! E-mail have to contain '@'. Try again.");
                }
            } while (!inputEmail.Contains("@"));

            Email = inputEmail;
        }
        public void InputArea()
        {
            double areaValue;
            while (true)
            {
                Console.Write("Input shop area (sq.m.): ");
                if (double.TryParse(Console.ReadLine(), out areaValue) && areaValue >= 0)
                {
                    Area = areaValue;
                    break;
                }
                Console.WriteLine("Error! Please enter a valid non-negative number.");
            }
        }

        public void InputData()
        {
            Console.WriteLine("===== Enter data about shop =====");
            Console.Write("Enter name of Shop: "); Name = Console.ReadLine();
            Console.Write("Enter address: "); Address = Console.ReadLine();
            Console.Write("Enter profile desc: "); ProfileDescription = Console.ReadLine();
            Console.Write("Enter Phone: "); Phone = Console.ReadLine();

            string inputEmail;
            do
            {
                Console.Write("Enter Email (have to contain '@'): ");
                inputEmail = Console.ReadLine();
                if (!inputEmail.Contains("@"))
                {
                    Console.WriteLine("Error! E-mail have to contain '@'. Try again.");
                }
            } while (!inputEmail.Contains("@"));
            Email = inputEmail;

            double areaValue;
            while (true)
            {
                Console.Write("Enter shop area (sq.m.): ");
                if (double.TryParse(Console.ReadLine(), out areaValue) && areaValue >= 0)
                {
                    Area = areaValue;
                    break;
                }
                Console.WriteLine("Error! Please enter a valid non-negative number.");
            }

            Console.WriteLine("Data saved successfully!\n");
        }

        public static Shop operator +(Shop shop, double value)
        {
            if (shop == null) return null;
            shop.Area += value;
            return shop;
        }

        public static Shop operator -(Shop shop, double value)
        {
            if (shop == null) return null;
            double newArea = shop.Area - value;
            shop.Area = newArea < 0 ? 0 : newArea;
            return shop;
        }

        public static bool operator ==(Shop shop1, Shop shop2)
        {
            if (ReferenceEquals(shop1, null) && ReferenceEquals(shop2, null)) return true;
            if (ReferenceEquals(shop1, null) || ReferenceEquals(shop2, null)) return false;
            return shop1.Area == shop2.Area;
        }

        public static bool operator !=(Shop shop1, Shop shop2)
        {
            return !(shop1 == shop2);
        }

        public static bool operator <(Shop shop1, Shop shop2)
        {
            if (shop1 == null || shop2 == null) return false;
            return shop1.Area < shop2.Area;
        }
        public static bool operator >(Shop shop1, Shop shop2)
        {
            if (shop1 == null || shop2 == null) return false;
            return shop1.Area > shop2.Area;
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            Shop other = (Shop)obj;
            return Area == other.Area;
        }

        public override int GetHashCode()
        {
            return Area.GetHashCode();
        }

        public override string ToString()
        {
            return $"--- Shop: {Name} ---\n" +
                   $"Address: {Address}\n" +
                   $"Profile: {ProfileDescription}\n" +
                   $"Phone: {Phone}\n" +
                   $"E-mail: {Email}" +
                   $"Area: {Area} sq.m.";
        }
    }
}
