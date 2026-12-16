using System.Threading.Tasks;

namespace STEMApp.Application.Interfaces
{
    public record GatewayOrder(string OrderId);

    /// <summary>
    /// Everything provider-specific lives behind this interface, so the service and controller
    /// are identical in testing (FakePaymentGateway) and production (RazorpayGateway).
    /// </summary>
    public interface IPaymentGateway
    {
        string Provider { get; }

        /// <summary>Public key id the frontend needs to open checkout. Never the secret.</summary>
        string PublicKey { get; }

        Task<GatewayOrder> CreateOrderAsync(long amountInSmallestUnit, string currency, string receipt);

        bool VerifyPaymentSignature(string orderId, string paymentId, string signature);

        bool VerifyWebhookSignature(string rawBody, string signature);
    }
}