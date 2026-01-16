//using System;
//using System.Collections.Generic;


//class Program
//{
//    static void Main()
//    {
//        EmployeeManager manager = new EmployeeManager();

//        manager.AddEmployee("michael.brown", "passM123");
//        manager.AddEmployee("emily.jones ", "secureE456!");
//        manager.AddEmployee("david.smith", "david7890 ");

//        Console.WriteLine("Password for michael.brown  : " + manager.GetPassword("michael.brown  "));

//        manager.UpdateEmployee("michael.brown ", "michael.b.new ", "newPassM789 ");
//        Console.WriteLine("Updated password for michael.b.new: " + manager.GetPassword("michael.b.new "));

//        manager.RemoveEmployee("david.smith");
//        Console.WriteLine("All employees:");
//        manager.PrintAll();
//    }
//}
//public class EmployeeManager
//{
//    private Dictionary<string, string> employees = new Dictionary<string, string>();

//    public void AddEmployee(string login, string password)
//    {
//        if (employees.ContainsKey(login))
//        {
//            Console.WriteLine($"Employee with login '{login}' already exists.");
//        }
//        else
//        {
//            employees[login] = password;
//            Console.WriteLine($"Employee '{login}' added.");
//        }
//    }
//    public void RemoveEmployee(string login)
//    {
//        if (employees.Remove(login))
//        {
//            Console.WriteLine($"Employee '{login}' removed");
//        }
//        else
//        {
//            Console.WriteLine($"Employee '{login}' not found");
//        }
//    }
//    public void UpdateEmployee(string oldLogin, string newLogin, string newPassword)
//    {
//        if (employees.ContainsKey(oldLogin))
//        {
//            employees.Remove(oldLogin);
//            employees[newLogin] = newPassword;
//            Console.WriteLine($"Employee '{oldLogin}' updated to '{newLogin}'");
//        }
//        else
//        {
//            Console.WriteLine($"Employee '{oldLogin}' not found");
//        }
//    }
//    public string GetPassword(string login)
//    {
//        if (employees.TryGetValue(login, out string password))
//        {
//            return password;
//        }
//        else
//        {
//            return "Login not found.";
//        }
//    }
//    public void PrintAll()
//    {
//        foreach (var kvp in employees)
//        {
//            Console.WriteLine($"Login: {kvp.Key}, Password : {kvp.Value}");
//        }
//    }
//}
