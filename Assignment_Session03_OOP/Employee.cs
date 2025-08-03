using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session03_OOP
{
    internal class Employee
    {
        #region Attributes
        private int id;
        private string name;
        private SecurityLevel SecurityLevel;
        private decimal salary;
        private HireDate hireDate;
        private Gender gender;
        #endregion

        #region Properties

        public int Id
        {
            get { return id; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "ID must be a positive integer.");
                id = value;
            }
        }
        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name cannot be null or empty.", nameof(value));
                name = value;
            }
        }
        public SecurityLevel Security 
        {
            get { return SecurityLevel; }
            set { SecurityLevel = value; } 
        }
        public decimal Salary
        {
            get { return salary; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Salary must be a non-negative value.");
                salary = value;
            }
        }
        public HireDate? HireDate
        {
            get { return hireDate; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(value), "Hire date cannot be null.");
                hireDate = value;
            }
        }
        public Gender Gender 
        {
            get { return gender; }
            set { gender = value; } 
        }

        #endregion


        #region Constructors
        public Employee(int id, string name, SecurityLevel securityLevel, decimal salary, HireDate hireDate, Gender gender) { 
            this.Id = id;
            this.Name = name;
            this.Security = securityLevel;
            this.Salary = salary;
            this.HireDate = hireDate;
            this.Gender = gender;
        }

        #endregion

        #region Methods
        public override string ToString()
        {
            return string.Format("ID: {0}, Name: {1}, Gender: {2}, Security: {3}, Salary: {4:C}, Hire Date: {5}",
                                 id, name, gender, SecurityLevel, salary, hireDate);
        }
        #endregion
    }
}
