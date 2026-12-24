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

namespace Sentdm.Models.Channels.Voice;

/// <summary>
/// Adds voice to one of the numbers you hold, or gives you a new one. Send `number`
/// for a number that is already yours (see `GET /v3/channels`); leave it out to be
/// given a new US number, optionally in a particular `area_code`. Sending both is
/// refused. Nothing registers, so the number can carry calls as soon as this returns.
///
/// <para>A number given to you this way carries calls only: it is not on an SMS
/// campaign and cannot send messages. To call and text from the same US number,
/// get it on one of your campaigns with `POST /v3/channels/sms/US/TEN_DLC/numbers`
/// (`campaign_id`) first and, once it has a `sender_value` in `GET /v3/channels/sms/US/TEN_DLC/numbers`,
/// send it here as `number`. Turning calls on for a number you already hold leaves
/// its SMS as it was.</para>
///
/// <para>What happens on a call is decided by your `callback_url`: when a call arrives
/// on the number, or a caller presses a key on a menu, Sent POSTs a signed question
/// there and follows the answer. The response carries the `callback_secret` the
/// questions are signed with, the one time it is shown without rotating; verify a
/// question the way you verify a webhook. `POST /v3/channels/voice/{number}/test`
/// sends a test question and reports the verdict.</para>
///
/// <para>Send `agent_id` instead of `callback_url`, or with it, to have one of your
/// voice agents (`GET /v3/voice/agents`) answer calls to the number. The agent wins
/// over the callback URL for calls to the number; calls your app places from it
/// still follow your app. `routes_to` in the response says which answers, and reads
/// `agent_pending` while the number is still being moved to the agent. Calls follow
/// the move within about an hour, as the provider applies it on its own clock. While
/// numbers cannot be bound to agents, a request with `agent_id` is refused with `502`
/// before any number is obtained or anything is written; send `callback_url` instead.</para>
///
/// <para>Your first voice number becomes the line app-originated calls are placed
/// from when a voice token names no number; send `default_for_app_calls: true` to
/// give that role to another number. A number you turned off earlier is turned back
/// on, and the same number with a different `callback_url` has its URL replaced and
/// keeps its secret.</para>
///
/// <para>Read the number's settings with `GET /v3/channels/voice` and change them
/// with `PATCH /v3/channels/voice/{number}`.</para>
///
/// <para>With `sandbox: true` the request is validated and a simulated number reported
/// with `202`; nothing is written and no number is bought.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class VoiceCreateParams : ParamsBase
{
    public JsonElement RawBodyData { get; private init; }

    /// <summary>
    /// Turns phone calls on for a number: one you already hold, or a new one.
    ///           Voice is per number the way SMS is per market: each number you
    /// hold can carry calls on its own, and each has its own callback URL, where
    /// Sent asks what to do with every call on it, or a voice agent that answers
    /// calls to it. The first number you turn voice on for becomes the line app-originated
    /// calls are placed from when a voice token names no number.              Send
    /// number to add calls to a number you already hold, or leave it out to be given
    /// a new US number — optionally in a particular area_code. The two are alternatives,
    /// not a pair.
    /// </summary>
    public required Body Body
    {
        get { return WrappedJsonSerializer.GetNotNullClass<Body>(this.RawBodyData, "RawBodyData"); }
        init { this.RawBodyData = JsonSerializer.SerializeToElement(value); }
    }

    public string? IdempotencyKey
    {
        get
        {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableClass<string>("Idempotency-Key");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawHeaderData.Set("Idempotency-Key", value);
        }
    }

    public string? XProfileID
    {
        get
        {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableClass<string>("x-profile-id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawHeaderData.Set("x-profile-id", value);
        }
    }

    public VoiceCreateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VoiceCreateParams(VoiceCreateParams voiceCreateParams)
        : base(voiceCreateParams)
    {
        this.RawBodyData = voiceCreateParams.RawBodyData;
    }
#pragma warning restore CS8618

    public VoiceCreateParams(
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
    VoiceCreateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        JsonElement rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.RawBodyData = rawBodyData;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static VoiceCreateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        JsonElement rawBodyData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            rawBodyData
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this.RawBodyData),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(VoiceCreateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this.RawBodyData.Equals(other.RawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(options.BaseUrl.ToString().TrimEnd('/') + "/v3/channels/voice")
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override HttpContent? BodyContent()
    {
        return new StringContent(
            JsonSerializer.Serialize(this.RawBodyData, ModelBase.SerializerOptions),
            Encoding.UTF8,
            "application/json"
        );
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// Turns phone calls on for a number: one you already hold, or a new one.
///       Voice is per number the way SMS is per market: each number you hold can
/// carry calls on its own, and each has its own callback URL, where Sent asks what
/// to do with every call on it, or a voice agent that answers calls to it. The first
/// number you turn voice on for becomes the line app-originated calls are placed
/// from when a voice token names no number.              Send number to add calls
/// to a number you already hold, or leave it out to be given a new US number — optionally
/// in a particular area_code. The two are alternatives, not a pair.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Body, BodyFromRaw>))]
public sealed record class Body : JsonModel
{
    /// <summary>
    /// Sandbox flag - when true, the operation is simulated without side effects
    /// Useful for testing integrations without actual execution
    /// </summary>
    public bool? Sandbox
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("sandbox");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("sandbox", value);
        }
    }

    /// <summary>
    /// One of your voice agents (GET /v3/voice/agents), such as agent_9f2ab000-0000-4000-8000-000000000001,
    /// to answer calls to this number. It wins over callback_url for calls to the
    /// number, and both may be sent; calls your app places from the number still
    /// follow your app. Send it instead of callback_url for a number only an agent answers.
    /// </summary>
    public string? AgentID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("agent_id");
        }
        init { this._rawData.Set("agent_id", value); }
    }

    /// <summary>
    /// The US area code a new number should be in, as 212. Only for a request that
    /// leaves number out — sending both says two different things about which number
    /// to use, and is refused. Omit it too and the number comes from anywhere in
    /// the country.
    /// </summary>
    public string? AreaCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("area_code");
        }
        init { this._rawData.Set("area_code", value); }
    }

    /// <summary>
    /// Where Sent asks what to do with each call on this number: an absolute HTTP
    /// or HTTPS URL on a public host. A signed question is POSTed here when a call
    /// arrives or a caller presses a key, and the answer decides the call. Every
    /// question is signed with the callback_secret the response returns, the same
    /// way your webhooks are signed. Turning the number on again with a different
    /// URL replaces it and keeps the secret. Required unless agent_id is sent.
    /// </summary>
    public string? CallbackUrl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("callback_url");
        }
        init { this._rawData.Set("callback_url", value); }
    }

    /// <summary>
    /// Make this the line app-originated calls are placed from when a voice token
    /// names no number. Omit it and your first voice number takes that role; a later
    /// one leaves it where it is.
    /// </summary>
    public bool? DefaultForAppCalls
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("default_for_app_calls");
        }
        init { this._rawData.Set("default_for_app_calls", value); }
    }

    /// <summary>
    /// One of your phone numbers, in E.164 format. Leave the field out entirely to
    /// be given a new one instead; sending it empty is a refused request rather
    /// than a request for a new number. A new number carries calls only, with no
    /// SMS campaign: to call and text from one number, get it on one of your campaigns
    /// with POST /v3/channels/sms/US/TEN_DLC/numbers first and send it here once
    /// it has a sender_value.
    /// </summary>
    public string? Number
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("number");
        }
        init { this._rawData.Set("number", value); }
    }

    public static implicit operator MutationRequest(Body body) => new() { Sandbox = body.Sandbox };

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Sandbox;
        _ = this.AgentID;
        _ = this.AreaCode;
        _ = this.CallbackUrl;
        _ = this.DefaultForAppCalls;
        _ = this.Number;
    }

    public Body() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Body(Body body)
        : base(body) { }
