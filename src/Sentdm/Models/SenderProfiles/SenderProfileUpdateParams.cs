using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Webhooks;

namespace Sentdm.Models.SenderProfiles;

/// <summary>
/// Changes a profile's own attributes: `name`, `short_name`, `description` and `notifications`
/// (who is emailed about the profile's events — `ORGANIZATION`, `SENDER_PROFILE`,
/// or `ORGANIZATION_AND_SENDER_PROFILE`).
///
/// <para>**Only those.** A profile's identity, its markets and its compliance each
/// have a sub-resource of their own, because each has its own validation and its
/// own external consequences — a brand change may need re-registering, a market change
/// provisions a sender. Folding them in here would give those fields two writers
/// and no way to say which one wins.</para>
///
/// <para>Supply at least one change. Omitted fields keep their values. Only `description`
/// can be cleared with `null`. A supplied `name` must be nonblank and at most 200
/// characters. `notifications` cannot be cleared. `short_name` is the SMS sender
/// ID, so a supplied value must be 3–11 characters of letters, numbers and spaces
/// with at least one letter.</para>
///
/// <para>Returns the profile as `GET /v3/sender-profiles/{id}` would, so the result
/// of the change needs no second call to see.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class SenderProfileUpdateParams : ParamsBase
{
    public JsonElement RawBodyData { get; private init; }

    public string? ID { get; init; }

    /// <summary>
    /// Changes a sender profile's own attributes.              Only the profile's
    /// own attributes. Its identity, its markets and its compliance each get a sub-resource
    /// of their own; accepting them here as well would give every one of those fields
    /// two writers with different validation, and no way to say which won.
    ///        Supply at least one change. Omitted fields keep their values. Only
    /// description can be cleared with null. Name, short_name and notifications
    /// must have a value when supplied.
    /// </summary>
    public required Body Body {
        get {
            return WrappedJsonSerializer.GetNotNullClass<Body>(this.RawBodyData, "RawBodyData");
        }
        init { this.RawBodyData = JsonSerializer.SerializeToElement(value); }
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

    public SenderProfileUpdateParams ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public SenderProfileUpdateParams (
        SenderProfileUpdateParams senderProfileUpdateParams
    ) : base(senderProfileUpdateParams)
    {
        this.ID = senderProfileUpdateParams.ID;

        this.RawBodyData = senderProfileUpdateParams.RawBodyData;
    }
    #pragma warning restore CS8618

    public SenderProfileUpdateParams (
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        JsonElement rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.RawBodyData = rawBodyData;
    }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    SenderProfileUpdateParams (
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        JsonElement rawBodyData,
        string id
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.RawBodyData = rawBodyData;
        this.ID = id;
    }
    #pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static SenderProfileUpdateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        JsonElement rawBodyData,
        string id
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            rawBodyData,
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
        ["BodyData"] = FriendlyJsonPrinter.PrintValue(this.RawBodyData),
    }), ModelBase.ToStringSerializerOptions);

    public virtual bool Equals(SenderProfileUpdateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.ID?.Equals(other.ID) ?? other.ID == null)&&this._rawHeaderData.Equals(other._rawHeaderData)&&this._rawQueryData.Equals(other._rawQueryData)&&this.RawBodyData.Equals(
            other.RawBodyData
        ) ;
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/') + string.Format("/v3/sender-profiles/{0}",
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

/// <summary>
/// Changes a sender profile's own attributes.              Only the profile's own
/// attributes. Its identity, its markets and its compliance each get a sub-resource
/// of their own; accepting them here as well would give every one of those fields
/// two writers with different validation, and no way to say which won.
///    Supply at least one change. Omitted fields keep their values. Only description
/// can be cleared with null. Name, short_name and notifications must have a value
/// when supplied.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Body, BodyFromRaw>))]
public sealed record class Body : JsonModel
{
    /// <summary>
    /// Set to true to simulate this change. Validation can read live data. Rate limits
    /// and replay handling still apply.
    /// </summary>
    public bool? Sandbox {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>(
                "sandbox"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("sandbox", value);
        }
    }

