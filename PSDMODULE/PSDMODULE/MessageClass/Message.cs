using MACOM.Contracts.Alerts;
using MACOM.Integrations;
namespace PSDMODULE.MessageClass
{
    public class Message
    {
        public void SendSms(string Subject, int firmid, int branchid, string documentid, int moduleid, string customerid, string sender, string to, string message)
        {
            // Send sms function to send details through customer via whatspp or kalerya.
            string _clientID = Guid.NewGuid().ToString();


            NotificationClient _notificationClient = new NotificationClient(_clientID, Environment.GetEnvironmentVariable("GCS_PROJECT_ID"));
          
                long timestamp = DateTime.UtcNow.Ticks;
                int _OTPNo = (int)(timestamp % 900000) + 100000;
              

           

            NotificationRequest _notificationRequest = new NotificationRequest();


            _notificationRequest.From = "MABEN SD";

            _notificationRequest.MessageId = _OTPNo;//Unique No

            _notificationRequest.MessageType = "SMS";

            _notificationRequest.MessageDate = DateTime.Now;

            _notificationRequest.Status = "0";

            _notificationRequest.Subject = Subject; //"New SD Created";

            _notificationRequest.DocumentDetail.FirmId = (byte)firmid;

            _notificationRequest.DocumentDetail.BranchId = (byte)branchid;

            _notificationRequest.DocumentDetail.DocumentId = documentid;

            _notificationRequest.DocumentDetail.ModuleId = 4;

            _notificationRequest.DocumentDetail.CustomerId = customerid;

            NotificationMessage _SMS = new NotificationMessage();





            _SMS.sender = sender;

            //  _SMS.to = "7559965806";    ///////anjal testing

            _SMS.to = "8606267282";

            _SMS.message = String.Format(message, _OTPNo);

            // "Dear MABEN customer, Your OTP for KYC submition is  {0}  .Do not share this OTP with anyone- MABEN NIDHI LIMITED",


            _notificationRequest.SmsBatch = new NotificationMessages();

            _notificationRequest.SmsBatch.sms.Add(_SMS);

            string transactionMessage = _notificationRequest.ToString();

            //Console.WriteLine("Send Message {0} ", transactionMessage);



            _notificationClient.PostMessage(transactionMessage);
        }


    }
}
