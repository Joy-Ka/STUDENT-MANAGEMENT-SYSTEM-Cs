/*
 * The program code snippet tends to illustrate the implementation of the following Object Oriented Concepts :
 *  Classes & Objects
 *  Abstraction and Encapsulation
 *  Inheritance 
 *  Polymorphism (Achieved via method overloading and overriding)
 *  Constructors and Destructors
 */

//Starting the program
using System;
using System.Security.Cryptography.X509Certificates;

//Namespace declaration
namespace studentManagement
{

    //Declaring a base class containing student details
    public class studentDetails
    {

        // Declaring the necessary variables of the class student details
        protected string first_name;
        protected string surname;
        protected string reg_no;
        protected string email_address;
        protected int year_of_birth;

        //Using the default constructor of the class studentDetails
        public studentDetails()
        {

            first_name = "";
            surname = "";
            reg_no = "";
            email_address = "";
            year_of_birth = 0;

        }

        //A method prompting the user to input the student details
        public void inputDetails()
        {

            Console.WriteLine("Input the student's First Name : ");
            first_name = Console.ReadLine();

            Console.WriteLine("Input the student's Surname : ");
            surname = Console.ReadLine();

            Console.WriteLine("Input the student's Registration Number : ");
            reg_no = Console.ReadLine();

            Console.WriteLine("Input the student's school Email Address:");
            email_address = Console.ReadLine();

            Console.WriteLine("Input the year the student was born : ");
            year_of_birth = int.Parse(Console.ReadLine());

        }

        //A method to calculate the Age of the student
        private int computeAge()
        {

            const int current_year = 2026;

            int Age = current_year - year_of_birth;

            return Age;

        }

      

        // A method to display the student Details
        public void displayDetails()
        {

            Console.WriteLine("Student's First name : " + first_name);
            Console.WriteLine("Student's Surname : " + surname);
            Console.WriteLine("Student's Registration Number : " + reg_no);
            Console.WriteLine("Student's Email Address : " + email_address);
            Console.WriteLine("Student's Age : " + computeAge());

        }

    }//End of the student Details class




    //Contains the main function that would run the methods of the program
    public class driver_class
    {
        public static void Main(string[] args)

        {

            //Creating an object student from the class studentDetails
            studentDetails X = new studentDetails();

            //Calling onto the methods of the class studentDetails
            X.inputDetails();
            X.displayDetails();

        }

    }
}