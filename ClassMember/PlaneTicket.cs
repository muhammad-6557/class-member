using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LatihanMemberClass
{
    internal class PlaneTicket
    {
        public string Origin { get; set; }
        public string Destination { get; set; }
        public int Cost { get; set; }
        public string Currency { get; set; }

        public void PrintSummary()
        {
            Console.WriteLine("Origin: " + Origin);
            Console.WriteLine("Destination: " + Destination);
            Console.WriteLine("Cost: " + Cost);

            if (Currency == "USD")
            {
                int rupiah = Cost * 15000;
                Console.WriteLine("Convert to Rupiah: " + rupiah);
            }
            else if (Currency == "IDR")
            {
                int dollar = Cost / 15000;
                Console.WriteLine("Convert to Dollar: " + dollar);
            }

            Console.WriteLine();
        }
    }
}