namespace GenericFunction_Example;

class Program
{

    static void GenericMultiParameter<T, N>(T param1, N param2)
    {
        Console.WriteLine(param1);
        Console.WriteLine(param2);
    }
    
    static void GenericFunction<T>(T param)
    {
        Console.WriteLine($"{param} is {param.GetType()}");
    }
    
    static void Main(string[] args)
    {
        GenericFunction<string>("Hello World");
        GenericFunction<int>(3);
        GenericFunction<float>(3.14f);
        
        GenericMultiParameter<string, int>("Hello", 3);
    }
}