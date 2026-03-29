namespace ConsoleApp12
{
    public class Program
    {
        static void Main(string[] args)
        {
            Garage garage = new Garage();

            Console.WriteLine("Car məlumatlarını daxil et:");
            Console.Write("Brand: ");
            string carBrand = Console.ReadLine();

            Console.Write("Model: ");
            string carModel = Console.ReadLine();

            Console.Write("Year: ");
            int carYear = int.Parse(Console.ReadLine());

            Console.Write("Fuel: ");
            string carFuel = Console.ReadLine();

            Console.Write("Doors: ");
            int carDoors = int.Parse(Console.ReadLine());

            Car car = new Car(carBrand, carModel, carYear, carFuel, carDoors);
         

           
            Console.WriteLine("\nMotorcycle məlumatlarını daxil et:");
            Console.Write("Brand: ");
            string motoBrand = Console.ReadLine();

            Console.Write("Model: ");
            string motoModel = Console.ReadLine();

            Console.Write("Year: ");
            int motoYear = int.Parse(Console.ReadLine());

            Console.Write("Fuel: ");
            string motoFuel = Console.ReadLine();

            Console.Write("Engine size: ");
            int motoEngine = int.Parse(Console.ReadLine());

            Motorcycle moto = new Motorcycle(motoBrand, motoModel, motoYear, motoFuel, motoEngine);
           

 
            Console.WriteLine("\nTruck məlumatlarını daxil et:");
            Console.Write("Brand: ");
            string truckBrand = Console.ReadLine();

            Console.Write("Model: ");
            string truckModel = Console.ReadLine();

            Console.Write("Year: ");
            int truckYear = int.Parse(Console.ReadLine());

            Console.Write("Load capacity: ");
            int truckLoad = int.Parse(Console.ReadLine());

            Truck truck = new Truck(truckBrand, truckModel, truckYear, truckLoad);
  
            garage.AddVehicle(car);
            garage.AddVehicle(moto);
            garage.AddVehicle(truck);

            Console.WriteLine("Bütün nəqliyyat vasitələri uğurla əlavə edildi!");

            Console.WriteLine("\n--- Bütün Nəqliyyatlar ---");
            garage.ShowAllVehicles();
        }
    }
}
