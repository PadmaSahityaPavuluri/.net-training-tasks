
using System;
using CourierManagement.Models;
using CourierManagement.Interfaces;
using CourierManagement.Exceptions;

namespace CourierManagement.Services
{
    public class DeliveryService
    {
        private const int DailyBookingLimit = 20;

        // =====================================
        // 1. CHECK DAILY BOOKING LIMIT
        // =====================================

        public void ValidateBookingLimit(int currentBookings)
        {
            if (currentBookings >= DailyBookingLimit)
            {
                throw new DeliveryLimitExceededException(
                    "Daily shipment booking limit exceeded."
                );
            }
        }

        // =====================================
        // 2. UPDATE SHIPMENT STATUS
        // =====================================

        public void UpdateShipmentStatus(
            Shipment shipment,
            string status)
        {
            if (shipment == null)
            {
                throw new ArgumentNullException(
                    nameof(shipment),
                    "Shipment cannot be null."
                );
            }

            string[] validStatuses =
            {
                "Booked",
                "In Transit",
                "Out for Delivery",
                "Delivered",
                "Cancelled"
            };

            bool isValid = false;

            foreach (string validStatus in validStatuses)
            {
                if (validStatus.Equals(
                    status,
                    StringComparison.OrdinalIgnoreCase))
                {
                    status = validStatus;
                    isValid = true;
                    break;
                }
            }

            if (!isValid)
            {
                throw new ArgumentException(
                    "Invalid shipment delivery status."
                );
            }

            shipment.UpdateDeliveryStatus(status);
        }

        // =====================================
        // 3. DELIVER SHIPMENT USING INTERFACE
        // =====================================

        public void CompleteDelivery(IDeliverable shipment)
        {
            if (shipment == null)
            {
                throw new ArgumentNullException(
                    nameof(shipment)
                );
            }

            shipment.DeliverShipment();
        }

        // =====================================
        // 4. CALCULATE INSURANCE
        // =====================================

        public decimal GetInsuranceCharge(IInsurable shipment)
        {
            if (shipment == null)
            {
                throw new ArgumentNullException(
                    nameof(shipment)
                );
            }

            return shipment.CalculateInsurance();
        }

        // =====================================
        // 5. DISPLAY DELIVERY INFORMATION
        // =====================================

        public void DisplayDeliveryInformation(Shipment shipment)
        {
            if (shipment == null)
            {
                throw new ArgumentNullException(
                    nameof(shipment)
                );
            }

            Console.WriteLine("\n--- DELIVERY INFORMATION ---");

            Console.WriteLine(
                $"Shipment ID: {shipment.ShipmentId}"
            );

            Console.WriteLine(
                $"Current Status: {shipment.DeliveryStatus}"
            );

            Console.WriteLine(
                $"Delivery Charge: Rs. {shipment.CalculateDeliveryCharge()}"
            );
        }
    }
}
