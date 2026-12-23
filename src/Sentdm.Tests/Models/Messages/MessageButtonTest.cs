using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Messages;

namespace Sentdm.Tests.Models.Messages;

public class MessageButtonTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MessageButton
        {
            Event = new SentDmServicesCommonEntitiesMessageButtonEvent()
            {
                Description = "description",
                End = "end",
                Start = "start",
                Title = "title",
            },Location = new SentDmServicesCommonEntitiesMessageButtonLocation()
            {
                Label = "label",
                Latitude = "latitude",
                Longitude = "longitude",
            },PostbackData = "postbackData",Text = "text",Type = "type",Value = "value",Webview = "webview",
        };

        Event expectedEvent = new SentDmServicesCommonEntitiesMessageButtonEvent(

        )
        {
            Description = "description",
            End = "end",
            Start = "start",
            Title = "title",
        };
        Location expectedLocation = new SentDmServicesCommonEntitiesMessageButtonLocation(

        )
        {
            Label = "label",
            Latitude = "latitude",
            Longitude = "longitude",
        };
        string expectedPostbackData = "postbackData";
        string expectedText = "text";
        string expectedType = "type";
        string expectedValue = "value";
        string expectedWebview = "webview";

        Assert.Equal(expectedEvent, model.Event);
        Assert.Equal(expectedLocation, model.Location);
        Assert.Equal(expectedPostbackData, model.PostbackData);
        Assert.Equal(expectedText, model.Text);
        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedValue, model.Value);
        Assert.Equal(expectedWebview, model.Webview);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new MessageButton
        {
            Event = new SentDmServicesCommonEntitiesMessageButtonEvent()
            {
                Description = "description",
                End = "end",
                Start = "start",
                Title = "title",
            },Location = new SentDmServicesCommonEntitiesMessageButtonLocation()
            {
                Label = "label",
                Latitude = "latitude",
                Longitude = "longitude",
            },PostbackData = "postbackData",Text = "text",Type = "type",Value = "value",Webview = "webview",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageButton>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MessageButton
        {
            Event = new SentDmServicesCommonEntitiesMessageButtonEvent()
            {
                Description = "description",
                End = "end",
                Start = "start",
                Title = "title",
            },Location = new SentDmServicesCommonEntitiesMessageButtonLocation()
            {
                Label = "label",
                Latitude = "latitude",
                Longitude = "longitude",
            },PostbackData = "postbackData",Text = "text",Type = "type",Value = "value",Webview = "webview",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MessageButton>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        Event expectedEvent = new SentDmServicesCommonEntitiesMessageButtonEvent(

        )
        {
            Description = "description",
            End = "end",
            Start = "start",
            Title = "title",
        };
        Location expectedLocation = new SentDmServicesCommonEntitiesMessageButtonLocation(

        )
        {
            Label = "label",
            Latitude = "latitude",
            Longitude = "longitude",
        };
        string expectedPostbackData = "postbackData";
        string expectedText = "text";
        string expectedType = "type";
        string expectedValue = "value";
        string expectedWebview = "webview";

        Assert.Equal(expectedEvent, deserialized.Event);
        Assert.Equal(expectedLocation, deserialized.Location);
        Assert.Equal(expectedPostbackData, deserialized.PostbackData);
        Assert.Equal(expectedText, deserialized.Text);
        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedValue, deserialized.Value);
        Assert.Equal(expectedWebview, deserialized.Webview);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new MessageButton
        {
            Event = new SentDmServicesCommonEntitiesMessageButtonEvent()
            {
                Description = "description",
                End = "end",
                Start = "start",
                Title = "title",
            },Location = new SentDmServicesCommonEntitiesMessageButtonLocation()
            {
                Label = "label",
                Latitude = "latitude",
                Longitude = "longitude",
            },PostbackData = "postbackData",Text = "text",Type = "type",Value = "value",Webview = "webview",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new MessageButton
        {
            Event = new SentDmServicesCommonEntitiesMessageButtonEvent()
            {
                Description = "description",
                End = "end",
                Start = "start",
                Title = "title",
            },Location = new SentDmServicesCommonEntitiesMessageButtonLocation()
            {
                Label = "label",
                Latitude = "latitude",
                Longitude = "longitude",
            },PostbackData = "postbackData",Text = "text",Webview = "webview",
        };

        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));Assert.Null(model.Value);
        Assert.False(model.RawData.ContainsKey("value"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new MessageButton
        {
            Event = new SentDmServicesCommonEntitiesMessageButtonEvent()
            {
                Description = "description",
                End = "end",
                Start = "start",
                Title = "title",
            },Location = new SentDmServicesCommonEntitiesMessageButtonLocation()
            {
                Label = "label",
                Latitude = "latitude",
                Longitude = "longitude",
            },PostbackData = "postbackData",Text = "text",Webview = "webview",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new MessageButton
        {
            Event = new SentDmServicesCommonEntitiesMessageButtonEvent()
            {
                Description = "description",
                End = "end",
                Start = "start",
                Title = "title",
            },Location = new SentDmServicesCommonEntitiesMessageButtonLocation()
            {
                Label = "label",
                Latitude = "latitude",
                Longitude = "longitude",
            },PostbackData = "postbackData",Text = "text",Webview = "webview",

            // Null should be interpreted as omitted for these properties
            Type = null,Value = null,
        };

        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));Assert.Null(model.Value);
        Assert.False(model.RawData.ContainsKey("value"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new MessageButton
        {
            Event = new SentDmServicesCommonEntitiesMessageButtonEvent()
            {
                Description = "description",
                End = "end",
                Start = "start",
                Title = "title",
            },Location = new SentDmServicesCommonEntitiesMessageButtonLocation()
            {
                Label = "label",
                Latitude = "latitude",
                Longitude = "longitude",
            },PostbackData = "postbackData",Text = "text",Webview = "webview",

            // Null should be interpreted as omitted for these properties
            Type = null,Value = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new MessageButton
        {
            Type = "type",Value = "value",
        };

        Assert.Null(model.Event);
        Assert.False(model.RawData.ContainsKey("event"));Assert.Null(model.Location);
        Assert.False(model.RawData.ContainsKey("location"));Assert.Null(model.PostbackData);
        Assert.False(model.RawData.ContainsKey("postbackData"));Assert.Null(model.Text);
        Assert.False(model.RawData.ContainsKey("text"));Assert.Null(model.Webview);
        Assert.False(model.RawData.ContainsKey("webview"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new MessageButton
        {
            Type = "type",Value = "value",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new MessageButton
        {
            Type = "type",Value = "value",

            Event = null,Location = null,PostbackData = null,Text = null,Webview = null,
        };

        Assert.Null(model.Event);
        Assert.True(model.RawData.ContainsKey("event"));Assert.Null(model.Location);
        Assert.True(model.RawData.ContainsKey("location"));Assert.Null(model.PostbackData);
        Assert.True(model.RawData.ContainsKey("postbackData"));Assert.Null(model.Text);
        Assert.True(model.RawData.ContainsKey("text"));Assert.Null(model.Webview);
        Assert.True(model.RawData.ContainsKey("webview"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new MessageButton
        {
            Type = "type",Value = "value",

            Event = null,Location = null,PostbackData = null,Text = null,Webview = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MessageButton
        {
            Event = new SentDmServicesCommonEntitiesMessageButtonEvent()
            {
                Description = "description",
                End = "end",
                Start = "start",
                Title = "title",
            },Location = new SentDmServicesCommonEntitiesMessageButtonLocation()
            {
                Label = "label",
                Latitude = "latitude",
                Longitude = "longitude",
            },PostbackData = "postbackData",Text = "text",Type = "type",Value = "value",Webview = "webview",
        };

        MessageButton copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class EventTest : TestBase
{
    [Fact]
    public void SentDmServicesCommonEntitiesMessageButtonValidationWorks()
    {
        Event value = new SentDmServicesCommonEntitiesMessageButtonEvent()
        {
            Description = "description",
            End = "end",
            Start = "start",
            Title = "title",
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Event value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void SentDmServicesCommonEntitiesMessageButtonSerializationRoundtripWorks(

    )
    {
        Event value = new SentDmServicesCommonEntitiesMessageButtonEvent()
        {
            Description = "description",
            End = "end",
            Start = "start",
            Title = "title",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Event>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Event value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Event>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SentDmServicesCommonEntitiesMessageButtonEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonEvent
        {
            Description = "description",End = "end",Start = "start",Title = "title",
        };

        string expectedDescription = "description";
        string expectedEnd = "end";
        string expectedStart = "start";
        string expectedTitle = "title";

        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedEnd, model.End);
        Assert.Equal(expectedStart, model.Start);
        Assert.Equal(expectedTitle, model.Title);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonEvent
        {
            Description = "description",End = "end",Start = "start",Title = "title",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SentDmServicesCommonEntitiesMessageButtonEvent>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonEvent
        {
            Description = "description",End = "end",Start = "start",Title = "title",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SentDmServicesCommonEntitiesMessageButtonEvent>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedDescription = "description";
        string expectedEnd = "end";
        string expectedStart = "start";
        string expectedTitle = "title";

        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedEnd, deserialized.End);
        Assert.Equal(expectedStart, deserialized.Start);
        Assert.Equal(expectedTitle, deserialized.Title);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonEvent
        {
            Description = "description",End = "end",Start = "start",Title = "title",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonEvent
        {
            Description = "description",
        };

        Assert.Null(model.End);
        Assert.False(model.RawData.ContainsKey("end"));Assert.Null(model.Start);
        Assert.False(model.RawData.ContainsKey("start"));Assert.Null(model.Title);
        Assert.False(model.RawData.ContainsKey("title"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonEvent
        {
            Description = "description",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonEvent
        {
            Description = "description",

            // Null should be interpreted as omitted for these properties
            End = null,Start = null,Title = null,
        };

        Assert.Null(model.End);
        Assert.False(model.RawData.ContainsKey("end"));Assert.Null(model.Start);
        Assert.False(model.RawData.ContainsKey("start"));Assert.Null(model.Title);
        Assert.False(model.RawData.ContainsKey("title"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonEvent
        {
            Description = "description",

            // Null should be interpreted as omitted for these properties
            End = null,Start = null,Title = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonEvent
        {
            End = "end",Start = "start",Title = "title",
        };

        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonEvent
        {
            End = "end",Start = "start",Title = "title",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonEvent
        {
            End = "end",Start = "start",Title = "title",

            Description = null,
        };

        Assert.Null(model.Description);
        Assert.True(model.RawData.ContainsKey("description"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonEvent
        {
            End = "end",Start = "start",Title = "title",

            Description = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonEvent
        {
            Description = "description",End = "end",Start = "start",Title = "title",
        };

        SentDmServicesCommonEntitiesMessageButtonEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class LocationTest : TestBase
{
    [Fact]
    public void SentDmServicesCommonEntitiesMessageButtonValidationWorks()
    {
        Location value = new SentDmServicesCommonEntitiesMessageButtonLocation()
        {
            Label = "label",
            Latitude = "latitude",
            Longitude = "longitude",
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        Location value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void SentDmServicesCommonEntitiesMessageButtonSerializationRoundtripWorks(

    )
    {
        Location value = new SentDmServicesCommonEntitiesMessageButtonLocation()
        {
            Label = "label",
            Latitude = "latitude",
            Longitude = "longitude",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Location>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        Location value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Location>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SentDmServicesCommonEntitiesMessageButtonLocationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonLocation
        {
            Label = "label",Latitude = "latitude",Longitude = "longitude",
        };

        string expectedLabel = "label";
        string expectedLatitude = "latitude";
        string expectedLongitude = "longitude";

        Assert.Equal(expectedLabel, model.Label);
        Assert.Equal(expectedLatitude, model.Latitude);
        Assert.Equal(expectedLongitude, model.Longitude);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonLocation
        {
            Label = "label",Latitude = "latitude",Longitude = "longitude",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SentDmServicesCommonEntitiesMessageButtonLocation>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonLocation
        {
            Label = "label",Latitude = "latitude",Longitude = "longitude",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SentDmServicesCommonEntitiesMessageButtonLocation>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedLabel = "label";
        string expectedLatitude = "latitude";
        string expectedLongitude = "longitude";

        Assert.Equal(expectedLabel, deserialized.Label);
        Assert.Equal(expectedLatitude, deserialized.Latitude);
        Assert.Equal(expectedLongitude, deserialized.Longitude);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonLocation
        {
            Label = "label",Latitude = "latitude",Longitude = "longitude",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonLocation
        {
            Label = "label",
        };

        Assert.Null(model.Latitude);
        Assert.False(model.RawData.ContainsKey("latitude"));Assert.Null(model.Longitude);
        Assert.False(model.RawData.ContainsKey("longitude"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonLocation
        {
            Label = "label",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonLocation
        {
            Label = "label",

            // Null should be interpreted as omitted for these properties
            Latitude = null,Longitude = null,
        };

        Assert.Null(model.Latitude);
        Assert.False(model.RawData.ContainsKey("latitude"));Assert.Null(model.Longitude);
        Assert.False(model.RawData.ContainsKey("longitude"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonLocation
        {
            Label = "label",

            // Null should be interpreted as omitted for these properties
            Latitude = null,Longitude = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonLocation
        {
            Latitude = "latitude",Longitude = "longitude",
        };

        Assert.Null(model.Label);
        Assert.False(model.RawData.ContainsKey("label"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonLocation
        {
            Latitude = "latitude",Longitude = "longitude",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonLocation
        {
            Latitude = "latitude",Longitude = "longitude",

            Label = null,
        };

        Assert.Null(model.Label);
        Assert.True(model.RawData.ContainsKey("label"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonLocation
        {
            Latitude = "latitude",Longitude = "longitude",

            Label = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SentDmServicesCommonEntitiesMessageButtonLocation
        {
            Label = "label",Latitude = "latitude",Longitude = "longitude",
        };

        SentDmServicesCommonEntitiesMessageButtonLocation copied = new(model);

        Assert.Equal(model, copied);
    }
}