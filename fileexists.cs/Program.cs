
namespace fileexists.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string fileexits = @"C:\8013\methodoverloading_copy.java";
            //if (File.Exists(fileexits))
            //{
            //    Console.WriteLine("File exits!");
            //}
            //else
            //{
            //    Console.WriteLine("Files does not exist.");
            //}

            string location = @"C:\Users\user\Desktop\bilalcsharp.cs\writeandread.cs\writeandread.cs\bin\Debug\net8.0\user.txt";
            if(File.Exists(location)) 
            {
                Console.WriteLine("file is exists");
            }
            else
            {
                Console.WriteLine("there is no file");
            }
        }
    }
}
