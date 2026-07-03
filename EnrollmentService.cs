// ==========================================
// ENROLLMENTSERVICE.CS
// Guard clauses, switch expressions, and business logic
// ==========================================

public class EnrollmentService
{
    /// <summary>
    /// Process a student registration for a course
    /// Uses guard clauses to fail fast
    /// </summary>
    public EnrollmentRecord ProcessRegistration(Student? student, Course? course)
    {
        // GUARD CLAUSE 1: Student cannot be null
        if (student is null)
        {
            throw new ArgumentNullException(nameof(student), "Student cannot be null.");
        }
        
        // GUARD CLAUSE 2: Course cannot be null
        if (course is null)
        {
            throw new ArgumentNullException(nameof(course), "Course cannot be null.");
        }
        
        // GUARD CLAUSE 3: Course must have capacity
        if (course.Capacity <= 0)
        {
            throw new InvalidOperationException($"Course {course.Code} has no available capacity.");
        }
        
        // GUARD CLAUSE 4: Course must not be full
        if (course.EnrolledCount >= course.Capacity)
        {
            throw new CapacityReachedException(course.Code);
        }
        
        // SWITCH EXPRESSION: Classify academic standing
        string standing = student.GPA switch
        {
            >= 3.5m => "Honors",
            >= 2.5m => "Good Standing",
            _ => "Academic Warning"
        };
        
        // Print the standing classification
        Console.WriteLine($"  {student.Name} is in {standing}.");
        
        // Return a new enrollment record
        return new EnrollmentRecord(
            student.Id, 
            course.Code, 
            DateTime.UtcNow
        );
    }
}