using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

namespace Sentdm.Models.Messages;

/// <summary>
/// A single message activity event for v3 API.              SCHEDULED and CANCELLED
/// can carry scheduled_at.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<MessageActivity, MessageActivityFromRaw>))]
public sealed record class MessageActivity : JsonModel
{
    /// <summary>
    /// Total active contact markup for the message, repeated on each activity to
    /// four decimal places.
    /// </summary>
    public string? ActiveContactPrice
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("active_contact_price");
        }
        init { this._rawData.Set("active_contact_price", value); }
    }

    /// <summary>
    /// Human-readable description of the activity
    /// </summary>
    public string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("description", value);
        }
    }

    /// <summary>
    /// Sender phone number for this activity (the customer's sending number for outbound,
    /// the external sender for inbound). Null when not reported by the provider.
    /// </summary>
    public string? From
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("from");
        }
        init { this._rawData.Set("from", value); }
    }

    /// <summary>
    /// Total channel cost for the message, repeated on each activity to four decimal places.
    /// </summary>
    public string? Price
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("price");
        }
        init { this._rawData.Set("price", value); }
    }

    /// <summary>
    /// A human-readable sentence for reason_code, for example "The recipient is
    /// not registered on this channel" Omitted whenever reason_code is.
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
    /// or BUSINESS_003. Present on FAILED, FILTERED and BLOCKED activities; omitted
    /// on every status that needs no explanation. Switch on this rather than on reason:
    /// the code is stable, the wording may be improved. Same wire name and vocabulary
    /// as on the message and the webhook.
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
    /// Due time in UTC on SCHEDULED or the time called off on CANCELLED. If quiet
    /// hours move the hold, the timeline returns only the later SCHEDULED entry.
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
    /// Activity status. Outbound: QUEUED, PROCESSED, ROUTED, SCHEDULED, SENT, DELIVERED,
    /// READ, FAILED, CANCELLED, FILTERED, BLOCKED. Inbound (from contact): RECEIVED (terminal).
    /// </summary>
    public string? Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("status");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("status", value);
        }
    }

    /// <summary>
    /// When this activity occurred
    /// </summary>
    public DateTimeOffset? Timestamp
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("timestamp");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("timestamp", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ActiveContactPrice;
        _ = this.Description;
        _ = this.From;
        _ = this.Price;
        _ = this.Reason;
        _ = this.ReasonCode;
        _ = this.ScheduledAt;
        _ = this.Status;
        _ = this.Timestamp;
    }

    public MessageActivity() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MessageActivity(MessageActivity messageActivity)
        : base(messageActivity) { }
#pragma warning restore CS8618

    public MessageActivity(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MessageActivity(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MessageActivityFromRaw.FromRawUnchecked"/>
    public static MessageActivity FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MessageActivityFromRaw : IFromRawJson<MessageActivity>
{
    /// <inheritdoc/>
    public MessageActivity FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        MessageActivity.FromRawUnchecked(rawData);
}
