// users should be able to select a city, 
// users can search for either a movie or a theater within the city
// users can select a show, select seats, make a payment
// users should receive a confirmation email
// users when selected seats, they will be on hold for 10 mins, upon failure of payment or post 10 mins, they will be available
// non functional, users shouldn't be charged twice, no same seat should be reserved by multiple users, 
// searchMovie()

public class Main
{
    List<Movie> searchByCity(int cityKey)
    {
        return moviesByCity[cityKey];
    }
    List<Theater> TheatersByMovieByCity(int cityKey, int movieKey)
    {
        return theatersByMovie[(cityKey,movieKey)];
    }
    Theater TheaterDetail(int theaterKey)
    {
        return theatersByKey[theaterKey];
    }
    Show ShowByKey(int showKey)
    {
        return showsByKey[showKey].Seats.Where(s => s.SeatStatus == "Available");
    }
    private readonly object _lock = new object();
    Dictionary<Guid, Payment> paymentsByKey = new();
    public interface IPaymentProvider { Task<bool> Charge(Guid paymentKey, long amount); }

    // Hold: check ALL requested seats + mark them, both inside one lock. All or nothing.
    Reservation? MakeReservation(int userId, List<Seat> seats, int showId)
    {
        lock (_lock)
        {
            ReleaseExpiredHolds(showId); // lazy expiry: free old holds before checking

            var showSeats = showsByKey[showId].Seats
                .Where(s => seats.Any(r => r.RowId == s.RowId && r.SeatId == s.SeatId))
                .ToList();
            if (showSeats.Count != seats.Count || showSeats.Any(s => s.SeatStatus != "Available"))
                return null; // one seat taken (or doesn't exist) -> reject the whole request

            foreach (var seat in showSeats) seat.SeatStatus = "OnHold";

            int key = reservations.Count + 1;
            var reservation = new Reservation()
            {
                Key = key,
                UserKey = userId,
                ShowId = showId,
                Seats = showSeats, // the show's own seat objects, so later updates change the show
                ExpiryAt = DateTime.UtcNow.AddMinutes(10),
                Status = "Held"
            };
            reservations[key] = reservation;
            return reservation;
        }
    }

    // Call inside the lock. Only "Held" expires; "Paying" is left alone so a slow payment isn't undercut.
    void ReleaseExpiredHolds(int showId)
    {
        foreach (var r in reservations.Values.Where(r =>
                     r.ShowId == showId && r.Status == "Held" && r.ExpiryAt < DateTime.UtcNow))
        {
            r.Status = "Expired";
            foreach (var s in r.Seats) s.SeatStatus = "Available";
        }
    }

    // Payment: caller's key checked first; late payments rejected; provider called outside the lock.
    async Task<string> MakePayment(Guid paymentKey, int reservationKey, IPaymentProvider provider)
    {
        Payment payment;
        Reservation reservation;

        // LOCK 1: dedupe + validate + mark in progress
        lock (_lock)
        {
            if (!reservations.TryGetValue(reservationKey, out reservation!)) return "NotFound";

            if (paymentsByKey.TryGetValue(paymentKey, out var existing))
            {
                if (existing.PaymentStatus != "Unknown") return existing.PaymentStatus; // retry -> same answer
                payment = existing; // timed out last time -> ask again with the SAME key
            }
            else
            {
                ReleaseExpiredHolds(reservation.ShowId);
                if (reservation.Status != "Held") return "Expired"; // hold gone (or already paid)

                payment = new Payment()
                {
                    Key = paymentsByKey.Count + 1,
                    PaymentKey = paymentKey,
                    ReservationKey = reservationKey,
                    Amount = reservation.Seats.Sum(s => s.Amount),
                    PaymentStatus = "InProgress"
                };
                paymentsByKey[paymentKey] = payment;
                reservation.Status = "Paying"; // stops expiry from freeing the seats mid-payment
            }
        }

        // No lock while waiting on the provider
        string result;
        try { result = await provider.Charge(paymentKey, payment.Amount) ? "Succeeded" : "Declined"; }
        catch { result = "Unknown"; } // timeout: don't know if charged -> retry later with the same key

        // LOCK 2: save the outcome + update the seats
        lock (_lock)
        {
            payment.PaymentStatus = result;
            if (result == "Succeeded")
            {
                reservation.Status = "Confirmed";
                foreach (var s in reservation.Seats) s.SeatStatus = "Booked";
                // send confirmation email async (queue), never inside the lock
            }
            else if (result == "Declined")
            {
                reservation.Status = "Released";
                foreach (var s in reservation.Seats) s.SeatStatus = "Available";
            }
            // Unknown: seats stay held ("Paying") until a retry with the same key settles it
        }
        return result;
    }

    Dictionary<int, List<Movie>> moviesByCity;                    // select city → movies
    Dictionary<(int cityKey, int movieKey), List<Theater>> theatersByMovie; // search by movie
    Dictionary<int, Theater> theatersByKey;                         // search by theater → screens → shows
    Dictionary<int, Show> showsByKey;
    Dictionary<int, Reservation> reservations;
    Dictionary<int, Payment> payments;
    public class Theater
    {
        public int Key {get;set;}
        public string City {get;set;}
        public string Name {get;set;}
        public List<Screen> Screens {get;set;}
    }
    public class Screen
    {
        public int Key {get;set;}
        public List<Show> Shows{get;set;}
    }
    public class Movie
    {
        public int key {get;set;}
        public string Name {get;set;}
    }

    public class Show
    {
        public int Key {get;set;}
        public Movie Movie {get;set;}
        public DateTime ShowTime {get;set;}
        public List<Seat> Seats {get;set;}
    }

    public class Seat
    {
        public int RowId {get;set;}
        public int SeatId {get;set;}
        public string SeatStatus {get;set;}
        public long Amount {get;set;}
    }

    public class Reservation
    {
        public int Key {get;set;}
        public int UserKey {get;set;}
        public int ScreenId {get;set;}
        public int TheaterId {get;set;}
        public int ShowId {get;set;}
        public List<Seat> Seats {get;set;}
        public DateTime ExpiryAt {get;set;}
        public List<string> SeatsStatus {get;set;}
        public string Status {get;set;} // v2: Held / Paying / Confirmed / Released / Expired
    }

    public class Payment
    {
        public int Key {get;set;}
        public Guid PaymentKey {get;set;}
        public int ReservationKey {get;set;}
        public long Amount {get;set;}
        public string PaymentStatus {get;set;}
    }

}