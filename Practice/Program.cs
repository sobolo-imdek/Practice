using System;

Console.WriteLine("Hello, World!");
double pi = 3.142;
Console.Write("Enter the radius of the circle: ");
double radius =double.Parse(Console.ReadLine());
double area = pi * radius * radius;
Console.WriteLine("The area of the circle with radius " +radius + " is:" + area);

int n;
Console.Write("Enter a number");
 n = int.Parse(Console.ReadLine());
if(n % 2 == 0) { 
    Console.WriteLine("The number is even");
}
else {
    Console.WriteLine("The number is odd");
}

int number;
Console.Write("Enter student's score: ");
number = int.Parse(Console.ReadLine());
string grade;
if(number<60) {
   grade="F";
}
else if(number>=60 && number<70) {
   grade="D" ;
}
else if(number>=70 && number<80) {
    grade = "C";
}
else if(number>=80 && number<90) {
    grade = "B";
}
else if(number>=90 && number<=100) {
    grade="A";
}
else if(number>100 || number<0) {
    grade="Invalid input";
}
else {
 grade ="Invalid input";
};

string remarks;
switch (grade)
{
    case "A":
        remarks = "Excellent";
        break;

    case "B":
        remarks = "Good";
        break;

    case "C":
        remarks = "Fair";
        break;

    case "D":
        remarks = "Pass";
        break;

    case "F":
        remarks = "Fail";
        break;

    default:
        remarks = "Invalid input";
        break;
}

Console.WriteLine($"Grade: {grade} {remarks}");

//OOP

public class Car
{
    private string brand;
    private double speed;

    public Car(string brand, double speed)
    { 

        this.brand =brand != null ? brand : "Unknown";
        this.speed = speed >= 0 || speed > 200? speed : 0;
    }
    public string Drive()
    {
        return($"The {brand} is driving at {speed} km/h.");
    }
   
    public static void Main(string[] args)
    {
        Car myCar1 = new Car("Toyota", 120);
       
       Console.WriteLine(myCar1.Drive());

        Car myCar2 = new Car("Honda", 100);
       
       Console.WriteLine(myCar2.Drive());
    }
    
}