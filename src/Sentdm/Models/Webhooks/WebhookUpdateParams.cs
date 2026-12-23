using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Webhooks;

/// <summary>
/// Updates an existing webhook for the authenticated customer. sender_profile, retry_count
/// and timeout_seconds are accepted and ignored: a webhook reaches sender profiles
/// through is_inheritable, and deliveries are retried on a fixed schedule.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class WebhookUpdateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();public IReadOnlyDictionary<string, JsonElement> RawBodyData {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? ID { get; init; }

    public string? DisplayName {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>(
                "display_name"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawBodyData.Set("display_name", value);
        }
    }

    public string? EndpointUrl {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>(
                "endpoint_url"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawBodyData.Set("endpoint_url", value);
        }
    }

    /// <summary>
    /// Keys must be recognized customer event parents. Values are subtype lists.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>>? EventFilters {
        get {
            this._rawBodyData.Freeze();
            var value = this._rawBodyData.GetNullableClass<FrozenDictionary<string, ImmutableArray<string>>>(
                "event_filters"
            );
            if (value == null) {
                return null;
            }

            return FrozenDictionary.ToFrozenDictionary(value, entry => entry.Key, ( entry )=>(IReadOnlyList<string>)entry.Value);
        }
        init {
            this._rawBodyData.Set<FrozenDictionary<string, ImmutableArray<string>>?>(
                "event_filters",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value, entry => entry.Key, ( entry )=>ImmutableArray.ToImmutableArray(entry.Value))
            );
        }
    }

    public IReadOnlyList<ApiEnum<string, WebhookUpdateParamsEventType>>? EventTypes {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<ApiEnum<string, WebhookUpdateParamsEventType>>>(
                "event_types"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawBodyData.Set<ImmutableArray<ApiEnum<string, WebhookUpdateParamsEventType>>?>(
                "event_types",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Makes this webhook inheritable by the organization's sender profiles (see
    /// create), or stops it being inheritable. Omit or pass null to keep it as it
    /// is. Only a version 2 webhook can be inheritable, and never an agent's.
    /// </summary>
    public bool? IsInheritable {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>(
                "is_inheritable"
            );
        }
        init { this._rawBodyData.Set("is_inheritable", value); }
    }

    public int? RetryCount {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<int>(
                "retry_count"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawBodyData.Set("retry_count", value);
        }
    }

    /// <summary>
    /// Set to true to simulate this change. Validation can read live data. Rate limits
    /// and replay handling still apply.
    /// </summary>
    public bool? Sandbox {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>(
                "sandbox"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawBodyData.Set("sandbox", value);
        }
    }

    /// <summary>
    /// Accepted and ignored. A version 1 webhook keeps the sender profile selection
    /// and the copies it already has, and other changes to it are still copied onto
    /// them. To reach sender profiles, set is_inheritable.
    /// </summary>
    public WebhookUpdateParamsSenderProfile? SenderProfile {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<WebhookUpdateParamsSenderProfile>(
                "sender_profile"
            );
        }
        init { this._rawBodyData.Set("sender_profile", value); }
    }

    public int? TimeoutSeconds {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<int>(
                "timeout_seconds"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawBodyData.Set("timeout_seconds", value);
        }
    }

    public string? IdempotencyKey {
        get {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableClass<string>(
                "Idempotency-Key"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawHeaderData.Set("Idempotency-Key", value);
        }
    }

    public string? XProfileID {
        get {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableClass<string>(
                "x-profile-id"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawHeaderData.Set("x-profile-id", value);
        }
    }

    public WebhookUpdateParams ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public WebhookUpdateParams (WebhookUpdateParams webhookUpdateParams) : base(
        webhookUpdateParams
    )
    {
        this.ID = webhookUpdateParams.ID;

        this._rawBodyData = new(webhookUpdateParams._rawBodyData);
    }
    #pragma warning restore CS8618

    public WebhookUpdateParams (
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    WebhookUpdateParams (
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string id
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.ID = id;
    }
    #pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static WebhookUpdateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string id
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            id
        ) ;
    }

    public override string ToString()
    =>JsonSerializer.Serialize(FriendlyJsonPrinter.PrintValue(new Dictionary<string, JsonElement>(

    )
    {
        ["ID"] = JsonSerializer.SerializeToElement(this.ID),
        ["HeaderData"] = FriendlyJsonPrinter.PrintValue(JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())),
        ["QueryData"] = FriendlyJsonPrinter.PrintValue(JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())),
        ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
    }), ModelBase.ToStringSerializerOptions);

    public virtual bool Equals(WebhookUpdateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.ID?.Equals(other.ID) ?? other.ID == null)&&this._rawHeaderData.Equals(other._rawHeaderData)&&this._rawQueryData.Equals(other._rawQueryData)&&this._rawBodyData.Equals(
            other._rawBodyData
        ) ;
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/') + string.Format("/v3/webhooks/{0}",
            this.ID)
        )
        {
            Query = this.QueryString(options)
        }.Uri ;
    }

    internal override HttpContent? BodyContent()
    {
        return new StringContent(
            JsonSerializer.Serialize(this.RawBodyData, ModelBase.SerializerOptions),
            Encoding.UTF8,
            "application/json"
        ) ;
    }

    internal override void AddHeadersToRequest(
        HttpRequestMessage request, ClientOptions options
    )
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    { return 0; }
}

[JsonConverter(typeof(WebhookUpdateParamsEventTypeConverter))]
public enum WebhookUpdateParamsEventType
{
    Agent, Call, Channel, Contact, Link, Message, Templates
}

