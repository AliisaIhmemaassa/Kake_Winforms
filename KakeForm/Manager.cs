using KakeForm;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using static KakeForm.Cargo;
using static KakeForm.CargoChemical;

namespace KakeForm
{
    internal class Manager
    {
        public void SaveCargoNTruck()
        {
            SaveLoad.SaveToJson(Bank.CargoString, "CargoList.json");
			SaveLoad.SaveToJson(Bank.TruckList, "TruckList.json");
		}
        public void AddTruck(string model, string licensePlate, Truck.TruckType type, double maxLoadKg)
        {
            Bank.TruckList.Add(licensePlate, new Truck(model, licensePlate, type, maxLoadKg));
        }
        //public void AddCargoToTruck(string license, string cargoid)
        //{
        //    Truck truck = Bank.TruckList[license];
        //    var cargo = Bank.CargoList[cargoid]; Bank.CargoList.Remove(cargoid);
        //    if (cargo is ICargo validatableCargo)
        //    {
        //        bool canLoad = validatableCargo.ValidateDestination(truck.Type);
        //        if (!canLoad)
        //        {
        //            Console.WriteLine("Cannot load this cargo on this truck!");
        //            return;
        //        }
        //    }
        //    Bank.TruckList[license].TruckCargo.Add(Bank.CargoList[cargoid]);
        //}
        public static ICargo getCargoType(string input)
        {
            return input switch
            {
                "Normal" => new CargoNormal(),
                "Thermal" => new CargoThermal(),
                "Chemical" => new CargoChemical(),
                "Explosive" => new CargoExplosive(),
            };
        }
        public string CreateCargo(List<string> cargo)
        {
            string txt = "";

			switch (cargo[1])
            {
                case "CargoNormal":
                    txt = new CargoNormal().ConstructCargo2(cargo);
                    break;
                case "CargoThermal":
					txt = new CargoThermal().ConstructCargo2(cargo);
					break;
                case "CargoChemical":
					txt = new CargoChemical().ConstructCargo2(cargo);
					break;
                case "CargoExplosive":
					txt = new CargoExplosive().ConstructCargo2(cargo);
					break;
                default:
                    txt = "";
                    break;
            }
			return txt;
		}
    }
}

