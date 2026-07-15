// Write a program to display a student's grades in 3 subjects using a class. 

// Create Student as an object

Student student = new Student();

// Assign student information

student.Id = 784;
student.Name = "James";
student.Physics = 70;
student.Chemistry = 80;
student.ComputerApplication = 90;

// Calculate total

student.Total = student.Physics + student.Chemistry + student.ComputerApplication;

// Calculate percentage

student.Percentage = student.Total / 3.0;

// Calculate percentile

student.Percentile = student.Total / 3.0;

// Display results

Console.WriteLine($"Student Id : {student.Id}");
Console.WriteLine($"Name of Student : {student.Name}");
Console.WriteLine($"Marks in Physics : {student.Physics}");
Console.WriteLine($"Marks in Chemistry : {student.Chemistry}");
Console.WriteLine($"Marks in Computer Application : {student.ComputerApplication}");
Console.WriteLine($"Total Grade = {student.Total}");
Console.WriteLine($"Percentage = {student.Percentage}");
Console.WriteLine($"Percentile = {student.Percentile}");

// Create the student class
class Student
{
    public int Id;
    public string Name = "";

    public int Physics;
    public int Chemistry;
    public int ComputerApplication;

    public int Total;
    public double Percentage;
    public double Percentile;
}