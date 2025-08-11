using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoList
{
    internal class LoadingData
    {

        internal static void LoadTasks()
        {
            if (!File.Exists(Operations.FileName)) return;

            foreach (var line in File.ReadAllLines(Operations.FileName))
            {
                var parts = line.Split('|');
                if (parts.Length == 2)
                {
                    bool done = parts[0] == "True" || parts[0] == "true" || parts[0] == "1";
                    Operations.tasks.Add(new TaskItem { Done = done, task = parts[1] });
                }
            }
        }

    }
}
