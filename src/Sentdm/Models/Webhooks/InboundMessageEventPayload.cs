using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

namespace Sentdm.Models.Webhooks;

/// <summary>
/// Body of a message.received event. Delivered when a contact messages one of your numbers.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<InboundMessageEventPayload, InboundMessageEventPayloadFromRaw>)
)]
public sealed record class InboundMessageEventPayload : JsonModel
{
    /// <summary>
    /// The contact's number in E.164 format, meaning the number the message came from.
    /// </summary>
    public required string InboundNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("inbound_number");
        }
        init { this._rawData.Set("inbound_number", value); }
    }

    /// <summary>
    /// When the message was received, in UTC (yyyy-MM-ddTHH:mm:ssZ).
    /// </summary>
    public required string ReceivedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("received_at");
        }
        init { this._rawData.Set("received_at", value); }
    }

    /// <summary>
    /// The account the message belongs to.
    /// </summary>
    public string? AccountID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("account_id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("account_id", value);
        }
    }

    /// <summary>
    /// The channel the message arrived on, for example sms or mms.
    /// </summary>
    public string? Channel
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("channel");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("channel", value);
        }
    }

    /// <summary>
    /// The currency of price: always USD. Sent with price and omitted without it.
    /// </summary>
    public string? Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    /// <summary>
    /// The answers to a WhatsApp Flow and the message whose Flow was submitted.
    /// </summary>
    public FlowResponse? FlowResponse
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FlowResponse>("flow_response");
        }
        init { this._rawData.Set("flow_response", value); }
    }

    /// <summary>
    /// Attachments the contact sent, present only on channels that carry them (mms
    /// today) and omitted otherwise. Some inbound MMS routes forward text only: their
    /// attachments are unavailable both here and on the stored message.
    ///      Each url points at the carrier's own copy of the file — sent.dm records
    /// where the attachment is, not the attachment itself. The link is unauthenticated
    /// and expires on the carrier's schedule, which differs between them: assume
    /// days, not months. Download what you need on receipt; re-reading the message
    /// through GET /v3/messages/{id} returns the same stored link, not a fresh one,
    /// so once it lapses the entry remains with whatever the carrier declared about
    /// the file but the file is no longer reachable.
    /// </summary>
    public IReadOnlyList<InboundMedia>? Media
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<InboundMedia>>("media");
        }
        init
        {
            this._rawData.Set<ImmutableArray<InboundMedia>?>(
                "media",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The inbound message.
    /// </summary>
    public string? MessageID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("message_id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("message_id", value);
        }
    }

    /// <summary>
    /// Your number in E.164 format, meaning the number the message was addressed to.
    /// </summary>
    public string? OutboundNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("outbound_number");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("outbound_number", value);
        }
    }

    /// <summary>
    /// What receiving this message was charged, in USD. Omitted when it cost nothing.
    /// </summary>
    public double? Price
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>("price");
        }
        init { this._rawData.Set("price", value); }
    }

    /// <summary>
    /// The ad the contact tapped to start the conversation, present only on whatsapp
    /// messages sent from a Click to WhatsApp ad and omitted entirely otherwise.
    ///              This is Meta's referral object passed through unchanged, with
    /// Meta's field names and nesting: source_url, source_id, source_type, headline,
    /// body, media_type, image_url (image ads), video_url and thumbnail_url (video
    /// ads), ctwa_clid and welcome_message.text. Which fields appear is Meta's decision:
    /// ctwa_clid in particular is not sent for ads shown in WhatsApp Status, so treat
    /// every field as optional.
    /// </summary>
    public JsonElement? Referral
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<JsonElement>("referral");
        }
        init { this._rawData.Set("referral", value); }
    }

    /// <summary>
    /// The segments Price was charged for: always 1 for a received message. Omitted
    /// with             price.
    /// </summary>
    public int? Segments
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("segments");
        }
        init { this._rawData.Set("segments", value); }
    }

    /// <summary>
    /// The Sent agent whose conversation this reply arrived in, when the contact
    /// is in one, as on the messages it sent. Absent otherwise.
    /// </summary>
    public string? SentAgentID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("sent_agent_id");
        }
        init { this._rawData.Set("sent_agent_id", value); }
    }

    /// <summary>
    /// The conversation (agent × contact) the reply belongs to, when it belongs
    /// to one.
    /// </summary>
    public string? SentInstanceID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("sent_instance_id");
        }
        init { this._rawData.Set("sent_instance_id", value); }
    }

    /// <summary>
    /// The message body. Sent as null when the inbound message carried no text, for
    /// example a media-only message. The field is always present, so read it and
    /// check for null rather than checking whether the key exists.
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
    /// When the message was received, in UTC (yyyy-MM-ddTHH:mm:ssZ). Same value
    /// as ReceivedAt, kept for envelope consistency with outbound events.
    /// </summary>
    public string? UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("updated_at");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("updated_at", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.InboundNumber;
        _ = this.ReceivedAt;
        _ = this.AccountID;
        _ = this.Channel;
        _ = this.Currency;
        this.FlowResponse?.Validate();
        foreach (var item in this.Media ?? [])
        {
            item.Validate();
        }
        _ = this.MessageID;
        _ = this.OutboundNumber;
        _ = this.Price;
        _ = this.Referral;
        _ = this.Segments;
        _ = this.SentAgentID;
        _ = this.SentInstanceID;
        _ = this.Text;
        _ = this.UpdatedAt;
    }

    public InboundMessageEventPayload() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InboundMessageEventPayload(InboundMessageEventPayload inboundMessageEventPayload)
        : base(inboundMessageEventPayload) { }
#pragma warning restore CS8618

    public InboundMessageEventPayload(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InboundMessageEventPayload(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InboundMessageEventPayloadFromRaw.FromRawUnchecked"/>
    public static InboundMessageEventPayload FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InboundMessageEventPayloadFromRaw : IFromRawJson<InboundMessageEventPayload>
{
    /// <inheritdoc/>
    public InboundMessageEventPayload FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InboundMessageEventPayload.FromRawUnchecked(rawData);
}

/// <summary>
/// The answers to a WhatsApp Flow and the message whose Flow was submitted.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<FlowResponse, FlowResponseFromRaw>))]
public sealed record class FlowResponse : JsonModel
{
    /// <summary>
    /// The answers as WhatsApp returns them, keyed by the Flow's own field names.
    /// </summary>
    public JsonElement? Answers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<JsonElement>("answers");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("answers", value);
        }
    }

    public string? FlowID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("flow_id");
        }
        init { this._rawData.Set("flow_id", value); }
    }

    /// <summary>
    /// The Sent message whose Flow was submitted; null when the reply names none
    /// this account sent.
    /// </summary>
    public string? InReplyTo
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("in_reply_to");
        }
        init { this._rawData.Set("in_reply_to", value); }
    }

    public string? TemplateID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("template_id");
        }
        init { this._rawData.Set("template_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Answers;
        _ = this.FlowID;
        _ = this.InReplyTo;
        _ = this.TemplateID;
    }

    public FlowResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public FlowResponse(FlowResponse flowResponse)
        : base(flowResponse) { }
#pragma warning restore CS8618

    public FlowResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    FlowResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="FlowResponseFromRaw.FromRawUnchecked"/>
    public static FlowResponse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class FlowResponseFromRaw : IFromRawJson<FlowResponse>
{
    /// <inheritdoc/>
    public FlowResponse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        FlowResponse.FromRawUnchecked(rawData);
}
