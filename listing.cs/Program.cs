namespace listing.cs;

internal class Program
{
    static void Main(string[] args)
    {
        List<string> name = new List<string>();
        name.Add("Megaruf");
        name.Add("Bilal");
        name.Add("Mithun");
        name.Add("Rizwan");
        name.Add("Akash");
        name.Remove("Rizwan");
        Console.WriteLine("Total Count" + name.Count);
        Console.WriteLine("IndexOf" + name.IndexOf("Mithun"));
        Console.WriteLine("LastIndexOf" + name.LastIndexOf("Akash"));
        Console.WriteLine("Conatins" + name.Contains("Megaruf"));
        name.Sort();
        name.Reverse();
        name.Clear();
        string[] namearray = name.ToArray();
        foreach (string n in namearray)
        {
            Console.WriteLine(n);
        }
        Console.WriteLine(string.Join(",", name));
        

    }


}
