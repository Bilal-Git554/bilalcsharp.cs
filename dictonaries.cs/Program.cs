//Dictionary<int, string> d = new Dictionary<int, string>();
//d.Add(19, "Megaruf");
//d.Add(20, "Bilal");
//d.Add(21, "Megaruf Bilal");
//if (d.ContainsKey(19))
//{
//    d.Remove(19);
//}
//foreach (var item in d)
//{
//    Console.WriteLine(item);
//}


//Dictionary<int, List<student>> dl = new Dictionary<int, List<student>>();
//List<student> lt = new List<student>();
//student s = new student();
//s.name = "Bilal";
//s.age = 19;
//lt.Add(s);
//dl.Add(8013, lt);
//dl.Add(8014, lt);
//foreach (var (Key, Value) in dl)
//{
//    Console.WriteLine($"student id: {Key}");
//    foreach (student member in Value)
//    {
//        Console.WriteLine($"student name: {member.name} Student age: {member.age}");
//    }
//}




//Dictionary<string, List<student>> dt = new Dictionary<string, List<student>>();
//Console.WriteLine("how many times u want to enter");
//int size = int.Parse(Console.ReadLine());
//for (int i = 0; i < size; i++)
//{
//    List<student> lt = new List<student>();
//    student s = new student();
//    Console.WriteLine("enter u id number");
//    s.id = Console.ReadLine();
//    Console.WriteLine("enter u r name");
//    s.name = Console.ReadLine();
//    Console.WriteLine("enter u r age");
//    s.age = int.Parse(Console.ReadLine());
//    Console.WriteLine("enter u r fav food");
//    s.fav = Console.ReadLine();
//    lt.Add(s);
//    dt.Add(s.id, lt);
//}
//Console.WriteLine("enter the id to remove");
//string id2 = Console.ReadLine();
//if (dt.ContainsKey(id2))
//{
//    dt.Remove(id2);
//    Console.WriteLine($"Id Removed: {id2}");

//}
//else
//{
//    Console.WriteLine("No the id is not found!");
//}
//if (dt.Count != 0)
//{
//    foreach (var data in dt)
//    {
//        Console.WriteLine($"student id number: {data.Key}");
//        //Console.WriteLine($"student name is {data.Value.name}");//for class and dictionary...
//        //Console.WriteLine($"student age is {data.Value.age}");
//        //Console.WriteLine($"student fav is {data.Value.fav}");
//        foreach (student m in data.Value)
//        {

//            Console.WriteLine($"student name: {m.name} student age: {m.age} student fav: {m.fav}");
//        }

//        Console.WriteLine("==================================");
//    }
//}
//else
//{
//    Console.WriteLine("The Dictionary Is Empty!.");
//}







//Dictionary<string, student> dt = new Dictionary<string, student>();
//Console.WriteLine("how many times u want to enter");
//int size = int.Parse(Console.ReadLine());
//for (int i = 0; i < size; i++)
//{
//    //List<student> lt = new List<student>();
//    student s = new student();
//    Console.WriteLine("enter u id number");
//    s.id = Console.ReadLine();
//    Console.WriteLine("enter u r name");
//    s.name = Console.ReadLine();
//    Console.WriteLine("enter u r age");
//    s.age = int.Parse(Console.ReadLine());
//    Console.WriteLine("enter u r fav food");
//    s.fav = Console.ReadLine();
//    //lt.Add(s);
//    dt.Add(s.id, s);
//}
//Console.WriteLine("enter the id to remove");
//string id2 = Console.ReadLine();
//if (dt.ContainsKey(id2))
//{
//    dt.Remove(id2);
//    Console.WriteLine($"Id Removed: {id2}");

//}
//else
//{
//    Console.WriteLine("No the id is not found!");
//}


//if (dt.Count != 0)
//{
//    foreach (var data in dt)
//    {
//        Console.WriteLine($"student id number: {data.Key}");
//        Console.WriteLine($"student name is {data.Value.name}");//for class and dictionary...
//        Console.WriteLine($"student age is {data.Value.age}");
//        Console.WriteLine($"student fav is {data.Value.fav}");
//        //foreach (student m in data.Value)
//        //{

//        //    Console.WriteLine($"student name: {m.name} student age: {m.age} student fav: {m.fav}");
//        //}

//        Console.WriteLine("==================================");
//    }
//}
//else
//{
//    Console.WriteLine("The Dictionary Is Empty!.");
//}


//Dictionary<int, string> obj = new Dictionary<int, string>();
//Console.WriteLine("enter the name");
//string name= Console.ReadLine();
//Console.WriteLine("enter age");
//int age=int.Parse(Console.ReadLine());
//Console.WriteLine("enter name");
//string rname= Console.ReadLine();
//obj.Add(age, name);
//if(obj.ContainsValue(rname))
//{
//    obj.Remove(age);
//}
//else
//{
//    Console.WriteLine("the name is not in the dictionary");
//}
//if(obj.Count!=0)
//{
//    foreach(var i in obj)
//    {
//        Console.WriteLine(i.Key);
//        Console.WriteLine(i.Value);
//    }
//}
//else
//{
//    Console.WriteLine("dictionary is empty");
//}