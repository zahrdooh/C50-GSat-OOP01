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
            DeliveryAddress address1 =
                new DeliveryAddress("Gaziantep", "Ataturk Street", 15);

            // Copy address1 into address2
            DeliveryAddress address2 = address1;

            // Modify the copy
            address2.City = "Istanbul";
            address2.Street = "Taksim Street";
            address2.BuildingNumber = 25;

            // Print both addresses
            Console.WriteLine("Original Address:");
            Console.WriteLine(address1.GetFullAddress());

            Console.WriteLine("Copied Address:");
            Console.WriteLine(address2.GetFullAddress());
            #endregion

        }
    }
}
