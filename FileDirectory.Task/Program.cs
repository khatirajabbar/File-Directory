using Newtonsoft.Json;
using System.IO;
using FileDirectory.Task;

string directoryPath = Path.Combine(Directory.GetCurrentDirectory(), "Files");
string filePath = "../../../Database.json";
if (!Directory.Exists(directoryPath)) Directory.CreateDirectory(directoryPath);
if (!File.Exists(filePath)) File.WriteAllText(filePath, "[]");

Department department = new Department { Id = 1, Name = "IT Department" };

Console.WriteLine("\n1. Add employee\n2. Get employee by id\n3. Remove employee\n0. Quit");


while (true)
{
    Console.Write("Choose an option: ");
    string choice = Console.ReadLine();

    if (choice == "0") break;
    
    string jsonRead = File.ReadAllText(filePath);
    var currentList = JsonConvert.DeserializeObject<List<Employee>>(jsonRead) ?? new List<Employee>();
    department.Employees = currentList;

    switch (choice)
    {
        case "1":
            try
            {
                Console.Write("Id: ");
                int id = int.Parse(Console.ReadLine());
                if (department.GetEmployeeById(id) != null)
                {
                    Console.WriteLine("An employee with this ID already exists. Please choose a different ID.");
                    break;
                }
                Console.Write("Name: ");
                string name = Console.ReadLine();
                Console.Write("Salary: ");
                double salary = double.Parse(Console.ReadLine());

                Employee newEmp = new Employee { Id = id, Name = name, Salary = salary };
                department.AddEmployee(newEmp);
                
                string jsonAdd = JsonConvert.SerializeObject(department.Employees, Formatting.Indented);
                File.WriteAllText(filePath, jsonAdd);
                Console.WriteLine("Employee added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            break;

        case "2":
            Console.Write("ID to search: ");
            if (int.TryParse(Console.ReadLine(), out int searchId))
            {
                Employee foundEmp = department.GetEmployeeById(searchId);
                if (foundEmp != null) foundEmp.ShowInfo();
                else Console.WriteLine("Employee not found within the given ID.");
            }

            break;

        case "3":
            Console.Write("ID to remove: ");
            if (int.TryParse(Console.ReadLine(), out int removeId))
            {
                department.RemoveEmployee(removeId);
                string jsonAfterRemove = JsonConvert.SerializeObject(department.Employees, Formatting.Indented);
                File.WriteAllText(filePath, jsonAfterRemove);
                Console.WriteLine("Operation completed. If the employee existed, it has been removed.");
            }

            break;
    }
}