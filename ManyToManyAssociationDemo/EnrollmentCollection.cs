namespace ManyToManyAssociationDemo;

public class EnrollmentCollection
{
    private const int MaxStudentsPerCourse = 50;
    private const int MaxCreditsPerStudent = 15;

    private List<Enrollment> enrollments = new List<Enrollment>();

    public bool AddEnrollment(Student student, Course course, DateTime enrollmentDate)
    {
        var enrollment = new Enrollment(student, course, enrollmentDate);
        return AddEnrollment(enrollment);
    }

    public bool AddEnrollment(Enrollment enrollment)
    {
        if (!CanAddEnrollment(enrollment))
        {
            return false;
        }

        enrollments.Add(enrollment);
        return true;
    }

    private bool CanAddEnrollment(Enrollment enrollment)
    {
        return IsCourseCapacityAvailable(enrollment.Course) && IsStudentCreditLimitValid(enrollment.Student, enrollment.Course);
    }

    private bool IsCourseCapacityAvailable(Course course)
    {
        return GetStudentCountInCourse(course) < MaxStudentsPerCourse;
    }

    private bool IsStudentCreditLimitValid(Student student, Course course)
    {
        double currentCredits = GetStudentTotalCredits(student);
        return currentCredits + course.Credit <= MaxCreditsPerStudent;
    }

    private int GetStudentCountInCourse(Course course)
    {
        return enrollments.Count(e => e.Course == course);
    }

    private double GetStudentTotalCredits(Student student)
    {
        return enrollments
            .Where(e => e.Student == student)
            .Sum(e => e.Course.Credit);
    }

    public List<Enrollment> GetAllEnrollments()
    {
        return enrollments.ToList();
    }
}