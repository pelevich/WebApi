using System.Diagnostics;
using WEbApi.Domain;

namespace WebApi.Domain
{
    public class PipeFileRepository
    {
        // <summary>
        // Создаем пайп, после процесс
        // Ожидаем когда бэк (клиент) подключится к пайпу и после передаем бинарник файла
        // </summary>
        // <param name="fileData">бинарник файла pdf</param>
        // <param name="fileLight">размер файла pdf</param>
        // <param name="number_pipe">номер пайпа</param>
        // <returns>спарщеные данные</returns>
        public static async Task<string> processing(byte[] file, long fileLight, int number_pipe)
        {
            MyPipe pipe = new MyPipe();
            await pipe.InstancPipe("Pipe_number_" + number_pipe.ToString());

            string publishDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string releaseDirectory = Directory.GetParent(Directory.GetParent(publishDirectory).FullName).FullName;
            string appPath = Path.Combine(releaseDirectory, "MauiApp", "MauiApp.exe");
            Debug.WriteLine($"{appPath}  path");
            string arg1 = "Pipe_number_" + number_pipe.ToString();
            string arg2 = $"{fileLight}";

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = appPath,
                Arguments = $"{arg1} {arg2}",
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden,
                UseShellExecute = false
            };

            Process process = Process.Start(startInfo);

            await pipe.server.WaitForConnectionAsync();
            await pipe.WriteMessage(file, fileLight-1);
            await pipe.ReadMessage();
            return pipe.receivedMessage;
        }
    }
}
