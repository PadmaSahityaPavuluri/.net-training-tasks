
using System;
using Microsoft.CSharp.RuntimeBinder;
using CourierManagement.Models;
using CourierManagement.Interfaces;

namespace CourierManagement.Services
{
    public class ShipmentService
    {
        // =====================================
        // 1. EARLY BINDING - METHOD OVERLOADING
        // =====================================

        public decimal CalculateCharge(double weight)
        {
            return (decimal)weight * 50m;
        }

        public decimal CalculateCharge(double weight, double distance)
        {
            return (decimal)(weight * 50 + distance * 2);
        }

        public decimal CalculateCharge(
            double weight,
            double distance,
            decimal insuranceCharge)
        {
            return (decimal)(weight * 50 + distance * 2)
                   + insuranceCharge;
        }

        // =====================================
        // 2. NAMED TUPLE - SHIPMENT BILL
        // =====================================

        public (decimal Subtotal, decimal GSTAmount, decimal FinalAmount)
            CalculateShipmentBill(
                decimal deliveryCharge,
                decimal insuranceCharge,
                decimal customsCharge)
        {
            decimal subtotal =
                deliveryCharge + insuranceCharge + customsCharge;

            decimal gstAmount = subtotal * 0.18m;

            decimal finalAmount = subtotal + gstAmount;

            return (subtotal, gstAmount, finalAmount);
        }

        // =====================================
        // 3. TUPLE - SHIPMENT STATISTICS
        // =====================================

        public (
            int TotalShipments,
            int DeliveredShipments,
            int PendingShipments,
            int CancelledShipments
        ) GetShipmentStatistics(Shipment?[] shipments)
        {
            int total = 0;
            int delivered = 0;
            int pending = 0;
            int cancelled = 0;

            foreach (Shipment? shipment in shipments)
            {
                if (shipment == null)
                {
                    continue;
                }

                total++;

                switch (shipment.DeliveryStatus)
                {
                    case "Delivered":
                        delivered++;
                        break;

                    case "Cancelled":
                        cancelled++;
                        break;

                    default:
                        pending++;
                        break;
                }
            }

            return (total, delivered, pending, cancelled);
        }

        // =====================================
        // 4. INTERFACE REFERENCES - LOOSE COUPLING
        // =====================================

        public void TrackUsingInterface(ITrackable shipment)
        {
            shipment.TrackShipment();

            Console.WriteLine(
                "Current Location: " + shipment.GetCurrentLocation()
            );
        }

        // =====================================
        // 5. DYNAMIC TYPE
        // =====================================

        public void DisplayTrackingInformation(dynamic trackingInfo)
        {
            Console.WriteLine("\nTracking Information:");
            Console.WriteLine("Value: " + trackingInfo);

            Console.WriteLine(
                "Runtime Type: " +
                (trackingInfo == null
                    ? "null"
                    : trackingInfo.GetType().Name)
            );
        }

        // =====================================
        // 6. DYNAMIC RUNTIME BINDING ERROR
        // =====================================

        public void DemonstrateDynamicBindingError()
        {
            try
            {
                dynamic tracking = "TR1001";

                Console.WriteLine(
                    tracking.InvalidTrackingMethod()
                );
            }
            catch (RuntimeBinderException ex)
            {
                Console.WriteLine(
                    "Dynamic Binding Error Handled: " + ex.Message
                );
            }
        }

        // =====================================
        // 7. TUPLE DECONSTRUCTION
        // =====================================

        public void DisplayBill(
            decimal deliveryCharge,
            decimal insuranceCharge,
            decimal customsCharge)
        {
            var (subtotal, gst, finalAmount) =
                CalculateShipmentBill(
                    deliveryCharge,
                    insuranceCharge,
                    customsCharge
                );

            Console.WriteLine("\n========== SHIPMENT BILL ==========");
            Console.WriteLine($"Delivery Charge  : Rs. {deliveryCharge}");
            Console.WriteLine($"Insurance Charge : Rs. {insuranceCharge}");
            Console.WriteLine($"Customs Charge   : Rs. {customsCharge}");
            Console.WriteLine($"Subtotal         : Rs. {subtotal}");
            Console.WriteLine($"GST (18%)        : Rs. {gst}");
            Console.WriteLine($"Final Amount     : Rs. {finalAmount}");
        }
    }
}
