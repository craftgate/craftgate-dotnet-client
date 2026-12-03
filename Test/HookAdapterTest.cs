using Craftgate;
using Craftgate.Adapter;
using Craftgate.Model;
using Craftgate.Request.Common;
using Craftgate.Request.Dto;
using NUnit.Framework;

namespace Test
{
    public class HookAdapterTest
    {
        private const string MerchantHookKey = "Aoh7tReTybO6wOjBmOJFFsOR53SBojEp";
        private const string ValidSignature = "0wRB5XqWJxwwPbn5Z9TcbHh8EGYFufSYTsRMB74N094=";

        private readonly HookAdapter _hookAdapter =
            new CraftgateClient("api-key", "secret-key", "https://example.invalid").Hook();

        private static WebhookData WebhookData()
        {
            return new WebhookData
            {
                EventType = WebhookEventType.API_VERIFY_AND_AUTH,
                EventTimestamp = 1661521221L,
                Status = WebhookStatus.SUCCESS,
                PayloadId = "584"
            };
        }

        [Test]
        public void Should_Verify_Valid_Signature()
        {
            Assert.IsTrue(_hookAdapter.IsWebhookVerified(MerchantHookKey, ValidSignature, WebhookData()));
        }

        [Test]
        public void Should_Reject_Invalid_Signature()
        {
            Assert.IsFalse(_hookAdapter.IsWebhookVerified(MerchantHookKey, "0wRB5XqWJxwwPbn5Z9TcbHh8EGYFufSYTsRMB74N095=", WebhookData()));
            Assert.IsFalse(_hookAdapter.IsWebhookVerified(MerchantHookKey, "", WebhookData()));
            Assert.IsFalse(_hookAdapter.IsWebhookVerified(MerchantHookKey, ValidSignature.Substring(1), WebhookData()));
            Assert.IsFalse(_hookAdapter.IsWebhookVerified(MerchantHookKey, ValidSignature + "A", WebhookData()));
        }

        [Test]
        public void Should_Reject_Missing_Arguments()
        {
            Assert.IsFalse(_hookAdapter.IsWebhookVerified(null, ValidSignature, WebhookData()));
            Assert.IsFalse(_hookAdapter.IsWebhookVerified(MerchantHookKey, null, WebhookData()));
            Assert.IsFalse(_hookAdapter.IsWebhookVerified(MerchantHookKey, ValidSignature, null));
        }

        [Test]
        public void Constant_Time_Equals_Should_Compare_Strings()
        {
            Assert.IsTrue(HashGenerator.ConstantTimeEquals("abc", "abc"));
            Assert.IsFalse(HashGenerator.ConstantTimeEquals("abc", "abd"));
            Assert.IsFalse(HashGenerator.ConstantTimeEquals("abc", "ab"));
            Assert.IsFalse(HashGenerator.ConstantTimeEquals("abc", "abcd"));
            Assert.IsFalse(HashGenerator.ConstantTimeEquals("abc", null));
        }
    }
}
