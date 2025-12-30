using System;

namespace AcademicStaffSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Lecturer lecturer1 = new Lecturer("Lina", "CS", 1000);
            Lecturer lecturer2= new Lecturer("Omar", "SE", 1200);

            Administrator administrator1 = new Administrator("Ahmad", "IT", 900);
            Administrator administrator2 = new Administrator("Sara", "HR", 950);

            Staff.PrintStaff(lecturer1);
            Staff.PrintStaff(lecturer2);
            Staff.PrintStaff(administrator1);
            Staff.PrintStaff(administrator2);
        }
    }

    class Staff
    {
        protected string Name;
        protected string Department;
        protected int BaseSalary;

        public Staff(string name, string department, int baseSalary)
        {
            this.Name = name;
            this.Department = department;
            this.BaseSalary = baseSalary;
        }

        public virtual int CalculateSalary()
        {
            return BaseSalary;
        }

        public static void PrintStaff(Staff s)
        {
            Console.WriteLine($"{s.Name} ({s.Department}) => Total Salary: {s.CalculateSalary()}");
        }
    }

    class Lecturer: Staff
    {
        public Lecturer(string name, string department, int baseSalary)
            : base(name, department, baseSalary)
        {
            
        }
        public override int CalculateSalary()
        {
            int amountAfterThePercentage = (BaseSalary * 20) / 100;
            return base.CalculateSalary() + amountAfterThePercentage;
        }
    }

    class Administrator : Staff
    {
        public Administrator(string name, string department, int baseSalary)
            : base(name, department, baseSalary)
        {

        }
        public override int CalculateSalary()
        {
            return base.CalculateSalary() + 300;
        }
    }
}

