namespace ANNA_AGUMAVA_MARIAM_TURMANIDZE_FinalProjectStudent.Models;
/// <summary>
/// Defines the roles available to registered users.
/// </summary>
internal enum Roles
{
    /// <summary>A user with guest-level access.</summary>
    Guest,
    /// <summary>A user with administrative access.</summary>
    Admin,
    /// <summary>A user with student-level access.</summary>
    Student,
    /// <summary>A user with teacher-level access.</summary>
    Teacher,
}
/// <summary>
/// Provides a role property for a registered user.
/// </summary>
internal class RegistratedUsersRoles
{
    /// <summary>
    /// The username of the registered user.
    /// </summary>
    private string userName = string.Empty;


    /// <summary>
    /// The hashed password of the registered user.
    /// </summary>
    private string passwordHash = string.Empty;


    /// <summary>
    /// The email address of the registered user.
    /// </summary>
    private string email = string.Empty;


    /// <summary>
    /// The phone number of the registered user.
    /// </summary>
    public string phoneNumber = string.Empty;


    /// <summary>
    /// The ID of the student linked to this user, or 0 if the user is not a student.
    /// </summary>
    public int studentId;


    /// <summary>
    /// The role assigned to the user (Guest, Admin, Student, or Teacher).
    /// </summary>
    private Roles userRoles;


    /// <summary>
    /// Gets or sets the user's name.
    /// </summary>
    public string UserName
    {
        get => userName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("UserName can not be null");
            }
            userName = value.Trim();
        }
    }


    /// <summary>
    /// Gets or sets the user's password hash.
    /// </summary>
    public string PasswordHash
    {
        get => passwordHash;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Passwword hash can not be null");
            }
            passwordHash = value;
        }
    }


    /// <summary>
    /// Gets or sets the user's email address.
    /// </summary>
    public string Email
    {
        get => email;
        set 
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Email cannot be empty.");
            }
            if(!value.Contains('@') && !value.Contains('.'))
            {
                throw new ArgumentException("Email must contain @ and .");
            }
            email = value.Trim();
        }
    }


    /// <summary>
    /// Gets or sets the user's phone number.
    /// </summary>
    public string PhoneNumber
    {
        get => phoneNumber;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.All(char.IsDigit))
            {
                throw new ArgumentException("Invalid phone number! Enter again!");
            }
            if (value.Length != 12)
            {
                throw new ArgumentException("Phone number must be 12 characters long! Enter again!");
            }
            phoneNumber = value;
        }
    }


    /// <summary>
    /// Gets or sets the user's Student ID.
    /// </summary>
    public int StudentId
    {
        get => studentId;
        set => studentId = value;
    }


    /// <summary>Gets or sets the user's role.</summary>
    public Roles UserRoles
    {
        get => userRoles;
        set => userRoles = value;
    }


    /// <summary>Initializes a new instance with the default role.</summary>
    protected RegistratedUsersRoles()
    {
        UserRoles = new Roles();
    }


    /// <summary>
    /// Initializes a new instance of the <see cref="RegistratedUsersRoles"/> class.
    /// </summary>
    /// <param name="userName">The username of the registered user.</param>
    /// <param name="email">The email address of the registered user.</param>
    /// <param name="phoneNumber">The phone number of the registered user.</param>
    /// <param name="roles">The role assigned to the user (Guest, Admin, Student, or Teacher).</param>
    /// <param name="passwordHash">The hashed password of the user.</param>
    public RegistratedUsersRoles(string userName, string email, string phoneNumber, Roles roles, string PasswordHash)
    {
        this.UserName = userName;
        this.PasswordHash = PasswordHash;
        this.Email = email;
        this.PhoneNumber = phoneNumber;
        this.UserRoles = roles;
    }
}
