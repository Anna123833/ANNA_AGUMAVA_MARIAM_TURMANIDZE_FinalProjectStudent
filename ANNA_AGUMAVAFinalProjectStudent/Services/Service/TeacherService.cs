using ANNA_AGUMAVAFinalProjectStudent.Interfaces;
using ANNA_AGUMAVAFinalProjectStudent.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ANNA_AGUMAVAFinalProjectStudent.Services.Service;

/// <summary>
/// Loads, stores, and saves the teacher data in a JSON file.
/// </summary>
internal class TeacherService : ITeacherService
{

    /// <summary>
    /// The list of teachers currently loaded in memory.
    /// </summary>
    private List<Teacher> teachers = new();


    /// <summary>
    /// The name of the JSON file where the teachers are stored.
    /// </summary>
    private const string fileName = "teachers.json";


    /// <summary>
    /// The full path of the JSON file where the teachers are stored.
    /// </summary>
    private readonly string filePath;


    /// <summary>
    /// The JSON serializer options used for reading and writing the teacher data.
    /// Writes indented JSON, ignores the case of property names, and stores enum values as text.
    /// </summary>
    private readonly JsonSerializerOptions jsonSerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };


    /// <summary>
    /// Initializes a new instance of the <see cref="TeacherService"/> class.
    /// </summary>
    /// <param name="filePath">The path of the JSON file where the teachers are stored.</param>
    /// <param name="teachers">The list of teachers to start with.</param>
    public TeacherService(string filePath, List<Teacher> teachers)
    {
        this.filePath = filePath;
        this.teachers = teachers;
    }


    /// <summary>
    /// Creates a new <see cref="TeacherService"/>, loads the teachers from the JSON file,
    /// and sets the next teacher ID.
    /// </summary>
    /// <returns>A task containing the created and loaded teacher service.</returns>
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


    /// <summary>
    /// Gets the list of teachers currently loaded in memory.
    /// </summary>
    /// <returns>A list of all loaded teachers.</returns>
    public List<Teacher> GetTeachers()
    {
        return teachers;
    }


    /// <summary>
    /// Loads the teachers from the JSON file.
    /// If the file does not exist, is empty, or cannot be read, an empty list is returned.
    /// </summary>
    /// <returns>A task containing the list of loaded teachers.</returns>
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


    /// <summary>
    /// Gets the full path of the teachers JSON file, inside the "Data" folder of the project.
    /// The folder is created if it does not exist.
    /// </summary>
    /// <returns>The full path of the JSON file.</returns>
    private static string GetFilePath()
    {
        string folderName = "Data";

        string projectPath = Directory.GetParent(Environment.CurrentDirectory)?.Parent?.Parent?.FullName ?? string.Empty;

        string folderPath = Path.Combine(projectPath, folderName);

        Directory.CreateDirectory(folderPath);

        return Path.Combine(folderPath, fileName);
    }


    /// <summary>
    /// Saves the current list of teachers to the JSON file.
    /// </summary>
    /// <returns>A task representing the asynchronous save operation.</returns>
    public async Task SaveDataAsync()
    {
        string json = JsonSerializer.Serialize(
            teachers,
            jsonSerializerOptions);

        await File.WriteAllTextAsync(filePath, json);
    }
}