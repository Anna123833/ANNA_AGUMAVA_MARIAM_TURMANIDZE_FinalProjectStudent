using ANNA_AGUMAVAFinalProjectStudent.Models;

namespace ANNA_AGUMAVAFinalProjectStudent.Interfaces;
/// <summary>
/// Defines the operations for managing and retrieving teacher records.
/// </summary>
internal interface ITeacherManagement
{
    /// <summary>
    /// Adds a new teacher to the list of teachers.
    /// </summary>
    /// <param name="teacher">The teacher to add.</param>
    /// <returns>A task representing the asynchronous add operation.</returns>
    Task AddTeacherAsync(Teacher teacher);


    /// <summary>
    /// Gets all teachers.
    /// </summary>
    /// <returns>A list of all teachers.</returns>
    List<Teacher> GetAllTeachers();


    /// <summary>
    /// Gets all teachers sorted from the youngest to the oldest.
    /// </summary>
    /// <returns>A list of teachers in order of increasing age.</returns>
    List<Teacher> GetTeachersByIncreasingAge();


    /// <summary>
    /// Gets all teachers sorted from the oldest to the youngest.
    /// </summary>
    /// <returns>A list of teachers in order of decreasing age.</returns>
    List<Teacher> GetTeachersByDecreasingAge();


    /// <summary>
    /// Gets the teachers whose name matches the specified name.
    /// </summary>
    /// <param name="teacherName">The name to search for.</param>
    /// <returns>A list of matching teachers, or an empty list if none are found.</returns>
    List<Teacher?> GetTeachersByName(string teacherName);


    /// <summary>
    /// Gets the teachers who teach the group with the specified roll number.
    /// </summary>
    /// <param name="rollNumber">The group roll number, in the format R{course}_{group}.</param>
    /// <returns>A list of matching teachers, or an empty list if none are found.</returns>
    List<Teacher?> GetTeachersByRollNumber(string rollNumber);


    /// <summary>
    /// Gets the teacher with the specified ID.
    /// </summary>
    /// <param name="id">The ID of the teacher to find.</param>
    /// <returns>The matching teacher, or <see langword="null"/> if no teacher has that ID.</returns>
    Teacher? GetTeacherById(int id);


    /// <summary>
    /// Gets the teachers born on the specified date.
    /// </summary>
    /// <param name="birthdateDate">The birth date to search for.</param>
    /// <returns>A list of matching teachers, or an empty list if none are found.</returns>
    List<Teacher?> GetTeachersByBirthDate(DateOnly birthdateDate);


    /// <summary>
    /// Gets the teacher who teaches the specified course.
    /// </summary>
    /// <param name="course">The course to search for.</param>
    /// <returns>The matching teacher, or <see langword="null"/> if no teacher teaches that course.</returns>
    Teacher? GetTeacherByCourse(TeachingCourse course);


    /// <summary>
    /// Deletes the teacher with the specified ID.
    /// </summary>
    /// <param name="id">The ID of the teacher to delete.</param>
    /// <returns>
    /// A task containing <see langword="true"/> if the teacher was deleted;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    Task<bool> DeleteTeacherByIdAsync(int id);


    /// <summary>
    /// Prompts the user to choose a course and returns the selection.
    /// </summary>
    /// <returns>The selected teaching course.</returns>
    TeachingCourse ReadCourse();
}