namespace DemoProject
{
    internal class Group
    {
        private static int _idCounter = 101;
        public string No { get; }
        private Student[] Students;
        public Group()
        {
            
            Students = new Student[0];
            _idCounter++;
            No = "AP" + _idCounter;
        }

        public void AddStudent(Student student)
        {
            Array.Resize(ref Students, Students.Length + 1);
            Students[Students.Length - 1] = student;
        }
        public Student[] GetallStudents()
        {
            return Students;
        }
        public Student[] Sort() { 
            Array.Sort(Students, (s1, s2) => s1.Point.CompareTo(s2.Point));
            return Students;
        }
    }
}
