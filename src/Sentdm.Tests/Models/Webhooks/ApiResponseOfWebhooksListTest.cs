using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Webhooks;

namespace Sentdm.Tests.Models.Webhooks;

public class ApiResponseOfWebhooksListTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ApiResponseOfWebhooksList
        {
            Data = new WebhooksList()
            {
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
                Webhooks =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        AgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        ConsecutiveFailures = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        DisplayName = "display_name",
                        EndpointUrl = "endpoint_url",
                        EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                        )
                        {
                            { "foo",
                            [
                                "string"
                            ] },
                        },
                        EventTypes =
                        [
                            "string"
                        ],
                        IsActive = true,
                        IsInheritable = true,
                        LastDeliveryAttemptAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        LastSuccessfulDeliveryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        RetryCount = 0,
                        SenderProfile = new()
                        {
                            EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                            )
                            {
                                { "foo",
                                [
                                    "string"
                                ] },
                            },
                            EventTypes =
                            [
                                "string"
                            ],
                        },
                        SigningSecret = "signing_secret",
                        TimeoutSeconds = 0,
                        UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        WebhookVersion = 0,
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

        ApiResponseOfWebhooksListData expectedData = new WebhooksList()
        {
            Pagination = new()
            {
                Cursors = new PaginationCursors()
                {
                    After = "after",
                    Before = "before",
                },
                HasMore = true,
                Page = 0,
                PageSize = 0,
                TotalCount = 0,
                TotalPages = 0,
            },
            Webhooks =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    ConsecutiveFailures = 0,
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    DisplayName = "display_name",
                    EndpointUrl = "endpoint_url",
                    EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                    )
                    {
                        { "foo",
                        [
                            "string"
                        ] },
                    },
                    EventTypes =
                    [
                        "string"
                    ],
                    IsActive = true,
                    IsInheritable = true,
                    LastDeliveryAttemptAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    LastSuccessfulDeliveryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    RetryCount = 0,
                    SenderProfile = new()
                    {
                        EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                        )
                        {
                            { "foo",
                            [
                                "string"
                            ] },
                        },
                        EventTypes =
                        [
                            "string"
                        ],
                    },
                    SigningSecret = "signing_secret",
                    TimeoutSeconds = 0,
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    WebhookVersion = 0,
                },
            ],
        };
        ApiResponseOfWebhooksListError expectedError = new ErrorDetail()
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
        var model = new ApiResponseOfWebhooksList
        {
            Data = new WebhooksList()
            {
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
                Webhooks =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        AgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        ConsecutiveFailures = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        DisplayName = "display_name",
                        EndpointUrl = "endpoint_url",
                        EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                        )
                        {
                            { "foo",
                            [
                                "string"
                            ] },
                        },
                        EventTypes =
                        [
                            "string"
                        ],
                        IsActive = true,
                        IsInheritable = true,
                        LastDeliveryAttemptAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        LastSuccessfulDeliveryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        RetryCount = 0,
                        SenderProfile = new()
                        {
                            EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                            )
                            {
                                { "foo",
                                [
                                    "string"
                                ] },
                            },
                            EventTypes =
                            [
                                "string"
                            ],
                        },
                        SigningSecret = "signing_secret",
                        TimeoutSeconds = 0,
                        UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        WebhookVersion = 0,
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
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfWebhooksList>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ApiResponseOfWebhooksList
        {
            Data = new WebhooksList()
            {
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
                Webhooks =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        AgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        ConsecutiveFailures = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        DisplayName = "display_name",
                        EndpointUrl = "endpoint_url",
                        EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                        )
                        {
                            { "foo",
                            [
                                "string"
                            ] },
                        },
                        EventTypes =
                        [
                            "string"
                        ],
                        IsActive = true,
                        IsInheritable = true,
                        LastDeliveryAttemptAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        LastSuccessfulDeliveryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        RetryCount = 0,
                        SenderProfile = new()
                        {
                            EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                            )
                            {
                                { "foo",
                                [
                                    "string"
                                ] },
                            },
                            EventTypes =
                            [
                                "string"
                            ],
                        },
                        SigningSecret = "signing_secret",
                        TimeoutSeconds = 0,
                        UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        WebhookVersion = 0,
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
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfWebhooksList>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        ApiResponseOfWebhooksListData expectedData = new WebhooksList()
        {
            Pagination = new()
            {
                Cursors = new PaginationCursors()
                {
                    After = "after",
                    Before = "before",
                },
                HasMore = true,
                Page = 0,
                PageSize = 0,
                TotalCount = 0,
                TotalPages = 0,
            },
            Webhooks =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    ConsecutiveFailures = 0,
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    DisplayName = "display_name",
                    EndpointUrl = "endpoint_url",
                    EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                    )
                    {
                        { "foo",
                        [
                            "string"
                        ] },
                    },
                    EventTypes =
                    [
                        "string"
                    ],
                    IsActive = true,
                    IsInheritable = true,
                    LastDeliveryAttemptAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    LastSuccessfulDeliveryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    RetryCount = 0,
                    SenderProfile = new()
                    {
                        EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                        )
                        {
                            { "foo",
                            [
                                "string"
                            ] },
                        },
                        EventTypes =
                        [
                            "string"
                        ],
                    },
                    SigningSecret = "signing_secret",
                    TimeoutSeconds = 0,
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    WebhookVersion = 0,
                },
            ],
        };
        ApiResponseOfWebhooksListError expectedError = new ErrorDetail()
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
        var model = new ApiResponseOfWebhooksList
        {
            Data = new WebhooksList()
            {
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
                Webhooks =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        AgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        ConsecutiveFailures = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        DisplayName = "display_name",
                        EndpointUrl = "endpoint_url",
                        EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                        )
                        {
                            { "foo",
                            [
                                "string"
                            ] },
                        },
                        EventTypes =
                        [
                            "string"
                        ],
                        IsActive = true,
                        IsInheritable = true,
                        LastDeliveryAttemptAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        LastSuccessfulDeliveryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        RetryCount = 0,
                        SenderProfile = new()
                        {
                            EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                            )
                            {
                                { "foo",
                                [
                                    "string"
                                ] },
                            },
                            EventTypes =
                            [
                                "string"
                            ],
                        },
                        SigningSecret = "signing_secret",
                        TimeoutSeconds = 0,
                        UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        WebhookVersion = 0,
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
        var model = new ApiResponseOfWebhooksList
        {
            Data = new WebhooksList()
            {
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
                Webhooks =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        AgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        ConsecutiveFailures = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        DisplayName = "display_name",
                        EndpointUrl = "endpoint_url",
                        EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                        )
                        {
                            { "foo",
                            [
                                "string"
                            ] },
                        },
                        EventTypes =
                        [
                            "string"
                        ],
                        IsActive = true,
                        IsInheritable = true,
                        LastDeliveryAttemptAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        LastSuccessfulDeliveryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        RetryCount = 0,
                        SenderProfile = new()
                        {
                            EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                            )
                            {
                                { "foo",
                                [
                                    "string"
                                ] },
                            },
                            EventTypes =
                            [
                                "string"
                            ],
                        },
                        SigningSecret = "signing_secret",
                        TimeoutSeconds = 0,
                        UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        WebhookVersion = 0,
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
        var model = new ApiResponseOfWebhooksList
        {
            Data = new WebhooksList()
            {
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
                Webhooks =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        AgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        ConsecutiveFailures = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        DisplayName = "display_name",
                        EndpointUrl = "endpoint_url",
                        EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                        )
                        {
                            { "foo",
                            [
                                "string"
                            ] },
                        },
                        EventTypes =
                        [
                            "string"
                        ],
                        IsActive = true,
                        IsInheritable = true,
                        LastDeliveryAttemptAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        LastSuccessfulDeliveryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        RetryCount = 0,
                        SenderProfile = new()
                        {
                            EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                            )
                            {
                                { "foo",
                                [
                                    "string"
                                ] },
                            },
                            EventTypes =
                            [
                                "string"
                            ],
                        },
                        SigningSecret = "signing_secret",
                        TimeoutSeconds = 0,
                        UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        WebhookVersion = 0,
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
        var model = new ApiResponseOfWebhooksList
        {
            Data = new WebhooksList()
            {
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
                Webhooks =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        AgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        ConsecutiveFailures = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        DisplayName = "display_name",
                        EndpointUrl = "endpoint_url",
                        EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                        )
                        {
                            { "foo",
                            [
                                "string"
                            ] },
                        },
                        EventTypes =
                        [
                            "string"
                        ],
                        IsActive = true,
                        IsInheritable = true,
                        LastDeliveryAttemptAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        LastSuccessfulDeliveryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        RetryCount = 0,
                        SenderProfile = new()
                        {
                            EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                            )
                            {
                                { "foo",
                                [
                                    "string"
                                ] },
                            },
                            EventTypes =
                            [
                                "string"
                            ],
                        },
                        SigningSecret = "signing_secret",
                        TimeoutSeconds = 0,
                        UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        WebhookVersion = 0,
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
        var model = new ApiResponseOfWebhooksList
        {
            Data = new WebhooksList()
            {
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
                Webhooks =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        AgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        ConsecutiveFailures = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        DisplayName = "display_name",
                        EndpointUrl = "endpoint_url",
                        EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                        )
                        {
                            { "foo",
                            [
                                "string"
                            ] },
                        },
                        EventTypes =
                        [
                            "string"
                        ],
                        IsActive = true,
                        IsInheritable = true,
                        LastDeliveryAttemptAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        LastSuccessfulDeliveryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        RetryCount = 0,
                        SenderProfile = new()
                        {
                            EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                            )
                            {
                                { "foo",
                                [
                                    "string"
                                ] },
                            },
                            EventTypes =
                            [
                                "string"
                            ],
                        },
                        SigningSecret = "signing_secret",
                        TimeoutSeconds = 0,
                        UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        WebhookVersion = 0,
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
        var model = new ApiResponseOfWebhooksList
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
        var model = new ApiResponseOfWebhooksList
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
        var model = new ApiResponseOfWebhooksList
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
        var model = new ApiResponseOfWebhooksList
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
        var model = new ApiResponseOfWebhooksList
        {
            Data = new WebhooksList()
            {
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
                Webhooks =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        AgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        ConsecutiveFailures = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        DisplayName = "display_name",
                        EndpointUrl = "endpoint_url",
                        EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                        )
                        {
                            { "foo",
                            [
                                "string"
                            ] },
                        },
                        EventTypes =
                        [
                            "string"
                        ],
                        IsActive = true,
                        IsInheritable = true,
                        LastDeliveryAttemptAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        LastSuccessfulDeliveryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        RetryCount = 0,
                        SenderProfile = new()
                        {
                            EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                            )
                            {
                                { "foo",
                                [
                                    "string"
                                ] },
                            },
                            EventTypes =
                            [
                                "string"
                            ],
                        },
                        SigningSecret = "signing_secret",
                        TimeoutSeconds = 0,
                        UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        WebhookVersion = 0,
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

        ApiResponseOfWebhooksList copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ApiResponseOfWebhooksListDataTest : TestBase
{
    [Fact]
    public void WebhooksListValidationWorks()
    {
        ApiResponseOfWebhooksListData value = new WebhooksList()
        {
            Pagination = new()
            {
                Cursors = new PaginationCursors()
                {
                    After = "after",
                    Before = "before",
                },
                HasMore = true,
                Page = 0,
                PageSize = 0,
                TotalCount = 0,
                TotalPages = 0,
            },
            Webhooks =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    ConsecutiveFailures = 0,
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    DisplayName = "display_name",
                    EndpointUrl = "endpoint_url",
                    EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                    )
                    {
                        { "foo",
                        [
                            "string"
                        ] },
                    },
                    EventTypes =
                    [
                        "string"
                    ],
                    IsActive = true,
                    IsInheritable = true,
                    LastDeliveryAttemptAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    LastSuccessfulDeliveryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    RetryCount = 0,
                    SenderProfile = new()
                    {
                        EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                        )
                        {
                            { "foo",
                            [
                                "string"
                            ] },
                        },
                        EventTypes =
                        [
                            "string"
                        ],
                    },
                    SigningSecret = "signing_secret",
                    TimeoutSeconds = 0,
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    WebhookVersion = 0,
                },
            ],
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        ApiResponseOfWebhooksListData value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void WebhooksListSerializationRoundtripWorks()
    {
        ApiResponseOfWebhooksListData value = new WebhooksList()
        {
            Pagination = new()
            {
                Cursors = new PaginationCursors()
                {
                    After = "after",
                    Before = "before",
                },
                HasMore = true,
                Page = 0,
                PageSize = 0,
                TotalCount = 0,
                TotalPages = 0,
            },
            Webhooks =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    ConsecutiveFailures = 0,
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CustomerID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    DisplayName = "display_name",
                    EndpointUrl = "endpoint_url",
                    EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                    )
                    {
                        { "foo",
                        [
                            "string"
                        ] },
                    },
                    EventTypes =
                    [
                        "string"
                    ],
                    IsActive = true,
                    IsInheritable = true,
                    LastDeliveryAttemptAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    LastSuccessfulDeliveryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    RetryCount = 0,
                    SenderProfile = new()
                    {
                        EventFilters = new Dictionary<string, IReadOnlyList<string>>(

                        )
                        {
                            { "foo",
                            [
                                "string"
                            ] },
                        },
                        EventTypes =
                        [
                            "string"
                        ],
                    },
                    SigningSecret = "signing_secret",
                    TimeoutSeconds = 0,
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    WebhookVersion = 0,
                },
            ],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfWebhooksListData>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        ApiResponseOfWebhooksListData value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfWebhooksListData>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class ApiResponseOfWebhooksListErrorTest : TestBase
{
    [Fact]
    public void DetailValidationWorks()
    {
        ApiResponseOfWebhooksListError value = new ErrorDetail()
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
        ApiResponseOfWebhooksListError value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void DetailSerializationRoundtripWorks()
    {
        ApiResponseOfWebhooksListError value = new ErrorDetail()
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
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfWebhooksListError>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        ApiResponseOfWebhooksListError value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfWebhooksListError>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}