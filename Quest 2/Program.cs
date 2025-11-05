using System;
using System.Diagnostics;
using System.Text;
using System.Threading;

namespace Quest2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("--- Родительское приложение запущено ---");

            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = "cmd.exe";

            startInfo.Arguments = "/c echo Привет от дочернего процесса! Я буду работать 10 секунд. & timeout /t 10 /nobreak & echo Дочерний процесс завершает работу. & exit 123";

            startInfo.UseShellExecute = false;
            startInfo.RedirectStandardOutput = true;
            startInfo.RedirectStandardError = true;
            startInfo.CreateNoWindow = true;

            Process childProcess = null;

            try
            {
                childProcess = new Process();
                childProcess.StartInfo = startInfo;
                bool started = childProcess.Start();

                if (started)
                {
                    Console.WriteLine($"Дочерний процесс запущен с PID: {childProcess.Id}");
                    StringBuilder outputBuilder = new StringBuilder();
                    StringBuilder errorBuilder = new StringBuilder();

                    childProcess.OutputDataReceived += (sender, e) =>
                    {
                        if (e.Data != null)
                        {
                            outputBuilder.AppendLine(e.Data);
                            Console.WriteLine($"[Дочерний вывод]: {e.Data}");
                        }
                    };
                    childProcess.ErrorDataReceived += (sender, e) =>
                    {
                        if (e.Data != null)
                        {
                            errorBuilder.AppendLine(e.Data);
                            Console.WriteLine($"[Дочерняя ошибка]: {e.Data}");
                        }
                    };

                    childProcess.BeginOutputReadLine();
                    childProcess.BeginErrorReadLine();

                    Console.WriteLine("\nВыберите действие:");
                    Console.WriteLine("  1. Ожидать завершения дочернего процесса.");
                    Console.WriteLine("  2. Принудительно завершить дочерний процесс.");
                    Console.Write("Ваш выбор: ");
                    string choice = Console.ReadLine();

                    if (choice == "1")
                    {
                        Console.WriteLine("\nВыбрано: Ожидать завершения...");
                        childProcess.WaitForExit();
                        Console.WriteLine("\n--- Дочерний процесс завершился (ожидание) ---");
                        Console.WriteLine($"Код завершения: {childProcess.ExitCode}");
                    }
                    else if (choice == "2")
                    {
                        Console.WriteLine("\nВыбрано: Принудительное завершение...");
                        if (!childProcess.HasExited)
                        {
                            try
                            {
                                childProcess.Kill();
                                Console.WriteLine("Дочерний процесс был принудительно завершен.");
                            }
                            catch (InvalidOperationException)
                            {
                                Console.WriteLine("Дочерний процесс уже был завершен до попытки Kill().");
                            }
                            catch (Exception killEx)
                            {
                                Console.WriteLine($"Ошибка при попытке принудительного завершения: {killEx.Message}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Дочерний процесс уже завершен.");
                        }

                        childProcess.WaitForExit();
                        Console.WriteLine("\n--- Дочерний процесс завершился (принудительно) ---");
                        Console.WriteLine($"Код завершения: {childProcess.ExitCode}");
                    }
                    else
                    {
                        Console.WriteLine("Некорректный выбор. Дочерний процесс будет оставлен без вмешательства.");
                        Console.WriteLine("Вы можете завершить его вручную или дождаться 10 секунд.");
                        Thread.Sleep(10000);
                        if (!childProcess.HasExited)
                        {
                            Console.WriteLine("Дочерний процесс все еще активен. Принудительное завершение для чистоты.");
                            childProcess.Kill();
                            childProcess.WaitForExit();
                            Console.WriteLine($"Код завершения после некорректного выбора: {childProcess.ExitCode}");
                        }
                        else
                        {
                            Console.WriteLine($"Дочерний процесс завершился сам. Код: {childProcess.ExitCode}");
                        }
                    }
                    childProcess.CancelOutputRead();
                    childProcess.CancelErrorRead();

                }
                else
                {
                    Console.WriteLine("Ошибка: Не удалось запустить дочерний процесс.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
            }
            finally
            {
                if (childProcess != null)
                {
                    childProcess.Dispose();
                }
            }

            Console.WriteLine("\n--- Родительское приложение завершило работу ---");
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
