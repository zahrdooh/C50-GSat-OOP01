using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Net;
using System.Security.Principal;
using static System.Runtime.InteropServices.JavaScript.JSType;


public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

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

public struct Shipment
{
    // Private Fields
    private string trackingCode;
    private string description;
    private double weight;
    private decimal deliveryFee;

    // Destination Property
    public DeliveryAddress Destination { get; set; }

    // TrackingCode: Read Only
    public string TrackingCode
    {
        get { return trackingCode; }
    }

    // Description
    public string Description
    {
        get { return description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                description = value;
        }
    }

    // Weight
    public double Weight
    {
        get { return weight; }
        set
        {
            if (value > 0)
                weight = value;
        }
    }

    // DeliveryFee
    public decimal DeliveryFee
    {
        get { return deliveryFee; }
        private set
        {
            if (value > 0)
                deliveryFee = value;
        }
    }

    // EstimatedCost
    public decimal EstimatedCost
    {
        get { return DeliveryFee + ((decimal)Weight * 5); }
    }

    // First Constructor
    public Shipment(string trackingCode)
        : this(
            trackingCode,
            "Unknown",
            1,
            50m,
            new DeliveryAddress("Unknown", "Unknown", 0)
        )
    {
    }

    // Second Constructor
    public Shipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        this.trackingCode =
            string.IsNullOrWhiteSpace(trackingCode) ? "UNKNOWN" : trackingCode;

        this.description = "Unknown";
        this.weight = 1;
        this.deliveryFee = 50m;

        this.Destination = destination;

        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
    }

    // UpdateDeliveryFee Method
    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            DeliveryFee = newFee;
        }
    }

    // PrintShipment Method
    public void PrintShipment()
    {
        Console.WriteLine("Tracking Code: " + TrackingCode);
        Console.WriteLine("Description: " + Description);
        Console.WriteLine("Weight: " + Weight);
        Console.WriteLine("Delivery Fee: " + DeliveryFee);
        Console.WriteLine("Destination: " + Destination.GetFullAddress());
        Console.WriteLine("Estimated Cost: " + EstimatedCost);
    }

}

//question5

public struct DeliveryCenter
{
    // Private array to store 10 shipments
    private Shipment[] shipments;

    // Constructor
    public DeliveryCenter()
    {
        shipments = new Shipment[10];
    }

