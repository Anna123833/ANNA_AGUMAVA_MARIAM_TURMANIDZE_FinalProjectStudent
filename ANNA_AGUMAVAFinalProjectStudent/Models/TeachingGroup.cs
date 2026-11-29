namespace ANNA_AGUMAVAFinalProjectStudent.Models;

internal enum TeachingCourse
{
    ICTLiteracy = 1,
    BasicsOfProgramming,
    ObjectOrientedProgramming,
    ComputerArchitectureAndOrganization,
    DataStructures,
    Database,
    DataAnalysisAndStatistics,
    OperatingSystems,
    ModelingAndSimulation,
    Algorithms,
    SoftwareEngineering,
    MathematicalProgramming,
    NetworkTechnologiesAndCommunications,
    WebProgramming,
    FunctionalProgramming,
    OperationsResearch,
    ProjectPreparation,
    ArtificialIntelligence,
    ComputerLawAndEthics,
    TeamProjects
}

/// <summary>
/// Represents a group of students that a teacher teaches for a specific course.
/// </summary>
internal class TeachingGroup
{

    /// <summary>
    /// Gets or sets the course taught to this group.
    /// </summary>
    public TeachingCourse Course { get; set; }


    /// <summary>
    /// Gets or sets the roll number of the group, in the format R{course}_{group}.
    /// </summary>
    public string RollNumber { get; set; } = string.Empty;


    /// <summary>
    /// Initializes a new instance of the <see cref="TeachingGroup"/> class with default values.
    /// Required for JSON deserialization.
    /// </summary>
    public TeachingGroup()
    {

    }


    /// <summary>
    /// Initializes a new instance of the <see cref="TeachingGroup"/> class with the specified course and roll number.
    /// </summary>
    /// <param name="course">The course taught to the group.</param>
    /// <param name="rollNumber">The roll number of the group.</param>
    public TeachingGroup(TeachingCourse course, string rollNumber)
    {
        Course = course;
        RollNumber = rollNumber;
    }


    /// <summary>
    /// Returns a string that represents the group, in the format "Course - RollNumber".
    /// </summary>
    /// <returns>A string containing the course and the roll number of the group.</returns>
    public override string ToString()
    {
        return $"{Course} - {RollNumber}";
    }
}