#pragma warning restore CS8618

    public Body(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Body(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BodyFromRaw.FromRawUnchecked"/>
    public static Body FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BodyFromRaw : IFromRawJson<Body>
{
    /// <inheritdoc/>
    public Body FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Body.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(IntersectionMember1Converter))]
public record class IntersectionMember1 : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public IntersectionMember1(CallbackUrl value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public IntersectionMember1(AgentID value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public IntersectionMember1(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CallbackUrl"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCallbackUrl(out var value)) {
    ///     // `value` is of type `CallbackUrl`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCallbackUrl([NotNullWhen(true)] out CallbackUrl? value)
    {
        value = this.Value as CallbackUrl;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="AgentID"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAgentID(out var value)) {
    ///     // `value` is of type `AgentID`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAgentID([NotNullWhen(true)] out AgentID? value)
    {
        value = this.Value as AgentID;
        return value != null;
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
    ///     (CallbackUrl value) =&gt; {...},
    ///     (AgentID value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(Action<CallbackUrl> callbackUrl, Action<AgentID> agentID)
    {
        switch (this.Value)
        {
            case CallbackUrl value:
                callbackUrl(value);
                break;
            case AgentID value:
                agentID(value);
                break;
            default:
                throw new SentInvalidDataException(
                    "Data did not match any variant of IntersectionMember1"
                );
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
    ///     (CallbackUrl value) =&gt; {...},
    ///     (AgentID value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(Func<CallbackUrl, T> callbackUrl, Func<AgentID, T> agentID)
    {
        return this.Value switch
        {
            CallbackUrl value => callbackUrl(value),
            AgentID value => agentID(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of IntersectionMember1"
            ),
        };
    }

    public static implicit operator IntersectionMember1(CallbackUrl value) => new(value);

    public static implicit operator IntersectionMember1(AgentID value) => new(value);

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
            throw new SentInvalidDataException(
                "Data did not match any variant of IntersectionMember1"
            );
        }
        this.Switch((callbackUrl) => callbackUrl.Validate(), (agentID) => agentID.Validate());
    }

    public virtual bool Equals(IntersectionMember1? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            CallbackUrl _ => 0,
            AgentID _ => 1,
            _ => -1,
        };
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
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<CallbackUrl>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (Exception e) when (e is JsonException || e is SentInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<AgentID>(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (Exception e) when (e is JsonException || e is SentInvalidDataException)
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
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

[JsonConverter(typeof(JsonModelConverter<CallbackUrl, CallbackUrlFromRaw>))]
public sealed record class CallbackUrl : JsonModel
{
    public required string CallbackUrlValue
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("callback_url");
        }
        init { this._rawData.Set("callback_url", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.CallbackUrlValue;
    }

    public CallbackUrl() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CallbackUrl(CallbackUrl callbackUrl)
        : base(callbackUrl) { }
#pragma warning restore CS8618

    public CallbackUrl(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CallbackUrl(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CallbackUrlFromRaw.FromRawUnchecked"/>
    public static CallbackUrl FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CallbackUrl(string callbackUrlValue)
        : this()
    {
        this.CallbackUrlValue = callbackUrlValue;
    }
}

class CallbackUrlFromRaw : IFromRawJson<CallbackUrl>
{
    /// <inheritdoc/>
    public CallbackUrl FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CallbackUrl.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<AgentID, AgentIDFromRaw>))]
public sealed record class AgentID : JsonModel
{
    public required string AgentIDValue
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("agent_id");
        }
        init { this._rawData.Set("agent_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AgentIDValue;
    }

    public AgentID() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AgentID(AgentID agentID)
        : base(agentID) { }
#pragma warning restore CS8618

    public AgentID(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AgentID(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AgentIDFromRaw.FromRawUnchecked"/>
    public static AgentID FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public AgentID(string agentIDValue)
        : this()
    {
        this.AgentIDValue = agentIDValue;
    }
}

class AgentIDFromRaw : IFromRawJson<AgentID>
{
    /// <inheritdoc/>
    public AgentID FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        AgentID.FromRawUnchecked(rawData);
}

/// <summary>
/// Turns phone calls on for a number: one you already hold, or a new one.
///       Voice is per number the way SMS is per market: each number you hold can
/// carry calls on its own, and each has its own callback URL, where Sent asks what
/// to do with every call on it, or a voice agent that answers calls to it. The first
/// number you turn voice on for becomes the line app-originated calls are placed
/// from when a voice token names no number.              Send number to add calls
/// to a number you already hold, or leave it out to be given a new US number — optionally
/// in a particular area_code. The two are alternatives, not a pair.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties,
        SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestPropertiesFromRaw
    >)
)]
public sealed record class SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties
    : JsonModel
{
    /// <summary>
    /// One of your voice agents (GET /v3/voice/agents), such as agent_9f2ab000-0000-4000-8000-000000000001,
    /// to answer calls to this number. It wins over callback_url for calls to the
    /// number, and both may be sent; calls your app places from the number still
    /// follow your app. Send it instead of callback_url for a number only an agent answers.
    /// </summary>
    public string? AgentID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("agent_id");
        }
        init { this._rawData.Set("agent_id", value); }
    }

    /// <summary>
    /// The US area code a new number should be in, as 212. Only for a request that
    /// leaves number out — sending both says two different things about which number
    /// to use, and is refused. Omit it too and the number comes from anywhere in
    /// the country.
    /// </summary>
    public string? AreaCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("area_code");
        }
        init { this._rawData.Set("area_code", value); }
    }

    /// <summary>
    /// Where Sent asks what to do with each call on this number: an absolute HTTP
    /// or HTTPS URL on a public host. A signed question is POSTed here when a call
    /// arrives or a caller presses a key, and the answer decides the call. Every
    /// question is signed with the callback_secret the response returns, the same
    /// way your webhooks are signed. Turning the number on again with a different
    /// URL replaces it and keeps the secret. Required unless agent_id is sent.
    /// </summary>
    public string? CallbackUrl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("callback_url");
        }
        init { this._rawData.Set("callback_url", value); }
    }

    /// <summary>
    /// Make this the line app-originated calls are placed from when a voice token
    /// names no number. Omit it and your first voice number takes that role; a later
    /// one leaves it where it is.
    /// </summary>
    public bool? DefaultForAppCalls
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("default_for_app_calls");
        }
        init { this._rawData.Set("default_for_app_calls", value); }
    }

    /// <summary>
    /// One of your phone numbers, in E.164 format. Leave the field out entirely to
    /// be given a new one instead; sending it empty is a refused request rather
    /// than a request for a new number. A new number carries calls only, with no
    /// SMS campaign: to call and text from one number, get it on one of your campaigns
    /// with POST /v3/channels/sms/US/TEN_DLC/numbers first and send it here once
    /// it has a sender_value.
    /// </summary>
    public string? Number
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("number");
        }
        init { this._rawData.Set("number", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AgentID;
        _ = this.AreaCode;
        _ = this.CallbackUrl;
        _ = this.DefaultForAppCalls;
        _ = this.Number;
    }

    public SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties(
        SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties sentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties
    )
        : base(sentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties)
    { }
#pragma warning restore CS8618

    public SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestPropertiesFromRaw.FromRawUnchecked"/>
    public static SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestPropertiesFromRaw
    : IFromRawJson<SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties>
{
    /// <inheritdoc/>
    public SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SentDmServicesEndpointsCustomerApIv3ChannelsRequestsAddVoiceChannelRequestProperties.FromRawUnchecked(
            rawData
        );
}
