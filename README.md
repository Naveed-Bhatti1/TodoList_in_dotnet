```
                                 ████████╗ ██████╗ ██████╗  ██████╗     ██╗     ██╗██╗███████╗████████╗
                                 ╚══██╔══╝██╔═══██╗██╔══██╗██╔═══██╗    ██║     ██║██║██╔════╝╚══██╔══╝
                                    ██║   ██║   ██║██████╔╝██║   ██║    ██║     ██║██║███████╗   ██║   
                                    ██║   ██║   ██║██╔══██╗██║   ██║    ██║     ██║██║╚════██║   ██║   
                                    ██║   ╚██████╔╝██║  ██║╚██████╔╝    ███████╗██║██║███████║   ██║   
                                    ╚═╝    ╚═════╝ ╚═╝  ╚═╝ ╚═════╝     ╚══════╝╚═╝╚═╝╚══════╝   ╚═╝   
                                                                      
                                               Console-Based TODO List App in C#
```

A **lightweight, terminal-friendly** task management app built in **C#**.  
Easily add, list, complete, delete, and clear tasks — with persistent storage.  

---

## ✨ Features
✅ Add tasks with a title  
✅ List tasks with `[x]` or `[ ]` to indicate completion  
✅ Toggle completion status  
✅ Delete individual tasks  
✅ Clear all tasks (with confirmation)  
✅ Persistent storage in `todo_data.txt`  

---

## 🛠 How It Works
- Stores all tasks in memory using:
  ```csharp
  static List<TaskItem> tasks = new List<TaskItem>();
  ```
- Saves tasks to a file after each operation.
- File format:
  ```
  Done|Task Title
  false|Buy groceries
  true|Finish homework
  ```

---

## 📂 File Location
- **Debug mode** in Visual Studio:  
  ```
  YourProjectFolder/bin/Debug/netX.X/todo_data.txt
  ```
- **Release mode**:  
  ```
  YourProjectFolder/bin/Release/netX.X/todo_data.txt
  ```
- Running `.exe` directly → file is saved in the same folder as the `.exe`.

---

## ▶️ How to Run
1. **Clone the repo**:
   ```bash
   git clone https://github.com/Naveed-Bhatti1/TodoList_in_dotnet.git
   cd todo-list-csharp
   ```
2. **Open** in Visual Studio or VS Code.
3. **Run**:
   ```bash
   dotnet run
   ```

---

## 📜 Menu Example
```
1. Add Task
2. List Tasks
3. Toggle Task Completion
4. Delete Task
5. Clear All Tasks
0. Exit
```

---

## 📸 Example Output
```
--- TODO LIST ---

1. [ ] Buy groceries
2. [x] Finish homework
```

---

## 📄 License
MIT License — do whatever you like with it.  

---

## 💡 Future Ideas
- 📅 Add due dates for tasks
- ✏️ Edit task titles
- 🎨 Color-code completed tasks
- 📦 Store data in JSON or database
