using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;

class Program
{
    static int interval = 1000;
    static bool running = true;
    static bool inputMode = false;

    static int tableHeight = 20;

    static void Main()
    {
        Console.CursorVisible = false;

        Thread inputThread = new Thread(InputHandler);
        inputThread.Start();

        while (true)
        {
            if (running && !inputMode)
            {
                DrawProcesses();
            }

            Thread.Sleep(interval);
        }
    }

    static void DrawProcesses()
    {
        Console.SetCursorPosition(0, 0);

        var processes = Process.GetProcesses()
                               .OrderBy(p => p.ProcessName)
                               .Take(tableHeight);

        Console.WriteLine($"{"Name",-25} {"PID",-8} {"Start Time",-20} {"State",-15} {"Priority",-10}");

        int row = 1;

        foreach (var p in processes)
        {
            Console.SetCursorPosition(0, row++);

            try
            {
                Console.Write($"{p.ProcessName,-25} {p.Id,-8} {p.StartTime,-20} {(p.Responding ? "Running" : "Not Responding"),-15} {p.BasePriority,-10}      ");
            }
            catch
            {
                Console.Write($"{p.ProcessName,-25} {p.Id,-8} {"N/A",-20} {"N/A",-15} {p.BasePriority,-10}      ");
            }
        }

        // меню завжди внизу
        DrawMenu();
    }

    static void DrawMenu()
    {
        int y = tableHeight + 2;

        Console.SetCursorPosition(0, y);
        Console.WriteLine("Commands: 1/2/5 interval | p pause | k kill | d details | s start | q quit        ");
    }

    static void InputHandler()
    {
        while (true)
        {
            var key = Console.ReadKey(true).KeyChar;

            switch (key)
            {
                case '1':
                case '2':
                case '5':
                    interval = int.Parse(key.ToString()) * 1000;
                    break;

                case 'p':
                    running = !running;
                    break;

                case 'k':
                    RunAction(KillProcess);
                    break;

                case 'd':
                    RunAction(ShowDetails);
                    break;

                case 's':
                    RunAction(StartProcess);
                    break;

                case 'q':
                    Environment.Exit(0);
                    break;
            }
        }
    }

    static void RunAction(Action action)
    {
        inputMode = true;

        int inputLine = tableHeight + 4;

        Console.SetCursorPosition(0, inputLine);
        ClearLine(inputLine);

        Console.CursorVisible = true;
        action();
        Console.CursorVisible = false;

        Console.SetCursorPosition(0, inputLine + 1);
        Console.Write("Press any key...");
        Console.ReadKey(true);

        ClearLine(inputLine);
        ClearLine(inputLine + 1);

        inputMode = false;
    }

    static void KillProcess()
    {
        Console.Write("Enter PID: ");
        if (int.TryParse(Console.ReadLine(), out int pid))
        {
            try
            {
                Process.GetProcessById(pid).Kill();
                Console.Write("✔ Killed");
            }
            catch (Exception ex)
            {
                Console.Write("Error: " + ex.Message);
            }
        }
    }

    static void ShowDetails()
    {
        Console.Write("Enter PID: ");
        if (int.TryParse(Console.ReadLine(), out int pid))
        {
            try
            {
                var p = Process.GetProcessById(pid);

                Console.WriteLine($"\nName: {p.ProcessName}");
                Console.WriteLine($"Start: {p.StartTime}");
                Console.WriteLine($"Memory: {p.WorkingSet64 / 1024} KB");
                Console.WriteLine($"Threads: {p.Threads.Count}");
                Console.WriteLine($"Priority: {p.BasePriority}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    static void StartProcess()
    {
        Console.Write("Enter path to .exe: ");
        string path = Console.ReadLine();

        try
        {
            Process.Start(path);
            Console.Write("✔ Started");
        }
        catch (Exception ex)
        {
            Console.Write("Error: " + ex.Message);
        }
    }

    static void ClearLine(int line)
    {
        Console.SetCursorPosition(0, line);
        Console.Write(new string(' ', Console.WindowWidth));
    }
}