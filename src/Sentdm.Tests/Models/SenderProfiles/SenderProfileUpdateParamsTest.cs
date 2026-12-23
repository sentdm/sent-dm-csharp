using System;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.SenderProfiles;

namespace Sentdm.Tests.Models.SenderProfiles;

public class SenderProfileUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {


        var parameters = new SenderProfileUpdateParams
        {
            ID = "770e8400-e29b-41d4-a716-446655440002",Body = new()
            {
                Sandbox = false,
                Name = "Example Retail Renamed",
                ShortName = "EXMPL",
                Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,
                Description = null,
            },IdempotencyKey = "req_abc123_retry1",
        };

        string expectedID = "770e8400-e29b-41d4-a716-446655440002";
        Body expectedBody = new()
        {
            Sandbox = false,
            Name = "Example Retail Renamed",
            ShortName = "EXMPL",
            Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,
            Description = null,
        };
        string expectedIdempotencyKey = "req_abc123_retry1";

        Assert.Equal(expectedID, parameters.ID);
        Assert.Equal(expectedBody, parameters.Body);
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {


        var parameters = new SenderProfileUpdateParams
        {
            ID = "770e8400-e29b-41d4-a716-446655440002",Body = new()
            {
                Sandbox = false,
                Name = "Example Retail Renamed",
                ShortName = "EXMPL",
                Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,
                Description = null,
            },
        };

        Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));

    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {


        var parameters = new SenderProfileUpdateParams
        {
            ID = "770e8400-e29b-41d4-a716-446655440002",Body = new()
            {
                Sandbox = false,
                Name = "Example Retail Renamed",
                ShortName = "EXMPL",
                Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,
                Description = null,
            },

            // Null should be interpreted as omitted for these properties
            IdempotencyKey = null,
        };

        Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawHeaderData.ContainsKey("Idempotency-Key"));

    }

    [Fact]
    public void Url_Works()
    {
        SenderProfileUpdateParams parameters = new()
        {
            ID = "770e8400-e29b-41d4-a716-446655440002",
            Body = new()
            {
                Sandbox = false,
                Name = "Example Retail Renamed",
                ShortName = "EXMPL",
                Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,
                Description = null,
            },
        };

        var url = parameters.Url(
            new()
            {
                ApiKey = "My API Key"
            }
        );

        Assert.True(TestBase.UrisEqual(new Uri("https://api.sent.dm/v3/sender-profiles/770e8400-e29b-41d4-a716-446655440002"), url));
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        SenderProfileUpdateParams parameters = new()
        {
            ID = "770e8400-e29b-41d4-a716-446655440002",
            Body = new()
            {
                Sandbox = false,
                Name = "Example Retail Renamed",
                ShortName = "EXMPL",
                Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,
                Description = null,
            },
            IdempotencyKey = "req_abc123_retry1",
        };

        parameters.AddHeadersToRequest(
            requestMessage,
            new()
            {
                ApiKey = "My API Key"
            }
        );

        Assert.Equal(["req_abc123_retry1"], requestMessage.Headers.GetValues("Idempotency-Key"));
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new SenderProfileUpdateParams
        {
            ID = "770e8400-e29b-41d4-a716-446655440002",
            Body = new()
            {
                Sandbox = false,
                Name = "Example Retail Renamed",
                ShortName = "EXMPL",
                Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,
                Description = null,
            },
            IdempotencyKey = "req_abc123_retry1",
        };

        SenderProfileUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class BodyTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Body
        {
            Sandbox = false,Description = null,Name = "Example Retail Renamed",Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,ShortName = "EXMPL",
        };

        bool expectedSandbox = false;
        string expectedName = "Example Retail Renamed";
        ApiEnum<string, SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications> expectedNotifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization;
        string expectedShortName = "EXMPL";

        Assert.Equal(expectedSandbox, model.Sandbox);
        Assert.Null(model.Description);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedNotifications, model.Notifications);
        Assert.Equal(expectedShortName, model.ShortName);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Body
        {
            Sandbox = false,Description = null,Name = "Example Retail Renamed",Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,ShortName = "EXMPL",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Body>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Body
        {
            Sandbox = false,Description = null,Name = "Example Retail Renamed",Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,ShortName = "EXMPL",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Body>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        bool expectedSandbox = false;
        string expectedName = "Example Retail Renamed";
        ApiEnum<string, SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications> expectedNotifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization;
        string expectedShortName = "EXMPL";

        Assert.Equal(expectedSandbox, deserialized.Sandbox);
        Assert.Null(deserialized.Description);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedNotifications, deserialized.Notifications);
        Assert.Equal(expectedShortName, deserialized.ShortName);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Body
        {
            Sandbox = false,Description = null,Name = "Example Retail Renamed",Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,ShortName = "EXMPL",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Body
        {
            Description = null,
        };

        Assert.Null(model.Sandbox);
        Assert.False(model.RawData.ContainsKey("sandbox"));Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));Assert.Null(model.Notifications);
        Assert.False(model.RawData.ContainsKey("notifications"));Assert.Null(model.ShortName);
        Assert.False(model.RawData.ContainsKey("short_name"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Body
        {
            Description = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Body
        {
            Description = null,

            // Null should be interpreted as omitted for these properties
            Sandbox = null,Name = null,Notifications = null,ShortName = null,
        };

        Assert.Null(model.Sandbox);
        Assert.False(model.RawData.ContainsKey("sandbox"));Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));Assert.Null(model.Notifications);
        Assert.False(model.RawData.ContainsKey("notifications"));Assert.Null(model.ShortName);
        Assert.False(model.RawData.ContainsKey("short_name"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Body
        {
            Description = null,

            // Null should be interpreted as omitted for these properties
            Sandbox = null,Name = null,Notifications = null,ShortName = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Body
        {
            Sandbox = false,Name = "Example Retail Renamed",Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,ShortName = "EXMPL",
        };

        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Body
        {
            Sandbox = false,Name = "Example Retail Renamed",Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,ShortName = "EXMPL",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Body
        {
            Sandbox = false,Name = "Example Retail Renamed",Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,ShortName = "EXMPL",

            Description = null,
        };

        Assert.Null(model.Description);
        Assert.True(model.RawData.ContainsKey("description"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Body
        {
            Sandbox = false,Name = "Example Retail Renamed",Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,ShortName = "EXMPL",

            Description = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Body
        {
            Sandbox = false,Description = null,Name = "Example Retail Renamed",Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,ShortName = "EXMPL",
        };

        Body copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class IntersectionMember1Test : TestBase
{
    [Fact]
    public void JsonElementValidationWorks()
    {
        IntersectionMember1 value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks1()
    {
        IntersectionMember1 value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks2()
    {
        IntersectionMember1 value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks3()
    {
        IntersectionMember1 value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        IntersectionMember1 value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IntersectionMember1>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks1()
    {
        IntersectionMember1 value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IntersectionMember1>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks2()
    {
        IntersectionMember1 value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IntersectionMember1>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks3()
    {
        IntersectionMember1 value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IntersectionMember1>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties
        {
            Description = null,Name = "Example Retail Renamed",Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,ShortName = "EXMPL",
        };

        string expectedName = "Example Retail Renamed";
        ApiEnum<string, SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications> expectedNotifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization;
        string expectedShortName = "EXMPL";

        Assert.Null(model.Description);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedNotifications, model.Notifications);
        Assert.Equal(expectedShortName, model.ShortName);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties
        {
            Description = null,Name = "Example Retail Renamed",Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,ShortName = "EXMPL",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties
        {
            Description = null,Name = "Example Retail Renamed",Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,ShortName = "EXMPL",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedName = "Example Retail Renamed";
        ApiEnum<string, SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications> expectedNotifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization;
        string expectedShortName = "EXMPL";

        Assert.Null(deserialized.Description);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedNotifications, deserialized.Notifications);
        Assert.Equal(expectedShortName, deserialized.ShortName);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties
        {
            Description = null,Name = "Example Retail Renamed",Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,ShortName = "EXMPL",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties
        {
            Description = null,
        };

        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));Assert.Null(model.Notifications);
        Assert.False(model.RawData.ContainsKey("notifications"));Assert.Null(model.ShortName);
        Assert.False(model.RawData.ContainsKey("short_name"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties
        {
            Description = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties
        {
            Description = null,

            // Null should be interpreted as omitted for these properties
            Name = null,Notifications = null,ShortName = null,
        };

        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));Assert.Null(model.Notifications);
        Assert.False(model.RawData.ContainsKey("notifications"));Assert.Null(model.ShortName);
        Assert.False(model.RawData.ContainsKey("short_name"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties
        {
            Description = null,

            // Null should be interpreted as omitted for these properties
            Name = null,Notifications = null,ShortName = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties
        {
            Name = "Example Retail Renamed",Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,ShortName = "EXMPL",
        };

        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties
        {
            Name = "Example Retail Renamed",Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,ShortName = "EXMPL",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties
        {
            Name = "Example Retail Renamed",Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,ShortName = "EXMPL",

            Description = null,
        };

        Assert.Null(model.Description);
        Assert.True(model.RawData.ContainsKey("description"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties
        {
            Name = "Example Retail Renamed",Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,ShortName = "EXMPL",

            Description = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties
        {
            Description = null,Name = "Example Retail Renamed",Notifications = SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization,ShortName = "EXMPL",
        };

        SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotificationsTest : TestBase
{
    [Theory][InlineData(SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization)][InlineData(SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.SenderProfile)][InlineData(SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.OrganizationAndSenderProfile)]
    public void Validation_Works(
        SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.Organization)][InlineData(SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.SenderProfile)][InlineData(SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications.OrganizationAndSenderProfile)]
    public void SerializationRoundtrip_Works(
        SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}