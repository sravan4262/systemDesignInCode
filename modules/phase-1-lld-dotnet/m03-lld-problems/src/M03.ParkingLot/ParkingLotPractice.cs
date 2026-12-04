// Functional requirements
// Users arrive at entrance
// Users will select vehicle type, collect a ticket with a spot assigned
// Users will be able to park at assigned spot
// Users should be able to exit 
// Users should be able to make a payment

// Non Functional 
// Same spot shouldn't be reserved twice
// Payment shouldn't be duplicated

using System;
using System.Collections;
using System.Net;

public class Design
{
public class ParkingLot
{
    public int Key {get;set;}
    public required string Address {get;set;}
    public required List<Floor> Floors {get;set;}
    public required List<Entrance> Entrances {get;set;}
    public required List<Exit> Exits {get;set;}

}
public class Entrance
{
    public int Key {get;set;}
    public required List<TicketingSystem> ticketingSystems {get;set;}
}
public class Exit
{
    public int Key {get;set;}
    public required List<TicketingSystem> ticketingSystems {get;set;}
}
public class PaymentSystem
{
    public int Key {get;set;}
}
public class TicketingSystem
{
    public int Key {get;set;}

}
public class Floor
{
    public int Key {get;set;}
    public required List<Spot> Spots {get;set;}
}
public class Spot
{
    public int Key {get;set;}
    public bool IsFree {get;set;}
    public SpotType spotType {get;set;}
    public int Distance {get;set;}              // queue priority, needed to put the spot back
}
public enum SpotType
{
    Truck,
    Compact,
    MotorVehicle
}

public class Reservation
{
    public int Key {get;set;}
    public required string LicensePlate {get;set;}
    public required Entrance Entrance{get;set;}
    public DateTime StartDateTime {get;set;}
    public required Spot Spot {get;set;}
    public DateTime? EndDateTime {get;set;}     // null = still parked
    public Guid? ActivePaymentKey {get;set;}    // an attempt that is in progress or unknown

}
public class Payment
{
    public int Key {get;set;}
    public required Reservation Reservation{get;set;}
    public Guid PaymentKey {get;set;}
    public required int Amount {get;set;}
    public required string PaymentStatus {get;set;}
    public required string PaymentType {get;set;} // Credit , Apple Pay, Cash
}

// get the nearest spot available, i need to know slottype, i need to know floor id, spot id
// so a dictionary with key as spot type, value as priority queue of floorid, spotid 
// dictionary for reservations, dictionary for payments
// for reservations, i need to know the reservation key, so i will use key as key, reservation entity as value
// for payments, i will use key as key, payment entity as value

         public Dictionary<SpotType,PriorityQueue<int,int>> spots = new Dictionary<SpotType, PriorityQueue<int, int>>();
            public Dictionary<int, Reservation> reservations = new Dictionary<int, Reservation>();
            public Dictionary<int, Payment> payments = new Dictionary<int, Payment>(); 
            private readonly HttpClient httpClient = new HttpClient();

    public class ReservationService
        {
            public Dictionary<SpotType,PriorityQueue<int,int>> spots = new Dictionary<SpotType, PriorityQueue<int, int>>();
            public Dictionary<int, Reservation> reservations = new Dictionary<int, Reservation>();
            public Dictionary<int, Payment> payments = new Dictionary<int, Payment>(); 
           private readonly object _object = new object();

