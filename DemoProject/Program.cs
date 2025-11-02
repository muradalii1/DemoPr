namespace DemoProject
{
    using System;
    public class Program
    {
        public static void Main(string[] args)
        {
            Student student1 = new Student("John", "Doe", 20, 85.5);
            Student student2 = new Student("Jane", "Smith", 22, 92.0);
            Student student3 = new Student("Alice", "Johnson", 19,0);
            Student student4 = new Student("Bob", "Brown", 21, 88.5);
            Group group = new Group();
            group.AddStudent(student1);
            group.AddStudent(student2);
            group.AddStudent(student3);
            group.AddStudent(student4);
            Console.WriteLine($"Group No: {group.No}");
            foreach (var student in group.GetallStudents())
            {
                student.ShowInfo();
            }
           Group group2 = new Group();
           group2.AddStudent(student1);
           group2.AddStudent(student2);
            group.Sort();
            
        }
    }
}




