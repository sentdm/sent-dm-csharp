using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

namespace Sentdm.Models.Messages;

[JsonConverter(typeof(JsonModelConverter<MessageButton, MessageButtonFromRaw>))]
public sealed record class MessageButton : JsonModel
{
    /// <summary>
    /// The event a calendar button adds: title, start and end as ISO 8601 date-times,
    /// and a description.
    /// </summary>
    public Event? Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Event>("event");
        }
        init { this._rawData.Set("event", value); }
    }

    /// <summary>
    /// The place a view_location button shows: its coordinates, and the label on
    /// the pin.
    /// </summary>
    public Location? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Location>("location");
        }
        init { this._rawData.Set("location", value); }
    }

    public string? PostbackData
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("postbackData");
        }
        init { this._rawData.Set("postbackData", value); }
    }

    public string? Text
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("text");
        }
        init { this._rawData.Set("text", value); }
    }

    public string? Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("type");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("type", value);
        }
    }

    public string? Value
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("value");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("value", value);
        }
    }

    /// <summary>
    /// A url button whose page RCS opens inside the chat: FULL, HALF or TALL, as
    /// Google names the sizes. Null opens it in the browser.
    /// </summary>
    public string? Webview
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("webview");
        }
        init { this._rawData.Set("webview", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Event?.Validate();
        this.Location?.Validate();
        _ = this.PostbackData;
        _ = this.Text;
        _ = this.Type;
        _ = this.Value;
        _ = this.Webview;
    }

    public MessageButton() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MessageButton(MessageButton messageButton)
        : base(messageButton) { }
#pragma warning restore CS8618

    public MessageButton(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MessageButton(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MessageButtonFromRaw.FromRawUnchecked"/>
    public static MessageButton FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MessageButtonFromRaw : IFromRawJson<MessageButton>
{
    /// <inheritdoc/>
    public MessageButton FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        MessageButton.FromRawUnchecked(rawData);
}

/// <summary>
/// The event a calendar button adds: title, start and end as ISO 8601 date-times,
/// and a description.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Event, EventFromRaw>))]
public sealed record class Event : JsonModel
{
    public string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    public string? End
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("end");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("end", value);
        }
    }

    public string? Start
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("start");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("start", value);
        }
    }

    public string? Title
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("title");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("title", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Description;
        _ = this.End;
        _ = this.Start;
        _ = this.Title;
    }

    public Event() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Event(Event event_)
        : base(event_) { }
#pragma warning restore CS8618

    public Event(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Event(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="EventFromRaw.FromRawUnchecked"/>
    public static Event FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class EventFromRaw : IFromRawJson<Event>
{
    /// <inheritdoc/>
    public Event FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Event.FromRawUnchecked(rawData);
}

/// <summary>
/// The place a view_location button shows: its coordinates, and the label on the pin.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Location, LocationFromRaw>))]
public sealed record class Location : JsonModel
{
    public string? Label
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("label");
        }
        init { this._rawData.Set("label", value); }
    }

    public string? Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("latitude");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("latitude", value);
        }
    }

    public string? Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("longitude");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("longitude", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Label;
        _ = this.Latitude;
        _ = this.Longitude;
    }

    public Location() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Location(Location location)
        : base(location) { }
#pragma warning restore CS8618

    public Location(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Location(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LocationFromRaw.FromRawUnchecked"/>
    public static Location FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class LocationFromRaw : IFromRawJson<Location>
{
    /// <inheritdoc/>
    public Location FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Location.FromRawUnchecked(rawData);
}
