namespace LogWriter;

public static class Logger
{
    /// <summary> ユーザーのローカルフォルダ </summary>
    static readonly string appDataLocal = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    /// <summary> ログ出力フォルダ </summary>
    static string logFolder = "";

    static Logger()
    {

    }

    static void InitLogger(string systemName)
    {
        logFolder = Path.Combine(appDataLocal, systemName);

        // フォルダが存在しなければ作成
        if (!Directory.Exists(logFolder))
            Directory.CreateDirectory(logFolder);
        else
        {
            var files = Directory.GetFiles(logFolder, "*.log");
            // 日付順にソート
            Array.Sort(files, (a, b) => File.GetCreationTime(a).CompareTo(File.GetCreationTime(b)));

            int maxFiles = 10; // 最新10ファイルを残す
            foreach (var file in files)
            {
                var creationTime = File.GetCreationTime(file);
                if (files.Length > maxFiles)
                {
                    try { File.Delete(file); } catch { /* 握りつぶす */ }
                }
            }
        }        
    }

    static string GetLogPath()
    {
        DateTime now = DateTime.Now;
        string formatted = now.ToString("yyyy/MM/dd");
        string filePath = Path.Combine(logFolder, $"{formatted}.log");

        // ファイルが存在しなければ作成
        if (!File.Exists(filePath))
            File.Create(filePath);

        return filePath;
    }

    public static void Info(string message) => Log("INFO", message);
    public static void Error(string message) => Log("ERROR", message);

    static void Log(string level, string message)
    {
        try
        {
            var logPath = GetLogPath();
            var text = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}";
            File.AppendAllText(logPath, text + Environment.NewLine);
        }
        catch (Exception ex)
        {
            // 本来のログは書けなかったが、コンソールに出力
            Console.WriteLine($"ログ書き込み失敗: {ex.Message}");
        }
    }

}
