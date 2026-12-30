using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Channels.Whatsapp;

/// <summary>
/// Local WhatsApp status. An active row is ACTIVE. Otherwise, a missing account
/// or             phone number ID means ACTION_NEEDED, and having both means PROVISIONING.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<WhatsappChannel, WhatsappChannelFromRaw>))]
public sealed record class WhatsappChannel : JsonModel
{
    /// <summary>
    /// Owner business from the organization's shared-account listing.
    /// </summary>
    public string? OwnerBusinessID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("owner_business_id");
        }
        init { this._rawData.Set("owner_business_id", value); }
    }

    /// <summary>
    /// The Meta phone-number id the profile sends from, or null when the account
    /// is connected but no number has been named yet. Select a number to resolve ACTION_NEEDED.
    /// </summary>
    public string? PhoneNumberID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("phone_number_id");
        }
        init { this._rawData.Set("phone_number_id", value); }
    }

    /// <summary>
    /// A sentence for reason_code, saying what to do where it is yours. Omitted while ACTIVE.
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
    /// Why the account is not ACTIVE, as a stable code: an ErrorCodes CHANNEL_xxx
    /// value such as CHANNEL_001 (something you owe) or CHANNEL_009 (under review).
    /// Switch on this rather than on reason. Omitted while ACTIVE. Read-only; when
    /// nothing more specific is known it is the generic reason for the status.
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
    /// The WhatsApp sender's UUID, usable in agent channels.sender_ids. Omitted where
    /// nothing is stored yet, as in a sandbox answer.
    /// </summary>
    public string? SenderID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("sender_id");
        }
        init { this._rawData.Set("sender_id", value); }
    }

    /// <summary>
    /// The organization's recorded solution for a shared account. Null for its own account.
    /// </summary>
    public string? SolutionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("solution_id");
        }
        init { this._rawData.Set("solution_id", value); }
    }

    /// <summary>
    /// Read-only. Never carries a token — the row holds that and it is not returned.
    /// ACTION_NEEDED when no account is connected or the account has no phone number:
    /// both are yours to do.
    /// </summary>
    public ApiEnum<string, Status>? Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Status>>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    public string? WabaID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("waba_id");
        }
        init { this._rawData.Set("waba_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.OwnerBusinessID;
        _ = this.PhoneNumberID;
        _ = this.Reason;
        _ = this.ReasonCode;
        _ = this.SenderID;
        _ = this.SolutionID;
        this.Status?.Validate();
        _ = this.WabaID;
    }

    public WhatsappChannel() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public WhatsappChannel(WhatsappChannel whatsappChannel)
        : base(whatsappChannel) { }
#pragma warning restore CS8618

    public WhatsappChannel(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    WhatsappChannel(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="WhatsappChannelFromRaw.FromRawUnchecked"/>
    public static WhatsappChannel FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class WhatsappChannelFromRaw : IFromRawJson<WhatsappChannel>
{
    /// <inheritdoc/>
    public WhatsappChannel FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        WhatsappChannel.FromRawUnchecked(rawData);
}

/// <summary>
/// Read-only. Never carries a token — the row holds that and it is not returned.
/// ACTION_NEEDED when no account is connected or the account has no phone number:
/// both are yours to do.
/// </summary>
[JsonConverter(typeof(StatusConverter))]
public enum Status
{
    /// <summary>
    /// We are working on it and there is nothing for you to do — a number is being
    /// procured, or a registration is being assembled. Minutes to hours.
    /// </summary>
    Provisioning,

    /// <summary>
    /// **Waiting on you.** Something the market asks for has not been supplied,
    /// a regulator rejected what was, or we have asked you to correct and resubmit
    /// your identity data. Nothing progresses until you act. For an SMS market,
    /// `GET /v3/channels/sms/{country}/{type}` names what it wants and `PATCH` on
    /// the same path supplies it — compliance values, documents and numbers alike.
    /// </summary>
    ActionNeeded,

    /// <summary>
    /// Legacy value retained for compatibility.
    /// </summary>
    PendingReview,

    /// <summary>
    /// Can carry traffic now. A channel a sender profile runs on its organization's
    /// reads `ACTIVE` too — it sends, which is what the field is about.
    /// </summary>
    Active,

    /// <summary>
    /// Legacy value retained for compatibility.
    /// </summary>
    Inactive,
}

sealed class StatusConverter : JsonConverter<Status>
{
    public override Status Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "PROVISIONING" => Status.Provisioning,
            "ACTION_NEEDED" => Status.ActionNeeded,
            "PENDING_REVIEW" => Status.PendingReview,
            "ACTIVE" => Status.Active,
            "INACTIVE" => Status.Inactive,
            _ => (Status)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Status value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Status.Provisioning => "PROVISIONING",
                Status.ActionNeeded => "ACTION_NEEDED",
                Status.PendingReview => "PENDING_REVIEW",
                Status.Active => "ACTIVE",
                Status.Inactive => "INACTIVE",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
