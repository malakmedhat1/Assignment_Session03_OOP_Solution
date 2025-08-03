using System.ComponentModel;
using System.Security.Claims;
using System.Security.Cryptography;
using static System.Runtime.InteropServices.JavaScript.JSType;
using library_management_system;

namespace Assignment_Session03_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1. Design and implement a Class for the employees in a company:
            //1. Employee is identified by an ID, Name, security level, salary, hire date and Gender.
            //2. We need to restrict the Gender field to be only M or F[Male or Female]
            //3. Assign the following security privileges to the employee(guest, Developer, secretary and DBA) in a form of Enum.
            //4. We want to provide the Employee Class to represent Employee data in a string Form(override ToString()), display employee salary in a currency format. [Use String.Format() Function].

            #endregion

            #region 2. Develop a Class to represent the Hiring Date Data:
            //Consisting of fields to hold the day, month and Years.

            #endregion

            #region 3. Create an array of Employees with size three a DBA, Guest and the third one is security officer who have full permissions. (Employee [] EmpArr;)
            //1. Implement All the Necessary Member Functions on the Class (Getters, Setters)
            //2. Define all the Necessary Constructors for the Class
            //3. Allow NO RUNTIME errors if the user inputs any data
            //4. Write down all the necessary Properties(Instead of setters and getters)

            Employee[] empArr = new Employee[3];    

            empArr[0] = new Employee(1, "Alice", SecurityLevel.DBA, 80000, new HireDate(15, 6, 2025),Gender.F);
            empArr[1] = new Employee(2, "Bob", SecurityLevel.Guest, 50000, new HireDate(20, 1, 2019),Gender.M);
            empArr[2] = new Employee(3, "Charlie", SecurityLevel.SecurityOfficer, 90000, new HireDate(5, 3, 2010),Gender.M);

            Console.WriteLine("Original Employees in the Company:");
            foreach (var emp in empArr)
            {
                Console.WriteLine(emp.ToString());
            }
            #endregion

            #region 4. Sort the employees based on their hire date then Print the sorted array.
            //While sorting (how many times Boxing and Unboxing process has occurred)

            Array.Sort(empArr, (x, y) => x.HireDate.ToDateTime().CompareTo(y.HireDate.ToDateTime()));
            Console.WriteLine("\nSorted Employees by Hire Date:");
            foreach (var emp in empArr)
            {
                Console.WriteLine(emp.ToString());
            }
            // Boxing and Unboxing occurs when we use value types in a context that requires reference types.
            // In this case, since I am using an array of Employee objects, there is no boxing or unboxing involved.
            // However, if I use a value type (like int) in a context that requires an object, boxing would occur.

            #endregion

            #region 5. Design a program for a library management system where:
            //1. Book is a base class with properties like Title, Author, and ISBN. 
            //2. EBook and PrintedBook are derived classes with additional properties like FileSize for EBook and PageCount for PrintedBook.
            //3. Demonstrate how inheritance simplifies the design.

            Book book = new Book("C# Programming", "John Doe", "1234567890");
            Ebook ebook = new Ebook("Learning C#", "Jane Smith", "0987654321", 5.5f);
            PrintedBook printedBook = new PrintedBook("C# in Depth", "Michael Brown", "1122334455", 350);

            Console.WriteLine("\nLibrary Management System:");
            Console.WriteLine(book.ToString());
            Console.WriteLine(ebook.ToString());
            Console.WriteLine(printedBook.ToString());
            // Inheritance allows us to create a base class (Book) and extend it with derived classes (Ebook and PrintedBook),
            // which simplifies the design by allowing us to reuse code and add specific properties or methods as needed.


            #endregion
        }
    }
}
