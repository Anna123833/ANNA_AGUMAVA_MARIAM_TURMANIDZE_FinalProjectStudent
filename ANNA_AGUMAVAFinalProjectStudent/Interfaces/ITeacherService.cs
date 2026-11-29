using ANNA_AGUMAVAFinalProjectStudent.Models;
using ANNA_AGUMAVAFinalProjectStudent.Services.Service;

namespace ANNA_AGUMAVAFinalProjectStudent.Interfaces;
/// <summary>
/// Defines the operations for loading, accessing, and saving teacher data.
/// </summary>
internal interface ITeacherService
{
    /// <summary>
    /// Gets the list of teachers currently loaded in memory.
    /// </summary>
    /// <returns>A list of all loaded teachers.</returns>
    List<Teacher> GetTeachers();


    /// <summary>
    /// Loads the teachers from the JSON file.
    /// </summary>
    /// <returns>A task containing the list of loaded teachers.</returns>
    Task<List<Teacher>> LoadTeachers();


    /// <summary>
    /// Saves the current list of teachers to the JSON file.
    /// </summary>
    /// <returns>A task representing the asynchronous save operation.</returns>
    Task SaveDataAsync();
}
