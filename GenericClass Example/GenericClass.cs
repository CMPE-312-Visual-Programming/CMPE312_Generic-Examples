namespace GenericClass_Example;

public class GenericClass<T>
{
    internal T[] Value{get; private set;}
    private int index = 0;

    internal GenericClass(int lenght)
    {
        Value = new T[lenght];
    }
    
    internal void Add(T value)
    {
        if (index == Value.Length)
        {
            Console.WriteLine("Array is full");
            return;
        }
        Value[index] = value;
        index++;
    }
    
}