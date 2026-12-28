using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class StlListTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new StlList
        {
            Sections =
            [
                new()
                {
                    Items =
                    [
                        new()
                        {
                            ID = "id",
                            Title = "title",
                            Image = "https://example.com",
                            Subtitle = "subtitle",
                        },
                    ],
                    Multiple = true,
                    Title = "title",
                },
            ],
        };

        List<Section> expectedSections =
        [
            new()
            {
                Items =
                [
                    new()
                    {
                        ID = "id",
                        Title = "title",
                        Image = "https://example.com",
                        Subtitle = "subtitle",
                    },
                ],
                Multiple = true,
                Title = "title",
            },
        ];

        Assert.Equal(expectedSections.Count, model.Sections.Count);
        for (int i = 0; i < expectedSections.Count; i++)
        {
            Assert.Equal(expectedSections[i], model.Sections[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new StlList
        {
            Sections =
            [
                new()
                {
                    Items =
                    [
                        new()
                        {
                            ID = "id",
                            Title = "title",
                            Image = "https://example.com",
                            Subtitle = "subtitle",
                        },
                    ],
                    Multiple = true,
                    Title = "title",
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<StlList>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new StlList
        {
            Sections =
            [
                new()
                {
                    Items =
                    [
                        new()
                        {
                            ID = "id",
                            Title = "title",
                            Image = "https://example.com",
                            Subtitle = "subtitle",
                        },
                    ],
                    Multiple = true,
                    Title = "title",
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<StlList>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Section> expectedSections =
        [
            new()
            {
                Items =
                [
                    new()
                    {
                        ID = "id",
                        Title = "title",
                        Image = "https://example.com",
                        Subtitle = "subtitle",
                    },
                ],
                Multiple = true,
                Title = "title",
            },
        ];

        Assert.Equal(expectedSections.Count, deserialized.Sections.Count);
        for (int i = 0; i < expectedSections.Count; i++)
        {
            Assert.Equal(expectedSections[i], deserialized.Sections[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new StlList
        {
            Sections =
            [
                new()
                {
                    Items =
                    [
                        new()
                        {
                            ID = "id",
                            Title = "title",
                            Image = "https://example.com",
                            Subtitle = "subtitle",
                        },
                    ],
                    Multiple = true,
                    Title = "title",
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new StlList
        {
            Sections =
            [
                new()
                {
                    Items =
                    [
                        new()
                        {
                            ID = "id",
                            Title = "title",
                            Image = "https://example.com",
                            Subtitle = "subtitle",
                        },
                    ],
                    Multiple = true,
                    Title = "title",
                },
            ],
        };

        StlList copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SectionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Section
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Title = "title",
                    Image = "https://example.com",
                    Subtitle = "subtitle",
                },
            ],
            Multiple = true,
            Title = "title",
        };

        List<Item> expectedItems =
        [
            new()
            {
                ID = "id",
                Title = "title",
                Image = "https://example.com",
                Subtitle = "subtitle",
            },
        ];
        bool expectedMultiple = true;
        string expectedTitle = "title";

        Assert.Equal(expectedItems.Count, model.Items.Count);
        for (int i = 0; i < expectedItems.Count; i++)
        {
            Assert.Equal(expectedItems[i], model.Items[i]);
        }
        Assert.Equal(expectedMultiple, model.Multiple);
        Assert.Equal(expectedTitle, model.Title);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Section
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Title = "title",
                    Image = "https://example.com",
                    Subtitle = "subtitle",
                },
            ],
            Multiple = true,
            Title = "title",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Section>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Section
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Title = "title",
                    Image = "https://example.com",
                    Subtitle = "subtitle",
                },
            ],
            Multiple = true,
            Title = "title",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Section>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Item> expectedItems =
        [
            new()
            {
                ID = "id",
                Title = "title",
                Image = "https://example.com",
                Subtitle = "subtitle",
            },
        ];
        bool expectedMultiple = true;
        string expectedTitle = "title";

        Assert.Equal(expectedItems.Count, deserialized.Items.Count);
        for (int i = 0; i < expectedItems.Count; i++)
        {
            Assert.Equal(expectedItems[i], deserialized.Items[i]);
        }
        Assert.Equal(expectedMultiple, deserialized.Multiple);
        Assert.Equal(expectedTitle, deserialized.Title);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Section
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Title = "title",
                    Image = "https://example.com",
                    Subtitle = "subtitle",
                },
            ],
            Multiple = true,
            Title = "title",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Section
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Title = "title",
                    Image = "https://example.com",
                    Subtitle = "subtitle",
                },
            ],
        };

        Assert.Null(model.Multiple);
        Assert.False(model.RawData.ContainsKey("multiple"));
        Assert.Null(model.Title);
        Assert.False(model.RawData.ContainsKey("title"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Section
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Title = "title",
                    Image = "https://example.com",
                    Subtitle = "subtitle",
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Section
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Title = "title",
                    Image = "https://example.com",
                    Subtitle = "subtitle",
                },
            ],

            // Null should be interpreted as omitted for these properties
            Multiple = null,
            Title = null,
        };

        Assert.Null(model.Multiple);
        Assert.False(model.RawData.ContainsKey("multiple"));
        Assert.Null(model.Title);
        Assert.False(model.RawData.ContainsKey("title"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Section
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Title = "title",
                    Image = "https://example.com",
                    Subtitle = "subtitle",
                },
            ],

            // Null should be interpreted as omitted for these properties
            Multiple = null,
            Title = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Section
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Title = "title",
                    Image = "https://example.com",
                    Subtitle = "subtitle",
                },
            ],
            Multiple = true,
            Title = "title",
        };

        Section copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ItemTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Item
        {
            ID = "id",
            Title = "title",
            Image = "https://example.com",
            Subtitle = "subtitle",
        };

        string expectedID = "id";
        string expectedTitle = "title";
        string expectedImage = "https://example.com";
        string expectedSubtitle = "subtitle";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedTitle, model.Title);
        Assert.Equal(expectedImage, model.Image);
        Assert.Equal(expectedSubtitle, model.Subtitle);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Item
        {
            ID = "id",
            Title = "title",
            Image = "https://example.com",
            Subtitle = "subtitle",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Item>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Item
        {
            ID = "id",
            Title = "title",
            Image = "https://example.com",
            Subtitle = "subtitle",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Item>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedTitle = "title";
        string expectedImage = "https://example.com";
        string expectedSubtitle = "subtitle";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedTitle, deserialized.Title);
        Assert.Equal(expectedImage, deserialized.Image);
        Assert.Equal(expectedSubtitle, deserialized.Subtitle);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Item
        {
            ID = "id",
            Title = "title",
            Image = "https://example.com",
            Subtitle = "subtitle",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Item { ID = "id", Title = "title" };

        Assert.Null(model.Image);
        Assert.False(model.RawData.ContainsKey("image"));
        Assert.Null(model.Subtitle);
        Assert.False(model.RawData.ContainsKey("subtitle"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Item { ID = "id", Title = "title" };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Item
        {
            ID = "id",
            Title = "title",

            // Null should be interpreted as omitted for these properties
            Image = null,
            Subtitle = null,
        };

        Assert.Null(model.Image);
        Assert.False(model.RawData.ContainsKey("image"));
        Assert.Null(model.Subtitle);
        Assert.False(model.RawData.ContainsKey("subtitle"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Item
        {
            ID = "id",
            Title = "title",

            // Null should be interpreted as omitted for these properties
            Image = null,
            Subtitle = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Item
        {
            ID = "id",
            Title = "title",
            Image = "https://example.com",
            Subtitle = "subtitle",
        };

        Item copied = new(model);

        Assert.Equal(model, copied);
    }
}
