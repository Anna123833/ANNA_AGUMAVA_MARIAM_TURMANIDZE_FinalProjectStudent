using ANNA_AGUMAVAFinalProjectStudent.Interfaces;
using ANNA_AGUMAVAFinalProjectStudent.Models;

namespace ANNA_AGUMAVAFinalProjectStudent.Services.Service;

internal class TeacherManagement : ITeacherManagement
{
    /// <summary>
    /// The list of teachers currently loaded in memory.
    /// </summary>
    private readonly List<Teacher> teachers;

    /// <summary>
    /// The service used to load and save the teacher data, or <see langword="null"/> if none was provided.
    /// </summary>
    private readonly TeacherService? service;
    /// <summary>Initializes teacher management using data from a service.</summary>
    /// <param name="service">The service used to load and save teacher data.</param>
    public TeacherManagement(TeacherService service)
    {
        this.service = service;
        teachers = service.GetTeachers();
    }
    /// <summary>Initializes teacher management with the provided teacher list.</summary>
    /// <param name="teachers">The list of teachers to manage.</param>
    public TeacherManagement(List<Teacher> teachers)
    {
        this.teachers = teachers;
    }
    /// <summary>
    /// Adds a tecaher, assigns a roll number, and saves the data if a service is available.
    /// </summary>
    /// <param name="teacher"></param>
    /// <returns></returns>
    public async Task AddTeacherAsync(Teacher teacher)
    {
        if (teacher.Groups.Count < 1 || teacher.Groups.Count > 2)
        {
            throw new ArgumentException("A teacher must have 1 or 2 groups.");
        }

        foreach (TeachingGroup group in teacher.Groups)
        {
            if (!Enum.IsDefined(typeof(TeachingCourse), group.Course))
            {
                throw new ArgumentException("Invalid course.");
            }

            bool courseHasTeacher = teachers.Any(t => t.Groups.Any(g => g.Course == group.Course));

            if (courseHasTeacher)
            {
                throw new ArgumentException($"Course {group.Course} already has a teacher.");
            }
        }

        foreach (TeachingGroup group in teacher.Groups)
        {
            int groupNumber = 1;

            foreach (TeachingGroup previousGroup in teacher.Groups)
            {
                if (previousGroup == group)
                    break;

                if (previousGroup.Course == group.Course)
                    groupNumber++;
            }

            group.RollNumber = $"R{(int)group.Course}_{groupNumber}";
        }

        teachers.Add(teacher);

        if (service != null)
        {
            await service.SaveDataAsync();
        }
    }


    /// <summary>Returns a read-only view of all teachers.</summary>
    public List<Teacher> GetAllTeachers()
    {
        return teachers;
    }


    /// <summary>Returns teachers ordered by increasing age.</summary>
    public List<Teacher> GetTeachersByIncreasingAge()
    {
        var sortedTeachersByIncreasingAge = teachers.OrderBy(s => s.Age).ToList();
        return sortedTeachersByIncreasingAge;
    }


    /// <summary>Returns teachers ordered by decreasing age.</summary>
    public List<Teacher> GetTeachersByDecreasingAge()
    {
        var sortedTeachersByDecreasingAge = teachers.OrderByDescending(s => s.Age).ToList();
        return sortedTeachersByDecreasingAge;
    }


    /// <summary>Returns all teachers with the specified name.</summary>
    public List<Teacher?> GetTeachersByName(string teacherName)
    {
        var result = new List<Teacher?>();
        foreach (Teacher item in teachers)
        {
            if (item.TeacherName == teacherName)
            {
                result.Add(item);
            }
        }
        return result;
    }


    /// <summary>
    /// This method prompts the user for input and trims it to try to read the entered RollNumber. If the input is not a valid, it displays an error message and prompts the user again until a valid integer is entered
    /// </summary>
    /// <param name="rollNumber"></param>
    /// <returns>Teacher by Roll number</returns>
    public List<Teacher?> GetTeachersByRollNumber(string rollNumber)
    {
        return teachers.Where(t => t.Groups.Any(g => g.RollNumber == rollNumber)).Cast<Teacher?>().ToList();
    }


    /// <summary>Returns the teacher with the specified ID.</summary>
    public Teacher? GetTeacherById(int id)
    {
        return teachers.FirstOrDefault(t => t.Id == id);
    }


    /// <summary>Returns all teachers with the specified birth date.</summary>
    public List<Teacher?> GetTeachersByBirthDate(DateOnly birthdateDate)
    {
        var result = new List<Teacher?>();
        foreach (Teacher item in teachers)
        {
            if (item.BirthDate == birthdateDate)
            {
                result.Add(item);
            }
        }
        return result;
    }


    /// <summary>Returns the teacher who teaches course.</summary>
    public Teacher? GetTeacherByCourse(TeachingCourse course)
    {
        return teachers.FirstOrDefault(t => t.Groups.Any(g => g.Course == course));
    }


    /// <summary>Deletes a Teacher by ID and saves the data if a service is available.</summary>
    /// <param name="id">The ID of the teacher to delete.</param>
    /// <returns><see langword="true"/> if a teacher was deleted; otherwise, <see langword="false"/>.</returns>
    public async Task<bool> DeleteTeacherByIdAsync(int id)
    {
        Teacher? teacher = GetTeacherById(id);
        if (teacher == null)
        {
            return false;
        }
        teachers.Remove(teacher);
        if (service != null)
        {
            await service.SaveDataAsync();
        }
        return true;
    }


    /// <summary>
    /// Displays the list of teaching courses and prompts the user to choose one.
    /// Repeats the prompt until a valid number is entered.
    /// </summary>
    /// <returns>The selected teaching course.</returns>
    public TeachingCourse ReadCourse()
    {
        TeachingCourse[] courses = Enum.GetValues<TeachingCourse>();
        for (int i = 0; i < courses.Length; i++)
        {
            Console.WriteLine($"{i + 1}.{courses[i]}");
        }
        Console.WriteLine("Select Course: 1 ICTLiteracy,  2 BasicsOfProgramming,  3 ObjectOrientedProgramming,  4 ComputerArchitectureAndOrganization,  5 DataStructures,  6 Database,  7 DataAnalysisAndStatistics,  8 OperatingSystems,  9 ModelingAndSimulation,  10 Algorithms,  11 SoftwareEngineering,  12 MathematicalProgramming,  13 NetworkTechnologiesAndCommunications,  14 WebProgramming,  15 FunctionalProgramming,  16 OperationsResearch,  17 ProjectPreparation,  18 ArtificialIntelligence,  19 ComputerLawAndEthics,  20 TeamProjects ");
        Console.WriteLine("Select Course: ");
        int choice;
        while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > courses.Length)
        {
            Console.WriteLine($"Wrong Choice, select a number again from 1 to {courses.Length}");
        }
        return courses[choice - 1];
    }
}
