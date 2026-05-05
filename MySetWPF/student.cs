namespace MySetWPF;

public class Student: IComparable<Student>
{
    public int StudentID { get; set; }
    public string Name { get; set; }
    
    public Gender Gender { get; set; }

    public Student(int studentId,  string name, Gender gender)
    {
        studentId=StudentID;
        Name=name;  
        Gender=gender;
        
    }
    public int CompareTo(Student? other)
    {
        return StudentID.CompareTo(other.StudentID);
    }

    public override string ToString()
    {
        return Name ;
    }
}
