using ANNA_AGUMAVAFinalProjectStudent.Interfaces;
using ANNA_AGUMAVAFinalProjectStudent.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ANNA_AGUMAVAFinalProjectStudent.Services.Service;

internal class TeacherService : ITeacherService
{
    private List<Teacher> teachers = new();

    private const string fileName = "teachers.json";

    private readonly string filePath;

    private readonly JsonSerializerOptions jsonSerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public TeacherService(string filePath, List<Teacher> teachers)
    {
        this.filePath = filePath;
        this.teachers = teachers;
    }

    public static async Task<TeacherService> CreateAsync()
    {
        string filePath = GetFilePath();

        TeacherService service = new TeacherService(filePath, []);

        List<Teacher> loadedTeachers = await service.LoadTeachers();

        service.teachers.AddRange(loadedTeachers);

        int maxId = loadedTeachers.Count == 0 ? 0 : loadedTeachers.Max(t => t.Id);

        Teacher.SetNextId(maxId + 1);

        return service;
    }

    public List<Teacher> GetTeachers()
    {
        return teachers;
    }

    public async Task<List<Teacher>> LoadTeachers()
    {
        try
        {
            if (!File.Exists(filePath))
            {
                return new List<Teacher>();
            }

            string json = await File.ReadAllTextAsync(filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Teacher>();
            }

            return JsonSerializer.Deserialize<List<Teacher>>(json, jsonSerializerOptions) ?? new List<Teacher>();
        }
        catch (JsonException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (IOException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine(ex.Message);
        }

        return new List<Teacher>();
    }

    private static string GetFilePath()
    {
        string folderName = "Data";

        string projectPath = Directory.GetParent(Environment.CurrentDirectory)?.Parent?.Parent?.FullName ?? string.Empty;

        string folderPath = Path.Combine(projectPath, folderName);

        Directory.CreateDirectory(folderPath);

        return Path.Combine(folderPath, fileName);
    }

    public async Task SaveDataAsync()
    {
        string json = JsonSerializer.Serialize(
            teachers,
            jsonSerializerOptions);

        await File.WriteAllTextAsync(filePath, json);
    }
}