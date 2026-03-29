using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp12
{
    public class Truck:Vehicle
    {
        private int loadCapacity;

        public int LoadCapacity
        {
            get { return loadCapacity; }
            set { loadCapacity = value; }
        }

        public Truck(string brand, string model, int year, int loadCapacity)
            : base(brand, model, year)
        {
            LoadCapacity = loadCapacity;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $", Load: {LoadCapacity}kg";
        }
    }
}
