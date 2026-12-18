namespace EduShopTest.Data
{
    // Stores shipping address and payment inputs for checkout
    internal class TestCheckout
    {

        public string ShippingAddress { get; set; } = "";

        public string PaymentMethod { get; set; } = GlobalConstants.PaymentMethod;
    }
}
