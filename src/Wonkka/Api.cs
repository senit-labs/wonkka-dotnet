// Generated from the API's contract. Do not edit: the generator rewrites it.
#nullable enable

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace Wonkka;

public sealed partial class WonkkaClient
{
    private AccountResource? _account;

    public AccountResource Account => _account ??= new AccountResource(this);

    private LocationsResource? _locations;

    public LocationsResource Locations => _locations ??= new LocationsResource(this);

    private ProductsResource? _products;

    public ProductsResource Products => _products ??= new ProductsResource(this);

    private DiscountsResource? _discounts;

    public DiscountsResource Discounts => _discounts ??= new DiscountsResource(this);

    private CustomersResource? _customers;

    public CustomersResource Customers => _customers ??= new CustomersResource(this);

    private RecordsResource? _records;

    public RecordsResource Records => _records ??= new RecordsResource(this);

    private ConversationsResource? _conversations;

    public ConversationsResource Conversations => _conversations ??= new ConversationsResource(this);

    private SurveysResource? _surveys;

    public SurveysResource Surveys => _surveys ??= new SurveysResource(this);

    private AssistantResource? _assistant;

    public AssistantResource Assistant => _assistant ??= new AssistantResource(this);

    private OrdersResource? _orders;

    public OrdersResource Orders => _orders ??= new OrdersResource(this);

    private BookingsResource? _bookings;

    public BookingsResource Bookings => _bookings ??= new BookingsResource(this);

    private ClassesResource? _classes;

    public ClassesResource Classes => _classes ??= new ClassesResource(this);

    private EnrollmentsResource? _enrollments;

    public EnrollmentsResource Enrollments => _enrollments ??= new EnrollmentsResource(this);

    private MembershipsResource? _memberships;

    public MembershipsResource Memberships => _memberships ??= new MembershipsResource(this);

    private AccessResource? _access;

    public AccessResource Access => _access ??= new AccessResource(this);

    private PaymentsResource? _payments;

    public PaymentsResource Payments => _payments ??= new PaymentsResource(this);

    private WorkOrdersResource? _workOrders;

    public WorkOrdersResource WorkOrders => _workOrders ??= new WorkOrdersResource(this);

    private DiningRoomResource? _diningRoom;

    public DiningRoomResource DiningRoom => _diningRoom ??= new DiningRoomResource(this);

    private InvoicesResource? _invoices;

    public InvoicesResource Invoices => _invoices ??= new InvoicesResource(this);

    private WebhooksResource? _webhooks;

    public WebhooksResource Webhooks => _webhooks ??= new WebhooksResource(this);

    private EventsResource? _events;

    public EventsResource Events => _events ??= new EventsResource(this);
}

/// <summary>The account endpoints: <c>wonkka.Account</c>.</summary>
public sealed class AccountResource
{
    private readonly WonkkaClient _client;

    internal AccountResource(WonkkaClient client) => _client = client;

    /// <summary>Retrieve the account</summary>
    public Task<Account> RetrieveAsync(CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Account>(
            HttpMethod.Get,
            "/account",
            null,
            null,
            cancellationToken);
}

/// <summary>The locations endpoints: <c>wonkka.Locations</c>.</summary>
public sealed class LocationsResource
{
    private readonly WonkkaClient _client;

    internal LocationsResource(WonkkaClient client) => _client = client;

    /// <summary>List locations</summary>
    public Task<LocationList> ListAsync(LocationsListParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<LocationList>(
            HttpMethod.Get,
            "/locations",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
            },
            null,
            cancellationToken);
}

/// <summary>The products endpoints: <c>wonkka.Products</c>.</summary>
public sealed class ProductsResource
{
    private readonly WonkkaClient _client;

    internal ProductsResource(WonkkaClient client) => _client = client;

    /// <summary>List products</summary>
    public Task<ProductList> ListAsync(ProductsListParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<ProductList>(
            HttpMethod.Get,
            "/products",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("active", query?.Active),
                ("updated_after", query?.UpdatedAfter),
                ("category_id", query?.CategoryId),
                ("kind", query?.Kind),
                ("parent_id", query?.ParentId),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve a product</summary>
    public Task<Product> RetrieveAsync(string id, ProductsRetrieveParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Product>(
            HttpMethod.Get,
            $"/products/{WonkkaClient.PathId(id)}",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>Sync products</summary>
    public Task<ProductSync> SyncAsync(ProductSyncRequest body, ProductsSyncParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<ProductSync>(
            HttpMethod.Post,
            "/products/batch",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>Delete a product</summary>
    public Task<ProductDeleted> DeleteAsync(string id, DeleteProductBody body, ProductsDeleteParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<ProductDeleted>(
            HttpMethod.Post,
            $"/products/{WonkkaClient.PathId(id)}/delete",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>Adjust a product's stock</summary>
    public Task<Product> AdjustStockAsync(string id, ProductStockAdjustRequest body, ProductsAdjustStockParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Product>(
            HttpMethod.Post,
            $"/products/{WonkkaClient.PathId(id)}/stock",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>List a product's stock adjustments</summary>
    public Task<StockAdjustmentList> ListStockAdjustmentsAsync(string id, ProductsListStockAdjustmentsParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<StockAdjustmentList>(
            HttpMethod.Get,
            $"/products/{WonkkaClient.PathId(id)}/stock-adjustments",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>Mark products as sold out or available</summary>
    public Task<ProductAvailabilityList> SetAvailabilityAsync(ProductAvailabilityRequest body, ProductsSetAvailabilityParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<ProductAvailabilityList>(
            HttpMethod.Post,
            "/products/availability",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>Mark option answers sold out or back</summary>
    public Task<OptionAnswerAvailabilityList> SetOptionAnswersAvailabilityAsync(OptionAnswerAvailabilityRequest body, ProductsSetOptionAnswersAvailabilityParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<OptionAnswerAvailabilityList>(
            HttpMethod.Post,
            "/product-options/availability",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>Sync a product's options</summary>
    public Task<Product> SyncOptionsAsync(string id, ProductOptionsSyncRequest body, ProductsSyncOptionsParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Product>(
            HttpMethod.Put,
            $"/products/{WonkkaClient.PathId(id)}/options",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>List categories</summary>
    public Task<CategoryList> ListCategoriesAsync(ProductsListCategoriesParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<CategoryList>(
            HttpMethod.Get,
            "/categories",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);
}

/// <summary>The discounts endpoints: <c>wonkka.Discounts</c>.</summary>
public sealed class DiscountsResource
{
    private readonly WonkkaClient _client;

    internal DiscountsResource(WonkkaClient client) => _client = client;

    /// <summary>List promotions</summary>
    public Task<PromotionList> ListPromotionsAsync(DiscountsListPromotionsParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<PromotionList>(
            HttpMethod.Get,
            "/promotions",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>List discount codes</summary>
    public Task<DiscountCodeList> ListCodesAsync(DiscountsListCodesParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<DiscountCodeList>(
            HttpMethod.Get,
            "/discount-codes",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>Create a discount code</summary>
    public Task<DiscountCode> CreateCodeAsync(DiscountCodeCreate body, DiscountsCreateCodeParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<DiscountCode>(
            HttpMethod.Post,
            "/discount-codes",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>Check a discount code</summary>
    public Task<DiscountCodeValidation> ValidateCodeAsync(DiscountCodeValidate body, DiscountsValidateCodeParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<DiscountCodeValidation>(
            HttpMethod.Post,
            "/discount-codes/validate",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>List loyalty cards</summary>
    public Task<LoyaltyProgramList> ListLoyaltyProgramsAsync(DiscountsListLoyaltyProgramsParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<LoyaltyProgramList>(
            HttpMethod.Get,
            "/loyalty-programs",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve a customer's loyalty cards</summary>
    public Task<CustomerLoyalty> RetrieveCustomerLoyaltyAsync(string id, DiscountsRetrieveCustomerLoyaltyParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<CustomerLoyalty>(
            HttpMethod.Get,
            $"/customers/{WonkkaClient.PathId(id)}/loyalty",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>List gift cards</summary>
    public Task<GiftCardList> ListGiftCardsAsync(DiscountsListGiftCardsParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<GiftCardList>(
            HttpMethod.Get,
            "/gift-cards",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("customer_id", query?.CustomerId),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve a gift card</summary>
    public Task<GiftCard> RetrieveGiftCardAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<GiftCard>(
            HttpMethod.Get,
            $"/gift-cards/{WonkkaClient.PathId(id)}",
            null,
            null,
            cancellationToken);

    /// <summary>Sell a gift card</summary>
    public Task<GiftCard> CreateGiftCardAsync(GiftCardCreate body, DiscountsCreateGiftCardParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<GiftCard>(
            HttpMethod.Post,
            "/gift-cards",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>Cancel a gift card</summary>
    public Task<GiftCard> CancelGiftCardAsync(string id, CancelGiftCardBody body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<GiftCard>(
            HttpMethod.Post,
            $"/gift-cards/{WonkkaClient.PathId(id)}/cancel",
            null,
            body,
            cancellationToken);
}

/// <summary>The customers endpoints: <c>wonkka.Customers</c>.</summary>
public sealed class CustomersResource
{
    private readonly WonkkaClient _client;

    internal CustomersResource(WonkkaClient client) => _client = client;

    /// <summary>List customers</summary>
    public Task<CustomerList> ListAsync(CustomersListParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<CustomerList>(
            HttpMethod.Get,
            "/customers",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("phone", query?.Phone),
                ("email", query?.Email),
                ("document_number", query?.DocumentNumber),
                ("external_id", query?.ExternalId),
                ("updated_after", query?.UpdatedAfter),
                ("query", query?.Query),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve a customer</summary>
    public Task<Customer> RetrieveAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Customer>(
            HttpMethod.Get,
            $"/customers/{WonkkaClient.PathId(id)}",
            null,
            null,
            cancellationToken);

    /// <summary>Create or update a customer</summary>
    public Task<Customer> SyncAsync(string id, CustomerWrite body, CustomersSyncParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Customer>(
            HttpMethod.Put,
            $"/customers/{WonkkaClient.PathId(id)}",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>Retrieve a customer's insights</summary>
    public Task<CustomerInsights> RetrieveInsightsAsync(string id, CustomersRetrieveInsightsParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<CustomerInsights>(
            HttpMethod.Get,
            $"/customers/{WonkkaClient.PathId(id)}/insights",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve a customer's notes</summary>
    public Task<CustomerNotes> RetrieveNotesAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<CustomerNotes>(
            HttpMethod.Get,
            $"/customers/{WonkkaClient.PathId(id)}/notes",
            null,
            null,
            cancellationToken);

    /// <summary>Replace a customer's notes</summary>
    public Task<CustomerNotes> UpdateNotesAsync(string id, CustomerNotesWrite body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<CustomerNotes>(
            HttpMethod.Put,
            $"/customers/{WonkkaClient.PathId(id)}/notes",
            null,
            body,
            cancellationToken);
}

/// <summary>The records endpoints: <c>wonkka.Records</c>.</summary>
public sealed class RecordsResource
{
    private readonly WonkkaClient _client;

    internal RecordsResource(WonkkaClient client) => _client = client;

    /// <summary>List record types</summary>
    public Task<RecordTypeList> ListTypesAsync(RecordsListTypesParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<RecordTypeList>(
            HttpMethod.Get,
            "/record-types",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve how a customer stands with their records</summary>
    public Task<CustomerRecordStanding> RetrieveCustomerStandingAsync(string id, RecordsRetrieveCustomerStandingParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<CustomerRecordStanding>(
            HttpMethod.Get,
            $"/customers/{WonkkaClient.PathId(id)}/record-standing",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
                ("attendee_name", query?.AttendeeName),
            },
            null,
            cancellationToken);

    /// <summary>List a customer's records</summary>
    public Task<CustomerRecordList> ListCustomerAsync(string id, RecordsListCustomerParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<CustomerRecordList>(
            HttpMethod.Get,
            $"/customers/{WonkkaClient.PathId(id)}/records",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("record_type_id", query?.RecordTypeId),
            },
            null,
            cancellationToken);

    /// <summary>Ask a customer for a record</summary>
    public Task<RecordRequest> CreateRequestAsync(RecordRequestCreate body, RecordsCreateRequestParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<RecordRequest>(
            HttpMethod.Post,
            "/record-requests",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>Cancel a record request</summary>
    public Task<RecordRequest> CancelRequestAsync(string id, CancelRecordRequestBody body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<RecordRequest>(
            HttpMethod.Post,
            $"/record-requests/{WonkkaClient.PathId(id)}/cancel",
            null,
            body,
            cancellationToken);
}

/// <summary>The conversations endpoints: <c>wonkka.Conversations</c>.</summary>
public sealed class ConversationsResource
{
    private readonly WonkkaClient _client;

    internal ConversationsResource(WonkkaClient client) => _client = client;

    /// <summary>List conversations</summary>
    public Task<ConversationList> ListAsync(ConversationsListParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<ConversationList>(
            HttpMethod.Get,
            "/conversations",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("state", query?.State),
                ("needs_attention", query?.NeedsAttention),
                ("unread", query?.Unread),
                ("customer_id", query?.CustomerId),
                ("phone", query?.Phone),
                ("label_id", query?.LabelId),
                ("query", query?.Query),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve a conversation</summary>
    public Task<Conversation> RetrieveAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Conversation>(
            HttpMethod.Get,
            $"/conversations/{WonkkaClient.PathId(id)}",
            null,
            null,
            cancellationToken);

    /// <summary>List a conversation's messages</summary>
    public Task<MessageList> ListMessagesAsync(string id, ConversationsListMessagesParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<MessageList>(
            HttpMethod.Get,
            $"/conversations/{WonkkaClient.PathId(id)}/messages",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
            },
            null,
            cancellationToken);

    /// <summary>Send a message</summary>
    public Task<Message> SendMessageAsync(string id, MessageSend body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Message>(
            HttpMethod.Post,
            $"/conversations/{WonkkaClient.PathId(id)}/messages",
            null,
            body,
            cancellationToken);

    /// <summary>Take a conversation</summary>
    public Task<Conversation> HoldAsync(string id, HoldConversationBody body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Conversation>(
            HttpMethod.Post,
            $"/conversations/{WonkkaClient.PathId(id)}/hold",
            null,
            body,
            cancellationToken);

    /// <summary>Give a conversation back</summary>
    public Task<Conversation> ReleaseAsync(string id, ReleaseConversationBody body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Conversation>(
            HttpMethod.Post,
            $"/conversations/{WonkkaClient.PathId(id)}/release",
            null,
            body,
            cancellationToken);

    /// <summary>Resolve a conversation</summary>
    public Task<Conversation> ResolveAsync(string id, ResolveConversationBody body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Conversation>(
            HttpMethod.Post,
            $"/conversations/{WonkkaClient.PathId(id)}/resolve",
            null,
            body,
            cancellationToken);
}

/// <summary>The surveys endpoints: <c>wonkka.Surveys</c>.</summary>
public sealed class SurveysResource
{
    private readonly WonkkaClient _client;

    internal SurveysResource(WonkkaClient client) => _client = client;

    /// <summary>List survey responses</summary>
    public Task<SurveyResponseList> ListResponsesAsync(SurveysListResponsesParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<SurveyResponseList>(
            HttpMethod.Get,
            "/survey-responses",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("kind", query?.Kind),
                ("rating", query?.Rating),
                ("customer_id", query?.CustomerId),
                ("responded_after", query?.RespondedAfter),
            },
            null,
            cancellationToken);
}

/// <summary>The assistant endpoints: <c>wonkka.Assistant</c>.</summary>
public sealed class AssistantResource
{
    private readonly WonkkaClient _client;

    internal AssistantResource(WonkkaClient client) => _client = client;

    /// <summary>Retrieve the assistant's knowledge</summary>
    public Task<AssistantKnowledge> RetrieveKnowledgeAsync(AssistantRetrieveKnowledgeParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<AssistantKnowledge>(
            HttpMethod.Get,
            "/assistant/knowledge",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>Update the assistant's knowledge</summary>
    public Task<AssistantKnowledge> UpdateKnowledgeAsync(AssistantKnowledgeWrite body, AssistantUpdateKnowledgeParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<AssistantKnowledge>(
            HttpMethod.Put,
            "/assistant/knowledge",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);
}

/// <summary>The orders endpoints: <c>wonkka.Orders</c>.</summary>
public sealed class OrdersResource
{
    private readonly WonkkaClient _client;

    internal OrdersResource(WonkkaClient client) => _client = client;

    /// <summary>List orders</summary>
    public Task<OrderList> ListAsync(OrdersListParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<OrderList>(
            HttpMethod.Get,
            "/orders",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("status", query?.Status),
                ("created_after", query?.CreatedAfter),
                ("created_before", query?.CreatedBefore),
                ("updated_after", query?.UpdatedAfter),
                ("customer_id", query?.CustomerId),
                ("external_id", query?.ExternalId),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve an order</summary>
    public Task<Order> RetrieveAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Order>(
            HttpMethod.Get,
            $"/orders/{WonkkaClient.PathId(id)}",
            null,
            null,
            cancellationToken);

    /// <summary>Create an order</summary>
    public Task<Order> CreateAsync(OrderCreate body, OrdersCreateParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Order>(
            HttpMethod.Post,
            "/orders",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>Retrieve delivery options</summary>
    public Task<DeliveryOptions> RetrieveDeliveryOptionsAsync(OrdersRetrieveDeliveryOptionsParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<DeliveryOptions>(
            HttpMethod.Get,
            "/delivery-options",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
                ("date", query?.Date),
                ("zone_id", query?.ZoneId),
            },
            null,
            cancellationToken);

    /// <summary>Move an order forward</summary>
    public Task<Order> ProgressAsync(string id, OrderProgress body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Order>(
            HttpMethod.Post,
            $"/orders/{WonkkaClient.PathId(id)}/progress",
            null,
            body,
            cancellationToken);

    /// <summary>Cancel an order</summary>
    public Task<Order> CancelAsync(string id, OrderCancel body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Order>(
            HttpMethod.Post,
            $"/orders/{WonkkaClient.PathId(id)}/cancel",
            null,
            body,
            cancellationToken);

    /// <summary>Change an order</summary>
    public Task<OrderChange> UpdateAsync(string id, OrderUpdate body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<OrderChange>(
            HttpMethod.Put,
            $"/orders/{WonkkaClient.PathId(id)}",
            null,
            body,
            cancellationToken);

    /// <summary>Record a payment collected elsewhere</summary>
    public Task<Order> RecordPaymentAsync(string id, OrderPayment body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Order>(
            HttpMethod.Post,
            $"/orders/{WonkkaClient.PathId(id)}/payments",
            null,
            body,
            cancellationToken);

    /// <summary>Quote an order</summary>
    public Task<OrderQuote> QuoteAsync(OrderCreate body, OrdersQuoteParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<OrderQuote>(
            HttpMethod.Post,
            "/orders/quote",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>Retrieve order settings</summary>
    public Task<OrderSettings> RetrieveSettingsAsync(OrdersRetrieveSettingsParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<OrderSettings>(
            HttpMethod.Get,
            "/order-settings",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>Reschedule an order</summary>
    public Task<Order> RescheduleAsync(string id, OrderReschedule body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Order>(
            HttpMethod.Post,
            $"/orders/{WonkkaClient.PathId(id)}/reschedule",
            null,
            body,
            cancellationToken);

    /// <summary>Announce a delay</summary>
    public Task<Order> DelayAsync(string id, OrderDelay body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Order>(
            HttpMethod.Post,
            $"/orders/{WonkkaClient.PathId(id)}/delay",
            null,
            body,
            cancellationToken);

    /// <summary>List quotes</summary>
    public Task<QuoteList> ListQuotesAsync(OrdersListQuotesParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<QuoteList>(
            HttpMethod.Get,
            "/quotes",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("customer_id", query?.CustomerId),
                ("created_after", query?.CreatedAfter),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve a quote</summary>
    public Task<Quote> RetrieveQuoteAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Quote>(
            HttpMethod.Get,
            $"/quotes/{WonkkaClient.PathId(id)}",
            null,
            null,
            cancellationToken);
}

/// <summary>The bookings endpoints: <c>wonkka.Bookings</c>.</summary>
public sealed class BookingsResource
{
    private readonly WonkkaClient _client;

    internal BookingsResource(WonkkaClient client) => _client = client;

    /// <summary>List bookings</summary>
    public Task<BookingList> ListAsync(BookingsListParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<BookingList>(
            HttpMethod.Get,
            "/bookings",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("status", query?.Status),
                ("starts_after", query?.StartsAfter),
                ("starts_before", query?.StartsBefore),
                ("updated_after", query?.UpdatedAfter),
                ("customer_id", query?.CustomerId),
                ("professional_id", query?.ProfessionalId),
                ("service_id", query?.ServiceId),
                ("sort", query?.Sort),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve a booking</summary>
    public Task<Booking> RetrieveAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Booking>(
            HttpMethod.Get,
            $"/bookings/{WonkkaClient.PathId(id)}",
            null,
            null,
            cancellationToken);

    /// <summary>Create a booking</summary>
    public Task<Booking> CreateAsync(BookingCreate body, BookingsCreateParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Booking>(
            HttpMethod.Post,
            "/bookings",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>Cancel a booking</summary>
    public Task<Booking> CancelAsync(string id, BookingCancel body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Booking>(
            HttpMethod.Post,
            $"/bookings/{WonkkaClient.PathId(id)}/cancel",
            null,
            body,
            cancellationToken);

    /// <summary>Create several bookings</summary>
    public Task<BookingGroup> CreateGroupAsync(BookingGroupCreate body, BookingsCreateGroupParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<BookingGroup>(
            HttpMethod.Post,
            "/booking-groups",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>Preview repeating a booking</summary>
    public Task<BookingRepeatPreview> PreviewRepeatAsync(string id, BookingRepeatPreviewCreate body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<BookingRepeatPreview>(
            HttpMethod.Post,
            $"/bookings/{WonkkaClient.PathId(id)}/repeat/preview",
            null,
            body,
            cancellationToken);

    /// <summary>Repeat a booking</summary>
    public Task<BookingRepeat> RepeatAsync(string id, BookingRepeatCreate body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<BookingRepeat>(
            HttpMethod.Post,
            $"/bookings/{WonkkaClient.PathId(id)}/repeat",
            null,
            body,
            cancellationToken);

    /// <summary>Reschedule a booking</summary>
    public Task<Booking> RescheduleAsync(string id, BookingReschedule body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Booking>(
            HttpMethod.Post,
            $"/bookings/{WonkkaClient.PathId(id)}/reschedule",
            null,
            body,
            cancellationToken);

    /// <summary>Retrieve how long a rental can be kept</summary>
    public Task<RentalExtension> RetrieveRentalExtensionAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<RentalExtension>(
            HttpMethod.Get,
            $"/bookings/{WonkkaClient.PathId(id)}/extension",
            null,
            null,
            cancellationToken);

    /// <summary>Extend a rental</summary>
    public Task<Booking> ExtendRentalAsync(string id, RentalExtend body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Booking>(
            HttpMethod.Post,
            $"/bookings/{WonkkaClient.PathId(id)}/extend",
            null,
            body,
            cancellationToken);

    /// <summary>Mark a booking's attendance</summary>
    public Task<Booking> MarkAttendanceAsync(string id, BookingAttendance body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Booking>(
            HttpMethod.Post,
            $"/bookings/{WonkkaClient.PathId(id)}/attendance",
            null,
            body,
            cancellationToken);

    /// <summary>Retrieve the booking rules</summary>
    public Task<BookingSettings> RetrieveSettingsAsync(BookingsRetrieveSettingsParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<BookingSettings>(
            HttpMethod.Get,
            "/booking-settings",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>List blocks</summary>
    public Task<BlockList> ListBlocksAsync(BookingsListBlocksParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<BlockList>(
            HttpMethod.Get,
            "/blocks",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("ends_after", query?.EndsAfter),
                ("starts_before", query?.StartsBefore),
                ("professional_id", query?.ProfessionalId),
                ("resource_id", query?.ResourceId),
            },
            null,
            cancellationToken);

    /// <summary>Create a block</summary>
    public Task<Block> CreateBlockAsync(BlockCreate body, BookingsCreateBlockParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Block>(
            HttpMethod.Post,
            "/blocks",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>Delete a block</summary>
    public Task<BlockDeleted> DeleteBlockAsync(string id, DeleteBlockBody body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<BlockDeleted>(
            HttpMethod.Post,
            $"/blocks/{WonkkaClient.PathId(id)}/delete",
            null,
            body,
            cancellationToken);

    /// <summary>List hours changes</summary>
    public Task<HoursChangeList> ListHoursChangesAsync(BookingsListHoursChangesParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<HoursChangeList>(
            HttpMethod.Get,
            "/hours-changes",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("professional_id", query?.ProfessionalId),
            },
            null,
            cancellationToken);

    /// <summary>Create an hours change</summary>
    public Task<HoursChange> CreateHoursChangeAsync(HoursChangeCreate body, BookingsCreateHoursChangeParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<HoursChange>(
            HttpMethod.Post,
            "/hours-changes",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>Delete an hours change</summary>
    public Task<HoursChangeDeleted> DeleteHoursChangeAsync(string id, DeleteHoursChangeBody body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<HoursChangeDeleted>(
            HttpMethod.Post,
            $"/hours-changes/{WonkkaClient.PathId(id)}/delete",
            null,
            body,
            cancellationToken);

    /// <summary>List services</summary>
    public Task<ServiceList> ListServicesAsync(BookingsListServicesParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<ServiceList>(
            HttpMethod.Get,
            "/services",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve a service</summary>
    public Task<Service> RetrieveServiceAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Service>(
            HttpMethod.Get,
            $"/services/{WonkkaClient.PathId(id)}",
            null,
            null,
            cancellationToken);

    /// <summary>Sync services</summary>
    public Task<ServiceSync> SyncServicesAsync(ServiceSyncRequest body, BookingsSyncServicesParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<ServiceSync>(
            HttpMethod.Post,
            "/services/batch",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>Retrieve a service's free times</summary>
    public Task<Availability> RetrieveServiceAvailabilityAsync(string id, BookingsRetrieveServiceAvailabilityParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Availability>(
            HttpMethod.Get,
            $"/services/{WonkkaClient.PathId(id)}/availability",
            new (string, object?)[]
            {
                ("date", query?.Date),
                ("date_from", query?.DateFrom),
                ("date_to", query?.DateTo),
                ("professional_id", query?.ProfessionalId),
                ("stay_units", query?.StayUnits),
                ("stay_unit", query?.StayUnit),
            },
            null,
            cancellationToken);

    /// <summary>List professionals</summary>
    public Task<ProfessionalList> ListProfessionalsAsync(BookingsListProfessionalsParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<ProfessionalList>(
            HttpMethod.Get,
            "/professionals",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve a professional</summary>
    public Task<Professional> RetrieveProfessionalAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Professional>(
            HttpMethod.Get,
            $"/professionals/{WonkkaClient.PathId(id)}",
            null,
            null,
            cancellationToken);

    /// <summary>Record a booking's payment collected elsewhere</summary>
    public Task<Booking> RecordPaymentAsync(string id, BookingPayment body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Booking>(
            HttpMethod.Post,
            $"/bookings/{WonkkaClient.PathId(id)}/payments",
            null,
            body,
            cancellationToken);
}

/// <summary>The classes endpoints: <c>wonkka.Classes</c>.</summary>
public sealed class ClassesResource
{
    private readonly WonkkaClient _client;

    internal ClassesResource(WonkkaClient client) => _client = client;

    /// <summary>List classes</summary>
    public Task<ClassList> ListAsync(ClassesListParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<ClassList>(
            HttpMethod.Get,
            "/classes",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("status", query?.Status),
                ("starts_after", query?.StartsAfter),
                ("starts_before", query?.StartsBefore),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve a class</summary>
    public Task<ClassSession> RetrieveAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<ClassSession>(
            HttpMethod.Get,
            $"/classes/{WonkkaClient.PathId(id)}",
            null,
            null,
            cancellationToken);

    /// <summary>Cancel a class</summary>
    public Task<ClassSession> CancelAsync(string id, ClassCancel body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<ClassSession>(
            HttpMethod.Post,
            $"/classes/{WonkkaClient.PathId(id)}/cancel",
            null,
            body,
            cancellationToken);

    /// <summary>List class services</summary>
    public Task<ClassServiceList> ListServicesAsync(ClassesListServicesParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<ClassServiceList>(
            HttpMethod.Get,
            "/class-services",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>List class schedules</summary>
    public Task<ClassScheduleList> ListSchedulesAsync(ClassesListSchedulesParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<ClassScheduleList>(
            HttpMethod.Get,
            "/class-schedules",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("service_id", query?.ServiceId),
            },
            null,
            cancellationToken);
}

/// <summary>The enrollments endpoints: <c>wonkka.Enrollments</c>.</summary>
public sealed class EnrollmentsResource
{
    private readonly WonkkaClient _client;

    internal EnrollmentsResource(WonkkaClient client) => _client = client;

    /// <summary>List enrollments</summary>
    public Task<EnrollmentList> ListAsync(EnrollmentsListParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<EnrollmentList>(
            HttpMethod.Get,
            "/enrollments",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("class_session_id", query?.ClassSessionId),
                ("status", query?.Status),
                ("customer_id", query?.CustomerId),
                ("starts_after", query?.StartsAfter),
                ("starts_before", query?.StartsBefore),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve an enrollment</summary>
    public Task<Enrollment> RetrieveAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Enrollment>(
            HttpMethod.Get,
            $"/enrollments/{WonkkaClient.PathId(id)}",
            null,
            null,
            cancellationToken);

    /// <summary>Create an enrollment</summary>
    public Task<Enrollment> CreateAsync(EnrollmentCreate body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Enrollment>(
            HttpMethod.Post,
            "/enrollments",
            null,
            body,
            cancellationToken);

    /// <summary>Cancel an enrollment</summary>
    public Task<Enrollment> CancelAsync(string id, EnrollmentCancel body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Enrollment>(
            HttpMethod.Post,
            $"/enrollments/{WonkkaClient.PathId(id)}/cancel",
            null,
            body,
            cancellationToken);

    /// <summary>Mark attendance</summary>
    public Task<Enrollment> MarkAttendanceAsync(string id, EnrollmentAttendance body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Enrollment>(
            HttpMethod.Post,
            $"/enrollments/{WonkkaClient.PathId(id)}/attendance",
            null,
            body,
            cancellationToken);

    /// <summary>Move an enrollment</summary>
    public Task<Enrollment> MoveAsync(string id, EnrollmentMove body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Enrollment>(
            HttpMethod.Post,
            $"/enrollments/{WonkkaClient.PathId(id)}/move",
            null,
            body,
            cancellationToken);

    /// <summary>Record an enrollment's payment collected elsewhere</summary>
    public Task<Enrollment> RecordPaymentAsync(string id, EnrollmentPayment body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Enrollment>(
            HttpMethod.Post,
            $"/enrollments/{WonkkaClient.PathId(id)}/payments",
            null,
            body,
            cancellationToken);
}

/// <summary>The memberships endpoints: <c>wonkka.Memberships</c>.</summary>
public sealed class MembershipsResource
{
    private readonly WonkkaClient _client;

    internal MembershipsResource(WonkkaClient client) => _client = client;

    /// <summary>List membership plans</summary>
    public Task<MembershipPlanList> ListPlansAsync(MembershipsListPlansParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<MembershipPlanList>(
            HttpMethod.Get,
            "/membership-plans",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>List memberships</summary>
    public Task<MembershipList> ListAsync(MembershipsListParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<MembershipList>(
            HttpMethod.Get,
            "/memberships",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("status", query?.Status),
                ("customer_id", query?.CustomerId),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve a membership</summary>
    public Task<Membership> RetrieveAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Membership>(
            HttpMethod.Get,
            $"/memberships/{WonkkaClient.PathId(id)}",
            null,
            null,
            cancellationToken);

    /// <summary>Create a membership</summary>
    public Task<Membership> CreateAsync(MembershipCreate body, MembershipsCreateParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Membership>(
            HttpMethod.Post,
            "/memberships",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>Cancel a membership</summary>
    public Task<Membership> CancelAsync(string id, MembershipCancel body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Membership>(
            HttpMethod.Post,
            $"/memberships/{WonkkaClient.PathId(id)}/cancel",
            null,
            body,
            cancellationToken);

    /// <summary>Pause a membership</summary>
    public Task<Membership> PauseAsync(string id, MembershipPause body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Membership>(
            HttpMethod.Post,
            $"/memberships/{WonkkaClient.PathId(id)}/pause",
            null,
            body,
            cancellationToken);

    /// <summary>Resume a membership</summary>
    public Task<Membership> ResumeAsync(string id, ResumeMembershipBody body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Membership>(
            HttpMethod.Post,
            $"/memberships/{WonkkaClient.PathId(id)}/resume",
            null,
            body,
            cancellationToken);

    /// <summary>Renew a membership</summary>
    public Task<Membership> RenewAsync(string id, MembershipRenew body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Membership>(
            HttpMethod.Post,
            $"/memberships/{WonkkaClient.PathId(id)}/renew",
            null,
            body,
            cancellationToken);

    /// <summary>Set a member's schedule</summary>
    public Task<Membership> SetScheduleAsync(string id, MembershipSchedule body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Membership>(
            HttpMethod.Put,
            $"/memberships/{WonkkaClient.PathId(id)}/schedule",
            null,
            body,
            cancellationToken);

    /// <summary>Set the uses of a benefit</summary>
    public Task<Membership> AdjustBenefitAsync(string id, MembershipBenefitAdjust body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Membership>(
            HttpMethod.Post,
            $"/memberships/{WonkkaClient.PathId(id)}/benefit-usage",
            null,
            body,
            cancellationToken);

    /// <summary>List membership coupons</summary>
    public Task<MembershipCouponList> ListCouponsAsync(MembershipsListCouponsParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<MembershipCouponList>(
            HttpMethod.Get,
            "/membership-coupons",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve a member's coupon</summary>
    public Task<MembershipCouponState> RetrieveCouponAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<MembershipCouponState>(
            HttpMethod.Get,
            $"/memberships/{WonkkaClient.PathId(id)}/coupon",
            null,
            null,
            cancellationToken);

    /// <summary>Preview a member's coupon</summary>
    public Task<MembershipCouponPreview> PreviewCouponAsync(string id, MembershipCouponPreviewRequest body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<MembershipCouponPreview>(
            HttpMethod.Post,
            $"/memberships/{WonkkaClient.PathId(id)}/coupon/preview",
            null,
            body,
            cancellationToken);

    /// <summary>Set a member's coupon</summary>
    public Task<MembershipCouponState> SetCouponAsync(string id, MembershipCouponSet body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<MembershipCouponState>(
            HttpMethod.Put,
            $"/memberships/{WonkkaClient.PathId(id)}/coupon",
            null,
            body,
            cancellationToken);
}

/// <summary>The access endpoints: <c>wonkka.Access</c>.</summary>
public sealed class AccessResource
{
    private readonly WonkkaClient _client;

    internal AccessResource(WonkkaClient client) => _client = client;

    /// <summary>Check access</summary>
    public Task<AccessCheck> CheckAsync(AccessCheckCreate body, AccessCheckParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<AccessCheck>(
            HttpMethod.Post,
            "/access-checks",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>Create a check-in</summary>
    public Task<CheckIn> CreateCheckInAsync(CheckInCreate body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<CheckIn>(
            HttpMethod.Post,
            "/check-ins",
            null,
            body,
            cancellationToken);

    /// <summary>List check-ins</summary>
    public Task<CheckInList> ListCheckInsAsync(AccessListCheckInsParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<CheckInList>(
            HttpMethod.Get,
            "/check-ins",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("customer_id", query?.CustomerId),
                ("checked_in_after", query?.CheckedInAfter),
                ("checked_in_before", query?.CheckedInBefore),
            },
            null,
            cancellationToken);
}

/// <summary>The payments endpoints: <c>wonkka.Payments</c>.</summary>
public sealed class PaymentsResource
{
    private readonly WonkkaClient _client;

    internal PaymentsResource(WonkkaClient client) => _client = client;

    /// <summary>List payments</summary>
    public Task<PaymentList> ListAsync(PaymentsListParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<PaymentList>(
            HttpMethod.Get,
            "/payments",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("status", query?.Status),
                ("method", query?.Method),
                ("paid_after", query?.PaidAfter),
                ("paid_before", query?.PaidBefore),
                ("order_id", query?.OrderId),
                ("booking_id", query?.BookingId),
                ("enrollment_id", query?.EnrollmentId),
                ("membership_id", query?.MembershipId),
                ("work_order_id", query?.WorkOrderId),
                ("table_reservation_id", query?.TableReservationId),
                ("customer_id", query?.CustomerId),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve a payment</summary>
    public Task<Payment> RetrieveAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Payment>(
            HttpMethod.Get,
            $"/payments/{WonkkaClient.PathId(id)}",
            null,
            null,
            cancellationToken);

    /// <summary>Ask a customer to pay</summary>
    public Task<Payment> CreateRequestAsync(PaymentRequest body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Payment>(
            HttpMethod.Post,
            "/payment-requests",
            null,
            body,
            cancellationToken);

    /// <summary>Annul a recorded payment</summary>
    public Task<Payment> VoidAsync(string id, PaymentVoid body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Payment>(
            HttpMethod.Post,
            $"/payments/{WonkkaClient.PathId(id)}/void",
            null,
            body,
            cancellationToken);

    /// <summary>Confirm a transfer</summary>
    public Task<Payment> ConfirmAsync(string id, PaymentConfirm body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Payment>(
            HttpMethod.Post,
            $"/payments/{WonkkaClient.PathId(id)}/confirm",
            null,
            body,
            cancellationToken);

    /// <summary>Reject a reported transfer</summary>
    public Task<Payment> RejectAsync(string id, PaymentReject body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Payment>(
            HttpMethod.Post,
            $"/payments/{WonkkaClient.PathId(id)}/reject",
            null,
            body,
            cancellationToken);

    /// <summary>Close a payment link</summary>
    public Task<Payment> CancelRequestAsync(string id, CancelPaymentRequestBody body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Payment>(
            HttpMethod.Post,
            $"/payment-requests/{WonkkaClient.PathId(id)}/cancel",
            null,
            body,
            cancellationToken);

    /// <summary>Charge while the buyer waits</summary>
    public Task<LiveCharge> StartLiveChargeAsync(LiveChargeCreate body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<LiveCharge>(
            HttpMethod.Post,
            "/live-charges",
            null,
            body,
            cancellationToken);

    /// <summary>Retrieve a live charge</summary>
    public Task<LiveCharge> RetrieveLiveChargeAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<LiveCharge>(
            HttpMethod.Get,
            $"/live-charges/{WonkkaClient.PathId(id)}",
            null,
            null,
            cancellationToken);

    /// <summary>Call off a live charge</summary>
    public Task<LiveCharge> CancelLiveChargeAsync(string id, CancelLiveChargeBody body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<LiveCharge>(
            HttpMethod.Post,
            $"/live-charges/{WonkkaClient.PathId(id)}/cancel",
            null,
            body,
            cancellationToken);

    /// <summary>Refund a payment</summary>
    public Task<Refund> RefundAsync(string id, RefundCreate body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Refund>(
            HttpMethod.Post,
            $"/payments/{WonkkaClient.PathId(id)}/refunds",
            null,
            body,
            cancellationToken);

    /// <summary>List till shifts</summary>
    public Task<CashShiftList> ListCashShiftsAsync(PaymentsListCashShiftsParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<CashShiftList>(
            HttpMethod.Get,
            "/cash-shifts",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve a till shift</summary>
    public Task<CashShiftDetail> RetrieveCashShiftAsync(string id, PaymentsRetrieveCashShiftParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<CashShiftDetail>(
            HttpMethod.Get,
            $"/cash-shifts/{WonkkaClient.PathId(id)}",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>List refunds</summary>
    public Task<RefundList> ListRefundsAsync(PaymentsListRefundsParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<RefundList>(
            HttpMethod.Get,
            "/refunds",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("payment_id", query?.PaymentId),
                ("status", query?.Status),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve a refund</summary>
    public Task<Refund> RetrieveRefundAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Refund>(
            HttpMethod.Get,
            $"/refunds/{WonkkaClient.PathId(id)}",
            null,
            null,
            cancellationToken);

    /// <summary>List disputes</summary>
    public Task<DisputeList> ListDisputesAsync(PaymentsListDisputesParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<DisputeList>(
            HttpMethod.Get,
            "/disputes",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("payment_id", query?.PaymentId),
                ("status", query?.Status),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve a dispute</summary>
    public Task<Dispute> RetrieveDisputeAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Dispute>(
            HttpMethod.Get,
            $"/disputes/{WonkkaClient.PathId(id)}",
            null,
            null,
            cancellationToken);
}

/// <summary>The workOrders endpoints: <c>wonkka.WorkOrders</c>.</summary>
public sealed class WorkOrdersResource
{
    private readonly WonkkaClient _client;

    internal WorkOrdersResource(WonkkaClient client) => _client = client;

    /// <summary>List work order stages</summary>
    public Task<WorkOrderStageList> ListStagesAsync(WorkOrdersListStagesParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<WorkOrderStageList>(
            HttpMethod.Get,
            "/work-order-stages",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>List asset kinds</summary>
    public Task<AssetKindList> ListAssetKindsAsync(WorkOrdersListAssetKindsParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<AssetKindList>(
            HttpMethod.Get,
            "/asset-kinds",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>List assets</summary>
    public Task<AssetList> ListAssetsAsync(WorkOrdersListAssetsParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<AssetList>(
            HttpMethod.Get,
            "/assets",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("customer_id", query?.CustomerId),
                ("kind_id", query?.KindId),
                ("updated_after", query?.UpdatedAfter),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve an asset</summary>
    public Task<Asset> RetrieveAssetAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Asset>(
            HttpMethod.Get,
            $"/assets/{WonkkaClient.PathId(id)}",
            null,
            null,
            cancellationToken);

    /// <summary>Create an asset</summary>
    public Task<Asset> CreateAssetAsync(AssetCreate body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Asset>(
            HttpMethod.Post,
            "/assets",
            null,
            body,
            cancellationToken);

    /// <summary>Update an asset</summary>
    public Task<Asset> UpdateAssetAsync(string id, AssetUpdate body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Asset>(
            HttpMethod.Put,
            $"/assets/{WonkkaClient.PathId(id)}",
            null,
            body,
            cancellationToken);

    /// <summary>List work orders</summary>
    public Task<WorkOrderList> ListAsync(WorkOrdersListParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<WorkOrderList>(
            HttpMethod.Get,
            "/work-orders",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("customer_id", query?.CustomerId),
                ("asset_id", query?.AssetId),
                ("stage_id", query?.StageId),
                ("status", query?.Status),
                ("updated_after", query?.UpdatedAfter),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve a work order</summary>
    public Task<WorkOrder> RetrieveAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<WorkOrder>(
            HttpMethod.Get,
            $"/work-orders/{WonkkaClient.PathId(id)}",
            null,
            null,
            cancellationToken);

    /// <summary>Create a work order</summary>
    public Task<WorkOrder> CreateAsync(WorkOrderCreate body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<WorkOrder>(
            HttpMethod.Post,
            "/work-orders",
            null,
            body,
            cancellationToken);

    /// <summary>Update a work order</summary>
    public Task<WorkOrder> UpdateAsync(string id, WorkOrderUpdate body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<WorkOrder>(
            HttpMethod.Put,
            $"/work-orders/{WonkkaClient.PathId(id)}",
            null,
            body,
            cancellationToken);

    /// <summary>Add an item to a work order</summary>
    public Task<WorkOrder> AddItemAsync(string id, WorkOrderItemCreate body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<WorkOrder>(
            HttpMethod.Post,
            $"/work-orders/{WonkkaClient.PathId(id)}/items",
            null,
            body,
            cancellationToken);

    /// <summary>Update a work order item</summary>
    public Task<WorkOrder> UpdateItemAsync(string id, WorkOrderItemUpdate body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<WorkOrder>(
            HttpMethod.Post,
            $"/work-orders/{WonkkaClient.PathId(id)}/items/update",
            null,
            body,
            cancellationToken);

    /// <summary>Delete a work order item</summary>
    public Task<WorkOrder> DeleteItemAsync(string id, WorkOrderItemDelete body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<WorkOrder>(
            HttpMethod.Post,
            $"/work-orders/{WonkkaClient.PathId(id)}/items/delete",
            null,
            body,
            cancellationToken);

    /// <summary>Send a work order's quote</summary>
    public Task<WorkOrder> SendQuoteAsync(string id, SendWorkOrderQuoteBody body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<WorkOrder>(
            HttpMethod.Post,
            $"/work-orders/{WonkkaClient.PathId(id)}/quote",
            null,
            body,
            cancellationToken);

    /// <summary>Record answers to a work order's items</summary>
    public Task<WorkOrder> DecideItemsAsync(string id, WorkOrderDecisions body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<WorkOrder>(
            HttpMethod.Post,
            $"/work-orders/{WonkkaClient.PathId(id)}/decisions",
            null,
            body,
            cancellationToken);

    /// <summary>Move a work order to another stage</summary>
    public Task<WorkOrder> MoveAsync(string id, WorkOrderMove body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<WorkOrder>(
            HttpMethod.Post,
            $"/work-orders/{WonkkaClient.PathId(id)}/move",
            null,
            body,
            cancellationToken);

    /// <summary>Record a work order's payment collected elsewhere</summary>
    public Task<WorkOrder> RecordPaymentAsync(string id, WorkOrderPayment body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<WorkOrder>(
            HttpMethod.Post,
            $"/work-orders/{WonkkaClient.PathId(id)}/payments",
            null,
            body,
            cancellationToken);
}

/// <summary>The diningRoom endpoints: <c>wonkka.DiningRoom</c>.</summary>
public sealed class DiningRoomResource
{
    private readonly WonkkaClient _client;

    internal DiningRoomResource(WonkkaClient client) => _client = client;

    /// <summary>List tables</summary>
    public Task<DiningTableList> ListTablesAsync(DiningRoomListTablesParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<DiningTableList>(
            HttpMethod.Get,
            "/tables",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve the dining room's settings</summary>
    public Task<DiningSettings> RetrieveDiningSettingsAsync(DiningRoomRetrieveDiningSettingsParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<DiningSettings>(
            HttpMethod.Get,
            "/dining-settings",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            null,
            cancellationToken);

    /// <summary>List table bills</summary>
    public Task<TableBillList> ListTableBillsAsync(DiningRoomListTableBillsParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<TableBillList>(
            HttpMethod.Get,
            "/table-bills",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("status", query?.Status),
                ("table_id", query?.TableId),
                ("opened_after", query?.OpenedAfter),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve a table bill</summary>
    public Task<TableBill> RetrieveTableBillAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<TableBill>(
            HttpMethod.Get,
            $"/table-bills/{WonkkaClient.PathId(id)}",
            null,
            null,
            cancellationToken);

    /// <summary>Open a table's bill</summary>
    public Task<TableBill> OpenTableBillAsync(TableBillCreate body, DiningRoomOpenTableBillParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<TableBill>(
            HttpMethod.Post,
            "/table-bills",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>Update a table bill</summary>
    public Task<TableBill> UpdateTableBillAsync(string id, TableBillUpdate body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<TableBill>(
            HttpMethod.Post,
            $"/table-bills/{WonkkaClient.PathId(id)}",
            null,
            body,
            cancellationToken);

    /// <summary>Order for a table</summary>
    public Task<Order> CreateTableBillOrderAsync(string id, TableBillOrder body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Order>(
            HttpMethod.Post,
            $"/table-bills/{WonkkaClient.PathId(id)}/orders",
            null,
            body,
            cancellationToken);

    /// <summary>Move a bill to another table</summary>
    public Task<TableBill> MoveTableBillAsync(string id, TableBillMove body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<TableBill>(
            HttpMethod.Post,
            $"/table-bills/{WonkkaClient.PathId(id)}/move",
            null,
            body,
            cancellationToken);

    /// <summary>Record a table's payment</summary>
    public Task<TableBill> RecordTableBillPaymentAsync(string id, TableBillPayment body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<TableBill>(
            HttpMethod.Post,
            $"/table-bills/{WonkkaClient.PathId(id)}/payments",
            null,
            body,
            cancellationToken);

    /// <summary>Close a table's bill</summary>
    public Task<TableBill> CloseTableBillAsync(string id, CloseTableBillBody body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<TableBill>(
            HttpMethod.Post,
            $"/table-bills/{WonkkaClient.PathId(id)}/close",
            null,
            body,
            cancellationToken);

    /// <summary>Retrieve the free times for a table</summary>
    public Task<TableAvailability> RetrieveTableAvailabilityAsync(DiningRoomRetrieveTableAvailabilityParams query, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<TableAvailability>(
            HttpMethod.Get,
            "/table-availability",
            new (string, object?)[]
            {
                ("location_id", query.LocationId),
                ("date", query.Date),
                ("guests", query.Guests),
                ("area_id", query.AreaId),
            },
            null,
            cancellationToken);

    /// <summary>List table reservations</summary>
    public Task<TableReservationList> ListTableReservationsAsync(DiningRoomListTableReservationsParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<TableReservationList>(
            HttpMethod.Get,
            "/table-reservations",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("status", query?.Status),
                ("starts_after", query?.StartsAfter),
                ("starts_before", query?.StartsBefore),
                ("customer_id", query?.CustomerId),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve a table reservation</summary>
    public Task<TableReservation> RetrieveTableReservationAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<TableReservation>(
            HttpMethod.Get,
            $"/table-reservations/{WonkkaClient.PathId(id)}",
            null,
            null,
            cancellationToken);

    /// <summary>Reserve a table</summary>
    public Task<TableReservation> CreateTableReservationAsync(TableReservationCreate body, DiningRoomCreateTableReservationParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<TableReservation>(
            HttpMethod.Post,
            "/table-reservations",
            new (string, object?)[]
            {
                ("location_id", query?.LocationId),
            },
            body,
            cancellationToken);

    /// <summary>Update a table reservation</summary>
    public Task<TableReservation> UpdateTableReservationAsync(string id, TableReservationUpdate body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<TableReservation>(
            HttpMethod.Post,
            $"/table-reservations/{WonkkaClient.PathId(id)}",
            null,
            body,
            cancellationToken);

    /// <summary>Cancel a table reservation</summary>
    public Task<TableReservation> CancelTableReservationAsync(string id, TableReservationCancel body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<TableReservation>(
            HttpMethod.Post,
            $"/table-reservations/{WonkkaClient.PathId(id)}/cancel",
            null,
            body,
            cancellationToken);

    /// <summary>Seat a table reservation</summary>
    public Task<TableReservation> SeatTableReservationAsync(string id, TableReservationSeat body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<TableReservation>(
            HttpMethod.Post,
            $"/table-reservations/{WonkkaClient.PathId(id)}/seat",
            null,
            body,
            cancellationToken);

    /// <summary>Mark a table reservation as a no-show</summary>
    public Task<TableReservation> MarkTableReservationNoShowAsync(string id, MarkTableReservationNoShowBody body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<TableReservation>(
            HttpMethod.Post,
            $"/table-reservations/{WonkkaClient.PathId(id)}/no-show",
            null,
            body,
            cancellationToken);
}

/// <summary>The invoices endpoints: <c>wonkka.Invoices</c>.</summary>
public sealed class InvoicesResource
{
    private readonly WonkkaClient _client;

    internal InvoicesResource(WonkkaClient client) => _client = client;

    /// <summary>List invoices</summary>
    public Task<InvoiceList> ListAsync(InvoicesListParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<InvoiceList>(
            HttpMethod.Get,
            "/invoices",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("location_id", query?.LocationId),
                ("kind", query?.Kind),
                ("payment_id", query?.PaymentId),
                ("customer_id", query?.CustomerId),
            },
            null,
            cancellationToken);

    /// <summary>Retrieve an invoice</summary>
    public Task<Invoice> RetrieveAsync(string id, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<Invoice>(
            HttpMethod.Get,
            $"/invoices/{WonkkaClient.PathId(id)}",
            null,
            null,
            cancellationToken);
}

/// <summary>The webhooks endpoints: <c>wonkka.Webhooks</c>.</summary>
public sealed class WebhooksResource
{
    private readonly WonkkaClient _client;

    internal WebhooksResource(WonkkaClient client) => _client = client;

    /// <summary>List webhook endpoints</summary>
    public Task<WebhookEndpointList> ListEndpointsAsync(WebhooksListEndpointsParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<WebhookEndpointList>(
            HttpMethod.Get,
            "/webhook-endpoints",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
            },
            null,
            cancellationToken);

    /// <summary>Create a webhook endpoint</summary>
    public Task<WebhookEndpointCreated> CreateEndpointAsync(WebhookEndpointCreate body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<WebhookEndpointCreated>(
            HttpMethod.Post,
            "/webhook-endpoints",
            null,
            body,
            cancellationToken);

    /// <summary>Update a webhook endpoint</summary>
    public Task<WebhookEndpoint> UpdateEndpointAsync(string id, WebhookEndpointUpdate body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<WebhookEndpoint>(
            HttpMethod.Put,
            $"/webhook-endpoints/{WonkkaClient.PathId(id)}",
            null,
            body,
            cancellationToken);

    /// <summary>Delete a webhook endpoint</summary>
    public Task<WebhookEndpointDeleted> DeleteEndpointAsync(string id, DeleteWebhookEndpointBody body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<WebhookEndpointDeleted>(
            HttpMethod.Post,
            $"/webhook-endpoints/{WonkkaClient.PathId(id)}/delete",
            null,
            body,
            cancellationToken);

    /// <summary>Send a test event</summary>
    public Task<WebhookTest> SendTestAsync(string id, SendTestWebhookBody body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<WebhookTest>(
            HttpMethod.Post,
            $"/webhook-endpoints/{WonkkaClient.PathId(id)}/test",
            null,
            body,
            cancellationToken);

    /// <summary>List an endpoint's deliveries</summary>
    public Task<WebhookDeliveryList> ListDeliveriesAsync(string id, WebhooksListDeliveriesParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<WebhookDeliveryList>(
            HttpMethod.Get,
            $"/webhook-endpoints/{WonkkaClient.PathId(id)}/deliveries",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("status", query?.Status),
            },
            null,
            cancellationToken);

    /// <summary>Send a delivery again</summary>
    public Task<WebhookDelivery> RetryDeliveryAsync(string id, RetryWebhookDeliveryBody body, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<WebhookDelivery>(
            HttpMethod.Post,
            $"/webhook-deliveries/{WonkkaClient.PathId(id)}/retry",
            null,
            body,
            cancellationToken);
}

/// <summary>The events endpoints: <c>wonkka.Events</c>.</summary>
public sealed class EventsResource
{
    private readonly WonkkaClient _client;

    internal EventsResource(WonkkaClient client) => _client = client;

    /// <summary>List events</summary>
    public Task<EventList> ListAsync(EventsListParams? query = null, CancellationToken cancellationToken = default) =>
        _client.RequestAsync<EventList>(
            HttpMethod.Get,
            "/events",
            new (string, object?)[]
            {
                ("limit", query?.Limit),
                ("cursor", query?.Cursor),
                ("type", query?.Type),
            },
            null,
            cancellationToken);
}

/// <summary>What narrows <see cref="LocationsResource.ListAsync"/>.</summary>
public sealed record LocationsListParams : ICursorQuery<LocationsListParams, Location>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    LocationsListParams ICursorQuery<LocationsListParams, Location>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="ProductsResource.ListAsync"/>.</summary>
public sealed record ProductsListParams : ICursorQuery<ProductsListParams, Product>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    public bool? Active { get; init; }

    public string? UpdatedAfter { get; init; }

    public string? CategoryId { get; init; }

    /// <summary>One of: "item", "family", "bundle".</summary>
    public string? Kind { get; init; }

    public string? ParentId { get; init; }

    ProductsListParams ICursorQuery<ProductsListParams, Product>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="ProductsResource.RetrieveAsync"/>.</summary>
public sealed record ProductsRetrieveParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="ProductsResource.SyncAsync"/>.</summary>
public sealed record ProductsSyncParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="ProductsResource.DeleteAsync"/>.</summary>
public sealed record ProductsDeleteParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="ProductsResource.AdjustStockAsync"/>.</summary>
public sealed record ProductsAdjustStockParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="ProductsResource.ListStockAdjustmentsAsync"/>.</summary>
public sealed record ProductsListStockAdjustmentsParams : ICursorQuery<ProductsListStockAdjustmentsParams, StockAdjustment>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    ProductsListStockAdjustmentsParams ICursorQuery<ProductsListStockAdjustmentsParams, StockAdjustment>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="ProductsResource.SetAvailabilityAsync"/>.</summary>
public sealed record ProductsSetAvailabilityParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="ProductsResource.SetOptionAnswersAvailabilityAsync"/>.</summary>
public sealed record ProductsSetOptionAnswersAvailabilityParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="ProductsResource.SyncOptionsAsync"/>.</summary>
public sealed record ProductsSyncOptionsParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="ProductsResource.ListCategoriesAsync"/>.</summary>
public sealed record ProductsListCategoriesParams : ICursorQuery<ProductsListCategoriesParams, Category>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    ProductsListCategoriesParams ICursorQuery<ProductsListCategoriesParams, Category>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="DiscountsResource.ListPromotionsAsync"/>.</summary>
public sealed record DiscountsListPromotionsParams : ICursorQuery<DiscountsListPromotionsParams, Promotion>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    DiscountsListPromotionsParams ICursorQuery<DiscountsListPromotionsParams, Promotion>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="DiscountsResource.ListCodesAsync"/>.</summary>
public sealed record DiscountsListCodesParams : ICursorQuery<DiscountsListCodesParams, DiscountCode>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    DiscountsListCodesParams ICursorQuery<DiscountsListCodesParams, DiscountCode>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="DiscountsResource.CreateCodeAsync"/>.</summary>
public sealed record DiscountsCreateCodeParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="DiscountsResource.ValidateCodeAsync"/>.</summary>
public sealed record DiscountsValidateCodeParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="DiscountsResource.ListLoyaltyProgramsAsync"/>.</summary>
public sealed record DiscountsListLoyaltyProgramsParams : ICursorQuery<DiscountsListLoyaltyProgramsParams, LoyaltyProgram>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    DiscountsListLoyaltyProgramsParams ICursorQuery<DiscountsListLoyaltyProgramsParams, LoyaltyProgram>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="DiscountsResource.RetrieveCustomerLoyaltyAsync"/>.</summary>
public sealed record DiscountsRetrieveCustomerLoyaltyParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="DiscountsResource.ListGiftCardsAsync"/>.</summary>
public sealed record DiscountsListGiftCardsParams : ICursorQuery<DiscountsListGiftCardsParams, GiftCard>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    public string? CustomerId { get; init; }

    DiscountsListGiftCardsParams ICursorQuery<DiscountsListGiftCardsParams, GiftCard>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="DiscountsResource.CreateGiftCardAsync"/>.</summary>
public sealed record DiscountsCreateGiftCardParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="CustomersResource.ListAsync"/>.</summary>
public sealed record CustomersListParams : ICursorQuery<CustomersListParams, Customer>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? Phone { get; init; }

    public string? Email { get; init; }

    public string? DocumentNumber { get; init; }

    public string? ExternalId { get; init; }

    public string? UpdatedAfter { get; init; }

    public string? Query { get; init; }

    CustomersListParams ICursorQuery<CustomersListParams, Customer>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="CustomersResource.SyncAsync"/>.</summary>
public sealed record CustomersSyncParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="CustomersResource.RetrieveInsightsAsync"/>.</summary>
public sealed record CustomersRetrieveInsightsParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="RecordsResource.ListTypesAsync"/>.</summary>
public sealed record RecordsListTypesParams : ICursorQuery<RecordsListTypesParams, RecordType>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    RecordsListTypesParams ICursorQuery<RecordsListTypesParams, RecordType>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="RecordsResource.RetrieveCustomerStandingAsync"/>.</summary>
public sealed record RecordsRetrieveCustomerStandingParams
{
    public string? LocationId { get; init; }

    public string? AttendeeName { get; init; }
}

/// <summary>What narrows <see cref="RecordsResource.ListCustomerAsync"/>.</summary>
public sealed record RecordsListCustomerParams : ICursorQuery<RecordsListCustomerParams, CustomerRecord>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    public string? RecordTypeId { get; init; }

    RecordsListCustomerParams ICursorQuery<RecordsListCustomerParams, CustomerRecord>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="RecordsResource.CreateRequestAsync"/>.</summary>
public sealed record RecordsCreateRequestParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="ConversationsResource.ListAsync"/>.</summary>
public sealed record ConversationsListParams : ICursorQuery<ConversationsListParams, Conversation>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    /// <summary>One of: "open", "resolved".</summary>
    public string? State { get; init; }

    public bool? NeedsAttention { get; init; }

    public bool? Unread { get; init; }

    public string? CustomerId { get; init; }

    public string? Phone { get; init; }

    public string? LabelId { get; init; }

    public string? Query { get; init; }

    ConversationsListParams ICursorQuery<ConversationsListParams, Conversation>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="ConversationsResource.ListMessagesAsync"/>.</summary>
public sealed record ConversationsListMessagesParams : ICursorQuery<ConversationsListMessagesParams, Message>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    ConversationsListMessagesParams ICursorQuery<ConversationsListMessagesParams, Message>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="SurveysResource.ListResponsesAsync"/>.</summary>
public sealed record SurveysListResponsesParams : ICursorQuery<SurveysListResponsesParams, SurveyResponse>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    /// <summary>One of: "service", "agent".</summary>
    public string? Kind { get; init; }

    /// <summary>One of: "great", "good", "poor", "helpful", "unhelpful".</summary>
    public string? Rating { get; init; }

    public string? CustomerId { get; init; }

    public string? RespondedAfter { get; init; }

    SurveysListResponsesParams ICursorQuery<SurveysListResponsesParams, SurveyResponse>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="AssistantResource.RetrieveKnowledgeAsync"/>.</summary>
public sealed record AssistantRetrieveKnowledgeParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="AssistantResource.UpdateKnowledgeAsync"/>.</summary>
public sealed record AssistantUpdateKnowledgeParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="OrdersResource.ListAsync"/>.</summary>
public sealed record OrdersListParams : ICursorQuery<OrdersListParams, Order>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    /// <summary>One of: "pending_payment", "confirmed", "completed", "canceled", "expired".</summary>
    public string? Status { get; init; }

    public string? CreatedAfter { get; init; }

    public string? CreatedBefore { get; init; }

    public string? UpdatedAfter { get; init; }

    public string? CustomerId { get; init; }

    public string? ExternalId { get; init; }

    OrdersListParams ICursorQuery<OrdersListParams, Order>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="OrdersResource.CreateAsync"/>.</summary>
public sealed record OrdersCreateParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="OrdersResource.RetrieveDeliveryOptionsAsync"/>.</summary>
public sealed record OrdersRetrieveDeliveryOptionsParams
{
    public string? LocationId { get; init; }

    public string? Date { get; init; }

    public string? ZoneId { get; init; }
}

/// <summary>What narrows <see cref="OrdersResource.QuoteAsync"/>.</summary>
public sealed record OrdersQuoteParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="OrdersResource.RetrieveSettingsAsync"/>.</summary>
public sealed record OrdersRetrieveSettingsParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="BookingsResource.ListAsync"/>.</summary>
public sealed record BookingsListParams : ICursorQuery<BookingsListParams, Booking>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    /// <summary>One of: "pending_payment", "confirmed", "completed", "canceled", "expired".</summary>
    public string? Status { get; init; }

    public string? StartsAfter { get; init; }

    public string? StartsBefore { get; init; }

    public string? UpdatedAfter { get; init; }

    public string? CustomerId { get; init; }

    public string? ProfessionalId { get; init; }

    public string? ServiceId { get; init; }

    /// <summary>One of: "created_at", "starts_at".</summary>
    public string? Sort { get; init; }

    BookingsListParams ICursorQuery<BookingsListParams, Booking>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="BookingsResource.CreateAsync"/>.</summary>
public sealed record BookingsCreateParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="BookingsResource.CreateGroupAsync"/>.</summary>
public sealed record BookingsCreateGroupParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="BookingsResource.RetrieveSettingsAsync"/>.</summary>
public sealed record BookingsRetrieveSettingsParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="BookingsResource.ListBlocksAsync"/>.</summary>
public sealed record BookingsListBlocksParams : ICursorQuery<BookingsListBlocksParams, Block>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    public string? EndsAfter { get; init; }

    public string? StartsBefore { get; init; }

    public string? ProfessionalId { get; init; }

    public string? ResourceId { get; init; }

    BookingsListBlocksParams ICursorQuery<BookingsListBlocksParams, Block>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="BookingsResource.CreateBlockAsync"/>.</summary>
public sealed record BookingsCreateBlockParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="BookingsResource.ListHoursChangesAsync"/>.</summary>
public sealed record BookingsListHoursChangesParams : ICursorQuery<BookingsListHoursChangesParams, HoursChange>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    public string? ProfessionalId { get; init; }

    BookingsListHoursChangesParams ICursorQuery<BookingsListHoursChangesParams, HoursChange>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="BookingsResource.CreateHoursChangeAsync"/>.</summary>
public sealed record BookingsCreateHoursChangeParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="BookingsResource.ListServicesAsync"/>.</summary>
public sealed record BookingsListServicesParams : ICursorQuery<BookingsListServicesParams, Service>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    BookingsListServicesParams ICursorQuery<BookingsListServicesParams, Service>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="BookingsResource.SyncServicesAsync"/>.</summary>
public sealed record BookingsSyncServicesParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="BookingsResource.RetrieveServiceAvailabilityAsync"/>.</summary>
public sealed record BookingsRetrieveServiceAvailabilityParams
{
    public string? Date { get; init; }

    public string? DateFrom { get; init; }

    public string? DateTo { get; init; }

    public string? ProfessionalId { get; init; }

    public long? StayUnits { get; init; }

    /// <summary>One of: "day", "night", "week", "half_month", "month".</summary>
    public string? StayUnit { get; init; }
}

/// <summary>What narrows <see cref="BookingsResource.ListProfessionalsAsync"/>.</summary>
public sealed record BookingsListProfessionalsParams : ICursorQuery<BookingsListProfessionalsParams, Professional>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    BookingsListProfessionalsParams ICursorQuery<BookingsListProfessionalsParams, Professional>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="ClassesResource.ListAsync"/>.</summary>
public sealed record ClassesListParams : ICursorQuery<ClassesListParams, ClassSession>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    /// <summary>One of: "scheduled", "canceled".</summary>
    public string? Status { get; init; }

    public string? StartsAfter { get; init; }

    public string? StartsBefore { get; init; }

    ClassesListParams ICursorQuery<ClassesListParams, ClassSession>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="ClassesResource.ListServicesAsync"/>.</summary>
public sealed record ClassesListServicesParams : ICursorQuery<ClassesListServicesParams, ClassService>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    ClassesListServicesParams ICursorQuery<ClassesListServicesParams, ClassService>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="ClassesResource.ListSchedulesAsync"/>.</summary>
public sealed record ClassesListSchedulesParams : ICursorQuery<ClassesListSchedulesParams, ClassSchedule>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    public string? ServiceId { get; init; }

    ClassesListSchedulesParams ICursorQuery<ClassesListSchedulesParams, ClassSchedule>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="EnrollmentsResource.ListAsync"/>.</summary>
public sealed record EnrollmentsListParams : ICursorQuery<EnrollmentsListParams, Enrollment>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    public string? ClassSessionId { get; init; }

    /// <summary>One of: "enrolled", "waitlisted", "canceled".</summary>
    public string? Status { get; init; }

    public string? CustomerId { get; init; }

    public string? StartsAfter { get; init; }

    public string? StartsBefore { get; init; }

    EnrollmentsListParams ICursorQuery<EnrollmentsListParams, Enrollment>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="MembershipsResource.ListPlansAsync"/>.</summary>
public sealed record MembershipsListPlansParams : ICursorQuery<MembershipsListPlansParams, MembershipPlan>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    MembershipsListPlansParams ICursorQuery<MembershipsListPlansParams, MembershipPlan>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="MembershipsResource.ListAsync"/>.</summary>
public sealed record MembershipsListParams : ICursorQuery<MembershipsListParams, Membership>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    /// <summary>One of: "active", "past_due", "paused", "canceled", "expired".</summary>
    public string? Status { get; init; }

    public string? CustomerId { get; init; }

    MembershipsListParams ICursorQuery<MembershipsListParams, Membership>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="MembershipsResource.CreateAsync"/>.</summary>
public sealed record MembershipsCreateParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="MembershipsResource.ListCouponsAsync"/>.</summary>
public sealed record MembershipsListCouponsParams : ICursorQuery<MembershipsListCouponsParams, MembershipCoupon>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    MembershipsListCouponsParams ICursorQuery<MembershipsListCouponsParams, MembershipCoupon>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="AccessResource.CheckAsync"/>.</summary>
public sealed record AccessCheckParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="AccessResource.ListCheckInsAsync"/>.</summary>
public sealed record AccessListCheckInsParams : ICursorQuery<AccessListCheckInsParams, CheckIn>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    public string? CustomerId { get; init; }

    public string? CheckedInAfter { get; init; }

    public string? CheckedInBefore { get; init; }

    AccessListCheckInsParams ICursorQuery<AccessListCheckInsParams, CheckIn>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="PaymentsResource.ListAsync"/>.</summary>
public sealed record PaymentsListParams : ICursorQuery<PaymentsListParams, Payment>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    /// <summary>One of: "pending", "pending_review", "paid", "refund_processing", "refunded", "disputed", "failed", "canceled", "expired".</summary>
    public string? Status { get; init; }

    /// <summary>One of: "cash", "bank_transfer", "card", "other".</summary>
    public string? Method { get; init; }

    public string? PaidAfter { get; init; }

    public string? PaidBefore { get; init; }

    public string? OrderId { get; init; }

    public string? BookingId { get; init; }

    public string? EnrollmentId { get; init; }

    public string? MembershipId { get; init; }

    public string? WorkOrderId { get; init; }

    public string? TableReservationId { get; init; }

    public string? CustomerId { get; init; }

    PaymentsListParams ICursorQuery<PaymentsListParams, Payment>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="PaymentsResource.ListCashShiftsAsync"/>.</summary>
public sealed record PaymentsListCashShiftsParams : ICursorQuery<PaymentsListCashShiftsParams, CashShift>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    PaymentsListCashShiftsParams ICursorQuery<PaymentsListCashShiftsParams, CashShift>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="PaymentsResource.RetrieveCashShiftAsync"/>.</summary>
public sealed record PaymentsRetrieveCashShiftParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="PaymentsResource.ListRefundsAsync"/>.</summary>
public sealed record PaymentsListRefundsParams : ICursorQuery<PaymentsListRefundsParams, Refund>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    public string? PaymentId { get; init; }

    /// <summary>One of: "pending", "completed", "failed", "in_review".</summary>
    public string? Status { get; init; }

    PaymentsListRefundsParams ICursorQuery<PaymentsListRefundsParams, Refund>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="PaymentsResource.ListDisputesAsync"/>.</summary>
public sealed record PaymentsListDisputesParams : ICursorQuery<PaymentsListDisputesParams, Dispute>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    public string? PaymentId { get; init; }

    /// <summary>One of: "open", "won", "lost".</summary>
    public string? Status { get; init; }

    PaymentsListDisputesParams ICursorQuery<PaymentsListDisputesParams, Dispute>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="WorkOrdersResource.ListStagesAsync"/>.</summary>
public sealed record WorkOrdersListStagesParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="WorkOrdersResource.ListAssetKindsAsync"/>.</summary>
public sealed record WorkOrdersListAssetKindsParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="WorkOrdersResource.ListAssetsAsync"/>.</summary>
public sealed record WorkOrdersListAssetsParams : ICursorQuery<WorkOrdersListAssetsParams, Asset>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    public string? CustomerId { get; init; }

    public string? KindId { get; init; }

    public string? UpdatedAfter { get; init; }

    WorkOrdersListAssetsParams ICursorQuery<WorkOrdersListAssetsParams, Asset>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="DiningRoomResource.ListTablesAsync"/>.</summary>
public sealed record DiningRoomListTablesParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="DiningRoomResource.RetrieveDiningSettingsAsync"/>.</summary>
public sealed record DiningRoomRetrieveDiningSettingsParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="DiningRoomResource.ListTableBillsAsync"/>.</summary>
public sealed record DiningRoomListTableBillsParams : ICursorQuery<DiningRoomListTableBillsParams, TableBill>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    /// <summary>One of: "open", "closed".</summary>
    public string? Status { get; init; }

    public string? TableId { get; init; }

    public string? OpenedAfter { get; init; }

    DiningRoomListTableBillsParams ICursorQuery<DiningRoomListTableBillsParams, TableBill>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="DiningRoomResource.OpenTableBillAsync"/>.</summary>
public sealed record DiningRoomOpenTableBillParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="DiningRoomResource.RetrieveTableAvailabilityAsync"/>.</summary>
public sealed record DiningRoomRetrieveTableAvailabilityParams
{
    public string? LocationId { get; init; }

    public required string Date { get; init; }

    public required long Guests { get; init; }

    public string? AreaId { get; init; }
}

/// <summary>What narrows <see cref="DiningRoomResource.ListTableReservationsAsync"/>.</summary>
public sealed record DiningRoomListTableReservationsParams : ICursorQuery<DiningRoomListTableReservationsParams, TableReservation>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    /// <summary>One of: "awaiting_deposit", "confirmed", "seated", "no_show", "canceled".</summary>
    public string? Status { get; init; }

    public string? StartsAfter { get; init; }

    public string? StartsBefore { get; init; }

    public string? CustomerId { get; init; }

    DiningRoomListTableReservationsParams ICursorQuery<DiningRoomListTableReservationsParams, TableReservation>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="DiningRoomResource.CreateTableReservationAsync"/>.</summary>
public sealed record DiningRoomCreateTableReservationParams
{
    public string? LocationId { get; init; }
}

/// <summary>What narrows <see cref="WorkOrdersResource.ListAsync"/>.</summary>
public sealed record WorkOrdersListParams : ICursorQuery<WorkOrdersListParams, WorkOrder>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    public string? CustomerId { get; init; }

    public string? AssetId { get; init; }

    public string? StageId { get; init; }

    /// <summary>One of: "open", "delivered", "canceled".</summary>
    public string? Status { get; init; }

    public string? UpdatedAfter { get; init; }

    WorkOrdersListParams ICursorQuery<WorkOrdersListParams, WorkOrder>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="OrdersResource.ListQuotesAsync"/>.</summary>
public sealed record OrdersListQuotesParams : ICursorQuery<OrdersListQuotesParams, Quote>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    public string? CustomerId { get; init; }

    public string? CreatedAfter { get; init; }

    OrdersListQuotesParams ICursorQuery<OrdersListQuotesParams, Quote>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="InvoicesResource.ListAsync"/>.</summary>
public sealed record InvoicesListParams : ICursorQuery<InvoicesListParams, Invoice>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    public string? LocationId { get; init; }

    /// <summary>One of: "invoice", "credit_note".</summary>
    public string? Kind { get; init; }

    public string? PaymentId { get; init; }

    public string? CustomerId { get; init; }

    InvoicesListParams ICursorQuery<InvoicesListParams, Invoice>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="WebhooksResource.ListEndpointsAsync"/>.</summary>
public sealed record WebhooksListEndpointsParams : ICursorQuery<WebhooksListEndpointsParams, WebhookEndpoint>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    WebhooksListEndpointsParams ICursorQuery<WebhooksListEndpointsParams, WebhookEndpoint>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="WebhooksResource.ListDeliveriesAsync"/>.</summary>
public sealed record WebhooksListDeliveriesParams : ICursorQuery<WebhooksListDeliveriesParams, WebhookDelivery>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    /// <summary>One of: "pending", "delivered", "failed".</summary>
    public string? Status { get; init; }

    WebhooksListDeliveriesParams ICursorQuery<WebhooksListDeliveriesParams, WebhookDelivery>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

/// <summary>What narrows <see cref="EventsResource.ListAsync"/>.</summary>
public sealed record EventsListParams : ICursorQuery<EventsListParams, Event>
{
    public long? Limit { get; init; }

    public string? Cursor { get; init; }

    /// <summary>One of: "order.created", "order.updated", "order.overdue", "order_intake.updated", "product.created", "product.updated", "product.deleted", "product.stock_changed", "table_bill.opened", "table_bill.updated", "table_bill.closed", "table_reservation.created", "table_reservation.updated", "booking.created", "booking.updated", "class_session.created", "class_session.updated", "enrollment.created", "enrollment.updated", "enrollment.waitlist_offered", "membership.created", "membership.updated", "membership.payment_due", "membership.payment_paid", "membership.expired", "membership.plan_change_requested", "membership.renewal_requested", "check_in.created", "work_order.created", "work_order.updated", "asset.created", "asset.updated", "service.created", "service.updated", "professional.created", "professional.updated", "block.created", "block.deleted", "customer.created", "customer.updated", "record.completed", "conversation.handoff_requested", "conversation.resolved", "message.received", "survey.responded", "payment.created", "payment.paid", "payment.failed", "payment.expired", "payment.canceled", "payment.refunded", "payment.review_required", "payment.disputed", "invoice.issued", "credit_note.issued".</summary>
    public string? Type { get; init; }

    EventsListParams ICursorQuery<EventsListParams, Event>.WithCursor(string? cursor) =>
        this with { Cursor = cursor };
}

public sealed record AccessCheckCustomer
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    [JsonPropertyName("phone")]
    public required string? Phone { get; init; }
}

/// <summary>The door's answer for one person, at one moment.</summary>
public sealed record AccessCheck
{
    /// <summary>Send it as `access_check_id` to register the check-in.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>Whether the door opens for them now.</summary>
    [JsonPropertyName("allowed")]
    public required bool Allowed { get; init; }

    /// <summary>Why. `membership_current` lets them in. `no_subscription`: not a member. `access_not_included`: their plan does not cover visits. `membership_not_started`: it starts later. `expired_membership`: the paid period ended, even while the plan's days to pay still run. `benefit_exhausted`: no visits left. `record_required`: the business asks for a record (a medical clearance, for example) they have not given or that expired. `inactive_subscription`: `past_due`, paused, cancelled, or held by a payment dispute. `customer_not_found`: nobody with that document or code. `ambiguous_document`: several customers share the document, so nobody is named. One of: "membership_current", "no_subscription", "access_not_included", "membership_not_started", "expired_membership", "benefit_exhausted", "record_required", "inactive_subscription", "customer_not_found", "ambiguous_document".</summary>
    [JsonPropertyName("reason_code")]
    public required string ReasonCode { get; init; }

    /// <summary>Who it is. Null when nobody was found.</summary>
    [JsonPropertyName("customer")]
    public required AccessCheckCustomer? Customer { get; init; }

    /// <summary>The membership that decided it. Null when the customer has none.</summary>
    [JsonPropertyName("membership")]
    public required Membership? Membership { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("checked_at")]
    public required string CheckedAt { get; init; }
}

public sealed record AccessCheckCreate
{
    /// <summary>The document number the person shows.</summary>
    [JsonPropertyName("document")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Document { get; init; }

    /// <summary>The member's access code, as Wonkka gave it to them.</summary>
    [JsonPropertyName("access_code")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AccessCode { get; init; }

    /// <summary>The customer's `id`, or `ext:` followed by your `external_id`, when your system already knows who it is.</summary>
    [JsonPropertyName("customer_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CustomerId { get; init; }
}

public sealed record AccountWorkspace
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>ISO 3166-1 alpha-2 country the business sells in.</summary>
    [JsonPropertyName("country")]
    public required string Country { get; init; }

    /// <summary>ISO 4217 currency of every price in the workspace.</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    [JsonPropertyName("timezone")]
    public required string Timezone { get; init; }

    /// <summary>The business's logo. Null when it has none.</summary>
    [JsonPropertyName("logo_url")]
    public required string? LogoUrl { get; init; }

    /// <summary>The business's public site, where its customers see what it sells: on its own domain when it has one, else on Wonkka's. Null until the business publishes it.</summary>
    [JsonPropertyName("site_url")]
    public required string? SiteUrl { get; init; }
}

public sealed record AccountApiKey
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>One of: "locations:read", "products:read", "products:write", "customers:read", "customers:write", "customers.notes:read", "customers.notes:write", "records:read", "records:write", "conversations:read", "conversations:write", "messages:read", "surveys:read", "assistant.knowledge:read", "assistant.knowledge:write", "orders:read", "orders:write", "bookings:read", "bookings:write", "services:write", "classes:read", "classes:write", "memberships:read", "memberships:write", "work_orders:read", "work_orders:write", "dining:read", "dining:write", "access:read", "access:write", "payments:read", "payments:write", "refunds:write", "invoices:read", "events:read", "webhooks:read", "webhooks:write".</summary>
    [JsonPropertyName("scopes")]
    public required IReadOnlyList<string> Scopes { get; init; }

    /// <summary>The only location the key reaches, or null when it reaches all.</summary>
    [JsonPropertyName("location_id")]
    public required string? LocationId { get; init; }
}

/// <summary>The workspace and the API key behind a request.</summary>
public sealed record Account
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    /// <summary>`test` for a `wk_test_` key: the sandbox, where no money moves and no real customer is written to. `live` for a `wk_live_` key. One of: "live", "test".</summary>
    [JsonPropertyName("environment")]
    public required string Environment { get; init; }

    [JsonPropertyName("workspace")]
    public required AccountWorkspace Workspace { get; init; }

    /// <summary>What the workspace has switched on in the locations the key reaches. An endpoint of a module that is off answers with its `*.not_enabled` error. One of: "reservations", "rentals", "classes", "memberships", "access", "commerce", "counter", "dining", "work_orders", "records", "payments", "staff", "resources", "analytics", "advanced_catalog", "satisfaction_surveys", "automatic_printing", "electronic_invoicing".</summary>
    [JsonPropertyName("modules")]
    public required IReadOnlyList<string> Modules { get; init; }

    [JsonPropertyName("api_key")]
    public required AccountApiKey ApiKey { get; init; }
}

public sealed record AssetCustomer
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    [JsonPropertyName("phone")]
    public required string? Phone { get; init; }
}

public sealed record AssetKind
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record AssetMaintenance
{
    [JsonPropertyName("every_months")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? EveryMonths { get; init; }

    /// <summary>Needs `every_months` too.</summary>
    [JsonPropertyName("every_reading")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? EveryReading { get; init; }
}

/// <summary>Something a customer brings to the business, with its history of work orders.</summary>
public sealed record Asset
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    [JsonPropertyName("customer")]
    public required AssetCustomer Customer { get; init; }

    [JsonPropertyName("kind")]
    public required AssetKind Kind { get; init; }

    /// <summary>How it reads, built from its kind's title fields.</summary>
    [JsonPropertyName("title")]
    public required string Title { get; init; }

    /// <summary>Its values, by the `id` of each field of its kind.</summary>
    [JsonPropertyName("values")]
    public required JsonElement Values { get; init; }

    [JsonPropertyName("notes")]
    public required string? Notes { get; init; }

    [JsonPropertyName("maintenance")]
    public required JsonElement? Maintenance { get; init; }

    /// <summary>The reading at its last visit.</summary>
    [JsonPropertyName("last_reading")]
    public required long? LastReading { get; init; }

    /// <summary>When its last work order was delivered.</summary>
    [JsonPropertyName("last_service_at")]
    public required string? LastServiceAt { get; init; }

    /// <summary>When its next maintenance is due. Null when no rule applies.</summary>
    [JsonPropertyName("next_maintenance_at")]
    public required string? NextMaintenanceAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }
}

public sealed record AssetCreateMaintenance
{
    [JsonPropertyName("every_months")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? EveryMonths { get; init; }

    /// <summary>Needs `every_months` too.</summary>
    [JsonPropertyName("every_reading")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? EveryReading { get; init; }
}

public sealed record AssetCreate
{
    /// <summary>The location it is for. Required only when the workspace has several locations and the API key is not limited to one.</summary>
    [JsonPropertyName("location_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LocationId { get; init; }

    /// <summary>Whose it is: the customer's `id`, or `ext:` followed by your `external_id`.</summary>
    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    [JsonPropertyName("kind_id")]
    public required string KindId { get; init; }

    /// <summary>Its values, by the `id` of each field of its kind. Fields the kind does not have are left out.</summary>
    [JsonPropertyName("values")]
    public required JsonElement Values { get; init; }

    [JsonPropertyName("notes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Notes { get; init; }

    [JsonPropertyName("maintenance")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<JsonElement?> Maintenance { get; init; }
}

public sealed record AssetKindList : IPage<AssetKind>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<AssetKind> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record AssetList : IPage<Asset>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Asset> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record AssetUpdateMaintenance
{
    [JsonPropertyName("every_months")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? EveryMonths { get; init; }

    /// <summary>Needs `every_months` too.</summary>
    [JsonPropertyName("every_reading")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? EveryReading { get; init; }
}

public sealed record AssetUpdate
{
    /// <summary>Another kind for it. Left out: the one it has.</summary>
    [JsonPropertyName("kind_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? KindId { get; init; }

    /// <summary>Its values, by the `id` of each field of its kind. Fields the kind does not have are left out.</summary>
    [JsonPropertyName("values")]
    public required JsonElement Values { get; init; }

    /// <summary>Left out: as it is. Null clears it.</summary>
    [JsonPropertyName("notes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Notes { get; init; }

    [JsonPropertyName("maintenance")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<JsonElement?> Maintenance { get; init; }
}

public sealed record AssistantKnowledgeFaqsItem
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("question")]
    public required string Question { get; init; }

    [JsonPropertyName("answer")]
    public required string Answer { get; init; }
}

/// <summary>What a location's assistant knows about the business beyond its catalog and agenda: its policies and frequent questions. An answer left empty is one the business did not write.</summary>
public sealed record AssistantKnowledge
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>What the business is and does, in its own words.</summary>
    [JsonPropertyName("business_description")]
    public required string BusinessDescription { get; init; }

    /// <summary>What happens when a customer cancels or does not come.</summary>
    [JsonPropertyName("cancellation_policy")]
    public required string CancellationPolicy { get; init; }

    /// <summary>How returns and exchanges of products work.</summary>
    [JsonPropertyName("returns_policy")]
    public required string ReturnsPolicy { get; init; }

    /// <summary>How to get there and what to bring.</summary>
    [JsonPropertyName("arrival_instructions")]
    public required string ArrivalInstructions { get; init; }

    /// <summary>Where else the business can be reached.</summary>
    [JsonPropertyName("alternate_contact")]
    public required string AlternateContact { get; init; }

    /// <summary>The opening hours as the business tells them, beside the ones it set in Wonkka.</summary>
    [JsonPropertyName("business_hours")]
    public required string BusinessHours { get; init; }

    /// <summary>When the assistant should leave the conversation to a person.</summary>
    [JsonPropertyName("escalation_rules")]
    public required string EscalationRules { get; init; }

    /// <summary>How the business picks a product the customer did not name exactly.</summary>
    [JsonPropertyName("product_choice")]
    public required string ProductChoice { get; init; }

    /// <summary>The questions customers ask most, each answered.</summary>
    [JsonPropertyName("faqs")]
    public required IReadOnlyList<AssistantKnowledgeFaqsItem> Faqs { get; init; }

    /// <summary>Topics the assistant always passes to a person instead of answering, from a closed list. `discount_request`: the customer asks for a discount or a better price. `refund_or_return`: a refund, a return or an exchange. `payment_problem`: a payment that failed, was charged twice or did not arrive. `large_order`: buying wholesale or a large quantity. `custom_quote`: a quote for an event, a group or something not in the catalog. `health_question`: a health or medical question, or whether a treatment suits them. `job_or_supplier`: working at the business, selling to it or offering a partnership. One of: "discount_request", "refund_or_return", "payment_problem", "large_order", "custom_quote", "health_question", "job_or_supplier".</summary>
    [JsonPropertyName("handoff_topics")]
    public required IReadOnlyList<string> HandoffTopics { get; init; }
}

public sealed record AssistantKnowledgeWriteFaqsItem
{
    [JsonPropertyName("question")]
    public required string Question { get; init; }

    [JsonPropertyName("answer")]
    public required string Answer { get; init; }
}

public sealed record AssistantKnowledgeWrite
{
    /// <summary>What the business is and does, in its own words.</summary>
    [JsonPropertyName("business_description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BusinessDescription { get; init; }

    /// <summary>What happens when a customer cancels or does not come.</summary>
    [JsonPropertyName("cancellation_policy")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CancellationPolicy { get; init; }

    /// <summary>How returns and exchanges of products work.</summary>
    [JsonPropertyName("returns_policy")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ReturnsPolicy { get; init; }

    /// <summary>How to get there and what to bring.</summary>
    [JsonPropertyName("arrival_instructions")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ArrivalInstructions { get; init; }

    /// <summary>Where else the business can be reached.</summary>
    [JsonPropertyName("alternate_contact")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AlternateContact { get; init; }

    /// <summary>The opening hours as the business tells them, beside the ones it set in Wonkka.</summary>
    [JsonPropertyName("business_hours")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BusinessHours { get; init; }

    /// <summary>When the assistant should leave the conversation to a person.</summary>
    [JsonPropertyName("escalation_rules")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? EscalationRules { get; init; }

    /// <summary>How the business picks a product the customer did not name exactly.</summary>
    [JsonPropertyName("product_choice")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ProductChoice { get; init; }

    /// <summary>The whole list of frequent questions: it replaces the one there was.</summary>
    [JsonPropertyName("faqs")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<AssistantKnowledgeWriteFaqsItem>? Faqs { get; init; }

    /// <summary>Topics the assistant always passes to a person instead of answering, from a closed list. `discount_request`: the customer asks for a discount or a better price. `refund_or_return`: a refund, a return or an exchange. `payment_problem`: a payment that failed, was charged twice or did not arrive. `large_order`: buying wholesale or a large quantity. `custom_quote`: a quote for an event, a group or something not in the catalog. `health_question`: a health or medical question, or whether a treatment suits them. `job_or_supplier`: working at the business, selling to it or offering a partnership. The list replaces the one there was; send it empty to pass none. One of: "discount_request", "refund_or_return", "payment_problem", "large_order", "custom_quote", "health_question", "job_or_supplier".</summary>
    [JsonPropertyName("handoff_topics")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? HandoffTopics { get; init; }
}

public sealed record AvailabilitySlotsItem
{
    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("starts_at")]
    public required string StartsAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("ends_at")]
    public required string EndsAt { get; init; }

    /// <summary>Who is free at that time, for a service that needs a professional; empty otherwise.</summary>
    [JsonPropertyName("professional_ids")]
    public required IReadOnlyList<string> ProfessionalIds { get; init; }

    /// <summary>The units free at that time, for a service booked by unit; empty otherwise.</summary>
    [JsonPropertyName("resource_ids")]
    public required IReadOnlyList<string> ResourceIds { get; init; }
}

public sealed record AvailabilityRentalStartsItemLengthsItem
{
    /// <summary>How many periods: what `POST /bookings` takes as `stay_units`.</summary>
    [JsonPropertyName("stay_units")]
    public required long StayUnits { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("ends_at")]
    public required string EndsAt { get; init; }

    [JsonPropertyName("price")]
    public required Money Price { get; init; }
}

public sealed record AvailabilityRentalStartsItem
{
    /// <summary>The date it can start on, in the location's time zone.</summary>
    [JsonPropertyName("date")]
    public required string Date { get; init; }

    /// <summary>When it is handed over that day: what `POST /bookings` takes as `starts_at`.</summary>
    [JsonPropertyName("starts_at")]
    public required string StartsAt { get; init; }

    /// <summary>Each length it can be rented for from that date, with its list price for all of it. It may skip one: one night can be taken or end on a closed day while two are fine.</summary>
    [JsonPropertyName("lengths")]
    public required IReadOnlyList<AvailabilityRentalStartsItemLengthsItem> Lengths { get; init; }
}

/// <summary>The times a service can still be booked, on one day or over a few.</summary>
public sealed record Availability
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("service_id")]
    public required string ServiceId { get; init; }

    /// <summary>The day read, or the first one of a range.</summary>
    [JsonPropertyName("date")]
    public required string Date { get; init; }

    /// <summary>The last day read: the same as `date` when one day was asked for.</summary>
    [JsonPropertyName("date_to")]
    public required string DateTo { get; init; }

    /// <summary>The location's time zone, which `date` is read in.</summary>
    [JsonPropertyName("timezone")]
    public required string Timezone { get; init; }

    [JsonPropertyName("slots")]
    public required IReadOnlyList<AvailabilitySlotsItem> Slots { get; init; }

    /// <summary>For a rental by dates, the period `rental_starts` counts and prices: the one asked for, or the rental's own. What `POST /bookings` takes as `stay_unit`. Null for a service booked by the hour. One of: "day", "night", "week", "half_month", "month".</summary>
    [JsonPropertyName("stay_unit")]
    public required string? StayUnit { get; init; }

    /// <summary>For a rental by dates (the service's `rental_terms`), the dates it can start on; its `slots` are empty. Lengths go up to 30 unless its minimum or the `stay_units` asked for is longer. Null for a service booked by the hour.</summary>
    [JsonPropertyName("rental_starts")]
    public required IReadOnlyList<AvailabilityRentalStartsItem>? RentalStarts { get; init; }
}

public sealed record BlockProfessional
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record BlockResource
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

/// <summary>A stretch of time the agenda takes no bookings in: a closure of the location, or time off of a professional or a unit.</summary>
public sealed record Block
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>What it closes: the whole location, one professional's agenda or one unit. One of: "location", "professional", "resource".</summary>
    [JsonPropertyName("scope")]
    public required string Scope { get; init; }

    [JsonPropertyName("professional")]
    public required BlockProfessional? Professional { get; init; }

    [JsonPropertyName("resource")]
    public required BlockResource? Resource { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("starts_at")]
    public required string StartsAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("ends_at")]
    public required string EndsAt { get; init; }

    /// <summary>Why, as the customers who ask for that time are told.</summary>
    [JsonPropertyName("reason")]
    public required string? Reason { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }
}

public sealed record BlockCreate
{
    /// <summary>When it starts, in ISO 8601.</summary>
    [JsonPropertyName("starts_at")]
    public required string StartsAt { get; init; }

    /// <summary>When it ends, in ISO 8601: after `starts_at`, in the future and at most a year later.</summary>
    [JsonPropertyName("ends_at")]
    public required string EndsAt { get; init; }

    /// <summary>Only this professional's agenda. Left out with `resource_id`, the whole location closes.</summary>
    [JsonPropertyName("professional_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ProfessionalId { get; init; }

    /// <summary>Only this unit. Not together with `professional_id`.</summary>
    [JsonPropertyName("resource_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ResourceId { get; init; }

    /// <summary>Why, as the customers who ask for that time are told.</summary>
    [JsonPropertyName("reason")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Reason { get; init; }

    /// <summary>Whether the classes it takes off the agenda are left for their members with a fixed slot to make up another day. `false` for the business's own holidays, when nobody gets a class back.</summary>
    [JsonPropertyName("makeups")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Makeups { get; init; }
}

public sealed record BlockDeleted
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("deleted")]
    public required bool Deleted { get; init; }
}

public sealed record BlockList : IPage<Block>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Block> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record BookingService
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record BookingProfessional
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record BookingResource
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record BookingCustomer
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    [JsonPropertyName("phone")]
    public required string? Phone { get; init; }
}

public sealed record BookingVisit
{
    [JsonPropertyName("address")]
    public required string Address { get; init; }

    /// <summary>How to find or enter it: the floor, the doorbell.</summary>
    [JsonPropertyName("details")]
    public required string? Details { get; init; }

    [JsonPropertyName("latitude")]
    public required double? Latitude { get; init; }

    [JsonPropertyName("longitude")]
    public required double? Longitude { get; init; }
}

/// <summary>A time a customer reserved.</summary>
public sealed record Booking
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    /// <summary>The booking's number, as the business and the customer read it.</summary>
    [JsonPropertyName("reference")]
    public required string Reference { get; init; }

    /// <summary>Your own id for it, when your system created it through the API.</summary>
    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>`pending_payment` holds the time while the customer pays; `confirmed` is booked; `completed` already happened; `canceled` and `expired` freed the time. One of: "pending_payment", "confirmed", "completed", "canceled", "expired".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>An appointment with the business, or something it rents out. One of: "appointment", "rental".</summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    [JsonPropertyName("service")]
    public required BookingService Service { get; init; }

    /// <summary>Who attends it, when the service has someone.</summary>
    [JsonPropertyName("professional")]
    public required BookingProfessional? Professional { get; init; }

    /// <summary>The unit it takes (a court, a room), when the service is booked by unit.</summary>
    [JsonPropertyName("resource")]
    public required BookingResource? Resource { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("starts_at")]
    public required string StartsAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("ends_at")]
    public required string EndsAt { get; init; }

    /// <summary>What a rental by dates was booked in; null for any other booking. One of: "day", "night", "week", "half_month", "month".</summary>
    [JsonPropertyName("stay_unit")]
    public required string? StayUnit { get; init; }

    /// <summary>How many periods it was booked for; null for any other booking.</summary>
    [JsonPropertyName("stay_units")]
    public required long? StayUnits { get; init; }

    [JsonPropertyName("customer")]
    public required BookingCustomer? Customer { get; init; }

    /// <summary>Who comes, when it is not the customer who booked.</summary>
    [JsonPropertyName("attendee_name")]
    public required string? AttendeeName { get; init; }

    /// <summary>Where the business goes, for a service it gives at the customer's address. Null when the customer comes to the business.</summary>
    [JsonPropertyName("visit")]
    public required BookingVisit? Visit { get; init; }

    /// <summary>Whether the customer came, as the team marked it once the time started. Null while nobody said: it is not a no-show by default. One of: "attended", "no_show".</summary>
    [JsonPropertyName("attendance")]
    public required string? Attendance { get; init; }

    /// <summary>When the customer confirmed they are coming, from a reminder. Null until they do, and again when the booking moves to another time.</summary>
    [JsonPropertyName("customer_confirmed_at")]
    public required string? CustomerConfirmedAt { get; init; }

    /// <summary>What the business asks ahead to hold the time, when it asks for a deposit; null when it asks for nothing or for the full price.</summary>
    [JsonPropertyName("deposit")]
    public required Money? Deposit { get; init; }

    /// <summary>A public page of the booking, with the links that add it to the customer's calendar.</summary>
    [JsonPropertyName("calendar_url")]
    public required string? CalendarUrl { get; init; }

    [JsonPropertyName("total")]
    public required Money Total { get; init; }

    /// <summary>What the business collected and still keeps, online or by hand: everything collected less `refunded`.</summary>
    [JsonPropertyName("paid")]
    public required Money Paid { get; init; }

    /// <summary>What was given back to the customer, of what they had paid.</summary>
    [JsonPropertyName("refunded")]
    public required Money Refunded { get; init; }

    /// <summary>What is still owed: `total` less everything collected, which is `paid` plus `refunded`, and never below 0. A refund does not reopen the debt: paid in full and then refunded in full, it reads `paid` 0, `refunded` the total and `balance` 0.</summary>
    [JsonPropertyName("balance")]
    public required Money Balance { get; init; }

    /// <summary>One of: "whatsapp", "dashboard", "import", "api", "system".</summary>
    [JsonPropertyName("source")]
    public required string Source { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }

    [JsonPropertyName("canceled_at")]
    public required string? CanceledAt { get; init; }
}

public sealed record BookingAttendance
{
    /// <summary>`attended`: the customer came. `no_show`: they did not. `clear`: takes the mark back, and the booking's `attendance` reads null again. One of: "attended", "no_show", "clear".</summary>
    [JsonPropertyName("attendance")]
    public required string Attendance { get; init; }
}

public sealed record BookingCancel
{
    /// <summary>Why it is cancelled. The customer reads it.</summary>
    [JsonPropertyName("reason")]
    public required string Reason { get; init; }

    /// <summary>Whether the customer is told on WhatsApp. Left out, they are.</summary>
    [JsonPropertyName("notify_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyCustomer { get; init; }
}

/// <summary>Where the business goes. Required when the service's `place` is `customer`, and not read for any other. The zones the business serves bind only what customers book on their own, so check them before booking.</summary>
public sealed record BookingCreateVisit
{
    [JsonPropertyName("address")]
    public required string Address { get; init; }

    /// <summary>How to find or enter it: the floor, the doorbell.</summary>
    [JsonPropertyName("details")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Details { get; init; }

    [JsonPropertyName("latitude")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Latitude { get; init; }

    [JsonPropertyName("longitude")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Longitude { get; init; }
}

public sealed record BookingCreate
{
    /// <summary>Your own id for the booking. Sending the same one again creates nothing new and answers with the booking already made, so a retry is safe. An id another kind of record holds, or a record outside the key's location, is refused with `request.invalid` on `external_id`; so is the same id sent for a different customer by a key without `bookings:read`.</summary>
    [JsonPropertyName("external_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExternalId { get; init; }

    /// <summary>Who books: the customer's `id`, or `ext:` followed by your `external_id`. Create the customer first with `PUT /customers/{id}`.</summary>
    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    /// <summary>Who comes, when it is not the customer who books, such as their son. The team sees the name on the booking, and the records the business asks for are that person's. The confirmation and the payment stay the customer's.</summary>
    [JsonPropertyName("attendee_name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AttendeeName { get; init; }

    [JsonPropertyName("service_id")]
    public required string ServiceId { get; init; }

    /// <summary>Where the business goes. Required when the service's `place` is `customer`, and not read for any other. The zones the business serves bind only what customers book on their own, so check them before booking.</summary>
    [JsonPropertyName("visit")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BookingCreateVisit? Visit { get; init; }

    /// <summary>When it starts, in ISO 8601. For a rental by dates, any time of the date it starts on, in the location's time zone: its hours are the rental's own.</summary>
    [JsonPropertyName("starts_at")]
    public required string StartsAt { get; init; }

    /// <summary>When it ends. Left out, the service's own duration decides. Not read when `stay_units` is sent. For a rental by dates, any time of the date it ends on: without `stay_unit`, the booking takes the cheapest of the periods it is sold by that goes exactly from one date to the other.</summary>
    [JsonPropertyName("ends_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? EndsAt { get; init; }

    /// <summary>How many periods of `stay_unit`, for a rental by dates (the service's `rental_terms`). Left out, they are counted from `starts_at` to `ends_at` and, without an end, it is the fewest the rental takes. Sent for anything else, the booking is refused.</summary>
    [JsonPropertyName("stay_units")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? StayUnits { get; init; }

    /// <summary>Which of the periods the rental is sold by: the `unit` of its `rental_terms` or of one in `other_rates`, at that one's price. Left out, it is the rental's own `unit`, or the cheapest that fits when only `ends_at` is sent. Any other, or one sent for a service not rented by dates, is refused. One of: "day", "night", "week", "half_month", "month".</summary>
    [JsonPropertyName("stay_unit")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StayUnit { get; init; }

    /// <summary>Who attends it. Required when the service needs a professional.</summary>
    [JsonPropertyName("professional_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ProfessionalId { get; init; }

    /// <summary>The unit it takes, for a service booked by unit. Left out, the first free one is given.</summary>
    [JsonPropertyName("resource_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ResourceId { get; init; }

    /// <summary>A discount code of the business. One that does not exist or no longer applies refuses the booking.</summary>
    [JsonPropertyName("discount_code")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DiscountCode { get; init; }

    /// <summary>How the customer pays ahead, one of the service's `payment_methods`. A booking with something to pay ahead (the service's `prepayment`, or the deposit the business asks of a customer who missed or moved bookings) then waits as `pending_payment`, and the customer gets the payment request on WhatsApp; one with nothing to pay ahead is confirmed, at that way's price. Left out, the customer pays at the place and the booking is confirmed, but only when nothing has to be paid ahead: a booking that has to be is refused with `booking.rejected`, so leaving this out never skips a prepayment. Where the location takes no payment ahead (the service's `payment_methods` is empty), such a booking is made as `pending_payment` and waits for its payment, which `GET /payments` lists, to be confirmed with `POST /payments/{id}/confirm`. One of: "online", "online_transfer", "bank_transfer".</summary>
    [JsonPropertyName("payment_method")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PaymentMethod { get; init; }

    /// <summary>For a system the team operates, such as the front desk's: `true` books as the team would in the panel. The minimum notice, the booking window and the records the business requires before booking, which bind only what customers book on their own, are not applied; the deposit asked of a customer who missed or moved bookings is not asked; and `payment_method` can be left out of a booking whose service has a `prepayment`: the customer pays at the place, and the booking waits as `pending_payment` until its payment, which `GET /payments` lists, is confirmed with `POST /payments/{id}/confirm`, as when the team picks paying at the place. The panel has no way to confirm such a booking unpaid, so neither does this. Left out, `false`.</summary>
    [JsonPropertyName("override_rules")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? OverrideRules { get; init; }
}

public sealed record BookingGroupRejectedItem
{
    /// <summary>The position of the booking in `items`, from 0.</summary>
    [JsonPropertyName("index")]
    public required long Index { get; init; }

    /// <summary>Why it was not made, in the workspace's language.</summary>
    [JsonPropertyName("detail")]
    public required string Detail { get; init; }
}

/// <summary>Several bookings made in one request.</summary>
public sealed record BookingGroup
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    /// <summary>The bookings made, in the order they were sent.</summary>
    [JsonPropertyName("bookings")]
    public required IReadOnlyList<Booking> Bookings { get; init; }

    /// <summary>The bookings that were not made while others of the group were: one that lost its time to someone else just then, or that a rule checked only when it is made refused (its discount code, its payment ahead). The answer is still a 200. Empty almost always.</summary>
    [JsonPropertyName("rejected")]
    public required IReadOnlyList<BookingGroupRejectedItem> Rejected { get; init; }
}

public sealed record BookingGroupCreate
{
    /// <summary>The bookings to make, each as `POST /bookings` takes it, for one customer or several.</summary>
    [JsonPropertyName("items")]
    public required IReadOnlyList<BookingCreate> Items { get; init; }
}

public sealed record BookingList : IPage<Booking>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Booking> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

/// <summary>What was collected. Left out, it is everything the booking still owes.</summary>
public sealed record BookingPaymentAmount
{
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
}

public sealed record BookingPayment
{
    /// <summary>How the customer paid. One of: "cash", "bank_transfer", "card", "other".</summary>
    [JsonPropertyName("method")]
    public required string Method { get; init; }

    /// <summary>What was collected. Left out, it is everything the booking still owes.</summary>
    [JsonPropertyName("amount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BookingPaymentAmount? Amount { get; init; }

    /// <summary>Your id for the payment. Sending the same one again records nothing new, so a retry is safe.</summary>
    [JsonPropertyName("external_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExternalId { get; init; }

    [JsonPropertyName("note")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Note { get; init; }

    /// <summary>Whether the customer gets the receipt on WhatsApp. Left out, the business's own rule decides.</summary>
    [JsonPropertyName("notify_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyCustomer { get; init; }
}

public sealed record BookingRepeatDatesItem
{
    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("starts_at")]
    public required string StartsAt { get; init; }

    /// <summary>`booked` carries its `booking`; `unavailable` was not booked, and `detail` says why. One of: "booked", "unavailable".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    [JsonPropertyName("booking")]
    public required Booking? Booking { get; init; }

    [JsonPropertyName("detail")]
    public required string? Detail { get; init; }
}

/// <summary>A booking repeated on other dates, date by date.</summary>
public sealed record BookingRepeat
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    /// <summary>The booking repeated.</summary>
    [JsonPropertyName("booking_id")]
    public required string BookingId { get; init; }

    /// <summary>Each date asked for, in order.</summary>
    [JsonPropertyName("dates")]
    public required IReadOnlyList<BookingRepeatDatesItem> Dates { get; init; }
}

public sealed record BookingRepeatCreate
{
    /// <summary>For a series: how often it comes back after the booking, always at the same local time. `week` and `two_weeks` keep its weekday; `month` its day of the month, or the last one of a shorter month. Send it with `count`, or send `starts_at` instead. One of: "week", "two_weeks", "month".</summary>
    [JsonPropertyName("every")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Every { get; init; }

    /// <summary>With `every`: how many bookings to add, the one that is repeated aside. Dates that already passed are skipped, so an old booking repeats from the next date on.</summary>
    [JsonPropertyName("count")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? Count { get; init; }

    /// <summary>To book it again at times of your choice, in ISO 8601: one to duplicate the booking, several for dates with no fixed interval. Send it instead of `every` and `count`.</summary>
    [JsonPropertyName("starts_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? StartsAt { get; init; }

    /// <summary>Who attends the copies. Left out, the same person.</summary>
    [JsonPropertyName("professional_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ProfessionalId { get; init; }

    /// <summary>The unit the copies take. Left out, the same one when the customer chooses the unit of that service, or the first free one when they do not.</summary>
    [JsonPropertyName("resource_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ResourceId { get; init; }

    /// <summary>For a system the team operates: `true` books as the team would in the panel, as in `POST /bookings`. The minimum notice, the booking window and the records the business requires are not applied. Left out, `false`.</summary>
    [JsonPropertyName("override_rules")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? OverrideRules { get; init; }

    /// <summary>What to do with a date that cannot be booked. Left out or `false`, none is booked and the error's `issues` say which dates and why; `true` books the others and marks that one `unavailable`.</summary>
    [JsonPropertyName("skip_unavailable")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? SkipUnavailable { get; init; }

    /// <summary>How the customer pays each copy ahead, as in `POST /bookings`: each one with something to pay ahead waits as `pending_payment` with a payment request of its own. One of: "online", "online_transfer", "bank_transfer".</summary>
    [JsonPropertyName("payment_method")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PaymentMethod { get; init; }

    /// <summary>Your own id for the repetition. Each booking gets it as its `external_id`, followed by `:` and its local start (`SERIE-12:2026-12-08T12:00`), so sending the same dates again answers with the bookings already made.</summary>
    [JsonPropertyName("external_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExternalId { get; init; }
}

public sealed record BookingRepeatPreviewDatesItem
{
    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("starts_at")]
    public required string StartsAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("ends_at")]
    public required string EndsAt { get; init; }

    /// <summary>Whether the booking can be repeated then.</summary>
    [JsonPropertyName("available")]
    public required bool Available { get; init; }

    /// <summary>Why it cannot: the time is taken, outside the hours or beyond what customers may book. Null when it can.</summary>
    [JsonPropertyName("detail")]
    public required string? Detail { get; init; }
}

/// <summary>The dates a booking can be repeated on. Nothing is booked.</summary>
public sealed record BookingRepeatPreview
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    /// <summary>The booking repeated.</summary>
    [JsonPropertyName("booking_id")]
    public required string BookingId { get; init; }

    /// <summary>Each date asked for, in order.</summary>
    [JsonPropertyName("dates")]
    public required IReadOnlyList<BookingRepeatPreviewDatesItem> Dates { get; init; }
}

public sealed record BookingRepeatPreviewCreate
{
    /// <summary>For a series: how often it comes back after the booking, always at the same local time. `week` and `two_weeks` keep its weekday; `month` its day of the month, or the last one of a shorter month. Send it with `count`, or send `starts_at` instead. One of: "week", "two_weeks", "month".</summary>
    [JsonPropertyName("every")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Every { get; init; }

    /// <summary>With `every`: how many bookings to add, the one that is repeated aside. Dates that already passed are skipped, so an old booking repeats from the next date on.</summary>
    [JsonPropertyName("count")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? Count { get; init; }

    /// <summary>To book it again at times of your choice, in ISO 8601: one to duplicate the booking, several for dates with no fixed interval. Send it instead of `every` and `count`.</summary>
    [JsonPropertyName("starts_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? StartsAt { get; init; }

    /// <summary>Who attends the copies. Left out, the same person.</summary>
    [JsonPropertyName("professional_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ProfessionalId { get; init; }

    /// <summary>The unit the copies take. Left out, the same one when the customer chooses the unit of that service, or the first free one when they do not.</summary>
    [JsonPropertyName("resource_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ResourceId { get; init; }

    /// <summary>For a system the team operates: `true` books as the team would in the panel, as in `POST /bookings`. The minimum notice, the booking window and the records the business requires are not applied. Left out, `false`.</summary>
    [JsonPropertyName("override_rules")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? OverrideRules { get; init; }
}

public sealed record BookingReschedule
{
    /// <summary>When it starts now, in ISO 8601. The booking keeps its length. A rental by dates moves to that date, in the location's time zone, and keeps its hours too.</summary>
    [JsonPropertyName("starts_at")]
    public required string StartsAt { get; init; }

    /// <summary>Who attends it now. Left out, the same person.</summary>
    [JsonPropertyName("professional_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ProfessionalId { get; init; }

    /// <summary>The unit it takes now. Left out, the same one.</summary>
    [JsonPropertyName("resource_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ResourceId { get; init; }

    /// <summary>Whether the customer is told on WhatsApp. Left out, they are.</summary>
    [JsonPropertyName("notify_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyCustomer { get; init; }
}

public sealed record BookingSettingsOpeningHoursItem
{
    /// <summary>The day of the week, from 0 (Sunday) to 6 (Saturday).</summary>
    [JsonPropertyName("day_of_week")]
    public required long DayOfWeek { get; init; }

    /// <summary>When it opens, as `HH:MM` in the location's time zone.</summary>
    [JsonPropertyName("start_time")]
    public required string StartTime { get; init; }

    /// <summary>When it closes, as `HH:MM` in the location's time zone.</summary>
    [JsonPropertyName("end_time")]
    public required string EndTime { get; init; }
}

/// <summary>The rules a location takes bookings by. Free times and new bookings already follow them.</summary>
public sealed record BookingSettings
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>The location's time zone, which its hours are read in.</summary>
    [JsonPropertyName("timezone")]
    public required string Timezone { get; init; }

    /// <summary>When the location is usually open each week. An hours change (`GET /hours-changes`) replaces it on its dates. A professional or a unit with hours of their own follows those instead, kept inside an hours change of the location on its dates.</summary>
    [JsonPropertyName("opening_hours")]
    public required IReadOnlyList<BookingSettingsOpeningHoursItem> OpeningHours { get; init; }

    /// <summary>How many days ahead a booking can be made: today and this many days after it. Null: no limit.</summary>
    [JsonPropertyName("booking_window_days")]
    public required long? BookingWindowDays { get; init; }

    /// <summary>How long before it starts a time can still be booked. 0: any time that has not passed.</summary>
    [JsonPropertyName("min_notice_minutes")]
    public required long MinNoticeMinutes { get; init; }

    /// <summary>Whether a time the customer picks in the chat waits for their confirmation before it is booked. A booking made through the API is booked at once.</summary>
    [JsonPropertyName("confirmation_required")]
    public required bool ConfirmationRequired { get; init; }

    /// <summary>How many bookings of services without a professional or a unit may overlap at the location.</summary>
    [JsonPropertyName("concurrent_limit")]
    public required long ConcurrentLimit { get; init; }
}

/// <summary>A shift of the counter's till, from the cash it opened with to the cash counted at its close.</summary>
public sealed record CashShift
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>`open` while the till is taking money, `closed` once its cash was counted. One of: "open", "closed".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("opened_at")]
    public required string OpenedAt { get; init; }

    /// <summary>Who opened the till, by their name in the workspace.</summary>
    [JsonPropertyName("opened_by")]
    public required string? OpenedBy { get; init; }

    [JsonPropertyName("closed_at")]
    public required string? ClosedAt { get; init; }

    [JsonPropertyName("closed_by")]
    public required string? ClosedBy { get; init; }

    /// <summary>The cash the till started with.</summary>
    [JsonPropertyName("opening_cash")]
    public required Money OpeningCash { get; init; }

    /// <summary>What the location was paid during the shift, one per thing paid: the counter's sales and charges, and the fees, bookings or classes recorded in cash, by card or otherwise, from the panel or through this API. A transfer recorded outside the counter is not in it: it is in the bank, not the drawer.</summary>
    [JsonPropertyName("sales_count")]
    public required long SalesCount { get; init; }

    /// <summary>What those payments took, every way of paying together.</summary>
    [JsonPropertyName("sales_total")]
    public required Money SalesTotal { get; init; }

    /// <summary>The cash there should be: opening cash, cash taken and cash added, less cash taken out. While open, as it is now.</summary>
    [JsonPropertyName("expected_cash")]
    public required Money ExpectedCash { get; init; }

    /// <summary>The cash counted when the till was closed.</summary>
    [JsonPropertyName("counted_cash")]
    public required Money? CountedCash { get; init; }

    /// <summary>Counted less expected: above zero there was more cash than there should be, below zero less.</summary>
    [JsonPropertyName("difference")]
    public required Money? Difference { get; init; }

    /// <summary>What the team wrote when closing, such as why cash was missing.</summary>
    [JsonPropertyName("notes")]
    public required string? Notes { get; init; }
}

public sealed record CashShiftDetailByMethodItem
{
    /// <summary>One of: "cash", "bank_transfer", "card", "other", "mercado_pago", "cresium", "stripe".</summary>
    [JsonPropertyName("method")]
    public required string Method { get; init; }

    [JsonPropertyName("amount")]
    public required Money Amount { get; init; }
}

public sealed record CashShiftDetailByOriginItem
{
    /// <summary>What was paid: `sale` a counter sale, `order` an order placed elsewhere, `appointment` a booking, `rental` a rented resource, `class` a class, `membership` a membership fee, `other` a payment asked for on its own. One of: "sale", "order", "appointment", "rental", "class", "membership", "other".</summary>
    [JsonPropertyName("origin")]
    public required string Origin { get; init; }

    [JsonPropertyName("amount")]
    public required Money Amount { get; init; }

    /// <summary>How many things were paid.</summary>
    [JsonPropertyName("count")]
    public required long Count { get; init; }
}

public sealed record CashShiftDetailMovementsItem
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>One of: "in", "out".</summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    [JsonPropertyName("amount")]
    public required Money Amount { get; init; }

    [JsonPropertyName("reason")]
    public required string Reason { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }
}

/// <summary>A till shift with what it took by each way of paying and by what it paid, and the cash moved by hand.</summary>
public sealed record CashShiftDetail
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>`open` while the till is taking money, `closed` once its cash was counted. One of: "open", "closed".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("opened_at")]
    public required string OpenedAt { get; init; }

    /// <summary>Who opened the till, by their name in the workspace.</summary>
    [JsonPropertyName("opened_by")]
    public required string? OpenedBy { get; init; }

    [JsonPropertyName("closed_at")]
    public required string? ClosedAt { get; init; }

    [JsonPropertyName("closed_by")]
    public required string? ClosedBy { get; init; }

    /// <summary>The cash the till started with.</summary>
    [JsonPropertyName("opening_cash")]
    public required Money OpeningCash { get; init; }

    /// <summary>What the location was paid during the shift, one per thing paid: the counter's sales and charges, and the fees, bookings or classes recorded in cash, by card or otherwise, from the panel or through this API. A transfer recorded outside the counter is not in it: it is in the bank, not the drawer.</summary>
    [JsonPropertyName("sales_count")]
    public required long SalesCount { get; init; }

    /// <summary>What those payments took, every way of paying together.</summary>
    [JsonPropertyName("sales_total")]
    public required Money SalesTotal { get; init; }

    /// <summary>The cash there should be: opening cash, cash taken and cash added, less cash taken out. While open, as it is now.</summary>
    [JsonPropertyName("expected_cash")]
    public required Money ExpectedCash { get; init; }

    /// <summary>The cash counted when the till was closed.</summary>
    [JsonPropertyName("counted_cash")]
    public required Money? CountedCash { get; init; }

    /// <summary>Counted less expected: above zero there was more cash than there should be, below zero less.</summary>
    [JsonPropertyName("difference")]
    public required Money? Difference { get; init; }

    /// <summary>What the team wrote when closing, such as why cash was missing.</summary>
    [JsonPropertyName("notes")]
    public required string? Notes { get; init; }

    /// <summary>What the shift took by each way of paying: as it was counted once closed, as it is now while open. `mercado_pago`, `cresium` and `stripe` are payments the buyer made live on screen through the business's Mercado Pago, Cresium or Stripe account (QR, checkout link, CVU transfer); they never count as cash in the drawer.</summary>
    [JsonPropertyName("by_method")]
    public required IReadOnlyList<CashShiftDetailByMethodItem> ByMethod { get; init; }

    /// <summary>What the shift took by what it paid: as it was counted once closed, as it is now while open.</summary>
    [JsonPropertyName("by_origin")]
    public required IReadOnlyList<CashShiftDetailByOriginItem> ByOrigin { get; init; }

    /// <summary>Cash the team added by hand.</summary>
    [JsonPropertyName("cash_in")]
    public required Money CashIn { get; init; }

    /// <summary>Cash the team took out by hand.</summary>
    [JsonPropertyName("cash_out")]
    public required Money CashOut { get; init; }

    /// <summary>Cash added or taken out by hand, newest first.</summary>
    [JsonPropertyName("movements")]
    public required IReadOnlyList<CashShiftDetailMovementsItem> Movements { get; init; }
}

public sealed record CashShiftList : IPage<CashShift>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<CashShift> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

/// <summary>A group of products in a location's catalog.</summary>
public sealed record Category
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("description")]
    public required string? Description { get; init; }

    /// <summary>Whether the catalog still lists it.</summary>
    [JsonPropertyName("active")]
    public required bool Active { get; init; }

    /// <summary>Where the business put it in the catalog, lowest first.</summary>
    [JsonPropertyName("position")]
    public required long Position { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }
}

public sealed record CategoryList : IPage<Category>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Category> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record CheckInCustomer
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    [JsonPropertyName("phone")]
    public required string? Phone { get; init; }
}

/// <summary>One entry of a customer to a location.</summary>
public sealed record CheckIn
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>`valid` came in with their membership; `override` was let in by the team though the door refused; `voided` was set aside and never counted. One of: "valid", "override", "voided".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    [JsonPropertyName("customer")]
    public required CheckInCustomer Customer { get; init; }

    /// <summary>The membership the visit counts on, when there is one.</summary>
    [JsonPropertyName("membership_id")]
    public required string? MembershipId { get; init; }

    [JsonPropertyName("access_check_id")]
    public required string? AccessCheckId { get; init; }

    [JsonPropertyName("override_reason")]
    public required string? OverrideReason { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("checked_in_at")]
    public required string CheckedInAt { get; init; }
}

public sealed record CheckInCreate
{
    /// <summary>The `id` of the access check that let them in.</summary>
    [JsonPropertyName("access_check_id")]
    public required string AccessCheckId { get; init; }

    /// <summary>Why someone the door refused is let in anyway. Required for a check that was not `allowed`; such a check-in spends no visit.</summary>
    [JsonPropertyName("override_reason")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OverrideReason { get; init; }
}

public sealed record CheckInList : IPage<CheckIn>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<CheckIn> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record ClassCancel
{
    /// <summary>Why it is cancelled. Everyone enrolled reads it.</summary>
    [JsonPropertyName("reason")]
    public required string Reason { get; init; }

    /// <summary>Whether everyone enrolled is told on WhatsApp. Left out, they are.</summary>
    [JsonPropertyName("notify_customers")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyCustomers { get; init; }

    /// <summary>Whether every member with a fixed slot in it keeps the class to make up another day. Left out, they do.</summary>
    [JsonPropertyName("makeups")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Makeups { get; init; }
}

public sealed record ClassList : IPage<ClassSession>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<ClassSession> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record ClassScheduleService
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record ClassScheduleProfessional
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

/// <summary>A class's weekly schedule: the days and time it runs. Its classes are written ahead from it, and members keep their fixed days on it.</summary>
public sealed record ClassSchedule
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    [JsonPropertyName("service")]
    public required ClassScheduleService Service { get; init; }

    [JsonPropertyName("professional")]
    public required ClassScheduleProfessional? Professional { get; init; }

    /// <summary>The days it runs, from 0 (Sunday) to 6 (Saturday).</summary>
    [JsonPropertyName("weekdays")]
    public required IReadOnlyList<long> Weekdays { get; init; }

    /// <summary>When it starts, as `HH:MM` in `timezone`.</summary>
    [JsonPropertyName("start_time")]
    public required string StartTime { get; init; }

    [JsonPropertyName("duration_minutes")]
    public required long DurationMinutes { get; init; }

    [JsonPropertyName("capacity")]
    public required long Capacity { get; init; }

    [JsonPropertyName("timezone")]
    public required string Timezone { get; init; }

    [JsonPropertyName("starts_on")]
    public required string StartsOn { get; init; }

    /// <summary>The last day it runs. Null while it has no end.</summary>
    [JsonPropertyName("ends_on")]
    public required string? EndsOn { get; init; }

    /// <summary>One of: "active", "ended".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>When its next class starts. Null when none is ahead.</summary>
    [JsonPropertyName("next_class_at")]
    public required string? NextClassAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }
}

public sealed record ClassScheduleList : IPage<ClassSchedule>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<ClassSchedule> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record ClassServiceScheduledPrice
{
    [JsonPropertyName("price")]
    public required Money Price { get; init; }

    /// <summary>The day it holds from, as `YYYY-MM-DD` in the location's time zone.</summary>
    [JsonPropertyName("effective_on")]
    public required string EffectiveOn { get; init; }
}

public sealed record ClassServiceProfessionalsItem
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

/// <summary>A group class of the catalog, with what a seat costs.</summary>
public sealed record ClassService
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>Other names customers use for it; the WhatsApp assistant understands them and its search finds it by them. Up to 8, 40 characters each.</summary>
    [JsonPropertyName("alternate_names")]
    public required IReadOnlyList<string> AlternateNames { get; init; }

    [JsonPropertyName("description")]
    public required string? Description { get; init; }

    [JsonPropertyName("duration_minutes")]
    public required long? DurationMinutes { get; init; }

    /// <summary>How many people a session takes, unless one says otherwise.</summary>
    [JsonPropertyName("capacity")]
    public required long? Capacity { get; init; }

    /// <summary>What a single class costs today.</summary>
    [JsonPropertyName("price")]
    public required Money Price { get; init; }

    /// <summary>What a trial class costs. Null when the class offers none.</summary>
    [JsonPropertyName("trial_price")]
    public required Money? TrialPrice { get; init; }

    /// <summary>The next list price the business scheduled, which a class for that day or later already costs. Null when none is scheduled.</summary>
    [JsonPropertyName("scheduled_price")]
    public required ClassServiceScheduledPrice? ScheduledPrice { get; init; }

    /// <summary>Whether a session must have someone assigned to give it.</summary>
    [JsonPropertyName("requires_professional")]
    public required bool RequiresProfessional { get; init; }

    /// <summary>Who can give the class.</summary>
    [JsonPropertyName("professionals")]
    public required IReadOnlyList<ClassServiceProfessionalsItem> Professionals { get; init; }

    /// <summary>Whether the business still offers it.</summary>
    [JsonPropertyName("active")]
    public required bool Active { get; init; }
}

public sealed record ClassServiceList : IPage<ClassService>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<ClassService> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

/// <summary>The class that is given, as the catalog names it.</summary>
public sealed record ClassSessionService
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record ClassSessionProfessional
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

/// <summary>How full the class is right now.</summary>
public sealed record ClassSessionSeats
{
    [JsonPropertyName("capacity")]
    public required long Capacity { get; init; }

    /// <summary>Seats nobody else can take: people enrolled, and seats members keep with their fixed schedule.</summary>
    [JsonPropertyName("taken")]
    public required long Taken { get; init; }

    /// <summary>People in line for a seat that frees up.</summary>
    [JsonPropertyName("waitlisted")]
    public required long Waitlisted { get; init; }

    /// <summary>Seats one more person can still take.</summary>
    [JsonPropertyName("available")]
    public required long Available { get; init; }
}

/// <summary>One session of a group class, on a date, with its seats.</summary>
public sealed record ClassSession
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>`scheduled` is on; `canceled` will not happen. One of: "scheduled", "canceled".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>The class that is given, as the catalog names it.</summary>
    [JsonPropertyName("service")]
    public required ClassSessionService Service { get; init; }

    /// <summary>Who gives it, when someone is assigned.</summary>
    [JsonPropertyName("professional")]
    public required ClassSessionProfessional? Professional { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("starts_at")]
    public required string StartsAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("ends_at")]
    public required string EndsAt { get; init; }

    /// <summary>The weekly schedule the class comes from (`GET /class-schedules`). Null for a class added on its own.</summary>
    [JsonPropertyName("schedule_id")]
    public required string? ScheduleId { get; init; }

    /// <summary>What one seat costs that day, taken as a single class (`kind: single`).</summary>
    [JsonPropertyName("price")]
    public required Money Price { get; init; }

    /// <summary>What a trial class costs, when the class offers one. Null when it does not.</summary>
    [JsonPropertyName("trial_price")]
    public required Money? TrialPrice { get; init; }

    /// <summary>How full the class is right now.</summary>
    [JsonPropertyName("seats")]
    public required ClassSessionSeats Seats { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }

    [JsonPropertyName("canceled_at")]
    public required string? CanceledAt { get; init; }
}

public sealed record ConversationCustomer
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    [JsonPropertyName("phone")]
    public required string? Phone { get; init; }
}

/// <summary>Who the business is talking to.</summary>
public sealed record ConversationContact
{
    /// <summary>How the panel names the chat: the name the business saved the contact under, else the customer's name, their WhatsApp profile name or their number.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>In E.164 format. Null when WhatsApp hides it.</summary>
    [JsonPropertyName("phone")]
    public required string? Phone { get; init; }
}

public sealed record ConversationHeldBy
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record ConversationResponsible
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record ConversationLabelsItem
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("color")]
    public required string Color { get; init; }
}

/// <summary>A contact's WhatsApp chat with the business as the panel's inbox lists it: who has it and whether it waits for a person. What was said is under its messages.</summary>
public sealed record Conversation
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>The customer the contact is. Null while they are not one yet.</summary>
    [JsonPropertyName("customer")]
    public required ConversationCustomer? Customer { get; init; }

    /// <summary>Who the business is talking to.</summary>
    [JsonPropertyName("contact")]
    public required ConversationContact Contact { get; init; }

    /// <summary>`automated` while the assistant answers, `handoff` once it is the team's (the assistant asked for a person, or someone took it), and `resolved` after the team closed it. A resolved conversation the customer writes to again is `automated` again. One of: "automated", "handoff", "resolved".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>Who answers the customer right now. `team` while a person holds the conversation, and always where the assistant is switched off. One of: "assistant", "team".</summary>
    [JsonPropertyName("handled_by")]
    public required string HandledBy { get; init; }

    /// <summary>The person of the team who took the conversation in the panel. Null when nobody did.</summary>
    [JsonPropertyName("held_by")]
    public required ConversationHeldBy? HeldBy { get; init; }

    /// <summary>Until when the assistant stays out of the conversation; it moves on with each reply of the team. Null when there is no hold.</summary>
    [JsonPropertyName("hold_until")]
    public required string? HoldUntil { get; init; }

    /// <summary>Why the conversation waits for a person nobody has taken yet: the customer `requested` one, a `failure` on our side, they tapped to `reschedule` or `cancel` while a person had the chat, or what they asked went `unanswered`. Null otherwise. One of: "requested", "failure", "reschedule", "cancel", "unanswered".</summary>
    [JsonPropertyName("handoff_reason")]
    public required string? HandoffReason { get; init; }

    /// <summary>Who follows the case until it is resolved. Unlike `held_by`, it does not end with the hold.</summary>
    [JsonPropertyName("responsible")]
    public required ConversationResponsible? Responsible { get; init; }

    /// <summary>The labels the team put on the contact.</summary>
    [JsonPropertyName("labels")]
    public required IReadOnlyList<ConversationLabelsItem> Labels { get; init; }

    /// <summary>How many of the customer's messages the person who created the API key has not read in the panel yet, up to 100. Null inside an event, which nobody in particular reads.</summary>
    [JsonPropertyName("unread")]
    public required long? Unread { get; init; }

    /// <summary>Whether the customer wrote in the last 24 hours. Only then does WhatsApp take a free-text message, so only then can one be sent here.</summary>
    [JsonPropertyName("service_window_open")]
    public required bool ServiceWindowOpen { get; init; }

    /// <summary>When that window closes. Null when it is closed.</summary>
    [JsonPropertyName("service_window_closes_at")]
    public required string? ServiceWindowClosesAt { get; init; }

    /// <summary>When the conversation last moved.</summary>
    [JsonPropertyName("last_message_at")]
    public required string LastMessageAt { get; init; }

    /// <summary>Who sent the last message, when it is known. One of: "customer", "assistant", "team".</summary>
    [JsonPropertyName("last_message_from")]
    public required string? LastMessageFrom { get; init; }
}

public sealed record ConversationList : IPage<Conversation>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Conversation> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record CustomerDocument
{
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    [JsonPropertyName("number")]
    public required string Number { get; init; }
}

/// <summary>Someone the business serves.</summary>
public sealed record Customer
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    /// <summary>Your own id for the customer. Unique in the workspace. Use it to address the customer as `ext:&lt;external_id&gt;`.</summary>
    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    /// <summary>In E.164 format.</summary>
    [JsonPropertyName("phone")]
    public required string? Phone { get; init; }

    [JsonPropertyName("email")]
    public required string? Email { get; init; }

    /// <summary>The customer's identity document, when known.</summary>
    [JsonPropertyName("document")]
    public required CustomerDocument? Document { get; init; }

    [JsonPropertyName("default_address")]
    public required string? DefaultAddress { get; init; }

    /// <summary>Whether the customer asked to stop receiving automated WhatsApp messages.</summary>
    [JsonPropertyName("whatsapp_opted_out")]
    public required bool WhatsappOptedOut { get; init; }

    /// <summary>Where the customer came from: they wrote on WhatsApp, the team added them in the panel (`dashboard`) or at the counter for a delivery, a spreadsheet import, this API, or Wonkka itself. One of: "whatsapp", "dashboard", "counter", "import", "api", "system".</summary>
    [JsonPropertyName("source")]
    public required string Source { get; init; }

    /// <summary>Whether the customer can still take a trial class (`kind: trial`), where a class offers one: they have not taken theirs and were never a member.</summary>
    [JsonPropertyName("trial_class_available")]
    public required bool TrialClassAvailable { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }
}

public sealed record CustomerInsightsUnpaid
{
    /// <summary>How many past operations are still owed.</summary>
    [JsonPropertyName("count")]
    public required long Count { get; init; }

    [JsonPropertyName("total")]
    public required Money Total { get; init; }
}

/// <summary>What a location knows about a customer from their history, as the panel's customer sheet shows it.</summary>
public sealed record CustomerInsights
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    /// <summary>The location these figures were counted at.</summary>
    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>Where the customer stands: `first_visit` has not come yet, `new` came a few times, `regular` keeps coming, and `lapsed` has been away for longer than they usually are. One of: "first_visit", "new", "regular", "lapsed".</summary>
    [JsonPropertyName("segment")]
    public required string Segment { get; init; }

    /// <summary>Whether Wonkka's automatic WhatsApp messages reach the customer at this location: `reachable`; `no_phone`; `opted_out`, they asked not to be written to; `not_allowed`, the business limited who the assistant talks to and they are left out; `automations_off`, the assistant is switched off. One of: "reachable", "no_phone", "opted_out", "not_allowed", "automations_off".</summary>
    [JsonPropertyName("whatsapp_status")]
    public required string WhatsappStatus { get; init; }

    /// <summary>Bookings, rentals and classes that already started and the customer kept.</summary>
    [JsonPropertyName("visits")]
    public required long Visits { get; init; }

    /// <summary>Visits the customer was marked absent from.</summary>
    [JsonPropertyName("no_shows")]
    public required long NoShows { get; init; }

    /// <summary>Bookings and classes that were cancelled, by anyone.</summary>
    [JsonPropertyName("canceled")]
    public required long Canceled { get; init; }

    /// <summary>The share of started visits the customer came to, from 0 to 1. Null before any.</summary>
    [JsonPropertyName("attendance_rate")]
    public required double? AttendanceRate { get; init; }

    /// <summary>What the customer paid the location so far.</summary>
    [JsonPropertyName("spent")]
    public required Money Spent { get; init; }

    /// <summary>Past operations with a price and no payment recorded. Null when nothing is owed, or the location does not record payments.</summary>
    [JsonPropertyName("unpaid")]
    public required CustomerInsightsUnpaid? Unpaid { get; init; }

    [JsonPropertyName("first_visit_at")]
    public required string? FirstVisitAt { get; init; }

    [JsonPropertyName("last_visit_at")]
    public required string? LastVisitAt { get; init; }

    /// <summary>When their next booking, rental or class starts. Null when none is ahead.</summary>
    [JsonPropertyName("next_visit_at")]
    public required string? NextVisitAt { get; init; }

    /// <summary>Null until the customer came at least twice.</summary>
    [JsonPropertyName("average_days_between_visits")]
    public required double? AverageDaysBetweenVisits { get; init; }
}

public sealed record CustomerList : IPage<Customer>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Customer> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record CustomerLoyaltyCardsItemRewardsItem
{
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>`reserved` is held by a purchase waiting for its payment; `voided` was taken back by the business. One of: "available", "reserved", "redeemed", "expired", "voided".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    [JsonPropertyName("expires_at")]
    public required string? ExpiresAt { get; init; }
}

public sealed record CustomerLoyaltyCardsItem
{
    [JsonPropertyName("program_id")]
    public required string ProgramId { get; init; }

    [JsonPropertyName("program_name")]
    public required string ProgramName { get; init; }

    [JsonPropertyName("stamps")]
    public required long Stamps { get; init; }

    [JsonPropertyName("stamps_required")]
    public required long StampsRequired { get; init; }

    /// <summary>Its rewards: each is a personal discount code, good at any checkout that takes a code (`discount_code` when quoting or creating an order).</summary>
    [JsonPropertyName("rewards")]
    public required IReadOnlyList<CustomerLoyaltyCardsItemRewardsItem> Rewards { get; init; }
}

public sealed record CustomerLoyalty
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    [JsonPropertyName("cards")]
    public required IReadOnlyList<CustomerLoyaltyCardsItem> Cards { get; init; }
}

/// <summary>What the team keeps written about a customer. Private to the team: never shown to the customer or to the assistant.</summary>
public sealed record CustomerNotes
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    /// <summary>Null when the team keeps none.</summary>
    [JsonPropertyName("notes")]
    public required string? Notes { get; init; }
}

public sealed record CustomerNotesWrite
{
    /// <summary>The notes as they should read from now on: they replace what was there. `null` or an empty text clears them.</summary>
    [JsonPropertyName("notes")]
    public required string? Notes { get; init; }
}

/// <summary>Whose it is. Their name and phone are read from `GET /customers/{id}`, with its own scope.</summary>
public sealed record CustomerRecordCustomer
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }
}

/// <summary>The record type.</summary>
public sealed record CustomerRecordType
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>What the business calls it. Null when the type is `restricted`.</summary>
    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    /// <summary>Whether only some of the team may read its records. Its name then stays out of the API.</summary>
    [JsonPropertyName("restricted")]
    public required bool Restricted { get; init; }
}

/// <summary>That a customer has a record: which, from when and until when. What it says, its files and its signature are never part of the API.</summary>
public sealed record CustomerRecord
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>Whose it is. Their name and phone are read from `GET /customers/{id}`, with its own scope.</summary>
    [JsonPropertyName("customer")]
    public required CustomerRecordCustomer Customer { get; init; }

    /// <summary>Who it is about, when it is someone the customer books for, such as their son. Null: the customer themselves.</summary>
    [JsonPropertyName("attendee_name")]
    public required string? AttendeeName { get; init; }

    /// <summary>The record type.</summary>
    [JsonPropertyName("type")]
    public required CustomerRecordType Type { get; init; }

    /// <summary>The visit it was written for, when there is one.</summary>
    [JsonPropertyName("booking_id")]
    public required string? BookingId { get; init; }

    /// <summary>One of: "valid", "expiring", "expired".</summary>
    [JsonPropertyName("standing")]
    public required string Standing { get; init; }

    /// <summary>Whether it was signed. A signed record never changes.</summary>
    [JsonPropertyName("signed")]
    public required bool Signed { get; init; }

    /// <summary>Whether the customer filled it in from a link.</summary>
    [JsonPropertyName("filled_by_customer")]
    public required bool FilledByCustomer { get; init; }

    /// <summary>The date on the record.</summary>
    [JsonPropertyName("recorded_at")]
    public required string RecordedAt { get; init; }

    /// <summary>When it stops being valid. Null: never.</summary>
    [JsonPropertyName("expires_at")]
    public required string? ExpiresAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }
}

public sealed record CustomerRecordList : IPage<CustomerRecord>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<CustomerRecord> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

/// <summary>The record type.</summary>
public sealed record CustomerRecordStandingTypesItemType
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>What the business calls it. Null when the type is `restricted`.</summary>
    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    /// <summary>Whether only some of the team may read its records. Its name then stays out of the API.</summary>
    [JsonPropertyName("restricted")]
    public required bool Restricted { get; init; }
}

public sealed record CustomerRecordStandingTypesItemOpenRequest
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("expires_at")]
    public required string ExpiresAt { get; init; }
}

public sealed record CustomerRecordStandingTypesItem
{
    /// <summary>The record type.</summary>
    [JsonPropertyName("type")]
    public required CustomerRecordStandingTypesItemType Type { get; init; }

    /// <summary>Whether a booking or the door asks for it.</summary>
    [JsonPropertyName("required")]
    public required bool Required { get; init; }

    /// <summary>`missing`: never given. `valid`. `expiring`: valid, with 15 days or less left. `expired`. Null for a type written on each visit, which nobody owes. One of: "missing", "valid", "expiring", "expired".</summary>
    [JsonPropertyName("standing")]
    public required string? Standing { get; init; }

    /// <summary>When the one that lasts longest stops being valid, or stopped. Null when there is none or it never expires.</summary>
    [JsonPropertyName("expires_at")]
    public required string? ExpiresAt { get; init; }

    /// <summary>The link the customer has and did not answer yet, if any. `POST /record-requests` gives its `url` again.</summary>
    [JsonPropertyName("open_request")]
    public required CustomerRecordStandingTypesItemOpenRequest? OpenRequest { get; init; }
}

/// <summary>How a customer stands with each record the business keeps.</summary>
public sealed record CustomerRecordStanding
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    /// <summary>Who it is about, when it is someone the customer books for, such as their son. Null: the customer themselves.</summary>
    [JsonPropertyName("attendee_name")]
    public required string? AttendeeName { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    [JsonPropertyName("types")]
    public required IReadOnlyList<CustomerRecordStandingTypesItem> Types { get; init; }
}

public sealed record CustomerWriteDocument
{
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; init; }

    [JsonPropertyName("number")]
    public required string Number { get; init; }
}

public sealed record CustomerWrite
{
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Name { get; init; }

    /// <summary>In E.164 format.</summary>
    [JsonPropertyName("phone")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Phone { get; init; }

    [JsonPropertyName("email")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Email { get; init; }

    [JsonPropertyName("document")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<CustomerWriteDocument?> Document { get; init; }

    [JsonPropertyName("default_address")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> DefaultAddress { get; init; }

    /// <summary>Send `true` to record that the customer asked not to be written to: Wonkka stops its automatic WhatsApp messages to them. It cannot be cleared here: writing again is the customer's own decision.</summary>
    [JsonPropertyName("whatsapp_opted_out")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? WhatsappOptedOut { get; init; }
}

public sealed record DeliveryOptionsZonesItem
{
    /// <summary>Send it as `fulfillment.delivery_zone_id`.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>The zone's own delivery fee. Null when it has none and the general fee applies.</summary>
    [JsonPropertyName("fee")]
    public required Money? Fee { get; init; }
}

public sealed record DeliveryOptionsSlotsItem
{
    /// <summary>Send it as `fulfillment.delivery_slot_id`.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("starts_at")]
    public required string StartsAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("ends_at")]
    public required string EndsAt { get; init; }

    /// <summary>What a delivery in it costs, for the zone asked about. Null when the slot does not go to that zone.</summary>
    [JsonPropertyName("fee")]
    public required Money? Fee { get; init; }

    /// <summary>Deliveries it takes that day. Null is no limit.</summary>
    [JsonPropertyName("capacity")]
    public required long? Capacity { get; init; }

    /// <summary>Deliveries already in it.</summary>
    [JsonPropertyName("booked")]
    public required long Booked { get; init; }

    /// <summary>`open` takes the order. `full` reached its limit. `over` already ended. `closed`: the business is closed then. `not_here`: it does not go to that zone. `closed_for_orders`: too close to its start. One of: "open", "full", "over", "closed", "not_here", "closed_for_orders".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }
}

/// <summary>Where and when a location delivers.</summary>
public sealed record DeliveryOptions
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>The day the slots are read for. Null when the business has no delivery slots.</summary>
    [JsonPropertyName("date")]
    public required string? Date { get; init; }

    /// <summary>The location's time zone, which `date` is read in.</summary>
    [JsonPropertyName("timezone")]
    public required string Timezone { get; init; }

    /// <summary>The zones the business delivers to. Empty when it drew none.</summary>
    [JsonPropertyName("zones")]
    public required IReadOnlyList<DeliveryOptionsZonesItem> Zones { get; init; }

    /// <summary>The delivery slots that run that day, earliest first. Empty when the business delivers at any time.</summary>
    [JsonPropertyName("slots")]
    public required IReadOnlyList<DeliveryOptionsSlotsItem> Slots { get; init; }
}

public sealed record DiningSettingsCover
{
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("price")]
    public required Money Price { get; init; }

    [JsonPropertyName("note")]
    public required string? Note { get; init; }
}

public sealed record DiningSettingsTips
{
    /// <summary>Whether a tip is suggested when a table is charged.</summary>
    [JsonPropertyName("suggested")]
    public required bool Suggested { get; init; }

    /// <summary>The percentages suggested, none of them chosen.</summary>
    [JsonPropertyName("percents")]
    public required IReadOnlyList<long> Percents { get; init; }

    /// <summary>The least a tip must be, where the country's law sets one: a payment with less is refused. Null elsewhere.</summary>
    [JsonPropertyName("minimum_percent")]
    public required long? MinimumPercent { get; init; }
}

public sealed record DiningSettingsKitchen
{
    [JsonPropertyName("open")]
    public required bool Open { get; init; }

    /// <summary>When it stops taking orders, or takes them again. Null when that is not known.</summary>
    [JsonPropertyName("changes_at")]
    public required string? ChangesAt { get; init; }
}

public sealed record DiningSettingsWaitersItem
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record DiningSettingsAreasItem
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("outdoors")]
    public required bool Outdoors { get; init; }

    [JsonPropertyName("covered")]
    public required bool Covered { get; init; }

    [JsonPropertyName("heated")]
    public required bool Heated { get; init; }

    /// <summary>Whether a customer may ask to sit there.</summary>
    [JsonPropertyName("bookable")]
    public required bool Bookable { get; init; }
}

public sealed record DiningSettingsReservations
{
    /// <summary>Whether customers can reserve a table.</summary>
    [JsonPropertyName("enabled")]
    public required bool Enabled { get; init; }

    /// <summary>How long a table is kept for whoever reserved it.</summary>
    [JsonPropertyName("duration_minutes")]
    public required long DurationMinutes { get; init; }

    /// <summary>The largest group that reserves on its own; the team arranges a bigger one.</summary>
    [JsonPropertyName("max_guests")]
    public required long MaxGuests { get; init; }

    /// <summary>How long before it a time can still be reserved.</summary>
    [JsonPropertyName("notice_minutes")]
    public required long NoticeMinutes { get; init; }

    /// <summary>How many days ahead a table can be reserved.</summary>
    [JsonPropertyName("days_ahead")]
    public required long DaysAhead { get; init; }

    /// <summary>What the business asks per person to keep a table, taken off the bill. Null when it asks nothing.</summary>
    [JsonPropertyName("deposit_per_guest")]
    public required Money? DepositPerGuest { get; init; }

    /// <summary>A customer who cancels this many hours before gets the deposit back. Null: it is not returned.</summary>
    [JsonPropertyName("refund_hours")]
    public required long? RefundHours { get; init; }
}

/// <summary>How a location's dining room works.</summary>
public sealed record DiningSettings
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>The location's time zone, which its hours are read in.</summary>
    [JsonPropertyName("timezone")]
    public required string Timezone { get; init; }

    /// <summary>What each person who pays it is charged with a table's first order. Null when none is charged. Wonkka adds it by itself: never send it as an item.</summary>
    [JsonPropertyName("cover")]
    public required DiningSettingsCover? Cover { get; init; }

    /// <summary>Whether an order a diner sends from the table's QR is paid before it goes to the kitchen.</summary>
    [JsonPropertyName("pay_ahead")]
    public required bool PayAhead { get; init; }

    [JsonPropertyName("tips")]
    public required DiningSettingsTips Tips { get; init; }

    /// <summary>Whether the kitchen takes orders now. Null when it keeps no hours of its own.</summary>
    [JsonPropertyName("kitchen")]
    public required DiningSettingsKitchen? Kitchen { get; init; }

    /// <summary>Who serves tables, for a bill and its tips.</summary>
    [JsonPropertyName("waiters")]
    public required IReadOnlyList<DiningSettingsWaitersItem> Waiters { get; init; }

    /// <summary>The parts of the room with tables.</summary>
    [JsonPropertyName("areas")]
    public required IReadOnlyList<DiningSettingsAreasItem> Areas { get; init; }

    [JsonPropertyName("reservations")]
    public required DiningSettingsReservations Reservations { get; init; }
}

public sealed record DiningTableFloor
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record DiningTableArea
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

/// <summary>A table of the dining room.</summary>
public sealed record DiningTable
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>Its name or number, as the team and its QR say it.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>How many people it sits.</summary>
    [JsonPropertyName("seats")]
    public required long Seats { get; init; }

    [JsonPropertyName("floor")]
    public required DiningTableFloor Floor { get; init; }

    /// <summary>The part of the room it is in: a zone, the bar, or its floor when it is in none. Null when nothing says.</summary>
    [JsonPropertyName("area")]
    public required DiningTableArea? Area { get; init; }

    /// <summary>What it needs now, the most urgent first: `new_order` has an order nobody accepted, `calling` asked for someone, `bill_requested` asked for the bill, `ready` has dishes to bring, `taken` is in use and needs nothing, and `free` has no open bill. One of: "free", "taken", "new_order", "calling", "bill_requested", "ready".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>Its open bill. Null while it is free.</summary>
    [JsonPropertyName("bill_id")]
    public required string? BillId { get; init; }

    /// <summary>The next reservation the team gave this table, when it is within three hours.</summary>
    [JsonPropertyName("next_reservation_id")]
    public required string? NextReservationId { get; init; }

    /// <summary>The digital menu for this table, which its QR opens: an order sent from it goes on the table's bill. Null when the business has no site.</summary>
    [JsonPropertyName("menu_url")]
    public required string? MenuUrl { get; init; }
}

public sealed record DiningTableList : IPage<DiningTable>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<DiningTable> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record DiscountCodeDiscount
{
    /// <summary>One of: "percentage", "fixed".</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>The share taken off, for `percentage`: 10 is 10%.</summary>
    [JsonPropertyName("percent")]
    public required double? Percent { get; init; }

    /// <summary>The amount taken off the order, for `fixed`.</summary>
    [JsonPropertyName("amount")]
    public required Money? Amount { get; init; }
}

/// <summary>A code a customer types to get a discount.</summary>
public sealed record DiscountCode
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    /// <summary>What the customer types, in upper case.</summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    [JsonPropertyName("description")]
    public required string? Description { get; init; }

    /// <summary>Only an `active` code can be used. One of: "draft", "active", "inactive", "archived".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    [JsonPropertyName("discount")]
    public required DiscountCodeDiscount Discount { get; init; }

    /// <summary>The most it takes off one order; null is no cap.</summary>
    [JsonPropertyName("max_discount")]
    public required Money? MaxDiscount { get; init; }

    /// <summary>What the order must add up to; null is any amount.</summary>
    [JsonPropertyName("min_subtotal")]
    public required Money? MinSubtotal { get; init; }

    [JsonPropertyName("starts_at")]
    public required string? StartsAt { get; init; }

    [JsonPropertyName("ends_at")]
    public required string? EndsAt { get; init; }

    /// <summary>How many times it can be used in all; null is no limit.</summary>
    [JsonPropertyName("max_uses")]
    public required long? MaxUses { get; init; }

    [JsonPropertyName("max_uses_per_customer")]
    public required long? MaxUsesPerCustomer { get; init; }

    /// <summary>Purchases that were confirmed with it.</summary>
    [JsonPropertyName("uses")]
    public required long Uses { get; init; }

    /// <summary>`all` is anyone, `first_purchase` only who never bought, and `selected` the customers the business picked. One of: "all", "first_purchase", "selected".</summary>
    [JsonPropertyName("eligibility")]
    public required string Eligibility { get; init; }

    /// <summary>Whether the assistant may offer it; otherwise the customer has to know it.</summary>
    [JsonPropertyName("public")]
    public required bool Public { get; init; }
}

/// <summary>The amount it takes off the order. Send this or `percent`.</summary>
public sealed record DiscountCodeCreateAmount
{
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    /// <summary>Must be the workspace's currency.</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
}

/// <summary>The most it takes off one order.</summary>
public sealed record DiscountCodeCreateMaxDiscount
{
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    /// <summary>Must be the workspace's currency.</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
}

/// <summary>What the order must add up to.</summary>
public sealed record DiscountCodeCreateMinSubtotal
{
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    /// <summary>Must be the workspace's currency.</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
}

public sealed record DiscountCodeCreate
{
    /// <summary>Letters, digits, `-` and `_`. Stored in upper case; unique in the workspace.</summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    [JsonPropertyName("description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Description { get; init; }

    /// <summary>The share it takes off, from 0.01 to 100. Send this or `amount`.</summary>
    [JsonPropertyName("percent")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Percent { get; init; }

    /// <summary>The amount it takes off the order. Send this or `percent`.</summary>
    [JsonPropertyName("amount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DiscountCodeCreateAmount? Amount { get; init; }

    /// <summary>The most it takes off one order.</summary>
    [JsonPropertyName("max_discount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DiscountCodeCreateMaxDiscount? MaxDiscount { get; init; }

    /// <summary>What the order must add up to.</summary>
    [JsonPropertyName("min_subtotal")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DiscountCodeCreateMinSubtotal? MinSubtotal { get; init; }

    [JsonPropertyName("starts_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StartsAt { get; init; }

    [JsonPropertyName("ends_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? EndsAt { get; init; }

    [JsonPropertyName("max_uses")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? MaxUses { get; init; }

    [JsonPropertyName("max_uses_per_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? MaxUsesPerCustomer { get; init; }

    /// <summary>Only for customers who never bought. Left out, anyone.</summary>
    [JsonPropertyName("first_purchase_only")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FirstPurchaseOnly { get; init; }

    /// <summary>Whether the assistant may offer it. Left out, it may; send `false` for a code only whoever has it knows.</summary>
    [JsonPropertyName("public")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Public { get; init; }

    /// <summary>The ways of paying it is good for. Left out, any. One of: "online", "online_transfer", "bank_transfer", "cash".</summary>
    [JsonPropertyName("payment_methods")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? PaymentMethods { get; init; }

    /// <summary>The products it discounts: each one's `id`, or `ext:` followed by your `external_id`. Left out with `category_ids`, everything.</summary>
    [JsonPropertyName("product_ids")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? ProductIds { get; init; }

    [JsonPropertyName("category_ids")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? CategoryIds { get; init; }
}

public sealed record DiscountCodeList : IPage<DiscountCode>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<DiscountCode> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record DiscountCodeValidateItemsItem
{
    /// <summary>The product's `id`, or `ext:` followed by your `external_id`.</summary>
    [JsonPropertyName("product_id")]
    public required string ProductId { get; init; }

    [JsonPropertyName("quantity")]
    public required long Quantity { get; init; }
}

public sealed record DiscountCodeValidate
{
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>Who would use it: the customer's `id`, or `ext:` followed by your `external_id`.</summary>
    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    [JsonPropertyName("items")]
    public required IReadOnlyList<DiscountCodeValidateItemsItem> Items { get; init; }

    /// <summary>How the customer would pay; some codes are good for some ways only. One of: "online", "online_transfer", "bank_transfer", "cash".</summary>
    [JsonPropertyName("payment_method")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PaymentMethod { get; init; }
}

/// <summary>Whether a customer can use a discount code on some products.</summary>
public sealed record DiscountCodeValidation
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("code")]
    public required string Code { get; init; }

    [JsonPropertyName("valid")]
    public required bool Valid { get; init; }

    /// <summary>Why it cannot be used, when `valid` is false. `not_found`: no such code. `inactive`: switched off. `not_started` and `expired`: outside its dates. `minimum_not_reached`: the products add up to too little. `payment_method`: not for that way of paying. `not_eligible`: not for this customer. `limit_reached`: used up. `not_applicable`: none of the products take it. One of: "not_found", "inactive", "not_started", "expired", "minimum_not_reached", "payment_method", "not_eligible", "limit_reached", "not_applicable", "gift_card_used".</summary>
    [JsonPropertyName("reason")]
    public required string? Reason { get; init; }

    /// <summary>The reason as the customer is told, in the business's language.</summary>
    [JsonPropertyName("message")]
    public required string? Message { get; init; }

    /// <summary>What the products add up to at their list prices.</summary>
    [JsonPropertyName("subtotal")]
    public required Money Subtotal { get; init; }

    /// <summary>What the code would take off these products; 0 when it is not valid. An order's promotions may save more, and then the code is set aside: `POST /orders/quote` says what an order really pays.</summary>
    [JsonPropertyName("discount")]
    public required Money Discount { get; init; }
}

/// <summary>A chargeback: a customer contested a card payment with their bank. It is answered in the provider's own dashboard; the payment keeps its history.</summary>
public sealed record Dispute
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("payment_id")]
    public required string PaymentId { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>`open` waits for the bank's decision; `won` gave the money back to the business; `lost` kept it with the customer. One of: "open", "won", "lost".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>What the customer contested.</summary>
    [JsonPropertyName("amount")]
    public required Money Amount { get; init; }

    /// <summary>Why, as the provider reports it.</summary>
    [JsonPropertyName("reason")]
    public required string? Reason { get; init; }

    /// <summary>Until when the business can send its evidence, in the provider's own dashboard. Null when the provider set no deadline.</summary>
    [JsonPropertyName("evidence_due_at")]
    public required string? EvidenceDueAt { get; init; }

    /// <summary>When the provider reported the chargeback.</summary>
    [JsonPropertyName("opened_at")]
    public required string OpenedAt { get; init; }

    [JsonPropertyName("resolved_at")]
    public required string? ResolvedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }
}

public sealed record DisputeList : IPage<Dispute>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Dispute> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record EnrollmentClassSessionService
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

/// <summary>The class the seat is in.</summary>
public sealed record EnrollmentClassSession
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("service")]
    public required EnrollmentClassSessionService Service { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("starts_at")]
    public required string StartsAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("ends_at")]
    public required string EndsAt { get; init; }
}

public sealed record EnrollmentCustomer
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    [JsonPropertyName("phone")]
    public required string? Phone { get; init; }
}

/// <summary>A customer's seat in a class.</summary>
public sealed record Enrollment
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    /// <summary>The enrollment's number, as the business and the customer read it. Null while the person only waits in line.</summary>
    [JsonPropertyName("reference")]
    public required string? Reference { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>`enrolled` has a seat; `waitlisted` is in line for one; `canceled` gave it up. One of: "enrolled", "waitlisted", "canceled".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>The class the seat is in.</summary>
    [JsonPropertyName("class_session")]
    public required EnrollmentClassSession ClassSession { get; init; }

    [JsonPropertyName("customer")]
    public required EnrollmentCustomer Customer { get; init; }

    /// <summary>How many seats the customer took.</summary>
    [JsonPropertyName("seats")]
    public required long Seats { get; init; }

    /// <summary>Whether it is the customer's trial class.</summary>
    [JsonPropertyName("trial")]
    public required bool Trial { get; init; }

    /// <summary>Whether the team marked that the customer did not come. The same as `attendance: no_show`.</summary>
    [JsonPropertyName("no_show")]
    public required bool NoShow { get; init; }

    /// <summary>Whether the customer came. `no_show`: the team marked them absent. `attended`: the class started and nobody marked them absent. Wonkka keeps only who was absent from a class, so `attended` is what every started class reads until someone is marked `no_show`: it does not mean anyone checked them in. Null while the class has not started, and for a place that is waiting or cancelled. One of: "attended", "no_show".</summary>
    [JsonPropertyName("attendance")]
    public required string? Attendance { get; init; }

    /// <summary>Since when they wait in line, which is their place in it. Null for a seat taken right away.</summary>
    [JsonPropertyName("waitlisted_at")]
    public required string? WaitlistedAt { get; init; }

    /// <summary>Until when the seat that freed up is kept for them, while they are `waitlisted` and were offered it. Null when no offer is open.</summary>
    [JsonPropertyName("offer_expires_at")]
    public required string? OfferExpiresAt { get; init; }

    /// <summary>Why the team cancelled it, in their words. Null when it is not cancelled, and when the customer gave it up or it ended by itself.</summary>
    [JsonPropertyName("cancellation_reason")]
    public required string? CancellationReason { get; init; }

    /// <summary>The membership that pays for the seat, when the customer's plan covers it.</summary>
    [JsonPropertyName("membership_id")]
    public required string? MembershipId { get; init; }

    [JsonPropertyName("total")]
    public required Money Total { get; init; }

    /// <summary>What the business collected and still keeps, online or by hand: everything collected less `refunded`.</summary>
    [JsonPropertyName("paid")]
    public required Money Paid { get; init; }

    /// <summary>What was given back to the customer, of what they had paid.</summary>
    [JsonPropertyName("refunded")]
    public required Money Refunded { get; init; }

    /// <summary>What is still owed: `total` less everything collected, which is `paid` plus `refunded`, and never below 0. A refund does not reopen the debt: paid in full and then refunded in full, it reads `paid` 0, `refunded` the total and `balance` 0.</summary>
    [JsonPropertyName("balance")]
    public required Money Balance { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }

    [JsonPropertyName("canceled_at")]
    public required string? CanceledAt { get; init; }
}

public sealed record EnrollmentAttendance
{
    /// <summary>`no_show`: they did not come, which gives the seat back. `attended` and `clear` do the same thing: both take that mark off. Wonkka keeps only who was absent from a class, so there is no separate "came" mark to set or to clear, and the enrollment's `attendance` reads `attended` afterwards. One of: "attended", "no_show", "clear".</summary>
    [JsonPropertyName("attendance")]
    public required string Attendance { get; init; }
}

public sealed record EnrollmentCancel
{
    /// <summary>Why it is cancelled. The customer reads it.</summary>
    [JsonPropertyName("reason")]
    public required string Reason { get; init; }

    /// <summary>Whether the customer is told on WhatsApp. Left out, they are.</summary>
    [JsonPropertyName("notify_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyCustomer { get; init; }

    /// <summary>For a member's class from their fixed days: `true` leaves it to make up another day, `false` does not. Left out, the plan's rules decide.</summary>
    [JsonPropertyName("makeup")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Makeup { get; init; }
}

public sealed record EnrollmentCreate
{
    /// <summary>Who takes the seat: the customer's `id`, or `ext:` followed by your `external_id`. Create the customer first with `PUT /customers/{id}`.</summary>
    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    /// <summary>The class, from `GET /classes`.</summary>
    [JsonPropertyName("class_session_id")]
    public required string ClassSessionId { get; init; }

    /// <summary>`single` is one class at the class's price that day. `trial` is the customer's trial class, at the trial price, where the class offers one and they have not taken theirs. `makeup` seats a member in place of a class of their fixed schedule they skipped (`makeup_of_class_session_id`), covered by their plan. `membership` seats a member with their plan in a class outside their fixed schedule: it takes one use of the benefit that covers the class, of that class's week or of the period, and charges nothing. Left out, `single`. One of: "single", "trial", "makeup", "membership".</summary>
    [JsonPropertyName("kind")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Kind { get; init; }

    /// <summary>With `kind: makeup`, the class the member skipped and makes up here: a `class_session_id` of their membership's `makeups`.</summary>
    [JsonPropertyName("makeup_of_class_session_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? MakeupOfClassSessionId { get; init; }

    /// <summary>With `kind: membership`, the membership whose plan pays for the seat. Left out, the customer's membership that covers the class.</summary>
    [JsonPropertyName("membership_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? MembershipId { get; init; }

    /// <summary>What to do when the class is full: `true` puts the customer in line (`status: waitlisted`), and Wonkka offers them the seat on WhatsApp when one frees up. Left out, a full class answers `enrollment.rejected`. With `kind: membership` the plan has to cover the class now, and its use is taken, checked again, when they take the seat they are offered. A trial class and a make-up never wait in line.</summary>
    [JsonPropertyName("waitlist")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Waitlist { get; init; }
}

public sealed record EnrollmentList : IPage<Enrollment>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Enrollment> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record EnrollmentMove
{
    /// <summary>The class they come to instead: another session of the same class, from `GET /classes`.</summary>
    [JsonPropertyName("class_session_id")]
    public required string ClassSessionId { get; init; }
}

/// <summary>What was collected. Left out, it is everything the enrollment still owes.</summary>
public sealed record EnrollmentPaymentAmount
{
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
}

public sealed record EnrollmentPayment
{
    /// <summary>How the customer paid. One of: "cash", "bank_transfer", "card", "other".</summary>
    [JsonPropertyName("method")]
    public required string Method { get; init; }

    /// <summary>What was collected. Left out, it is everything the enrollment still owes.</summary>
    [JsonPropertyName("amount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EnrollmentPaymentAmount? Amount { get; init; }

    /// <summary>Your id for the payment. Sending the same one again records nothing new, so a retry is safe.</summary>
    [JsonPropertyName("external_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExternalId { get; init; }

    [JsonPropertyName("note")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Note { get; init; }

    /// <summary>Whether the customer gets the receipt on WhatsApp. Left out, the business's own rule decides.</summary>
    [JsonPropertyName("notify_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyCustomer { get; init; }
}

public sealed record ErrorIssuesItem
{
    /// <summary>The parameter or field that is wrong.</summary>
    [JsonPropertyName("path")]
    public required string Path { get; init; }

    [JsonPropertyName("message")]
    public required string Message { get; init; }
}

/// <summary>Why a request failed.</summary>
public sealed record Error
{
    /// <summary>A stable identifier for the error. Branch on this, never on `message`. One of: "auth.missing_key", "auth.invalid_key", "auth.revoked_key", "auth.expired_key", "auth.invalid_token", "auth.insufficient_scope", "location.required", "location.not_found", "location.forbidden", "product.not_found", "product.cannot_delete", "product.stock_not_counted", "product.stock_out_of_range", "product_option.rejected", "advanced_catalog.required", "discount_code.rejected", "order.undo_expired", "order.cannot_reschedule", "order.cannot_delay", "order.not_found", "booking.rejected", "booking.cannot_cancel", "booking.cannot_reschedule", "booking.cannot_extend", "booking.attendance_rejected", "professional.not_found", "block.not_found", "block.rejected", "assistant_knowledge.rejected", "hours_change.not_found", "dining.not_enabled", "table_bill.not_found", "table_bill.closed", "table_bill.rejected", "table_bill.order_rejected", "table_bill.payment_rejected", "table_bill.cannot_close", "table_reservation.not_found", "table_reservation.rejected", "table_reservation.cannot_cancel", "hours_change.rejected", "bookings.not_enabled", "service.not_found", "class.not_found", "enrollment.not_found", "gift_card.not_found", "gift_card.rejected", "membership.not_found", "enrollment.rejected", "enrollment.cannot_cancel", "classes.not_enabled", "membership.rejected", "membership.cannot_cancel", "work_orders.not_enabled", "work_order.not_found", "work_order.rejected", "work_order.stale", "work_order.payment_rejected", "work_order_item.not_found", "work_order_stage.not_found", "asset.not_found", "asset.rejected", "memberships.not_enabled", "membership.cannot_pause", "membership.cannot_resume", "membership.cannot_renew", "membership.schedule_rejected", "membership.benefit_rejected", "class.cannot_cancel", "enrollment.cannot_move", "enrollment.attendance_rejected", "records.not_enabled", "record_type.not_found", "record_request.not_found", "record_request.rejected", "access.not_enabled", "access_check.not_found", "check_in.rejected", "booking.not_found", "order.cannot_move", "order.changed", "order.rejected", "order.cannot_change", "order.payment_rejected", "payments.not_enabled", "api_key.owner_missing", "webhook.invalid_url", "webhook_endpoint.not_found", "webhook_endpoint.limit_reached", "webhook_endpoint.disabled", "webhook_delivery.not_found", "webhook_delivery.already_delivered", "webhook_delivery.in_progress", "quote.not_found", "payment.not_found", "payment.rejected", "booking.payment_rejected", "enrollment.payment_rejected", "live_charge.not_found", "live_charge.rejected", "refund.not_found", "refund.rejected", "dispute.not_found", "membership.coupon_rejected", "invoice.not_found", "customer.not_found", "customer.phone_taken", "customer.document_taken", "customer.identity_conflict", "conversation.not_found", "conversations.not_available", "conversation.window_closed", "conversation.held_by_other", "conversation.send_failed", "conversation.rejected", "commerce.not_enabled", "counter.not_enabled", "cash_shift.not_found", "option_answer.not_found", "request.invalid", "request.invalid_json", "request.unsupported_media_type", "request.too_large", "request.invalid_cursor", "request.not_found", "request.method_not_allowed", "idempotency.invalid_key", "idempotency.key_reused", "idempotency.in_progress", "rate_limit.exceeded", "server.error".</summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>What went wrong and how to fix it, for a developer.</summary>
    [JsonPropertyName("message")]
    public required string Message { get; init; }

    /// <summary>Send this to support to have the request traced.</summary>
    [JsonPropertyName("request_id")]
    public required string RequestId { get; init; }

    /// <summary>Each problem with the request, for `request.invalid`.</summary>
    [JsonPropertyName("issues")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ErrorIssuesItem>? Issues { get; init; }
}

/// <summary>Something that changed in the workspace.</summary>
public sealed record Event
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    /// <summary>One of: "order.created", "order.updated", "order.overdue", "order_intake.updated", "product.created", "product.updated", "product.deleted", "product.stock_changed", "table_bill.opened", "table_bill.updated", "table_bill.closed", "table_reservation.created", "table_reservation.updated", "booking.created", "booking.updated", "class_session.created", "class_session.updated", "enrollment.created", "enrollment.updated", "enrollment.waitlist_offered", "membership.created", "membership.updated", "membership.payment_due", "membership.payment_paid", "membership.expired", "membership.plan_change_requested", "membership.renewal_requested", "check_in.created", "work_order.created", "work_order.updated", "asset.created", "asset.updated", "service.created", "service.updated", "professional.created", "professional.updated", "block.created", "block.deleted", "customer.created", "customer.updated", "record.completed", "conversation.handoff_requested", "conversation.resolved", "message.received", "survey.responded", "payment.created", "payment.paid", "payment.failed", "payment.expired", "payment.canceled", "payment.refunded", "payment.review_required", "payment.disputed", "invoice.issued", "credit_note.issued".</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>What the event is about as it is now, told apart by its `object`: an order, a location's order settings, a product, a booking, a service, a professional, a block, a class session, an enrollment, a membership, a check-in, a customer, a customer record, a conversation, a message, a survey response, a payment, an invoice, a work order, an asset, a table bill or a table reservation (a credit note is an invoice with `kind: credit_note`). Null when it no longer exists, except a removed block, which is sent as it was, and a deleted product, which is sent as its `id` with `deleted: true`.</summary>
    [JsonPropertyName("data")]
    public required JsonElement? Data { get; init; }
}

public sealed record EventList : IPage<Event>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Event> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record GiftCardBuyer
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    [JsonPropertyName("phone")]
    public required string? Phone { get; init; }
}

public sealed record GiftCard
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>What the holder types or shows when paying: send it as `discount_code` when quoting or creating an order, a booking or an enrollment. It pays up to its balance on top of the promotions, and what it does not use stays on it.</summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>`pending` waits for its payment and works once it is paid; `used` has no balance left; `expired` passed `expires_at`; `canceled` was taken back by the business. One of: "pending", "active", "used", "expired", "canceled".</summary>
    [JsonPropertyName("state")]
    public required string State { get; init; }

    /// <summary>What it was sold for.</summary>
    [JsonPropertyName("value")]
    public required Money Value { get; init; }

    /// <summary>What is left to spend.</summary>
    [JsonPropertyName("balance")]
    public required Money Balance { get; init; }

    [JsonPropertyName("recipient_name")]
    public required string? RecipientName { get; init; }

    [JsonPropertyName("message")]
    public required string? Message { get; init; }

    /// <summary>Who bought it. Null when that customer was deleted.</summary>
    [JsonPropertyName("buyer")]
    public required GiftCardBuyer? Buyer { get; init; }

    /// <summary>The sale, as payments name it.</summary>
    [JsonPropertyName("operation_reference")]
    public required string? OperationReference { get; init; }

    /// <summary>The card's page: its value, balance, code and QR, for whoever holds it.</summary>
    [JsonPropertyName("url")]
    public required string Url { get; init; }

    [JsonPropertyName("expires_at")]
    public required string? ExpiresAt { get; init; }

    [JsonPropertyName("activated_at")]
    public required string? ActivatedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }
}

public sealed record GiftCardCreate
{
    /// <summary>Who buys it, who pays and who gets it on WhatsApp once paid: the customer's `id`, or `ext:` followed by your `external_id`.</summary>
    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    /// <summary>What it is worth, in the currency's minor unit.</summary>
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    [JsonPropertyName("recipient_name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RecipientName { get; init; }

    /// <summary>Shown on the card's page.</summary>
    [JsonPropertyName("message")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Message { get; init; }

    /// <summary>Months it lasts, counted from its payment. Left out, it never expires.</summary>
    [JsonPropertyName("validity_months")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? ValidityMonths { get; init; }

    /// <summary>How it is paid. A way your system already collected (`cash`, `bank_transfer`, `card`, `other`) is written down as paid and the card works at once; with `online` or `online_transfer` Wonkka sends the customer the link and the card works once it is paid. One of: "cash", "bank_transfer", "card", "other", "online", "online_transfer".</summary>
    [JsonPropertyName("payment_method")]
    public required string PaymentMethod { get; init; }
}

public sealed record GiftCardList : IPage<GiftCard>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<GiftCard> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record HoursChangeProfessional
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record HoursChangeHoursItem
{
    /// <summary>The day of the week, from 0 (Sunday) to 6 (Saturday).</summary>
    [JsonPropertyName("day_of_week")]
    public required long DayOfWeek { get; init; }

    /// <summary>When it opens, as `HH:MM` in the location's time zone.</summary>
    [JsonPropertyName("start_time")]
    public required string StartTime { get; init; }

    /// <summary>When it closes, as `HH:MM` in the location's time zone.</summary>
    [JsonPropertyName("end_time")]
    public required string EndTime { get; init; }
}

/// <summary>A week of hours the location, or one professional, keeps from one date until another, or for good, in place of the usual week (summer hours). On a date two of the same owner cover, the one that starts last holds. On the dates of one of the location's, professionals and units work only what it leaves open of their own hours.</summary>
public sealed record HoursChange
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>Whose hours it changes: the location's or one professional's. One of: "location", "professional".</summary>
    [JsonPropertyName("scope")]
    public required string Scope { get; init; }

    [JsonPropertyName("professional")]
    public required HoursChangeProfessional? Professional { get; init; }

    /// <summary>The first day it holds, as `YYYY-MM-DD` in the location's time zone.</summary>
    [JsonPropertyName("starts_on")]
    public required string StartsOn { get; init; }

    [JsonPropertyName("ends_on")]
    public required string? EndsOn { get; init; }

    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    /// <summary>The week it keeps on those days, in place of the usual one. A day of the week with no stretch is closed.</summary>
    [JsonPropertyName("hours")]
    public required IReadOnlyList<HoursChangeHoursItem> Hours { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }
}

public sealed record HoursChangeCreateHoursItem
{
    /// <summary>The day of the week, from 0 (Sunday) to 6 (Saturday).</summary>
    [JsonPropertyName("day_of_week")]
    public required long DayOfWeek { get; init; }

    /// <summary>When it opens, as `HH:MM` in the location's time zone.</summary>
    [JsonPropertyName("start_time")]
    public required string StartTime { get; init; }

    /// <summary>When it closes, as `HH:MM` in the location's time zone.</summary>
    [JsonPropertyName("end_time")]
    public required string EndTime { get; init; }
}

public sealed record HoursChangeCreate
{
    /// <summary>This professional's hours, kept inside the location's usual week. Left out, the location's.</summary>
    [JsonPropertyName("professional_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ProfessionalId { get; init; }

    /// <summary>The first day it holds, as `YYYY-MM-DD`: today or later, in the location's time zone.</summary>
    [JsonPropertyName("starts_on")]
    public required string StartsOn { get; init; }

    [JsonPropertyName("ends_on")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> EndsOn { get; init; }

    /// <summary>A name for the team.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>The week it keeps on those days: at least one stretch, none overlapping another of its day. A day left out is closed.</summary>
    [JsonPropertyName("hours")]
    public required IReadOnlyList<HoursChangeCreateHoursItem> Hours { get; init; }
}

public sealed record HoursChangeDeleted
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("deleted")]
    public required bool Deleted { get; init; }
}

public sealed record HoursChangeList : IPage<HoursChange>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<HoursChange> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

/// <summary>An electronic invoice or credit note the business issued for a payment.</summary>
public sealed record Invoice
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>An `invoice` for a payment, or a `credit_note` that takes back an invoice or part of it. One of: "invoice", "credit_note".</summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary>The voucher's letter, as the tax agency classes it.</summary>
    [JsonPropertyName("letter")]
    public required string? Letter { get; init; }

    /// <summary>The sales point and the number, as the voucher prints.</summary>
    [JsonPropertyName("number")]
    public required string? Number { get; init; }

    /// <summary>The authorization code the tax agency gave it.</summary>
    [JsonPropertyName("cae")]
    public required string? Cae { get; init; }

    /// <summary>The day the authorization code expires.</summary>
    [JsonPropertyName("cae_expires_on")]
    public required string? CaeExpiresOn { get; init; }

    /// <summary>The day the voucher is dated.</summary>
    [JsonPropertyName("issued_on")]
    public required string? IssuedOn { get; init; }

    [JsonPropertyName("amount")]
    public required Money Amount { get; init; }

    /// <summary>The payment it invoices.</summary>
    [JsonPropertyName("payment_id")]
    public required string? PaymentId { get; init; }

    [JsonPropertyName("customer_id")]
    public required string? CustomerId { get; init; }

    /// <summary>For a credit note, the invoice it takes back.</summary>
    [JsonPropertyName("credits_invoice_id")]
    public required string? CreditsInvoiceId { get; init; }

    /// <summary>Whether it was issued in the tax agency's test environment, with no fiscal value.</summary>
    [JsonPropertyName("test")]
    public required bool Test { get; init; }

    /// <summary>The voucher's public page, as the customer opens it.</summary>
    [JsonPropertyName("url")]
    public required string Url { get; init; }

    /// <summary>The voucher as a PDF. Anyone with the link can open it.</summary>
    [JsonPropertyName("pdf_url")]
    public required string PdfUrl { get; init; }

    /// <summary>When the tax agency authorized it.</summary>
    [JsonPropertyName("issued_at")]
    public required string IssuedAt { get; init; }
}

public sealed record InvoiceList : IPage<Invoice>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Invoice> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record LiveChargePays
{
    /// <summary>One of: "order", "booking", "enrollment", "membership", "work_order", "table_reservation".</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    [JsonPropertyName("id")]
    public required string Id { get; init; }
}

public sealed record LiveChargeInstrument
{
    /// <summary>`qr`: show `qr_payload` as a QR; `link`: a page to open, or to show as a QR; `cvu`: the business's CVU at Cresium. One of: "qr", "link", "cvu".</summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary>What the QR encodes, for `qr`.</summary>
    [JsonPropertyName("qr_payload")]
    public required string? QrPayload { get; init; }

    /// <summary>The page, for `link`.</summary>
    [JsonPropertyName("url")]
    public required string? Url { get; init; }

    /// <summary>The CVU, for `cvu`.</summary>
    [JsonPropertyName("account")]
    public required string? Account { get; init; }

    /// <summary>The CVU's alias.</summary>
    [JsonPropertyName("alias")]
    public required string? Alias { get; init; }

    /// <summary>Who the account belongs to: the business.</summary>
    [JsonPropertyName("holder")]
    public required string? Holder { get; init; }
}

/// <summary>Money the team asks for in front of the buyer, which a provider collects while they wait: a QR, a CVU or a card link.</summary>
public sealed record LiveCharge
{
    /// <summary>The charge's payment: the same `id` reads it in `GET /payments/{id}`.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>`waiting` for the buyer to pay; `confirming`: the provider took the money and is confirming it; `paid`; `failed`, `expired` and `canceled` collected nothing; `review` waits for the team (a second payment, an answer that was lost). One of: "waiting", "confirming", "paid", "failed", "expired", "canceled", "review".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>One of: "qr", "cvu", "card".</summary>
    [JsonPropertyName("way")]
    public required string Way { get; init; }

    [JsonPropertyName("amount")]
    public required Money Amount { get; init; }

    /// <summary>What it charges for.</summary>
    [JsonPropertyName("pays")]
    public required LiveChargePays? Pays { get; init; }

    /// <summary>When the provider stops offering it. Null where it has no window.</summary>
    [JsonPropertyName("expires_at")]
    public required string? ExpiresAt { get; init; }

    /// <summary>What the buyer pays with. Only the answer that starts the charge carries it (and its replay with the same `Idempotency-Key`): keep it to show it. Null when reading the charge again.</summary>
    [JsonPropertyName("instrument")]
    public required LiveChargeInstrument? Instrument { get; init; }
}

/// <summary>What to charge now, when it is a part of what is owed. Left out, everything it still owes.</summary>
public sealed record LiveChargeCreateAmount
{
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
}

public sealed record LiveChargeCreate
{
    /// <summary>The order: its `id`, or `ext:` followed by your `external_id` to ask payment for.</summary>
    [JsonPropertyName("order_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OrderId { get; init; }

    /// <summary>The booking: its `id`, or `ext:` followed by your `external_id` to ask payment for.</summary>
    [JsonPropertyName("booking_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BookingId { get; init; }

    /// <summary>The enrollment, by its `id` to ask payment for.</summary>
    [JsonPropertyName("enrollment_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? EnrollmentId { get; init; }

    /// <summary>The work order, by its `id` to ask payment for.</summary>
    [JsonPropertyName("work_order_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? WorkOrderId { get; init; }

    /// <summary>The membership whose waiting fee to charge, by its `id`.</summary>
    [JsonPropertyName("membership_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? MembershipId { get; init; }

    /// <summary>How the buyer pays: `qr`, a Mercado Pago QR for the exact amount, which any wallet scans; `cvu`, a transfer to the business's CVU at Cresium; `card`, a Mercado Pago checkout the buyer opens. Only the ways the location has connected are taken. One of: "qr", "cvu", "card".</summary>
    [JsonPropertyName("way")]
    public required string Way { get; init; }

    /// <summary>What to charge now, when it is a part of what is owed. Left out, everything it still owes.</summary>
    [JsonPropertyName("amount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public LiveChargeCreateAmount? Amount { get; init; }
}

public sealed record LocationCoordinates
{
    [JsonPropertyName("latitude")]
    public required double Latitude { get; init; }

    [JsonPropertyName("longitude")]
    public required double Longitude { get; init; }
}

/// <summary>A place the business sells or works from.</summary>
public sealed record Location
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("address")]
    public required string? Address { get; init; }

    /// <summary>IANA time zone of the location.</summary>
    [JsonPropertyName("timezone")]
    public required string Timezone { get; init; }

    /// <summary>Where the location is on the map. Null when the business did not pick its address from the map.</summary>
    [JsonPropertyName("coordinates")]
    public required LocationCoordinates? Coordinates { get; init; }

    /// <summary>The ways a customer can pay ahead here, as a write takes them in `payment_method`. `online` is a Mercado Pago checkout, `online_transfer` a bank transfer Wonkka confirms by itself, `bank_transfer` a transfer the team confirms, and `cash` an order paid when it is picked up or delivered. Empty when nothing is paid ahead. One of: "online", "online_transfer", "bank_transfer", "cash".</summary>
    [JsonPropertyName("payment_methods")]
    public required IReadOnlyList<string> PaymentMethods { get; init; }

    /// <summary>How long a customer has to pay ahead for a booking, a class or an order before what was held for them is freed. Null when the location does not collect payments.</summary>
    [JsonPropertyName("payment_window_minutes")]
    public required long? PaymentWindowMinutes { get; init; }

    /// <summary>What the location has switched on that the owner's plan includes. An endpoint of a module that is off here answers with its `*.not_enabled` error. One of: "reservations", "rentals", "classes", "memberships", "access", "commerce", "counter", "dining", "work_orders", "records", "payments", "staff", "resources", "analytics", "advanced_catalog", "satisfaction_surveys", "automatic_printing", "electronic_invoicing".</summary>
    [JsonPropertyName("modules")]
    public required IReadOnlyList<string> Modules { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }
}

public sealed record LocationList : IPage<Location>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Location> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

/// <summary>What a full card gives, as a personal code.</summary>
public sealed record LoyaltyProgramReward
{
    /// <summary>`free_item` gives `units` of what it covers free; `percentage` and `fixed` take a share or an amount off. One of: "free_item", "percentage", "fixed".</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    [JsonPropertyName("units")]
    public required long? Units { get; init; }

    [JsonPropertyName("percent")]
    public required double? Percent { get; init; }

    [JsonPropertyName("amount")]
    public required Money? Amount { get; init; }
}

public sealed record LoyaltyProgram
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>`paused` keeps the rewards already earned but counts no new visits. Archived cards are not listed. One of: "active", "paused".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>Visits that fill the card and earn its reward.</summary>
    [JsonPropertyName("stamps_required")]
    public required long StampsRequired { get; init; }

    /// <summary>What a full card gives, as a personal code.</summary>
    [JsonPropertyName("reward")]
    public required LoyaltyProgramReward Reward { get; init; }

    [JsonPropertyName("customers_with_stamps")]
    public required long CustomersWithStamps { get; init; }

    /// <summary>Rewards earned and not used yet.</summary>
    [JsonPropertyName("rewards_available")]
    public required long RewardsAvailable { get; init; }

    [JsonPropertyName("rewards_redeemed")]
    public required long RewardsRedeemed { get; init; }
}

public sealed record LoyaltyProgramList : IPage<LoyaltyProgram>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<LoyaltyProgram> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record MembershipCustomer
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    [JsonPropertyName("phone")]
    public required string? Phone { get; init; }
}

public sealed record MembershipPlan
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

/// <summary>How often the plan is paid: every `count` `unit`s.</summary>
public sealed record MembershipInterval
{
    /// <summary>One of: "day", "week", "month", "year".</summary>
    [JsonPropertyName("unit")]
    public required string Unit { get; init; }

    [JsonPropertyName("count")]
    public required long Count { get; init; }
}

public sealed record MembershipAutomaticDebit
{
    /// <summary>`active`: Mercado Pago charges every period by itself. `retrying`: the period's charge was refused and Mercado Pago tries again. `failed`: it ran out of tries, so that period went out as a payment link; the next one is charged as usual. One of: "active", "retrying", "failed".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>When Mercado Pago charges next.</summary>
    [JsonPropertyName("next_charge_at")]
    public required string? NextChargeAt { get; init; }
}

public sealed record MembershipFixedSlotsItemService
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record MembershipFixedSlotsItem
{
    /// <summary>The weekly schedule, from `GET /class-schedules`.</summary>
    [JsonPropertyName("schedule_id")]
    public required string ScheduleId { get; init; }

    /// <summary>From 0 (Sunday) to 6 (Saturday).</summary>
    [JsonPropertyName("weekday")]
    public required long Weekday { get; init; }

    [JsonPropertyName("start_time")]
    public required string StartTime { get; init; }

    [JsonPropertyName("service")]
    public required MembershipFixedSlotsItemService Service { get; init; }
}

public sealed record MembershipMakeupsItemService
{
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record MembershipMakeupsItem
{
    /// <summary>The class they missed: one they skipped, or one the business closed or cancelled. Send it as `makeup_of_class_session_id` when enrolling them in another.</summary>
    [JsonPropertyName("class_session_id")]
    public required string ClassSessionId { get; init; }

    [JsonPropertyName("service")]
    public required MembershipMakeupsItemService Service { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("starts_at")]
    public required string StartsAt { get; init; }

    /// <summary>They have to take another class before then.</summary>
    [JsonPropertyName("makeup_until")]
    public required string MakeupUntil { get; init; }
}

public sealed record MembershipBenefitsItem
{
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>One of: "service", "access".</summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    [JsonPropertyName("service_id")]
    public required string? ServiceId { get; init; }

    /// <summary>Uses given for the stretch. Null is unlimited.</summary>
    [JsonPropertyName("granted")]
    public required long? Granted { get; init; }

    [JsonPropertyName("used")]
    public required long Used { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("starts_at")]
    public required string StartsAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("ends_at")]
    public required string EndsAt { get; init; }
}

/// <summary>A customer's membership: the plan they pay and how it stands.</summary>
public sealed record Membership
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>`active` has its fee paid or, once `current_period_end` passed, is still inside the plan's days to pay (`standing` reads `owing`); `past_due` owes a fee: its days to pay ran out, or the member joined with a first fee still to pay online; `paused` is on hold; `canceled` and `expired` ended. Only an `active` membership whose paid period has not ended opens the door: the days to pay are for paying, and let nobody in. One of: "active", "past_due", "paused", "canceled", "expired".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    [JsonPropertyName("customer")]
    public required MembershipCustomer Customer { get; init; }

    /// <summary>The plan the member is on. Null when it was deleted.</summary>
    [JsonPropertyName("plan")]
    public required MembershipPlan? Plan { get; init; }

    /// <summary>`pack` is a pack bought once: it never renews, is not paused and ends when it expires or its benefits run out. A customer may hold several. One of: "recurring", "pack".</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>What the member pays each period.</summary>
    [JsonPropertyName("price")]
    public required Money Price { get; init; }

    /// <summary>How often the plan is paid: every `count` `unit`s.</summary>
    [JsonPropertyName("interval")]
    public required MembershipInterval Interval { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("current_period_start")]
    public required string CurrentPeriodStart { get; init; }

    /// <summary>Until when what was paid lasts.</summary>
    [JsonPropertyName("current_period_end")]
    public required string CurrentPeriodEnd { get; init; }

    /// <summary>Where the member stands with their fee, as the panel shows it. `current`: paid, more than a week left. `expiring`: paid, ends within a week. `owing`: the period ended and its fee can still be paid on time. `expired`: past the days to pay. `pending`: joined with a first fee still to pay online. `inactive`: paused or ended. One of: "current", "expiring", "owing", "expired", "pending", "inactive".</summary>
    [JsonPropertyName("standing")]
    public required string Standing { get; init; }

    /// <summary>The end of the last day the next fee can be paid on time: `current_period_end` plus the plan's days to pay.</summary>
    [JsonPropertyName("pay_until")]
    public required string PayUntil { get; init; }

    /// <summary>The fee the member owes right now, without the late fee: a fee waiting to be paid, or the period after the one that ended. Zero when nothing is owed.</summary>
    [JsonPropertyName("amount_due")]
    public required Money AmountDue { get; init; }

    /// <summary>What paying `amount_due` today adds for being late, by the plan's `late_fees`. Zero when it is on time.</summary>
    [JsonPropertyName("late_fee")]
    public required Money LateFee { get; init; }

    /// <summary>Where the customer pays the fee online, while a payment link is open. Null otherwise.</summary>
    [JsonPropertyName("payment_url")]
    public required string? PaymentUrl { get; init; }

    /// <summary>The day of the month the plan is paid on. Null when the member pays on the day they joined.</summary>
    [JsonPropertyName("billing_day")]
    public required long? BillingDay { get; init; }

    /// <summary>The member's latest check-in at the location. Null when they never came in.</summary>
    [JsonPropertyName("last_visit_at")]
    public required string? LastVisitAt { get; init; }

    /// <summary>The member's automatic debit, when the business's Mercado Pago charges them every period. Null when they pay each fee from a reminder or by hand. A fee registered another way (`POST /memberships/{id}/renew`, or the team at the desk) ends the automatic debit too.</summary>
    [JsonPropertyName("automatic_debit")]
    public required MembershipAutomaticDebit? AutomaticDebit { get; init; }

    /// <summary>The class days and times the member keeps every week. Each paid period seats them in those classes, covered by the plan.</summary>
    [JsonPropertyName("fixed_slots")]
    public required IReadOnlyList<MembershipFixedSlotsItem> FixedSlots { get; init; }

    /// <summary>Classes of their fixed schedule the member missed and can still make up: the ones they skipped, and the ones the business closed or cancelled.</summary>
    [JsonPropertyName("makeups")]
    public required IReadOnlyList<MembershipMakeupsItem> Makeups { get; init; }

    /// <summary>What the plan gives the member right now and how much of it was used: one entry per benefit, for the period or the week that is running.</summary>
    [JsonPropertyName("benefits")]
    public required IReadOnlyList<MembershipBenefitsItem> Benefits { get; init; }

    /// <summary>Since when it is on hold. While the status is still `active`, a pause booked for that moment: the end of the paid period, on a plan that pauses that way. Null when there is no pause.</summary>
    [JsonPropertyName("paused_at")]
    public required string? PausedAt { get; init; }

    /// <summary>Why it was paused, in the words of whoever paused it. Null when none was given, and when there is no pause.</summary>
    [JsonPropertyName("pause_reason")]
    public required string? PauseReason { get; init; }

    /// <summary>The day the member plans to be back, as `YYYY-MM-DD` in the location's time zone: Wonkka resumes the membership that day. When that day finds no paid time left to come back to, the membership stays paused and this goes back to null: renew it instead. Null when the pause has no end set.</summary>
    [JsonPropertyName("resumes_on")]
    public required string? ResumesOn { get; init; }

    [JsonPropertyName("canceled_at")]
    public required string? CanceledAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }
}

public sealed record MembershipBenefitAdjust
{
    /// <summary>Which benefit of the plan: one that covers a `service`, or its visits (`access`). One of: "service", "access".</summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary>With `service`, the service the benefit covers.</summary>
    [JsonPropertyName("service_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ServiceId { get; init; }

    /// <summary>How many uses the member had in the week or period that is running, what Wonkka booked included. It cannot go under what Wonkka booked nor over what the plan gives.</summary>
    [JsonPropertyName("used")]
    public required long Used { get; init; }
}

public sealed record MembershipCancel
{
    /// <summary>Why it ends. Kept with the cancellation; the team reads it.</summary>
    [JsonPropertyName("reason")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Reason { get; init; }
}

public sealed record MembershipCouponDiscount
{
    /// <summary>One of: "percentage", "fixed_amount".</summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary>For `percentage`.</summary>
    [JsonPropertyName("percentage")]
    public required double? Percentage { get; init; }

    /// <summary>For `fixed_amount`, in the business's currency. Null when it has no amount in it.</summary>
    [JsonPropertyName("amount_off")]
    public required Money? AmountOff { get; init; }
}

/// <summary>A coupon the business created for its members' renewal fees. Not an order's discount code.</summary>
public sealed record MembershipCoupon
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("code")]
    public required string Code { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("description")]
    public required string? Description { get; init; }

    [JsonPropertyName("discount")]
    public required MembershipCouponDiscount Discount { get; init; }

    /// <summary>How many charges it discounts. Null for every one.</summary>
    [JsonPropertyName("cycles")]
    public required long? Cycles { get; init; }

    /// <summary>The last day it can be used, as `YYYY-MM-DD`.</summary>
    [JsonPropertyName("expires_on")]
    public required string? ExpiresOn { get; init; }

    [JsonPropertyName("max_uses")]
    public required long? MaxUses { get; init; }

    [JsonPropertyName("uses")]
    public required long Uses { get; init; }

    /// <summary>One of: "active", "expired", "used_up", "archived".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    [JsonPropertyName("created_at")]
    public required string? CreatedAt { get; init; }
}

public sealed record MembershipCouponList : IPage<MembershipCoupon>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<MembershipCoupon> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record MembershipCouponPreviewDiscount
{
    /// <summary>One of: "percentage", "fixed_amount".</summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary>For `percentage`.</summary>
    [JsonPropertyName("percentage")]
    public required double? Percentage { get; init; }

    /// <summary>For `fixed_amount`, in the business's currency. Null when it has no amount in it.</summary>
    [JsonPropertyName("amount_off")]
    public required Money? AmountOff { get; init; }
}

/// <summary>What a coupon would do to a member's coming charges.</summary>
public sealed record MembershipCouponPreview
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("code")]
    public required string Code { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("discount")]
    public required MembershipCouponPreviewDiscount Discount { get; init; }

    [JsonPropertyName("cycles")]
    public required long? Cycles { get; init; }

    /// <summary>Each charge before the coupon.</summary>
    [JsonPropertyName("fee")]
    public required Money Fee { get; init; }

    /// <summary>Each charge with it.</summary>
    [JsonPropertyName("discounted_fee")]
    public required Money DiscountedFee { get; init; }

    /// <summary>The first charge it would discount.</summary>
    [JsonPropertyName("starts_at")]
    public required string? StartsAt { get; init; }

    /// <summary>The last one. Null when it lasts forever.</summary>
    [JsonPropertyName("ends_at")]
    public required string? EndsAt { get; init; }
}

public sealed record MembershipCouponPreviewRequest
{
    /// <summary>The coupon's code, as the business created it in Cobros. Case and spaces do not matter.</summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }
}

public sealed record MembershipCouponSet
{
    /// <summary>The coupon's code, as the business created it in Cobros. Null takes the coupon off.</summary>
    [JsonPropertyName("code")]
    public required string? Code { get; init; }
}

public sealed record MembershipCouponStateCoupon
{
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>One of: "percentage", "fixed_amount".</summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary>For `percentage`.</summary>
    [JsonPropertyName("percentage")]
    public required double? Percentage { get; init; }

    /// <summary>For `fixed_amount`, in the business's currency. Null when it has no amount in it.</summary>
    [JsonPropertyName("amount_off")]
    public required Money? AmountOff { get; init; }

    [JsonPropertyName("cycles_total")]
    public required long? CyclesTotal { get; init; }

    [JsonPropertyName("cycles_remaining")]
    public required long? CyclesRemaining { get; init; }
}

/// <summary>The coupon on a membership.</summary>
public sealed record MembershipCouponState
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("membership_id")]
    public required string MembershipId { get; init; }

    /// <summary>Whether the membership can take a coupon: one that ended cannot.</summary>
    [JsonPropertyName("available")]
    public required bool Available { get; init; }

    /// <summary>The fee before the coupon.</summary>
    [JsonPropertyName("fee")]
    public required Money? Fee { get; init; }

    /// <summary>When the next fee is due: the first a new coupon discounts.</summary>
    [JsonPropertyName("next_charge_at")]
    public required string? NextChargeAt { get; init; }

    /// <summary>The last fee the coupon discounts. Null while it lasts forever, and without a coupon.</summary>
    [JsonPropertyName("ends_at")]
    public required string? EndsAt { get; init; }

    /// <summary>The coupon on it. Null when it has none.</summary>
    [JsonPropertyName("coupon")]
    public required MembershipCouponStateCoupon? Coupon { get; init; }
}

public sealed record MembershipCreateScheduleItem
{
    /// <summary>The weekly schedule, from `GET /class-schedules`.</summary>
    [JsonPropertyName("schedule_id")]
    public required string ScheduleId { get; init; }

    /// <summary>One of the schedule's days, from 0 (Sunday) to 6 (Saturday).</summary>
    [JsonPropertyName("weekday")]
    public required long Weekday { get; init; }
}

public sealed record MembershipCreate
{
    /// <summary>Who becomes a member: the customer's `id`, or `ext:` followed by your `external_id`. Create the customer first with `PUT /customers/{id}`.</summary>
    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    /// <summary>The plan, from `GET /membership-plans`.</summary>
    [JsonPropertyName("plan_id")]
    public required string PlanId { get; init; }

    /// <summary>How the first period is paid. `cash`, `bank_transfer`, `card` and `other`: your system already collected it, and Wonkka writes the payment down and starts the membership as `active`. `online`: Wonkka sends the customer a payment link on WhatsApp, and the membership is `past_due` until they pay. `online_transfer` does the same with a transfer to the business's account at Cresium, which Wonkka confirms by itself. Where the location collects online with Mercado Pago and the plan renews by months or years, paying that first fee also starts the automatic debit: Mercado Pago charges each following period by itself. One of: "cash", "bank_transfer", "card", "other", "online", "online_transfer".</summary>
    [JsonPropertyName("payment_method")]
    public required string PaymentMethod { get; init; }

    /// <summary>The first day of the period paid, as `YYYY-MM-DD` in the location's time zone. Left out, today. The period lasts one interval of the plan, or runs to the plan's billing day when it has one.</summary>
    [JsonPropertyName("starts_on")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StartsOn { get; init; }

    /// <summary>The customer's document number, for a plan that asks for one (`requires_document`). Saved to the customer only when their profile has none.</summary>
    [JsonPropertyName("document")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Document { get; init; }

    /// <summary>For a member who already pays the business, brought over from another system: the last day they paid for, as `YYYY-MM-DD` in the location's time zone. The membership starts `active` through that day, no payment is written down and the customer gets no message; renewals run from there. Not with `payment_method: online` or `online_transfer`, and `starts_on` is not read.</summary>
    [JsonPropertyName("current_period_end")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CurrentPeriodEnd { get; init; }

    /// <summary>The class days and times the member keeps, saved with the fee so they are seated at once. A time that filled up meanwhile leaves the schedule unsaved and the membership in: read `fixed_slots` and set it again with `PUT /memberships/{id}/schedule`.</summary>
    [JsonPropertyName("schedule")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<MembershipCreateScheduleItem>? Schedule { get; init; }
}

public sealed record MembershipList : IPage<Membership>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Membership> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record MembershipPause
{
    /// <summary>Why it is paused. Kept with the pause; the team reads it.</summary>
    [JsonPropertyName("reason")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Reason { get; init; }

    /// <summary>The day the member plans to be back, as `YYYY-MM-DD` in the location's time zone, after today. Wonkka resumes the membership that day. Left out, it stays paused until it is resumed.</summary>
    [JsonPropertyName("resumes_on")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ResumesOn { get; init; }
}

public sealed record MembershipPlanList : IPage<MembershipPlan>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<MembershipPlan> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record MembershipRenew
{
    /// <summary>How the fee is paid. `cash`, `bank_transfer`, `card` and `other`: your system already collected it, and Wonkka writes the payment down and extends the membership. `online`: Wonkka sends the customer a payment link on WhatsApp, and the period is extended when they pay. `online_transfer` does the same with a transfer to the business's account at Cresium, which Wonkka confirms by itself. A membership on automatic debit is charged by Mercado Pago each period: renewing it here ends that debit, and an `online` fee paid on Mercado Pago starts a new one. One of: "cash", "bank_transfer", "card", "other", "online", "online_transfer".</summary>
    [JsonPropertyName("payment_method")]
    public required string PaymentMethod { get; init; }

    /// <summary>Whether this fee is let off the plan's late fee. Left out, a fee paid late adds it.</summary>
    [JsonPropertyName("waive_late_fee")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? WaiveLateFee { get; init; }
}

public sealed record MembershipScheduleSlotsItem
{
    /// <summary>The weekly schedule, from `GET /class-schedules`.</summary>
    [JsonPropertyName("schedule_id")]
    public required string ScheduleId { get; init; }

    /// <summary>One of the schedule's days, from 0 (Sunday) to 6 (Saturday).</summary>
    [JsonPropertyName("weekday")]
    public required long Weekday { get; init; }
}

public sealed record MembershipSchedule
{
    /// <summary>Every day and time the member keeps after this request. Empty drops them all.</summary>
    [JsonPropertyName("slots")]
    public required IReadOnlyList<MembershipScheduleSlotsItem> Slots { get; init; }
}

public sealed record MessageMedia
{
    /// <summary>One of: "audio", "document", "image", "video".</summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    [JsonPropertyName("mime_type")]
    public required string? MimeType { get; init; }

    [JsonPropertyName("filename")]
    public required string? Filename { get; init; }

    /// <summary>The link the panel opens the file with. It answers a member of the team signed in to Wonkka, not an API key.</summary>
    [JsonPropertyName("url")]
    public required string Url { get; init; }
}

/// <summary>One WhatsApp message of a conversation.</summary>
public sealed record Message
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("conversation_id")]
    public required string ConversationId { get; init; }

    /// <summary>`inbound` came from the customer, `outbound` went to them. One of: "inbound", "outbound".</summary>
    [JsonPropertyName("direction")]
    public required string Direction { get; init; }

    /// <summary>Who wrote it. One of: "customer", "assistant", "team".</summary>
    [JsonPropertyName("sender")]
    public required string Sender { get; init; }

    /// <summary>The person of the team who wrote it, when one did from the panel.</summary>
    [JsonPropertyName("author")]
    public required string? Author { get; init; }

    /// <summary>WhatsApp's kind of message: `text`, `image`, `audio`, `video`, `document`, `interactive`, `template`, `reaction` and others.</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>What it says, as the panel shows it: the text, a media file's caption, a reaction's emoji. Empty for media sent alone.</summary>
    [JsonPropertyName("text")]
    public required string Text { get; init; }

    /// <summary>The file it carries. Null for a text.</summary>
    [JsonPropertyName("media")]
    public required MessageMedia? Media { get; init; }

    /// <summary>How far it got, as WhatsApp reports it: `received` for an inbound one; `accepted`, `sent`, `delivered`, `read` or `failed` for an outbound one.</summary>
    [JsonPropertyName("status")]
    public required string? Status { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }
}

public sealed record MessageList : IPage<Message>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Message> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record MessageSend
{
    /// <summary>What to tell the customer, as plain text.</summary>
    [JsonPropertyName("text")]
    public required string Text { get; init; }
}

/// <summary>An amount of money.</summary>
public sealed record Money
{
    /// <summary>The amount in the currency's minor unit, as an integer: 140000 is 1,400.00.</summary>
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    /// <summary>ISO 4217 currency code.</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
}

/// <summary>Whether an answer of a product option can be ordered now.</summary>
public sealed record OptionAnswerAvailability
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    /// <summary>The option the answer belongs to.</summary>
    [JsonPropertyName("option_id")]
    public required string OptionId { get; init; }

    [JsonPropertyName("label")]
    public required string Label { get; init; }

    [JsonPropertyName("available")]
    public required bool Available { get; init; }
}

public sealed record OptionAnswerAvailabilityList : IPage<OptionAnswerAvailability>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<OptionAnswerAvailability> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record OptionAnswerAvailabilityRequestAnswersItem
{
    /// <summary>The answer's `id`, as the product's `options` list it.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>`false` marks it sold out: no order takes it, on WhatsApp, in the panel or here, until it is `true` again.</summary>
    [JsonPropertyName("available")]
    public required bool Available { get; init; }
}

public sealed record OptionAnswerAvailabilityRequest
{
    [JsonPropertyName("answers")]
    public required IReadOnlyList<OptionAnswerAvailabilityRequestAnswersItem> Answers { get; init; }
}

public sealed record OrderFulfillmentCoordinates
{
    [JsonPropertyName("latitude")]
    public required double Latitude { get; init; }

    [JsonPropertyName("longitude")]
    public required double Longitude { get; init; }
}

public sealed record OrderFulfillmentDeliveryWindow
{
    /// <summary>The delivery slot it was placed in.</summary>
    [JsonPropertyName("slot_id")]
    public required string SlotId { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("starts_at")]
    public required string StartsAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("ends_at")]
    public required string EndsAt { get; init; }
}

public sealed record OrderFulfillment
{
    /// <summary>How it reaches the customer; `dine_in` is eaten at a table of the location. One of: "pickup", "delivery", "shipping", "dine_in".</summary>
    [JsonPropertyName("mode")]
    public required string Mode { get; init; }

    /// <summary>Where the order is on its way to the customer. One of: "pending", "accepted", "preparing", "ready", "delivering", "delivered", "canceled".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>When the customer asked for it; null is as soon as possible.</summary>
    [JsonPropertyName("scheduled_for")]
    public required string? ScheduledFor { get; init; }

    [JsonPropertyName("address")]
    public required string? Address { get; init; }

    /// <summary>Where it goes on the map, when the customer shared their location on WhatsApp. Null when only an address was written.</summary>
    [JsonPropertyName("coordinates")]
    public required OrderFulfillmentCoordinates? Coordinates { get; init; }

    /// <summary>Floor, apartment and what the courier needs to know.</summary>
    [JsonPropertyName("notes")]
    public required string? Notes { get; init; }

    /// <summary>The window the delivery goes in, for a business that delivers at set times. Null for any other order.</summary>
    [JsonPropertyName("delivery_window")]
    public required OrderFulfillmentDeliveryWindow? DeliveryWindow { get; init; }
}

public sealed record OrderCustomer
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    [JsonPropertyName("phone")]
    public required string? Phone { get; init; }
}

public sealed record OrderItemsItemAnswersItem
{
    /// <summary>The answer of the product's option. Null when the business deleted it since.</summary>
    [JsonPropertyName("answer_id")]
    public required string? AnswerId { get; init; }

    /// <summary>What was asked, as it read when the order was placed.</summary>
    [JsonPropertyName("question")]
    public required string Question { get; init; }

    /// <summary>What was answered, as it read then.</summary>
    [JsonPropertyName("answer")]
    public required string Answer { get; init; }

    /// <summary>How many units of the line took it.</summary>
    [JsonPropertyName("quantity")]
    public required long Quantity { get; init; }

    /// <summary>What it added to each unit, already inside `unit_price`.</summary>
    [JsonPropertyName("surcharge")]
    public required Money Surcharge { get; init; }
}

public sealed record OrderItemsItemComponentsItem
{
    [JsonPropertyName("product_id")]
    public required string ProductId { get; init; }

    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>Units the whole line delivers of it.</summary>
    [JsonPropertyName("quantity")]
    public required long Quantity { get; init; }
}

public sealed record OrderItemsItem
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("product_id")]
    public required string? ProductId { get; init; }

    /// <summary>Your code for the product, as it is now.</summary>
    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    /// <summary>The item whose answer added this product to the order. Null for a product the customer ordered.</summary>
    [JsonPropertyName("parent_item_id")]
    public required string? ParentItemId { get; init; }

    /// <summary>The product's name when the order was placed.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("quantity")]
    public required long Quantity { get; init; }

    /// <summary>What a unit costs for the way the order is paid, before any discount.</summary>
    [JsonPropertyName("list_unit_price")]
    public required Money ListUnitPrice { get; init; }

    [JsonPropertyName("unit_price")]
    public required Money UnitPrice { get; init; }

    /// <summary>What a promotion or the discount code took off the line. `total` already has it taken off.</summary>
    [JsonPropertyName("discount")]
    public required Money Discount { get; init; }

    [JsonPropertyName("total")]
    public required Money Total { get; init; }

    [JsonPropertyName("notes")]
    public required string? Notes { get; init; }

    /// <summary>What the line answered to the product's options. A product an answer added is an item of its own.</summary>
    [JsonPropertyName("answers")]
    public required IReadOnlyList<OrderItemsItemAnswersItem> Answers { get; init; }

    /// <summary>What a bundle delivers: the products inside it, which carry no price of their own. Empty for any other product.</summary>
    [JsonPropertyName("components")]
    public required IReadOnlyList<OrderItemsItemComponentsItem> Components { get; init; }
}

public sealed record OrderPromotionsItem
{
    [JsonPropertyName("id")]
    public required string? Id { get; init; }

    /// <summary>As the promotion read when the order was priced.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>What it took off the order.</summary>
    [JsonPropertyName("amount")]
    public required Money Amount { get; init; }
}

public sealed record OrderDiningTable
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record OrderDining
{
    /// <summary>The table it is taken to. Null until they sit down, and on a bill at no table.</summary>
    [JsonPropertyName("table")]
    public required OrderDiningTable? Table { get; init; }

    /// <summary>The table bill it is on. Null until they sit down.</summary>
    [JsonPropertyName("bill_id")]
    public required string? BillId { get; init; }

    /// <summary>The table reservation it was ordered ahead for.</summary>
    [JsonPropertyName("reservation_id")]
    public required string? ReservationId { get; init; }
}

/// <summary>Products a customer ordered.</summary>
public sealed record Order
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    /// <summary>The order's number, as the business and the customer read it.</summary>
    [JsonPropertyName("reference")]
    public required string Reference { get; init; }

    /// <summary>Your own id for it, when your system created it through the API.</summary>
    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>`pending_payment` waits for the customer to pay; `confirmed` is an order to prepare; `completed` was delivered; `canceled` and `expired` will not happen. One of: "pending_payment", "confirmed", "completed", "canceled", "expired".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    [JsonPropertyName("fulfillment")]
    public required OrderFulfillment Fulfillment { get; init; }

    [JsonPropertyName("customer")]
    public required OrderCustomer? Customer { get; init; }

    [JsonPropertyName("items")]
    public required IReadOnlyList<OrderItemsItem> Items { get; init; }

    [JsonPropertyName("subtotal")]
    public required Money Subtotal { get; init; }

    [JsonPropertyName("discount")]
    public required Money Discount { get; init; }

    /// <summary>The discount code the order was priced with. Null when none was used, or when promotions saved more: they never add up.</summary>
    [JsonPropertyName("discount_code")]
    public required string? DiscountCode { get; init; }

    /// <summary>The promotions behind `discount`. Empty when a code or nothing applied.</summary>
    [JsonPropertyName("promotions")]
    public required IReadOnlyList<OrderPromotionsItem> Promotions { get; init; }

    [JsonPropertyName("delivery_fee")]
    public required Money DeliveryFee { get; init; }

    [JsonPropertyName("total")]
    public required Money Total { get; init; }

    /// <summary>What the business collected and still keeps, online or by hand: everything collected less `refunded`.</summary>
    [JsonPropertyName("paid")]
    public required Money Paid { get; init; }

    /// <summary>What was given back to the customer, of what they had paid.</summary>
    [JsonPropertyName("refunded")]
    public required Money Refunded { get; init; }

    /// <summary>What is still owed: `total` less everything collected, which is `paid` plus `refunded`, and never below 0. A refund does not reopen the debt: paid in full and then refunded in full, it reads `paid` 0, `refunded` the total and `balance` 0.</summary>
    [JsonPropertyName("balance")]
    public required Money Balance { get; init; }

    /// <summary>How the customer chose to pay. `cash` is paid when the order is picked up or delivered. One of: "online", "online_transfer", "bank_transfer", "cash".</summary>
    [JsonPropertyName("payment_method")]
    public required string? PaymentMethod { get; init; }

    [JsonPropertyName("notes")]
    public required string? Notes { get; init; }

    /// <summary>Where the order came from: WhatsApp, the panel (`dashboard`), the in-store counter, an import, this API or Wonkka itself. One of: "whatsapp", "dashboard", "counter", "import", "api", "system".</summary>
    [JsonPropertyName("source")]
    public required string Source { get; init; }

    /// <summary>Where it is eaten, for a `dine_in` order. Null for any other.</summary>
    [JsonPropertyName("dining")]
    public required OrderDining? Dining { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }

    [JsonPropertyName("confirmed_at")]
    public required string? ConfirmedAt { get; init; }

    /// <summary>When the business took the order to prepare it.</summary>
    [JsonPropertyName("accepted_at")]
    public required string? AcceptedAt { get; init; }

    /// <summary>When it was ready to be picked up or sent.</summary>
    [JsonPropertyName("ready_at")]
    public required string? ReadyAt { get; init; }

    /// <summary>When it was handed to the customer.</summary>
    [JsonPropertyName("delivered_at")]
    public required string? DeliveredAt { get; init; }

    [JsonPropertyName("canceled_at")]
    public required string? CanceledAt { get; init; }

    /// <summary>Why the business cancelled it, as the customer was told. Null for an order that is not cancelled, or that the customer cancelled.</summary>
    [JsonPropertyName("cancellation_reason")]
    public required string? CancellationReason { get; init; }

    [JsonPropertyName("completed_at")]
    public required string? CompletedAt { get; init; }
}

public sealed record OrderCancel
{
    /// <summary>Why it was cancelled. The customer is told this reason.</summary>
    [JsonPropertyName("reason")]
    public required string Reason { get; init; }

    /// <summary>Whether the customer is told on WhatsApp. Left out, they are.</summary>
    [JsonPropertyName("notify_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyCustomer { get; init; }
}

/// <summary>What a change did to an order and to what it owes.</summary>
public sealed record OrderChange
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    /// <summary>`false` when the request left the order as it was: nothing was written and nobody was told.</summary>
    [JsonPropertyName("changed")]
    public required bool Changed { get; init; }

    /// <summary>Whether its lines or its delivery fee were priced again. A new address or new notes alone change no price.</summary>
    [JsonPropertyName("repriced")]
    public required bool Repriced { get; init; }

    /// <summary>What the order added up to before the change.</summary>
    [JsonPropertyName("previous_total")]
    public required Money PreviousTotal { get; init; }

    [JsonPropertyName("total")]
    public required Money Total { get; init; }

    /// <summary>What was already collected for the order.</summary>
    [JsonPropertyName("paid")]
    public required Money Paid { get; init; }

    /// <summary>What is still owed after the change. A higher total leaves more owed; nothing is charged by this call.</summary>
    [JsonPropertyName("outstanding")]
    public required Money Outstanding { get; init; }

    /// <summary>What was collected over the new total. It is not refunded by this call: the team decides and refunds it from the panel.</summary>
    [JsonPropertyName("overpaid")]
    public required Money Overpaid { get; init; }

    /// <summary>What the change did to the order's payment request. `none`: no request was payable. `unchanged`: one is, and the total did not move. `replaced`: the request for the previous total was called off (its link no longer works) and the order was asked for again for the new total; the customer is sent the new link. `failed`: the previous request was called off and the change was saved, but the new link could not be created, so the order has no payment request: ask for it again or record the payment. One of: "none", "unchanged", "replaced", "failed".</summary>
    [JsonPropertyName("payment_request")]
    public required string PaymentRequest { get; init; }

    /// <summary>Where the customer pays the new request, when `payment_request` is `replaced` and it was asked for online. Null otherwise.</summary>
    [JsonPropertyName("checkout_url")]
    public required string? CheckoutUrl { get; init; }

    /// <summary>Whether the customer was told of the change on WhatsApp: a message with what the order has now, its total and, when it moved, where it goes. `false` when nothing changed, when `notify_customer` was `false`, when the business turned that message off, when the customer has no WhatsApp the business can write to or asked not to be written to, or when their last message to the business is more than 24 hours old.</summary>
    [JsonPropertyName("customer_notified")]
    public required bool CustomerNotified { get; init; }

    [JsonPropertyName("order")]
    public required Order Order { get; init; }
}

public sealed record OrderCreateItemsItemAnswersItem
{
    /// <summary>The `id` of an answer of one of the product's `options`.</summary>
    [JsonPropertyName("answer_id")]
    public required string AnswerId { get; init; }

    /// <summary>How many units of the line take it. Left out, all of them.</summary>
    [JsonPropertyName("quantity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? Quantity { get; init; }
}

public sealed record OrderCreateItemsItem
{
    /// <summary>The product's `id`, or `ext:` followed by your `external_id`.</summary>
    [JsonPropertyName("product_id")]
    public required string ProductId { get; init; }

    [JsonPropertyName("quantity")]
    public required long Quantity { get; init; }

    [JsonPropertyName("notes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Notes { get; init; }

    /// <summary>The answers to the product's `options`. An option left unanswered takes its default; a required one without a default must be answered.</summary>
    [JsonPropertyName("answers")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<OrderCreateItemsItemAnswersItem>? Answers { get; init; }
}

public sealed record OrderCreateFulfillment
{
    /// <summary>How it reaches the customer. Left out, the way the business uses by default. One of: "pickup", "delivery", "shipping".</summary>
    [JsonPropertyName("mode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Mode { get; init; }

    /// <summary>Where it goes; required for a delivery or a shipment.</summary>
    [JsonPropertyName("address")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Address { get; init; }

    /// <summary>Floor, apartment and what the courier needs to know.</summary>
    [JsonPropertyName("notes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Notes { get; init; }

    /// <summary>When the customer wants it, in UTC. Left out, as soon as possible.</summary>
    [JsonPropertyName("scheduled_for")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ScheduledFor { get; init; }

    /// <summary>The delivery zone the address is in, from `GET /delivery-options`. It can set the delivery fee. Only for a delivery.</summary>
    [JsonPropertyName("delivery_zone_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DeliveryZoneId { get; init; }

    /// <summary>The delivery slot the customer picked, from `GET /delivery-options`. Required for a delivery when the business delivers at set times; it takes the place of `scheduled_for`.</summary>
    [JsonPropertyName("delivery_slot_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DeliverySlotId { get; init; }

    /// <summary>The day the slot is taken on, as `YYYY-MM-DD` in the location's time zone. Left out, today when the business only takes orders for the same day.</summary>
    [JsonPropertyName("delivery_date")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DeliveryDate { get; init; }
}

public sealed record OrderCreate
{
    /// <summary>Your own id for the order. Sending the same one again creates nothing new and answers with the order already placed, so a retry is safe. An id another kind of record holds, or a record outside the key's location, is refused with `request.invalid` on `external_id`; so is the same id sent for a different customer by a key without `orders:read`.</summary>
    [JsonPropertyName("external_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExternalId { get; init; }

    /// <summary>Who orders: the customer's `id`, or `ext:` followed by your `external_id`. Create the customer first with `PUT /customers/{id}`.</summary>
    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    [JsonPropertyName("items")]
    public required IReadOnlyList<OrderCreateItemsItem> Items { get; init; }

    [JsonPropertyName("fulfillment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OrderCreateFulfillment? Fulfillment { get; init; }

    /// <summary>How the customer will pay, among the ways the business takes. Left out, the only way it takes; with several, one is required. One of: "online", "online_transfer", "bank_transfer", "cash".</summary>
    [JsonPropertyName("payment_method")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PaymentMethod { get; init; }

    [JsonPropertyName("discount_code")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DiscountCode { get; init; }

    [JsonPropertyName("notes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Notes { get; init; }

    /// <summary>Whether the customer is told on WhatsApp that the order was received. Left out, they are. An order that has to be paid ahead asks for its payment either way.</summary>
    [JsonPropertyName("notify_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyCustomer { get; init; }

    /// <summary>For a point of sale the team operates: `true` takes the order as the team would at the counter, even while intake is paused or under the minimum. Left out, `false`: the order is the customer's own, and those two rules refuse it with `order.rejected`. Every other rule (prices, stock, opening hours, what is paid ahead) applies either way.</summary>
    [JsonPropertyName("override_rules")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? OverrideRules { get; init; }
}

public sealed record OrderDelay
{
    /// <summary>How much later than it was promised.</summary>
    [JsonPropertyName("minutes")]
    public required long Minutes { get; init; }

    /// <summary>Why it runs late. The customer is told this reason.</summary>
    [JsonPropertyName("reason")]
    public required string Reason { get; init; }
}

public sealed record OrderList : IPage<Order>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Order> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

/// <summary>What was collected. Left out, it is everything the order still owes.</summary>
public sealed record OrderPaymentAmount
{
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
}

public sealed record OrderPayment
{
    /// <summary>How the customer paid. One of: "cash", "bank_transfer", "card", "other".</summary>
    [JsonPropertyName("method")]
    public required string Method { get; init; }

    /// <summary>What was collected. Left out, it is everything the order still owes.</summary>
    [JsonPropertyName("amount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OrderPaymentAmount? Amount { get; init; }

    /// <summary>Your id for the payment. Sending the same one again records nothing new, so a retry is safe.</summary>
    [JsonPropertyName("external_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExternalId { get; init; }

    [JsonPropertyName("note")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Note { get; init; }

    /// <summary>Whether the customer gets the receipt on WhatsApp. Left out, the business's own rule decides.</summary>
    [JsonPropertyName("notify_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyCustomer { get; init; }
}

public sealed record OrderProgress
{
    /// <summary>The step the order reached. Orders only move forward; `delivering` is for deliveries alone, and `pending` is only where an `undo` goes back to. One of: "pending", "accepted", "preparing", "ready", "delivering", "delivered".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>`true` takes back the last move made by mistake: `status` is then the step the order was at before it. It only works for a moment, until the customer is told about the move, and tells them nothing.</summary>
    [JsonPropertyName("undo")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Undo { get; init; }

    /// <summary>Whether the customer is told on WhatsApp. Left out, they are. A move made without telling them cannot be taken back with `undo`.</summary>
    [JsonPropertyName("notify_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyCustomer { get; init; }
}

public sealed record OrderQuoteFulfillment
{
    /// <summary>One of: "pickup", "delivery", "shipping", "dine_in".</summary>
    [JsonPropertyName("mode")]
    public required string Mode { get; init; }

    /// <summary>When the order would be for; null is as soon as possible.</summary>
    [JsonPropertyName("scheduled_for")]
    public required string? ScheduledFor { get; init; }
}

public sealed record OrderQuoteItemsItem
{
    [JsonPropertyName("product_id")]
    public required string ProductId { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("quantity")]
    public required long Quantity { get; init; }

    /// <summary>What a unit costs for the way the order is paid, before any discount.</summary>
    [JsonPropertyName("list_unit_price")]
    public required Money ListUnitPrice { get; init; }

    [JsonPropertyName("unit_price")]
    public required Money UnitPrice { get; init; }

    /// <summary>What a promotion or the discount code takes off the line.</summary>
    [JsonPropertyName("discount")]
    public required Money Discount { get; init; }

    [JsonPropertyName("total")]
    public required Money Total { get; init; }
}

public sealed record OrderQuotePromotionsItem
{
    [JsonPropertyName("id")]
    public required string? Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("amount")]
    public required Money Amount { get; init; }
}

public sealed record OrderQuoteBlockedByItem
{
    /// <summary>`intake_paused`: the business is not taking orders now. `below_minimum`: what goes to an address adds up to less than the minimum. `off_menu`: something in it is only sold at other hours (`menu_hours` in the order settings). One of: "intake_paused", "below_minimum", "off_menu".</summary>
    [JsonPropertyName("reason")]
    public required string Reason { get; init; }

    /// <summary>The reason as `order.rejected` would say it, in the workspace's language.</summary>
    [JsonPropertyName("detail")]
    public required string Detail { get; init; }
}

public sealed record OrderQuoteDelivery
{
    /// <summary>Whether the order reached free delivery.</summary>
    [JsonPropertyName("free")]
    public required bool Free { get; init; }

    /// <summary>From what amount of products it is free; null: never.</summary>
    [JsonPropertyName("free_from")]
    public required Money? FreeFrom { get; init; }

    /// <summary>What is still missing to reach free delivery.</summary>
    [JsonPropertyName("missing_for_free")]
    public required Money MissingForFree { get; init; }

    /// <summary>What the products must add up to; null: no minimum.</summary>
    [JsonPropertyName("minimum")]
    public required Money? Minimum { get; init; }

    /// <summary>What is missing to that minimum; 0 when reached. Above 0 the order is not taken, by the assistant or by `POST /orders`, unless it is sent with `override_rules`.</summary>
    [JsonPropertyName("short_of_minimum")]
    public required Money ShortOfMinimum { get; init; }
}

/// <summary>What an order would cost, without placing it.</summary>
public sealed record OrderQuote
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    [JsonPropertyName("fulfillment")]
    public required OrderQuoteFulfillment Fulfillment { get; init; }

    /// <summary>The lines the order would have. A product an answer adds is a line of its own, and a line whose units answer differently is split.</summary>
    [JsonPropertyName("items")]
    public required IReadOnlyList<OrderQuoteItemsItem> Items { get; init; }

    [JsonPropertyName("subtotal")]
    public required Money Subtotal { get; init; }

    [JsonPropertyName("discount")]
    public required Money Discount { get; init; }

    /// <summary>The discount code it is priced with, when it applies.</summary>
    [JsonPropertyName("discount_code")]
    public required string? DiscountCode { get; init; }

    /// <summary>A valid code that was sent and not used, because the promotions save the customer more.</summary>
    [JsonPropertyName("discount_code_set_aside")]
    public required string? DiscountCodeSetAside { get; init; }

    [JsonPropertyName("promotions")]
    public required IReadOnlyList<OrderQuotePromotionsItem> Promotions { get; init; }

    [JsonPropertyName("delivery_fee")]
    public required Money DeliveryFee { get; init; }

    [JsonPropertyName("total")]
    public required Money Total { get; init; }

    /// <summary>The way of paying it is priced for. One of: "online", "online_transfer", "bank_transfer", "cash".</summary>
    [JsonPropertyName("payment_method")]
    public required string? PaymentMethod { get; init; }

    /// <summary>Whether the order has to be paid before it is prepared: it would be created as `pending_payment`.</summary>
    [JsonPropertyName("payment_required")]
    public required bool PaymentRequired { get; init; }

    /// <summary>Why `POST /orders` would refuse this order as it was sent, though it has a price. Empty when it would be taken, and always empty when it was sent with `override_rules`.</summary>
    [JsonPropertyName("blocked_by")]
    public required IReadOnlyList<OrderQuoteBlockedByItem> BlockedBy { get; init; }

    /// <summary>The delivery's terms, for an order that goes to an address. Null for a pickup.</summary>
    [JsonPropertyName("delivery")]
    public required OrderQuoteDelivery? Delivery { get; init; }
}

public sealed record OrderReschedule
{
    /// <summary>The new moment the customer gets it, in UTC, inside the location's opening hours.</summary>
    [JsonPropertyName("scheduled_for")]
    public required string ScheduledFor { get; init; }

    /// <summary>Whether the customer is told on WhatsApp. Left out, they are.</summary>
    [JsonPropertyName("notify_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyCustomer { get; init; }
}

public sealed record OrderSettingsMenuHoursItemHours
{
    [JsonPropertyName("start_time")]
    public required string StartTime { get; init; }

    [JsonPropertyName("end_time")]
    public required string EndTime { get; init; }
}

public sealed record OrderSettingsMenuHoursItem
{
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>The days it runs on in the location's week, 0 being Sunday.</summary>
    [JsonPropertyName("weekdays")]
    public required IReadOnlyList<long> Weekdays { get; init; }

    [JsonPropertyName("hours")]
    public required OrderSettingsMenuHoursItemHours Hours { get; init; }

    [JsonPropertyName("product_ids")]
    public required IReadOnlyList<string> ProductIds { get; init; }

    [JsonPropertyName("category_ids")]
    public required IReadOnlyList<string> CategoryIds { get; init; }
}

/// <summary>Whether orders are being taken right now.</summary>
public sealed record OrderSettingsIntake
{
    /// <summary>Whether the business stopped taking orders for now. Meanwhile the assistant takes none and `POST /orders` answers `order.rejected`, unless the order is sent with `override_rules`.</summary>
    [JsonPropertyName("paused")]
    public required bool Paused { get; init; }

    /// <summary>When the pause lifts by itself; null while not paused, or until someone resumes it.</summary>
    [JsonPropertyName("paused_until")]
    public required string? PausedUntil { get; init; }
}

/// <summary>How a location takes orders.</summary>
public sealed record OrderSettings
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>The ways an order reaches the customer here. One of: "pickup", "delivery", "shipping".</summary>
    [JsonPropertyName("fulfillment_modes")]
    public required IReadOnlyList<string> FulfillmentModes { get; init; }

    /// <summary>The one an order takes when it names none. One of: "pickup", "delivery", "shipping".</summary>
    [JsonPropertyName("default_fulfillment_mode")]
    public required string DefaultFulfillmentMode { get; init; }

    /// <summary>Whether orders are only taken for today; otherwise they can be scheduled for a later day.</summary>
    [JsonPropertyName("same_day_only")]
    public required bool SameDayOnly { get; init; }

    /// <summary>What a delivery costs where a zone or a slot does not say otherwise.</summary>
    [JsonPropertyName("delivery_fee")]
    public required Money DeliveryFee { get; init; }

    /// <summary>What a delivery's products must add up to; null is no minimum. A zone may set its own.</summary>
    [JsonPropertyName("minimum_order")]
    public required Money? MinimumOrder { get; init; }

    /// <summary>From what amount of products the delivery is free; null is never.</summary>
    [JsonPropertyName("free_delivery_from")]
    public required Money? FreeDeliveryFrom { get; init; }

    /// <summary>The ways an order can be paid here. `cash` is paid when it is picked up or delivered, never for a shipment. One of: "online", "online_transfer", "bank_transfer", "cash".</summary>
    [JsonPropertyName("payment_methods")]
    public required IReadOnlyList<string> PaymentMethods { get; init; }

    /// <summary>Parts of the catalog only sold at some hours, on the location's clock. A product in several is sold during each; one in none, at any time.</summary>
    [JsonPropertyName("menu_hours")]
    public required IReadOnlyList<OrderSettingsMenuHoursItem> MenuHours { get; init; }

    /// <summary>Whether orders are being taken right now.</summary>
    [JsonPropertyName("intake")]
    public required OrderSettingsIntake Intake { get; init; }
}

public sealed record OrderUpdateItemsItemAnswersItem
{
    /// <summary>The `id` of an answer of one of the product's `options`.</summary>
    [JsonPropertyName("answer_id")]
    public required string AnswerId { get; init; }

    /// <summary>How many units of the line take it. Left out, all of them.</summary>
    [JsonPropertyName("quantity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? Quantity { get; init; }
}

public sealed record OrderUpdateItemsItem
{
    /// <summary>The product's `id`, or `ext:` followed by your `external_id`.</summary>
    [JsonPropertyName("product_id")]
    public required string ProductId { get; init; }

    [JsonPropertyName("quantity")]
    public required long Quantity { get; init; }

    [JsonPropertyName("notes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Notes { get; init; }

    /// <summary>The answers to the product's `options`. An option left unanswered takes its default; a required one without a default must be answered.</summary>
    [JsonPropertyName("answers")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<OrderUpdateItemsItemAnswersItem>? Answers { get; init; }
}

public sealed record OrderUpdateFulfillment
{
    /// <summary>Where it goes now, for a delivery or a shipment. On its own it changes no price.</summary>
    [JsonPropertyName("address")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Address { get; init; }

    /// <summary>Floor, apartment and what the courier needs to know, for a delivery. `null` or an empty text clears them.</summary>
    [JsonPropertyName("notes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Notes { get; init; }

    /// <summary>The delivery zone it goes to now, from `GET /delivery-options`: the delivery fee is ruled again for it, free delivery included. Left out, the order keeps the fee it was taken with. Only for a delivery that is not in a delivery slot.</summary>
    [JsonPropertyName("delivery_zone_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DeliveryZoneId { get; init; }
}

public sealed record OrderUpdate
{
    /// <summary>The lines the order has from now on: every product it keeps, with its quantity and answers, and any it adds. A line left out is removed. Left out altogether, the order's lines stay as they are.</summary>
    [JsonPropertyName("items")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<OrderUpdateItemsItem>? Items { get; init; }

    [JsonPropertyName("fulfillment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OrderUpdateFulfillment? Fulfillment { get; init; }

    /// <summary>Whether the customer is told on WhatsApp. Left out, they are. The message only goes out while they can be written to freely, within 24 hours of their last message to the business: `customer_notified` says whether it did.</summary>
    [JsonPropertyName("notify_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyCustomer { get; init; }

    /// <summary>For a point of sale the team operates: `true` lets the change leave a delivery under its minimum, as the team may. Left out, `false`: that is refused with `order.rejected`.</summary>
    [JsonPropertyName("override_rules")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? OverrideRules { get; init; }
}

public sealed record PaymentProviderDetailsCard
{
    [JsonPropertyName("brand")]
    public required string? Brand { get; init; }

    /// <summary>The last four digits, never more of the card.</summary>
    [JsonPropertyName("last_four")]
    public required string? LastFour { get; init; }
}

public sealed record PaymentProviderDetails
{
    /// <summary>How the provider says it was paid, in its own words: a card, or the bank transfer of the country.</summary>
    [JsonPropertyName("method_type")]
    public required string? MethodType { get; init; }

    /// <summary>The card it was paid with. Null otherwise.</summary>
    [JsonPropertyName("card")]
    public required PaymentProviderDetailsCard? Card { get; init; }

    /// <summary>How many installments the payer chose.</summary>
    [JsonPropertyName("installments")]
    public required long? Installments { get; init; }
}

public sealed record PaymentSettlement
{
    /// <summary>The currency the business is settled in. Every amount here is in it.</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>What the payment was worth before the provider's fees.</summary>
    [JsonPropertyName("gross")]
    public required Money Gross { get; init; }

    /// <summary>What the provider kept.</summary>
    [JsonPropertyName("fees")]
    public required Money Fees { get; init; }

    /// <summary>What reaches the business. Null while the provider is still working it out.</summary>
    [JsonPropertyName("net")]
    public required Money? Net { get; init; }

    /// <summary>The net once refunds and chargebacks took theirs.</summary>
    [JsonPropertyName("net_after_refunds")]
    public required Money? NetAfterRefunds { get; init; }

    /// <summary>The day the provider estimates the money can be withdrawn, as `YYYY-MM-DD`.</summary>
    [JsonPropertyName("available_on")]
    public required string? AvailableOn { get; init; }
}

public sealed record PaymentPays
{
    /// <summary>One of: "order", "booking", "enrollment", "membership", "work_order", "table_reservation".</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    [JsonPropertyName("id")]
    public required string Id { get; init; }
}

public sealed record PaymentTransfer
{
    [JsonPropertyName("alias")]
    public required string? Alias { get; init; }

    [JsonPropertyName("cvu")]
    public required string Cvu { get; init; }

    /// <summary>Who holds the CVU, as the customer's bank shows it before they send the money.</summary>
    [JsonPropertyName("holder")]
    public required string? Holder { get; init; }
}

/// <summary>Money asked of a customer, or collected from them.</summary>
public sealed record Payment
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>`pending` waits for the customer to pay; `pending_review` waits for the team: a transfer the customer reported, or a charge to check with the provider (it came for another amount, or twice); `paid` was collected; `refund_processing` is being given back; `refunded` was given back in full; `disputed` is a charge the customer contested; `failed`, `canceled` and `expired` collected nothing. One of: "pending", "pending_review", "paid", "refund_processing", "refunded", "disputed", "failed", "canceled", "expired".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>How it was paid: for a payment the team recorded, and for a live charge the team took at the counter or in the panel (`card`, or `bank_transfer` for a QR or CVU transfer). Null for one the customer paid online from a link. One of: "cash", "bank_transfer", "card", "other".</summary>
    [JsonPropertyName("method")]
    public required string? Method { get; init; }

    /// <summary>Who handled the money: `manual` was recorded by the team or by your system, `cresium`, `mercado_pago` and `stripe` collected it into the business's own account with them (a link the customer paid, or a live charge at the counter), and `other` is a provider the business used before. One of: "manual", "cresium", "mercado_pago", "stripe", "other".</summary>
    [JsonPropertyName("provider")]
    public required string Provider { get; init; }

    /// <summary>What part it pays: a `deposit` to hold a booking, the `full` amount, a `recurring` fee of a membership, or an `adjustment` after a change. One of: "deposit", "full", "recurring", "adjustment".</summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    [JsonPropertyName("amount")]
    public required Money Amount { get; init; }

    /// <summary>How much of it was given back to the customer.</summary>
    [JsonPropertyName("refunded")]
    public required Money Refunded { get; init; }

    /// <summary>What reached the business after the provider's fee. Null until the provider settles it, and for a manual payment.</summary>
    [JsonPropertyName("net")]
    public required Money? Net { get; init; }

    /// <summary>What the provider kept. Null while `net` is.</summary>
    [JsonPropertyName("fee")]
    public required Money? Fee { get; init; }

    /// <summary>When the provider said the money was settled.</summary>
    [JsonPropertyName("settled_at")]
    public required string? SettledAt { get; init; }

    /// <summary>What the provider says of how the customer paid, once it has it. Null for a manual payment and while the provider has said nothing.</summary>
    [JsonPropertyName("provider_details")]
    public required PaymentProviderDetails? ProviderDetails { get; init; }

    /// <summary>What the payment left the business, as its provider tells it. Null for a manual payment and until the provider does.</summary>
    [JsonPropertyName("settlement")]
    public required PaymentSettlement? Settlement { get; init; }

    /// <summary>Wonkka's own reference for the payment, the one the provider's records carry.</summary>
    [JsonPropertyName("reference")]
    public required string Reference { get; init; }

    /// <summary>Your id for the payment, when your system recorded it. Use it to address the payment as `ext:&lt;external_id&gt;`.</summary>
    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    /// <summary>What it pays for: an order, a booking, an enrollment, a membership, a work order or the deposit of a table reservation, by its `id`. Null for a payment asked for on its own.</summary>
    [JsonPropertyName("pays")]
    public required PaymentPays? Pays { get; init; }

    [JsonPropertyName("customer_id")]
    public required string? CustomerId { get; init; }

    /// <summary>The invoice issued for it, when there is one.</summary>
    [JsonPropertyName("invoice_id")]
    public required string? InvoiceId { get; init; }

    /// <summary>Where the customer pays, while the payment is `pending` and was asked for online. Null otherwise, and for a transfer: see `transfer`.</summary>
    [JsonPropertyName("checkout_url")]
    public required string? CheckoutUrl { get; init; }

    /// <summary>How the customer pays a transfer to the business's CVU at Cresium, while the payment is `pending`: the alias and CVU to give them as they are. Null otherwise.</summary>
    [JsonPropertyName("transfer")]
    public required PaymentTransfer? Transfer { get; init; }

    /// <summary>Until when it can be paid.</summary>
    [JsonPropertyName("expires_at")]
    public required string? ExpiresAt { get; init; }

    [JsonPropertyName("paid_at")]
    public required string? PaidAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }
}

public sealed record PaymentConfirm
{
    /// <summary>How the money arrived. Left out, `bank_transfer`. One of: "cash", "bank_transfer", "card", "other".</summary>
    [JsonPropertyName("method")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Method { get; init; }

    /// <summary>Your id for the payment, such as the bank's own.</summary>
    [JsonPropertyName("external_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExternalId { get; init; }

    [JsonPropertyName("note")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Note { get; init; }

    /// <summary>Whether the customer gets the receipt on WhatsApp. Left out, the business's own rule decides.</summary>
    [JsonPropertyName("notify_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyCustomer { get; init; }
}

public sealed record PaymentList : IPage<Payment>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Payment> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record PaymentReject
{
    /// <summary>Why the transfer is not taken. The customer reads it.</summary>
    [JsonPropertyName("reason")]
    public required string Reason { get; init; }
}

public sealed record PaymentRequest
{
    /// <summary>The order: its `id`, or `ext:` followed by your `external_id` to ask payment for.</summary>
    [JsonPropertyName("order_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OrderId { get; init; }

    /// <summary>The booking: its `id`, or `ext:` followed by your `external_id` to ask payment for.</summary>
    [JsonPropertyName("booking_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BookingId { get; init; }

    /// <summary>The enrollment, by its `id` to ask payment for.</summary>
    [JsonPropertyName("enrollment_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? EnrollmentId { get; init; }

    /// <summary>The work order, by its `id` to ask payment for.</summary>
    [JsonPropertyName("work_order_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? WorkOrderId { get; init; }
}

public sealed record PaymentVoid
{
    /// <summary>Why it is annulled. The team reads it in the payment.</summary>
    [JsonPropertyName("reason")]
    public required string Reason { get; init; }

    /// <summary>Whether what it paid for goes back to waiting for payment (`true`) or stays confirmed (`false`). Left out, it stays confirmed.</summary>
    [JsonPropertyName("reopen")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Reopen { get; init; }
}

public sealed record ProductPaymentPricesItem
{
    /// <summary>One of: "online", "online_transfer", "bank_transfer", "cash".</summary>
    [JsonPropertyName("payment_method")]
    public required string PaymentMethod { get; init; }

    [JsonPropertyName("price")]
    public required Money Price { get; init; }
}

public sealed record ProductScheduledPrice
{
    [JsonPropertyName("price")]
    public required Money Price { get; init; }

    /// <summary>The day it holds from, as `YYYY-MM-DD` in the location's time zone.</summary>
    [JsonPropertyName("effective_on")]
    public required string EffectiveOn { get; init; }
}

public sealed record ProductComponentsItem
{
    [JsonPropertyName("product_id")]
    public required string ProductId { get; init; }

    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>Units of it in one bundle.</summary>
    [JsonPropertyName("quantity")]
    public required long Quantity { get; init; }
}

public sealed record ProductCategory
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record ProductSoldOut
{
    /// <summary>When it comes back by itself. Null: once someone says it is back.</summary>
    [JsonPropertyName("until")]
    public required string? Until { get; init; }
}

/// <summary>Something the business sells.</summary>
public sealed record Product
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>Your own code for the product (its SKU). Unique in the location. Use it to address the product as `ext:&lt;external_id&gt;`.</summary>
    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>Other names customers use for it; the WhatsApp assistant understands them and its search finds it by them. Up to 8, 40 characters each.</summary>
    [JsonPropertyName("alternate_names")]
    public required IReadOnlyList<string> AlternateNames { get; init; }

    [JsonPropertyName("description")]
    public required string? Description { get; init; }

    /// <summary>A public link to the product's photo, as customers get it on WhatsApp. It changes when the photo does. Null when it has none.</summary>
    [JsonPropertyName("image_url")]
    public required string? ImageUrl { get; init; }

    /// <summary>`item` is sold as is. `family` groups variants and is never sold itself. `bundle` is sold at its own price and delivers other products. One of: "item", "family", "bundle".</summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary>The family this product is a variant of, if any.</summary>
    [JsonPropertyName("parent_id")]
    public required string? ParentId { get; init; }

    /// <summary>What tells this variant apart inside its family.</summary>
    [JsonPropertyName("variant_label")]
    public required string? VariantLabel { get; init; }

    /// <summary>The list price. Null when the product has no price yet.</summary>
    [JsonPropertyName("price")]
    public required Money? Price { get; init; }

    /// <summary>Units on hand. Null when the product is not counted, or is sold by date.</summary>
    [JsonPropertyName("stock")]
    public required long? Stock { get; init; }

    /// <summary>Units an order can still take: `stock` less what the orders being paid, prepared or already delivered hold. For a bundle, what its own count and its components' leave. Null when nothing limits it.</summary>
    [JsonPropertyName("available")]
    public required long? Available { get; init; }

    /// <summary>What the product costs paid a certain way, where that differs from `price`. Empty when it costs the same however it is paid.</summary>
    [JsonPropertyName("payment_prices")]
    public required IReadOnlyList<ProductPaymentPricesItem> PaymentPrices { get; init; }

    /// <summary>The next list price the business scheduled, which an order for that day or later already pays. Null when none is scheduled.</summary>
    [JsonPropertyName("scheduled_price")]
    public required ProductScheduledPrice? ScheduledPrice { get; init; }

    /// <summary>What one unit of a bundle delivers. Empty for any other product.</summary>
    [JsonPropertyName("components")]
    public required IReadOnlyList<ProductComponentsItem> Components { get; init; }

    /// <summary>The catalog category it is listed under.</summary>
    [JsonPropertyName("category")]
    public required ProductCategory? Category { get; init; }

    /// <summary>Set while the business marked it as run out, whatever its `stock` says: `available` is 0 meanwhile. Null when it is not. One that comes back by itself sends no event.</summary>
    [JsonPropertyName("sold_out")]
    public required ProductSoldOut? SoldOut { get; init; }

    /// <summary>Whether customers can be offered the product.</summary>
    [JsonPropertyName("active")]
    public required bool Active { get; init; }

    /// <summary>Whether the business recommends it first.</summary>
    [JsonPropertyName("featured")]
    public required bool Featured { get; init; }

    /// <summary>For food: who it suits, such as `gluten_free`, and the allergens it contains, such as `contains_milk`. Empty means the business has not said, never that it contains none. One of: "gluten_free", "vegan", "vegetarian", "lactose_free", "contains_gluten", "contains_milk", "contains_egg", "contains_fish", "contains_shellfish", "contains_peanuts", "contains_nuts", "contains_soy", "contains_sesame", "contains_sulphites".</summary>
    [JsonPropertyName("food_labels")]
    public required IReadOnlyList<string> FoodLabels { get; init; }

    /// <summary>What the business asks about each unit ordered, such as its scent or whether the customer brings a container. Send the answers picked in the order's `items[].answers`. Empty when it asks nothing.</summary>
    [JsonPropertyName("options")]
    public required IReadOnlyList<ProductOption> Options { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }
}

public sealed record ProductAvailabilityList : IPage<Product>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Product> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record ProductAvailabilityRequestProductsItem
{
    /// <summary>The product's `id`, or `ext:` followed by your `external_id`.</summary>
    [JsonPropertyName("product_id")]
    public required string ProductId { get; init; }

    /// <summary>`false` marks it sold out: nobody can order it, on WhatsApp, the digital menu, the counter or here. `true` puts it back.</summary>
    [JsonPropertyName("available")]
    public required bool Available { get; init; }

    /// <summary>For one sold out: `today` puts it back by itself the next morning, at 6 on the location's clock; `back` waits until it is made available again. Left out, `today`. One of: "today", "back".</summary>
    [JsonPropertyName("until")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Until { get; init; }
}

public sealed record ProductAvailabilityRequest
{
    [JsonPropertyName("products")]
    public required IReadOnlyList<ProductAvailabilityRequestProductsItem> Products { get; init; }
}

public sealed record ProductDeleted
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("deleted")]
    public required bool Deleted { get; init; }
}

public sealed record ProductList : IPage<Product>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Product> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record ProductOptionAnswersItem
{
    /// <summary>Send it as `answer_id` when creating an order.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>Your own id for the answer, unique in its option.</summary>
    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("label")]
    public required string Label { get; init; }

    /// <summary>What it adds to the price of each unit that takes it.</summary>
    [JsonPropertyName("surcharge")]
    public required Money Surcharge { get; init; }

    /// <summary>A product of the catalog the answer adds to the order, one per unit that takes it, at that product's price.</summary>
    [JsonPropertyName("adds_product_id")]
    public required string? AddsProductId { get; init; }

    /// <summary>Taken when the order does not answer the option.</summary>
    [JsonPropertyName("default")]
    public required bool Default { get; init; }

    /// <summary>False while it ran out: an order cannot take it until the business turns it back on.</summary>
    [JsonPropertyName("available")]
    public required bool Available { get; init; }

    /// <summary>The section the answer is listed under, such as a family of flavors.</summary>
    [JsonPropertyName("group")]
    public required string? Group { get; init; }
}

/// <summary>Something the business asks about a product when it is ordered.</summary>
public sealed record ProductOption
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>Your own id for the option, when you gave it one with `PUT /products/{id}/options`.</summary>
    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    /// <summary>The option's short name, as the business calls it.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>What the customer is asked.</summary>
    [JsonPropertyName("question")]
    public required string Question { get; init; }

    /// <summary>Whether an order must answer it. One with a default answer takes it when the order sends none.</summary>
    [JsonPropertyName("required")]
    public required bool Required { get; init; }

    /// <summary>How many answers a line may take. With 1, each unit takes one answer and the units of a line may answer differently.</summary>
    [JsonPropertyName("max_choices")]
    public required long MaxChoices { get; init; }

    [JsonPropertyName("answers")]
    public required IReadOnlyList<ProductOptionAnswersItem> Answers { get; init; }
}

public sealed record ProductOptionsSyncRequest
{
    /// <summary>Up to 20 options, by your ids.</summary>
    [JsonPropertyName("options")]
    public required IReadOnlyList<ProductOptionWrite> Options { get; init; }

    /// <summary>Left out, nothing you did not name is touched. `true` makes the request the whole truth for what your system made: an option of the product you did not name stops being asked for it, and is deleted when it has an `external_id` and no other product or category uses it; an answer with an `external_id` that you did not name is deleted from the options you sent. Options and answers made in the panel, which have no `external_id`, are never deleted.</summary>
    [JsonPropertyName("replace")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Replace { get; init; }
}

/// <summary>What it adds to the price of each unit that takes it. Not together with `adds_product_id`.</summary>
public sealed record ProductOptionWriteAnswersItemSurcharge
{
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    /// <summary>Must be the workspace's currency.</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
}

public sealed record ProductOptionWriteAnswersItem
{
    /// <summary>Your own id for the answer, unique in its option. It decides which answer is updated; a new one adds an answer.</summary>
    [JsonPropertyName("external_id")]
    public required string ExternalId { get; init; }

    /// <summary>Required for a new answer.</summary>
    [JsonPropertyName("label")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Label { get; init; }

    /// <summary>What it adds to the price of each unit that takes it. Not together with `adds_product_id`.</summary>
    [JsonPropertyName("surcharge")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ProductOptionWriteAnswersItemSurcharge? Surcharge { get; init; }

    /// <summary>A product sold as is that the answer adds to the order, one per unit that takes it: its `id`, or `ext:` followed by your `external_id`. `null` stops adding it.</summary>
    [JsonPropertyName("adds_product_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> AddsProductId { get; init; }

    /// <summary>Taken when the order does not answer the option.</summary>
    [JsonPropertyName("default")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Default { get; init; }

    /// <summary>False while it ran out: kept, but no order can take it. Left out, a new answer is available and an existing one keeps what it had.</summary>
    [JsonPropertyName("available")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Available { get; init; }

    /// <summary>The section the answer is listed under, such as a family of flavors. `null` takes it out of its section.</summary>
    [JsonPropertyName("group")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Group { get; init; }
}

public sealed record ProductOptionWrite
{
    /// <summary>Your own id for the option, unique in the location. It decides which option is updated; a new one creates an option.</summary>
    [JsonPropertyName("external_id")]
    public required string ExternalId { get; init; }

    /// <summary>The option's short name, as the business calls it. Required for a new option.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>What the customer is asked. Required for a new option.</summary>
    [JsonPropertyName("question")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Question { get; init; }

    /// <summary>Whether an order must answer it. True for a new option when left out.</summary>
    [JsonPropertyName("required")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Required { get; init; }

    /// <summary>How many answers a line may take; 1 for a new option when left out.</summary>
    [JsonPropertyName("max_choices")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? MaxChoices { get; init; }

    /// <summary>How many answers this product takes, when it is not the option's `max_choices`: a 1/4 kg takes 3 flavors where the kilo takes 4. Only with several answers allowed. `null` goes back to the option's own; left out, it stays as it is.</summary>
    [JsonPropertyName("product_max_choices")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<long?> ProductMaxChoices { get; init; }

    /// <summary>The answers to add or update, by your ids. A new option needs at least one.</summary>
    [JsonPropertyName("answers")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ProductOptionWriteAnswersItem>? Answers { get; init; }
}

public sealed record ProductStockAdjustRequest
{
    /// <summary>Units that came in (positive) or went out (negative). The product's count moves by this much, whatever it is now.</summary>
    [JsonPropertyName("delta")]
    public required long Delta { get; init; }

    /// <summary>Why. `received`: stock came in. `sold_elsewhere`: units sold outside Wonkka, at a counter or another channel. `damaged`: broken, expired or lost. `count`: a recount found a difference. `correction`: anything else. One of: "received", "sold_elsewhere", "damaged", "correction", "count".</summary>
    [JsonPropertyName("reason")]
    public required string Reason { get; init; }

    /// <summary>A line the team reads in the product's stock history.</summary>
    [JsonPropertyName("note")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Note { get; init; }

    /// <summary>Your own id for the adjustment. Sending the same one again for the product moves nothing and answers with the product as it is, so a retry is safe.</summary>
    [JsonPropertyName("external_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExternalId { get; init; }
}

/// <summary>What a sync changed.</summary>
public sealed record ProductSync
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    /// <summary>Products that did not exist.</summary>
    [JsonPropertyName("created")]
    public required long Created { get; init; }

    /// <summary>Products that were changed.</summary>
    [JsonPropertyName("updated")]
    public required long Updated { get; init; }

    /// <summary>Products left as they were; each result says why.</summary>
    [JsonPropertyName("skipped")]
    public required long Skipped { get; init; }

    /// <summary>Images Wonkka is copying in the background.</summary>
    [JsonPropertyName("images_queued")]
    public required long ImagesQueued { get; init; }

    /// <summary>One per product sent, in the order they were sent.</summary>
    [JsonPropertyName("results")]
    public required IReadOnlyList<ProductSyncResult> Results { get; init; }
}

public sealed record ProductSyncRequest
{
    /// <summary>From 1 to 100 products.</summary>
    [JsonPropertyName("products")]
    public required IReadOnlyList<ProductWrite> Products { get; init; }
}

public sealed record ProductSyncResult
{
    [JsonPropertyName("external_id")]
    public required string ExternalId { get; init; }

    /// <summary>The product's id in Wonkka; null when it was skipped.</summary>
    [JsonPropertyName("id")]
    public required string? Id { get; init; }

    /// <summary>One of: "created", "updated", "skipped".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>Why it was skipped. `name_and_price_required`: the code is new and a product cannot be created without both (a family needs its name). `is_a_family`: the code belongs to a family, which groups variants and is not sold itself. `not_a_family`: it was sent as a family and the code belongs to a product. `advanced_catalog_required`: families, variants and bundles need the advanced catalog, which the workspace does not have. `parent_rejected`: no family has that `parent_external_id`, or another of its variants already has the label. `in_use`: it cannot be withdrawn while an answer of a product option adds it to orders. `components_rejected`: a bundle's `components` name a product that does not exist, a family, another bundle, a product sold by date or the bundle itself, or a product that is not a bundle yet was sent as one without them. `cannot_be_bundle`: the product is sold by date, or another bundle delivers it. `external_id_taken`: the code belongs to a service or a class of the location. One of: "name_and_price_required", "is_a_family", "not_a_family", "advanced_catalog_required", "parent_rejected", "in_use", "components_rejected", "cannot_be_bundle", "external_id_taken".</summary>
    [JsonPropertyName("reason")]
    public required string? Reason { get; init; }

    /// <summary>True when a `stock` was sent for a product sold by date, whose stock lives in each date.</summary>
    [JsonPropertyName("stock_ignored")]
    public required bool StockIgnored { get; init; }
}

/// <summary>The list price, in the minor unit. Required to create a product.</summary>
public sealed record ProductWritePrice
{
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    /// <summary>Must be the workspace's currency.</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
}

public sealed record ProductWriteComponentsItem
{
    /// <summary>The product one bundle delivers: its `id`, or `ext:` followed by your `external_id`. It may come earlier in the same request.</summary>
    [JsonPropertyName("product_id")]
    public required string ProductId { get; init; }

    /// <summary>Units of it in one bundle.</summary>
    [JsonPropertyName("quantity")]
    public required long Quantity { get; init; }
}

public sealed record ProductWritePaymentPricesItemPrice
{
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    /// <summary>Must be the workspace's currency.</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
}

public sealed record ProductWritePaymentPricesItem
{
    /// <summary>One of: "online", "online_transfer", "bank_transfer", "cash".</summary>
    [JsonPropertyName("payment_method")]
    public required string PaymentMethod { get; init; }

    [JsonPropertyName("price")]
    public required ProductWritePaymentPricesItemPrice Price { get; init; }
}

public sealed record ProductWrite
{
    /// <summary>Your own code for the product. It decides which product is updated; a new code creates one.</summary>
    [JsonPropertyName("external_id")]
    public required string ExternalId { get; init; }

    /// <summary>Required to create a product.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>Other names customers use for it; the WhatsApp assistant understands them and its search finds it by them. Up to 8, 40 characters each. The list replaces the one stored, without repeats or the name itself; send it empty to clear them. Left out, they stay as they are.</summary>
    [JsonPropertyName("alternate_names")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? AlternateNames { get; init; }

    /// <summary>The list price, in the minor unit. Required to create a product.</summary>
    [JsonPropertyName("price")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ProductWritePrice? Price { get; init; }

    /// <summary>Created when the location has no category by that name.</summary>
    [JsonPropertyName("category")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Category { get; init; }

    /// <summary>Units on hand; `null` stops counting. Left as it is when omitted, and for products sold by date.</summary>
    [JsonPropertyName("stock")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<long?> Stock { get; init; }

    [JsonPropertyName("description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Description { get; init; }

    /// <summary>Whether the business recommends it first.</summary>
    [JsonPropertyName("featured")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Featured { get; init; }

    /// <summary>For food: who it suits and the allergens it contains. The list replaces the one it had; left out, it stays. A dish that is `gluten_free` cannot also be `contains_gluten`. Families take none: each variant has its own. One of: "gluten_free", "vegan", "vegetarian", "lactose_free", "contains_gluten", "contains_milk", "contains_egg", "contains_fish", "contains_shellfish", "contains_peanuts", "contains_nuts", "contains_soy", "contains_sesame", "contains_sulphites".</summary>
    [JsonPropertyName("food_labels")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? FoodLabels { get; init; }

    /// <summary>`false` withdraws the product: customers are no longer offered it, and its history stays. `true` brings it back. Withdrawing a family withdraws its variants.</summary>
    [JsonPropertyName("active")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Active { get; init; }

    /// <summary>`family` creates or updates a family: a name that groups variants, with no price or stock of its own. `bundle` creates a bundle or turns a product into one: it is sold at its own price and delivers its `components`. Left out, a product sold as is, and a bundle stays a bundle. A product never becomes a family, nor a family a product. One of: "item", "family", "bundle".</summary>
    [JsonPropertyName("kind")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Kind { get; init; }

    /// <summary>What one unit of a bundle delivers, only with `kind` set to `bundle`. The list replaces the one the bundle had; left out, a bundle keeps its components. Each one is a product sold as is, counted from its own stock: not a family, another bundle or a product sold by date.</summary>
    [JsonPropertyName("components")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ProductWriteComponentsItem>? Components { get; init; }

    /// <summary>The `external_id` of the family this product is a variant of; the family may come earlier in the same request. `null` takes it out of its family. Left as it is when omitted.</summary>
    [JsonPropertyName("parent_external_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> ParentExternalId { get; init; }

    /// <summary>What tells this variant apart inside its family, unique in it. Only for a product with a family.</summary>
    [JsonPropertyName("variant_label")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> VariantLabel { get; init; }

    /// <summary>What the product costs paid a certain way. The list replaces the one the product had: send it empty to charge `price` however it is paid.</summary>
    [JsonPropertyName("payment_prices")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ProductWritePaymentPricesItem>? PaymentPrices { get; init; }

    /// <summary>A public `http(s)` address of a JPEG or PNG. Wonkka copies it in the background.</summary>
    [JsonPropertyName("image_url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ImageUrl { get; init; }
}

public sealed record ProfessionalWorkingHoursItem
{
    /// <summary>The day of the week, from 0 (Sunday) to 6 (Saturday).</summary>
    [JsonPropertyName("day_of_week")]
    public required long DayOfWeek { get; init; }

    /// <summary>When it opens, as `HH:MM` in the location's time zone.</summary>
    [JsonPropertyName("start_time")]
    public required string StartTime { get; init; }

    /// <summary>When it closes, as `HH:MM` in the location's time zone.</summary>
    [JsonPropertyName("end_time")]
    public required string EndTime { get; init; }
}

/// <summary>Someone of the team who attends bookings.</summary>
public sealed record Professional
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>Other names customers call this person by; the WhatsApp assistant understands them and its search finds the person by any of them. Up to 8, 40 characters each.</summary>
    [JsonPropertyName("alternate_names")]
    public required IReadOnlyList<string> AlternateNames { get; init; }

    /// <summary>Their photo, when they have one.</summary>
    [JsonPropertyName("avatar_url")]
    public required string? AvatarUrl { get; init; }

    /// <summary>`active` takes bookings; `inactive` is on leave and takes none for now; `archived` no longer works there. One of: "active", "inactive", "archived".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>The services this person attends.</summary>
    [JsonPropertyName("service_ids")]
    public required IReadOnlyList<string> ServiceIds { get; init; }

    /// <summary>The hours they usually work each week, in the location's time zone: their own when they have any, else the location's. Their hours changes (`GET /hours-changes`) replace them on their dates, and on the dates of one of the location's they work only what it leaves open. `GET /services/{id}/availability` reads all of it.</summary>
    [JsonPropertyName("working_hours")]
    public required IReadOnlyList<ProfessionalWorkingHoursItem> WorkingHours { get; init; }
}

public sealed record ProfessionalList : IPage<Professional>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Professional> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

/// <summary>What it does to each unit it applies to.</summary>
public sealed record PromotionDiscount
{
    /// <summary>`percentage` takes a share off each unit, `fixed` an amount off each unit, and `price` sets what each unit costs. One of: "percentage", "fixed", "price".</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>The share taken off, for `percentage`: 10 is 10%.</summary>
    [JsonPropertyName("percent")]
    public required double? Percent { get; init; }

    /// <summary>The amount off each unit for `fixed`, or the unit's price for `price`.</summary>
    [JsonPropertyName("amount")]
    public required Money? Amount { get; init; }
}

public sealed record PromotionHours
{
    [JsonPropertyName("start_time")]
    public required string StartTime { get; init; }

    [JsonPropertyName("end_time")]
    public required string EndTime { get; init; }
}

/// <summary>A discount the business gives without a code. Each line takes the one promotion that saves the most; promotions never add up with each other or with a discount code.</summary>
public sealed record Promotion
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>`active` applies to orders; `inactive` is switched off. One of: "active", "inactive".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>What it does to each unit it applies to.</summary>
    [JsonPropertyName("discount")]
    public required PromotionDiscount Discount { get; init; }

    /// <summary>Whether it applies to every product; otherwise only to `product_ids` and `category_ids`.</summary>
    [JsonPropertyName("applies_to_all")]
    public required bool AppliesToAll { get; init; }

    [JsonPropertyName("product_ids")]
    public required IReadOnlyList<string> ProductIds { get; init; }

    [JsonPropertyName("category_ids")]
    public required IReadOnlyList<string> CategoryIds { get; init; }

    /// <summary>Products inside what it targets that never take it; they still count toward its minimums.</summary>
    [JsonPropertyName("excluded_product_ids")]
    public required IReadOnlyList<string> ExcludedProductIds { get; init; }

    [JsonPropertyName("excluded_category_ids")]
    public required IReadOnlyList<string> ExcludedCategoryIds { get; init; }

    /// <summary>Units of what it targets the order needs; 1 is any amount.</summary>
    [JsonPropertyName("min_quantity")]
    public required long MinQuantity { get; init; }

    /// <summary>Units past which it stops; null is no limit.</summary>
    [JsonPropertyName("max_quantity")]
    public required long? MaxQuantity { get; init; }

    /// <summary>What the products it targets must add up to; 0 is any amount.</summary>
    [JsonPropertyName("min_subtotal")]
    public required Money MinSubtotal { get; init; }

    /// <summary>The ways of paying it runs for. Empty is any. One of: "online", "online_transfer", "bank_transfer", "cash".</summary>
    [JsonPropertyName("payment_methods")]
    public required IReadOnlyList<string> PaymentMethods { get; init; }

    /// <summary>The days it runs on in the location's week, 0 being Sunday.</summary>
    [JsonPropertyName("weekdays")]
    public required IReadOnlyList<long> Weekdays { get; init; }

    /// <summary>The hours it runs at on those days, on the location's clock; null is all day. Hours that end at or before they start go on past midnight.</summary>
    [JsonPropertyName("hours")]
    public required PromotionHours? Hours { get; init; }

    /// <summary>When it applies, no other promotion runs on the same order.</summary>
    [JsonPropertyName("exclusive")]
    public required bool Exclusive { get; init; }
}

public sealed record PromotionList : IPage<Promotion>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Promotion> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record QuoteCustomer
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    [JsonPropertyName("phone")]
    public required string? Phone { get; init; }
}

/// <summary>What the assistant quoted a customer before their order, kept as the PDF it sent.</summary>
public sealed record Quote
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    /// <summary>What the quote is called, as its PDF prints it.</summary>
    [JsonPropertyName("reference")]
    public required string Reference { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>Who it was quoted for. Null for someone who was not a customer of the business yet and never confirmed it.</summary>
    [JsonPropertyName("customer")]
    public required QuoteCustomer? Customer { get; init; }

    /// <summary>What the quote adds up to. Before delivery when it was sent ahead of the customer saying how they get their order.</summary>
    [JsonPropertyName("total")]
    public required Money Total { get; init; }

    /// <summary>The order it became, once the customer confirmed it. Null until then.</summary>
    [JsonPropertyName("order_id")]
    public required string? OrderId { get; init; }

    /// <summary>The quote as a PDF, as the customer received it. A public link: anyone who has it opens it, without the API key.</summary>
    [JsonPropertyName("pdf_url")]
    public required string PdfUrl { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }
}

public sealed record QuoteList : IPage<Quote>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Quote> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

/// <summary>Whose it is. Their name and phone are read from `GET /customers/{id}`, with its own scope.</summary>
public sealed record RecordRequestCustomer
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }
}

/// <summary>The record type.</summary>
public sealed record RecordRequestType
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>What the business calls it. Null when the type is `restricted`.</summary>
    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    /// <summary>Whether only some of the team may read its records. Its name then stays out of the API.</summary>
    [JsonPropertyName("restricted")]
    public required bool Restricted { get; init; }
}

/// <summary>A link a customer fills in a record from.</summary>
public sealed record RecordRequest
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>Whose it is. Their name and phone are read from `GET /customers/{id}`, with its own scope.</summary>
    [JsonPropertyName("customer")]
    public required RecordRequestCustomer Customer { get; init; }

    /// <summary>Who it is about, when it is someone the customer books for, such as their son. Null: the customer themselves.</summary>
    [JsonPropertyName("attendee_name")]
    public required string? AttendeeName { get; init; }

    /// <summary>The record type.</summary>
    [JsonPropertyName("type")]
    public required RecordRequestType Type { get; init; }

    [JsonPropertyName("booking_id")]
    public required string? BookingId { get; init; }

    /// <summary>`open` waits for the customer; `completed` was answered; `expired` ran past `expires_at`; `canceled` was called off. One of: "open", "completed", "expired", "canceled".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>The page where the customer fills in and signs the record. Whoever has it can answer for them: give it to the customer alone. Null once it is not `open`.</summary>
    [JsonPropertyName("url")]
    public required string? Url { get; init; }

    /// <summary>With `send`: `queued` is on its way on WhatsApp; `not_sent` could not go (the customer has no WhatsApp here or opted out, or the business turned that message off), so give them the `url` yourself. Null when it was not asked to be sent. One of: "queued", "not_sent".</summary>
    [JsonPropertyName("delivery")]
    public required string? Delivery { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("expires_at")]
    public required string ExpiresAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }
}

public sealed record RecordRequestCreate
{
    /// <summary>Who is asked: the customer's `id`, or `ext:` followed by your `external_id`.</summary>
    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    /// <summary>Which record, from `GET /record-types`: one whose `customer_fills` is true.</summary>
    [JsonPropertyName("record_type_id")]
    public required string RecordTypeId { get; init; }

    /// <summary>The customer's booking it is for, by its `id` or `ext:` and your `external_id`. The record then shows with that visit. When the booking is for someone else (`attendee_name`), the record asked for is theirs.</summary>
    [JsonPropertyName("booking_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BookingId { get; init; }

    /// <summary>Whose record it is, when it is someone the customer books for and there is no booking to say so. Leave it out with `booking_id`.</summary>
    [JsonPropertyName("attendee_name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AttendeeName { get; init; }

    /// <summary>Whether Wonkka sends the link to the customer on WhatsApp. Left out or `false`, nothing is sent and `url` is yours to give them.</summary>
    [JsonPropertyName("send")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Send { get; init; }
}

/// <summary>A kind of record the business keeps about its customers, with its rules. Its document and fields are not part of the API.</summary>
public sealed record RecordType
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>What the business calls it. Null when the type is `restricted`: the panel shows which one has this `id`.</summary>
    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    /// <summary>Whether only some of the team may read its records (managers, or who wrote each one). Its name and its records stay out of the API; whether a customer has it does not.</summary>
    [JsonPropertyName("restricted")]
    public required bool Restricted { get; init; }

    /// <summary>`once`: one in force per customer, such as a medical clearance. `visit`: an entry per visit, which is never asked for and never expires. One of: "once", "visit".</summary>
    [JsonPropertyName("frequency")]
    public required string Frequency { get; init; }

    /// <summary>Whether the customer fills it in from a link, which is what `POST /record-requests` gives. Otherwise only the team does, in the panel.</summary>
    [JsonPropertyName("customer_fills")]
    public required bool CustomerFills { get; init; }

    /// <summary>`never` expires; `months` after its date (`validity_months`); or on the `date` written on each record. One of: "never", "months", "date".</summary>
    [JsonPropertyName("expiry")]
    public required string Expiry { get; init; }

    /// <summary>How long it is valid, when `expiry` is `months`.</summary>
    [JsonPropertyName("validity_months")]
    public required long? ValidityMonths { get; init; }

    /// <summary>Whether the customer is asked for a new one on WhatsApp before it expires.</summary>
    [JsonPropertyName("reminds_expiry")]
    public required bool RemindsExpiry { get; init; }

    /// <summary>What a booking does when the customer has none in force. `ask` sends them the link after booking. `require` refuses what the customer books on their own until it is complete, with the assistant or with `POST /bookings` (`booking.rejected`); the team still can, and so does `override_rules`. An enrollment made with `POST /enrollments` is the team's, and is not stopped. One of: "none", "ask", "require".</summary>
    [JsonPropertyName("booking_rule")]
    public required string BookingRule { get; init; }

    /// <summary>The services `booking_rule` is about. Null: every service, or no rule.</summary>
    [JsonPropertyName("booking_service_ids")]
    public required IReadOnlyList<string>? BookingServiceIds { get; init; }

    /// <summary>`block`: the door does not let in who has none in force (`record_required` in an access check). One of: "none", "block".</summary>
    [JsonPropertyName("access_rule")]
    public required string AccessRule { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }
}

public sealed record RecordTypeList : IPage<RecordType>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<RecordType> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

/// <summary>Money of a payment that goes back to the customer.</summary>
public sealed record Refund
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("payment_id")]
    public required string PaymentId { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>`pending` is on its way back to the customer; `completed` reached them; `failed` did not go through; `in_review` waits for the team: to check it with the provider. One of: "pending", "completed", "failed", "in_review".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    [JsonPropertyName("amount")]
    public required Money Amount { get; init; }

    /// <summary>Why the money goes back, as the team wrote it.</summary>
    [JsonPropertyName("reason")]
    public required string Reason { get; init; }

    [JsonPropertyName("requested_at")]
    public required string? RequestedAt { get; init; }

    [JsonPropertyName("completed_at")]
    public required string? CompletedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }
}

/// <summary>How much goes back, in the payment's currency: a part of it. Left out, everything of the payment not given back yet.</summary>
public sealed record RefundCreateAmount
{
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
}

public sealed record RefundCreate
{
    /// <summary>How much goes back, in the payment's currency: a part of it. Left out, everything of the payment not given back yet.</summary>
    [JsonPropertyName("amount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RefundCreateAmount? Amount { get; init; }

    /// <summary>Why the money goes back. The team reads it in the payment.</summary>
    [JsonPropertyName("reason")]
    public required string Reason { get; init; }
}

public sealed record RefundList : IPage<Refund>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Refund> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record RentalExtend
{
    /// <summary>How many periods to add, of the kind it was booked by (its `stay_unit`), for a rental sold that way. Send this or `ends_at`.</summary>
    [JsonPropertyName("added_units")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? AddedUnits { get; init; }

    /// <summary>When it ends now, in ISO 8601: one of the ends `GET /bookings/{id}/extension` lists. The end the booking already has changes nothing, so sending this again is safe.</summary>
    [JsonPropertyName("ends_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? EndsAt { get; init; }

    /// <summary>Whether the customer is told on WhatsApp. Left out, they are.</summary>
    [JsonPropertyName("notify_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyCustomer { get; init; }
}

public sealed record RentalExtensionOptionsItem
{
    /// <summary>When it would end: what `POST /bookings/{id}/extend` takes as `ends_at`.</summary>
    [JsonPropertyName("ends_at")]
    public required string EndsAt { get; init; }

    /// <summary>How many periods that adds; null for a rental by the hour.</summary>
    [JsonPropertyName("added_units")]
    public required long? AddedUnits { get; init; }

    /// <summary>What that adds to the booking's total.</summary>
    [JsonPropertyName("price")]
    public required Money Price { get; init; }
}

/// <summary>Until when a rental can be kept, and what that costs.</summary>
public sealed record RentalExtension
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("booking_id")]
    public required string BookingId { get; init; }

    /// <summary>When the rental ends now.</summary>
    [JsonPropertyName("ends_at")]
    public required string EndsAt { get; init; }

    /// <summary>Every end it can be kept until, soonest first; empty when its unit is taken right after.</summary>
    [JsonPropertyName("options")]
    public required IReadOnlyList<RentalExtensionOptionsItem> Options { get; init; }
}

/// <summary>Another period a rental is sold by, at its own price.</summary>
public sealed record RentalRate
{
    /// <summary>What one period of this rate is. Neither the rental's own `unit` nor another rate's. One of: "day", "night", "week", "half_month", "month".</summary>
    [JsonPropertyName("unit")]
    public required string Unit { get; init; }

    [JsonPropertyName("price")]
    public required Money Price { get; init; }

    /// <summary>The fewest periods it is rented for.</summary>
    [JsonPropertyName("min_units")]
    public required long MinUnits { get; init; }

    /// <summary>The most periods it is rented for; null: no limit of its own, up to 90 days or nights, 52 weeks, 24 half months or 12 months.</summary>
    [JsonPropertyName("max_units")]
    public required long? MaxUnits { get; init; }
}

/// <summary>What one period of this rate costs, in the minor unit.</summary>
public sealed record RentalRateWritePrice
{
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    /// <summary>Must be the workspace's currency.</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
}

public sealed record RentalRateWrite
{
    /// <summary>What one period of this rate is. Neither the rental's own `unit` nor another rate's. One of: "day", "night", "week", "half_month", "month".</summary>
    [JsonPropertyName("unit")]
    public required string Unit { get; init; }

    /// <summary>What one period of this rate costs, in the minor unit.</summary>
    [JsonPropertyName("price")]
    public required RentalRateWritePrice Price { get; init; }

    /// <summary>The fewest periods it is rented for. Left out, 1.</summary>
    [JsonPropertyName("min_units")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? MinUnits { get; init; }

    /// <summary>The most periods it is rented for. Left out or null, no limit of its own: up to 90 days or nights, 52 weeks, 24 half months or 12 months.</summary>
    [JsonPropertyName("max_units")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<long?> MaxUnits { get; init; }
}

/// <summary>How a rental sold by dates works.</summary>
public sealed record RentalTerms
{
    /// <summary>What one period is, and what the price is for: a `day` (a bike, a car), a `night` (a cabin), a `week`, a `half_month` of 15 days or a `month`, from a date to the same one of the next month (a parking space). One of: "day", "night", "week", "half_month", "month".</summary>
    [JsonPropertyName("unit")]
    public required string Unit { get; init; }

    /// <summary>When it is handed over on its first day, as `HH:MM` in the location's time zone.</summary>
    [JsonPropertyName("start_time")]
    public required string StartTime { get; init; }

    /// <summary>When it comes back, as `HH:MM`. No later than `start_time`, it ends on the date its last period is complete: one night, the next day; one month from the 5th, the 5th. Later than `start_time`, on the date before: one day comes back the same day. By the night it is never later.</summary>
    [JsonPropertyName("end_time")]
    public required string EndTime { get; init; }

    /// <summary>The fewest periods it is rented for.</summary>
    [JsonPropertyName("min_units")]
    public required long MinUnits { get; init; }

    /// <summary>The most periods it is rented for; null: no limit of its own, up to 90 days or nights, 52 weeks, 24 half months or 12 months.</summary>
    [JsonPropertyName("max_units")]
    public required long? MaxUnits { get; init; }

    /// <summary>Whether it only starts and ends while the location is open.</summary>
    [JsonPropertyName("within_hours")]
    public required bool WithinHours { get; init; }

    /// <summary>The other periods it is sold by, each at its own price; empty when it is sold only by its `unit`.</summary>
    [JsonPropertyName("other_rates")]
    public required IReadOnlyList<RentalRate> OtherRates { get; init; }
}

public sealed record RentalTermsWrite
{
    /// <summary>What one period is, and what the price is for: a `day` (a bike, a car), a `night` (a cabin), a `week`, a `half_month` of 15 days or a `month`, from a date to the same one of the next month (a parking space). One of: "day", "night", "week", "half_month", "month".</summary>
    [JsonPropertyName("unit")]
    public required string Unit { get; init; }

    /// <summary>When it is handed over on its first day, as `HH:MM` in the location's time zone.</summary>
    [JsonPropertyName("start_time")]
    public required string StartTime { get; init; }

    /// <summary>When it comes back, as `HH:MM`. No later than `start_time`, it ends on the date its last period is complete: one night, the next day; one month from the 5th, the 5th. Later than `start_time`, on the date before: one day comes back the same day. By the night it is never later.</summary>
    [JsonPropertyName("end_time")]
    public required string EndTime { get; init; }

    /// <summary>The fewest periods it is rented for. Left out, 1.</summary>
    [JsonPropertyName("min_units")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? MinUnits { get; init; }

    /// <summary>The most periods it is rented for. Left out or null, no limit of its own: up to 90 days or nights, 52 weeks, 24 half months or 12 months.</summary>
    [JsonPropertyName("max_units")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<long?> MaxUnits { get; init; }

    /// <summary>Whether it only starts and ends while the location is open. `false` for a place that takes guests on a day its desk is closed. Left out, `true`.</summary>
    [JsonPropertyName("within_hours")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? WithinHours { get; init; }

    /// <summary>The other periods it is sold by, each at its own price: a bed by the night that is also rented by the week and by the month. They share its hours and its units. The list replaces the saved one, and an empty one removes them. Left out, the saved ones stay, except one with the `unit` you send as the rental's own.</summary>
    [JsonPropertyName("other_rates")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<RentalRateWrite>? OtherRates { get; init; }
}

public sealed record ServiceCategory
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record ServiceScheduledPrice
{
    [JsonPropertyName("price")]
    public required Money Price { get; init; }

    /// <summary>The day it holds from, as `YYYY-MM-DD` in the location's time zone.</summary>
    [JsonPropertyName("effective_on")]
    public required string EffectiveOn { get; init; }
}

/// <summary>What the business asks ahead to hold a time of this service.</summary>
public sealed record ServicePrepayment
{
    /// <summary>What a booking must pay ahead: nothing, a deposit, or the full price. One of: "none", "deposit", "full".</summary>
    [JsonPropertyName("requirement")]
    public required string Requirement { get; init; }

    /// <summary>The deposit at the service's price, when `requirement` is `deposit`.</summary>
    [JsonPropertyName("deposit")]
    public required Money? Deposit { get; init; }
}

/// <summary>The service's cancellation policy.</summary>
public sealed record ServiceCancellation
{
    /// <summary>How long before the start a customer may still cancel and get money back. 0: no deadline.</summary>
    [JsonPropertyName("deadline_minutes")]
    public required long DeadlineMinutes { get; init; }

    /// <summary>How much of what was paid goes back when they cancel in time, from 0 to 100.</summary>
    [JsonPropertyName("refund_percent")]
    public required long RefundPercent { get; init; }
}

public sealed record ServiceResourcesItem
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

/// <summary>Something customers book a time for.</summary>
public sealed record Service
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>Your own code for the service, when it has one. Unique in the location. Use it to address the service as `ext:&lt;external_id&gt;`.</summary>
    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    /// <summary>An appointment with the business, or something it rents out. One of: "appointment", "rental".</summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>Other names customers use for it; the WhatsApp assistant understands them and its search finds it by them. Up to 8, 40 characters each.</summary>
    [JsonPropertyName("alternate_names")]
    public required IReadOnlyList<string> AlternateNames { get; init; }

    /// <summary>Where it is given: `business`, the customer comes; `customer`, the business goes to the customer's address, which `createBooking` then asks for in `visit`. One of: "business", "customer".</summary>
    [JsonPropertyName("place")]
    public required string Place { get; init; }

    /// <summary>Whether customers can book it now: false once it is switched off or left without a price. Lists return only bookable services; an event's data may carry one that is not.</summary>
    [JsonPropertyName("bookable")]
    public required bool Bookable { get; init; }

    [JsonPropertyName("description")]
    public required string? Description { get; init; }

    /// <summary>The service's photo, when it has one.</summary>
    [JsonPropertyName("image_url")]
    public required string? ImageUrl { get; init; }

    [JsonPropertyName("category")]
    public required ServiceCategory? Category { get; init; }

    /// <summary>How long a booking of it lasts. 1440 for a rental by dates: `rental_terms` says how it is sold.</summary>
    [JsonPropertyName("duration_minutes")]
    public required long? DurationMinutes { get; init; }

    /// <summary>Set when it is rented by dates: it is booked by dates (`rental_starts` of its availability, `stay_units` of a booking) and not by the hour. Null for an appointment or a rental by the hour.</summary>
    [JsonPropertyName("rental_terms")]
    public required RentalTerms? RentalTerms { get; init; }

    /// <summary>What it costs. With `rental_terms`, what one period of its `unit` costs; the ones in `other_rates` have their own price.</summary>
    [JsonPropertyName("price")]
    public required Money? Price { get; init; }

    /// <summary>The next list price the business scheduled, which a booking for that day or later already pays. Null when none is scheduled.</summary>
    [JsonPropertyName("scheduled_price")]
    public required ServiceScheduledPrice? ScheduledPrice { get; init; }

    /// <summary>What the business asks ahead to hold a time of this service.</summary>
    [JsonPropertyName("prepayment")]
    public required ServicePrepayment Prepayment { get; init; }

    /// <summary>The ways a customer can pay ahead at this location: what `payment_method` takes when creating a booking. Empty when the location takes no payment ahead. One of: "online", "online_transfer", "bank_transfer".</summary>
    [JsonPropertyName("payment_methods")]
    public required IReadOnlyList<string> PaymentMethods { get; init; }

    /// <summary>The service's cancellation policy.</summary>
    [JsonPropertyName("cancellation")]
    public required ServiceCancellation Cancellation { get; init; }

    /// <summary>Whether a booking must say who attends it: send a `professional_id` when creating one.</summary>
    [JsonPropertyName("requires_professional")]
    public required bool RequiresProfessional { get; init; }

    /// <summary>Whether a booking takes one of the service's units. Send a `resource_id` to choose it; left out, the first free one is given.</summary>
    [JsonPropertyName("requires_resource")]
    public required bool RequiresResource { get; init; }

    /// <summary>The units of the service that can be booked (courts, rooms); empty when it has none.</summary>
    [JsonPropertyName("resources")]
    public required IReadOnlyList<ServiceResourcesItem> Resources { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }
}

public sealed record ServiceList : IPage<Service>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<Service> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

/// <summary>What a sync changed.</summary>
public sealed record ServiceSync
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    /// <summary>Services that did not exist.</summary>
    [JsonPropertyName("created")]
    public required long Created { get; init; }

    /// <summary>Services that were changed.</summary>
    [JsonPropertyName("updated")]
    public required long Updated { get; init; }

    /// <summary>Services left as they were; each result says why.</summary>
    [JsonPropertyName("skipped")]
    public required long Skipped { get; init; }

    /// <summary>One per service sent, in the order they were sent.</summary>
    [JsonPropertyName("results")]
    public required IReadOnlyList<ServiceSyncResult> Results { get; init; }
}

public sealed record ServiceSyncRequest
{
    /// <summary>From 1 to 50 services.</summary>
    [JsonPropertyName("services")]
    public required IReadOnlyList<ServiceWrite> Services { get; init; }
}

public sealed record ServiceSyncResult
{
    [JsonPropertyName("external_id")]
    public required string ExternalId { get; init; }

    /// <summary>The service's id in Wonkka; null when it was skipped.</summary>
    [JsonPropertyName("id")]
    public required string? Id { get; init; }

    /// <summary>One of: "created", "updated", "skipped".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>Why it was skipped. `name_duration_and_price_required`: the code is new and a service cannot be created without the three (a rental by dates needs no duration). `kind_cannot_change`: the `kind` sent is not the service's own. `external_id_taken`: something else of the location's catalog (a product, a class or a plan) already has that code. `rejected`: the business's own rules refused it; `detail` says why. One of: "name_duration_and_price_required", "kind_cannot_change", "external_id_taken", "rejected".</summary>
    [JsonPropertyName("reason")]
    public required string? Reason { get; init; }

    /// <summary>With `rejected`, why, in the workspace's language and as the panel says it. With `created` or `updated`, set only when the service was saved but could not be withdrawn or brought back: why `active` was left as it was. Null otherwise.</summary>
    [JsonPropertyName("detail")]
    public required string? Detail { get; init; }
}

/// <summary>The list price, in the minor unit. Required to create a service. With `rental_terms`, it is the price of one period of its `unit`; the ones in `other_rates` have their own.</summary>
public sealed record ServiceWritePrice
{
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    /// <summary>Must be the workspace's currency.</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
}

/// <summary>The deposit, when `requirement` is `deposit`.</summary>
public sealed record ServiceWritePrepaymentDeposit
{
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    /// <summary>Must be the workspace's currency.</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
}

/// <summary>What the business asks ahead to hold a time of this service.</summary>
public sealed record ServiceWritePrepayment
{
    /// <summary>What a booking must pay ahead: nothing, a deposit, or the full price. Asking for money ahead needs a way to collect it online. One of: "none", "deposit", "full".</summary>
    [JsonPropertyName("requirement")]
    public required string Requirement { get; init; }

    /// <summary>The deposit, when `requirement` is `deposit`.</summary>
    [JsonPropertyName("deposit")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ServiceWritePrepaymentDeposit? Deposit { get; init; }
}

public sealed record ServiceWrite
{
    /// <summary>Your own code for the service. It decides which service is updated; a new code creates one.</summary>
    [JsonPropertyName("external_id")]
    public required string ExternalId { get; init; }

    /// <summary>What a new service is: an appointment (the default) or something rented out, which one sent with `rental_terms` always is. A service never changes kind. One of: "appointment", "rental".</summary>
    [JsonPropertyName("kind")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Kind { get; init; }

    /// <summary>Required to create a service.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>Other names customers use for it; the WhatsApp assistant understands them and its search finds it by them. Up to 8, 40 characters each. The list replaces the one stored, without repeats or the name itself; send it empty to clear them. Left out, they stay as they are.</summary>
    [JsonPropertyName("alternate_names")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? AlternateNames { get; init; }

    [JsonPropertyName("description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Description { get; init; }

    /// <summary>How long a booking of it lasts. Required to create a service. A rental by dates (`rental_terms`) does not need it.</summary>
    [JsonPropertyName("duration_minutes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? DurationMinutes { get; init; }

    /// <summary>The list price, in the minor unit. Required to create a service. With `rental_terms`, it is the price of one period of its `unit`; the ones in `other_rates` have their own.</summary>
    [JsonPropertyName("price")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ServiceWritePrice? Price { get; init; }

    /// <summary>Set to rent it by dates instead of by the hour: a cabin, a car. The object replaces the terms the rental had, except `other_rates`, which stay when they are left out. `null` goes back to renting it by the hour and needs `duration_minutes`. Left out, nothing changes. Bookings already made stay as they are.</summary>
    [JsonPropertyName("rental_terms")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<RentalTermsWrite?> RentalTerms { get; init; }

    /// <summary>`false` withdraws the service: it can no longer be booked, and its history stays. `true` brings it back.</summary>
    [JsonPropertyName("active")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Active { get; init; }

    /// <summary>Whether a booking must say who attends it. The location needs at least one professional for it.</summary>
    [JsonPropertyName("requires_professional")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? RequiresProfessional { get; init; }

    /// <summary>What the business asks ahead to hold a time of this service.</summary>
    [JsonPropertyName("prepayment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ServiceWritePrepayment? Prepayment { get; init; }
}

/// <summary>One change of a product's count, said by difference.</summary>
public sealed record StockAdjustment
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("product_id")]
    public required string ProductId { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>Your own id for the adjustment, when you sent one.</summary>
    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    /// <summary>Units that came in (positive) or went out (negative).</summary>
    [JsonPropertyName("delta")]
    public required long Delta { get; init; }

    /// <summary>The product's count right after it.</summary>
    [JsonPropertyName("stock")]
    public required long Stock { get; init; }

    /// <summary>One of: "received", "sold_elsewhere", "damaged", "correction", "count".</summary>
    [JsonPropertyName("reason")]
    public required string Reason { get; init; }

    [JsonPropertyName("note")]
    public required string? Note { get; init; }

    /// <summary>Who made it: an API key, or someone of the team from the panel. One of: "api", "panel".</summary>
    [JsonPropertyName("source")]
    public required string Source { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }
}

public sealed record StockAdjustmentList : IPage<StockAdjustment>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<StockAdjustment> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record SurveyResponseCustomer
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    [JsonPropertyName("phone")]
    public required string? Phone { get; init; }
}

public sealed record SurveyResponseAboutItemService
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record SurveyResponseAboutItemProfessional
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record SurveyResponseAboutItem
{
    /// <summary>One of: "booking", "rental", "class", "order".</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>The booking or rental it is about.</summary>
    [JsonPropertyName("booking_id")]
    public required string? BookingId { get; init; }

    /// <summary>The class enrollment it is about.</summary>
    [JsonPropertyName("enrollment_id")]
    public required string? EnrollmentId { get; init; }

    /// <summary>The order it is about.</summary>
    [JsonPropertyName("order_id")]
    public required string? OrderId { get; init; }

    [JsonPropertyName("service")]
    public required SurveyResponseAboutItemService? Service { get; init; }

    [JsonPropertyName("professional")]
    public required SurveyResponseAboutItemProfessional? Professional { get; init; }

    /// <summary>When the visit ended or the order was delivered.</summary>
    [JsonPropertyName("ended_at")]
    public required string EndedAt { get; init; }
}

/// <summary>A customer's answer to a satisfaction survey.</summary>
public sealed record SurveyResponse
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>`service` asks how a visit or an order went; `agent` asks whether chatting with the assistant helped. One of: "service", "agent".</summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary>What the customer tapped: `great`, `good` or `poor` for a `service` survey; `helpful` or `unhelpful` for an `agent` one. One of: "great", "good", "poor", "helpful", "unhelpful".</summary>
    [JsonPropertyName("rating")]
    public required string Rating { get; init; }

    /// <summary>What they wrote after rating, when they did.</summary>
    [JsonPropertyName("comment")]
    public required string? Comment { get; init; }

    /// <summary>What the question named, as the customer read it.</summary>
    [JsonPropertyName("subject")]
    public required string? Subject { get; init; }

    [JsonPropertyName("customer")]
    public required SurveyResponseCustomer? Customer { get; init; }

    /// <summary>What the survey asked about: one entry per visit or order it covered. Empty for an `agent` survey.</summary>
    [JsonPropertyName("about")]
    public required IReadOnlyList<SurveyResponseAboutItem> About { get; init; }

    /// <summary>The conversation the customer answered in.</summary>
    [JsonPropertyName("conversation_id")]
    public required string? ConversationId { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("asked_at")]
    public required string AskedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("responded_at")]
    public required string RespondedAt { get; init; }
}

public sealed record SurveyResponseList : IPage<SurveyResponse>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<SurveyResponse> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record TableAvailabilityTimesItem
{
    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("starts_at")]
    public required string StartsAt { get; init; }

    /// <summary>The same, on the location's clock.</summary>
    [JsonPropertyName("time")]
    public required string Time { get; init; }

    /// <summary>Whether a table for them is free and a customer may still reserve that time.</summary>
    [JsonPropertyName("available")]
    public required bool Available { get; init; }
}

/// <summary>When a group gets a table on a day.</summary>
public sealed record TableAvailability
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>The day, as `YYYY-MM-DD` in the location's time zone.</summary>
    [JsonPropertyName("date")]
    public required string Date { get; init; }

    [JsonPropertyName("guests")]
    public required long Guests { get; init; }

    /// <summary>The time zone the location keeps its hours in.</summary>
    [JsonPropertyName("timezone")]
    public required string Timezone { get; init; }

    /// <summary>The day's times. Empty when the location is closed.</summary>
    [JsonPropertyName("times")]
    public required IReadOnlyList<TableAvailabilityTimesItem> Times { get; init; }
}

public sealed record TableBillTable
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record TableBillWaitersItem
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record TableBillOrdersItem
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("reference")]
    public required string Reference { get; init; }

    [JsonPropertyName("total")]
    public required Money Total { get; init; }

    [JsonPropertyName("balance")]
    public required Money Balance { get; init; }
}

public sealed record TableBillCall
{
    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("requested_at")]
    public required string RequestedAt { get; init; }

    [JsonPropertyName("reason")]
    public required string Reason { get; init; }
}

/// <summary>What the people at a table owe, from when they sit until they leave.</summary>
public sealed record TableBill
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>`open` while people are at the table; `closed` once it was freed. One of: "open", "closed".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>Where they sit. Null for a bill at no table, as one kept at the bar.</summary>
    [JsonPropertyName("table")]
    public required TableBillTable? Table { get; init; }

    /// <summary>Who it is for, when it was opened at no table. It stays once they sit down.</summary>
    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    /// <summary>People at the table. Null until someone says.</summary>
    [JsonPropertyName("guests")]
    public required long? Guests { get; init; }

    /// <summary>Of them, those who pay no cover charge, such as children.</summary>
    [JsonPropertyName("exempt_guests")]
    public required long ExemptGuests { get; init; }

    /// <summary>Who serves it, the first one first.</summary>
    [JsonPropertyName("waiters")]
    public required IReadOnlyList<TableBillWaitersItem> Waiters { get; init; }

    /// <summary>The orders on it, oldest first, without the cancelled ones. Read one's items with `GET /orders/{id}`.</summary>
    [JsonPropertyName("orders")]
    public required IReadOnlyList<TableBillOrdersItem> Orders { get; init; }

    /// <summary>The discount code all its orders are priced with.</summary>
    [JsonPropertyName("discount_code")]
    public required string? DiscountCode { get; init; }

    /// <summary>What its orders add up to, cover charge included.</summary>
    [JsonPropertyName("total")]
    public required Money Total { get; init; }

    /// <summary>What was collected of it, less what was given back.</summary>
    [JsonPropertyName("paid")]
    public required Money Paid { get; init; }

    /// <summary>What is still owed.</summary>
    [JsonPropertyName("balance")]
    public required Money Balance { get; init; }

    /// <summary>What was left as a tip. It is never part of `total`.</summary>
    [JsonPropertyName("tips")]
    public required Money Tips { get; init; }

    /// <summary>They asked for someone at the table, and for what. Null once attended.</summary>
    [JsonPropertyName("call")]
    public required TableBillCall? Call { get; init; }

    /// <summary>When they asked for the bill.</summary>
    [JsonPropertyName("bill_requested_at")]
    public required string? BillRequestedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("opened_at")]
    public required string OpenedAt { get; init; }

    [JsonPropertyName("closed_at")]
    public required string? ClosedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>When the bill itself last changed. Its orders and their payments keep their own.</summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }
}

public sealed record TableBillCreate
{
    /// <summary>The table, from `GET /tables`. Leave it out and send `name` for a bill at no table.</summary>
    [JsonPropertyName("table_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TableId { get; init; }

    /// <summary>Who a bill at no table is for, as one kept at the bar. It has at least one letter. `moveTableBill` takes it to a table once they sit down.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>People at the table, whom the cover charge counts.</summary>
    [JsonPropertyName("guests")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? Guests { get; init; }

    /// <summary>Of them, those who pay no cover charge.</summary>
    [JsonPropertyName("exempt_guests")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? ExemptGuests { get; init; }

    /// <summary>Who serves it, from `waiters` of `GET /dining-settings`.</summary>
    [JsonPropertyName("waiter_ids")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? WaiterIds { get; init; }
}

public sealed record TableBillList : IPage<TableBill>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<TableBill> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record TableBillMove
{
    /// <summary>Where they sit now. A table with an open bill of its own joins it.</summary>
    [JsonPropertyName("table_id")]
    public required string TableId { get; init; }
}

public sealed record TableBillOrderItemsItemAnswersItem
{
    /// <summary>The `id` of an answer of one of the product's `options`.</summary>
    [JsonPropertyName("answer_id")]
    public required string AnswerId { get; init; }

    /// <summary>How many units of the line take it. Left out, all of them.</summary>
    [JsonPropertyName("quantity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? Quantity { get; init; }
}

public sealed record TableBillOrderItemsItem
{
    /// <summary>The product's `id`, or `ext:` followed by your `external_id`.</summary>
    [JsonPropertyName("product_id")]
    public required string ProductId { get; init; }

    [JsonPropertyName("quantity")]
    public required long Quantity { get; init; }

    [JsonPropertyName("notes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Notes { get; init; }

    /// <summary>The answers to the product's `options`. An option left unanswered takes its default; a required one without a default must be answered.</summary>
    [JsonPropertyName("answers")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TableBillOrderItemsItemAnswersItem>? Answers { get; init; }
}

public sealed record TableBillOrder
{
    /// <summary>Your own id for the order. Sending the same one again places nothing new and answers with the order already placed, so a retry is safe.</summary>
    [JsonPropertyName("external_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExternalId { get; init; }

    /// <summary>Who orders: the customer's `id`, or `ext:` followed by your `external_id`. Left out, nobody in particular.</summary>
    [JsonPropertyName("customer_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CustomerId { get; init; }

    [JsonPropertyName("items")]
    public required IReadOnlyList<TableBillOrderItemsItem> Items { get; init; }

    /// <summary>For the kitchen, about the whole order.</summary>
    [JsonPropertyName("notes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Notes { get; init; }
}

/// <summary>What was collected, without the tip. Left out, it is everything the bill still owes. It pays the oldest orders first.</summary>
public sealed record TableBillPaymentAmount
{
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
}

public sealed record TableBillPaymentTipAmount
{
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
}

/// <summary>What they left on top, kept apart from the sale.</summary>
public sealed record TableBillPaymentTip
{
    [JsonPropertyName("amount")]
    public required TableBillPaymentTipAmount Amount { get; init; }

    /// <summary>How the tip was left. Left out, like the payment. One of: "cash", "bank_transfer", "card", "other".</summary>
    [JsonPropertyName("method")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Method { get; init; }

    /// <summary>Whose it is, shared in equal parts. Left out, of who serves the table; with nobody serving, the whole team's.</summary>
    [JsonPropertyName("waiter_ids")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? WaiterIds { get; init; }
}

public sealed record TableBillPayment
{
    /// <summary>How it was paid. One of: "cash", "bank_transfer", "card", "other".</summary>
    [JsonPropertyName("method")]
    public required string Method { get; init; }

    /// <summary>What was collected, without the tip. Left out, it is everything the bill still owes. It pays the oldest orders first.</summary>
    [JsonPropertyName("amount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TableBillPaymentAmount? Amount { get; init; }

    /// <summary>What they left on top, kept apart from the sale.</summary>
    [JsonPropertyName("tip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TableBillPaymentTip? Tip { get; init; }

    /// <summary>`true` frees the table once nothing is owed. Left out, it stays open.</summary>
    [JsonPropertyName("close")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Close { get; init; }

    /// <summary>Your id for the payment. Sending the same one again records nothing new, so a retry is safe.</summary>
    [JsonPropertyName("external_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExternalId { get; init; }

    [JsonPropertyName("note")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Note { get; init; }
}

public sealed record TableBillUpdate
{
    /// <summary>People at the table now. Their cover charges are added to the bill or taken off it.</summary>
    [JsonPropertyName("guests")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? Guests { get; init; }

    /// <summary>Of them, those who pay no cover charge.</summary>
    [JsonPropertyName("exempt_guests")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? ExemptGuests { get; init; }

    /// <summary>Who serves it from now on, all of them.</summary>
    [JsonPropertyName("waiter_ids")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? WaiterIds { get; init; }

    /// <summary>`true` tells the team the table asked for the bill; `false` that somebody took it.</summary>
    [JsonPropertyName("bill_requested")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? BillRequested { get; init; }

    /// <summary>Somebody went to the table that was calling.</summary>
    [JsonPropertyName("call_answered")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? CallAnswered { get; init; }
}

public sealed record TableReservationCustomer
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    [JsonPropertyName("phone")]
    public required string? Phone { get; init; }
}

public sealed record TableReservationTable
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record TableReservationArea
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

public sealed record TableReservationDeposit
{
    [JsonPropertyName("total")]
    public required Money Total { get; init; }

    /// <summary>What the business collected and still keeps, online or by hand: everything collected less `refunded`.</summary>
    [JsonPropertyName("paid")]
    public required Money Paid { get; init; }

    /// <summary>What was given back to the customer, of what they had paid.</summary>
    [JsonPropertyName("refunded")]
    public required Money Refunded { get; init; }

    /// <summary>What is still owed: `total` less everything collected, which is `paid` plus `refunded`, and never below 0. A refund does not reopen the debt: paid in full and then refunded in full, it reads `paid` 0, `refunded` the total and `balance` 0.</summary>
    [JsonPropertyName("balance")]
    public required Money Balance { get; init; }
}

/// <summary>A table kept for a customer.</summary>
public sealed record TableReservation
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    /// <summary>Its number, as the business and the customer read it.</summary>
    [JsonPropertyName("reference")]
    public required string Reference { get; init; }

    /// <summary>Your own id for it, when your system made it. Use it to address the reservation as `ext:&lt;external_id&gt;`.</summary>
    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>`awaiting_deposit` waits for the customer to pay to keep the table, until `expires_at`; `confirmed` keeps it; `seated` arrived; `no_show` did not come; `canceled` will not happen. One of: "awaiting_deposit", "confirmed", "seated", "no_show", "canceled".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    [JsonPropertyName("customer")]
    public required TableReservationCustomer Customer { get; init; }

    [JsonPropertyName("guests")]
    public required long Guests { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("starts_at")]
    public required string StartsAt { get; init; }

    /// <summary>Until when the table is kept for them.</summary>
    [JsonPropertyName("ends_at")]
    public required string EndsAt { get; init; }

    /// <summary>The table the team gave them. Null: any that is free when they come.</summary>
    [JsonPropertyName("table")]
    public required TableReservationTable? Table { get; init; }

    /// <summary>The part of the room they asked for. Null: any.</summary>
    [JsonPropertyName("area")]
    public required TableReservationArea? Area { get; init; }

    [JsonPropertyName("notes")]
    public required string? Notes { get; init; }

    /// <summary>What they pay to keep the table, taken off their bill. Null when nothing was asked.</summary>
    [JsonPropertyName("deposit")]
    public required TableReservationDeposit? Deposit { get; init; }

    /// <summary>The table bill opened when they sat down.</summary>
    [JsonPropertyName("bill_id")]
    public required string? BillId { get; init; }

    /// <summary>Where it came from: WhatsApp, the panel (`dashboard`) or this API, mostly. One of: "whatsapp", "dashboard", "counter", "import", "api", "system".</summary>
    [JsonPropertyName("source")]
    public required string Source { get; init; }

    /// <summary>Until when the deposit can be paid.</summary>
    [JsonPropertyName("expires_at")]
    public required string? ExpiresAt { get; init; }

    [JsonPropertyName("seated_at")]
    public required string? SeatedAt { get; init; }

    [JsonPropertyName("no_show_at")]
    public required string? NoShowAt { get; init; }

    [JsonPropertyName("canceled_at")]
    public required string? CanceledAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }
}

public sealed record TableReservationCancel
{
    /// <summary>Whether the customer is told on WhatsApp. Left out, they are.</summary>
    [JsonPropertyName("notify_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyCustomer { get; init; }
}

public sealed record TableReservationCreate
{
    /// <summary>Your own id for the reservation. Sending the same one again makes nothing new and answers with the one already made, so a retry is safe.</summary>
    [JsonPropertyName("external_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExternalId { get; init; }

    /// <summary>Who it is for: the customer's `id`, or `ext:` followed by your `external_id`. Create the customer first with `PUT /customers/{id}`.</summary>
    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    /// <summary>When they come, in ISO 8601: one of the times of `GET /table-availability`.</summary>
    [JsonPropertyName("starts_at")]
    public required string StartsAt { get; init; }

    [JsonPropertyName("guests")]
    public required long Guests { get; init; }

    /// <summary>A table for them, from `GET /tables`. Left out, any that is free when they come.</summary>
    [JsonPropertyName("table_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TableId { get; init; }

    /// <summary>The part of the room they asked for, from `areas` of `GET /dining-settings`. Left out, any.</summary>
    [JsonPropertyName("area_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AreaId { get; init; }

    /// <summary>What they asked for.</summary>
    [JsonPropertyName("notes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Notes { get; init; }

    /// <summary>Whether the customer is told on WhatsApp. Left out, they are.</summary>
    [JsonPropertyName("notify_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyCustomer { get; init; }

    /// <summary>For a system the team operates: `true` reserves as the team can, over a full room, outside the hours and past what customers may reserve on their own. Left out, `false`.</summary>
    [JsonPropertyName("override_rules")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? OverrideRules { get; init; }
}

public sealed record TableReservationList : IPage<TableReservation>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<TableReservation> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record TableReservationSeat
{
    /// <summary>The table they sit at.</summary>
    [JsonPropertyName("table_id")]
    public required string TableId { get; init; }

    /// <summary>`true` sits them at a table that is taken, on its bill. Left out, a taken table is refused.</summary>
    [JsonPropertyName("join")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Join { get; init; }
}

public sealed record TableReservationUpdate
{
    /// <summary>When they come now, in ISO 8601.</summary>
    [JsonPropertyName("starts_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StartsAt { get; init; }

    [JsonPropertyName("guests")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? Guests { get; init; }

    /// <summary>Another table for them; `null` leaves it for when they come.</summary>
    [JsonPropertyName("table_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> TableId { get; init; }

    /// <summary>Another part of the room; `null` is any.</summary>
    [JsonPropertyName("area_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> AreaId { get; init; }

    /// <summary>What they asked for; `null` clears it.</summary>
    [JsonPropertyName("notes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Notes { get; init; }

    /// <summary>Whether a customer whose time changed is told on WhatsApp. Left out, they are.</summary>
    [JsonPropertyName("notify_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyCustomer { get; init; }

    /// <summary>For a system the team operates: `true` reserves as the team can, over a full room, outside the hours and past what customers may reserve on their own. Left out, `false`.</summary>
    [JsonPropertyName("override_rules")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? OverrideRules { get; init; }
}

/// <summary>The event it carries. Read it whole from the events feed by its `id`.</summary>
public sealed record WebhookDeliveryEvent
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("type")]
    public required string Type { get; init; }
}

/// <summary>One event on its way to one of your endpoints.</summary>
public sealed record WebhookDelivery
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    /// <summary>The event it carries. Read it whole from the events feed by its `id`.</summary>
    [JsonPropertyName("event")]
    public required WebhookDeliveryEvent Event { get; init; }

    /// <summary>`delivered` once your endpoint answered with a 2xx; `pending` while it waits for its first try or for the next one after a failure; `failed` when every try failed and Wonkka gave up. One of: "pending", "delivered", "failed".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>How many times it was sent, the ones you asked for included. Wonkka tries at once and then, while the endpoint does not answer 2xx, after 1, 5 and 30 minutes and 2, 6 and 24 hours; a try you ask for uses none of those up.</summary>
    [JsonPropertyName("attempts")]
    public required long Attempts { get; init; }

    /// <summary>The HTTP status your endpoint answered the last try with. Null before the first try and when it could not be reached.</summary>
    [JsonPropertyName("response_status")]
    public required long? ResponseStatus { get; init; }

    /// <summary>Why the last try failed: `timeout` (no answer in 10 seconds), `unreachable`, `http_&lt;status&gt;`, `endpoint_disabled` or `event_gone` (there was nothing left to send). Null when it has not failed.</summary>
    [JsonPropertyName("error")]
    public required string? Error { get; init; }

    /// <summary>When it is tried next. Null once it was delivered or given up.</summary>
    [JsonPropertyName("next_attempt_at")]
    public required string? NextAttemptAt { get; init; }

    [JsonPropertyName("delivered_at")]
    public required string? DeliveredAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }
}

public sealed record WebhookDeliveryList : IPage<WebhookDelivery>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<WebhookDelivery> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

/// <summary>A URL of yours that Wonkka sends the workspace's events to. An endpoint made through the API is switched off when the key or connection that made it is revoked.</summary>
public sealed record WebhookEndpoint
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("url")]
    public required string Url { get; init; }

    /// <summary>The event types it hears about. Empty, for an endpoint made in the panel, is every event except `message.received` and `record.completed`. One of: "order.created", "order.updated", "order.overdue", "order_intake.updated", "product.created", "product.updated", "product.deleted", "product.stock_changed", "table_bill.opened", "table_bill.updated", "table_bill.closed", "table_reservation.created", "table_reservation.updated", "booking.created", "booking.updated", "class_session.created", "class_session.updated", "enrollment.created", "enrollment.updated", "enrollment.waitlist_offered", "membership.created", "membership.updated", "membership.payment_due", "membership.payment_paid", "membership.expired", "membership.plan_change_requested", "membership.renewal_requested", "check_in.created", "work_order.created", "work_order.updated", "asset.created", "asset.updated", "service.created", "service.updated", "professional.created", "professional.updated", "block.created", "block.deleted", "customer.created", "customer.updated", "record.completed", "conversation.handoff_requested", "conversation.resolved", "message.received", "survey.responded", "payment.created", "payment.paid", "payment.failed", "payment.expired", "payment.canceled", "payment.refunded", "payment.review_required", "payment.disputed", "invoice.issued", "credit_note.issued".</summary>
    [JsonPropertyName("events")]
    public required IReadOnlyList<string> Events { get; init; }

    /// <summary>The location it is held to when a key held to one location made it: it then hears only that location's events and workspace-level ones. Null: every location.</summary>
    [JsonPropertyName("location_id")]
    public required string? LocationId { get; init; }

    /// <summary>`active` receives events; `failing` did not answer the last ones and is still tried; `disabled` receives nothing, switched off by you or after failing for days. One of: "active", "failing", "disabled".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    [JsonPropertyName("last_delivered_at")]
    public required string? LastDeliveredAt { get; init; }

    [JsonPropertyName("failing_since")]
    public required string? FailingSince { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }
}

public sealed record WebhookEndpointCreate
{
    /// <summary>What you call it.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>A public `https` address of yours.</summary>
    [JsonPropertyName("url")]
    public required string Url { get; init; }

    /// <summary>The event types it hears about. The key must be able to read each one: an event needs the read scope of what it is about, and naming one the key cannot read answers `auth.insufficient_scope`. Empty is every event the key may read, written out in the answer's `events`, except `message.received` and `record.completed`, which have to be named. One of: "order.created", "order.updated", "order.overdue", "order_intake.updated", "product.created", "product.updated", "product.deleted", "product.stock_changed", "table_bill.opened", "table_bill.updated", "table_bill.closed", "table_reservation.created", "table_reservation.updated", "booking.created", "booking.updated", "class_session.created", "class_session.updated", "enrollment.created", "enrollment.updated", "enrollment.waitlist_offered", "membership.created", "membership.updated", "membership.payment_due", "membership.payment_paid", "membership.expired", "membership.plan_change_requested", "membership.renewal_requested", "check_in.created", "work_order.created", "work_order.updated", "asset.created", "asset.updated", "service.created", "service.updated", "professional.created", "professional.updated", "block.created", "block.deleted", "customer.created", "customer.updated", "record.completed", "conversation.handoff_requested", "conversation.resolved", "message.received", "survey.responded", "payment.created", "payment.paid", "payment.failed", "payment.expired", "payment.canceled", "payment.refunded", "payment.review_required", "payment.disputed", "invoice.issued", "credit_note.issued".</summary>
    [JsonPropertyName("events")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Events { get; init; }
}

/// <summary>A new webhook endpoint, with its signing secret.</summary>
public sealed record WebhookEndpointCreated
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("url")]
    public required string Url { get; init; }

    /// <summary>The event types it hears about. Empty, for an endpoint made in the panel, is every event except `message.received` and `record.completed`. One of: "order.created", "order.updated", "order.overdue", "order_intake.updated", "product.created", "product.updated", "product.deleted", "product.stock_changed", "table_bill.opened", "table_bill.updated", "table_bill.closed", "table_reservation.created", "table_reservation.updated", "booking.created", "booking.updated", "class_session.created", "class_session.updated", "enrollment.created", "enrollment.updated", "enrollment.waitlist_offered", "membership.created", "membership.updated", "membership.payment_due", "membership.payment_paid", "membership.expired", "membership.plan_change_requested", "membership.renewal_requested", "check_in.created", "work_order.created", "work_order.updated", "asset.created", "asset.updated", "service.created", "service.updated", "professional.created", "professional.updated", "block.created", "block.deleted", "customer.created", "customer.updated", "record.completed", "conversation.handoff_requested", "conversation.resolved", "message.received", "survey.responded", "payment.created", "payment.paid", "payment.failed", "payment.expired", "payment.canceled", "payment.refunded", "payment.review_required", "payment.disputed", "invoice.issued", "credit_note.issued".</summary>
    [JsonPropertyName("events")]
    public required IReadOnlyList<string> Events { get; init; }

    /// <summary>The location it is held to when a key held to one location made it: it then hears only that location's events and workspace-level ones. Null: every location.</summary>
    [JsonPropertyName("location_id")]
    public required string? LocationId { get; init; }

    /// <summary>`active` receives events; `failing` did not answer the last ones and is still tried; `disabled` receives nothing, switched off by you or after failing for days. One of: "active", "failing", "disabled".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    [JsonPropertyName("last_delivered_at")]
    public required string? LastDeliveredAt { get; init; }

    [JsonPropertyName("failing_since")]
    public required string? FailingSince { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>What signs every event sent to the endpoint. It is shown this once: keep it to check each signature.</summary>
    [JsonPropertyName("secret")]
    public required string Secret { get; init; }
}

public sealed record WebhookEndpointDeleted
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("deleted")]
    public required bool Deleted { get; init; }
}

public sealed record WebhookEndpointList : IPage<WebhookEndpoint>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<WebhookEndpoint> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record WebhookEndpointUpdate
{
    /// <summary>`false` switches it off; `true` switches it back on with a clean record.</summary>
    [JsonPropertyName("enabled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Enabled { get; init; }

    /// <summary>The event types it hears about. The key must be able to read each one: an event needs the read scope of what it is about, and naming one the key cannot read answers `auth.insufficient_scope`. Empty is every event the key may read, written out in the answer's `events`, except `message.received` and `record.completed`, which have to be named. One of: "order.created", "order.updated", "order.overdue", "order_intake.updated", "product.created", "product.updated", "product.deleted", "product.stock_changed", "table_bill.opened", "table_bill.updated", "table_bill.closed", "table_reservation.created", "table_reservation.updated", "booking.created", "booking.updated", "class_session.created", "class_session.updated", "enrollment.created", "enrollment.updated", "enrollment.waitlist_offered", "membership.created", "membership.updated", "membership.payment_due", "membership.payment_paid", "membership.expired", "membership.plan_change_requested", "membership.renewal_requested", "check_in.created", "work_order.created", "work_order.updated", "asset.created", "asset.updated", "service.created", "service.updated", "professional.created", "professional.updated", "block.created", "block.deleted", "customer.created", "customer.updated", "record.completed", "conversation.handoff_requested", "conversation.resolved", "message.received", "survey.responded", "payment.created", "payment.paid", "payment.failed", "payment.expired", "payment.canceled", "payment.refunded", "payment.review_required", "payment.disputed", "invoice.issued", "credit_note.issued".</summary>
    [JsonPropertyName("events")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Events { get; init; }
}

/// <summary>How an endpoint answered a test event.</summary>
public sealed record WebhookTest
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    /// <summary>Whether your endpoint answered with a 2xx.</summary>
    [JsonPropertyName("delivered")]
    public required bool Delivered { get; init; }

    /// <summary>The HTTP status your endpoint answered. Null when it could not be reached in time.</summary>
    [JsonPropertyName("status")]
    public required long? Status { get; init; }
}

/// <summary>The board column it is in.</summary>
public sealed record WorkOrderStage
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>One of: "requested", "received", "diagnosis", "quote", "in_progress", "waiting", "ready", "delivered", "canceled".</summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }
}

public sealed record WorkOrderCustomer
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("external_id")]
    public required string? ExternalId { get; init; }

    [JsonPropertyName("name")]
    public required string? Name { get; init; }

    [JsonPropertyName("phone")]
    public required string? Phone { get; init; }
}

public sealed record WorkOrderAsset
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("title")]
    public required string Title { get; init; }

    [JsonPropertyName("kind")]
    public required string Kind { get; init; }
}

/// <summary>Where its quote stands.</summary>
public sealed record WorkOrderQuote
{
    /// <summary>`draft` before a quote is sent; then `sent`, `partial` while some items wait for an answer, and `answered`. One of: "draft", "sent", "partial", "answered".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>How many quotes were sent. 0 before the first.</summary>
    [JsonPropertyName("revision")]
    public required long Revision { get; init; }

    [JsonPropertyName("sent_at")]
    public required string? SentAt { get; init; }

    [JsonPropertyName("answered_at")]
    public required string? AnsweredAt { get; init; }
}

/// <summary>Its money. It is collected and invoiced like an order: its payments name it in `pays`.</summary>
public sealed record WorkOrderTotals
{
    /// <summary>What the customer approved: what is charged.</summary>
    [JsonPropertyName("approved")]
    public required Money Approved { get; init; }

    [JsonPropertyName("pending")]
    public required Money Pending { get; init; }

    [JsonPropertyName("declined")]
    public required Money Declined { get; init; }

    [JsonPropertyName("paid")]
    public required Money Paid { get; init; }

    /// <summary>What is left to pay of `approved`.</summary>
    [JsonPropertyName("balance")]
    public required Money Balance { get; init; }
}

/// <summary>What the business does to a customer's asset, from drop-off to pick-up: its stage on the board, its parts and labour, the customer's answers to its quote and what is paid.</summary>
public sealed record WorkOrder
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("reference")]
    public required string Reference { get; init; }

    [JsonPropertyName("location_id")]
    public required string LocationId { get; init; }

    /// <summary>`open` until it enters a `delivered` or `canceled` stage. One of: "open", "delivered", "canceled".</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>The board column it is in.</summary>
    [JsonPropertyName("stage")]
    public required WorkOrderStage Stage { get; init; }

    /// <summary>Goes up by one on every stage move. Send it to `POST /work-orders/{id}/move` so a move never overwrites a newer one.</summary>
    [JsonPropertyName("revision")]
    public required long Revision { get; init; }

    [JsonPropertyName("customer")]
    public required WorkOrderCustomer Customer { get; init; }

    [JsonPropertyName("asset")]
    public required WorkOrderAsset Asset { get; init; }

    /// <summary>The booking it came with: the drop-off, or the visit to the customer.</summary>
    [JsonPropertyName("booking_id")]
    public required string? BookingId { get; init; }

    /// <summary>The asset's reading at this visit.</summary>
    [JsonPropertyName("reading")]
    public required long? Reading { get; init; }

    /// <summary>What the customer said is wrong.</summary>
    [JsonPropertyName("problem")]
    public required string? Problem { get; init; }

    [JsonPropertyName("diagnosis")]
    public required string? Diagnosis { get; init; }

    /// <summary>When the business promised it would be ready.</summary>
    [JsonPropertyName("promised_at")]
    public required string? PromisedAt { get; init; }

    /// <summary>Where its quote stands.</summary>
    [JsonPropertyName("quote")]
    public required WorkOrderQuote Quote { get; init; }

    [JsonPropertyName("items")]
    public required IReadOnlyList<WorkOrderItem> Items { get; init; }

    /// <summary>Its money. It is collected and invoiced like an order: its payments name it in `pays`.</summary>
    [JsonPropertyName("totals")]
    public required WorkOrderTotals Totals { get; init; }

    [JsonPropertyName("operation_id")]
    public required string OperationId { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("updated_at")]
    public required string UpdatedAt { get; init; }

    /// <summary>A moment in UTC, in ISO 8601.</summary>
    [JsonPropertyName("stage_changed_at")]
    public required string StageChangedAt { get; init; }

    [JsonPropertyName("delivered_at")]
    public required string? DeliveredAt { get; init; }

    [JsonPropertyName("canceled_at")]
    public required string? CanceledAt { get; init; }
}

/// <summary>An asset the customer brings for the first time: it is created with the work order.</summary>
public sealed record WorkOrderCreateAsset
{
    [JsonPropertyName("kind_id")]
    public required string KindId { get; init; }

    /// <summary>Its values, by the `id` of each field of its kind. Fields the kind does not have are left out.</summary>
    [JsonPropertyName("values")]
    public required JsonElement Values { get; init; }

    [JsonPropertyName("notes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Notes { get; init; }
}

/// <summary>Send `asset_id` or `asset`, one of them.</summary>
public sealed record WorkOrderCreate
{
    /// <summary>The location it is for. Required only when the workspace has several locations and the API key is not limited to one.</summary>
    [JsonPropertyName("location_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LocationId { get; init; }

    /// <summary>Who brought it: the customer's `id`, or `ext:` followed by your `external_id`.</summary>
    [JsonPropertyName("customer_id")]
    public required string CustomerId { get; init; }

    /// <summary>One of the customer's assets. Send it or `asset`.</summary>
    [JsonPropertyName("asset_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AssetId { get; init; }

    /// <summary>An asset the customer brings for the first time: it is created with the work order.</summary>
    [JsonPropertyName("asset")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public WorkOrderCreateAsset? Asset { get; init; }

    [JsonPropertyName("problem")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Problem { get; init; }

    [JsonPropertyName("reading")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<long?> Reading { get; init; }

    [JsonPropertyName("promised_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> PromisedAt { get; init; }

    /// <summary>The drop-off booking it comes from.</summary>
    [JsonPropertyName("booking_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> BookingId { get; init; }
}

/// <summary>The customer's answers the team heard another way (in person, on a call), by item `id`.</summary>
public sealed record WorkOrderDecisions
{
    [JsonPropertyName("approve")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Approve { get; init; }

    [JsonPropertyName("decline")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Decline { get; init; }

    /// <summary>Items to ask about again.</summary>
    [JsonPropertyName("pending")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Pending { get; init; }
}

/// <summary>A part or labour line.</summary>
public sealed record WorkOrderItem
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>A `part` is a product; `labour` is a service. One of: "part", "labour".</summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary>The product or service of the catalog it is, when it is one. A part that counts stock leaves it when the work order is delivered.</summary>
    [JsonPropertyName("product_id")]
    public required string? ProductId { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("quantity")]
    public required long Quantity { get; init; }

    [JsonPropertyName("unit_price")]
    public required Money UnitPrice { get; init; }

    [JsonPropertyName("total")]
    public required Money Total { get; init; }

    /// <summary>The customer's answer. Only `approved` items are charged; one changed after its quote went out is `pending` again. One of: "pending", "approved", "declined".</summary>
    [JsonPropertyName("decision")]
    public required string Decision { get; init; }

    /// <summary>Who answered: the customer on WhatsApp, or the team for them. One of: "customer", "team".</summary>
    [JsonPropertyName("decided_by")]
    public required string? DecidedBy { get; init; }

    [JsonPropertyName("decided_at")]
    public required string? DecidedAt { get; init; }

    /// <summary>The quote it was sent in. Null until it is.</summary>
    [JsonPropertyName("quote_revision")]
    public required long? QuoteRevision { get; init; }
}

public sealed record WorkOrderItemCreate
{
    /// <summary>One of: "part", "labour".</summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary>The product (a part) or service (labour) of the catalog. Left out or null: a line written freely.</summary>
    [JsonPropertyName("product_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> ProductId { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("quantity")]
    public required long Quantity { get; init; }

    /// <summary>In the currency's minor unit.</summary>
    [JsonPropertyName("unit_price")]
    public required long UnitPrice { get; init; }
}

public sealed record WorkOrderItemDelete
{
    [JsonPropertyName("item_id")]
    public required string ItemId { get; init; }
}

/// <summary>The whole line as it should be. Changing its name, quantity or price after its quote went out makes it `pending` again.</summary>
public sealed record WorkOrderItemUpdate
{
    [JsonPropertyName("item_id")]
    public required string ItemId { get; init; }

    /// <summary>One of: "part", "labour".</summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary>The product (a part) or service (labour) of the catalog. Left out or null: a line written freely.</summary>
    [JsonPropertyName("product_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> ProductId { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("quantity")]
    public required long Quantity { get; init; }

    /// <summary>In the currency's minor unit.</summary>
    [JsonPropertyName("unit_price")]
    public required long UnitPrice { get; init; }
}

public sealed record WorkOrderList : IPage<WorkOrder>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<WorkOrder> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

public sealed record WorkOrderMove
{
    [JsonPropertyName("stage_id")]
    public required string StageId { get; init; }

    /// <summary>The `revision` you read. When the work order moved since, nothing changes and the answer is `work_order.stale`. Left out: it moves whatever happened before.</summary>
    [JsonPropertyName("revision")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? Revision { get; init; }

    /// <summary>`false` keeps the customer from being told, even when the stage notifies.</summary>
    [JsonPropertyName("notify_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyCustomer { get; init; }
}

/// <summary>What was collected. Left out, it is everything the work order still owes.</summary>
public sealed record WorkOrderPaymentAmount
{
    [JsonPropertyName("amount")]
    public required long Amount { get; init; }

    [JsonPropertyName("currency")]
    public required string Currency { get; init; }
}

public sealed record WorkOrderPayment
{
    /// <summary>How the customer paid. One of: "cash", "bank_transfer", "card", "other".</summary>
    [JsonPropertyName("method")]
    public required string Method { get; init; }

    /// <summary>What was collected. Left out, it is everything the work order still owes.</summary>
    [JsonPropertyName("amount")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public WorkOrderPaymentAmount? Amount { get; init; }

    /// <summary>Your id for the payment. Sending the same one again records nothing new, so a retry is safe.</summary>
    [JsonPropertyName("external_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExternalId { get; init; }

    [JsonPropertyName("note")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Note { get; init; }

    /// <summary>Whether the customer gets the receipt on WhatsApp. Left out, the business's own rule decides.</summary>
    [JsonPropertyName("notify_customer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyCustomer { get; init; }
}

public sealed record WorkOrderStageList : IPage<WorkOrderStage>
{
    [JsonPropertyName("object")]
    public required string Object { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<WorkOrderStage> Data { get; init; }

    /// <summary>Send it as `cursor` to read the next page. Null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }
}

/// <summary>A field left out keeps its value and `null` clears it.</summary>
public sealed record WorkOrderUpdate
{
    [JsonPropertyName("problem")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Problem { get; init; }

    [JsonPropertyName("diagnosis")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> Diagnosis { get; init; }

    [JsonPropertyName("reading")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<long?> Reading { get; init; }

    [JsonPropertyName("promised_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string?> PromisedAt { get; init; }
}

public sealed record DeleteProductBody
{

}

public sealed record CancelGiftCardBody
{

}

public sealed record CancelRecordRequestBody
{

}

public sealed record HoldConversationBody
{

}

public sealed record ReleaseConversationBody
{

}

public sealed record ResolveConversationBody
{

}

public sealed record DeleteBlockBody
{

}

public sealed record DeleteHoursChangeBody
{

}

public sealed record ResumeMembershipBody
{

}

public sealed record CancelPaymentRequestBody
{

}

public sealed record CancelLiveChargeBody
{

}

public sealed record CloseTableBillBody
{

}

public sealed record MarkTableReservationNoShowBody
{

}

public sealed record SendWorkOrderQuoteBody
{

}

public sealed record DeleteWebhookEndpointBody
{

}

public sealed record SendTestWebhookBody
{

}

public sealed record RetryWebhookDeliveryBody
{

}
