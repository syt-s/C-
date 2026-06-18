using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SnakeGame.Services
{
    public static class ScoreService
    {
        private static int Port = 19876;  // ← 换端口，避免5000冲突
        private const string DataFile = "rank.txt";
        private static List<Tuple<string, int>> _scoreList = new();
        private static readonly object _lock = new object();
        private static TcpListener? _listener;
        private static Task? _serverTask;
        private static bool _serverRunning = false;

        public static void StartLocalScoreServer()
        {
            try
            {
                // 尝试找一个可用端口
                Port = FindAvailablePort(Port);
                
                LoadScoreData();
                _listener = new TcpListener(IPAddress.Loopback, Port);
                _listener.Start();
                _serverRunning = true;
                _serverTask = Task.Run(RunServerLoop);
                
                System.Diagnostics.Debug.WriteLine($"[ScoreService] 服务器启动成功，端口: {Port}");
            }
            catch (Exception ex)
            {
                _serverRunning = false;
                System.Diagnostics.Debug.WriteLine($"[ScoreService] 启动失败: {ex.Message}");
            }
        }

        // 查找可用端口
        private static int FindAvailablePort(int startPort)
        {
            for (int p = startPort; p < startPort + 100; p++)
            {
                try
                {
                    var listener = new TcpListener(IPAddress.Loopback, p);
                    listener.Start();
                    listener.Stop();
                    return p;
                }
                catch
                {
                    continue;
                }
            }
            return startPort; //  fallback
        }

        private static async Task RunServerLoop()
        {
            while (_listener != null && _serverRunning)
            {
                try
                {
                    var client = await _listener.AcceptTcpClientAsync();
                    _ = HandleSingleClient(client);
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (SocketException)
                {
                    break;
                }
                catch
                {
                    // 继续监听
                }
            }
        }

        private static async Task HandleSingleClient(TcpClient client)
        {
            try
            {
                using var stream = client.GetStream();
                byte[] buffer = new byte[1024];
                int readLen = await stream.ReadAsync(buffer, 0, buffer.Length);
                string msg = Encoding.UTF8.GetString(buffer, 0, readLen);

                if (msg.StartsWith("UPLOAD|"))
                {
                    var parts = msg.Split('|');
                    if (parts.Length >= 3)
                    {
                        string name = parts[1];
                        if (int.TryParse(parts[2], out int score))
                        {
                            lock (_lock)
                            {
                                _scoreList.Add(Tuple.Create(name, score));
                                SaveScoreData();
                            }
                        }
                    }
                }
                else if (msg == "QUERY")
                {
                    string output;
                    lock (_lock)
                    {
                        _scoreList.Sort((a, b) => b.Item2.CompareTo(a.Item2));
                        var sb = new StringBuilder();
                        int takeCount = Math.Min(10, _scoreList.Count);
                        for (int i = 0; i < takeCount; i++)
                        {
                            sb.Append($"{_scoreList[i].Item1} - {_scoreList[i].Item2}分|");
                        }
                        output = sb.ToString();
                    }
                    byte[] sendBuf = Encoding.UTF8.GetBytes(output);
                    await stream.WriteAsync(sendBuf, 0, sendBuf.Length);
                }
            }
            catch
            {
            }
            finally
            {
                client.Close();
            }
        }

        // ========== 直接文件操作版本（更可靠）==========

        public static void UploadScore(string playerName, int score)
        {
            // 方案A: 直接写文件（最可靠）
            lock (_lock)
            {
                _scoreList.Add(Tuple.Create(playerName, score));
                SaveScoreData();
            }

            // 方案B: 同时尝试TCP上传（保持兼容性）
            if (_serverRunning)
            {
                try
                {
                    using var client = new TcpClient();
                    client.Connect("127.0.0.1", Port);
                    using var stream = client.GetStream();
                    byte[] data = Encoding.UTF8.GetBytes($"UPLOAD|{playerName}|{score}");
                    stream.Write(data, 0, data.Length);
                }
                catch
                {
                    // TCP失败不影响，文件已写入
                }
            }
        }

        public static string[] QueryRankTop10()
        {
            // 直接读文件（绕过TCP，避免连接问题）
            lock (_lock)
            {
                LoadScoreData(); // 重新加载最新数据
                _scoreList.Sort((a, b) => b.Item2.CompareTo(a.Item2));
                
                var result = new List<string>();
                int takeCount = Math.Min(10, _scoreList.Count);
                for (int i = 0; i < takeCount; i++)
                {
                    result.Add($"{_scoreList[i].Item1} - {_scoreList[i].Item2}分");
                }
                return result.ToArray();
            }
        }

        private static void LoadScoreData()
        {
            if (!File.Exists(DataFile)) return;
            
            string[] lines = File.ReadAllLines(DataFile);
            _scoreList.Clear();
            foreach (var line in lines)
            {
                var sp = line.Split(',');
                if (sp.Length == 2 && int.TryParse(sp[1], out int s))
                {
                    _scoreList.Add(Tuple.Create(sp[0], s));
                }
            }
        }

        private static void SaveScoreData()
        {
            List<string> lines = new();
            foreach (var item in _scoreList)
            {
                lines.Add($"{item.Item1},{item.Item2}");
            }
            File.WriteAllLines(DataFile, lines);
        }

        public static void StopServer()
        {
            _serverRunning = false;
            _listener?.Stop();
            _listener = null;
        }
    }
}