using EduShopTest.AssistantMethods;
using EduShopTest.Helpers;

namespace EduShopTest.TestMethods
{
    // Verifies unique registration followed by a separate customer login
    [TestClass]
    public class RegisterTestMethod
    {
        [TestMethod]
        public void TestCustomerRegistrationAndLogin_SEL02()
        {
            var test = ReportManager.Extent.CreateTest("SEL-02 – Customer Registration and Login");
            try
            {
                var customer = CustomerAssistantMethods.RegisterCustomer(test: test);
                CustomerAssistantMethods.Login(customer, test);
                test.Pass("Unique registration and a separate login verified the same customer");
            }
            catch (Exception ex)
            {
                ReportManager.FailTest(test, ex);
                throw;
            }
        }
    }
}
