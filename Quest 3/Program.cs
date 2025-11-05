using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace Quest3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("--- Родительское приложение запущено ---");

            int num1, num2;
            string operation;

            Console.Write("Введите первое число: ");
            while (!int.TryParse(Console.ReadLine(), out num1))
            {
                Console.Write("Некорректный ввод. Введите целое число: ");
            }

            Console.Write("Введите второе число: ");
            while (!int.TryParse(Console.ReadLine(), out num2))
            {
                Console.Write("Некорректный ввод. Введите целое число: ");
            }

            Console.Write("Введите операцию: ");
                operation = Console.ReadLine();
            string childProcessPath = Path.Combine(AppContext.BaseDirectory, "ChildProcessApp.exe");

            if (!File.Exists(childProcessPath))
            {
                Console.WriteLine($"Ошибка: Дочерний процесс '{childProcessPath}' не найден.");
                Console.WriteLine("Пожалуйста, убедитесь, что 'ChildProcessApp.exe' скомпилирован и находится в той же директории, что и 'ParentProcessApp.exe'.");
                Console.WriteLine("Нажмите любую клавишу для выхода...");
                Console.ReadKey();
                return;
            }

            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = childProcessPath;
            startInfo.Arguments = $"{num1} {num2} {operation}";

            startInfo.UseShellExecute = false;
            startInfo.RedirectStandardOutput = true;
            startInfo.RedirectStandardError = true;
            startInfo.CreateNoWindow = true;

            using (Process childProcess = new Process())
            {
                childProcess.StartInfo = startInfo;

                StringBuilder outputBuilder = new StringBuilder();
                StringBuilder errorBuilder = new StringBuilder();

                childProcess.OutputDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                    {
                        outputBuilder.AppendLine(e.Data);
                    }
                };
                childProcess.ErrorDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                    {
                        errorBuilder.AppendLine(e.Data);
                    }
                };

                try
                {
                    bool started = childProcess.Start();

                    if (started)
                    {
                        Console.WriteLine($"\nДочерний процесс '{childProcess.StartInfo.FileName}' запущен с PID: {childProcess.Id}");
                        Console.WriteLine($"Переданы аргументы: {childProcess.StartInfo.Arguments}");

                        childProcess.BeginOutputReadLine();
                        childProcess.BeginErrorReadLine();

                        Console.WriteLine("Ожидаем завершения дочернего процесса...");
                        childProcess.WaitForExit();

                        int exitCode = childProcess.ExitCode;

                        Console.WriteLine("\n--- Вывод дочернего процесса ---");
                        Console.WriteLine(outputBuilder.ToString());

                        if (errorBuilder.Length > 0)
                        {
                            Console.WriteLine("\n--- Ошибки дочернего процесса ---");
                            Console.WriteLine(errorBuilder.ToString());
                        }

                        Console.WriteLine("-------------------------------\n");
                        Console.WriteLine($"Дочерний процесс завершился с кодом: {exitCode}");
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: Не удалось запустить дочерний процесс.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Произошла ошибка при запуске дочернего процесса: {ex.Message}");
                }
                finally
                {
                    childProcess.CancelOutputRead();
                    childProcess.CancelErrorRead();
                }
            }

            Console.WriteLine("\n--- Родительское приложение завершило работу ---");
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}