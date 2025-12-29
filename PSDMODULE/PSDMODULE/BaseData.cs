namespace PSDMODULE
{
    public class BaseData
    {
        //basedata class of device id and jwt

        private string? _deviceID;
        private string? _jwt;
        public string? DeviceID { get => _deviceID; set => _deviceID = value; }
        public string? Jwt { get => _jwt; set => _jwt = value; }
    }
}
