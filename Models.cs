// ==========================================
// MODELS.CS - All domain models for TMS
// ==========================================

// ===== EXERCISE 3: RECORDS (Immutable data) =====

/// <summary>
/// EnrollmentRecord - Immutable by design
/// The logging pipeline cannot corrupt this
/// </summary>
public record EnrollmentRecord(string StudentId, string CourseCode, DateTime EnrolledAt);


// ===== EXERCISE 3 - PART 2: COURSE WITH VALIDATION =====

/// <summary>
/// Course - Mutable entity with validation using C# 14 'field' keyword
/// </summary>
public class Course
{
    public required string Code { get; init; }
    
    public required string Title 
    { 
        get => field; 
        set => field = !string.IsNullOrWhiteSpace(value) 
            ? value 
            : throw new ArgumentException("Title cannot be empty or whitespace.", nameof(value));
    }
    
    // C# 14 Auto-property validation using 'field'
    public int Capacity 
    { 
        get => field; 
        set => field = value > 0 
            ? value 
            : throw new ArgumentOutOfRangeException(nameof(value), "System constraint: Capacity must be greater than zero.");
    }
    
    public int EnrolledCount { get; set; }
}


// ===== EXERCISE 3 - PART 3: STUDENT WITH VALIDATION =====

/// <summary>
/// Student - Validated entity with C# 14 'field' keyword
/// </summary>
public class Student
{
    public required string Id { get; init; }
    
    public required string Name 
    { 
        get => field; 
        set => field = !string.IsNullOrWhiteSpace(value) 
            ? value 
            : throw new ArgumentException("Name cannot be empty or whitespace.", nameof(value));
    }
    
    public int Age 
    { 
        get => field; 
        set => field = value is >= 16 and <= 100 
            ? value 
            : throw new ArgumentOutOfRangeException(nameof(value), "Age must be between 16 and 100.");
    }
    
    public decimal GPA 
    { 
        get => field; 
        set => field = value is >= 0.0m and <= 4.0m 
            ? value 
            : throw new ArgumentOutOfRangeException(nameof(value), "GPA must be between 0.0 and 4.0.");
    }
}


// ===== EXERCISE 3B: INTERFACE CONTRACT =====

/// <summary>
/// IGradable - Contract for anything that can be graded
/// </summary>
public interface IGradable
{
    string Title { get; }
    decimal CalculateGrade();
}

/// <summary>
/// Quiz - Implements IGradable
/// Graded by correct answers out of total questions
/// </summary>
public class Quiz : IGradable
{
    public required string Title { get; init; }
    public required int CorrectAnswers { get; init; }
    public required int TotalQuestions { get; init; }
    
    public decimal CalculateGrade()
    {
        if (TotalQuestions == 0) return 0m;
        return (decimal)CorrectAnswers / TotalQuestions * 100m;
    }
}

/// <summary>
/// LabAssignment - Implements IGradable
/// Graded by weighted formula: 70% functionality, 30% code quality
/// </summary>
public class LabAssignment : IGradable
{
    public required string Title { get; init; }
    public required decimal FunctionalityScore { get; init; }
    public required decimal CodeQualityScore { get; init; }
    
    public decimal CalculateGrade()
    {
        // 70% functionality, 30% code quality
        return (FunctionalityScore * 0.7m) + (CodeQualityScore * 0.3m);
    }
}



// ==========================================
// CUSTOM EXCEPTIONS (Exercise 7)
// ==========================================

/// <summary>
/// TmsDatabaseException - Domain-specific database failure
/// </summary>
public class TmsDatabaseException : Exception
{
    public string Operation { get; }
    
    public TmsDatabaseException(string operation, string message) 
        : base(message)
    {
        Operation = operation;
    }
    
    public TmsDatabaseException(string operation, string message, Exception innerException) 
        : base(message, innerException)
    {
        Operation = operation;
    }
}

/// <summary>
/// CapacityReachedException - Business rule violation
/// </summary>
public class CapacityReachedException : Exception
{
    public string CourseCode { get; }
    
    public CapacityReachedException(string courseCode)
        : base($"Course {courseCode} has reached maximum capacity.")
    {
        CourseCode = courseCode;
    }
}