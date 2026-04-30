using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Security.Cryptography;
using Microsoft.VisualBasic;


namespace Polymorphism.Lib;

//public: everything can access it
//interal: only things within the same project can access it, including inheritance
//protected: private but inheritable
//private: default, not inhertiable or visible by anyone except within the class itself
//protected internal: can be inherited, can be seen by classes in the same project, or if it is a child it can be in a different project
//private protected: only inheritance if in the same project, nothing else
//static: a variable that is shared by every single instance of the class, you dont need to create an instance of the object to use the value or change it
//sealed: for a sealed class, no one can inherit from it. For a sealed override method, it overrides the previous method, but it cannot be overrided when inherited again.
//static void main: the program will run the code here first, an object is not needed so you can run the code 
// using {get; set;} is the same int Age{ get{ return _age; } set {_age = value;}} private int _age;

//what is =>
public class Person
{
    internal string FirstName;

    // what is the difference between this and  internal string FirstName {get; set; }
    internal string LastName;
    internal string email;
    internal DateTime dateofbirth;
    internal int yearofbirth;
    internal readonly bool valid;
    internal readonly bool adult;
    internal readonly string CAS;
    internal int remainder;


    public int _age;
    int age // property, if there is no get and set, there is no property
    {
        get
        {
            return _age;
        }
        set
        {
            if (value<0) age = 0; //value is a bit in keyword for the incoming data
            else _age = value;
        }
    }
    readonly bool birthday_today;
    readonly string screenname;
    internal string screen_name;
    public Person(string f, string l, string e, DateTime dob)
    {
        FirstName = f;
        LastName = l;
        email = e;
        dateofbirth = dob;
        yearofbirth = dateofbirth.Year;
        age = 2026 - yearofbirth;
        valid = _age>0;
        adult = _age>=18;
        remainder = yearofbirth%12;
        switch (remainder)
        {
            case 0:
                CAS = "Tiger";
                break;
            case 1:
                CAS = "Rabbit";
                break;
            case 2:
                CAS = "Dragon";
                break;
            case 3:
                CAS = "Snake";
                break;
            case 4:
                CAS = "Horse";
                break;
            case 5:
                CAS = "Goat";
                break;
            case 6:
                CAS = "Monkey";
                break;
            case 7:
                CAS = "Rooster";
                break;
            case 8:
                CAS = "Dog";
                break;
            case 9:
                CAS = "Pig";
                break;
            case 10:
                CAS = "Rate";
                break;
            case 11:
                CAS = "Ox";
                break;                            
        }
        birthday_today = DateTime.Today == dateofbirth;
        screen_name = FirstName+LastName+yearofbirth;
    }
}

public class Student : Person
{
    internal int _uniyear;
    public Student(string f, string l, string e, DateTime dob, int? uniyear=null) : base(f,l,e,dob)
    {
        if (uniyear == null)
        {
            _uniyear = (_age - 18);
        }
        else
        {
            _uniyear = Convert.ToInt32(uniyear);
        }
        screen_name = FirstName + LastName + uniyear;
    }
}

public class Teacher : Person
{
    public Teacher(string f, string l , string e, DateTime dob) : base(f,l,e,dob)
    {
        
    }
}
