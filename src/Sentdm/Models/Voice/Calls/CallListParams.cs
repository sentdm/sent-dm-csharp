using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Voice.Calls;

/// <summary>
/// Retrieves a paginated list of your calls, most recent first. Filter by direction,
/// status, the owning number, the mode (inapp, or agent for calls your voice agents
/// answered), the agent that answered, and the time the call started (from and to
/// are inclusive). Each call carries the phone number it was connected to, the caller
/// id it showed, and the billed legs with what each cost. Use the call webhooks
/// for real-time updates; this list is for looking calls up afterwards.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class CallListParams : ParamsBase
{
    /// <summary>
    /// Optional filter on the voice agent that answered the call, such as agent_9f2ab000-0000-4000-8000-000000000001
    /// </summary>
    public string? AgentID {
        get {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>(
                "agent_id"
            );
        }
        init { this._rawQueryData.Set("agent_id", value); }
    }

    /// <summary>
    /// Optional direction filter: outbound for calls placed from your app, inbound
    /// for calls to one of your numbers
    /// </summary>
    public ApiEnum<string, Direction>? Direction {
        get {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<ApiEnum<string, Direction>>(
                "direction"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawQueryData.Set("direction", value);
        }
    }

    /// <summary>
    /// Only calls started at or after this time (ISO 8601)
    /// </summary>
    public DateTimeOffset? From {
        get {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>(
                "from"
            );
        }
        init { this._rawQueryData.Set("from", value); }
    }

    /// <summary>
    /// Optional mode filter: inapp for calls routed by your number's callback URL,
    /// agent for calls one of your voice agents answered
    /// </summary>
    public ApiEnum<string, Mode>? Mode {
        get {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<ApiEnum<string, Mode>>(
                "mode"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawQueryData.Set("mode", value);
        }
    }

    /// <summary>
    /// Optional filter on the number that owns the call, one of your voice-enabled
    /// numbers in E.164 format
    /// </summary>
    public string? Number {
        get {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>(
                "number"
            );
        }
        init { this._rawQueryData.Set("number", value); }
    }

    /// <summary>
    /// Page number (1-indexed)
    /// </summary>
    public int? Page {
        get {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<int>(
                "page"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawQueryData.Set("page", value);
        }
    }

    /// <summary>
    /// Number of items per page
    /// </summary>
    public int? PageSize {
        get {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<int>(
                "page_size"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawQueryData.Set("page_size", value);
        }
    }

    /// <summary>
    /// Optional status filter: initiated, ringing, answered, completed, failed,
    /// no_answer or rejected
    /// </summary>
    public ApiEnum<string, Status>? Status {
        get {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<ApiEnum<string, Status>>(
                "status"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawQueryData.Set("status", value);
        }
    }

    /// <summary>
    /// Only calls started at or before this time (ISO 8601)
    /// </summary>
    public DateTimeOffset? To {
        get {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>(
                "to"
            );
        }
        init { this._rawQueryData.Set("to", value); }
    }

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

    public CallListParams ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public CallListParams (CallListParams callListParams) : base(callListParams)
    {  }
    #pragma warning restore CS8618

    public CallListParams (
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    CallListParams (
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }
    #pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static CallListParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData)
        ) ;
    }

    public override string ToString()
    =>JsonSerializer.Serialize(FriendlyJsonPrinter.PrintValue(new Dictionary<string, JsonElement>(

    )
    {
        ["HeaderData"] = FriendlyJsonPrinter.PrintValue(JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())),
        ["QueryData"] = FriendlyJsonPrinter.PrintValue(JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())),
    }), ModelBase.ToStringSerializerOptions);

    public virtual bool Equals(CallListParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)&&this._rawQueryData.Equals(other._rawQueryData) ;
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/') + "/v3/voice/calls"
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

/// <summary>
/// Optional direction filter: outbound for calls placed from your app, inbound for
/// calls to one of your numbers
/// </summary>
[JsonConverter(typeof(DirectionConverter))]
public enum Direction
{
    Outbound, Inbound
}

sealed class DirectionConverter : JsonConverter<Direction>
{
    public override Direction Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "outbound"=>Direction.Outbound,
            "inbound"=>Direction.Inbound,
            _ =>(Direction)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer, Direction value, JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            Direction.Outbound=>"outbound",
            Direction.Inbound=>"inbound",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}

/// <summary>
/// Optional mode filter: inapp for calls routed by your number's callback URL, agent
/// for calls one of your voice agents answered
/// </summary>
[JsonConverter(typeof(ModeConverter))]
public enum Mode
{
    Inapp, Agent
}

sealed class ModeConverter : JsonConverter<Mode>
{
    public override Mode Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        { "inapp"=>Mode.Inapp, "agent"=>Mode.Agent, _ =>(Mode)(-1) };
    }

    public override void Write(
        Utf8JsonWriter writer, Mode value, JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            Mode.Inapp=>"inapp",
            Mode.Agent=>"agent",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}

/// <summary>
/// Optional status filter: initiated, ringing, answered, completed, failed, no_answer
/// or rejected
/// </summary>
[JsonConverter(typeof(StatusConverter))]
public enum Status
{
    Initiated, Ringing, Answered, Completed, Failed, NoAnswer, Rejected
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
            "INITIATED"=>Status.Initiated,
            "RINGING"=>Status.Ringing,
            "ANSWERED"=>Status.Answered,
            "COMPLETED"=>Status.Completed,
            "FAILED"=>Status.Failed,
            "NO_ANSWER"=>Status.NoAnswer,
            "REJECTED"=>Status.Rejected,
            _ =>(Status)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer, Status value, JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            Status.Initiated=>"INITIATED",
            Status.Ringing=>"RINGING",
            Status.Answered=>"ANSWERED",
            Status.Completed=>"COMPLETED",
            Status.Failed=>"FAILED",
            Status.NoAnswer=>"NO_ANSWER",
            Status.Rejected=>"REJECTED",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}