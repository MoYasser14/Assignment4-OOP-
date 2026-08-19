namespace Assignment4_OOP_
{
    internal class Program
    {
        static void Main()
        {
            #region Theoretical Questions 
            // Q:1
            // a) Abstraction is hiding unnecessary implementation details and showing only the essential features of an object.
            // b) It is one of the four pillars of OOP because it reduces complexity and allows us to focus on what an object does rather than how it does it.

            // Q:2
            // a) Abstract Class: Can contain fields, constructors, implemented methods, and abstract methods. A class can inherit from only one abstract class & Interface: Defines a contract that a class must follow.A class can implement multiple interfaces.
            // b) Choose an Interface when you want to define a common behavior that can be implemented by unrelated classes, or when you need multiple inheritance of behavior/contracts.
            // c) A class cannot inherit from multiple abstract classes but class can implement multiple interfaces.
            #endregion

            DeliveryCenter center = new DeliveryCenter();

            center.CenterName = "Smart Delivery Center";

            DeliveryAddress address1 = new DeliveryAddress("Cairo", "Nasr City", 10);

            StandardShipment standard = new StandardShipment(
                "SH001",
                "Laptop",
                3,
                80,
                address1);

            DeliveryAddress address2 = new DeliveryAddress("Giza", "Dokki", 20);

            ExpressShipment express = new ExpressShipment(
                "SH002",
                "Mobile Phone",
                2,
                60,
                address2,
                30);

            DeliveryAddress address3 = new DeliveryAddress("Cairo", "Maadi", 30);

            InternationalShipment international = new InternationalShipment(
                "SH003",
                "Television",
                8,
                120,
                address3,
                "Germany",
                100);

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");

            center.PrintAllShipments();

            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status");

            center.PrintTrackingStatuses();

            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance");

            DeliveryReport.PrintInsurance(standard);
            DeliveryReport.PrintInsurance(express);
            DeliveryReport.PrintInsurance(international);

            Console.WriteLine("==========================================");
            Console.WriteLine("ITrackable Array");

            ITrackable[] trackableShipments =
            {
                standard,
                express,
                international
            };

            for (int i = 0; i < trackableShipments.Length; i++)
            {
                DeliveryReport.PrintShipment(trackableShipments[i]);
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("IInsurable Array");

            IInsurable[] insurableShipments =
            {
                standard,
                express,
                international
            };

            for (int i = 0; i < insurableShipments.Length; i++)
            {
                DeliveryReport.PrintInsurance(insurableShipments[i]);
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
        }
    }
}