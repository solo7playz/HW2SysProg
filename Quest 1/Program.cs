using System;
using System.Diagnostics; 
using System.IO;

namespace SysProg2Hw {
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Родительское приложение запущено.");
            Console.WriteLine("Запускаем дочерний процесс...");
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = "cmd.exe";

            startInfo.Arguments = "/c echo Привет от дочернего процесса! & ping -n 3 127.0.0.1 > nul & exit 123";

            startInfo.UseShellExecute = false; 
            startInfo.RedirectStandardOutput = true; 
            startInfo.RedirectStandardError = true;
            startInfo.CreateNoWindow = true;       

            try
            {
                using (Process childProcess = new Process())
                {
                    childProcess.StartInfo = startInfo;
                    bool started = childProcess.Start(); 

                    if (started)
                    {
                        Console.WriteLine("Дочерний процесс успешно запущен.");
                    string output = childProcess.StandardOutput.ReadToEnd();
                        string error = childProcess.StandardError.ReadToEnd();

                        Console.WriteLine("Ожидаем завершения дочернего процесса...");
                        childProcess.WaitForExit();

                        int exitCode = childProcess.ExitCode;

                        Console.WriteLine("\n--- Вывод дочернего процесса ---");
                        Console.WriteLine(output);
                        if (!string.IsNullOrEmpty(error))
                        {
                            Console.WriteLine("\n--- Ошибки дочернего процесса ---");
                            Console.WriteLine(error);
                        }
                        Console.WriteLine("-------------------------------\n");

                        Console.WriteLine($"Дочерний процесс завершился с кодом: {exitCode}");
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: Не удалось запустить дочерний процесс.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}");
            }

            Console.WriteLine("Родительское приложение завершило работу.");
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    } 
}