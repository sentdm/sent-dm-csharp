using System = System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Channels.Markets;

/// <summary>
/// Every market you send SMS in, each with its sender, where that sender stands,
/// and what its compliance holds.
///
/// <para>The same entries `GET /v3/channels` reports under `sms`, and the same shape
/// `GET /v3/channels/sms/{country}/{type}` returns for one of them — so a list, a
/// member read and the all-channels read cannot describe a market differently.</para>
///
/// <para>Send `x-profile-id` with an organization key to list one of your profiles' markets.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class MarketListParams : ParamsBase
{
    public ApiEnum<string, MarketListParamsChannel>? Channel { get; init; }

    public string? XProfileID {
        get {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableClass<string>(
                "x-profile-id"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawHeaderData.Set("x-profile-id", value);
        }
    }

    public MarketListParams ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public MarketListParams (MarketListParams marketListParams) : base(
        marketListParams
    )
    { this.Channel = marketListParams.Channel; }
    #pragma warning restore CS8618

    public MarketListParams (
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    MarketListParams (
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        ApiEnum<string, MarketListParamsChannel> channel
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.Channel = channel;
    }
    #pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static MarketListParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        ApiEnum<string, MarketListParamsChannel> channel
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            channel
        ) ;
    }

    public override string ToString()
    =>JsonSerializer.Serialize(FriendlyJsonPrinter.PrintValue(new Dictionary<string, JsonElement>(

    )
    {
        ["Channel"] = JsonSerializer.SerializeToElement(this.Channel),
        ["HeaderData"] = FriendlyJsonPrinter.PrintValue(JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())),
        ["QueryData"] = FriendlyJsonPrinter.PrintValue(JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())),
    }), ModelBase.ToStringSerializerOptions);

    public virtual bool Equals(MarketListParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.Channel?.Equals(other.Channel) ?? other.Channel == null)&&this._rawHeaderData.Equals(other._rawHeaderData)&&this._rawQueryData.Equals(other._rawQueryData) ;
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/') + string.Format("/v3/channels/{0}",
            this.Channel?.Raw())
        )
        {
            Query = this.QueryString(options)
        }.Uri ;
    }

    internal override void AddHeadersToRequest(
        HttpRequestMessage request, ClientOptions options
    )
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    { return 0; }
}

[JsonConverter(typeof(MarketListParamsChannelConverter))]
public enum MarketListParamsChannel
{
    Sms
}

sealed class MarketListParamsChannelConverter : JsonConverter<MarketListParamsChannel>
{
    public override MarketListParamsChannel Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "sms"=>MarketListParamsChannel.Sms,
            _ =>(MarketListParamsChannel)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        MarketListParamsChannel value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            MarketListParamsChannel.Sms=>"sms",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}