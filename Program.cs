using System.Text;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GNET_C__BASICS07
{
    public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return BuildingNumber + ", " + Street + ", " + City;
        }
    }

    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }

    public class Shipment
    {
        public string TrackingCode { get; private set; }

        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50,
                  new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        public Shipment(string trackingCode, string description,
                        decimal weight, decimal deliveryFee,
                        DeliveryAddress destination)
        {
            TrackingCode = string.IsNullOrWhiteSpace(trackingCode)
                ? "Unknown" : trackingCode;

            this.description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 50;

            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (newWeight > 0 && packingWeight >= 0)
                Weight = newWeight + packingWeight;
        }

        protected void PrintBasicDetails(string shipmentType)
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine(shipmentType);
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Description : " + Description);
            Console.WriteLine("Weight : " + Weight + " KG");
            Console.WriteLine("Delivery Fee : " + DeliveryFee + " EGP");
        }

        public virtual void PrintShipment()
        {
            PrintBasicDetails("Shipment");
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        }
    }

    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description,
                                decimal weight, decimal deliveryFee,
                                DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            PrintBasicDetails("Standard Shipment");
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        }
    }

    public class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }

        public ExpressShipment(string trackingCode, string description,
                               decimal weight, decimal deliveryFee,
                               DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override void PrintShipment()
        {
            PrintBasicDetails("Express Shipment");
            Console.WriteLine("Extra Fee : " + ExtraFee + " EGP");
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        }
    }

    public class InternationalShipment : Shipment
    {
        private string destinationCountry = "Unknown";
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }

        public InternationalShipment(string trackingCode, string description,
                                     decimal weight, decimal deliveryFee,
                                     DeliveryAddress destination,
                                     string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("International Customs Report Generated.");
        }

        public override void PrintShipment()
        {
            PrintBasicDetails("International Shipment");
            Console.WriteLine("Destination Country : " + DestinationCountry);
            Console.WriteLine("Customs Fee : " + CustomsFee + " EGP");
            Console.WriteLine("Estimated Cost : " + EstimatedCost + " EGP");
        }
    }

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode,
                                             string description,
                                             decimal weight,
                                             decimal deliveryFee,
                                             DeliveryAddress destination,
                                             string destinationCountry,
                                             decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee,
                   destination, destinationCountry, customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority Customs Report Generated.");
        }
    }

    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description,
                                 decimal weight, decimal deliveryFee,
                                 DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
    }

    public class DeliveryCenter
    {
        public string CenterName { get; set; }

        public Driver Driver { get; set; }

        private Shipment[] shipments;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[20];
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];

                return default;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null &&
                        shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }

                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < shipments.Length - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[shipments.Length - 1] = null;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");

            if (Driver != null)
                Console.WriteLine("Driver : " + Driver.FullName);

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                    shipments[i].PrintShipment();
            }

            Console.WriteLine("==========================================");
        }
    }

    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment != null)

                shipment.PrintShipment();
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question one
            //A)
            //Method overloading occurs when multiple methods,
            //have the same name but different parameter lists (different number, types, or order of parameters).
            //It allows performing similar operations in different ways. It is an example of compile-time polymorphism.
            // Method overriding occurs when a derived class provides a new implementation of a method already
            // defined in its base class. The base method must be declared as virtual or abstract,
            // and the derived class uses the override keyword.It is an example of runtime polymorphism.
            // B)
            // Static binding is the process of determining which method to call at compile time
            // .The method call is resolved before the program runs
            //Dynamic binding is the process of determining which method to call at runtime based on
            //the actual type of the object.It is commonly used with virtual and overridden method
            #endregion
            #region Question two
            // a) What is the purpose of the sealed keyword when applied to a class?
            //The sealed keyword prevents a class from being inherited by other classes.
            //It is used to stop further inheritance and protect the class implementation from being extended or modified through inheritance.
            // b) What is the difference between a sealed class and a sealed method?
            //A sealed class prevents other classes from inheriting from it,
            //while a sealed method prevents derived classes from overriding that method again.
            //c) Can a sealed method be overridden? Why?
            //No, a sealed method cannot be overridden again in further derived classes because the sealed keyword prevents any additional overriding.
            //Asealed method must first be overridden using the override keyword
            //before it can be marked as sealed.
            #endregion
            #region Question three

            Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");

            DeliveryCenter center = new DeliveryCenter("Main Delivery Center");

            center.Driver = driver;

            DeliveryAddress address1 =
                new DeliveryAddress("Cairo", "Nasr City", 10);

            StandardShipment standard =
                new StandardShipment("SH001", "Laptop", 3, 80, address1);

            DeliveryAddress address2 =
                new DeliveryAddress("Cairo", "Heliopolis", 20);

            ExpressShipment express =
                new ExpressShipment("SH002", "Mobile Phone", 2, 60,
                                    address2, 30);

            DeliveryAddress address3 =
                new DeliveryAddress("Berlin", "Main Street", 15);

            InternationalShipment international =
                new InternationalShipment("SH003", "Television", 8, 120,
                                          address3, "Germany", 100);

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            center.PrintAllShipments();

            Console.WriteLine();
            Console.WriteLine("Printing Using DeliveryHelper...");

            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine("Standard Shipment Printed Successfully.");

            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine("Express Shipment Printed Successfully.");

            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine("International Shipment Printed Successfully.");

            Console.WriteLine("==========================================");
            Console.WriteLine("Updating Weight...");

            Console.WriteLine("Original Weight : " + standard.Weight + " KG");

            standard.UpdateWeight(5);

            Console.WriteLine("Updated Weight : " + standard.Weight + " KG");

            standard.UpdateWeight(standard.Weight, 0.5m);

            Console.WriteLine("Updated Weight After Packing : "
                              + standard.Weight + " KG");

            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using Shipment[]...");

            Shipment[] shipmentArray =
            {
            standard,
            express,
            international
        };

            foreach (Shipment shipment in shipmentArray)
            {
                shipment.PrintShipment();
            }

            Console.WriteLine("==========================================");

            CompletedShipment completed =
                new CompletedShipment("SH004", "Documents", 1, 40, address1);

            completed.PrintShipment();

            PriorityInternationalShipment priority =
                new PriorityInternationalShipment(
                    "SH005", "Priority Package", 4, 100,
                    address3, "Germany", 50);

            priority.GenerateCustomsReport();
            #endregion
        }
    }
}
