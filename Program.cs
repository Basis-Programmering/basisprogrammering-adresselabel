namespace basisprogrammering_adresselabel
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string userName;
            float userHeightInMeters;
            int userAge;
            int userPhoneNumber;
            string userStreetAddress;
            string userCity;
            int userZipCode;
            string userCountry;

            Console.WriteLine("what is your name?");
            userName = Console.ReadLine();
            Console.WriteLine("what is your height in meters?");
            userHeightInMeters = float.Parse(Console.ReadLine());
            Console.WriteLine("what is your age?");
            userAge = int.Parse(Console.ReadLine());
            Console.WriteLine("what is your phonenumber?");
            userPhoneNumber = int.Parse(Console.ReadLine());

            Console.WriteLine("What is your street address?");
            userStreetAddress = Console.ReadLine();
            Console.WriteLine("In which city?");
            userCity = Console.ReadLine();
            Console.WriteLine($"What is the zipcode of {userCity}");
            userZipCode =int.Parse(Console.ReadLine());
            Console.WriteLine("In which country?");
            userCountry = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("+--------------------------------------------+");
            Console.WriteLine("                  MAIN LABEL                  ");
            Console.WriteLine("+--------------------------------------------+");
            Console.ResetColor();
            Console.WriteLine($"Name:\t\t{userName}\n" +
                $"Height:\t\t{userHeightInMeters}m\n" +
                $"Age:\t\t{userAge} years\n" +
                $"PhoneNumber:\t{userPhoneNumber}\n" +
                $"Street Adress:\t{userStreetAddress}\n" +
                $"City:\t\t{userCity},{userZipCode}\n" +
                $"Country:\t{userCountry}\n ");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("+--------------------------------------------+");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}
