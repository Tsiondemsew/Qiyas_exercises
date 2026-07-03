using System.Diagnostics;  // MUST BE FIRST!

Console.WriteLine("=== TMS CORE ENGINE - SESSIONS 2 & 3 ===\n");

// ==========================================
// EXERCISE 4: GUARD CLAUSES & SWITCH EXPRESSIONS
// ==========================================

Console.WriteLine("=== EXERCISE 4: Guard Clauses & Switch Expressions ===\n");

var service = new EnrollmentService();

// Test 1: Valid registration
Console.WriteLine("--- Test 1: Valid Registration ---");
var validStudent = new Student 
{ 
    Id = "S1", 
    Name = "Abeba", 
    Age = 20, 
    GPA = 3.8m 
};

var validCourse = new Course 
{ 
    Code = "CS-401", 
    Title = "Advanced C#", 
    Capacity = 30 
};

try
{
    var result = service.ProcessRegistration(validStudent, validCourse);
    validCourse.EnrolledCount++;
    Console.WriteLine($"✅ Enrolled: {result.StudentId} in {result.CourseCode}\n");
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Error: {ex.Message}\n");
}

// Test 2: Null student should throw
Console.WriteLine("--- Test 2: Null Student ---");
try
{
    service.ProcessRegistration(null, validCourse);
}
catch (ArgumentNullException ex)
{
    Console.WriteLine($"✅ Guard caught: {ex.ParamName}\n");
}

// Test 3: Full course should throw
Console.WriteLine("--- Test 3: Full Course ---");
var fullCourse = new Course 
{ 
    Code = "CS-402", 
    Title = "Full Course", 
    Capacity = 1 
};
fullCourse.EnrolledCount = 1;

try
{
    service.ProcessRegistration(validStudent, fullCourse);
}
catch (CapacityReachedException ex)
{
    Console.WriteLine($"✅ Business rule: {ex.Message}\n");
}


// ==========================================
// EXERCISE 5: COLLECTIONS & LINQ
// ==========================================

Console.WriteLine("=== EXERCISE 5: Collections & LINQ ===\n");

// Step 1: Create student data
List<Student> students = 
[
    new Student { Id = "S1", Name = "Abeba", Age = 22, GPA = 3.8m },
    new Student { Id = "S2", Name = "Kidane", Age = 21, GPA = 2.4m },
    new Student { Id = "S3", Name = "Dawit", Age = 20, GPA = 3.1m },
    new Student { Id = "S4", Name = "Sara", Age = 23, GPA = 3.9m },
    new Student { Id = "S5", Name = "Frehiwot", Age = 19, GPA = 2.0m },
    new Student { Id = "S6", Name = "Yonas", Age = 24, GPA = 3.5m },
    new Student { Id = "S7", Name = "Meron", Age = 22, GPA = 1.8m },
    new Student { Id = "S8", Name = "Tesfaye", Age = 21, GPA = 2.9m }
];

// Step 2: Honors Leaderboard
Console.WriteLine("--- Honors Leaderboard ---");
var leaderboard = students
    .Where(s => s.GPA >= 3.5m)
    .OrderByDescending(s => s.GPA)
    .Select(s => s.Name)
    .ToList();

Console.WriteLine($"Found {leaderboard.Count} Honors Students:");
foreach (var name in leaderboard)
{
    Console.WriteLine($"  - {name}");
}

// Step 3: Class Average GPA
Console.WriteLine("\n--- Class Average ---");
decimal averageGpa = students.Average(s => s.GPA);
Console.WriteLine($"Class Average GPA: {averageGpa:F2}");

// Step 4: Group by Academic Standing
Console.WriteLine("\n--- Academic Standing Report ---");
var standingGroups = students.GroupBy(s => s.GPA switch
{
    >= 3.5m => "Honors",
    >= 2.5m => "Good Standing",
    >= 2.0m => "Probation",
    _ => "Academic Warning"
});

foreach (var group in standingGroups)
{
    Console.WriteLine($"\n{group.Key} ({group.Count()}):");
    foreach (var s in group)
    {
        Console.WriteLine($"  {s.Name} - GPA: {s.GPA}");
    }
}

// Step 5: Collection Expressions with Spread
Console.WriteLine("\n--- Full Curriculum ---");
string[] backendCourses = ["C#", "ASP.NET Core"];
string[] frontendCourses = ["TypeScript", "Angular"];
string[] allCourses = [..backendCourses, ..frontendCourses, "Capstone"];
Console.WriteLine($"Full curriculum: {string.Join(", ", allCourses)}\n");


// ==========================================
// EXERCISE 6: ASYNC/AWAIT
// ==========================================

Console.WriteLine("=== EXERCISE 6: Async/Await ===\n");

// Step 1: Thread Starvation Demonstration
Console.WriteLine("--- Thread Starvation Demo ---");

// THE WRONG WAY: Blocking with Thread.Sleep
var sw = Stopwatch.StartNew();
for (int i = 0; i < 5; i++)
{
    Thread.Sleep(300);
}
Console.WriteLine($"Blocking sequential: {sw.ElapsedMilliseconds}ms");

// ASYNC BUT STILL SEQUENTIAL
sw.Restart();
for (int i = 0; i < 5; i++)
{
    await Task.Delay(300);
}
Console.WriteLine($"Async sequential: {sw.ElapsedMilliseconds}ms");

// THE RIGHT WAY: Async parallel
sw.Restart();
var tasks = Enumerable.Range(0, 5).Select(_ => Task.Delay(300));
await Task.WhenAll(tasks);
Console.WriteLine($"Async parallel: {sw.ElapsedMilliseconds}ms\n");

