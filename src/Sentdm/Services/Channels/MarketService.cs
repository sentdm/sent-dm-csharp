using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Sentdm.Core;
using Sentdm.Exceptions;
using Markets = Sentdm.Models.Channels.Markets;

namespace Sentdm.Services.Channels;

/// <inheritdoc/>
public sealed class MarketService : IMarketService
{
    readonly Lazy<IMarketServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IMarketServiceWithRawResponse WithRawResponse {
        get { return _withRawResponse.Value; }
    }

    readonly ISentClient _client;

    /// <inheritdoc/>
    public IMarketService WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    { return new MarketService(this._client.WithOptions(modifier)); }

    public MarketService (ISentClient client)
    {
        _client =client ;

        _withRawResponse =new(
            () => new MarketServiceWithRawResponse(client.WithRawResponse)
        ) ;
    }

    /// <inheritdoc/>
    public async Task<Markets::ApiResponseOfChannelMarket> Retrieve(
        Markets::MarketRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this.WithRawResponse.Retrieve(parameters, cancellationToken).ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }/// <inheritdoc/>
    public Task<Markets::ApiResponseOfChannelMarket> Retrieve(
        ApiEnum<string, Markets::Type> type,
        Markets::MarketRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(parameters with{
            Type = type
        }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Markets::ApiResponseOfChannelMarket> Update(
        Markets::MarketUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this.WithRawResponse.Update(parameters, cancellationToken).ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }/// <inheritdoc/>
    public Task<Markets::ApiResponseOfChannelMarket> Update(
        ApiEnum<string, Markets::MarketUpdateParamsType> type,
        Markets::MarketUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with{
            Type = type
        }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Markets::ApiResponseOfListOfChannelMarket> List(
        Markets::MarketListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this.WithRawResponse.List(parameters, cancellationToken).ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }/// <inheritdoc/>
    public Task<Markets::ApiResponseOfListOfChannelMarket> List(
        ApiEnum<string, Markets::MarketListParamsChannel> channel,
        Markets::MarketListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with{
            Channel = channel
        }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Markets::ApiResponseOfChannelMarket> AddNumbers(
        Markets::MarketAddNumbersParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this.WithRawResponse.AddNumbers(parameters, cancellationToken).ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }/// <inheritdoc/>
    public Task<Markets::ApiResponseOfChannelMarket> AddNumbers(
        ApiEnum<string, Markets::MarketAddNumbersParamsType> type,
        Markets::MarketAddNumbersParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.AddNumbers(parameters with{
            Type = type
        }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Markets::ApiResponseOfMarketNumbers> ListNumbers(
        Markets::MarketListNumbersParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this.WithRawResponse.ListNumbers(parameters, cancellationToken).ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }/// <inheritdoc/>
    public Task<Markets::ApiResponseOfMarketNumbers> ListNumbers(
        ApiEnum<string, Markets::MarketListNumbersParamsType> type,
        Markets::MarketListNumbersParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.ListNumbers(parameters with{
            Type = type
        }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Markets::ApiResponseOfChannelMarket> ReplaceNumbers(
        Markets::MarketReplaceNumbersParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this.WithRawResponse.ReplaceNumbers(parameters, cancellationToken).ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }/// <inheritdoc/>
    public Task<Markets::ApiResponseOfChannelMarket> ReplaceNumbers(
        ApiEnum<string, Markets::MarketReplaceNumbersParamsType> type,
        Markets::MarketReplaceNumbersParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.ReplaceNumbers(parameters with{
            Type = type
        }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class MarketServiceWithRawResponse : IMarketServiceWithRawResponse
{
    readonly ISentClientWithRawResponse _client;

    /// <inheritdoc/>
    public IMarketServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new MarketServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public MarketServiceWithRawResponse (ISentClientWithRawResponse client)
    { _client =client ; }

    /// <inheritdoc/>
    public async Task<HttpResponse<Markets::ApiResponseOfChannelMarket>> Retrieve(
        Markets::MarketRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.Type == null)
        {
            throw new SentInvalidDataException(
                "'parameters.Type' cannot be null"
            );
        }

        HttpRequest<Markets::MarketRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(response, async ( token )=>{
            var apiResponseOfChannelMarket = await response.Deserialize<Markets::ApiResponseOfChannelMarket>(token).ConfigureAwait(false);
            if (this._client.ResponseValidation) {
                apiResponseOfChannelMarket.Validate();
            }
            return apiResponseOfChannelMarket;
        });
    }/// <inheritdoc/>
    public Task<HttpResponse<Markets::ApiResponseOfChannelMarket>> Retrieve(
        ApiEnum<string, Markets::Type> type,
        Markets::MarketRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(parameters with{
            Type = type
        }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<Markets::ApiResponseOfChannelMarket>> Update(
        Markets::MarketUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.Type == null)
        {
            throw new SentInvalidDataException(
                "'parameters.Type' cannot be null"
            );
        }

        HttpRequest<Markets::MarketUpdateParams> request = new()
        {
            Method = SentClientWithRawResponse.PatchMethod,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(response, async ( token )=>{
            var apiResponseOfChannelMarket = await response.Deserialize<Markets::ApiResponseOfChannelMarket>(token).ConfigureAwait(false);
            if (this._client.ResponseValidation) {
                apiResponseOfChannelMarket.Validate();
            }
            return apiResponseOfChannelMarket;
        });
    }/// <inheritdoc/>
    public Task<HttpResponse<Markets::ApiResponseOfChannelMarket>> Update(
        ApiEnum<string, Markets::MarketUpdateParamsType> type,
        Markets::MarketUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with{
            Type = type
        }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<Markets::ApiResponseOfListOfChannelMarket>> List(
        Markets::MarketListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.Channel == null)
        {
            throw new SentInvalidDataException(
                "'parameters.Channel' cannot be null"
            );
        }

        HttpRequest<Markets::MarketListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(response, async ( token )=>{
            var apiResponseOfListOfChannelMarket = await response.Deserialize<Markets::ApiResponseOfListOfChannelMarket>(token).ConfigureAwait(false);
            if (this._client.ResponseValidation) {
                apiResponseOfListOfChannelMarket.Validate();
            }
            return apiResponseOfListOfChannelMarket;
        });
    }/// <inheritdoc/>
    public Task<HttpResponse<Markets::ApiResponseOfListOfChannelMarket>> List(
        ApiEnum<string, Markets::MarketListParamsChannel> channel,
        Markets::MarketListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with{
            Channel = channel
        }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<Markets::ApiResponseOfChannelMarket>> AddNumbers(
        Markets::MarketAddNumbersParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.Type == null)
        {
            throw new SentInvalidDataException(
                "'parameters.Type' cannot be null"
            );
        }

        HttpRequest<Markets::MarketAddNumbersParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(response, async ( token )=>{
            var apiResponseOfChannelMarket = await response.Deserialize<Markets::ApiResponseOfChannelMarket>(token).ConfigureAwait(false);
            if (this._client.ResponseValidation) {
                apiResponseOfChannelMarket.Validate();
            }
            return apiResponseOfChannelMarket;
        });
    }/// <inheritdoc/>
    public Task<HttpResponse<Markets::ApiResponseOfChannelMarket>> AddNumbers(
        ApiEnum<string, Markets::MarketAddNumbersParamsType> type,
        Markets::MarketAddNumbersParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.AddNumbers(parameters with{
            Type = type
        }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<Markets::ApiResponseOfMarketNumbers>> ListNumbers(
        Markets::MarketListNumbersParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.Type == null)
        {
            throw new SentInvalidDataException(
                "'parameters.Type' cannot be null"
            );
        }

        HttpRequest<Markets::MarketListNumbersParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(response, async ( token )=>{
            var apiResponseOfMarketNumbers = await response.Deserialize<Markets::ApiResponseOfMarketNumbers>(token).ConfigureAwait(false);
            if (this._client.ResponseValidation) {
                apiResponseOfMarketNumbers.Validate();
            }
            return apiResponseOfMarketNumbers;
        });
    }/// <inheritdoc/>
    public Task<HttpResponse<Markets::ApiResponseOfMarketNumbers>> ListNumbers(
        ApiEnum<string, Markets::MarketListNumbersParamsType> type,
        Markets::MarketListNumbersParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.ListNumbers(parameters with{
            Type = type
        }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<Markets::ApiResponseOfChannelMarket>> ReplaceNumbers(
        Markets::MarketReplaceNumbersParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.Type == null)
        {
            throw new SentInvalidDataException(
                "'parameters.Type' cannot be null"
            );
        }

        HttpRequest<Markets::MarketReplaceNumbersParams> request = new()
        {
            Method = SentClientWithRawResponse.PatchMethod,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(response, async ( token )=>{
            var apiResponseOfChannelMarket = await response.Deserialize<Markets::ApiResponseOfChannelMarket>(token).ConfigureAwait(false);
            if (this._client.ResponseValidation) {
                apiResponseOfChannelMarket.Validate();
            }
            return apiResponseOfChannelMarket;
        });
    }/// <inheritdoc/>
    public Task<HttpResponse<Markets::ApiResponseOfChannelMarket>> ReplaceNumbers(
        ApiEnum<string, Markets::MarketReplaceNumbersParamsType> type,
        Markets::MarketReplaceNumbersParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.ReplaceNumbers(parameters with{
            Type = type
        }, cancellationToken);
    }
}