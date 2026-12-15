using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment6__
{
    internal class Driver
    {
        public int DriverID {  get; set; }
        public string FullName {  get; set; }
        public string PhoneNumber {  get; set; }
        public Driver (int driverId,string fullName,string phoneNumber )
        {
            DriverID = driverId;
            FullName =fullName;
            PhoneNumber=phoneNumber;
        }
    }
}
