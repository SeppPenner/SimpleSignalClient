namespace SimpleSignalClient;

/// <summary>
/// A small wrapper around <c>libsignal-service-dotnet</c> to send text messages to Signal.
/// </summary>
public class SignalClient
{
    /// <summary>
    /// The account phone number in E.164 format, for example <c>+14151231234</c>.
    /// </summary>
    private readonly string userName;

    /// <summary>
    /// The account password.
    /// </summary>
    private readonly string password;

    /// <summary>
    /// The user agent sent to the Signal service.
    /// </summary>
    private readonly string userAgent;

    /// <summary>
    /// The device id, <c>1</c> for the primary device.
    /// </summary>
    private readonly int deviceId;

    /// <summary>
    /// The HTTP client used for the Signal service calls.
    /// </summary>
    private readonly HttpClient httpClient;

    /// <summary>
    /// The Signal protocol store that holds the identity and session state.
    /// </summary>
    private readonly SignalProtocolStore protocolStore;

    /// <summary>
    /// The Signal service configuration (service, CDN and contact discovery urls).
    /// </summary>
    private readonly SignalServiceConfiguration configuration;

    /// <summary>
    /// The Signal service urls.
    /// </summary>
    private readonly SignalServiceUrl[] signalServiceUrls = { new SignalServiceUrl("https://chat.signal.org") };

    /// <summary>
    /// The Signal CDN urls.
    /// </summary>
    private readonly SignalCdnUrl[] signalCdnUrls = { new SignalCdnUrl("https://cdn.signal.org") };

    /// <summary>
    /// The Signal CDN 2 urls.
    /// </summary>
    private readonly SignalCdnUrl[] signalCdn2Urls = { new SignalCdnUrl("https://cdn2.signal.org") };

    /// <summary>
    /// The Signal contact discovery urls.
    /// </summary>
    private readonly SignalContactDiscoveryUrl[] signalContactDiscoveryUrls = { new SignalContactDiscoveryUrl("https://api.directory.signal.org") };

    /// <summary>
    /// Initializes a new instance of the <see cref="SignalClient"/> class.
    /// </summary>
    /// <param name="userName">The account phone number in E.164 format.</param>
    /// <param name="password">The account password.</param>
    /// <param name="userAgent">The user agent sent to the Signal service.</param>
    public SignalClient(string userName, string password, string userAgent)
    {
        this.userName = userName;
        this.password = password;
        this.userAgent = userAgent;
        this.deviceId = 1;
        this.httpClient = new HttpClient();

        var identityKeyPair = KeyHelper.generateIdentityKeyPair();
        var registrationId = KeyHelper.generateRegistrationId(false);
        this.protocolStore = new InMemorySignalProtocolStore(identityKeyPair, registrationId);

        this.configuration = new SignalServiceConfiguration(
            this.signalServiceUrls,
            this.signalCdnUrls,
            this.signalCdn2Urls,
            this.signalContactDiscoveryUrls);
    }

    /// <summary>
    /// Sends a plain text message to the given recipient.
    /// </summary>
    /// <param name="recipientE164">The recipient phone number in E.164 format, for example <c>+14159998888</c>.</param>
    /// <param name="message">The message body to send.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous send operation.</returns>
    public async Task SendMessageAsync(string recipientE164, string message)
    {
        var messageSender = new SignalServiceMessageSender(
            this.configuration,
            (Guid?)null,
            this.userName,
            this.password,
            this.deviceId,
            this.protocolStore,
            this.userAgent,
            this.httpClient,
            false,
            false,
            null,
            null,
            null);

        var dataMessage = new SignalServiceDataMessage(DateTimeOffset.Now.ToUnixTimeMilliseconds(), message);
        var recipient = new SignalServiceAddress((Guid?)null, recipientE164);
        await messageSender.SendMessageAsync(recipient, null, dataMessage, null);
    }
}
