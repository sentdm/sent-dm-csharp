using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Voice.Calls;
using Sentdm.Models.Webhooks;

namespace Sentdm.Tests.Models.Voice.Calls;

public class ApiResponseOfCallsListTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ApiResponseOfCallsList
        {
            Data = new CallsList()
            {
                Calls =
                [
                    new()
                    {
                        ID = "id",
                        AgentID = "agent_id",
                        AnsweredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        CallerIDUsed = "caller_id_used",
                        ConnectedNumber = "connected_number",
                        Direction = "direction",
                        DurationSeconds = 0,
                        EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        FailureReason = "failure_reason",
                        From = new()
                        {
                            Kind = "kind",
                            Value = "value",
                        },
                        Legs =
                        [
                            new()
                            {
                                BilledMinutes = 0,
                                Cost = 0,
                                Currency = "currency",
                                Direction = "direction",
                                Number = "number",
                            },
                        ],
                        Mode = "mode",
                        Number = "number",
                        Price = 0,
                        RecordingAvailable = true,
                        StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Status = "status",
                        Timeline =
                        [
                            new()
                            {
                                Status = "status",
                                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            },
                        ],
                        To = new()
                        {
                            Kind = "kind",
                            Value = "value",
                        },
                    },
                ],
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

        ApiResponseOfCallsListData expectedData = new CallsList()
        {
            Calls =
            [
                new()
                {
                    ID = "id",
                    AgentID = "agent_id",
                    AnsweredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CallerIDUsed = "caller_id_used",
                    ConnectedNumber = "connected_number",
                    Direction = "direction",
                    DurationSeconds = 0,
                    EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    FailureReason = "failure_reason",
                    From = new()
                    {
                        Kind = "kind",
                        Value = "value",
                    },
                    Legs =
                    [
                        new()
                        {
                            BilledMinutes = 0,
                            Cost = 0,
                            Currency = "currency",
                            Direction = "direction",
                            Number = "number",
                        },
                    ],
                    Mode = "mode",
                    Number = "number",
                    Price = 0,
                    RecordingAvailable = true,
                    StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Status = "status",
                    Timeline =
                    [
                        new()
                        {
                            Status = "status",
                            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    To = new()
                    {
                        Kind = "kind",
                        Value = "value",
                    },
                },
            ],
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
        };
        ApiResponseOfCallsListError expectedError = new ErrorDetail()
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
        var model = new ApiResponseOfCallsList
        {
            Data = new CallsList()
            {
                Calls =
                [
                    new()
                    {
                        ID = "id",
                        AgentID = "agent_id",
                        AnsweredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        CallerIDUsed = "caller_id_used",
                        ConnectedNumber = "connected_number",
                        Direction = "direction",
                        DurationSeconds = 0,
                        EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        FailureReason = "failure_reason",
                        From = new()
                        {
                            Kind = "kind",
                            Value = "value",
                        },
                        Legs =
                        [
                            new()
                            {
                                BilledMinutes = 0,
                                Cost = 0,
                                Currency = "currency",
                                Direction = "direction",
                                Number = "number",
                            },
                        ],
                        Mode = "mode",
                        Number = "number",
                        Price = 0,
                        RecordingAvailable = true,
                        StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Status = "status",
                        Timeline =
                        [
                            new()
                            {
                                Status = "status",
                                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            },
                        ],
                        To = new()
                        {
                            Kind = "kind",
                            Value = "value",
                        },
                    },
                ],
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
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfCallsList>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ApiResponseOfCallsList
        {
            Data = new CallsList()
            {
                Calls =
                [
                    new()
                    {
                        ID = "id",
                        AgentID = "agent_id",
                        AnsweredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        CallerIDUsed = "caller_id_used",
                        ConnectedNumber = "connected_number",
                        Direction = "direction",
                        DurationSeconds = 0,
                        EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        FailureReason = "failure_reason",
                        From = new()
                        {
                            Kind = "kind",
                            Value = "value",
                        },
                        Legs =
                        [
                            new()
                            {
                                BilledMinutes = 0,
                                Cost = 0,
                                Currency = "currency",
                                Direction = "direction",
                                Number = "number",
                            },
                        ],
                        Mode = "mode",
                        Number = "number",
                        Price = 0,
                        RecordingAvailable = true,
                        StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Status = "status",
                        Timeline =
                        [
                            new()
                            {
                                Status = "status",
                                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            },
                        ],
                        To = new()
                        {
                            Kind = "kind",
                            Value = "value",
                        },
                    },
                ],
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
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfCallsList>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        ApiResponseOfCallsListData expectedData = new CallsList()
        {
            Calls =
            [
                new()
                {
                    ID = "id",
                    AgentID = "agent_id",
                    AnsweredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CallerIDUsed = "caller_id_used",
                    ConnectedNumber = "connected_number",
                    Direction = "direction",
                    DurationSeconds = 0,
                    EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    FailureReason = "failure_reason",
                    From = new()
                    {
                        Kind = "kind",
                        Value = "value",
                    },
                    Legs =
                    [
                        new()
                        {
                            BilledMinutes = 0,
                            Cost = 0,
                            Currency = "currency",
                            Direction = "direction",
                            Number = "number",
                        },
                    ],
                    Mode = "mode",
                    Number = "number",
                    Price = 0,
                    RecordingAvailable = true,
                    StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Status = "status",
                    Timeline =
                    [
                        new()
                        {
                            Status = "status",
                            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    To = new()
                    {
                        Kind = "kind",
                        Value = "value",
                    },
                },
            ],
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
        };
        ApiResponseOfCallsListError expectedError = new ErrorDetail()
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
        var model = new ApiResponseOfCallsList
        {
            Data = new CallsList()
            {
                Calls =
                [
                    new()
                    {
                        ID = "id",
                        AgentID = "agent_id",
                        AnsweredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        CallerIDUsed = "caller_id_used",
                        ConnectedNumber = "connected_number",
                        Direction = "direction",
                        DurationSeconds = 0,
                        EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        FailureReason = "failure_reason",
                        From = new()
                        {
                            Kind = "kind",
                            Value = "value",
                        },
                        Legs =
                        [
                            new()
                            {
                                BilledMinutes = 0,
                                Cost = 0,
                                Currency = "currency",
                                Direction = "direction",
                                Number = "number",
                            },
                        ],
                        Mode = "mode",
                        Number = "number",
                        Price = 0,
                        RecordingAvailable = true,
                        StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Status = "status",
                        Timeline =
                        [
                            new()
                            {
                                Status = "status",
                                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            },
                        ],
                        To = new()
                        {
                            Kind = "kind",
                            Value = "value",
                        },
                    },
                ],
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
        var model = new ApiResponseOfCallsList
        {
            Data = new CallsList()
            {
                Calls =
                [
                    new()
                    {
                        ID = "id",
                        AgentID = "agent_id",
                        AnsweredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        CallerIDUsed = "caller_id_used",
                        ConnectedNumber = "connected_number",
                        Direction = "direction",
                        DurationSeconds = 0,
                        EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        FailureReason = "failure_reason",
                        From = new()
                        {
                            Kind = "kind",
                            Value = "value",
                        },
                        Legs =
                        [
                            new()
                            {
                                BilledMinutes = 0,
                                Cost = 0,
                                Currency = "currency",
                                Direction = "direction",
                                Number = "number",
                            },
                        ],
                        Mode = "mode",
                        Number = "number",
                        Price = 0,
                        RecordingAvailable = true,
                        StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Status = "status",
                        Timeline =
                        [
                            new()
                            {
                                Status = "status",
                                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            },
                        ],
                        To = new()
                        {
                            Kind = "kind",
                            Value = "value",
                        },
                    },
                ],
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
        var model = new ApiResponseOfCallsList
        {
            Data = new CallsList()
            {
                Calls =
                [
                    new()
                    {
                        ID = "id",
                        AgentID = "agent_id",
                        AnsweredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        CallerIDUsed = "caller_id_used",
                        ConnectedNumber = "connected_number",
                        Direction = "direction",
                        DurationSeconds = 0,
                        EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        FailureReason = "failure_reason",
                        From = new()
                        {
                            Kind = "kind",
                            Value = "value",
                        },
                        Legs =
                        [
                            new()
                            {
                                BilledMinutes = 0,
                                Cost = 0,
                                Currency = "currency",
                                Direction = "direction",
                                Number = "number",
                            },
                        ],
                        Mode = "mode",
                        Number = "number",
                        Price = 0,
                        RecordingAvailable = true,
                        StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Status = "status",
                        Timeline =
                        [
                            new()
                            {
                                Status = "status",
                                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            },
                        ],
                        To = new()
                        {
                            Kind = "kind",
                            Value = "value",
                        },
                    },
                ],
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
        var model = new ApiResponseOfCallsList
        {
            Data = new CallsList()
            {
                Calls =
                [
                    new()
                    {
                        ID = "id",
                        AgentID = "agent_id",
                        AnsweredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        CallerIDUsed = "caller_id_used",
                        ConnectedNumber = "connected_number",
                        Direction = "direction",
                        DurationSeconds = 0,
                        EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        FailureReason = "failure_reason",
                        From = new()
                        {
                            Kind = "kind",
                            Value = "value",
                        },
                        Legs =
                        [
                            new()
                            {
                                BilledMinutes = 0,
                                Cost = 0,
                                Currency = "currency",
                                Direction = "direction",
                                Number = "number",
                            },
                        ],
                        Mode = "mode",
                        Number = "number",
                        Price = 0,
                        RecordingAvailable = true,
                        StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Status = "status",
                        Timeline =
                        [
                            new()
                            {
                                Status = "status",
                                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            },
                        ],
                        To = new()
                        {
                            Kind = "kind",
                            Value = "value",
                        },
                    },
                ],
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
        var model = new ApiResponseOfCallsList
        {
            Data = new CallsList()
            {
                Calls =
                [
                    new()
                    {
                        ID = "id",
                        AgentID = "agent_id",
                        AnsweredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        CallerIDUsed = "caller_id_used",
                        ConnectedNumber = "connected_number",
                        Direction = "direction",
                        DurationSeconds = 0,
                        EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        FailureReason = "failure_reason",
                        From = new()
                        {
                            Kind = "kind",
                            Value = "value",
                        },
                        Legs =
                        [
                            new()
                            {
                                BilledMinutes = 0,
                                Cost = 0,
                                Currency = "currency",
                                Direction = "direction",
                                Number = "number",
                            },
                        ],
                        Mode = "mode",
                        Number = "number",
                        Price = 0,
                        RecordingAvailable = true,
                        StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Status = "status",
                        Timeline =
                        [
                            new()
                            {
                                Status = "status",
                                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            },
                        ],
                        To = new()
                        {
                            Kind = "kind",
                            Value = "value",
                        },
                    },
                ],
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
        var model = new ApiResponseOfCallsList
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
        var model = new ApiResponseOfCallsList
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
        var model = new ApiResponseOfCallsList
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
        var model = new ApiResponseOfCallsList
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
        var model = new ApiResponseOfCallsList
        {
            Data = new CallsList()
            {
                Calls =
                [
                    new()
                    {
                        ID = "id",
                        AgentID = "agent_id",
                        AnsweredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        CallerIDUsed = "caller_id_used",
                        ConnectedNumber = "connected_number",
                        Direction = "direction",
                        DurationSeconds = 0,
                        EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        FailureReason = "failure_reason",
                        From = new()
                        {
                            Kind = "kind",
                            Value = "value",
                        },
                        Legs =
                        [
                            new()
                            {
                                BilledMinutes = 0,
                                Cost = 0,
                                Currency = "currency",
                                Direction = "direction",
                                Number = "number",
                            },
                        ],
                        Mode = "mode",
                        Number = "number",
                        Price = 0,
                        RecordingAvailable = true,
                        StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Status = "status",
                        Timeline =
                        [
                            new()
                            {
                                Status = "status",
                                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            },
                        ],
                        To = new()
                        {
                            Kind = "kind",
                            Value = "value",
                        },
                    },
                ],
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

        ApiResponseOfCallsList copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ApiResponseOfCallsListDataTest : TestBase
{
    [Fact]
    public void CallsListValidationWorks()
    {
        ApiResponseOfCallsListData value = new CallsList()
        {
            Calls =
            [
                new()
                {
                    ID = "id",
                    AgentID = "agent_id",
                    AnsweredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CallerIDUsed = "caller_id_used",
                    ConnectedNumber = "connected_number",
                    Direction = "direction",
                    DurationSeconds = 0,
                    EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    FailureReason = "failure_reason",
                    From = new()
                    {
                        Kind = "kind",
                        Value = "value",
                    },
                    Legs =
                    [
                        new()
                        {
                            BilledMinutes = 0,
                            Cost = 0,
                            Currency = "currency",
                            Direction = "direction",
                            Number = "number",
                        },
                    ],
                    Mode = "mode",
                    Number = "number",
                    Price = 0,
                    RecordingAvailable = true,
                    StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Status = "status",
                    Timeline =
                    [
                        new()
                        {
                            Status = "status",
                            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    To = new()
                    {
                        Kind = "kind",
                        Value = "value",
                    },
                },
            ],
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
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        ApiResponseOfCallsListData value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void CallsListSerializationRoundtripWorks()
    {
        ApiResponseOfCallsListData value = new CallsList()
        {
            Calls =
            [
                new()
                {
                    ID = "id",
                    AgentID = "agent_id",
                    AnsweredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CallerIDUsed = "caller_id_used",
                    ConnectedNumber = "connected_number",
                    Direction = "direction",
                    DurationSeconds = 0,
                    EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    FailureReason = "failure_reason",
                    From = new()
                    {
                        Kind = "kind",
                        Value = "value",
                    },
                    Legs =
                    [
                        new()
                        {
                            BilledMinutes = 0,
                            Cost = 0,
                            Currency = "currency",
                            Direction = "direction",
                            Number = "number",
                        },
                    ],
                    Mode = "mode",
                    Number = "number",
                    Price = 0,
                    RecordingAvailable = true,
                    StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Status = "status",
                    Timeline =
                    [
                        new()
                        {
                            Status = "status",
                            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    To = new()
                    {
                        Kind = "kind",
                        Value = "value",
                    },
                },
            ],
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
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfCallsListData>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        ApiResponseOfCallsListData value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfCallsListData>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class ApiResponseOfCallsListErrorTest : TestBase
{
    [Fact]
    public void DetailValidationWorks()
    {
        ApiResponseOfCallsListError value = new ErrorDetail()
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
        ApiResponseOfCallsListError value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void DetailSerializationRoundtripWorks()
    {
        ApiResponseOfCallsListError value = new ErrorDetail()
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
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfCallsListError>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        ApiResponseOfCallsListError value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfCallsListError>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}