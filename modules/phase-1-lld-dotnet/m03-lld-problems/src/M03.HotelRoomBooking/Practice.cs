// users should search for hotels by city sorted by distance
// users should select a hotel, pick up to 5 rooms, reserve them for 10 minutes
// users should be able to make a payment using credit card, apple pay

// non functional
// no duplicate bookings, no duplicate payments, post expiry rooms should be set back to available

using System.Diagnostics;

public class Solution
{
    private object _object = new object();
    List<Hotel> SearchHotels(string city)
    {
        return hotels[city].ForEach(h => h.Rooms.Where(r => r.Status != "OnHold")).ToList();
    }
    Reservation ReserveRooms(int userId, int hotelId, List<RoomReservattion> roomReservattions)
    {
        var reservation = new Reservation()
        {
            UserId = userId,
            HotelId = hotelId,
            RoomReservattions = new List<RoomReservattion>()
            {
                roomReservattions
            },
            Expiry = DateTime.Now.AddMinutes(10)
        };
        lock(_object)
        {
            reservations[reservation.Key] = reservation;
            var hotel = hotelByKey[hotelId];
            foreach(var room in roomReservattions)
            {
                var existingRoom = hotel.Rooms.First(r => r.Key == room.RoomId);
                existingRoom.Status = "OnHold";
            }
            hotelByKey[hotelId] = hotel;
        }
        return reservation;
    }

    Transaction MakePayment(Guid transactionId, int userId, int reservationId, long amount, string paymentProvider)
    {
        // this should first create a transaction entity of status in progress, once succesful update the status and mark the rooms as not available
        // upon failures, check the type if it's transient retry, if it's persistent, then let the users know if it's failed because of wrong details so they can retry
        // pass in this guid so no duplicate payment happens, if connection is lost to
        var transaction;

        lock(_object)
        {
            if(transactions[transactionId] !=null)
            {
                transaction = transactions[transactionId].Status = "InProgress";
            }
            else
            {
                transaction = new Transaction()
                {
                    key = transactions.Count + 1,
                    PaymentKey = transactionId,
                    Amount = amount,
                    Reservation = reservations[reservationId],
                    Status = "InProgress"
                };
            }
            transactions[transaction.Key] = transaction;
            if(transaction.Expiry > DateTime.Now)
            {
                var hotel = hotelByKey[hotelId];
                foreach(var room in roomReservattions)
                {
                    var existingRoom = hotel.Rooms.First(r => r.Key == room.RoomId);
                    existingRoom.Status = "Available";
                }
            }
            transaction.Status = "Rooms NOt Avaialble";
        }
            var httpClient = new HttpClient();
            try
            {
               var response = httpClient.PostAsync();
               if(response.IsCompletedSuccessfully)
            {
                transactions[transactionId].Status = "Success";
                return transaction;
            }
            else
            {
                if(response.Status == "Temporary")
                {
                    // retry with same guid
                    for(int i = 0; i< 3; i++)
                    {
                        var response = httpClient.PostAsync();
                        if(response.IsCompletedSuccessfully)
                        {
                            transactions[transactionId].Status = "Success";
                        return transaction;
                        }
                    }
                }
                else if(response.Status == "WrongCardNumber")
                {
                    transactions[transactionId].Status = "WrongDetails, please provide again";
                }
                else if(response.Status = "Service Unavailable")
                {
                    
                }
            }
            }
            catch(Exception ex)
            {
                
            }
        
    }


    // ds to hold city and it's hotels
    public Dictionary<string, List<Hotel> > hotels = new Dictionary<string, List<Hotel>>();
    public Dictionary<int, Hotel> hotelByKey = new Dictionary<int, Hotel>();
    // ds to hold reservattion
    public Dictionary<int, Reservation> reservations = new Dictionary<int, Reservation>();
    // ds to hold transactions
    public Dictionary<Guid,Transaction> transactions = new Dictionary<Guid, Transaction>();
    public class Hotel
    {
        public int key {get;set;}
        public string Address {get;set;}
        public Location Location {get;set;}
        public string City {get;set;}
        public int FloorId {get;set;}
        public List<Room> Rooms {get;set;}

    }
    public class Location
    {
        public int Latitude {get;set;}
        public int Longitude {get;set;}
    }
    public class Room
    {
        public int Key {get;set;}
        public int RoomNumber {get;set;}
        public string RoomType {get;set;}
        public int Count {get;set;}
        public long Amount {get;set;}
        public string Status {get;set;}
    }

    public class Reservation
    {
        public int Key {get;set;}
        public int UserId {get;set;}
        public int HotelId {get;set;}
        public List<RoomReservattion> RoomReservattions {get;set;}
        public DateTime Expiry {get;set;}
    }
    public class RoomReservattion
    {
        public int RoomId {get;set;}
        public DateTime FromDateTime {get;set;}
        public DateTime ToDateTime {get;set;}
    }
    public class Transaction
    {
        public int key {get;set;}
        public int UserId {get;set;}
        public long Amount {get;set;}
        public Guid PaymentKey {get;set;}
        public Reservation Reservation {get;set;}
        public string Status {get;set;}
    }
}