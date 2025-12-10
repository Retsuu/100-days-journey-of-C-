namespace Day2
{

    class Program
    {
        static void Main(string[] args)
        {


            Console.WriteLine("What is your grade? (0-100)");
            int grade = Convert.ToInt32(Console.ReadLine());

            if (grade >= 90 && grade <= 100)
            {
                Console.WriteLine("Your performance is A");
            }
            else if (grade >= 80 && grade <= 89)
            {
                Console.WriteLine("Your performance is B ");
            }
            else if (grade >= 70 && grade <= 79)
            {
                {
                    Console.WriteLine("Your performance is C");
                }
            }
            else if (grade >= 0 && grade <= 60)
            {
                {
                    Console.WriteLine("Your performance is F");
                }
            }
            else {
                Console.WriteLine("Please taronga ko ba!");
            }
        }
    }
}