
using System;
using CourierManagement.Interfaces;

namespace CourierManagement.Models
{
    public class ExpressShipment : DomesticShipment, ITrackable, IDeliverable
    {
        // Additional properties
        public string PriorityLevel { get; set; }
        public int ExpectedDeliveryHours { get; set; }

        // Constructor
        public ExpressShipment(
            string shipmentId,
            string senderName,
            string receiverName,
            string source,
            string destination,
            double weight,
            double distance,
            string state,
            string priorityLevel,
            int expectedDeliveryHours)
            : base(
                shipmentId,
                senderName,
                receiverName,
                source,
                destination,
                weight,
                distance,
                state)
        {
            PriorityLevel = priorityLevel;
            ExpectedDeliveryHours = expectedDeliveryHours;
        }

        // Override delivery charge
        public override decimal CalculateDeliveryCharge()
        {
            return base.CalculateDeliveryCharge() + 200m;
        }

        // Override display method
        public override void DisplayShipmentDetails()
        {
            base.DisplayShipmentDetails();

            Console.WriteLine("Shipment Type          : Express");
            Console.WriteLine($"Priority Level         : {PriorityLevel}");
            Console.WriteLine($"Expected Delivery      : {ExpectedDeliveryHours} hours");
            Console.WriteLine($"Express Delivery Charge: Rs. {CalculateDeliveryCharge()}");
        }

        // ITrackable implementation
        public void TrackShipment()
        {
            Console.WriteLine($"Tracking Express Shipment: {ShipmentId}");
            Console.WriteLine($"Current Status: {DeliveryStatus}");
        }

        public string GetCurrentLocation()
        {
            return Destination;
        }

        // IDeliverable implementation
        public void DeliverShipment()
        {
            UpdateDeliveryStatus("Delivered");
            Console.WriteLine("Express shipment delivered successfully!");
        }

        public override void UpdateDeliveryStatus(string status)
        {
            base.UpdateDeliveryStatus(status);
        }
    }
}
