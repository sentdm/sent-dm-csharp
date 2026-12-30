using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

namespace Sentdm.Models.Messages;

/// <summary>
/// What one recipient of a send got, as the API reports it.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<MessageRecipient, MessageRecipientFromRaw>))]
public sealed record class MessageRecipient : JsonModel
{
    /// <summary>
    /// Body preview when available. Automatic routing can show an SMS preview before
    /// the final channel is selected. A preview longer than 4,096 characters is
    /// cut there. Simulated recipients can omit it.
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
    /// Requested channel: sms, whatsapp, rcs or mms. Automatic routing returns sent
    /// on live requests and can be null in sandbox.
    /// </summary>
    public string? Channel
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("channel");
        }
        init { this._rawData.Set("channel", value); }
    }

    /// <summary>
    /// Identifier for tracking this recipient's message.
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
    /// Recipient as supplied, which can omit the leading plus.
    /// </summary>
    public string? To
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("to");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("to", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Body;
        _ = this.Channel;
        _ = this.MessageID;
        _ = this.To;
    }

    public MessageRecipient() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MessageRecipient(MessageRecipient messageRecipient)
        : base(messageRecipient) { }
#pragma warning restore CS8618

    public MessageRecipient(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MessageRecipient(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MessageRecipientFromRaw.FromRawUnchecked"/>
    public static MessageRecipient FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MessageRecipientFromRaw : IFromRawJson<MessageRecipient>
{
    /// <inheritdoc/>
    public MessageRecipient FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        MessageRecipient.FromRawUnchecked(rawData);
}
