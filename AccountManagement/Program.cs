namespace AccountManagement
{

    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("ACCOUNT MANAGEMENT SYSTEM");

            string username = "superadmin";
            string password = "admin123";

            Console.Write("Enter username: ");
            string inputUsername = Console.ReadLine();
            Console.Write("Enter password: ");
            string inputPassword = Console.ReadLine();

            if (inputUsername == username && inputPassword == password)
            {
                Console.WriteLine("Login successful!");
            }
            else
            {
                Console.WriteLine("Invalid username or password.");
            }
        }


    }
}