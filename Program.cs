using System.Drawing;
using System.Net;

namespace C50_GSat_OOP01
{
    internal class Program
    {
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

        }
    }
}
