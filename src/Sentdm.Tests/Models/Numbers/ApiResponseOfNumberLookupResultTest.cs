using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Numbers;
using Webhooks = Sentdm.Models.Webhooks;

namespace Sentdm.Tests.Models.Numbers;

public class ApiResponseOfNumberLookupResultTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ApiResponseOfNumberLookupResult
        {
            Data = new NumberLookupResult()
            {
                CarrierName = "carrier_name",
                CountryCode = "country_code",
                IsPorted = true,
                IsValid = true,
                IsVoip = true,
                LineType = "line_type",
                MobileCountryCode = "mobile_country_code",
                MobileNetworkCode = "mobile_network_code",
                PhoneNumber = "phone_number",
            },Error = new Webhooks::ErrorDetail()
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

        Data expectedData = new NumberLookupResult()
        {
            CarrierName = "carrier_name",
            CountryCode = "country_code",
            IsPorted = true,
            IsValid = true,
            IsVoip = true,
            LineType = "line_type",
            MobileCountryCode = "mobile_country_code",
            MobileNetworkCode = "mobile_network_code",
            PhoneNumber = "phone_number",
        };
        Error expectedError = new Webhooks::ErrorDetail()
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
        Webhooks::ApiMeta expectedMeta = new()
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
        var model = new ApiResponseOfNumberLookupResult
        {
            Data = new NumberLookupResult()
            {
                CarrierName = "carrier_name",
                CountryCode = "country_code",
                IsPorted = true,
                IsValid = true,
                IsVoip = true,
                LineType = "line_type",
                MobileCountryCode = "mobile_country_code",
                MobileNetworkCode = "mobile_network_code",
                PhoneNumber = "phone_number",
            },Error = new Webhooks::ErrorDetail()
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
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfNumberLookupResult>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ApiResponseOfNumberLookupResult
        {
            Data = new NumberLookupResult()
            {
                CarrierName = "carrier_name",
                CountryCode = "country_code",
                IsPorted = true,
                IsValid = true,
                IsVoip = true,
                LineType = "line_type",
                MobileCountryCode = "mobile_country_code",
                MobileNetworkCode = "mobile_network_code",
                PhoneNumber = "phone_number",
            },Error = new Webhooks::ErrorDetail()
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
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfNumberLookupResult>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        Data expectedData = new NumberLookupResult()
        {
            CarrierName = "carrier_name",
            CountryCode = "country_code",
            IsPorted = true,
            IsValid = true,
            IsVoip = true,
            LineType = "line_type",
            MobileCountryCode = "mobile_country_code",
            MobileNetworkCode = "mobile_network_code",
            PhoneNumber = "phone_number",
        };
        Error expectedError = new Webhooks::ErrorDetail()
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
        Webhooks::ApiMeta expectedMeta = new()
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
        var model = new ApiResponseOfNumberLookupResult
        {
            Data = new NumberLookupResult()
            {
                CarrierName = "carrier_name",
                CountryCode = "country_code",
                IsPorted = true,
                IsValid = true,
                IsVoip = true,
                LineType = "line_type",
                MobileCountryCode = "mobile_country_code",
                MobileNetworkCode = "mobile_network_code",
                PhoneNumber = "phone_number",
            },Error = new Webhooks::ErrorDetail()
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
        var model = new ApiResponseOfNumberLookupResult
        {
            Data = new NumberLookupResult()
            {
                CarrierName = "carrier_name",
                CountryCode = "country_code",
                IsPorted = true,
                IsValid = true,
                IsVoip = true,
                LineType = "line_type",
                MobileCountryCode = "mobile_country_code",
                MobileNetworkCode = "mobile_network_code",
                PhoneNumber = "phone_number",
            },Error = new Webhooks::ErrorDetail()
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
        var model = new ApiResponseOfNumberLookupResult
        {
            Data = new NumberLookupResult()
            {
                CarrierName = "carrier_name",
                CountryCode = "country_code",
                IsPorted = true,
                IsValid = true,
                IsVoip = true,
                LineType = "line_type",
                MobileCountryCode = "mobile_country_code",
                MobileNetworkCode = "mobile_network_code",
                PhoneNumber = "phone_number",
            },Error = new Webhooks::ErrorDetail()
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
        var model = new ApiResponseOfNumberLookupResult
        {
            Data = new NumberLookupResult()
            {
                CarrierName = "carrier_name",
                CountryCode = "country_code",
                IsPorted = true,
                IsValid = true,
                IsVoip = true,
                LineType = "line_type",
                MobileCountryCode = "mobile_country_code",
                MobileNetworkCode = "mobile_network_code",
                PhoneNumber = "phone_number",
            },Error = new Webhooks::ErrorDetail()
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
        var model = new ApiResponseOfNumberLookupResult
        {
            Data = new NumberLookupResult()
            {
                CarrierName = "carrier_name",
                CountryCode = "country_code",
                IsPorted = true,
                IsValid = true,
                IsVoip = true,
                LineType = "line_type",
                MobileCountryCode = "mobile_country_code",
                MobileNetworkCode = "mobile_network_code",
                PhoneNumber = "phone_number",
            },Error = new Webhooks::ErrorDetail()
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
        var model = new ApiResponseOfNumberLookupResult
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
        var model = new ApiResponseOfNumberLookupResult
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
        var model = new ApiResponseOfNumberLookupResult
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
        var model = new ApiResponseOfNumberLookupResult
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
        var model = new ApiResponseOfNumberLookupResult
        {
            Data = new NumberLookupResult()
            {
                CarrierName = "carrier_name",
                CountryCode = "country_code",
                IsPorted = true,
                IsValid = true,
                IsVoip = true,
                LineType = "line_type",
                MobileCountryCode = "mobile_country_code",
                MobileNetworkCode = "mobile_network_code",
                PhoneNumber = "phone_number",
            },Error = new Webhooks::ErrorDetail()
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

        ApiResponseOfNumberLookupResult copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DataTest : TestBase
{
    [Fact]
    public void NumberLookupResultValidationWorks()
    {
        Data value = new NumberLookupResult()
        {
            CarrierName = "carrier_name",
            CountryCode = "country_code",
            IsPorted = true,
            IsValid = true,
            IsVoip = true,
            LineType = "line_type",
            MobileCountryCode = "mobile_country_code",
            MobileNetworkCode = "mobile_network_code",
            PhoneNumber = "phone_number",
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Data value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void NumberLookupResultSerializationRoundtripWorks()
    {
        Data value = new NumberLookupResult()
        {
            CarrierName = "carrier_name",
            CountryCode = "country_code",
            IsPorted = true,
            IsValid = true,
            IsVoip = true,
            LineType = "line_type",
            MobileCountryCode = "mobile_country_code",
            MobileNetworkCode = "mobile_network_code",
            PhoneNumber = "phone_number",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Data value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class ErrorTest : TestBase
{
    [Fact]
    public void DetailValidationWorks()
    {
        Error value = new Webhooks::ErrorDetail()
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
        Error value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void DetailSerializationRoundtripWorks()
    {
        Error value = new Webhooks::ErrorDetail()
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
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Error value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}