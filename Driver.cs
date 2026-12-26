namespace OOP_Session05
{
    public class Driver
    {
        private int driverId;
        private string fullName;
        private string phoneNumber;

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }

        public int DriverId
        {
            get { return driverId; }
            set { driverId = value; }
        }

        public string FullName
        {
            get { return fullName; }
            set { fullName = value; }
        }

        public string PhoneNumber
        {
            get { return phoneNumber; }
            set { phoneNumber = value; }
        }
    }
}