    // First Indexer: Integer
    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < 10)
                return shipments[index];

            return default;
        }

        set
        {
            if (index >= 0 && index < 10)
                shipments[index] = value;
        }
    }

    // Second Indexer: String
    public Shipment this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < 10; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    return shipments[i];
                }
            }

            return default;
        }
    }

    // AddShipment Method
    public bool AddShipment(Shipment shipment)
    {
        for (int i = 0; i < 10; i++)
        {
            if (string.IsNullOrWhiteSpace(shipments[i].TrackingCode))
            {
                shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }
}


//public struct DeliveryAddress
//{
//    public string City;
//    public string Street;
//    public int BuildingNumber;

//    public DeliveryAddress(string city, string street, int buildingNumber)
//    {
//        City = city;
//        Street = street;
//        BuildingNumber = buildingNumber;
//    }

//    public string GetFullAddress()
//    {
//        return BuildingNumber + ", " + Street + ", " + City;
//    }
//}
//public struct Shipment
//{
//    // Private Fields
//    private string trackingCode;
//    private string description;
//    private double weight;
//    private decimal deliveryFee;

//    // Destination Property
//    public DeliveryAddress Destination { get; set; }

//    // TrackingCode: Read Only
//    public string TrackingCode
//    {
//        get { return trackingCode; }
//    }

//    // Description: Read and Write with Validation
//    public string Description
//    {
//        get { return description; }
//        set
//        {
//            if (!string.IsNullOrWhiteSpace(value))
//            {
//                description = value;
//            }
//        }
//    }

//    // Weight: Read and Write with Validation
//    public double Weight
//    {
//        get { return weight; }
//        set
//        {
//            if (value > 0)
//            {
//                weight = value;
//            }
//        }
//    }

//    // DeliveryFee: Public Get, Private Set
//    public decimal DeliveryFee
//    {
//        get { return deliveryFee; }
//        private set
//        {
//            if (value > 0)
//            {
//                deliveryFee = value;
//            }
//        }
//    }

//    // EstimatedCost: Calculated Property
//    public decimal EstimatedCost
//    {
//        get
//        {
//            return DeliveryFee + ((decimal)Weight * 5);
//        }
//    }

//    // Constructor
//    public Shipment(string trackingCode, string description,
//                    double weight, decimal deliveryFee,
//                    DeliveryAddress destination)
//    {
//        this.trackingCode = "";
//        this.description = "";
//        this.weight = 0;
//        this.deliveryFee = 0;

//        this.Destination = destination;

//        if (!string.IsNullOrWhiteSpace(trackingCode))
//        {
//            this.trackingCode = trackingCode;
//        }

//        Description = description;
//        Weight = weight;
//        DeliveryFee = deliveryFee;
//    }
//}
namespace C50_GSat_OOP01

{
    internal class Program
    {
        //public struct Shipment
        //{
        //    private string description;
        //    private double weight;
        //    private decimal deliveryFee;

        //    public string Description
        //    {
        //        get { return description; }
        //        set { description = value; }
        //    }

        //    public double Weight
        //    {
        //        get { return weight; }
        //        set
        //        {
        //            if (value >= 0)
        //                weight = value;
        //        }
        //    }

        //    public decimal DeliveryFee
        //    {
        //        get { return deliveryFee; }
        //        set
        //        {
        //            if (value >= 0)
        //                deliveryFee = value;
        //        }
        //    }
        //}
        static void Main(string[] args)
        {
            #region question1
            // a) DeliveryAddress(struct)

            //struct is a Value Type.

            //When a DeliveryAddress variable is copied into another variable, a separate copy of the data is created.
            //- Modifying the copied variable does NOT affect the original variable.
            //- Each variable has its own independent values.

            //b) Customer(class)

            //class is a Reference Type.

            //When a Customer variable is copied into another variable, the reference(address) is copied, not the object itself.
            //- Both variables point to the same object in memory.
            //- Modifying the object's properties through one variable affects what the other variable sees.
            #endregion

            #region question2
            //  a) Identify at least three problems with this design.
            //1.All fields are public: Anyone can directly access and modify the fields.
            //2. No data validation: Invalid values can be assigned, مثل وزن سالب أو رسوم توصيل سالبة.
            //3. No control over data modification: The class cannot control how its data is changed, which may lead to inconsistent data.

            //b) How can private fields and public properties improve this design?


            #endregion

            #region question3
            // Create first variable
            //DeliveryAddress address1 =
            //    new DeliveryAddress("Gaziantep", "Ataturk Street", 15);

            //// Copy address1 into address2
            //DeliveryAddress address2 = address1;

            //// Modify the copy
            //address2.City = "Istanbul";
            //address2.Street = "Taksim Street";
            //address2.BuildingNumber = 25;

            //// Print both addresses
            //Console.WriteLine("Original Address:");
            //Console.WriteLine(address1.GetFullAddress());

            //Console.WriteLine("Copied Address:");
            //Console.WriteLine(address2.GetFullAddress());
            #endregion

            #region part2-2
            //// Create DeliveryAddress
            //DeliveryAddress address1 = new DeliveryAddress(
            //    "Gaziantep", "Ataturk Street", 15
            //);

            //// Copy the struct
            //DeliveryAddress address2 = address1;

            //// Modify the copy
            //address2.City = "Istanbul";

            //// Print both addresses
            //Console.WriteLine("Original Address:");
            //Console.WriteLine(address1.GetFullAddress());

            //Console.WriteLine("Copied Address:");
            //Console.WriteLine(address2.GetFullAddress());


            //// Create Shipment
            //Shipment shipment1 = new Shipment(
            //    "TR123",
            //    "Electronic Products",
            //    10,
            //    20,
            //    address1
            //);

            //// Print Shipment Information
            //Console.WriteLine("\n--- Shipment Information ---");

            //Console.WriteLine("Tracking Code: " + shipment1.TrackingCode);

            //Console.WriteLine("Description: " + shipment1.Description);

            //Console.WriteLine("Weight: " + shipment1.Weight);

            //Console.WriteLine("Delivery Fee: " + shipment1.DeliveryFee);

            //Console.WriteLine("Destination: " +
            //                  shipment1.Destination.GetFullAddress());

            //Console.WriteLine("Estimated Cost: " + shipment1.EstimatedCost);



            #endregion

            #region part2-2-2
            //            Shipment shipment1 = new Shipment("TR123");


            //            DeliveryAddress address = new DeliveryAddress(
            //    "Gaziantep",
            //    "Ataturk Street",
            //    15
            //);

            //            Shipment shipment2 = new Shipment(
            //                "TR456",
            //                "Books",
            //                10,
            //                20m,
            //                address
            //            );

            #endregion

            #region part2-2-3
            //DeliveryAddress address = new DeliveryAddress(
            //  "Gaziantep", "Ataturk Street", 15
            //  );

            //Shipment shipment = new Shipment(
            //    "TR123", "Books", 10, 20m, address
            //);

            //// Update Delivery Fee
            //shipment.UpdateDeliveryFee(30m);

            //// Print Shipment
            //shipment.PrintShipment();
            #endregion

            #region question5
            // Create Address
            //DeliveryAddress address = new DeliveryAddress(
            //    "Gaziantep", "Ataturk Street", 15
            //);

            //// Create Shipments
            //Shipment s1 = new Shipment("TR123");

            //Shipment s2 = new Shipment(
            //    "TR456",
            //    "Books",
            //    10,
            //    20m,
            //    address
            //);

            //// Create DeliveryCenter
            //DeliveryCenter center = new DeliveryCenter();

            //// Add Shipments
            //Console.WriteLine(center.AddShipment(s1));
            //Console.WriteLine(center.AddShipment(s2));

            //// Integer Indexer
            //Shipment result1 = center[0];

            //Console.WriteLine("\nShipment at index 0:");
            //result1.PrintShipment();

            //// String Indexer
            //Shipment result2 = center["TR456"];

            //Console.WriteLine("\nSearch by Tracking Code:");
            //result2.PrintShipment();

            //// Replace shipment at index 0
            //center[0] = s2;

            //Console.WriteLine("\nAfter replacing:");
            //center[0].PrintShipment();


            #endregion

            #region question6

                // a) Create DeliveryCenter
                DeliveryCenter center = new DeliveryCenter();

                // b) Read data for three shipments
                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine("\nEnter Shipment " + (i + 1) + " Information:");

                    Console.Write("Tracking Code: ");
                    string trackingCode = Console.ReadLine();

                    Console.Write("Description: ");
                    string description = Console.ReadLine();

                    Console.Write("Weight: ");
                    double weight = double.Parse(Console.ReadLine());

                    Console.Write("Delivery Fee: ");
                    decimal deliveryFee = decimal.Parse(Console.ReadLine());

                    Console.Write("City: ");
                    string city = Console.ReadLine();

                    Console.Write("Street: ");
                    string street = Console.ReadLine();

                    Console.Write("Building Number: ");
                    int buildingNumber = int.Parse(Console.ReadLine());

                    // Create DeliveryAddress
                    DeliveryAddress address = new DeliveryAddress(
                        city, street, buildingNumber
                    );

                    // c) Create Shipment
                    Shipment shipment = new Shipment(
                        trackingCode,
                        description,
                        weight,
                        deliveryFee,
                        address
                    );

                    // Add Shipment to DeliveryCenter
                    bool added = center.AddShipment(shipment);

                    if (added)
                        Console.WriteLine("Shipment added successfully!");
                    else
                        Console.WriteLine("Delivery Center is full!");
                }

                // d) Print three shipments using integer indexer
                Console.WriteLine("\n===== ALL SHIPMENTS =====");

                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine("\nShipment " + (i + 1));
                    center[i].PrintShipment();
                }

                // e) Ask user for tracking code
                Console.Write("\nEnter Tracking Code to search: ");
                string searchCode = Console.ReadLine();

                // f) Search using string indexer
                Shipment found = center[searchCode];

                // g) Print if found
                if (!string.IsNullOrWhiteSpace(found.TrackingCode))
                {
                    Console.WriteLine("\nShipment Found:");
                    found.PrintShipment();
                }
                else
                {
                    Console.WriteLine("Shipment not found.");
                }

                // h) Demonstrate DeliveryAddress copy behavior
                Console.WriteLine("\n===== STRUCT COPY DEMONSTRATION =====");

                DeliveryAddress address1 = new DeliveryAddress(
                    "Gaziantep", "Ataturk Street", 15
                );

                // Copy address1 into address2
                DeliveryAddress address2 = address1;

                // Modify the copy
                address2.City = "Istanbul";
                address2.Street = "Taksim Street";
                address2.BuildingNumber = 25;

                // Print original
                Console.WriteLine("\nOriginal Address:");
                Console.WriteLine(address1.GetFullAddress());

                // Print copy
                Console.WriteLine("\nCopied Address:");
                Console.WriteLine(address2.GetFullAddress());
        

            #endregion
    }
}
}
