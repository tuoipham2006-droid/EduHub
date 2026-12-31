namespace EduHub.Ch02.Logging;

public class FileLogger(string path) : IAppLogger
{
    public void Log(string message) =>
        File.AppendAllText(path, $"[{DateTime.Now}] {message}\n");
}
