namespace inheritancemethods.cs
{
    class fourwheeler
    {
        public string carName;
        public void CarMethod()
        {
            Console.WriteLine("this is a car");
        }
        public void setcarName(string name)
        {
            this.carName = name;
        }
        public string ReturnCar()
        {
            return $"Car Name:{this.carName}";
        }
    }
    class twowheeler : fourwheeler
    {
        public string vehicleNAme;
        public void VehicleMethod()
        {
            Console.WriteLine("this is a vehicle");
        }
        public void setVehicleName(string name)
        {
            this.vehicleNAme = name;
        }
        public string ReturnVehicle()
        {
            return $"Vehicle Name:{this.vehicleNAme}";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            twowheeler tw = new twowheeler();
            tw.CarMethod();
            Console.WriteLine("enter car name:");
            tw.setcarName(Console.ReadLine());
            tw.VehicleMethod();
            Console.WriteLine("enter vehicle name:");
            tw.setVehicleName(Console.ReadLine());
            Console.WriteLine(tw.ReturnCar());
            Console.WriteLine(tw.ReturnVehicle());
        }
    }
}
