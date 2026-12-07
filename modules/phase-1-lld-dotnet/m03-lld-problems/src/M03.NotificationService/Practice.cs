using System.Collections.Concurrent;
using System.Transactions;

public class NotificationServiceLLD
{
    public class Notification
    {
        public int Key{get;set;}
        public string Message {get;set;}
    }

    public class UserPreference
    {
        public int UserId {get;set;}
        public bool AllowSMS {get;set;}
        public bool AllowEmail {get;set;}
        public bool AllowPush {get;set;}
    }
    public class NotificationEvent
    {
        public int Notificationkey {get;set;}
        public string NotificationMessage {get;set;}
        public Guid MessageId {get;set;}
        public DateTime PublishDateTime {get;set;}
        public bool IsPublished {get;set;}
    }

    public class BatchNotificationEvent
    {
        public int Key {get;set;}
        public List<int> UserIds {get;set;}
        public string Message {get;set;}
        public Guid MessageId {get;set;}
        public DateTime PublishDateTime {get;set;}
        public bool IsPublished {get;set;}
    }
    public class Delivery
    {
        public int UserId {get;set;}
        public int Status {get;set;}
        public Guid NotificationId {get;set;}
        public string NotificationType {get;set;} // sms, push, email
        public int Retries {get;set;}
        public string FailureReason {get;set;}
    }

    public Dictionary<int,UserPreference> userPreferences = new Dictionary<int, UserPreference>();
    // key = (notification, channel, user); value = status ("Pending" / "Sent" / "Failed")
    public ConcurrentDictionary<(Guid notificationId, string notificationType, int userId), string> deliveries = new();
    public Dictionary< bool , Notification> notificationEvents = new Dictionary<bool , Notification>();
    public Dictionary<bool, BatchNotificationEvent> batchNotificationEvents = new Dictionary<bool, BatchNotificationEvent>();
    public List<int> userIds {get;set;}

    public class NotificationService
    {
        void PublishNotificationEvent(Notification notification)
        {
            var notificationEvent = new NotificationEvent()
            {
                Notificationkey = notification.Key,
                NotificationMessage = notification.Message,
                MessageId = new Guid(),
                PublishDateTime = DateTime.Now,
                IsPublished = false
            };
            using(var transaction = new Transaction())
            {
                notificationEvents[notificationEvent.Key] = notificationEvent;
            }
            // publish notification event

        }

        void BrokerPublish(NotificationEvent notificationEvent)
        {
            // publish this event to a broker
        }

        void OutboxService()
        {
           var notificationEvents = notificationEvents[false];
           foreach(var notificationEvent in notificationEvents)
            {
                BrokerPublish(notificationEvent);
            }
        }
    }

    public class NotificationEventHandler
    {
        void BrokerPublish(BatchNotificationEvent notificationEvent)
        {
            // publish this event to a broker
        }
         void OutboxService()
        {
           var notificationEvents = batchNotificationEvents[false];
           foreach(var notificationEvent in notificationEvents)
            {
                BrokerPublish(notificationEvent);
            }
        }
        void Handle(NotificationEvent notificationEvent)
        {
            // publising in batches
            var batchCount = userIds.Count/100;
            var tasks = new List<Task>();
            Task.WhenAll(tasks);
            for(int i = 0; i<= batchCount; i++)
            {
                var batchEvent = new BatchNotificationEvent()
                {
                    UserIds = userIds.Take(i).Skip(i),
                    Message = notificationEvent.Message,
                    MessageId = new Guid(),
                    PublishDateTime = DateTime.Now,
                    IsPublished = false
                };
                batchNotificationEvents[batchEvent.Key]
            }

        }
    }

    public class BatchEventHandler
    {
        void Handle(BatchNotificationEvent batchNotificationEvent)
        {
            // read user ids, for each user id, check preference and send notifications, 
            // keep updating the status so it can be retrieds
            foreach(int userId in batchNotificationEvent.UserIds)
            {
                var userDeliveries = new List<Delivery>();

                var userPreference = userPreferences[userId];
                if(userPreference.AllowEmail)
                {
                    var userDelivery = new Delivery();
                    userDelivery.UserId = userId;
                    userDelivery.NotificationId = batchNotificationEvent.Key;
                    userDelivery.NotificationType = "Email";
                    try{
                    var response = SendEmail();
                    if(response)
                        {
                            userDelivery.Status = "Success";
                        }
                    }
                    catch
                    {
                        // if it's transient like 503, retry similar to below
                        // if it's persistent, update the record with permanent failure and failure message
                            Timer timer = new Timer();
                            timer.ConfigureAwait(10);
                            bool response;
                        for(int i = 0; i< 3 ; i++)
                        {
                            if(!response)
                            {
                            timer.ConfigureAwait(10);
                           response  = SendEmail();
                            }
                        }
                        userDelivery.Status = "Failure";
                    }
                   userDeliveries[(batchNotificationEvent.MessageId,"SMS",userId)] = userDelivery;
                }
            }
        }

        bool SendEmail();
        bool SendSms();
        bool SendPush();

        void RetryService()
        {
            
        }
    }
}