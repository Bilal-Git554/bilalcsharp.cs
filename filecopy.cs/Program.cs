namespace filecopy.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string copyfrom = @"C:\Users\user\Desktop\bilalcsharp.cs\methodoverloading.java";
            //string copyto = @"C:\8013\methodoverloading_copy.java";
            //File.Copy(copyfrom, copyto, true);

            string copyfrom = @"C:\Users\user\Desktop\bilalcsharp.cs\writeandread.cs\writeandread.cs\bin\Debug\net8.0\user.txt";
            string copyto = @"C:\8013\user.txt";
            File.Copy(copyfrom, copyto,true);
            File.Delete(copyfrom);
        }
    }
}