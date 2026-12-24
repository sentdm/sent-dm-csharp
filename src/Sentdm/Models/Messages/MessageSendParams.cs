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
using Sentdm.Models.Templates;
using Sentdm.Models.Webhooks;

namespace Sentdm.Models.Messages;

/// <summary>
/// Sends a template or plain text to one or more recipients. A `202` confirms acceptance.
/// A missing SMS route can cause a later delivery failure. Supports multi-channel
/// broadcast — when multiple channels are specified (e.g. ["sms", "whatsapp"]), a
/// separate message is created for each (recipient, channel) pair. To choose which
/// of your own numbers a send goes out from, use 'channels': {"sms": [{"from": ["+12125550000",
/// "+14155550000"]}]}. Each channel holds a list of entries, each with 'from' and
/// optionally 'country' and 'strategy'; 'country' and 'strategy' are stored but
/// not acted on yet, so every entry's numbers apply to every recipient on that channel.
/// Every number listed must be an active sender on your account. Like the other account-level
/// preconditions below, that is checked per message rather than when the request
/// is received: the request is still accepted with 202, and each affected message
/// is reported as BLOCKED with error code BUSINESS_029 on GET /v3/messages/{id}
/// and the message.blocked webhook. Each channel's numbers restrict which numbers
/// that channel may use; it does not choose channels — 'channel' does, and the two
/// can be combined. With 'channel' left at auto-detect, a recipient best served by
/// a channel you listed no numbers for still goes out on it. Where several of the
/// listed numbers could serve a recipient, routing prefers the one whose area code
/// matches theirs. Keys: sms, whatsapp, rcs, mms. Returns immediately with per-recipient
/// message IDs for async tracking via webhooks or the GET /v3/messages/{id} endpoint.
/// Use sandbox: true to simulate without template lookup, message storage, queueing,
/// callbacks or charges. An omitted or false flag allows delivery. On a live send,
/// an unknown template returns 404 (RESOURCE_002), and an explicitly requested channel
/// without template approval can return 400 (BUSINESS_012). Later preconditions include
/// insufficient balance, a template not approved for sending, or free-form content
/// with no open conversation with the contact. These later gates can produce BLOCKED
/// after 202 on GET /v3/messages/{id} and the message.blocked webhook. To send later,
/// set scheduled_at (ISO-8601 with an explicit UTC offset; a value without one is
/// rejected) between 1 minute and 30 days ahead: the response is a ScheduledSendMessageResponse
/// (the same fields plus scheduled_at; status is still QUEUED). A message held as
/// SCHEDULED becomes eligible for asynchronous release at that time, and a message.scheduled
/// webhook fires once it is held. Balance and template approval are evaluated at
/// release, not at acceptance. Quiet hours are not checked when the request is accepted:
/// if the time falls inside a legally protected quiet-hours window for a recipient,
/// that message is moved to the next allowed time at release and a second message.scheduled
/// webhook reports the new scheduled_at. An account may hold at most 1,000,000 scheduled
/// messages at once: a message scheduled past that is reported as BLOCKED (LIMIT_001)
/// instead of being held. Pass an optional agent_id (UUID of one of your non-retired
/// Sent Agents) to hand off each recipient to that agent once their message is accepted
/// by the provider (SENT). For scheduled messages, enrollment runs after release
/// when the message is sent; cancelled, blocked, or failed sends (including carrier
/// failures received before enrollment runs) are not enrolled, and a carrier failure
/// arriving after enrollment ends the newly created instance if no turn has started
/// yet. The agent's configured mode governs routing and wakes, and the transactional
/// send does not count against the agent's spend cap.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class MessageSendParams : ParamsBase
{
    public JsonElement RawBodyData { get; private init; }

    /// <summary>
    /// Request to send a message (v3 SDK-style with multi-recipient and multi-channel broadcast)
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

    public MessageSendParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MessageSendParams(MessageSendParams messageSendParams)
        : base(messageSendParams)
    {
        this.RawBodyData = messageSendParams.RawBodyData;
    }
#pragma warning restore CS8618

    public MessageSendParams(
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
    MessageSendParams(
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
    public static MessageSendParams FromRawUnchecked(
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

    public virtual bool Equals(MessageSendParams? other)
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
        return new UriBuilder(options.BaseUrl.ToString().TrimEnd('/') + "/v3/messages")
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
/// Request to send a message (v3 SDK-style with multi-recipient and multi-channel broadcast)
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Body, BodyFromRaw>))]
public sealed record class Body : JsonModel
{
    /// <summary>
    /// Set to true to simulate this change. Validation can read live data. Rate limits
    /// and replay handling still apply.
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
    /// Optional Sent Agent ID to hand this conversation off to. The agent must belong
    /// to your account and must not be stopped or archived. Each recipient is enrolled
    /// with the agent asynchronously once their message is accepted by the provider
    /// (SENT), including when a scheduled message is released, and the agent's configured
    /// mode governs routing and wakes. Cancelled, blocked, or failed sends (including
    /// carrier failures received before enrollment runs) are not enrolled, and a
    /// carrier failure arriving after enrollment ends the newly created instance
    /// if no turn has started yet. Transactional sends with agent_id do not count
    /// against the agent's spend cap or billing.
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
    /// Channels to broadcast on, e.g. ["whatsapp", "sms"]. Each channel produces
    /// a separate message per recipient. "sent" = auto-detect. Defaults to ["sent"]
    /// (auto-detect) if omitted.
    /// </summary>
    public IReadOnlyList<string>? Channel
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("channel");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>?>(
                "channel",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Which of your own numbers to send from, keyed by channel, each channel holding
    /// a list of entries: {"sms": [{"country": "US", "from": ["+12125550000", "+14155550000"]},
    /// {"from": ["+447700800001"]}]}. Any real channel may be a key; sent, which
    /// is auto-detect rather than a channel, is rejected. country and strategy are
    /// accepted and stored but not acted on yet: every entry's numbers apply to
    /// every recipient on that channel.              This does not choose channels
    /// — Channel does, and the two combine: "channel": ["sms"] with an sms list sends
    /// on SMS from those numbers. Each list only narrows which of its own channel's
    /// routes may win, so with Channel left at auto-detect a recipient best served
    /// by a channel with no list still goes out on it. Routing itself is unchanged:
    /// the same rules are scored and ranked the same way, with routes pinned to
    /// numbers you did not list removed from the running.              Each channel's
    /// list is independent: an sms list does not restrict MMS. To choose the numbers
    /// a message may go out from as MMS, name them under mms. MMS sends from your
    /// SMS numbers, so an mms list may name any of your active SMS numbers whose
    /// market carries MMS — the ones listed under mms in your channels.
    ///      Every number must be an active sender on your account. The request itself
    /// is still accepted (202) if one is not — like every other send-time rule, that
    /// is decided per message, so each affected message is recorded BLOCKED with
    /// error code BUSINESS_029 and reported on GET /v3/messages and the status webhook.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<MessageChannelOptions>>? Channels
    {
        get
        {
            this._rawData.Freeze();
            var value = this._rawData.GetNullableClass<
                FrozenDictionary<string, ImmutableArray<MessageChannelOptions>>
            >("channels");
            if (value == null)
            {
                return null;
            }

            return FrozenDictionary.ToFrozenDictionary(
                value,
                entry => entry.Key,
                (entry) => (IReadOnlyList<MessageChannelOptions>)entry.Value
            );
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, ImmutableArray<MessageChannelOptions>>?>(
                "channels",
                value == null
                    ? null
                    : FrozenDictionary.ToFrozenDictionary(
                        value,
                        entry => entry.Key,
                        (entry) => ImmutableArray.ToImmutableArray(entry.Value)
                    )
            );
        }
    }

    /// <summary>
    /// Attachments for this send, as publicly fetchable https URLs. Used by the
    /// MMS channel and ignored by every other one.              Supplying these
    /// replaces the media on the template's mms body rather than adding to it, so
    /// a template can hold a default creative while a caller still sends something
    /// recipient-specific.              Their presence is also what makes a message
    /// eligible for MMS on an auto-detect send: a message with nothing attached
    /// is delivered as SMS, because an MMS with no media is a more expensive text
    /// message. For the same reason a send that names mms in channel with nothing
    /// attached, here or on the template, is refused with a 400.              The
    /// recipient's carrier fetches each URL after the send is accepted, so it must
    /// stay publicly reachable — a link that expires, or one behind auth, arrives
    /// as a failed message.
    /// </summary>
    public IReadOnlyList<string>? MediaUrls
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("media_urls");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>?>(
                "media_urls",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Optional future send time as an ISO-8601 timestamp with an explicit UTC offset,
    /// e.g. 2026-10-01T09:00:00+02:00 or 2026-10-01T07:00:00Z. A value without an
    /// offset is rejected (400) rather than read in the server's zone. The offset
    /// only fixes the instant: it is stored and echoed in UTC as scheduled_at. Omit
    /// to send now. Must be at least one minute ahead and at most 30 days ahead.
    /// The initial response is QUEUED. A held message becomes SCHEDULED and eligible
    /// for asynchronous release at that time. Quiet hours, balance and template approval
    /// are evaluated at release, not at acceptance: a message whose time falls inside
    /// a recipient's protected quiet-hours window is moved to the next allowed time
    /// and a second message.scheduled webhook reports the new scheduled_at.
    /// </summary>
    public DateTimeOffset? ScheduledAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("scheduled_at");
        }
        init { this._rawData.Set("scheduled_at", value); }
    }

    /// <summary>
    /// Subject line for this send, overriding the template's. MMS only; ignored on
    /// every other channel. Most handsets render it above the body, some ignore
    /// it entirely.
    /// </summary>
    public string? Subject
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("subject");
        }
        init { this._rawData.Set("subject", value); }
    }

    /// <summary>
    /// SDK-style template reference: resolve by id, by slug or by name (exactly
    /// one), with optional parameters.
    /// </summary>
    public TemplateRef? Template
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateRef>("template");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("template", value);
        }
    }

    /// <summary>
    /// Plain-text (free-form) message body. Provide either Template or this.
    /// </summary>
    public string? Text
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("text");
        }
        init { this._rawData.Set("text", value); }
    }

    /// <summary>
    /// Recipient numbers that can be normalized to E.164. Responses can echo the
    /// input without a leading plus. The deployment's recipient limit applies (default
    /// 1,000 per request).
    /// </summary>
    public IReadOnlyList<string>? To
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("to");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "to",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public static implicit operator MutationRequest(Body body) => new() { Sandbox = body.Sandbox };

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Sandbox;
        _ = this.AgentID;
        _ = this.Channel;
        if (this.Channels != null)
        {
            foreach (var item in this.Channels.Values)
            {
                foreach (var item1 in item)
                {
                    item1.Validate();
                }
            }
        }
        _ = this.MediaUrls;
        _ = this.ScheduledAt;
        _ = this.Subject;
        this.Template?.Validate();
        _ = this.Text;
        _ = this.To;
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

    public IntersectionMember1(Text value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public IntersectionMember1(
        global::Sentdm.Models.Messages.Template value,
        JsonElement? element = null
    )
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
    /// type <see cref="Text"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickText(out var value)) {
    ///     // `value` is of type `Text`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickText([NotNullWhen(true)] out Text? value)
    {
        value = this.Value as Text;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="global::Sentdm.Models.Messages.Template"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTemplate(out var value)) {
    ///     // `value` is of type `global::Sentdm.Models.Messages.Template`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTemplate(
        [NotNullWhen(true)] out global::Sentdm.Models.Messages.Template? value
    )
    {
        value = this.Value as global::Sentdm.Models.Messages.Template;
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
    ///     (Text value) =&gt; {...},
    ///     (global::Sentdm.Models.Messages.Template value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(Action<Text> text, Action<global::Sentdm.Models.Messages.Template> template)
    {
        switch (this.Value)
        {
            case Text value:
                text(value);
                break;
            case global::Sentdm.Models.Messages.Template value:
                template(value);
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
    ///     (Text value) =&gt; {...},
    ///     (global::Sentdm.Models.Messages.Template value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(Func<Text, T> text, Func<global::Sentdm.Models.Messages.Template, T> template)
    {
        return this.Value switch
        {
            Text value => text(value),
            global::Sentdm.Models.Messages.Template value => template(value),
            _ => throw new SentInvalidDataException(
                "Data did not match any variant of IntersectionMember1"
            ),
        };
    }

    public static implicit operator IntersectionMember1(Text value) => new(value);

    public static implicit operator IntersectionMember1(
        global::Sentdm.Models.Messages.Template value
    ) => new(value);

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
        this.Switch((text) => text.Validate(), (template) => template.Validate());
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
            Text _ => 0,
            global::Sentdm.Models.Messages.Template _ => 1,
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
            var deserialized = JsonSerializer.Deserialize<Text>(element, options);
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
            var deserialized = JsonSerializer.Deserialize<global::Sentdm.Models.Messages.Template>(
                element,
                options
            );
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

[JsonConverter(typeof(JsonModelConverter<Text, TextFromRaw>))]
public sealed record class Text : JsonModel
{
    public required string TextValue
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("text");
        }
        init { this._rawData.Set("text", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.TextValue;
    }

    public Text() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Text(Text text)
        : base(text) { }
#pragma warning restore CS8618

    public Text(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Text(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TextFromRaw.FromRawUnchecked"/>
    public static Text FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Text(string textValue)
        : this()
    {
        this.TextValue = textValue;
    }
}

class TextFromRaw : IFromRawJson<Text>
{
    /// <inheritdoc/>
    public Text FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Text.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        global::Sentdm.Models.Messages.Template,
        global::Sentdm.Models.Messages.TemplateFromRaw
    >)
)]
public sealed record class Template : JsonModel
{
    /// <summary>
    /// SDK-style template reference: resolve by id, by slug or by name (exactly
    /// one), with optional parameters.
    /// </summary>
    public required TemplateRef TemplateValue
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateRef>("template");
        }
        init { this._rawData.Set("template", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.TemplateValue.Validate();
    }

    public Template() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Template(global::Sentdm.Models.Messages.Template template)
        : base(template) { }
#pragma warning restore CS8618

    public Template(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Template(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="global::Sentdm.Models.Messages.TemplateFromRaw.FromRawUnchecked"/>
    public static global::Sentdm.Models.Messages.Template FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Template(TemplateRef templateValue)
        : this()
    {
        this.TemplateValue = templateValue;
    }
}

class TemplateFromRaw : IFromRawJson<global::Sentdm.Models.Messages.Template>
{
    /// <inheritdoc/>
    public global::Sentdm.Models.Messages.Template FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => global::Sentdm.Models.Messages.Template.FromRawUnchecked(rawData);
}

/// <summary>
/// Request to send a message (v3 SDK-style with multi-recipient and multi-channel broadcast)
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties,
        SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestPropertiesFromRaw
    >)
)]
public sealed record class SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties
    : JsonModel
{
    /// <summary>
    /// Optional Sent Agent ID to hand this conversation off to. The agent must belong
    /// to your account and must not be stopped or archived. Each recipient is enrolled
    /// with the agent asynchronously once their message is accepted by the provider
    /// (SENT), including when a scheduled message is released, and the agent's configured
    /// mode governs routing and wakes. Cancelled, blocked, or failed sends (including
    /// carrier failures received before enrollment runs) are not enrolled, and a
    /// carrier failure arriving after enrollment ends the newly created instance
    /// if no turn has started yet. Transactional sends with agent_id do not count
    /// against the agent's spend cap or billing.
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
    /// Channels to broadcast on, e.g. ["whatsapp", "sms"]. Each channel produces
    /// a separate message per recipient. "sent" = auto-detect. Defaults to ["sent"]
    /// (auto-detect) if omitted.
    /// </summary>
    public IReadOnlyList<string>? Channel
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("channel");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>?>(
                "channel",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Which of your own numbers to send from, keyed by channel, each channel holding
    /// a list of entries: {"sms": [{"country": "US", "from": ["+12125550000", "+14155550000"]},
    /// {"from": ["+447700800001"]}]}. Any real channel may be a key; sent, which
    /// is auto-detect rather than a channel, is rejected. country and strategy are
    /// accepted and stored but not acted on yet: every entry's numbers apply to
    /// every recipient on that channel.              This does not choose channels
    /// — Channel does, and the two combine: "channel": ["sms"] with an sms list sends
    /// on SMS from those numbers. Each list only narrows which of its own channel's
    /// routes may win, so with Channel left at auto-detect a recipient best served
    /// by a channel with no list still goes out on it. Routing itself is unchanged:
    /// the same rules are scored and ranked the same way, with routes pinned to
    /// numbers you did not list removed from the running.              Each channel's
    /// list is independent: an sms list does not restrict MMS. To choose the numbers
    /// a message may go out from as MMS, name them under mms. MMS sends from your
    /// SMS numbers, so an mms list may name any of your active SMS numbers whose
    /// market carries MMS — the ones listed under mms in your channels.
    ///      Every number must be an active sender on your account. The request itself
    /// is still accepted (202) if one is not — like every other send-time rule, that
    /// is decided per message, so each affected message is recorded BLOCKED with
    /// error code BUSINESS_029 and reported on GET /v3/messages and the status webhook.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<MessageChannelOptions>>? Channels
    {
        get
        {
            this._rawData.Freeze();
            var value = this._rawData.GetNullableClass<
                FrozenDictionary<string, ImmutableArray<MessageChannelOptions>>
            >("channels");
            if (value == null)
            {
                return null;
            }

            return FrozenDictionary.ToFrozenDictionary(
                value,
                entry => entry.Key,
                (entry) => (IReadOnlyList<MessageChannelOptions>)entry.Value
            );
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, ImmutableArray<MessageChannelOptions>>?>(
                "channels",
                value == null
                    ? null
                    : FrozenDictionary.ToFrozenDictionary(
                        value,
                        entry => entry.Key,
                        (entry) => ImmutableArray.ToImmutableArray(entry.Value)
                    )
            );
        }
    }

    /// <summary>
    /// Attachments for this send, as publicly fetchable https URLs. Used by the
    /// MMS channel and ignored by every other one.              Supplying these
    /// replaces the media on the template's mms body rather than adding to it, so
    /// a template can hold a default creative while a caller still sends something
    /// recipient-specific.              Their presence is also what makes a message
    /// eligible for MMS on an auto-detect send: a message with nothing attached
    /// is delivered as SMS, because an MMS with no media is a more expensive text
    /// message. For the same reason a send that names mms in channel with nothing
    /// attached, here or on the template, is refused with a 400.              The
    /// recipient's carrier fetches each URL after the send is accepted, so it must
    /// stay publicly reachable — a link that expires, or one behind auth, arrives
    /// as a failed message.
    /// </summary>
    public IReadOnlyList<string>? MediaUrls
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("media_urls");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>?>(
                "media_urls",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Optional future send time as an ISO-8601 timestamp with an explicit UTC offset,
    /// e.g. 2026-10-01T09:00:00+02:00 or 2026-10-01T07:00:00Z. A value without an
    /// offset is rejected (400) rather than read in the server's zone. The offset
    /// only fixes the instant: it is stored and echoed in UTC as scheduled_at. Omit
    /// to send now. Must be at least one minute ahead and at most 30 days ahead.
    /// The initial response is QUEUED. A held message becomes SCHEDULED and eligible
    /// for asynchronous release at that time. Quiet hours, balance and template approval
    /// are evaluated at release, not at acceptance: a message whose time falls inside
    /// a recipient's protected quiet-hours window is moved to the next allowed time
    /// and a second message.scheduled webhook reports the new scheduled_at.
    /// </summary>
    public DateTimeOffset? ScheduledAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("scheduled_at");
        }
        init { this._rawData.Set("scheduled_at", value); }
    }

    /// <summary>
    /// Subject line for this send, overriding the template's. MMS only; ignored on
    /// every other channel. Most handsets render it above the body, some ignore
    /// it entirely.
    /// </summary>
    public string? Subject
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("subject");
        }
        init { this._rawData.Set("subject", value); }
    }

    /// <summary>
    /// SDK-style template reference: resolve by id, by slug or by name (exactly
    /// one), with optional parameters.
    /// </summary>
    public TemplateRef? Template
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TemplateRef>("template");
        }
        init { this._rawData.Set("template", value); }
    }

    /// <summary>
    /// Plain-text (free-form) message body. Provide either Template or this.
    /// </summary>
    public string? Text
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("text");
        }
        init { this._rawData.Set("text", value); }
    }

    /// <summary>
    /// Recipient numbers that can be normalized to E.164. Responses can echo the
    /// input without a leading plus. The deployment's recipient limit applies (default
    /// 1,000 per request).
    /// </summary>
    public IReadOnlyList<string>? To
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("to");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "to",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AgentID;
        _ = this.Channel;
        if (this.Channels != null)
        {
            foreach (var item in this.Channels.Values)
            {
                foreach (var item1 in item)
                {
                    item1.Validate();
                }
            }
        }
        _ = this.MediaUrls;
        _ = this.ScheduledAt;
        _ = this.Subject;
        this.Template?.Validate();
        _ = this.Text;
        _ = this.To;
    }

    public SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties(
        SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties sentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties
    )
        : base(sentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties)
    { }
#pragma warning restore CS8618

    public SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestPropertiesFromRaw.FromRawUnchecked"/>
    public static SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestPropertiesFromRaw
    : IFromRawJson<SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties>
{
    /// <inheritdoc/>
    public SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SentDmServicesEndpointsCustomerApIv3MessagesRequestsSendMessageV3RequestProperties.FromRawUnchecked(
            rawData
        );
}