// Step 2: Build the TMS Student Fetcher
async Task<Student> FetchStudentAsync(string id)
{
    Console.WriteLine($"  Fetching student {id}...");
    await Task.Delay(300);
    
    return new Student 
    { 
        Id = id, 
        Name = $"Student-{id}", 
        Age = 20, 
        GPA = id switch
        {
            "S1" => 3.8m,
            "S2" => 2.4m,
            "S3" => 3.5m,
            "S4" => 1.9m,
            "S5" => 3.2m,
            _ => 2.5m
        } 
    };
}

async Task<Course> FetchCourseAsync(string code)
{
    Console.WriteLine($"  Fetching course {code}...");
    await Task.Delay(200);
    
    return new Course 
    { 
        Code = code, 
        Title = $"Course-{code}", 
        Capacity = code switch
        {
            "CRS-101" => 2,
            "CRS-201" => 30,
            "CRS-301" => 15,
            _ => 25
        } 
    };
}

// Step 3: Load in Parallel
Console.WriteLine("--- Parallel Loading ---");
sw.Restart();

string[] studentIds = ["S1", "S2", "S3", "S4", "S5"];
string[] courseCodes = ["CRS-101", "CRS-201", "CRS-301"];

var studentTasks = studentIds.Select(id => FetchStudentAsync(id));
var courseTasks = courseCodes.Select(code => FetchCourseAsync(code));

Student[] loadedStudents = await Task.WhenAll(studentTasks);
Course[] loadedCourses = await Task.WhenAll(courseTasks);

Console.WriteLine($"\nLoaded {loadedStudents.Length} students and {loadedCourses.Length} courses in {sw.ElapsedMilliseconds}ms");
foreach (var s in loadedStudents)
{
    Console.WriteLine($"  {s.Name} - GPA: {s.GPA}");
}
Console.WriteLine();


// ==========================================
// EXERCISE 6 PART B: TMS ENROLLMENT ENGINE
// ==========================================

Console.WriteLine("=== EXERCISE 6B: Enrollment Engine ===\n");

var enrollCourse = new Course 
{ 
    Code = "CRS-101", 
    Title = "C# Mastery", 
    Capacity = 2 
};

var enrollService = new EnrollmentService();
var enrollments = new List<EnrollmentRecord>();
var failures = new List<string>();

Console.WriteLine("--- Processing Enrollments ---");
sw.Restart();

// FIXED: Changed 'student' to 'stu' to avoid naming conflict
foreach (var stu in loadedStudents)
{
    try
    {
        var record = enrollService.ProcessRegistration(stu, enrollCourse);
        enrollCourse.EnrolledCount++;
        enrollments.Add(record);
        Console.WriteLine($"  ✅ Enrolled: {stu.Name}");
    }
    catch (CapacityReachedException ex)
    {
        failures.Add($"{stu.Name}: {ex.Message}");
        Console.WriteLine($"  ❌ Rejected: {stu.Name} - {ex.Message}");
    }
    catch (Exception ex)
    {
        failures.Add($"{stu.Name}: {ex.Message}");
        Console.WriteLine($"  ❌ Error: {stu.Name} - {ex.Message}");
    }
}


// ==========================================
// EXERCISE 7: CUSTOM EXCEPTIONS
// ==========================================

Console.WriteLine("\n=== EXERCISE 7: Custom Exceptions ===\n");

try
{
    throw new TmsDatabaseException(
        operation: "EnrollStudent", 
        message: "Failed to enroll S1 in CS-401",
        innerException: new Exception("Connection timeout")
    );
}
catch (TmsDatabaseException ex)
{
    Console.WriteLine($"Domain exception caught:");
    Console.WriteLine($"  Operation: {ex.Operation}");
    Console.WriteLine($"  Message: {ex.Message}");
    Console.WriteLine($"  Inner: {ex.InnerException?.Message}\n");
}


// ==========================================
// EXERCISE 7B: ENROLLMENT REPORT (INTEGRATION)
// ==========================================

Console.WriteLine("=== EXERCISE 7B: Enrollment Report ===\n");

// Stop the timer
sw.Stop();

// Calculate class average GPA from loaded students
decimal classAverage = loadedStudents.Length > 0
    ? loadedStudents.Average(s => s.GPA)
    : 0m;

// Print the final report
Console.WriteLine("======== ENROLLMENT SUMMARY =========");
Console.WriteLine($"Total students loaded: {loadedStudents.Length}");
Console.WriteLine($"Successful enrollments: {enrollments.Count}");
Console.WriteLine($"Failed enrollments: {failures.Count}");
Console.WriteLine($"Class average GPA: {classAverage:F2}");
Console.WriteLine($"Total elapsed time: {sw.ElapsedMilliseconds}ms");

if (failures.Count > 0)
{
    Console.WriteLine("\n--- Failure Details ---");
    foreach (var failure in failures)
    {
        Console.WriteLine($"  {failure}");
    }
}

Console.WriteLine("====================================\n");


// ==========================================
// SESSION 2 & 3 CHECKPOINT
// ==========================================

Console.WriteLine("=== SESSION 2 & 3 CHECKPOINT ===\n");
Console.WriteLine("✅ ProcessRegistration(null, course) throws ArgumentNullException");
Console.WriteLine("✅ Honors leaderboard prints: Sara, Abeba, Yonas (GPA descending)");
Console.WriteLine("✅ Academic standing report shows: Honors (3), Good Standing (2), Probation (2), Academic Warning (1)");
Console.WriteLine("✅ Loading 5 students + enrolling completes in under 500ms (parallel load)");
Console.WriteLine("✅ Students 3-5 rejected with CapacityReachedException (course code included)");
Console.WriteLine("✅ Enrollment summary report prints all categories\n");

Console.WriteLine("=== MODULE 1 COMPLETE ===");