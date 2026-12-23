using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Channels.Markets;
using Sentdm.Models.Webhooks;

namespace Sentdm.Tests.Models.Channels.Markets;

public class ApiResponseOfMarketNumbersTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ApiResponseOfMarketNumbers
        {
            Data = new MarketNumbers()
            {
                Channel = "channel",
                Country = "country",
                Numbers =
                [
                    new()
                    {
                        AreaCode = "area_code",
                        CampaignID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        SenderID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        SenderValue = "sender_value",
                        Status = "status",
                        Type = "type",
                    },
                ],
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        ApiResponseOfMarketNumbersData expectedData = new MarketNumbers()
        {
            Channel = "channel",
            Country = "country",
            Numbers =
            [
                new()
                {
                    AreaCode = "area_code",
                    CampaignID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    SenderID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    SenderValue = "sender_value",
                    Status = "status",
                    Type = "type",
                },
            ],
        };
        ApiResponseOfMarketNumbersError expectedError = new ErrorDetail()
        {
            Code = "code",
            Details = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },
            DocUrl = "doc_url",
            Message = "message",
        };
        ApiMeta expectedMeta = new()
        {
            RequestID = "request_id",
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Version = "version",
        };
        bool expectedSuccess = true;

        Assert.Equal(expectedData, model.Data);
        Assert.Equal(expectedError, model.Error);
        Assert.Equal(expectedMeta, model.Meta);
        Assert.Equal(expectedSuccess, model.Success);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ApiResponseOfMarketNumbers
        {
            Data = new MarketNumbers()
            {
                Channel = "channel",
                Country = "country",
                Numbers =
                [
                    new()
                    {
                        AreaCode = "area_code",
                        CampaignID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        SenderID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        SenderValue = "sender_value",
                        Status = "status",
                        Type = "type",
                    },
                ],
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfMarketNumbers>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ApiResponseOfMarketNumbers
        {
            Data = new MarketNumbers()
            {
                Channel = "channel",
                Country = "country",
                Numbers =
                [
                    new()
                    {
                        AreaCode = "area_code",
                        CampaignID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        SenderID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        SenderValue = "sender_value",
                        Status = "status",
                        Type = "type",
                    },
                ],
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfMarketNumbers>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        ApiResponseOfMarketNumbersData expectedData = new MarketNumbers()
        {
            Channel = "channel",
            Country = "country",
            Numbers =
            [
                new()
                {
                    AreaCode = "area_code",
                    CampaignID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    SenderID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    SenderValue = "sender_value",
                    Status = "status",
                    Type = "type",
                },
            ],
        };
        ApiResponseOfMarketNumbersError expectedError = new ErrorDetail()
        {
            Code = "code",
            Details = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },
            DocUrl = "doc_url",
            Message = "message",
        };
        ApiMeta expectedMeta = new()
        {
            RequestID = "request_id",
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Version = "version",
        };
        bool expectedSuccess = true;

        Assert.Equal(expectedData, deserialized.Data);
        Assert.Equal(expectedError, deserialized.Error);
        Assert.Equal(expectedMeta, deserialized.Meta);
        Assert.Equal(expectedSuccess, deserialized.Success);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ApiResponseOfMarketNumbers
        {
            Data = new MarketNumbers()
            {
                Channel = "channel",
                Country = "country",
                Numbers =
                [
                    new()
                    {
                        AreaCode = "area_code",
                        CampaignID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        SenderID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        SenderValue = "sender_value",
                        Status = "status",
                        Type = "type",
                    },
                ],
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ApiResponseOfMarketNumbers
        {
            Data = new MarketNumbers()
            {
                Channel = "channel",
                Country = "country",
                Numbers =
                [
                    new()
                    {
                        AreaCode = "area_code",
                        CampaignID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        SenderID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        SenderValue = "sender_value",
                        Status = "status",
                        Type = "type",
                    },
                ],
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },
        };

        Assert.Null(model.Meta);
        Assert.False(model.RawData.ContainsKey("meta"));Assert.Null(model.Success);
        Assert.False(model.RawData.ContainsKey("success"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new ApiResponseOfMarketNumbers
        {
            Data = new MarketNumbers()
            {
                Channel = "channel",
                Country = "country",
                Numbers =
                [
                    new()
                    {
                        AreaCode = "area_code",
                        CampaignID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        SenderID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        SenderValue = "sender_value",
                        Status = "status",
                        Type = "type",
                    },
                ],
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new ApiResponseOfMarketNumbers
        {
            Data = new MarketNumbers()
            {
                Channel = "channel",
                Country = "country",
                Numbers =
                [
                    new()
                    {
                        AreaCode = "area_code",
                        CampaignID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        SenderID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        SenderValue = "sender_value",
                        Status = "status",
                        Type = "type",
                    },
                ],
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },

            // Null should be interpreted as omitted for these properties
            Meta = null,Success = null,
        };

        Assert.Null(model.Meta);
        Assert.False(model.RawData.ContainsKey("meta"));Assert.Null(model.Success);
        Assert.False(model.RawData.ContainsKey("success"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ApiResponseOfMarketNumbers
        {
            Data = new MarketNumbers()
            {
                Channel = "channel",
                Country = "country",
                Numbers =
                [
                    new()
                    {
                        AreaCode = "area_code",
                        CampaignID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        SenderID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        SenderValue = "sender_value",
                        Status = "status",
                        Type = "type",
                    },
                ],
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },

            // Null should be interpreted as omitted for these properties
            Meta = null,Success = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ApiResponseOfMarketNumbers
        {
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        Assert.Null(model.Data);
        Assert.False(model.RawData.ContainsKey("data"));Assert.Null(model.Error);
        Assert.False(model.RawData.ContainsKey("error"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new ApiResponseOfMarketNumbers
        {
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new ApiResponseOfMarketNumbers
        {
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,

            Data = null,Error = null,
        };

        Assert.Null(model.Data);
        Assert.True(model.RawData.ContainsKey("data"));Assert.Null(model.Error);
        Assert.True(model.RawData.ContainsKey("error"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ApiResponseOfMarketNumbers
        {
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,

            Data = null,Error = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ApiResponseOfMarketNumbers
        {
            Data = new MarketNumbers()
            {
                Channel = "channel",
                Country = "country",
                Numbers =
                [
                    new()
                    {
                        AreaCode = "area_code",
                        CampaignID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        SenderID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        SenderValue = "sender_value",
                        Status = "status",
                        Type = "type",
                    },
                ],
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        ApiResponseOfMarketNumbers copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ApiResponseOfMarketNumbersDataTest : TestBase
{
    [Fact]
    public void MarketNumbersValidationWorks()
    {
        ApiResponseOfMarketNumbersData value = new MarketNumbers()
        {
            Channel = "channel",
            Country = "country",
            Numbers =
            [
                new()
                {
                    AreaCode = "area_code",
                    CampaignID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    SenderID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    SenderValue = "sender_value",
                    Status = "status",
                    Type = "type",
                },
            ],
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        ApiResponseOfMarketNumbersData value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void MarketNumbersSerializationRoundtripWorks()
    {
        ApiResponseOfMarketNumbersData value = new MarketNumbers()
        {
            Channel = "channel",
            Country = "country",
            Numbers =
            [
                new()
                {
                    AreaCode = "area_code",
                    CampaignID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    SenderID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    SenderValue = "sender_value",
                    Status = "status",
                    Type = "type",
                },
            ],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfMarketNumbersData>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        ApiResponseOfMarketNumbersData value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfMarketNumbersData>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class ApiResponseOfMarketNumbersErrorTest : TestBase
{
    [Fact]
    public void DetailValidationWorks()
    {
        ApiResponseOfMarketNumbersError value = new ErrorDetail()
        {
            Code = "code",
            Details = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },
            DocUrl = "doc_url",
            Message = "message",
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        ApiResponseOfMarketNumbersError value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void DetailSerializationRoundtripWorks()
    {
        ApiResponseOfMarketNumbersError value = new ErrorDetail()
        {
            Code = "code",
            Details = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },
            DocUrl = "doc_url",
            Message = "message",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfMarketNumbersError>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        ApiResponseOfMarketNumbersError value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfMarketNumbersError>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}