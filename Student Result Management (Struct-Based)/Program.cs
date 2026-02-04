using Student_Result_Management__Struct_Based_.Models;

class Program
{
    static void Main()
    {
        Student[] students =
        {
            new Student(1, "Ali", 75),
            new Student(2, "Sara", 40),
            new Student(3, "Omar", 90),
            new Student(4, "Lina", 55)
        };

        double total = 0;
        int passCount = 0;
        int failCount = 0;

        Console.WriteLine("Students Results:\n");

        foreach (Student s in students)
        {
            Console.WriteLine(s);

            total += s.Grade;

            if (s.Passed)
                passCount++;
            else
                failCount++;
        }

        double average = total / students.Length;

        Console.WriteLine("\n");
        Console.WriteLine("Average Grade: " + average);
        Console.WriteLine("Passed Students: " + passCount);
        Console.WriteLine("Failed Students: " + failCount);
    }
}
