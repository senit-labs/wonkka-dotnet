# Wonkka .NET SDK

The official client for the [Wonkka API](https://wonkka.app/developers). It
targets .NET 8 and uses only the base class library (`HttpClient`,
`System.Text.Json`), so it brings no other package with it.

```bash
dotnet add package Wonkka
```

```csharp
using Wonkka;

var wonkka = new WonkkaClient(Environment.GetEnvironmentVariable("WONKKA_API_KEY")!);

var orders = (await wonkka.Orders.ListAsync(new OrdersListParams { Status = "confirmed" })).Data;
```

A key that starts with `wk_test_` talks to the sandbox: no money moves and no
real customer is written to.

One client can be shared by the whole application. Every method takes a
`CancellationToken` as its last argument. The base URL, how long to wait for
each answer (30 seconds), how many times a failed request is sent again (2)
and the `HttpClient` to send with are options:

```csharp
var wonkka = new WonkkaClient(apiKey, new WonkkaClientOptions
{
    Timeout = TimeSpan.FromSeconds(10),
    MaxRetries = 0,
    HttpClient = httpClientFactory.CreateClient(),
});
```

## Retries

A request that got no answer (the connection failed, or the timeout passed)
or that the API could not serve (408, 429, 500, 502, 503, 504) is sent
again, up to `MaxRetries` times. The client waits before each retry: what
the API's `Retry-After` asks, or a little longer every time.

Every request that writes carries an `Idempotency-Key` the client makes
itself, the same on each retry of a call, so a write whose answer was lost
is answered again and never applied twice.

## Every page of a list

```csharp
await foreach (var product in wonkka.Paginate(
    wonkka.Products.ListAsync, new ProductsListParams { Limit = 100 }))
{
    Console.WriteLine(product.Name);
}
```

## Errors

A request the API refuses throws a `WonkkaException`. Branch on its `Code`,
which never changes; the `Message` is for people. `Status`, `RequestId` and
`Issues` (the fields that were not accepted) come with it. A request that
never got an answer, after its retries, throws a `WonkkaConnectionException`
instead: the connection failed, or the timeout passed.

```csharp
try
{
    await wonkka.Orders.ProgressAsync(orderId, new OrderProgress { Status = "ready" });
}
catch (WonkkaException error) when (error.Code == "order.cannot_move")
{
}
```

## Types

Every object of the API is a `record` with init-only properties. A field
the API always sends is `required`; one that may be null is a nullable type.
Dates are the ISO 8601 strings the API writes, amounts are `long` in the
currency's smallest unit, and a value from a fixed list (a status, an event
type) is a `string`, so one the API adds later is still read. `Event.Data`
is a `JsonElement`: read it as the object its `Type` names, with the SDK's
own `WonkkaJson.Options`, which read an answer even when a field is missing.

```csharp
if (wonkkaEvent.Type == "order.created")
{
    var order = wonkkaEvent.Data?.Deserialize<Order>(WonkkaJson.Options);
}
```

### Clearing a field

In a request, a property left unassigned is left out, and the API keeps
what it has. The few fields that can also be cleared are an `Optional<T>`:
assigning one, even `null`, writes it.

```csharp
// {"name":"Paula","email":null}: renames the customer and removes the email.
await wonkka.Customers.SyncAsync(id, new CustomerWrite { Name = "Paula", Email = null });
```

Mind this when copying from a variable that may be null: `Email = email`
clears the field when `email` is null. Leave the property out to keep it.

## Webhooks

`Webhooks.Verify` checks the signature against the raw body and returns the
event. It throws a `WebhookVerificationException` when the request does not
come from Wonkka, was altered, or is more than five minutes old.

```csharp
app.MapPost("/webhooks/wonkka", async (HttpRequest request) =>
{
    using var reader = new StreamReader(request.Body);
    var body = await reader.ReadToEndAsync();
    var headers = request.Headers.ToDictionary(header => header.Key, header => header.Value.ToString());
    try
    {
        var wonkkaEvent = Webhooks.Verify(
            body, headers, Environment.GetEnvironmentVariable("WONKKA_WEBHOOK_SECRET")!);
        if (wonkkaEvent.Type == "order.created")
        {
            var order = wonkkaEvent.Data?.Deserialize<Order>(WonkkaJson.Options);
        }
        return Results.Ok();
    }
    catch (WebhookVerificationException)
    {
        return Results.BadRequest();
    }
});
```

The client is generated from the API's contract, so its methods and types
are always the ones the API answers with.
