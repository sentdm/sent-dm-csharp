using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

namespace Sentdm.Models.Templates;

/// <summary>
/// Aliases: List message, List picker. Group: Lists and pickers. Usage: Map it to
/// the Viber list message or the Apple list picker; the body is the list's prompt.
/// Let the recipient pick from a menu; elsewhere a good candidate to simplify into
/// reply buttons or numbered lines in the body.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<StlList, StlListFromRaw>))]
public sealed record class StlList : JsonModel
{
    /// <summary>
    /// Aliases: Sections. Group: Lists and pickers. Usage: Map each item to an Apple
    /// list picker section; Viber takes one section. Group the options; merge them
    /// into one section where a channel has no sections.
    /// </summary>
    public required IReadOnlyList<Section> Sections
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Section>>("sections");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Section>>(
                "sections",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Sections)
        {
            item.Validate();
        }
    }

    public StlList() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public StlList(StlList stlList)
        : base(stlList) { }
#pragma warning restore CS8618

    public StlList(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    StlList(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="StlListFromRaw.FromRawUnchecked"/>
    public static StlList FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public StlList(IReadOnlyList<Section> sections)
        : this()
    {
        this.Sections = sections;
    }
}

class StlListFromRaw : IFromRawJson<StlList>
{
    /// <inheritdoc/>
    public StlList FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        StlList.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Section, SectionFromRaw>))]
public sealed record class Section : JsonModel
{
    /// <summary>
    /// Aliases: Selectable replies, Items. Group: Lists and pickers. Usage: Map
    /// each item to one list option. Show the options to pick from; past a channel's
    /// count (Viber 2–5), drop the last items.
    /// </summary>
    public required IReadOnlyList<Item> Items
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Item>>("items");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Item>>(
                "items",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Aliases: Multi-select. Group: Lists and pickers. Usage: Map it to the Apple
    /// per-section multi-select flag. Let the recipient pick more than one option;
    /// where a channel allows one pick only, a good candidate to remove.
    /// </summary>
    public bool? Multiple
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("multiple");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("multiple", value);
        }
    }

    /// <summary>
    /// Aliases: Section title. Group: Lists and pickers. Usage: Map it to the Apple
    /// list picker section title. Name a group of options; drop it where a channel
    /// has no sections.
    /// </summary>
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
        foreach (var item in this.Items)
        {
            item.Validate();
        }
        _ = this.Multiple;
        _ = this.Title;
    }

    public Section() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Section(Section section)
        : base(section) { }
#pragma warning restore CS8618

    public Section(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Section(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SectionFromRaw.FromRawUnchecked"/>
    public static Section FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Section(IReadOnlyList<Item> items)
        : this()
    {
        this.Items = items;
    }
}

class SectionFromRaw : IFromRawJson<Section>
{
    /// <inheritdoc/>
    public Section FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Section.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Item, ItemFromRaw>))]
public sealed record class Item : JsonModel
{
    /// <summary>
    /// Aliases: none. Group: Lists and pickers. Usage: Send it back as the answer
    /// when the option is picked. Keep it on every channel that has lists.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// Aliases: Item title. Group: Lists and pickers. Usage: Map it to the option's
    /// text. Name the option; never remove it.
    /// </summary>
    public required string Title
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("title");
        }
        init { this._rawData.Set("title", value); }
    }

    /// <summary>
    /// Aliases: Item image. Group: Lists and pickers. Usage: Map it to the Apple
    /// list picker item image (60×60 pt, 180 px @3x). Show a picture beside the option;
    /// drop it on Viber.
    /// </summary>
    public string? Image
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("image");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("image", value);
        }
    }

    /// <summary>
    /// Aliases: Item subtitle. Group: Lists and pickers. Usage: Map it to the WhatsApp
    /// list row description (72 characters) or the Apple list picker item subtitle.
    /// Add a second line to the option; drop it on Viber.
    /// </summary>
    public string? Subtitle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("subtitle");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("subtitle", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Title;
        _ = this.Image;
        _ = this.Subtitle;
    }

    public Item() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Item(Item item)
        : base(item) { }
#pragma warning restore CS8618

    public Item(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Item(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ItemFromRaw.FromRawUnchecked"/>
    public static Item FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ItemFromRaw : IFromRawJson<Item>
{
    /// <inheritdoc/>
    public Item FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Item.FromRawUnchecked(rawData);
}
