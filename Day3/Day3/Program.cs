namespace Day3
{
    class Program
    {
        static void Main(string[] args) {

            //declare var for verification
            String userName = "admin";
            String userPassword = "admin 12345";

            //user input
            Console.WriteLine("Enter your username: ");
            String name = Console.ReadLine();
            Console.WriteLine("Enter your password: ");
            String password = Console.ReadLine();

            //conditions and verification
            if (name == userName && password == userPassword)
            {
                Console.WriteLine("log in succesfully bitch");
            }
            else
            {
                Console.WriteLine("you are negativeeeeee");
            }

            Console.ReadKey();   
        }
    }
}