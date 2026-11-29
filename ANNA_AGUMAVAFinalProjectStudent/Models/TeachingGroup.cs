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
internal class TeachingGroup
{
    public TeachingCourse Course { get; set; }

    public string RollNumber { get; set; } = string.Empty;

    public TeachingGroup()
    {
    }

    public TeachingGroup(TeachingCourse course, string rollNumber)
    {
        Course = course;
        RollNumber = rollNumber;
    }

    public override string ToString()
    {
        return $"{Course} - {RollNumber}";
    }
}