sealed class WebhookUpdateParamsEventTypeConverter : JsonConverter<WebhookUpdateParamsEventType>
{
    public override WebhookUpdateParamsEventType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "agent"=>WebhookUpdateParamsEventType.Agent,
            "call"=>WebhookUpdateParamsEventType.Call,
            "channel"=>WebhookUpdateParamsEventType.Channel,
            "contact"=>WebhookUpdateParamsEventType.Contact,
            "link"=>WebhookUpdateParamsEventType.Link,
            "message"=>WebhookUpdateParamsEventType.Message,
            "templates"=>WebhookUpdateParamsEventType.Templates,
            _ =>(WebhookUpdateParamsEventType)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        WebhookUpdateParamsEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            WebhookUpdateParamsEventType.Agent=>"agent",
            WebhookUpdateParamsEventType.Call=>"call",
            WebhookUpdateParamsEventType.Channel=>"channel",
            WebhookUpdateParamsEventType.Contact=>"contact",
            WebhookUpdateParamsEventType.Link=>"link",
            WebhookUpdateParamsEventType.Message=>"message",
            WebhookUpdateParamsEventType.Templates=>"templates",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}

/// <summary>
/// Accepted and ignored. A version 1 webhook keeps the sender profile selection
/// and the copies it already has, and other changes to it are still copied onto them.
/// To reach sender profiles, set is_inheritable.
/// </summary>
[JsonConverter(typeof(WebhookUpdateParamsSenderProfileConverter))]
public record class WebhookUpdateParamsSenderProfile : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public WebhookUpdateParamsSenderProfile (
        WebhookSenderProfileConfig value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public WebhookUpdateParamsSenderProfile (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="WebhookSenderProfileConfig"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickWebhookSenderProfileConfig(out var value)) {
///     // `value` is of type `WebhookSenderProfileConfig`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickWebhookSenderProfileConfig(
        [NotNullWhen(true)] out WebhookSenderProfileConfig? value
    )
    {
        value =this.Value as WebhookSenderProfileConfig ;
        return value != null ;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="JsonElement"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickJsonElement(out var value)) {
///     // `value` is of type `JsonElement`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickJsonElement([NotNullWhen(true)] out JsonElement? value)
    {
        value =this.Value as JsonElement? ;
        return value != null ;
    }

    /// <summary>
/// Calls the function parameter corresponding to the variant the instance was constructed with.
/// 
/// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
/// if you need your function parameters to return something.</para>
/// 
/// <exception cref="SentInvalidDataException">
/// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
/// that doesn't match any variant's expected shape).
/// </exception>
/// 
/// <example>
/// <code>
/// instance.Switch(
///     (WebhookSenderProfileConfig value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<WebhookSenderProfileConfig> webhookSenderProfileConfig,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case WebhookSenderProfileConfig value:
                webhookSenderProfileConfig(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of WebhookUpdateParamsSenderProfile");

        }
    }

    /// <summary>
/// Calls the function parameter corresponding to the variant the instance was constructed with and
/// returns its result.
/// 
/// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
/// if you don't need your function parameters to return a value.</para>
/// 
/// <exception cref="SentInvalidDataException">
/// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
/// that doesn't match any variant's expected shape).
/// </exception>
/// 
/// <example>
/// <code>
/// var result = instance.Match(
///     (WebhookSenderProfileConfig value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<WebhookSenderProfileConfig, T> webhookSenderProfileConfig,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            WebhookSenderProfileConfig value=>webhookSenderProfileConfig(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of WebhookUpdateParamsSenderProfile")
        } ;
    }

    public static implicit operator WebhookUpdateParamsSenderProfile (
        WebhookSenderProfileConfig value
    )=> new(value) ;

    public static implicit operator WebhookUpdateParamsSenderProfile (
        JsonElement value
    )=> new(value) ;

    /// <summary>
/// Validates that the instance was constructed with a known variant and that this variant is valid
/// (based on its own <c>Validate</c> method).
/// 
/// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
/// 
/// <exception cref="SentInvalidDataException">
/// Thrown when the instance does not pass validation.
/// </exception>
/// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new SentInvalidDataException("Data did not match any variant of WebhookUpdateParamsSenderProfile");
        }
        this.Switch((webhookSenderProfileConfig) => webhookSenderProfileConfig.Validate(),
        (_) => {});
    }

    public virtual bool Equals(WebhookUpdateParamsSenderProfile? other)
    =>other != null &&
    this.VariantIndex() == other.VariantIndex() &&
    JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    { return 0; }

    public override string ToString()
    =>JsonSerializer.Serialize(FriendlyJsonPrinter.PrintValue(this.Json), ModelBase.ToStringSerializerOptions);

    int VariantIndex()
    {
        return this.Value switch
        { WebhookSenderProfileConfig _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}

sealed class WebhookUpdateParamsSenderProfileConverter : JsonConverter<WebhookUpdateParamsSenderProfile?>
{
    public override WebhookUpdateParamsSenderProfile? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(
            ref reader,
            options
        );
        try
        {
            var deserialized = JsonSerializer.Deserialize<WebhookSenderProfileConfig>(element, options);
            if (deserialized != null) {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (Exception e)when( e is JsonException || e is SentInvalidDataException )
        {
            // ignore
        }

        try
        {
            return new(JsonSerializer.Deserialize<JsonElement>(element, options));
        }
        catch (Exception e)when( e is JsonException || e is SentInvalidDataException )
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        WebhookUpdateParamsSenderProfile? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}