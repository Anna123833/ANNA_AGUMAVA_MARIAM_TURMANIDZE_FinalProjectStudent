using ANNA_AGUMAVA_MARIAM_TURMANIDZE_FinalProjectStudent.Models;

namespace ANNA_AGUMAVAFinalProjectStudent.Models;

internal class Teacher : Teachers
{
    // The ID assigned to the next teacher.
    private static int nextId = 1;

    /// <summary>
    /// Initializes a teacher and assigns only next ID.
    /// </summary>
    public Teacher() : base()
    {
        this.Id = nextId++;
    }


    /// <summary>
    /// Initializes a teacher and assigns the next available identifier.
    /// </summary>
    /// <param name="teacherName"></param>
    /// <param name="birthDate"></param>
    public Teacher(string teacherName, DateOnly birthDate) : base(teacherName, birthDate)
    {
        Id = nextId++;
    }


    /// <summary>
    /// Sets the identifier that will be assigned to the next teacher.
    /// </summary>
    public static void SetNextId(int value)
    {
        nextId = value;
    }


    /// <summary>
    /// Returns a readable summary of the teacher's details.
    /// </summary>
    /// <returns>A string representing the teacher.</returns>
    public override string ToString()
    {
        return $"Id: {Id}, Student Name: {TeacherName}, Age: {Age}, Birth Date: {BirthDate}, Groups: {string.Join(",", Groups)}";
    }
}
