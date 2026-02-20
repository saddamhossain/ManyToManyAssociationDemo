namespace ManyToManyAssociationDemo;

public class Student
{
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string RegNo { get; private set; }

    public Student(string name, string email, string regNo)
    {
        Name = name;
        Email = email;
        RegNo = regNo;
    }
}