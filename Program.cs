namespace basisprogrammering_adresselabel
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string userName;
            string userStreetAddress;
            string userCity;
            string userCountry;
            Console.WriteLine("what is your name?");
            userName = Console.ReadLine();
            Console.WriteLine("What is your street address?");
            userStreetAddress = Console.ReadLine();
            Console.WriteLine("In which city?");
            userCity = Console.ReadLine();
            Console.WriteLine("In which country?");
            userCountry = Console.ReadLine();


            Console.WriteLine($"Name: {userName}\nStreet Adress: {userStreetAddress}\nCity: {userCity}\nCountry: {userCountry}\n ");
            Console.ReadKey();
        }
    }
}
