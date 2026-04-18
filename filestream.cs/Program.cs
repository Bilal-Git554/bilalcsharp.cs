namespace filestream.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string checkpath = @"c:\8013\demo.txt";
            if (File.Exists(checkpath))
            {
                Console.WriteLine("file already exists");
            }
            else
            {
                using (FileStream w = new FileStream(checkpath, FileMode.OpenOrCreate, FileAccess.Write))
                {
                    using (StreamWriter m = new StreamWriter(w))
                    {
                        m.WriteLine("this is created by streamwriter(*_*),(~_~)");
                        m.Flush();
                        w.Seek(0, SeekOrigin.Begin);
                    }
                    Console.WriteLine("file created");
                }
                using (FileStream w = new FileStream(checkpath, FileMode.Open, FileAccess.Read))
                using (StreamReader m2 = new StreamReader(w))
                {
                    string content = m2.ReadToEnd();
                    Console.WriteLine(content);
                }

            }
        }
    }
}
