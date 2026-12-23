using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

namespace Sentdm.Models.Webhooks;

/// <summary>
/// Outbound lifecycle event or message charge. A positive inbound charge also generates
/// message.charged with status RECEIVED.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<MessageEventPayload, MessageEventPayloadFromRaw>))]
public sealed record class MessageEventPayload : JsonModel
{
    /// <summary>
    /// The status the message just reached, for example SENT, DELIVERED, or FAILED.
    /// Sent means dispatched and delivered means confirmed, so treat them as distinct outcomes.
    /// </summary>
    public required string MessageStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("message_status");
        }
        init { this._rawData.Set("message_status", value); }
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
    /// The agent attributed to the send, when the send was attributed to one.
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
    /// The rendered message body, as plain text. Sent as null when we aren't asserting
    /// a body for this event. The field is always present, so read it and check for
    /// null rather than checking whether the key exists. Truncated to 3072 characters.
    /// </summary>
    public string? Body
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("body");
        }
        init { this._rawData.Set("body", value); }
    }

    /// <summary>
    /// The channel the message went out on, for example sms or whatsapp. A message
    /// that falls back to another channel reports the channel actually used.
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
    /// message.charged only: the charge this event reports, stable across a redelivery
    /// of it. A message can be charged more than once (a carrier-reported failure,
    /// then the delivery of the attempt it was rerouted to), and each charge is
    /// its own event with its own charge_id. Omitted on every other sub-type.
    /// </summary>
    public string? ChargeID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("charge_id");
        }
        init { this._rawData.Set("charge_id", value); }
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
    /// The message this event describes. Stable across every event in the message's
    /// lifecycle, so use it to correlate them.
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
    /// The recipient's number in E.164 format.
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
    /// When this message is another send of a message you sent earlier, the id of
    /// that original message; omitted for every other message. The new send has its
    /// own message_id, so this ties its events back to the message you sent. Always
    /// the first message, however many sends lie between them.
    /// </summary>
    public string? ParentMessageID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("parent_message_id");
        }
        init { this._rawData.Set("parent_message_id", value); }
    }

    /// <summary>
    /// message.charged only: what the message was charged, in USD, channel cost plus
    /// markup, for every segment. Omitted on every other sub-type, message.delivered
    /// and message.failed included.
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
    /// A human-readable sentence for ReasonCode, for example "The recipient is not
    /// registered on this channel". Omitted whenever reason_code is.
    /// </summary>
    public string? Reason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("reason");
        }
        init { this._rawData.Set("reason", value); }
    }

    /// <summary>
    /// Why the message reached this status, as a stable platform code such as DELIVERY_007
    /// or BUSINESS_003. Present on message.failed, message.filtered and message.blocked;
    /// omitted on every status that needs no explanation. Switch on this rather
    /// than on Reason: the code is stable, the wording may be improved. It is the
    /// platform's classification of the outcome and never a carrier or vendor code.
    /// </summary>
    public string? ReasonCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("reason_code");
        }
        init { this._rawData.Set("reason_code", value); }
    }

    /// <summary>
    /// message.scheduled only: why the message is held, either because you scheduled
    /// it or because the recipient is inside a protected quiet-hours window. Omitted
    /// on every other event, including message.cancelled — that is a property of
    /// the hold, not of the cancellation, and repeating it there would read as "why
    /// was this cancelled", which it does not answer.
    /// </summary>
    public string? ScheduleReason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("schedule_reason");
        }
        init { this._rawData.Set("schedule_reason", value); }
    }

    /// <summary>
    /// message.scheduled and message.cancelled only, in UTC (yyyy-MM-ddTHH:mm:ssZ):
    /// on message.scheduled it is when the held message will be released for delivery,
    /// on message.cancelled the release instant that was called off — the same instant,
    /// before and after. A consumer that recorded a future send from the first event
    /// has what it needs to un-record it from the second. Omitted on every other event.
    /// </summary>
    public string? ScheduledAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("scheduled_at");
        }
        init { this._rawData.Set("scheduled_at", value); }
    }

    /// <summary>
    /// The units Price was charged for: SMS segments, the units of every content
    /// type of an             outbound RCS message, 1 on every other channel. Sent
    /// with price and omitted with it or when not             known.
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
    /// The Sent agent (Sent Agents) that sent this message, when one did. Not the
    /// RCS agent_id above: that names the RCS sender agent, this names the autonomous
    /// agent running on the account.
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
    /// The conversation (agent × contact) the message belongs to, when a Sent agent
    /// sent it.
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
    /// The template the message was sent from, when it was sent from one.
    /// </summary>
    public string? TemplateID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("template_id");
        }
        init { this._rawData.Set("template_id", value); }
    }

    /// <summary>
    /// Name of the template the message was sent from. Omitted when the message wasn't template-based.
    /// </summary>
    public string? TemplateName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("template_name");
        }
        init { this._rawData.Set("template_name", value); }
    }

    /// <summary>
    /// When the message reached the status this event reports, in UTC (yyyy-MM-ddTHH:mm:ssZ).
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
        _ = this.MessageStatus;
        _ = this.AccountID;
        _ = this.AgentID;
        _ = this.Body;
        _ = this.Channel;
        _ = this.ChargeID;
        _ = this.Currency;
        _ = this.MessageID;
        _ = this.OutboundNumber;
        _ = this.ParentMessageID;
        _ = this.Price;
        _ = this.Reason;
        _ = this.ReasonCode;
        _ = this.ScheduleReason;
        _ = this.ScheduledAt;
        _ = this.Segments;
        _ = this.SentAgentID;
        _ = this.SentInstanceID;
        _ = this.TemplateID;
        _ = this.TemplateName;
        _ = this.UpdatedAt;
    }

    public MessageEventPayload() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MessageEventPayload(MessageEventPayload messageEventPayload)
        : base(messageEventPayload) { }
#pragma warning restore CS8618

    public MessageEventPayload(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MessageEventPayload(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MessageEventPayloadFromRaw.FromRawUnchecked"/>
    public static MessageEventPayload FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public MessageEventPayload(string messageStatus)
        : this()
    {
        this.MessageStatus = messageStatus;
    }
}

class MessageEventPayloadFromRaw : IFromRawJson<MessageEventPayload>
{
    /// <inheritdoc/>
    public MessageEventPayload FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        MessageEventPayload.FromRawUnchecked(rawData);
}
