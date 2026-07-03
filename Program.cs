// ==========================================
// PROGRAM.CS - Entry point for TMS Core
// All exercises combined and organized
// ==========================================

Console.WriteLine("=== TMS CORE ENGINE ===\n");

// ==========================================
// EXERCISE 1: NULL SAFETY
// ==========================================

Console.WriteLine("=== EXERCISE 1: Null Safety ===\n");

// Step 1: See what the compiler catches
// Uncomment to see compiler warnings
// string region = null; // Compiler warning CS8600
// Console.WriteLine(region.ToUpper()); // Compiler warning CS8602

// Step 2: Fix it three ways
string? region = null;

// Null-conditional operator '?.' - skip the call if null
string? upperRegion = region?.ToUpper();
Console.WriteLine($"Region (conditional): {upperRegion}");

// Null-coalescing operator '??' - provide a fallback value
string displayRegion = region ?? "Unassigned";
Console.WriteLine($"Region (coalesced): {displayRegion}");

// Null-coalescing assignment '??=' - assign only if currently null
region ??= "Addis Ababa";
Console.WriteLine($"Region (assigned): {region}\n");

// Step 3: Declare your first TMS variables
string studentName = "Abeba";
string studentId = "STU-001";
int enrollmentCount = 3;
decimal grantAmount = 1999.99m;
DateTime enrolledAt = DateTime.UtcNow;
string? campusRegion = null;

Console.WriteLine($"Student: {studentName} ({studentId})");
Console.WriteLine($"Courses: {enrollmentCount}");
Console.WriteLine($"Grant: {grantAmount:F2}");
Console.WriteLine($"Enrolled: {enrolledAt:yyyy-MM-dd}");
Console.WriteLine($"Campus: {campusRegion ?? "Not assigned"}\n");


// ==========================================
// EXERCISE 2: THE MINISTRY AUDIT FAILURE
// (decimal vs double)
// ==========================================

Console.WriteLine("=== EXERCISE 2: decimal vs double ===\n");

// Legacy implementation - THE BUG
double grantPerStudent = 1999.99;
double totalAllocation = grantPerStudent * 100_000;
Console.WriteLine($"Total allocated (double): {totalAllocation}");
Console.WriteLine($"Total allocated (full precision): {totalAllocation:R}");

Console.WriteLine(); // Empty line for spacing

// FIXED - using decimal
decimal grantPerStudentFixed = 1999.99m;
decimal totalAllocationFixed = grantPerStudentFixed * 100_000m;
Console.WriteLine($"Total allocated (decimal): {totalAllocationFixed}");
Console.WriteLine($"Total allocated (formatted): {totalAllocationFixed:F2}\n");


// ==========================================
// EXERCISE 3: PIPELINE DATA CORRUPTION
// (Records & Encapsulation)
// ==========================================

Console.WriteLine("=== EXERCISE 3: Records & Encapsulation ===\n");

// Part 1: Test EnrollmentRecord
Console.WriteLine("--- Part 1: EnrollmentRecord ---");
var enrollment = new EnrollmentRecord("STU-001", "CS-401", DateTime.UtcNow);
Console.WriteLine($"Original: {enrollment}");

// Try to mutate - UNCOMMENT TO SEE COMPILER ERROR
// enrollment.CourseCode = "HACKED"; // ERROR: init-only property

// Non-destructive copy
var corrected = enrollment with { CourseCode = "CS-402" };
Console.WriteLine($"Corrected: {corrected}");

// Value equality
var duplicate = new EnrollmentRecord("STU-001", "CS-401", enrollment.EnrolledAt);
Console.WriteLine($"Same data? {enrollment == duplicate}\n");

// Part 2: Test Course with validation
Console.WriteLine("--- Part 2: Course with Validation ---");
try
{
    var course = new Course 
    { 
        Code = "CS-401", 
        Title = "Advanced C#", 
        Capacity = 30 
    };
    Console.WriteLine($"Course: {course.Title} (Capacity: {course.Capacity})");
    
    // This should throw an exception
    course.Capacity = -5;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

// Test invalid title
try
{
    var invalidCourse = new Course 
    { 
        Code = "CS-402", 
        Title = "",  // Empty title - should throw
        Capacity = 20 
    };
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Caught: {ex.Message}\n");
}

// Part 3: Test Student with validation
Console.WriteLine("--- Part 3: Student with Validation ---");
var student = new Student 
{ 
    Id = "S1", 
    Name = "Abeba", 
    Age = 20, 
    GPA = 3.8m 
};
Console.WriteLine($"Student: {student.Name}, GPA: {student.GPA}");

// Uncomment to test invalid data - each should throw
// new Student { Id = "S2", Name = "", Age = 20, GPA = 3.0m }; // Empty name
// new Student { Id = "S3", Name = "Test", Age = 12, GPA = 3.0m }; // Age too low
// new Student { Id = "S4", Name = "Test", Age = 20, GPA = 5.0m }; // GPA too high

Console.WriteLine();


// ==========================================
// EXERCISE 3B: INTERFACE CONTRACT WIRING
// ==========================================

Console.WriteLine("=== EXERCISE 3B: Interface Contract ===\n");

// Polymorphic report - one method works for ALL types implementing IGradable
void PrintGradeReport(IEnumerable<IGradable> assessments)
{
    Console.WriteLine("--- Grade Report ---");
    foreach (var item in assessments)
    {
        Console.WriteLine($"{item.Title}: {item.CalculateGrade():F2}%");
    }
}

// One array holds two completely different types
IGradable[] cohortAssessments = 
{
    new Quiz 
    { 
        Title = "C# Basics", 
        CorrectAnswers = 18, 
        TotalQuestions = 20 
    },
    new LabAssignment 
    { 
        Title = "Registration API", 
        FunctionalityScore = 90m, 
        CodeQualityScore = 85m 
    }
};

PrintGradeReport(cohortAssessments);
Console.WriteLine();


// ==========================================
// SESSION 1 CHECKPOINT
// ==========================================

Console.WriteLine("=== SESSION 1 CHECKPOINT ===\n");
Console.WriteLine("✅ decimal output is exact (no .00000003 drift)");
Console.WriteLine("✅ course.Capacity = -5 throws ArgumentOutOfRangeException");
Console.WriteLine("✅ enrollment.CourseCode is init-only (compiler error if changed)");
Console.WriteLine("✅ PrintGradeReport processes both Quiz and LabAssignment\n");

Console.WriteLine("=== SESSION 1 COMPLETE ===");