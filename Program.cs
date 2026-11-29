using System.Collections.Generic;
// List<string> tasks = new List<string> { "Код", "Тест", "Код" };
// tasks.Add("Отчёт");
// tasks.Insert(1, "План");
// Console.WriteLine(tasks.Count);
// bool InsertTaskSafe(List<string> tasks, int index, string title)
// {
//     if (index < 0 || index > tasks.Count)
//     {
//         return false;
//     }
//     tasks.Insert(index, title);
//     return true;
// }
// Console.WriteLine(InsertTaskSafe(tasks, 2, "Работа"));
// List<string> emptyTasks = new List<string>();
// emptyTasks.Add("Код");
// Console.WriteLine(emptyTasks.Count);
// Console.WriteLine(emptyTasks[0]);
// Console.WriteLine(tasks[0]);
// Console.WriteLine(tasks[tasks.Count - 1]);
// List<string> editableTasks = new List<string> { "Черновик" };
// editableTasks[0] = "Готово";
// Console.WriteLine(editableTasks[0]);
// Console.WriteLine(editableTasks.Count);
// foreach (string title in tasks)
// {
//     Console.WriteLine(title);
// }
// void PrintTasks(List<string> tasks)
// {
//     if (tasks.Count == 0)
//     {
//         Console.WriteLine("Список пуст");
//         return;
//     }
//     for (int i = 0; i < tasks.Count; i++)
//     {
//         Console.WriteLine($"{i}: {tasks[i]}");
//     }
// }
// PrintTasks(tasks);
// List<string> removedTasks = new List<string> { "Код", "Тест", "Код" };
// bool removed = removedTasks.Remove("Код");
// Console.WriteLine(removed);
// PrintTasks(removedTasks);
// Console.WriteLine(removedTasks.Remove("Экзамен"));
// Console.WriteLine(removedTasks.Count);
// removedTasks.RemoveAt(1);
// PrintTasks(removedTasks);
// bool RemoveTasksAtSafe(List<string> tasks, int index)
// {
//     if (index < 0 || index >= tasks.Count)
//     {
//         return false;
//     }
//     tasks.RemoveAt(index);
//     return true;
// }
// Console.WriteLine(RemoveTasksAtSafe(tasks, 2));
// List<int> scores = new List<int> { 10, 20, 30 };
// scores.RemoveAt(1);
// Console.WriteLine(scores.Count);
// foreach (int symbol in scores)
// {
//     Console.WriteLine(symbol);
// }
// List<string> searchableTasks = new List<string> { "Код", "Тест", "Код" };
// Console.WriteLine(searchableTasks.Contains("Код"));
// Console.WriteLine(searchableTasks.Contains("План"));
// Console.WriteLine(searchableTasks.IndexOf("Код"));
// Console.WriteLine(searchableTasks.IndexOf("План"));
List<string> searchableTasks = new List<string> { "Код", "Тест", "Код" };
int index = searchableTasks.IndexOf("Код");
if (index >= 0)
{
    Console.WriteLine($"Первый индекс: {index}");
} else
{
    Console.WriteLine("Задача не найдена");
}