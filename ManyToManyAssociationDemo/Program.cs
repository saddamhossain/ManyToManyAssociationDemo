using ManyToManyAssociationDemo;

Student student1 = new("Saddam", "saddam@gmail.com", "Reg-001");
Student student2 = new("John", "john@gmail.com", "Reg-002");

Course course1 = new("C#", "C#-101", 3.0);
Course course2 = new("Java", "JAVA-101", 4.0);

EnrollmentCollection enrollmentCollection = new();

bool result1 = enrollmentCollection.AddEnrollment(student1, course1, new DateTime(2026, 02, 20));
Console.WriteLine($"Enrollment 1: {(result1 ? "Success" : "Failed")}");

Enrollment enrollment = new(student2, course2, new DateTime(2026, 02, 21));
bool result2 = enrollmentCollection.AddEnrollment(enrollment);
Console.WriteLine($"Enrollment 2: {(result2 ? "Success" : "Failed")}");

Console.WriteLine("\nAll Enrollments:");
foreach (Enrollment enroll in enrollmentCollection.GetAllEnrollments())
{
    Console.WriteLine($"{enroll.Student.Name} is enrolled in {enroll.Course.Title} on {enroll.EnrollmentDate.ToShortDateString()}");
}