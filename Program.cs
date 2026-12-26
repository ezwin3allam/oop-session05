namespace OOP_Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Part 2

            DeliveryUtilities.PrintSystemTitle();

            #region creating shipments

            StandardShipment standard = new StandardShipment("SH101", "Books", 4, 70, new DeliveryAddress("cairo", "giza", 19));
            ExpressShipment express = new ExpressShipment("SH102", "Watch", 1, 90, new DeliveryAddress("alexandria", "korneesh", 3), 40);
            InternationalShipment international = new InternationalShipment("SH103", "Camera", 2, 150, new DeliveryAddress("nasr city", "abbas el akkad", 25), "France", 200);

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments...");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("\nStandard Shipment Created");
            Console.WriteLine("Express Shipment Created");
            Console.WriteLine("International Shipment Created\n");

            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}\n");

            #endregion


            #region assignment 4

            Driver driver = new Driver(11, "Ahmad amr", "01028704029");

            DeliveryCenter center = new DeliveryCenter();

            center.Driver = driver;

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Delivery Center");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine($"\nDriver : {center.Driver.FullName}\n");

            center.PrintAllShipments();

            #region print tracking status

            DeliveryReport.PrintShipment(standard);
            DeliveryReport.PrintShipment(express);
            DeliveryReport.PrintShipment(international);

            center.PrintTrackingStatuses();

            #endregion


            #region print insurance cost

            DeliveryReport.PrintInsurance(standard);
            DeliveryReport.PrintInsurance(express);
            DeliveryReport.PrintInsurance(international);

            #endregion


            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("\nPrinting Using DeliveryHelper...\n");

            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine("\nStandard Shipment Printed Successfully.\n");

            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine("\nExpress Shipment Printed Successfully.\n");

            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine("\nInternational Shipment Printed Successfully.\n");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("\nUpdating Weight...\n");

            Console.WriteLine($"Original Weight : {standard.Weight} KG\n");

            standard.UpdateWeight(6);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG\n");

            standard.UpdateWeight(6, 1.5m);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG\n");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("\nPrinting Using Shipment[]...\n");

            Shipment[] shipments = { standard, express, international };

            foreach (Shipment s in shipments)
            {
                s.PrintShipment();
                Console.WriteLine();
            }

            ITrackable[] trackables = { standard, express, international };

            foreach (ITrackable t in trackables)
            {
                Console.WriteLine(t.GetTrackingStatus());
            }


            IInsurable[] insurables = { standard, express, international };

            foreach (IInsurable i in insurables)
            {
                Console.WriteLine($"{i.CalculateInsurance():F2} egp");
            }

            Console.WriteLine();

            #endregion


            #region object copying

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Object Copying");
            DeliveryUtilities.PrintSeparator();

            Shipment shipment1 = standard;
            Shipment shipment2 = shipment1;

            Console.WriteLine($"\nOriginal Shipment : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {shipment2.TrackingCode}");
            Console.WriteLine($"\nSame Object : {ReferenceEquals(shipment1, shipment2)}\n");

            Shipment copiedShipment = shipment1.CopyShipment();

            Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
            Console.WriteLine($"Copied Shipment   : {copiedShipment.TrackingCode}");
            Console.WriteLine($"\nSame Object : {ReferenceEquals(shipment1, copiedShipment)}\n");

            #endregion


            #region shallow copy

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Shallow Copy");
            DeliveryUtilities.PrintSeparator();

            Shipment shallowCopy = shipment1.ShallowCopy();

            Console.WriteLine($"\nOriginal Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Destination.City}");

            Console.WriteLine("\nChanging copied shipment address...\n");
            shallowCopy.Destination.City = "giza";

            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Destination.City}");
            Console.WriteLine($"\nSame DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, shallowCopy.Destination)}\n");

            #endregion


            #region deep copy

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Deep Copy");
            DeliveryUtilities.PrintSeparator();

            shipment1.Destination.City = "cairo";

            Shipment deepCopy = shipment1.DeepCopy();

            Console.WriteLine($"\nOriginal Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");

            Console.WriteLine("\nChanging copied shipment address...\n");
            deepCopy.Destination.City = "giza";

            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");
            Console.WriteLine($"\nSame DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, deepCopy.Destination)}\n");

            #endregion


            #region extension methods

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine($"\n{standard.GetSummary()}");
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());

            Console.WriteLine($"\n{standard.TrackingCode} Is Delivered : {standard.IsDelivered()}");
            Console.WriteLine($"{international.TrackingCode} Is Delivered : {international.IsDelivered()}\n");

            #endregion


            #region tracking status

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Tracking Status");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine();
            standard.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine();

            #endregion


            #region static utilities

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Static Utilities");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine($"\nTotal Shipments Created : {Shipment.GetTotalShipmentsCreated()}\n");

            #endregion


            #region partial method

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Partial Method");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine();
            standard.UpdateTrackingStatus("Delivered");
            Console.WriteLine();

            #endregion


            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment Completed");
            DeliveryUtilities.PrintSeparator();

            #endregion

        }
    }
}
