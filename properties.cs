// using System;
// class Employee
// {
//     private int e = 543;
    
//      public int Emp_Id()
//      {
//         return e;
//      }
//      public static void Main(string[] args)
//      {
//         Employee e = new Employee();
//          int Emp = e.Emp_Id();
//         Console.WriteLine("Emp_ID:" + Emp);
//      }
// }

// using System;
// class Employee{
//    private int emp_id, emp_age;
//    private string emp_name, emp_address;
//    public int Emp_Id{
//       set { emp_id = value; }
//       get { return emp_id; }
//    }
//    public int Emp_Age{
//       set { emp_age = value; }
//       get { return emp_age; }
//    }
//    public string Emp_Name{
//       set { emp_name = value; }
//       get { return emp_name; }
//    }
//    public string Emp_Address{
//       set { emp_address = value; }
//       get { return emp_address; }
//    }
//    public static void Main(string[] args)
//    {
//       Employee e = new Employee();
//       Console.WriteLine("Employee details:");
//       e.emp_id = 101;
//       e.emp_age = 25;
//       e.emp_name = "Saksoft";
//       e.emp_address = "Banglore";
//       Console.WriteLine("Employee_ID:" + e.emp_id);
//       Console.WriteLine("Employee_Age:" + e.emp_age);
//       Console.WriteLine("Employee_Name:" + e.emp_name);
//       Console.WriteLine("Employee_Address:" + e.emp_address);
//    }
// }