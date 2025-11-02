

namespace DemoProject
{
    internal class Student
    {
        public int Id { get; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }
        public double Point { get; set; }
        private int _idcounter = 0;
        public void ShowInfo()
        {
            Console.WriteLine($"Name: {Name}, Surname: {Surname}, Age: {Age}, Points: {Point}, Id: {Id}");
        }
        public Student(string name ,string surname,int age , double point )
        {
            if(string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentNullException("Name cannot be null or empty");
            }
            if (point < 0) { 
                throw new ArgumentOutOfRangeException("Point cannot be negative");
            }
            Name = name;
            Surname = surname;
            Age = age;
            Point = point;
            _idcounter++;
            Id =_idcounter ;
        }
        public static bool operator >(Student student1, Student student2)
        {
            return student1.Point > student2.Point;
        }
        
        public static bool operator <(Student student1, Student student2)      
        {

            return student1.Point < student2.Point;
        }
           
    }
}
