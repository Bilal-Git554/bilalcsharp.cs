namespace fileappend.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //    Console.WriteLine("enter the words u want to add on notepad");
            //    string inputuser = Console.ReadLine();
            //    string filename = "fileappend.txt";
            //     File.WriteAllText(filename, inputuser);
            //    Console.WriteLine("enter the appending text:");
            //    string appendtexts = Console.ReadLine() + DateTime.Now.ToString();
            //    //File.AppendAllText(filename, appendtexts);//=============================>>>>>> this is short method....
            //    using (FileStream f = new FileStream(filename, FileMode.Append,FileAccess.Write))
            //    using (StreamWriter w = new StreamWriter(f))//==================>>>>>>>>>>this is long method....
            //    {
            //        w.WriteLine(appendtexts);
            //    }

            Console.WriteLine("enter text");
            string input = Console.ReadLine();
            string filename = "append.txt";
            File.WriteAllText(filename, input);
            Console.WriteLine("APPEND");
            string appending =Console.ReadLine();
            //File.AppendAllText(filename, appending );//one method...
            Console.WriteLine("===============================================================================================");
            //string show=File.ReadAllText(filename);
            //Console.WriteLine(show);
            using (FileStream fs = new FileStream(filename, FileMode.Append, FileAccess.Write))
            using (StreamWriter sw = new StreamWriter(fs))
            {
                sw.WriteLine("\n" + appending);
                sw.WriteLine("File created!");
                sw.Flush();
            }

            using (FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read))
            using (StreamReader sr = new StreamReader(fs))
            {
                fs.Seek(0, SeekOrigin.Begin);
                Console.WriteLine("contetnt inside the user text file");
                string content = sr.ReadToEnd();
                Console.WriteLine(content);
            }
        }

    }
}