        // Same flow as AssignSpot, but check + take + save all happen inside ONE lock.
        // Returns null when the lot is full.
        public Reservation? AssignSpot2(string licensePlate, SpotType spotType, Entrance entrance)
            {
                lock (_object)
                {
                    // 1. Lot full? (TryDequeue checks and takes the nearest spot in one step)
                    var nearestAvailableSpots = spots[spotType];
                    if (!nearestAvailableSpots.TryDequeue(out int spotId, out int distance)) return null;

                    try
                    {
                        // 2. Create the reservation: key and start time are decided here, not by the caller
                        var reservation = new Reservation()
                        {
                            Key = reservations.Count + 1,   // fine while reservations are never removed
                            LicensePlate = licensePlate,
                            Entrance = entrance,
                            Spot = new Spot() { Key = spotId, spotType = spotType, Distance = distance },   // keep both, so exit frees it to the right queue
                            StartDateTime = DateTime.UtcNow
                        };

                        // 3. Save it
                        reservations[reservation.Key] = reservation;
                        return reservation;
                    }
                    catch
                    {
                        // 4. Couldn't create or save it: give the spot back
                        nearestAvailableSpots.Enqueue(spotId, distance);
                        throw;
                    }
                }
            }

        // ----- MakePayment2: two short locks, with the slow provider call in between -----
        public enum PaymentResult { InProgress, Succeeded, Declined, Unknown, NotFound, Rejected }

        public interface IPaymentProvider
        {
            // Must treat the same paymentKey as the same charge. Throws on a timeout.
            Task<bool> Charge(Guid paymentKey, int amount);   // true = paid, false = declined
        }

        private readonly Dictionary<Guid, Payment> paymentsByKey = new();   // key comes from the caller
        private const int HourlyRate = 1;

        // Timeout: call again with the SAME key. Declined: call again with a NEW key.
        public async Task<PaymentResult> MakePayment2(Guid paymentKey, int reservationId, string paymentType, IPaymentProvider provider)
            {
                Payment? payment;

                // LOCK 1: check and record the attempt
                lock (_object)
                {
                    if (!reservations.TryGetValue(reservationId, out var reservation)) return PaymentResult.NotFound;

                    if (paymentsByKey.TryGetValue(paymentKey, out payment))
                    {
                        if (payment.Reservation.Key != reservationId) return PaymentResult.Rejected;   // key belongs to another visit

                        var earlier = Enum.Parse<PaymentResult>(payment.PaymentStatus);
                        if (earlier != PaymentResult.Unknown) return earlier;   // duplicate: same answer, no new charge
                        payment.PaymentStatus = nameof(PaymentResult.InProgress);   // unknown: ask again, same key and amount
                    }
                    else
                    {
                        // Already paid, or another attempt might still succeed
                        if (reservation.EndDateTime != null || reservation.ActivePaymentKey != null) return PaymentResult.Rejected;

                        var hours = (int)Math.Ceiling((DateTime.UtcNow - reservation.StartDateTime).TotalHours);
                        payment = new Payment()
                        {
                            Key = paymentsByKey.Count + 1,
                            PaymentKey = paymentKey,
                            Reservation = reservation,
                            Amount = hours * HourlyRate,
                            PaymentStatus = nameof(PaymentResult.InProgress),
                            PaymentType = paymentType
                        };
                        paymentsByKey[paymentKey] = payment;
                        reservation.ActivePaymentKey = paymentKey;
                    }
                }

                // NO LOCK: a slow payment must not block the other gates
                PaymentResult result;
                try
                {
                    result = await provider.Charge(paymentKey, payment.Amount) ? PaymentResult.Succeeded : PaymentResult.Declined;
                }
                catch
                {
                    result = PaymentResult.Unknown;   // a timeout or error: they may have been charged
                }

                // LOCK 2: save the result; only success frees the spot
                lock (_object)
                {
                    var reservation = payment.Reservation;
                    payment.PaymentStatus = result.ToString();

                    if (result == PaymentResult.Declined) reservation.ActivePaymentKey = null;   // another card may be tried

                    if (result == PaymentResult.Succeeded)
                    {
                        reservation.ActivePaymentKey = null;
                        if (reservation.EndDateTime == null)   // free the spot only once
                        {
                            reservation.EndDateTime = DateTime.UtcNow;
                            spots[reservation.Spot.spotType].Enqueue(reservation.Spot.Key, reservation.Spot.Distance);
                        }
                    }
                }

                return result;
            }
        }

}