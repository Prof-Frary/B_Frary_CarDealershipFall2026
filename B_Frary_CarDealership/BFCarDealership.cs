using System;
using System.Collections.Generic;
using System.Text;

namespace B_Frary_CarDealership
{

    
    internal class BFCarDealership
    {
        // part 1
        public const string STANDARD = "Standard";
        public const string EXTRAS = "Extras";
        public const string LUXURY = "Luxury";
        public string AddOnPackage { get; set; } = STANDARD;

        public string CustomerName { get; set; }
        public decimal BaseCarPrice { get; set; }

        //part 2
        public decimal AddOnPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public static decimal StandardAddOnPrice { get; set; }
        public static decimal ExtrasAddOnPrice { get; set; } 
        public static decimal LuxuryAddOnPrice { get; set; }


        public BFCarDealership(string customerName, decimal baseCarPrice, string addOnPackage)
        {
            CustomerName = customerName;
            BaseCarPrice = baseCarPrice;
            AddOnPackage = addOnPackage;
            CalculateTotalPrice();
        }   

        public void CalculateTotalPrice()
        {
            switch (AddOnPackage)
            {
                case STANDARD:
                    AddOnPrice = StandardAddOnPrice;
                    break;
                case EXTRAS:
                    AddOnPrice = ExtrasAddOnPrice;
                    break;
                case LUXURY:
                    AddOnPrice = LuxuryAddOnPrice;
                    break;
                default:
                    AddOnPrice = 0;
                    break;
            }
            
            TotalPrice = BaseCarPrice + AddOnPrice;
        }

        public override string ToString()
        {
            return "Customer Name: " + CustomerName + "\n" +
                   "Base Car Price: " +BaseCarPrice.ToString("C") + "\n" +
                   "Add-On Package: " + AddOnPackage + "\n" +
                   "Add-On Price: " + AddOnPrice.ToString("C") + "\n" +
                   "Total Price: " + TotalPrice.ToString("C");
        }

    }
}
