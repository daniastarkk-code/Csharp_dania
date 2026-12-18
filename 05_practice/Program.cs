namespace _05_practice
{
    internal class Program
    {
        public struct PIB
        {
            public string name;
            public string surname;
            public string middlename;
        }
        public struct Date_of_entrance
        {
            public int day;
            public int month;
            public int year;
        }

        class Worker
        {
            PIB pib1;
            private double salary;
            private int age;
            Date_of_entrance date_of_entrance1;
            
        public void Print(Worker worker)
            {
                Console.WriteLine($"Name: {worker.pib1.name} {worker.pib1.surname} {worker.pib1.middlename}");
                Console.WriteLine($"Salary: {worker.salary}");
                Console.WriteLine($"Age: {worker.age}");
                Console.WriteLine($"Date of entrance: {worker.date_of_entrance1.day} | {worker.date_of_entrance1.month} | {worker.date_of_entrance1.year}");
            }
        public void FillWorker()
            {
                Worker worker = new Worker();
                Console.WriteLine("Enter name: ");
                worker.pib1.name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(worker.pib1.name))
                {
                    Console.WriteLine("Name cannot be empty. Please enter a valid name.");
                    worker.pib1.name = Console.ReadLine();
                }
                Console.WriteLine("Enter surname: ");
                worker.pib1.surname = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(worker.pib1.surname))
                {
                    Console.WriteLine("Surname cannot be empty. Please enter a valid surname.");
                    worker.pib1.surname = Console.ReadLine();
                }
                Console.WriteLine("Enter middlename: ");
                worker.pib1.middlename = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(worker.pib1.middlename))
                {
                    Console.WriteLine("Middlename cannot be empty. Please enter a valid middlename.");
                    worker.pib1.middlename = Console.ReadLine();
                }
                Console.WriteLine("Enter salary: ");
                worker.salary = Convert.ToDouble(Console.ReadLine());
                if (worker.salary < 0)
                {
                    Console.WriteLine("Salary cannot be negative. Please enter a valid salary.");
                    worker.salary = Convert.ToDouble(Console.ReadLine());
                }
                Console.WriteLine("Enter age: ");
                worker.age = Convert.ToInt32(Console.ReadLine());
                if (worker.age < 18)
                {
                    Console.WriteLine("Age cannot be negative. Please enter a valid age.");
                    worker.age = Convert.ToInt32(Console.ReadLine());
                }
                Console.WriteLine("Enter date of entrance (day month year): ");
                string[] dateInput = Console.ReadLine().Split(' ');
                worker.date_of_entrance1.day = Convert.ToInt32(dateInput[0]);
                if (worker.date_of_entrance1.day < 1 || worker.date_of_entrance1.day > 31)
                {
                    Console.WriteLine("Day must be between 1 and 31. Please enter a valid day.");
                    worker.date_of_entrance1.day = Convert.ToInt32(Console.ReadLine());
                }
                worker.date_of_entrance1.month = Convert.ToInt32(dateInput[1]);
                if (worker.date_of_entrance1.month < 1 || worker.date_of_entrance1.month > 12)
                {
                    Console.WriteLine("Month must be between 1 and 12. Please enter a valid month.");
                    worker.date_of_entrance1.month = Convert.ToInt32(Console.ReadLine());
                }
                worker.date_of_entrance1.year = Convert.ToInt32(dateInput[2]);
                if (worker.date_of_entrance1.year < 1900 || worker.date_of_entrance1.year > DateTime.Now.Year)
                {
                    Console.WriteLine($"Year must be between 1900 and {DateTime.Now.Year}. Please enter a valid year.");
                    worker.date_of_entrance1.year = Convert.ToInt32(Console.ReadLine());
                }
                Print(worker);
            }
            public void WorkingExperience(Worker worker)
            {
                int currentYear = DateTime.Now.Year;
                int experience = currentYear - worker.date_of_entrance1.year;
                Console.WriteLine($"Working experience: {experience} years");
            }


        }
        static void Main(string[] args)
        {
            Worker worker = new Worker();
            worker.FillWorker();
            worker.Print(worker);
            worker.WorkingExperience(worker);
        }
    }
}
