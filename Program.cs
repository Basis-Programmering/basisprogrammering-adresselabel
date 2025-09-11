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


            Console.WriteLine($"Name: {userName}\n" +
                $"Height: {userHeightInMeters}m\n" +
                $"Age: {userAge} years\n" +
                $"PhoneNumber: {userPhoneNumber}\n" +
                $"Street Adress: {userStreetAddress}\n" +
                $"City: {userCity},{userZipCode}\n" +
                $"Country: {userCountry}\n ");
            Console.ReadKey();
        }
    }
}