    public string? Description {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "description"
            );
        }
        init { this._rawData.Set("description", value); }
    }

    public string? Name {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "name"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("name", value);
        }
    }

    /// <summary>
    /// Who is notified about this profile's events: ORGANIZATION, SENDER_PROFILE,
    /// or ORGANIZATION_AND_SENDER_PROFILE. Cannot be cleared — a supplied value
    /// must be one of those.
    /// </summary>
    public ApiEnum<string, SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications>? Notifications {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications>>(
                "notifications"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("notifications", value);
        }
    }

    public string? ShortName {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "short_name"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("short_name", value);
        }
    }

    public static implicit operator MutationRequest (Body body)=> new() {
        Sandbox = body.Sandbox
    } ;

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Sandbox;
        _ = this.Description;
        _ = this.Name;
        this.Notifications?.Validate();
        _ = this.ShortName;
    }

    public Body ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public Body (Body body) : base(body)
    {  }
    #pragma warning restore CS8618

    public Body (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    Body (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="BodyFromRaw.FromRawUnchecked"/>
    public static Body FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class BodyFromRaw : IFromRawJson<Body>
{
    /// <inheritdoc/>
    public Body FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>Body.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(IntersectionMember1Converter))]
public record class IntersectionMember1 : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public IntersectionMember1 (JsonElement element)
    {
        this._element = element;
        this.Value = element;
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
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="JsonElement"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickJsonElement1(out var value)) {
///     // `value` is of type `JsonElement`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickJsonElement1([NotNullWhen(true)] out JsonElement? value)
    {
        value =this.Value as JsonElement? ;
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
/// if (instance.TryPickJsonElement2(out var value)) {
///     // `value` is of type `JsonElement`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickJsonElement2([NotNullWhen(true)] out JsonElement? value)
    {
        value =this.Value as JsonElement? ;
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
/// if (instance.TryPickJsonElement3(out var value)) {
///     // `value` is of type `JsonElement`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickJsonElement3([NotNullWhen(true)] out JsonElement? value)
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
///     (JsonElement value) =&gt; {...},
///     (JsonElement value) =&gt; {...},
///     (JsonElement value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<JsonElement> jsonElement,
        Action<JsonElement> jsonElement1,
        Action<JsonElement> jsonElement2,
        Action<JsonElement> jsonElement3
    )
    {
        switch (this.Value)
        {
            case JsonElement value:
                jsonElement(value);
                break;
            case JsonElement value:
                jsonElement1(value);
                break;
            case JsonElement value:
                jsonElement2(value);
                break;
            case JsonElement value:
                jsonElement3(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of IntersectionMember1");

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
///     (JsonElement value) =&gt; {...},
///     (JsonElement value) =&gt; {...},
///     (JsonElement value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<JsonElement, T> jsonElement,
        Func<JsonElement, T> jsonElement1,
        Func<JsonElement, T> jsonElement2,
        Func<JsonElement, T> jsonElement3
    )
    {
        return this.Value switch
        {
            JsonElement value=>jsonElement(value),
            JsonElement value=>jsonElement1(value),
            JsonElement value=>jsonElement2(value),
            JsonElement value=>jsonElement3(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of IntersectionMember1")
        } ;
    }

    public static implicit operator IntersectionMember1 (
        JsonElement value
    )=> new(value) ;

    public static implicit operator IntersectionMember1 (
        JsonElement value
    )=> new(value) ;

    public static implicit operator IntersectionMember1 (
        JsonElement value
    )=> new(value) ;

    public static implicit operator IntersectionMember1 (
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
            throw new SentInvalidDataException("Data did not match any variant of IntersectionMember1");
        }
    }

    public virtual bool Equals(IntersectionMember1? other)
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
        {
            JsonElement _=>0,
            JsonElement _=>1,
            JsonElement _=>2,
            JsonElement _=>3,
            _ =>-1
        } ;
    }
}

sealed class IntersectionMember1Converter : JsonConverter<IntersectionMember1>
{
    public override IntersectionMember1? Read(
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
            return new(JsonSerializer.Deserialize<JsonElement>(element, options));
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

        try
        {
            return new(JsonSerializer.Deserialize<JsonElement>(element, options));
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
        IntersectionMember1 value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value.Json, options); }
}

/// <summary>
/// Changes a sender profile's own attributes.              Only the profile's own
/// attributes. Its identity, its markets and its compliance each get a sub-resource
/// of their own; accepting them here as well would give every one of those fields
/// two writers with different validation, and no way to say which won.
///    Supply at least one change. Omitted fields keep their values. Only description
/// can be cleared with null. Name, short_name and notifications must have a value
/// when supplied.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties, SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesFromRaw>))]
public sealed record class SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties : JsonModel
{
    public string? Description {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "description"
            );
        }
        init { this._rawData.Set("description", value); }
    }

    public string? Name {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "name"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("name", value);
        }
    }

    /// <summary>
    /// Who is notified about this profile's events: ORGANIZATION, SENDER_PROFILE,
    /// or ORGANIZATION_AND_SENDER_PROFILE. Cannot be cleared — a supplied value
    /// must be one of those.
    /// </summary>
    public ApiEnum<string, SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications>? Notifications {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications>>(
                "notifications"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("notifications", value);
        }
    }

    public string? ShortName {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "short_name"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("short_name", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Description;
        _ = this.Name;
        this.Notifications?.Validate();
        _ = this.ShortName;
    }

    public SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties (

    )
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties (
        SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties sentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties
    ) : base(
        sentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties
    )
    {  }
    #pragma warning restore CS8618

    public SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties (
        FrozenDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesFromRaw.FromRawUnchecked"/>
    public static SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesFromRaw : IFromRawJson<SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties>
{
    /// <inheritdoc/>
    public SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// Who is notified about this profile's events: ORGANIZATION, SENDER_PROFILE, or
/// ORGANIZATION_AND_SENDER_PROFILE. Cannot be cleared — a supplied value must be
/// one of those.
/// </summary>
[JsonConverter(typeof(SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotificationsConverter))]
public enum SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications
{
    Organization, SenderProfile, OrganizationAndSenderProfile
}

sealed class SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotificationsConverter : JsonConverter<SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications>
{
    public override SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "ORGANIZATION"=>SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,
            "SENDER_PROFILE"=>SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.SenderProfile,
            "ORGANIZATION_AND_SENDER_PROFILE"=>SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.OrganizationAndSenderProfile,
            _ =>(SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization=>"ORGANIZATION",
            SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.SenderProfile=>"SENDER_PROFILE",
            SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.OrganizationAndSenderProfile=>"ORGANIZATION_AND_SENDER_PROFILE",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}