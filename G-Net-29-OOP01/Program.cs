namespace G_Net_29_OOP01;

class Program
{
    static void Main(string[] args)
    {
        #region P1

              #region P1_Q1_Answer
        
        /**
         * class are reference Type and structs are value type
         * class allocated on the Heap and structs allocated on the Stack
         * classes support inheritance but structs not support
         */
        
        //class 
        EmployeeClass employeeA = new EmployeeClass { Name = "Omar" };
        EmployeeClass employeeB = employeeA; 
        employeeB.Name = "Kareem";
       
        Console.WriteLine($"Employee A: {employeeA.Name}"); // Output: Kareem
        Console.WriteLine($"Employee B: {employeeB.Name}"); // Output: Kareem

        //struct
        EmployeeStruct structA = new EmployeeStruct { Name = "Omar" };
        EmployeeStruct structB = structA; 
        structB.Name = "Kareem";
        Console.WriteLine($"Employee A: {structA.Name}"); //Output: Omar
        Console.WriteLine($"Employee B: {structB.Name}"); //Output: 
        
        #endregion
        
        #region P1_Q2_Answer
        // public: It is accessible from anywhere in your program
        // private: it is only accessible from within the same class
        //Example: 
        EmployeeClass employee = new()
        {
            Name = "Omar"
        };
        Console.WriteLine($"Employee A: {employee.TotalPackage}"); // gives error: Cannot access private field 'TotalPackage' here
        
        #endregion
        
        #region P1_Q3_Answer
  //1-Create the Class Library Project
  //2- Open Visual Studio and select Create a new project.
  //3- In the search bar, type "Class Library".
  //4- Choose the template that matches your target ... Class Library.
  //5- Click Next, name your project then click Create.
  //6- write the logic then build with will generate .dll file
  //7- then it can be used in another projects by add it as refernce then select it 
  
        #endregion
        
        #region P1_Q4_Answer
        //A Class Library is a reusable code
        //(classes, interfaces,...) stored in a .dll used to Code Reusability, 
        // Maintainability, Encapsulation also to make the code clean and modular
        
        #endregion

        #endregion

        #region P2

        #region P2_Q1_Answer
        //in a separate app in same sln....
        #endregion

        #endregion
    }
}

public class EmployeeClass {
    public string Name;
    private string TotalPackage; // just an example
}

public struct EmployeeStruct {
    public string Name;
    public string TotalPackage;
}
        
        
        
