using ANNA_AGUMAVA_MARIAM_TURMANIDZE_FinalProjectStudent.Models;

namespace ANNA_AGUMAVAFinalProjectStudent.Models;

internal class Teachers
{
    /// <summary>
    /// The full name of the teacher.
    /// </summary>
    private string teacherName = string.Empty;


    /// <summary>
    /// The unique ID of the teacher.
    /// </summary>
    private int id;


    /// <summary>
    /// The teacher's date of birth.
    /// </summary>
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
            if (value > today.AddYears(-20))
            {
                throw new ArgumentException("Student must be at least 20 years old");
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


    /// <summary>
    /// Initializes a new instance of the <see cref="Teachers"/> class with default values.
    /// Required for JSON deserialization.
    /// </summary>
    public Teachers()
    {

    }


    /// <summary>
    /// Initializes a new instance of the <see cref="Teachers"/> class with the specified details.
    /// </summary>
    /// <param name="teacherName">The full name of the teacher.</param>
    /// <param name="birthDate">The teacher's date of birth.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the birth date is not valid.
    /// </exception>
    public Teachers(string teacherName, DateOnly birthDate)
    {
        this.TeacherName = teacherName;
        this.BirthDate = birthDate;
    }
}
