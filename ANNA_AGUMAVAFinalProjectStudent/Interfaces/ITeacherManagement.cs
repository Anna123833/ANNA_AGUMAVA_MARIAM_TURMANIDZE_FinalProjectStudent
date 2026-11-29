using ANNA_AGUMAVAFinalProjectStudent.Models;

namespace ANNA_AGUMAVAFinalProjectStudent.Interfaces;

internal interface ITeacherManagement
{
    Task AddTeacherAsync(Teacher teacher);
    List<Teacher> GetAllTeachers();
    List<Teacher> GetTeachersByIncreasingAge();
    List<Teacher> GetTeachersByDecreasingAge();
    List<Teacher?> GetTeachersByName(string teacherName);
    List<Teacher?> GetTeachersByRollNumber(string rollNumber);
    Teacher? GetTeacherById(int id);
    List<Teacher?> GetTeachersByBirthDate(DateOnly birthdateDate);
    Teacher? GetTeacherByCourse(TeachingCourse course);
    Task<bool> DeleteTeacherByIdAsync(int id);
    TeachingCourse ReadCourse();
}