namespace GenericClass_Example;

class Program
{
    static void Main(string[] args)
    {
       GenericClass<int> genericObj = new GenericClass<int>(5);
       genericObj.Add(1);
       genericObj.Add(2);

       foreach (int item in genericObj.Value)
       {
           Console.WriteLine(item);
       }
       
       
       GenericClass<string> genericObj1 = new GenericClass<string>(4);
       genericObj1.Add("Hello");
       genericObj1.Add("World");
       foreach (string item in genericObj1.Value)
       {
           Console.WriteLine(item);
       }
       
    }
}