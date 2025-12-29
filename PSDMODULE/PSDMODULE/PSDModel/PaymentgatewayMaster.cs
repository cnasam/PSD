
namespace PSDMODULE.PSDModel
{
    public partial class PaymentgatewayMaster 
    {
        //partial class of PaymentgatewayMaster
        public string UserType { get; set; } = null!;

        public string PaymentgatewayName { get; set; } = null!;

        public string ProviderId { get; set; } = null!;

        public string PaymentgatewayType { get; set; } = null!;

        public string PaymentType { get; set; } = null!;

        public string? CommissionFlat { get; set; }

        public decimal? PaymentgatewayCommission { get; set; }

        public string? ComissionflatDescription { get; set; }

        public int? ModuleId { get; set; }

        public string? Functionality { get; set; }
    }
}
