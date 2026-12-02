using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;

namespace AoC.Base.Dto;

public class ApiConfig
{
    public ApiConfig()
    {
        filePath = Path.Combine(Directory.GetParent(Assembly.GetEntryAssembly().Location).FullName, "apiConfig.json");
    }

    public static ApiConfig Load()
    {
        var filePath = Path.Combine(Directory.GetParent(Assembly.GetEntryAssembly().Location).FullName, "apiConfig.json");
        if (!File.Exists(filePath))
        {
            File.Create(filePath).Close();
            var conf = new ApiConfig();
            conf.Save();
            return conf;
        }
        
        try
        {
            var contents = File.ReadAllText(filePath);
            var config = JsonSerializer.Deserialize<ApiConfig>(contents);
            return config;
        }
        catch (JsonException)
        {
            var conf = new ApiConfig();
            conf.Save();
            return conf;
        }
    }

    private string filePath;
    public int Year { get; set; } = DateTime.Now.Year;
    public string SessionKey { get; set; } = string.Empty;

    public void Save()
    {
        var contents = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllLines(filePath, new List<string>() { contents });
    }
}