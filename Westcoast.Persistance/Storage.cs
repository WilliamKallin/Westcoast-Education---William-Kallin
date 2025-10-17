using System.Runtime.InteropServices;
using System.Text.Encodings.Web;
using System.Text.Json;
using Westcoast.Domain;


namespace Westcoast.Persistance;

public class Storage
{
    private static JsonSerializerOptions _options = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public static void WriteJson(string path, List<Course> courses)
    {
        string json = JsonSerializer.Serialize(courses, _options);
        File.WriteAllText(path, json);
    }

    public static List<Course> ReadJson(string path)
    {
        _options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var json = File.ReadAllText(path);

        var courses = JsonSerializer.Deserialize<List<Course>>(json, _options);

        return courses ?? [];



    }



}
