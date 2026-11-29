using ANNA_AGUMAVA_MARIAM_TURMANIDZE_FinalProjectStudent.Helpers;
using ANNA_AGUMAVA_MARIAM_TURMANIDZE_FinalProjectStudent.Models;
using ANNA_AGUMAVAFinalProjectStudent.Models;
using ANNA_AGUMAVAFinalProjectStudent.Services.Service;

namespace ANNA_AGUMAVAFinalProjectStudent.Helpers;

internal class TeacherActions
{
    /// <summary>
    /// Provides teacher data retrieval and management operations.
    /// </summary>
    private readonly TeacherManagement teacherManagement;
    /// <summary>
    /// Initializes a new instance of the <see cref="TeacherActions"/> class.
    /// </summary>
    /// <param name="teacherManagement">The service used to manage teacher records.</param>
    public TeacherActions(TeacherManagement teacherManagement)
    {
        this.teacherManagement = teacherManagement;
    }
    /// <summary>
    /// Displays all teachers, or a message if no teachers are available.
    /// </summary>
    public void ShowAll()
    {
        Console.WriteLine("---- See all Teachers ----");

        try
        {
            List<Teacher> allTeachers = teacherManagement.GetAllTeachers();
            if (allTeachers.Count == 0)
            {
                Console.WriteLine("No teachers found!");
            }
            else
            {
                foreach (Teacher teacher in allTeachers)
                {
                    Console.WriteLine(
                    $"Name: {teacher.TeacherName}, ID: {teacher.Id}, Age: {teacher.Age}");
                    foreach (TeachingGroup group in teacher.Groups)
                    {
                        Console.WriteLine($"Course: {group.Course}, Group: {group.RollNumber}");
                        Console.WriteLine();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        ConsoleHelper.Pause();
    }
    /// <summary>
    /// Prompts for a teacher's name and displays the matching teacher or teacher, if found.
    /// </summary>
    public void SearchByName()
    {
        Console.WriteLine("---- Search Teacher with Name ----");
        string name = ConsoleHelper.ReadText("Name: ");
        ShowResultsTeacher(teacherManagement.GetTeachersByName(name));
    }
    /// <summary>
    /// Prompts for a teacher ID and displays the matching teacher, if found.
    /// </summary>
    public void SearchById()
    {
        Console.WriteLine("---- Search Teacher with Id ----");
        int id = ConsoleHelper.ReadInt("Id: ");
        ShowResultTeacher(teacherManagement.GetTeacherById(id));
    }


    /// <summary>
    /// Prompts for a Roll number and displays a matching teacher, if found.
    /// </summary>
    public void SearchByRollNumber()
    {
        Console.WriteLine("---- Search teacher by Roll Number ----");
        string rollNumber = ConsoleHelper.ReadText("Roll Number R{course}_{group}: ");
        ShowResultsTeacher(teacherManagement.GetTeachersByRollNumber(rollNumber));
    }

    /// <summary>
    /// Prompts for a birth date and displays a matching student or students, if found.
    /// </summary>
    public void SearchByBirthDate()
    {
        Console.WriteLine("---- Search teacher with Birth Date ----");
        DateOnly birthDate = ConsoleHelper.ReadDate("Birth Date (yyyy-MM-dd): ");
        ShowResultsTeacher(teacherManagement.GetTeachersByBirthDate(birthDate));
    }


    /// <summary>
    /// Displays students in order of increasing age.
    /// </summary>
    public void ShowByIncreasingAge()
    {
        Console.WriteLine("---- Get Students By Increasing Age ----");
        PrintWithAge(teacherManagement.GetTeachersByIncreasingAge());
    }
    /// <summary>
    /// Displays students in order of decreasing age.
    /// </summary>
    public void ShowByDecreasingAge()
    {
        Console.WriteLine("---- Get Students By Decreasing Age ----");
        PrintWithAge(teacherManagement.GetTeachersByDecreasingAge());
    }


    /// <summary>
    /// Prompts for a course and displays teacher enrolled in it.
    /// </summary>
    public void ShowByCourse()
    {
        Console.WriteLine("---- Get Teachers By Course ----");

        TeachingCourse course = teacherManagement.ReadCourse();

        Teacher? teacher = teacherManagement.GetTeacherByCourse(course);

        if (teacher == null)
        {
            Console.WriteLine($"No teacher found for the course: {course}");
        }
        else
        {
            Console.WriteLine($"Name: {teacher.TeacherName}, Id: {teacher.Id}");
            Console.WriteLine("Groups: ");
            foreach (TeachingGroup group in teacher.Groups.Where(g => g.Course == course))
            {
                Console.WriteLine(group.RollNumber);
            }
        }
        ConsoleHelper.Pause();
    }
    /// <summary>
    /// Prompts for teachers details and adds a new teacher.
    /// </summary>
    /// <returns>A task representing the asynchronous add operation.</returns>
    public async Task AddTeacherAsync()
    {
        Console.WriteLine("---- Add new Teacher ----");
        Teacher teacher = new Teacher();
        teacher.TeacherName = ConsoleHelper.ReadRequired("Name: ");
        while (true)
        {
            DateOnly birthDate = ConsoleHelper.ReadDate("Birth Date (yyyy-MM-dd): ");
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            DateOnly latestAllowed = today.AddYears(-20);
            if (birthDate > latestAllowed)
            {
                Console.WriteLine("Teacher must be at least 20 years old.");
                continue;
            }
            try
            {
                teacher.BirthDate = birthDate;
                break;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        int groupCount;
        while (true)
        {
            string input = ConsoleHelper.ReadText("How many groups? (1 or 2): ");
            if (int.TryParse(input, out groupCount) && groupCount >= 1 && groupCount <= 2)
            {
                break;
            }
            Console.WriteLine("Please enter 1 or 2.");
        }
        for (int i = 1; i <= groupCount; i++)
        {
            Console.WriteLine($"Select course for group {i}: ");
            TeachingCourse course = teacherManagement.ReadCourse();
            teacher.Groups.Add(new TeachingGroup(course, ""));
        }
        try
        {
            await teacherManagement.AddTeacherAsync(teacher);
            Console.WriteLine($"'{teacher.TeacherName}' was added to the List of Teachers");

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        ConsoleHelper.Pause();
    }


    /// <summary>
    /// Prompts for a teachers ID and deletes the corresponding student.
    /// </summary>
    /// <returns>A task representing the asynchronous delete operation.</returns>
    public async Task DeleteTeacherAsync()
    {
        Console.WriteLine("---- Delete Teacher by Id ----");
        int id = ConsoleHelper.ReadInt("Id: ");
        if (await teacherManagement.DeleteTeacherByIdAsync(id))
        {
            Console.WriteLine($"Teacher with Id {id} has been deleted.");
        }
        else
        {
            Console.WriteLine($"No Teacher found with Id {id}.");
        }
        ConsoleHelper.Pause();
    }
    /// <summary>
    /// Displays a teacher or a message if no matching teacher was found.
    /// </summary>
    /// <param name="teacher">The student to display, or <see langword="null"/> if there is no match.</param>
    private static void ShowResultTeacher(Teacher? teacher)
    {
        if (teacher == null)
        {
            Console.WriteLine("No teacher found!");
        }
        else
        {
            ConsoleHelper.PrintTeacher(teacher);
        }
        ConsoleHelper.Pause();
    }
    /// <summary>
    /// Displays a list of teachers or a message if no matching teacher was found.
    /// </summary>
    /// <param name="teachers"></param>
    private static void ShowResultsTeacher(List<Teacher?> teachers)
    {
        if (teachers == null || teachers.Count == 0)
        {
            Console.WriteLine("No teacher found!");
        }
        else
        {
            foreach (Teacher? teacher in teachers)
            {
                ConsoleHelper.PrintTeacher(teacher);
            }
        }
        ConsoleHelper.Pause();
    }
    /// <summary>
    /// Displays students and their ages.
    /// </summary>
    /// <param name="teachers">The teachers to display.</param>
    private static void PrintWithAge(List<Teacher> teachers)
    {
        foreach (Teacher teacher in teachers)
        {
            Console.WriteLine($"Name: {teacher.TeacherName}, Age: {teacher.Age}");
        }
        ConsoleHelper.Pause();
    }
}
