using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoList
{


    internal class Operations
    {
        internal static List<TaskItem> tasks = new List<TaskItem>();
        internal static string FileName = "todo_data.txt";

        internal static void AddTask()
        {
            Console.Write("\nEnter task: ");
            string task = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(task))
            {
                Console.WriteLine("\nTask title cannot be empty.");
                return;
            }
            tasks.Add(new TaskItem { task = task, Done = false });
            SaveTasks();
            Console.WriteLine("\nTask added.");
        }

        internal static void ListTasks()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("\nNo tasks. Add one!");
                return;
            }
            Console.WriteLine("\n--- TODO LIST ---\n");
            for (int i = 0; i < tasks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. [{(tasks[i].Done ? "x" : " ")}] {tasks[i].task}");
            }
        }

        internal static void ToggleTask()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("\nNo tasks to mark.");
                return;
            }
            Console.Write("\nEnter task number to toggle: ");
            if (int.TryParse(Console.ReadLine(), out int num) && num > 0 && num <= tasks.Count)
            {
                tasks[num - 1].Done = !tasks[num - 1].Done;
                SaveTasks();
                Console.WriteLine("\nTask updated.");
            }
            else
            {
                Console.WriteLine("\nInvalid task number.");
            }
        }


        internal static void DeleteTask()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("\nNo tasks to delete.");
                return;
            }
            Console.Write("\nEnter task number to delete: ");
            if (int.TryParse(Console.ReadLine(), out int num) && num > 0 && num <= tasks.Count)
            {
                tasks.RemoveAt(num - 1);
                SaveTasks();
                Console.WriteLine("\nTask deleted.");
            }
            else
            {
                Console.WriteLine("\nInvalid task number.");
            }
        }


        internal static void ClearAll()
        {
            Console.Write("\nAre you sure you want to delete ALL tasks? (y/N): ");
            string ans = Console.ReadLine();
            if (ans.Equals("y", StringComparison.OrdinalIgnoreCase))
            {
                tasks.Clear();
                SaveTasks();
                Console.WriteLine("\nAll tasks deleted.");
            }
            else
            {
                Console.WriteLine("\nCancelled.");
            }
        }


        internal static void SaveTasks()
        {
            using (StreamWriter writer = new StreamWriter(FileName))
            {
                foreach (var task in tasks)
                {
                    writer.WriteLine($"{task.Done}|{task.task}");
                }
            }
        }



    }
}
