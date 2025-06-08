using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private readonly MyMediator _myMediator;

    public WeatherForecastController(MyMediator myMediator)
    {
        _myMediator = myMediator;
    }

    public JsonResult SellBet(int id)
    {
        var live22SellBetRequest = new Live22SellBetRequest() { CustId = id };
        var geminiSellBetRequest = new GeminiSellBetRequest() { PlayerId = id };
        // if (id % 2 == 0)
        // {
        //     var live22SellBetResponse = _myMediator.Send(live22SellBetRequest);
        //     return new JsonResult(live22SellBetResponse);
        // }
        //
        // var response = _myMediator.Send(live22SellBetRequest);
        var response = _myMediator.Send(geminiSellBetRequest);
        return new JsonResult(response);
    }
}

// public abstract class MyHandlerBase
// {
//     public abstract object? Execute(object request);
// }
//
// public abstract class MyHandlerBase<TResponse> : MyHandlerBase
// {
//     public abstract TResponse Execute(IMyRequest<TResponse> request);
// }

public class MyMediator
{
    // private static readonly ConcurrentDictionary<Type, MyHandlerBase> _requestHandlers = new();
    private readonly IServiceProvider _serviceProvider;

    public MyMediator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public TResponse Send<TResponse>(IMyRequest<TResponse> request)
    {
        // var handler = (MyHandlerBase<TResponse>)_requestHandlers.GetOrAdd(request.GetType(), static requestType =>
        // {
        //     var wrapperType = typeof(IMyRequest<TResponse>).MakeGenericType(requestType, typeof(TResponse));
        //     var wrapper = Activator.CreateInstance(wrapperType) ??
        //                   throw new InvalidOperationException($"Could not create wrapper type for {requestType}");
        //     return (MyHandlerBase<TResponse>)wrapper;
        // });
        //
        // return handler.Execute(request);
        var myRequestHandler = _serviceProvider.GetService<IMyRequestHandler<IMyRequest<TResponse>, TResponse>>();
        return myRequestHandler!.Execute(request);
    }
}

public interface IMyRequestHandler<in TRequest, out TResponse> where TRequest : IMyRequest<TResponse>
{
    TResponse Execute(TRequest request, CancellationToken cancellationToken = default);
}

public class Live22SellBetHandler : IMyRequestHandler<Live22SellBetRequest, Live22SellBetResponse>
{
    public Live22SellBetResponse Execute(Live22SellBetRequest request, CancellationToken cancellationToken = default)
    {
        return new Live22SellBetResponse() { Amount = 22m };
    }
}

public class GeminiSellBetHandler : IMyRequestHandler<GeminiSellBetRequest, GeminiSellBetResponse>
{
    public GeminiSellBetResponse Execute(GeminiSellBetRequest request, CancellationToken cancellationToken = default)
    {
        return new GeminiSellBetResponse() { Stake = 91 };
    }
}

public class GeminiSellBetResponse
{
    public int Stake { get; set; }

    public override string ToString()
    {
        return $"{nameof(Stake)}: {Stake}";
    }
}

public class GeminiSellBetRequest : IMyRequest<GeminiSellBetResponse>
{
    public int PlayerId { get; set; }
}

public class Live22SellBetResponse
{
    public override string ToString()
    {
        return $"{nameof(Amount)}: {Amount}";
    }

    public decimal Amount { get; set; }
}

public class Live22SellBetRequest : IMyRequest<Live22SellBetResponse>
{
    public int CustId { get; set; }
}

public interface IMyRequest<TResponse>
{
}