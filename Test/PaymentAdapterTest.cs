using System.Collections.Generic;
using Craftgate;
using Craftgate.Adapter;
using NUnit.Framework;

namespace Test
{
    public class PaymentAdapterTest
    {
        private const string CallbackKey = "merchantThreeDsCallbackKeySndbox";
        private const string ValidHash = "1d3fa1e51fe7c350185c5a7f8c3ff513a991367b08c16a56f4ab9abeb738a1e1";

        private readonly PaymentAdapter _paymentAdapter =
            new CraftgateClient("api-key", "secret-key", "https://example.invalid").Payment();

        private static Dictionary<string, string> Parameters(string hash)
        {
            var parameters = new Dictionary<string, string>
            {
                {"paymentId", "5"},
                {"conversationData", "conversation-data"},
                {"conversationId", "conversation-id"},
                {"status", "SUCCESS"},
                {"completeStatus", "WAITING"}
            };
            if (hash != null)
            {
                parameters["hash"] = hash;
            }

            return parameters;
        }

        [Test]
        public void Should_Verify_Valid_3DS_Callback_Hash()
        {
            Assert.IsTrue(_paymentAdapter.Is3DSecureCallbackVerified(CallbackKey, Parameters(ValidHash)));
        }

        [Test]
        public void Should_Reject_Invalid_3DS_Callback_Hash()
        {
            Assert.IsFalse(_paymentAdapter.Is3DSecureCallbackVerified(CallbackKey, Parameters("1d3fa1e51fe7c350185c5a7f8c3ff513a991367b08c16a56f4ab9abeb738a1e2")));
            Assert.IsFalse(_paymentAdapter.Is3DSecureCallbackVerified(CallbackKey, Parameters("")));
            Assert.IsFalse(_paymentAdapter.Is3DSecureCallbackVerified(CallbackKey, Parameters(ValidHash.Substring(1))));
            Assert.IsFalse(_paymentAdapter.Is3DSecureCallbackVerified(CallbackKey, Parameters(ValidHash + "0")));
        }

        [Test]
        public void Should_Reject_Missing_3DS_Callback_Arguments()
        {
            Assert.IsFalse(_paymentAdapter.Is3DSecureCallbackVerified(CallbackKey, Parameters(null)));
            Assert.IsFalse(_paymentAdapter.Is3DSecureCallbackVerified(null, Parameters(ValidHash)));
            Assert.IsFalse(_paymentAdapter.Is3DSecureCallbackVerified(CallbackKey, null));
        }
    }
}
