namespace PSDMODULE
{
    public class mfaBaseData
    {

        //basedata class of device id and jwt


        private string deviceID;
        private string _JWT;
        public string DeviceID { get => deviceID; set => deviceID = value; }
        public string JWT { get => _JWT; set => _JWT = value; }

    }
}

