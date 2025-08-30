using EF_Home_Work_Two.Context;
using EF_Home_Work_Two.Entities;
class Program
{
    static void Main(string[] args)
    {
        AcademyDataB context = new AcademyDataB();

        while (true)
        {
            Console.Write("\n\t 1 - Add");
            Console.Write("\n\t 2 - Show student");
            Console.Write("\n\t 3 - Show All");
            Console.Write("\n\t 4 - Delete");
            Console.Write("\n\t 5 - Exit");

            Console.Write("\n\n\t Enter choice : ");
            string Choice = Console.ReadLine();

            if (Choice == "1")
            {
                Console.Write("\n\t Enter name : ");
                string Name_ = Console.ReadLine();

                Console.Write("\n\t Enter surname : ");
                string Surname_ = Console.ReadLine();

                Console.Write("\n\t Enter average : ");
                int Average_ = int.Parse(Console.ReadLine()); 

                Student s1 = new Student() { Name = Name_, Surname = Surname_, Average = Average_ };

                context.Students.Add(s1);
                context.SaveChanges();

                Console.WriteLine("\n\t Student added successfully !");
            }
            else if (Choice == "2")
            {
                Console.Write("\n\t Enter id : ");
                int Id_ = int.Parse(Console.ReadLine());

                var Student = context.Students.Find(Id_);

                if (Student != null)
                {
                    Console.WriteLine($"\n\t ID : {Student.Id}\t Name : {Student.Name}\t Surname : {Student.Surname}\t Average : {Student.Average}");
                }
                else
                {
                    Console.WriteLine("\n\t Student not found !");
                }
            }
            else if (Choice == "3")
            {
                Console.Write("\n\t 1 - A : Z");
                Console.Write("\n\t 2 - Z : A");

                Console.Write("\n\n\n\t Enter choice : ");
                string _Choice = Console.ReadLine();

                if (_Choice == "1")
                {
                    var AllStudents_ = context.Students.OrderBy(x => x.Name).ToList();

                    foreach(var i in AllStudents_)
                    {
                        Console.Write($"\n\t Name : {i.Name}\t Surname : {i.Surname}\t Average : {i.Average}\n\n");
                    }
                }
                else if (_Choice == "2")
                {
                    var AllStudents = context.Students.OrderByDescending(x => x.Name).ToList();

                    foreach(var i in AllStudents)
                    {
                        Console.Write($"\n\n\t Name : {i.Name}\t Surname : {i.Surname}\t Average : {i.Average}\n\n");
                    }
                }
                else
                {
                    Console.WriteLine("\n\n\t Student not found !");
                }
            }
            else if (Choice == "4")
            {
                Console.Write("\n\t Enter id : ");
                int Id_ = int.Parse(Console.ReadLine());

                var Student = context.Students.Find(Id_);

                if (Student != null)
                {
                    context.Students.Remove(Student);
                    context.SaveChanges();

                    Console.WriteLine("\n\t Student deleted successfully !");
                }
                else
                {
                    Console.WriteLine("\n\t Student not found !");
                }
            }
            else if (Choice == "5")
            {
                break;
            }
            else
            {
                Console.WriteLine("\n\t Invalid choice, try again !");
            }
        }
    }
}
