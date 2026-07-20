namespace Interface__Static
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Surname: ");
            string surname = Console.ReadLine();

            if (Student.CheckName(name) && Student.CheckName(surname))
            {
                Student student = new Student(name, surname);

                Console.WriteLine();
                Console.WriteLine(student);
            }
            else
            {
                Console.WriteLine("Name ve ya Surname duzgun deyil!");
            }
        }
    }
}
