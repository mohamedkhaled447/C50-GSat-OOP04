namespace C50_GSat_OOP04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using System;

namespace SmartDeliverySystem
    {
        public interface ITrackable
        {
            string GetTrackingStatus();
        }

        public interface IInsurable
        {
            decimal CalculateInsurance();
        }

        public class DeliveryAddress
        {
            public string Street { get; set; }
            public string City { get; set; }
            public string Country { get; set; }

            public DeliveryAddress(string street, string city, string country)
            {
                Street = street;
                City = city;
                Country = country;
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

        public abstract class Shipment
        {
            public string TrackingCode { get; set; }
            public string Description { get; set; }
            public decimal Weight { get; set; }
            public decimal DeliveryFee { get; set; }
            public DeliveryAddress Destination { get; private set; }
            public DeliveryAddress Address => Destination;

            protected Shipment(
                string trackingCode,
                string description,
                decimal weight,
                decimal deliveryFee,
                DeliveryAddress destination)
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    throw new ArgumentException("Tracking code is required.", nameof(trackingCode));
                if (string.IsNullOrWhiteSpace(description))
                    throw new ArgumentException("Description is required.", nameof(description));
                if (weight < 0)
                    throw new ArgumentOutOfRangeException(nameof(weight));
                if (deliveryFee < 0)
                    throw new ArgumentOutOfRangeException(nameof(deliveryFee));

                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination ?? throw new ArgumentNullException(nameof(destination));
            }

            public abstract decimal EstimatedCost { get; }

            public abstract void PrintShipment();

            public void UpdateWeight(decimal newWeight)
            {
                if (newWeight < 0)
                    throw new ArgumentOutOfRangeException(nameof(newWeight));
                Weight = newWeight;
            }

            public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
            {
                if (newWeight < 0 || extraPackingWeight < 0)
                    throw new ArgumentOutOfRangeException(nameof(newWeight));
                Weight = newWeight + extraPackingWeight;
            }
        }

        public class StandardShipment : Shipment, ITrackable, IInsurable
        {
            public StandardShipment(
                string trackingCode,
                string description,
                decimal weight,
                decimal deliveryFee,
                DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
            }

            public override decimal EstimatedCost => DeliveryFee + (Weight * 5m);

            public override void PrintShipment()
            {
                Console.WriteLine("-----------------------------------------");
                Console.WriteLine("Standard Shipment");
                Console.WriteLine();
                Console.WriteLine($"Tracking Code : {TrackingCode}");
                Console.WriteLine($"Description   : {Description}");
                Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
                Console.WriteLine("-----------------------------------------");
            }

            public string GetTrackingStatus()
            {
                return $"Shipment {TrackingCode} is Ready.";
            }

            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.05m;
            }
        }

        public class ExpressShipment : Shipment, ITrackable, IInsurable
        {
            public decimal ExtraFee { get; set; }

            public ExpressShipment(
                string trackingCode,
                string description,
                decimal weight,
                decimal deliveryFee,
                decimal extraFee,
                DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                ExtraFee = extraFee;
            }

            public override decimal EstimatedCost => DeliveryFee + (Weight * 5m) + ExtraFee;

            public override void PrintShipment()
            {
                Console.WriteLine("Express Shipment");
                Console.WriteLine();
                Console.WriteLine($"Tracking Code : {TrackingCode}");
                Console.WriteLine($"Extra Fee     : {ExtraFee:0.##} EGP");
                Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
                Console.WriteLine("-----------------------------------------");
            }

            public string GetTrackingStatus()
            {
                return $"Shipment {TrackingCode} is Out for Delivery.";
            }

            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.08m;
            }
        }

        public class InternationalShipment : Shipment, ITrackable, IInsurable
        {
            public string DestinationCountry { get; set; }
            public decimal CustomsFee { get; set; }

            public InternationalShipment(
                string trackingCode,
                string description,
                decimal weight,
                decimal deliveryFee,
                string destinationCountry,
                decimal customsFee,
                DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                DestinationCountry = destinationCountry;
                CustomsFee = customsFee;
            }

            public override decimal EstimatedCost => DeliveryFee + (Weight * 5m) + CustomsFee;

            public virtual void GenerateCustomsReport()
            {
                Console.WriteLine($"Customs report for {TrackingCode} -> {DestinationCountry}: {CustomsFee:0.##} EGP");
            }

            public override void PrintShipment()
            {
                Console.WriteLine("International Shipment");
                Console.WriteLine();
                Console.WriteLine($"Tracking Code      : {TrackingCode}");
                Console.WriteLine($"Destination Country: {DestinationCountry}");
                Console.WriteLine($"Estimated Cost     : {EstimatedCost:0.##} EGP");
                Console.WriteLine("-----------------------------------------");
            }

            public string GetTrackingStatus()
            {
                return $"Shipment {TrackingCode} has been Delivered.";
            }

            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.12m;
            }
        }

        public class PriorityInternationalShipment : InternationalShipment
        {
            public PriorityInternationalShipment(
                string trackingCode,
                string description,
                decimal weight,
                decimal deliveryFee,
                string destinationCountry,
                decimal customsFee,
                DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destinationCountry, customsFee, destination)
            {
            }

            public sealed override void GenerateCustomsReport()
            {
                Console.WriteLine($"[PRIORITY] Sealed customs report for {TrackingCode} -> {DestinationCountry}");
            }
        }

        public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
        {
            public CompletedShipment(
                string trackingCode,
                string description,
                decimal weight,
                decimal deliveryFee,
                DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
            }

            public override decimal EstimatedCost => DeliveryFee + (Weight * 5m);

            public override void PrintShipment()
            {
                Console.WriteLine("Completed Shipment");
                Console.WriteLine($"Tracking Code : {TrackingCode}");
                Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
            }

            public string GetTrackingStatus()
            {
                return $"Shipment {TrackingCode} has been Delivered.";
            }

            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.05m;
            }
        }

        public static class DeliveryReport
        {
            public static void PrintShipment(ITrackable shipment)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }

            public static void PrintInsurance(IInsurable shipment)
            {
                Console.WriteLine($"{shipment.GetType().Name.Replace("Shipment", " Shipment")} Insurance : {shipment.CalculateInsurance():0.00} EGP");
            }
        }

        public class DeliveryCenter
        {
            private Shipment[] _shipments;
            private int _count;

            public Driver Driver { get; set; }

            public DeliveryCenter(int capacity = 10)
            {
                _shipments = new Shipment[capacity];
                _count = 0;
            }

            public void AddShipment(Shipment shipment)
            {
                if (_count < _shipments.Length)
                {
                    _shipments[_count++] = shipment;
                }
            }

            public bool RemoveShipment(string trackingCode)
            {
                for (int i = 0; i < _count; i++)
                {
                    if (_shipments[i].TrackingCode == trackingCode)
                    {
                        for (int j = i; j < _count - 1; j++)
                            _shipments[j] = _shipments[j + 1];
                        _shipments[--_count] = null!;
                        return true;
                    }
                }
                return false;
            }

            public Shipment this[int index]
            {
                get => _shipments[index];
                set => _shipments[index] = value;
            }

            public Shipment? this[string trackingCode]
            {
                get
                {
                    for (int i = 0; i < _count; i++)
                    {
                        if (_shipments[i].TrackingCode == trackingCode)
                            return _shipments[i];
                    }
                    return null;
                }
            }

            public void PrintAllShipments()
            {
                Console.WriteLine("=========================================");
                Console.WriteLine("Delivery Center");
                Console.WriteLine("=========================================");
                Console.WriteLine();

                for (int i = 0; i < _count; i++)
                {
                    _shipments[i].PrintShipment();
                }
            }

            public void PrintTrackingStatuses()
            {
                Console.WriteLine("Tracking Status");
                Console.WriteLine();

                for (int i = 0; i < _count; i++)
                {
                    if (_shipments[i] is ITrackable trackable)
                    {
                        DeliveryReport.PrintShipment(trackable);
                        Console.WriteLine();
                    }
                }

                Console.WriteLine("-----------------------------------------");
            }

            public void PrintInsuranceCosts()
            {
                Console.WriteLine("Insurance");
                Console.WriteLine();

                for (int i = 0; i < _count; i++)
                {
                    if (_shipments[i] is IInsurable insurable)
                    {
                        DeliveryReport.PrintInsurance(insurable);
                        Console.WriteLine();
                    }
                }

                Console.WriteLine("-----------------------------------------");
            }
        }

        internal class Program
        {
            static void Main()
            {
                Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");
                DeliveryCenter center = new DeliveryCenter(10) { Driver = driver };

                StandardShipment standard = new StandardShipment(
                    "SH001", "Laptop", 3m, 80m,
                    new DeliveryAddress("Main St", "Cairo", "Egypt"));

                ExpressShipment express = new ExpressShipment(
                    "SH002", "Mobile Phone", 2m, 60m, 30m,
                    new DeliveryAddress("Tahrir St", "Giza", "Egypt"));

                InternationalShipment international = new InternationalShipment(
                    "SH003", "Television", 8m, 120m, "Germany", 100m,
                    new DeliveryAddress("Berlin Ave", "Berlin", "Germany"));

                center.AddShipment(standard);
                center.AddShipment(express);
                center.AddShipment(international);

                center.PrintAllShipments();
                center.PrintTrackingStatuses();
                center.PrintInsuranceCosts();

                ITrackable[] trackables = { standard, express, international };
                foreach (ITrackable item in trackables)
                {
                    DeliveryReport.PrintShipment(item);
                }

                IInsurable[] insurables = { standard, express, international };
                foreach (IInsurable item in insurables)
                {
                    DeliveryReport.PrintInsurance(item);
                }

                Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            }
        }
    }
}
    }
}
