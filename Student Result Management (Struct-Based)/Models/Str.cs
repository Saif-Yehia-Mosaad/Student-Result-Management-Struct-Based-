using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Result_Management__Struct_Based_.Models
{
    using System;

    public struct Student
    {
        private int id;
        private string name;
        private double grade;
        private bool passed;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public double Grade
        {
            get { return grade; }
            set
            {
                if (value < 0 || value > 100)
                    throw new Exception("Grade must be between 0 and 100");

                grade = value;
                passed = grade >= 50;
            }
        }

        public bool Passed
        {
            get { return passed; }
        }

        public Student(int id, string name, double grade)
        {
            this.id = id;
            this.name = name;
            this.grade = 0;
            this.passed = false;

            Grade = grade;
        }

        public override string ToString()
        {
            int gradeInt = (int)grade;
            string result = passed ? "Pass" : "Fail";

            return "ID: " + id +
                   ", Name: " + name +
                   ", Grade: " + gradeInt +
                   ", Result: " + result;
        }
    }

}
