using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplateRefTest : TestBase
{
    [Fact]
    public void UnionMember0ValidationWorks()
    {
        TemplateRef value = new UnionMember0()
        {
            ID = "P",
            Name = "name",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
            Slug = "slug",
        };
        value.Validate();
    }

    [Fact]
    public void UnionMember1ValidationWorks()
    {
        TemplateRef value = new UnionMember1()
        {
            Slug = "P",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Name = "name",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void UnionMember2ValidationWorks()
    {
        TemplateRef value = new UnionMember2()
        {
            Name = "P",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
            Slug = "slug",
        };
        value.Validate();
    }

    [Fact]
    public void UnionMember0SerializationRoundtripWorks()
    {
        TemplateRef value = new UnionMember0()
        {
            ID = "P",
            Name = "name",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
            Slug = "slug",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateRef>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnionMember1SerializationRoundtripWorks()
    {
        TemplateRef value = new UnionMember1()
        {
            Slug = "P",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Name = "name",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateRef>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnionMember2SerializationRoundtripWorks()
    {
        TemplateRef value = new UnionMember2()
        {
            Name = "P",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
            Slug = "slug",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateRef>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember0Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UnionMember0
        {
            ID = "P",
            Name = "name",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
            Slug = "slug",
        };

        string expectedID = "P";
        string expectedName = "name";
        Dictionary<string, string> expectedParameters = new() { { "foo", "string" } };
        string expectedSlug = "slug";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedName, model.Name);
        Assert.NotNull(model.Parameters);
        Assert.Equal(expectedParameters.Count, model.Parameters.Count);
        foreach (var item in expectedParameters)
        {
            Assert.True(model.Parameters.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Parameters[item.Key]);
        }
        Assert.Equal(expectedSlug, model.Slug);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UnionMember0
        {
            ID = "P",
            Name = "name",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
            Slug = "slug",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember0>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UnionMember0
        {
            ID = "P",
            Name = "name",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
            Slug = "slug",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember0>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "P";
        string expectedName = "name";
        Dictionary<string, string> expectedParameters = new() { { "foo", "string" } };
        string expectedSlug = "slug";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.NotNull(deserialized.Parameters);
        Assert.Equal(expectedParameters.Count, deserialized.Parameters.Count);
        foreach (var item in expectedParameters)
        {
            Assert.True(deserialized.Parameters.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Parameters[item.Key]);
        }
        Assert.Equal(expectedSlug, deserialized.Slug);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UnionMember0
        {
            ID = "P",
            Name = "name",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
            Slug = "slug",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UnionMember0 { ID = "P" };

        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.Parameters);
        Assert.False(model.RawData.ContainsKey("parameters"));
        Assert.Null(model.Slug);
        Assert.False(model.RawData.ContainsKey("slug"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new UnionMember0 { ID = "P" };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new UnionMember0
        {
            ID = "P",

            Name = null,
            Parameters = null,
            Slug = null,
        };

        Assert.Null(model.Name);
        Assert.True(model.RawData.ContainsKey("name"));
        Assert.Null(model.Parameters);
        Assert.True(model.RawData.ContainsKey("parameters"));
        Assert.Null(model.Slug);
        Assert.True(model.RawData.ContainsKey("slug"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UnionMember0
        {
            ID = "P",

            Name = null,
            Parameters = null,
            Slug = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UnionMember0
        {
            ID = "P",
            Name = "name",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
            Slug = "slug",
        };

        UnionMember0 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class UnionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UnionMember1
        {
            Slug = "P",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Name = "name",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
        };

        string expectedSlug = "P";
        string expectedID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedName = "name";
        Dictionary<string, string> expectedParameters = new() { { "foo", "string" } };

        Assert.Equal(expectedSlug, model.Slug);
        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedName, model.Name);
        Assert.NotNull(model.Parameters);
        Assert.Equal(expectedParameters.Count, model.Parameters.Count);
        foreach (var item in expectedParameters)
        {
            Assert.True(model.Parameters.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Parameters[item.Key]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UnionMember1
        {
            Slug = "P",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Name = "name",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember1>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UnionMember1
        {
            Slug = "P",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Name = "name",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember1>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedSlug = "P";
        string expectedID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedName = "name";
        Dictionary<string, string> expectedParameters = new() { { "foo", "string" } };

        Assert.Equal(expectedSlug, deserialized.Slug);
        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.NotNull(deserialized.Parameters);
        Assert.Equal(expectedParameters.Count, deserialized.Parameters.Count);
        foreach (var item in expectedParameters)
        {
            Assert.True(deserialized.Parameters.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Parameters[item.Key]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UnionMember1
        {
            Slug = "P",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Name = "name",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UnionMember1 { Slug = "P" };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.Parameters);
        Assert.False(model.RawData.ContainsKey("parameters"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new UnionMember1 { Slug = "P" };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new UnionMember1
        {
            Slug = "P",

            ID = null,
            Name = null,
            Parameters = null,
        };

        Assert.Null(model.ID);
        Assert.True(model.RawData.ContainsKey("id"));
        Assert.Null(model.Name);
        Assert.True(model.RawData.ContainsKey("name"));
        Assert.Null(model.Parameters);
        Assert.True(model.RawData.ContainsKey("parameters"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UnionMember1
        {
            Slug = "P",

            ID = null,
            Name = null,
            Parameters = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UnionMember1
        {
            Slug = "P",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Name = "name",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
        };

        UnionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class UnionMember2Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UnionMember2
        {
            Name = "P",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
            Slug = "slug",
        };

        string expectedName = "P";
        string expectedID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        Dictionary<string, string> expectedParameters = new() { { "foo", "string" } };
        string expectedSlug = "slug";

        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedID, model.ID);
        Assert.NotNull(model.Parameters);
        Assert.Equal(expectedParameters.Count, model.Parameters.Count);
        foreach (var item in expectedParameters)
        {
            Assert.True(model.Parameters.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Parameters[item.Key]);
        }
        Assert.Equal(expectedSlug, model.Slug);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UnionMember2
        {
            Name = "P",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
            Slug = "slug",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember2>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UnionMember2
        {
            Name = "P",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
            Slug = "slug",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnionMember2>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedName = "P";
        string expectedID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        Dictionary<string, string> expectedParameters = new() { { "foo", "string" } };
        string expectedSlug = "slug";

        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedID, deserialized.ID);
        Assert.NotNull(deserialized.Parameters);
        Assert.Equal(expectedParameters.Count, deserialized.Parameters.Count);
        foreach (var item in expectedParameters)
        {
            Assert.True(deserialized.Parameters.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Parameters[item.Key]);
        }
        Assert.Equal(expectedSlug, deserialized.Slug);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UnionMember2
        {
            Name = "P",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
            Slug = "slug",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UnionMember2 { Name = "P" };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.Parameters);
        Assert.False(model.RawData.ContainsKey("parameters"));
        Assert.Null(model.Slug);
        Assert.False(model.RawData.ContainsKey("slug"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new UnionMember2 { Name = "P" };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new UnionMember2
        {
            Name = "P",

            ID = null,
            Parameters = null,
            Slug = null,
        };

        Assert.Null(model.ID);
        Assert.True(model.RawData.ContainsKey("id"));
        Assert.Null(model.Parameters);
        Assert.True(model.RawData.ContainsKey("parameters"));
        Assert.Null(model.Slug);
        Assert.True(model.RawData.ContainsKey("slug"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UnionMember2
        {
            Name = "P",

            ID = null,
            Parameters = null,
            Slug = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UnionMember2
        {
            Name = "P",
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Parameters = new Dictionary<string, string>() { { "foo", "string" } },
            Slug = "slug",
        };

        UnionMember2 copied = new(model);

        Assert.Equal(model, copied);
    }
}
