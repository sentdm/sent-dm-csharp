using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Webhooks;

/// <summary>
/// Pagination metadata for list responses
/// </summary>
[JsonConverter(typeof(JsonModelConverter<PaginationMeta, PaginationMetaFromRaw>))]
public sealed record class PaginationMeta : JsonModel
{
    /// <summary>
    /// Always null. v3 pages by page and page_size; no endpoint has ever produced
    /// a cursor, so nothing was ever populated here.              Retained because
    /// every paginated v3 response published "cursors": null, and a field going
    /// from null to absent is the kind of difference that is invisible until some
    /// client's schema validation is stricter than ours. It is deprecated rather
    /// than removed so that stops being true on a date somebody chooses.
    /// </summary>
    [Obsolete("deprecated")]
    public Cursors? Cursors {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Cursors>(
                "cursors"
            );
        }
        init { this._rawData.Set("cursors", value); }
    }

    /// <summary>
    /// Whether there are more pages after this one
    /// </summary>
    public bool? HasMore {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>(
                "has_more"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("has_more", value);
        }
    }

    /// <summary>
    /// Current page number (1-indexed)
    /// </summary>
    public int? Page {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>(
                "page"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("page", value);
        }
    }

    /// <summary>
    /// Number of items per page
    /// </summary>
    public int? PageSize {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>(
                "page_size"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("page_size", value);
        }
    }

    /// <summary>
    /// Total number of items across all pages
    /// </summary>
    public int? TotalCount {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>(
                "total_count"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("total_count", value);
        }
    }

    /// <summary>
    /// Total number of pages
    /// </summary>
    public int? TotalPages {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>(
                "total_pages"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("total_pages", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Cursors?.Validate();
        _ = this.HasMore;
        _ = this.Page;
        _ = this.PageSize;
        _ = this.TotalCount;
        _ = this.TotalPages;
    }

    public PaginationMeta ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public PaginationMeta (PaginationMeta paginationMeta) : base(paginationMeta)
    {  }
    #pragma warning restore CS8618

    public PaginationMeta (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    PaginationMeta (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="PaginationMetaFromRaw.FromRawUnchecked"/>
    public static PaginationMeta FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class PaginationMetaFromRaw : IFromRawJson<PaginationMeta>
{
    /// <inheritdoc/>
    public PaginationMeta FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>PaginationMeta.FromRawUnchecked(rawData);
}

/// <summary>
/// Always null. v3 pages by page and page_size; no endpoint has ever produced a
/// cursor, so nothing was ever populated here.              Retained because every
/// paginated v3 response published "cursors": null, and a field going from null
/// to absent is the kind of difference that is invisible until some client's schema
/// validation is stricter than ours. It is deprecated rather than removed so that
/// stops being true on a date somebody chooses.
/// </summary>
[Obsolete("deprecated")][JsonConverter(typeof(CursorsConverter))]
public record class Cursors : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public Cursors (PaginationCursors value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Cursors (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="PaginationCursors"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickPagination(out var value)) {
///     // `value` is of type `PaginationCursors`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickPagination(
        [NotNullWhen(true)] out PaginationCursors? value
    )
    {
        value =this.Value as PaginationCursors ;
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
///     (PaginationCursors value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<PaginationCursors> pagination, Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case PaginationCursors value:
                pagination(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of Cursors");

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
///     (PaginationCursors value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (Func<PaginationCursors, T> pagination, Func<JsonElement, T> jsonElement)
    {
        return this.Value switch
        {
            PaginationCursors value=>pagination(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of Cursors")
        } ;
    }

    public static implicit operator Cursors (
        PaginationCursors value
    )=> new(value) ;

    public static implicit operator Cursors (JsonElement value)=> new(value) ;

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
            throw new SentInvalidDataException("Data did not match any variant of Cursors");
        }
        this.Switch((pagination) => pagination.Validate(), (_) => {});
    }

    public virtual bool Equals(Cursors? other)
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
        { PaginationCursors _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class CursorsConverter : JsonConverter<Cursors?>
{
    public override Cursors? Read(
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
            var deserialized = JsonSerializer.Deserialize<PaginationCursors>(element, options);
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
        Utf8JsonWriter writer, Cursors? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}