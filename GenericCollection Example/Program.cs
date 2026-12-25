namespace GenericCollection_Example;

class Program
{
    static void Main(string[] args)
    {
        // List<int> intList = new List<int>();
        // intList.Add(1);
        // intList.Add(2);
        List<int> intList = [1, 2]; //You can create list like this too!!
        intList.AddRange(3,4,5);
        int[] array = new[] { 10, 20, 30, 40, 50 };
        intList.AddRange(array);

        intList[0] = 6;
        intList.Remove(5);
        foreach (int i in intList)
        {
            Console.Write($"{i}, ");
        }
        Console.WriteLine();

       // IEnumerable<int> resultList = intList.Where(x => x > 10); //This is the similar with following expression

       IEnumerable<int> resultList = from item in intList
           where item > 10 select item;
       
        foreach (int i in resultList)
        {
            Console.Write($"{i}, ");
        }
        
        Console.WriteLine();
        Queue<int> queue = new Queue<int>();
        queue.Enqueue(1);
        queue.Enqueue(2);
        int value = queue.Dequeue();
        Console.WriteLine(value);
        
        Stack<int> stack = new Stack<int>();
        stack.Push(2);
        stack.Push(3);
        int valueStack = stack.Pop();
        Console.WriteLine(valueStack);
        
        Dictionary<string, string> dictionary = new Dictionary<string, string>();
        dictionary.Add("First Key", "one");
        dictionary.Add("Second Key", "two");
        
        Console.WriteLine(dictionary["First Key"]);
        
    }
}