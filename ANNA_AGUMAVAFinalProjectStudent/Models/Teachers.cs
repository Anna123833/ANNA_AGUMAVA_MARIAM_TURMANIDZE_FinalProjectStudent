using ANNA_AGUMAVA_MARIAM_TURMANIDZE_FinalProjectStudent.Models;

namespace ANNA_AGUMAVAFinalProjectStudent.Models;

internal class Teachers
{
    private string teacherName = string.Empty;
    private int id;
    private DateOnly birthDate;

    /// <summary>Gets or sets the teacher's name.</summary>
    public string TeacherName
    {
        get => teacherName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Student can not be empty.");
            }
            teacherName = value.Trim();
        }
    }


    /// <summary>Gets or sets the teacher's ID.</summary>
    public int Id
    {
        get => id;
        set
        {
            if (value < 1)
            {
                throw new ArgumentException("Id can not be 0 or negative integer");
            }
            id = value;
        }
    }


    /// <summary>Gets or sets the teacher's Group. Default Null.</summary>
    public List<TeachingGroup> Groups { get; set; } = new();



    /// <summary>Gets or sets the teacher's date of birth and validates it.</summary>
    public DateOnly BirthDate
    {
        get => birthDate;
        set
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            if (value > today)
            {
                throw new ArgumentException("Birth date can not be in the future");
            }
            if (value < today.AddYears(-110))
            {
                throw new ArgumentException("Invalid Birth date");
            }
            birthDate = value;
        }
    }



    /// <summary>Gets the teacher's age.</summary>
    public int Age
    {
        get
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            int age = today.Year - birthDate.Year;
            if (BirthDate > today.AddYears(-age))
            {
                age--;
            }
            return age;
        }
    }


    public Teachers()
    {

    }
    public Teachers(string teacherName, DateOnly birthDate)
    {
        this.TeacherName = teacherName;
        this.BirthDate = birthDate;
    }
}
