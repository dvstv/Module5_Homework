using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        ConfigurationManager config1 = ConfigurationManager.GetInstance();
        ConfigurationManager config2 = ConfigurationManager.GetInstance();
        
        Console.WriteLine($"один и тот же экземпляр? {ReferenceEquals(config1, config2)}");
        
        config1.SetSetting("database", "localhost");
        config1.SetSetting("port", "5432");
        config1.SetSetting("username", "admin");
        
        Console.WriteLine($"database: {config2.GetSetting("database")}");
        Console.WriteLine($"port: {config2.GetSetting("port")}");
        
        config1.SaveToFile("config.txt");
        
        ConfigurationManager config3 = ConfigurationManager.GetInstance();
        config3.LoadFromFile("config.txt");
        
        Console.WriteLine("\n=== тест многопоточности ===");
        Thread thread1 = new Thread(() => {
            ConfigurationManager cfg = ConfigurationManager.GetInstance();
            Console.WriteLine($"поток 1: {cfg.GetHashCode()}");
        });
        
        Thread thread2 = new Thread(() => {
            ConfigurationManager cfg = ConfigurationManager.GetInstance();
            Console.WriteLine($"поток 2: {cfg.GetHashCode()}");
        });
        
        thread1.Start();
        thread2.Start();
        thread1.Join();
        thread2.Join();
    }
}

public sealed class ConfigurationManager
{
    private static ConfigurationManager? instance = null;
    private static readonly object lockObject = new object();
    
    private Dictionary<string, string> settings;
    
    private ConfigurationManager()
    {
        settings = new Dictionary<string, string>();
        Console.WriteLine("ConfigurationManager инициализирован");
    }
    
    public static ConfigurationManager GetInstance()
    {
        if (instance == null)
        {
            lock (lockObject)
            {
                if (instance == null)
                {
                    instance = new ConfigurationManager();
                }
            }
        }
        return instance;
    }
    
    public void SetSetting(string key, string value)
    {
        lock (lockObject)
        {
            if (settings.ContainsKey(key))
            {
                settings[key] = value;
            }
            else
            {
                settings.Add(key, value);
            }
            Console.WriteLine($"настройка установлена: {key} = {value}");
        }
    }
    
    public string GetSetting(string key)
    {
        lock (lockObject)
        {
            if (settings.ContainsKey(key))
            {
                return settings[key];
            }
            else
            {
                throw new KeyNotFoundException($"настройка '{key}' не найдена");
            }
        }
    }
    
    public void SaveToFile(string filePath)
    {
        lock (lockObject)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    foreach (KeyValuePair<string, string> setting in settings)
                    {
                        writer.WriteLine($"{setting.Key}={setting.Value}");
                    }
                }
                Console.WriteLine($"настройки сохранены в файл: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ошибка сохранения: {ex.Message}");
            }
        }
    }
    
    public void LoadFromFile(string filePath)
    {
        lock (lockObject)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException($"файл '{filePath}' не найден");
                }
                
                settings.Clear();
                string[] lines = File.ReadAllLines(filePath);
                
                foreach (string line in lines)
                {
                    string[] parts = line.Split('=');
                    if (parts.Length == 2)
                    {
                        settings.Add(parts[0].Trim(), parts[1].Trim());
                    }
                }
                Console.WriteLine($"настройки загружены из файла: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ошибка загрузки: {ex.Message}");
            }
        }
    }
    
    public void DisplayAllSettings()
    {
        lock (lockObject)
        {
            Console.WriteLine("=== все настройки ===");
            foreach (KeyValuePair<string, string> setting in settings)
            {
                Console.WriteLine($"{setting.Key}: {setting.Value}");
            }
        }
    }
}