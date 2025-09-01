namespace Task_Tracker
{
    internal class Program
    {


        static List<int> Id = new List<int>();
        static List<string> Title = new List<string>();
        static List<string> Description = new List<string>();
        static List<DateTime> Date = new List<DateTime>();
        static List<string> Priority = new List<string>();
        static List<string> Status = new List<string>();

        static int counter = 1;
        static void Main(string[] args)
        {





            bool app = true;
            while (app)
            
            {
                Console.WriteLine("hi , please enter the number of service");

                Console.WriteLine("1 . add task");
                Console.WriteLine(" 2 . update task");
                Console.WriteLine("3 . delete task");
                Console.WriteLine("4 . view task");
                Console.WriteLine("5 . exit ");


                int num =Convert.ToInt32 (Console.ReadLine());

               
                switch (num)
                {
                    case 1:
                        
                        addtask();
                        break;

                    case 2:
                        updatetask();
                        break;
                    case 3:
                        deletetask();
                        break;

                    case 4:
                        viewtask();
                        break;

                    case 5:
                        app = false;
                        break;

                        
                }
            }



        }

        static void addtask()
        {
            Console.WriteLine("enter title :");
            string title = Console.ReadLine();


            Console.WriteLine("enter description :");
            string description = Console.ReadLine();


            Console.WriteLine("enter date :");
            DateTime date = DateTime.Parse( Console.ReadLine());

            Console.WriteLine("enter the priority :");
            string priority = Console.ReadLine();


            Id.Add(counter++);
            Title.Add(title);
            Description.Add(description);
            Date.Add(date);
            Priority.Add(priority);

        } 



        static void updatetask()
        {
            Console.WriteLine("enter the id");
            int id = int.Parse(Console.ReadLine());


            int index = Id.IndexOf(id);

            if (id == -1)
            {
                Console.WriteLine("not found");
                return;
            }



            Console.WriteLine("1 . title");
            Console.WriteLine(" 2 . description");
            Console.WriteLine("3 . date");
            Console.WriteLine("4 .  priority ");
            Console.WriteLine(" 5 . status");


            int choice =Convert.ToInt32(Console.ReadLine());


            switch (choice)
            {
                case 1:
                    Console.WriteLine("enter new title");
                    Title[index] = Console.ReadLine();
                    break;

                case 2:
                    Console.WriteLine("enter new descripyion");
                    Description[index] = Console.ReadLine();
                    break;
                case 3:
                    Console.WriteLine("enter new date");
                    Date[index] = DateTime.Parse(Console.ReadLine());
                    break;
                case 4:
                    Console.WriteLine("enter new priority");
                    Priority[index] = Console.ReadLine();
                    break;

                case 5:
                    Console.WriteLine("enter the status");
                    Status[index] = Console.ReadLine();
                    break;
            }


        }



        static void viewtask()
        {
           

            if (Id.Count==0){
                Console.WriteLine("no task");

            }


            Console.WriteLine("All task");
            for(int i = 0; i <Id.Count; i++)
            {
                Console.WriteLine(Title[i]);
            }


        }



        static void deletetask()
        {
            Console.WriteLine("enter the id ");
            int id = int.Parse(Console.ReadLine());

            int index = Id.IndexOf(id);



            if(index == -1)
            {
                Console.WriteLine("notfound");
                return;
            }



            Id.RemoveAt(index);
            Title.RemoveAt(index);
            Description.RemoveAt(index);
            Date.RemoveAt(index);
            Priority.RemoveAt(index);
            Status.RemoveAt(index);




        }

        public void exitapp()
        {
            Console.WriteLine("Are you sure yes or no");

            string exit = Console.ReadLine();

            if (exit == "yes")
            {
                Environment.Exit(0);
            }
        }
    }
}
