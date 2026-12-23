using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Messages;

[JsonConverter(typeof(JsonModelConverter<MessageButton, MessageButtonFromRaw>))]
public sealed record class MessageButton : JsonModel
{
    /// <summary>
    /// A calendar button's event, which RCS adds to the phone's calendar; null on
    /// every other button.
    /// </summary>
    public Event? Event {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Event>(
                "event"
            );
        }
        init { this._rawData.Set("event", value); }
    }

    /// <summary>
    /// A view_location button's place, which RCS opens in the phone's maps app;
    /// null on every other button.
    /// </summary>
    public Location? Location {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Location>(
                "location"
            );
        }
        init { this._rawData.Set("location", value); }
    }

    public string? PostbackData {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "postbackData"
            );
        }
        init { this._rawData.Set("postbackData", value); }
    }

    public string? Text {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "text"
            );
        }
        init { this._rawData.Set("text", value); }
    }

    public string? Type {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "type"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("type", value);
        }
    }

    public string? Value {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "value"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("value", value);
        }
    }

    /// <summary>
    /// A url button whose page RCS opens inside the chat: FULL, HALF or TALL, as
    /// Google names the sizes. Null opens it in the browser.
    /// </summary>
    public string? Webview {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "webview"
            );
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

    public MessageButton ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public MessageButton (MessageButton messageButton) : base(messageButton)
    {  }
    #pragma warning restore CS8618

    public MessageButton (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    MessageButton (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="MessageButtonFromRaw.FromRawUnchecked"/>
    public static MessageButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class MessageButtonFromRaw : IFromRawJson<MessageButton>
{
    /// <inheritdoc/>
    public MessageButton FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>MessageButton.FromRawUnchecked(rawData);
}

/// <summary>
/// A calendar button's event, which RCS adds to the phone's calendar; null on every
/// other button.
/// </summary>
[JsonConverter(typeof(EventConverter))]
public record class Event : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public Event (
        SentDmServicesCommonEntitiesMessageButtonEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public Event (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="SentDmServicesCommonEntitiesMessageButtonEvent"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickSentDmServicesCommonEntitiesMessageButton(out var value)) {
///     // `value` is of type `SentDmServicesCommonEntitiesMessageButtonEvent`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickSentDmServicesCommonEntitiesMessageButton(
        [NotNullWhen(true)] out SentDmServicesCommonEntitiesMessageButtonEvent? value
    )
    {
        value =this.Value as SentDmServicesCommonEntitiesMessageButtonEvent ;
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
///     (SentDmServicesCommonEntitiesMessageButtonEvent value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<SentDmServicesCommonEntitiesMessageButtonEvent> sentDmServicesCommonEntitiesMessageButton,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case SentDmServicesCommonEntitiesMessageButtonEvent value:
                sentDmServicesCommonEntitiesMessageButton(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of Event");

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
///     (SentDmServicesCommonEntitiesMessageButtonEvent value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<SentDmServicesCommonEntitiesMessageButtonEvent, T> sentDmServicesCommonEntitiesMessageButton,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            SentDmServicesCommonEntitiesMessageButtonEvent value=>sentDmServicesCommonEntitiesMessageButton(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of Event")
        } ;
    }

    public static implicit operator Event (
        SentDmServicesCommonEntitiesMessageButtonEvent value
    )=> new(value) ;

    public static implicit operator Event (JsonElement value)=> new(value) ;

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
            throw new SentInvalidDataException("Data did not match any variant of Event");
        }
        this.Switch((sentDmServicesCommonEntitiesMessageButton) => sentDmServicesCommonEntitiesMessageButton.Validate(),
        (_) => {});
    }

    public virtual bool Equals(Event? other)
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
            SentDmServicesCommonEntitiesMessageButtonEvent _=>0,
            JsonElement _=>1,
            _ =>-1
        } ;
    }
}sealed class EventConverter : JsonConverter<Event?>
{
    public override Event? Read(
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
            var deserialized = JsonSerializer.Deserialize<SentDmServicesCommonEntitiesMessageButtonEvent>(element, options);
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
        Utf8JsonWriter writer, Event? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}/// <summary>
/// The event a calendar button adds: title, start and end as ISO 8601 date-times,
/// and a description.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<SentDmServicesCommonEntitiesMessageButtonEvent, SentDmServicesCommonEntitiesMessageButtonEventFromRaw>))]
public sealed record class SentDmServicesCommonEntitiesMessageButtonEvent : JsonModel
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

    public string? End {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "end"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("end", value);
        }
    }

    public string? Start {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "start"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("start", value);
        }
    }

    public string? Title {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "title"
            );
        }
        init {
            if (value == null) {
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

    public SentDmServicesCommonEntitiesMessageButtonEvent ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public SentDmServicesCommonEntitiesMessageButtonEvent (
        SentDmServicesCommonEntitiesMessageButtonEvent sentDmServicesCommonEntitiesMessageButtonEvent
    ) : base(sentDmServicesCommonEntitiesMessageButtonEvent)
    {  }
    #pragma warning restore CS8618

    public SentDmServicesCommonEntitiesMessageButtonEvent (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    SentDmServicesCommonEntitiesMessageButtonEvent (
        FrozenDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="SentDmServicesCommonEntitiesMessageButtonEventFromRaw.FromRawUnchecked"/>
    public static SentDmServicesCommonEntitiesMessageButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}class SentDmServicesCommonEntitiesMessageButtonEventFromRaw : IFromRawJson<SentDmServicesCommonEntitiesMessageButtonEvent>
{
    /// <inheritdoc/>
    public SentDmServicesCommonEntitiesMessageButtonEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>SentDmServicesCommonEntitiesMessageButtonEvent.FromRawUnchecked(rawData);
}/// <summary>
/// A view_location button's place, which RCS opens in the phone's maps app; null
/// on every other button.
/// </summary>
[JsonConverter(typeof(LocationConverter))]
public record class Location : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public Location (
        SentDmServicesCommonEntitiesMessageButtonLocation value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public Location (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="SentDmServicesCommonEntitiesMessageButtonLocation"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickSentDmServicesCommonEntitiesMessageButton(out var value)) {
///     // `value` is of type `SentDmServicesCommonEntitiesMessageButtonLocation`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickSentDmServicesCommonEntitiesMessageButton(
        [NotNullWhen(true)] out SentDmServicesCommonEntitiesMessageButtonLocation? value
    )
    {
        value =this.Value as SentDmServicesCommonEntitiesMessageButtonLocation ;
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
///     (SentDmServicesCommonEntitiesMessageButtonLocation value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<SentDmServicesCommonEntitiesMessageButtonLocation> sentDmServicesCommonEntitiesMessageButton,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case SentDmServicesCommonEntitiesMessageButtonLocation value:
                sentDmServicesCommonEntitiesMessageButton(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of Location");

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
///     (SentDmServicesCommonEntitiesMessageButtonLocation value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<SentDmServicesCommonEntitiesMessageButtonLocation, T> sentDmServicesCommonEntitiesMessageButton,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            SentDmServicesCommonEntitiesMessageButtonLocation value=>sentDmServicesCommonEntitiesMessageButton(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of Location")
        } ;
    }

    public static implicit operator Location (
        SentDmServicesCommonEntitiesMessageButtonLocation value
    )=> new(value) ;

    public static implicit operator Location (JsonElement value)=> new(value) ;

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
            throw new SentInvalidDataException("Data did not match any variant of Location");
        }
        this.Switch((sentDmServicesCommonEntitiesMessageButton) => sentDmServicesCommonEntitiesMessageButton.Validate(),
        (_) => {});
    }

    public virtual bool Equals(Location? other)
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
            SentDmServicesCommonEntitiesMessageButtonLocation _=>0,
            JsonElement _=>1,
            _ =>-1
        } ;
    }
}sealed class LocationConverter : JsonConverter<Location?>
{
    public override Location? Read(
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
            var deserialized = JsonSerializer.Deserialize<SentDmServicesCommonEntitiesMessageButtonLocation>(element, options);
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
        Utf8JsonWriter writer, Location? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}/// <summary>
/// The place a view_location button shows: its coordinates, and the label on the pin.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<SentDmServicesCommonEntitiesMessageButtonLocation, SentDmServicesCommonEntitiesMessageButtonLocationFromRaw>))]
public sealed record class SentDmServicesCommonEntitiesMessageButtonLocation : JsonModel
{
    public string? Label {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "label"
            );
        }
        init { this._rawData.Set("label", value); }
    }

    public string? Latitude {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "latitude"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("latitude", value);
        }
    }

    public string? Longitude {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "longitude"
            );
        }
        init {
            if (value == null) {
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

    public SentDmServicesCommonEntitiesMessageButtonLocation ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public SentDmServicesCommonEntitiesMessageButtonLocation (
        SentDmServicesCommonEntitiesMessageButtonLocation sentDmServicesCommonEntitiesMessageButtonLocation
    ) : base(sentDmServicesCommonEntitiesMessageButtonLocation)
    {  }
    #pragma warning restore CS8618

    public SentDmServicesCommonEntitiesMessageButtonLocation (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    SentDmServicesCommonEntitiesMessageButtonLocation (
        FrozenDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="SentDmServicesCommonEntitiesMessageButtonLocationFromRaw.FromRawUnchecked"/>
    public static SentDmServicesCommonEntitiesMessageButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}class SentDmServicesCommonEntitiesMessageButtonLocationFromRaw : IFromRawJson<SentDmServicesCommonEntitiesMessageButtonLocation>
{
    /// <inheritdoc/>
    public SentDmServicesCommonEntitiesMessageButtonLocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>SentDmServicesCommonEntitiesMessageButtonLocation.FromRawUnchecked(rawData);
}