using System;


namespace TodoList
{
    class Program
    {
        static void Main(string[] args)
        {
            bool exit = false;

            LoadingData.LoadTasks();

            while (!exit)
            {
                ShowMenu();

                Console.Write("\nSelect an option: ");
                String options = Console.ReadLine();

                switch (options)
                {
                    case "1":
                        Operations.ListTasks();
                        break;
                    case "2":
                        Operations.AddTask();
                        break;
                    case "3":
                        Operations.ToggleTask();
                        break;
                    case "4":
                        Operations.DeleteTask();
                        break;
                    case "5":
                        Operations.ClearAll();
                        break;
                    case "6":
                        Operations.SaveTasks();
                        exit = true;
                        Console.WriteLine("Tasks saved. Exiting...");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }

            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("\n\n Todo App - Menu");
            Console.WriteLine("1. List tasks");
            Console.WriteLine("2. Add task");
            Console.WriteLine("3. Toggle done/undone");
            Console.WriteLine("4. Delete task");
            Console.WriteLine("5. Clear all tasks");
            Console.WriteLine("6. Save & Exit\n");
        }

    }
}