using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Single_Inheritance
{
    // Abstract Base Class
    abstract class Vehicle
    {
        protected string vehiclename;

        public Vehicle(string vehiclename)
        {
            this.vehiclename = vehiclename;
            Console.WriteLine("Vehicle Constructor is Called");
        }

        public void ShowVehicleDetails()
        {
            Console.WriteLine($"Vehicle Name is {vehiclename}");
        }

        public abstract void VehicleType();
    }

    // Abstract Derived Class
    abstract class VehicleModel : Vehicle
    {
        protected string modelname;

        public VehicleModel(string vehiclename, string modelname)
            : base(vehiclename)
        {
            this.modelname = modelname;
            Console.WriteLine("Vehicle Model Constructor is Called");
        }

        public void DisplayName()
        {
            Console.WriteLine($"Model Name is {modelname}");
        }

        public abstract void ModelType();
    }

    // Concrete Class
    class VehicleData : VehicleModel
    {
        public int Vehiclenum;

        public VehicleData(string vehiclename, string modelname, int vehiclenum)
            : base(vehiclename, modelname)
        {
            this.Vehiclenum = vehiclenum;
            Console.WriteLine("Vehicle Data Constructor is Called");
        }

        public override void VehicleType()
        {
            Console.WriteLine("Vehicle Type: Cars");
        }

        public override void ModelType()
        {
            Console.WriteLine("Model Type: Electrical");
        }

        public void DisplayVehicleNumber()
        {
            Console.WriteLine($"Vehicle Number is {Vehiclenum}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            VehicleData vd = new VehicleData("Audi", "A8", 9999);

            vd.ShowVehicleDetails();
            vd.DisplayName();
            vd.DisplayVehicleNumber();
            vd.VehicleType();
            vd.ModelType();
        }
    }
}