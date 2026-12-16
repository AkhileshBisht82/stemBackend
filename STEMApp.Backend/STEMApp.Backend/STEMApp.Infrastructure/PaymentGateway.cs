using Microsoft.Extensions.Options;
using STEMApp.Application.Interfaces;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace STEMApp.Application.Services
{
    // ---------- Configuration (appsettings "Payments" section) ----------

    public class PaymentOptions
    {
        public string Provider { get; set; } = "Fake"; // "Fake" or "Razorpay"
        public RazorpayOptions Razorpay { get; set; } = new();
        public FakeOptions Fake { get; set; } = new();
    }

    public class RazorpayOptions
    {
        public string KeyId { get; set; } = string.Empty;
        public string KeySecret { get; set; } = string.Empty;     // keep in Key Vault / user-secrets
        public string WebhookSecret { get; set; } = string.Empty; // set in the Razorpay dashboard
    }

    public class FakeOptions
    {
        public string Secret { get; set; } = "dev-only-secret";
    }

    internal static class PaymentCrypto
    {
        public static string HmacSha256Hex(string secret, string payload)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
            return Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();
        }

        public static bool SafeEquals(string expected, string actual)
        {
            var a = Encoding.UTF8.GetBytes(expected);
            var b = Encoding.UTF8.GetBytes(actual.Trim().ToLowerInvariant());
            return CryptographicOperations.FixedTimeEquals(a, b);
        }
    }

    // ---------- Production: Razorpay ----------

    public class RazorpayGateway : IPaymentGateway
    {
        private readonly HttpClient _http;
        private readonly RazorpayOptions _options;

        public RazorpayGateway(HttpClient http, IOptions<PaymentOptions> options)
        {
            _http = http;
            _options = options.Value.Razorpay;

            _http.BaseAddress = new Uri("https://api.razorpay.com/");
            var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_options.KeyId}:{_options.KeySecret}"));
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", token);
        }

        public string Provider => "Razorpay";
        public string PublicKey => _options.KeyId;

        public async Task<GatewayOrder> CreateOrderAsync(long amountInSmallestUnit, string currency, string receipt)
        {
            var body = JsonSerializer.Serialize(new { amount = amountInSmallestUnit, currency, receipt });
            using var content = new StringContent(body, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync("v1/orders", content);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException($"Payment gateway rejected the order ({(int)response.StatusCode}).");

            using var doc = JsonDocument.Parse(json);
            return new GatewayOrder(doc.RootElement.GetProperty("id").GetString()!);
        }

        // Razorpay: HMAC_SHA256(order_id + "|" + payment_id, key_secret)
        public bool VerifyPaymentSignature(string orderId, string paymentId, string signature)
        {
            var expected = PaymentCrypto.HmacSha256Hex(_options.KeySecret, $"{orderId}|{paymentId}");
            return PaymentCrypto.SafeEquals(expected, signature);
        }

        // Razorpay webhook: HMAC_SHA256(raw body, webhook_secret) in the X-Razorpay-Signature header
        public bool VerifyWebhookSignature(string rawBody, string signature)
        {
            var expected = PaymentCrypto.HmacSha256Hex(_options.WebhookSecret, rawBody);
            return PaymentCrypto.SafeEquals(expected, signature);
        }
    }

    // ---------- Testing: no network, same signature logic ----------

    public class FakePaymentGateway : IPaymentGateway
    {
        private readonly FakeOptions _options;

        public FakePaymentGateway(IOptions<PaymentOptions> options)
        {
            _options = options.Value.Fake;
        }

        public string Provider => "Fake";
        public string PublicKey => "fake_public_key";

        public Task<GatewayOrder> CreateOrderAsync(long amountInSmallestUnit, string currency, string receipt)
            => Task.FromResult(new GatewayOrder("order_fake_" + Guid.NewGuid().ToString("N")));

        public bool VerifyPaymentSignature(string orderId, string paymentId, string signature)
            => PaymentCrypto.SafeEquals(Sign(orderId, paymentId), signature);

        public bool VerifyWebhookSignature(string rawBody, string signature)
            => PaymentCrypto.SafeEquals(PaymentCrypto.HmacSha256Hex(_options.Secret, rawBody), signature);

        /// <summary>Used by the dev-only simulate endpoint to produce a valid signature.</summary>
        public string Sign(string orderId, string paymentId)
            => PaymentCrypto.HmacSha256Hex(_options.Secret, $"{orderId}|{paymentId}");
    }
}