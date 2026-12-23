using System;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Voice.Calls;

namespace Sentdm.Tests.Models.Voice.Calls;

public class CallListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {


        var parameters = new CallListParams
        {
            AgentID = "agent_id",Direction = Direction.Outbound,From = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),Mode = Mode.Inapp,Number = "number",Page = 1,PageSize = 1,Status = Status.Initiated,To = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        string expectedAgentID = "agent_id";
        ApiEnum<string, Direction> expectedDirection = Direction.Outbound;
        DateTimeOffset expectedFrom = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Mode> expectedMode = Mode.Inapp;
        string expectedNumber = "number";
        int expectedPage = 1;
        int expectedPageSize = 1;
        ApiEnum<string, Status> expectedStatus = Status.Initiated;
        DateTimeOffset expectedTo = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedAgentID, parameters.AgentID);
        Assert.Equal(expectedDirection, parameters.Direction);
        Assert.Equal(expectedFrom, parameters.From);
        Assert.Equal(expectedMode, parameters.Mode);
        Assert.Equal(expectedNumber, parameters.Number);
        Assert.Equal(expectedPage, parameters.Page);
        Assert.Equal(expectedPageSize, parameters.PageSize);
        Assert.Equal(expectedStatus, parameters.Status);
        Assert.Equal(expectedTo, parameters.To);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new CallListParams
        {
            AgentID = "agent_id",From = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),Number = "number",To = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Null(parameters.Direction);
        Assert.False(parameters.RawQueryData.ContainsKey("direction"));Assert.Null(parameters.Mode);
        Assert.False(parameters.RawQueryData.ContainsKey("mode"));Assert.Null(parameters.Page);
        Assert.False(parameters.RawQueryData.ContainsKey("page"));Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));Assert.Null(parameters.Status);
        Assert.False(parameters.RawQueryData.ContainsKey("status"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {


        var parameters = new CallListParams
        {
            AgentID = "agent_id",From = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),Number = "number",To = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            Direction = null,Mode = null,Page = null,PageSize = null,Status = null,XProfileID = null,
        };

        Assert.Null(parameters.Direction);
        Assert.False(parameters.RawQueryData.ContainsKey("direction"));Assert.Null(parameters.Mode);
        Assert.False(parameters.RawQueryData.ContainsKey("mode"));Assert.Null(parameters.Page);
        Assert.False(parameters.RawQueryData.ContainsKey("page"));Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));Assert.Null(parameters.Status);
        Assert.False(parameters.RawQueryData.ContainsKey("status"));Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));

    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new CallListParams
        {
            Direction = Direction.Outbound,Mode = Mode.Inapp,Page = 1,PageSize = 1,Status = Status.Initiated,XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Assert.Null(parameters.AgentID);
        Assert.False(parameters.RawQueryData.ContainsKey("agent_id"));Assert.Null(parameters.From);
        Assert.False(parameters.RawQueryData.ContainsKey("from"));Assert.Null(parameters.Number);
        Assert.False(parameters.RawQueryData.ContainsKey("number"));Assert.Null(parameters.To);
        Assert.False(parameters.RawQueryData.ContainsKey("to"));

    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {


        var parameters = new CallListParams
        {
            Direction = Direction.Outbound,Mode = Mode.Inapp,Page = 1,PageSize = 1,Status = Status.Initiated,XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",

            AgentID = null,From = null,Number = null,To = null,
        };

        Assert.Null(parameters.AgentID);
        Assert.True(parameters.RawQueryData.ContainsKey("agent_id"));Assert.Null(parameters.From);
        Assert.True(parameters.RawQueryData.ContainsKey("from"));Assert.Null(parameters.Number);
        Assert.True(parameters.RawQueryData.ContainsKey("number"));Assert.Null(parameters.To);
        Assert.True(parameters.RawQueryData.ContainsKey("to"));

    }

    [Fact]
    public void Url_Works()
    {
        CallListParams parameters = new()
        {
            AgentID = "agent_id",
            Direction = Direction.Outbound,
            From = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            Mode = Mode.Inapp,
            Number = "number",
            Page = 1,
            PageSize = 1,
            Status = Status.Initiated,
            To = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
        };

        var url = parameters.Url(
            new()
            {
                ApiKey = "My API Key"
            }
        );

        Assert.True(TestBase.UrisEqual(new Uri("https://api.sent.dm/v3/voice/calls?agent_id=agent_id&direction=outbound&from=2019-12-27T18%3a11%3a19.117%2b00%3a00&mode=inapp&number=number&page=1&page_size=1&status=INITIATED&to=2019-12-27T18%3a11%3a19.117%2b00%3a00"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        CallListParams parameters = new()
        {
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"
        };

        parameters.AddHeadersToRequest(
            requestMessage,
            new()
            {
                ApiKey = "My API Key"
            }
        );

        Assert.Equal(["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"], requestMessage.Headers.GetValues("x-profile-id"));
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new CallListParams
        {
            AgentID = "agent_id",
            Direction = Direction.Outbound,
            From = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Mode = Mode.Inapp,
            Number = "number",
            Page = 1,
            PageSize = 1,
            Status = Status.Initiated,
            To = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        CallListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class DirectionTest : TestBase
{
    [Theory][InlineData(Direction.Outbound)][InlineData(Direction.Inbound)]
    public void Validation_Works(Direction rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Direction> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Direction>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(Direction.Outbound)][InlineData(Direction.Inbound)]
    public void SerializationRoundtrip_Works(Direction rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Direction> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Direction>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Direction>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Direction>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class ModeTest : TestBase
{
    [Theory][InlineData(Mode.Inapp)][InlineData(Mode.Agent)]
    public void Validation_Works(Mode rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Mode> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Mode>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(Mode.Inapp)][InlineData(Mode.Agent)]
    public void SerializationRoundtrip_Works(Mode rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Mode> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Mode>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Mode>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Mode>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class StatusTest : TestBase
{
    [Theory][InlineData(Status.Initiated)][InlineData(Status.Ringing)][InlineData(Status.Answered)][InlineData(Status.Completed)][InlineData(Status.Failed)][InlineData(Status.NoAnswer)][InlineData(Status.Rejected)]
    public void Validation_Works(Status rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Status> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Status>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(Status.Initiated)][InlineData(Status.Ringing)][InlineData(Status.Answered)][InlineData(Status.Completed)][InlineData(Status.Failed)][InlineData(Status.NoAnswer)][InlineData(Status.Rejected)]
    public void SerializationRoundtrip_Works(Status rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Status> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Status>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Status>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Status>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}