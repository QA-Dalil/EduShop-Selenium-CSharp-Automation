namespace EduShopTest.Data
{
    // Stores checkout inputs and the expected validation message
    internal class TestCheckout
    {
        public string TestCaseId { get; set; } = "";

        public string TestCaseName { get; set; } = "";

        public string ShippingAddress { get; set; } = "";

        public string PaymentMethod { get; set; } = GlobalConstants.PaymentMethod;

        public string ExpectedMessage { get; set; } = "";
    }
}
