namespace OOP_Session05
{
    public abstract partial class Shipment
    {
        private string trackingStatus = "Ready";

        public string TrackingStatus
        {
            get { return trackingStatus; }
            protected set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingStatus = value;
            }
        }

        public string GetTrackingStatus()
        {
            if (TrackingStatus == "Delivered")
                return $"Shipment {TrackingCode} has been Delivered";

            return $"Shipment {TrackingCode} is {TrackingStatus}";
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (!string.IsNullOrWhiteSpace(newStatus))
            {
                TrackingStatus = newStatus;
                OnTrackingStatusChanged(newStatus);
            }
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }
}
