using System;


public interface IName
{
    string GetName();
}

public class Person:IName
{
  public string GetName()
    {
        return "Person";
    }
}


public class Student : IName
{
    public string GetName()
    {
        return "Student";
    }
}



public class Caller
{
    public void CallName(IName a)
    {
        Console.WriteLine(a);
    }
}