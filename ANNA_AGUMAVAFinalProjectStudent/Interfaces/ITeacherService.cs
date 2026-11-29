using ANNA_AGUMAVAFinalProjectStudent.Models;
using ANNA_AGUMAVAFinalProjectStudent.Services.Service;

namespace ANNA_AGUMAVAFinalProjectStudent.Interfaces;

internal interface ITeacherService
{
    List<Teacher> GetTeachers();
    Task<List<Teacher>> LoadTeachers();
    Task SaveDataAsync();
}
