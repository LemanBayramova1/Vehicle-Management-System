using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp12
{
    public class Garage
    {
        private List<Vehicle> _vehicles = new List<Vehicle>();

        public void AddVehicle(Vehicle vehicle)
        {
            if (vehicle == null)
            {
                Console.WriteLine("Vehicle null ola bilməz!");
                return;
            }

            _vehicles.Add(vehicle);
        }

        public void ShowAllVehicles()
        {
            Console.WriteLine("\n--- Garage Vehicle List ---");

            if (_vehicles.Count == 0)
            {
                Console.WriteLine("Garage boşdur.");
                return;
            }

            foreach (var v in _vehicles)
            {
                Console.WriteLine(v.GetInfo());
            }
        }
    }
}

