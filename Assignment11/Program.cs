// =====================================================================
// Assignment 08
//   Section 01: Book / BookFunctions / LibraryEngine (delegates)
//   Section 02: Order Processing System (delegates, Func, Action, Predicate, events)
// =====================================================================

// ####################################################################
//                           SECTION 01
// ####################################################################
Console.WriteLine("################ SECTION 01 ################");

List<Book> books = new List<Book>
{
    new Book("111-AAA", "C# in Depth",      new[] { "Jon Skeet" },              new DateTime(2019, 3, 25), 45.50m),
    new Book("222-BBB", "Clean Code",       new[] { "Robert C. Martin" },       new DateTime(2008, 8, 1),  38.00m),
    new Book("333-CCC", "Design Patterns",  new[] { "Erich Gamma", "Richard Helm", "Ralph Johnson", "John Vlissides" },
                                                                                new DateTime(1994, 10, 21), 55.99m)
};

Console.WriteLine("\n--- Book.ToString() ---");
foreach (Book b in books) Console.WriteLine(b);

// (a) User-defined delegate
Console.WriteLine("\n--- (a) User-defined delegate: GetTitle ---");
LibraryEngine.ProcessBooks(books, BookFunctions.GetTitle);

Console.WriteLine("\n--- (a) User-defined delegate: GetAuthors ---");
LibraryEngine.ProcessBooks(books, BookFunctions.GetAuthors);

Console.WriteLine("\n--- (a) User-defined delegate: GetPrice ---");
LibraryEngine.ProcessBooks(books, BookFunctions.GetPrice);

// (b) Built-in delegate Func<Book, string>
Console.WriteLine("\n--- (b) Built-in Func<Book, string>: GetTitle ---");
LibraryEngine.ProcessBooksFunc(books, BookFunctions.GetTitle);

// (c) Anonymous method (GetISBN)
Console.WriteLine("\n--- (c) Anonymous method: GetISBN ---");
LibraryEngine.ProcessBooks(books, delegate (Book b) { return b.ISBN; });

// (d) Lambda expression (GetPublicationDate)
Console.WriteLine("\n--- (d) Lambda expression: GetPublicationDate ---");
LibraryEngine.ProcessBooksFunc(books, b => b.PublicationDate.ToString("yyyy-MM-dd"));


// ####################################################################
//                           SECTION 02
// ####################################################################
Console.WriteLine("\n\n################ SECTION 02 ################");

Order order = new Order { Id = 1, CustomerName = "Mariam", Price = 200m, Quantity = 3 };

// ---------- Part 1: user-defined delegate ----------
Console.WriteLine("\n--- Part 1: User-defined delegate (PriceCalculator) ---");
Console.WriteLine("Total              : " + PriceService.CalculateOrderPrice(order, PriceCalculations.CalculateTotal));
Console.WriteLine("Total with discount: " + PriceService.CalculateOrderPrice(order, PriceCalculations.CalculateTotalWithDiscount));

// ---------- Part 2: Func<> ----------
Console.WriteLine("\n--- Part 2: Func<Order, decimal> ---");
Func<Order, decimal> normal = x => x.Price * x.Quantity;
Func<Order, decimal> discount = x => x.Price * x.Quantity * 0.85m;   // 15% off
Console.WriteLine("Normal   : " + PriceService.CalculateOrderPriceFunc(order, normal));
Console.WriteLine("Discount : " + PriceService.CalculateOrderPriceFunc(order, discount));

// ---------- Part 3: Predicate<> ----------
Console.WriteLine("\n--- Part 3: Predicate<Order> ---");
Predicate<Order> hasQuantity = o => o.Quantity > 0;
Predicate<Order> hasPrice = o => o.Price > 0;
Predicate<Order> hasCustomer = o => !string.IsNullOrWhiteSpace(o.CustomerName);

Console.WriteLine("Quantity > 0 : " + OrderValidator.ValidateOrder(order, hasQuantity));
Console.WriteLine("Price > 0    : " + OrderValidator.ValidateOrder(order, hasPrice));
Console.WriteLine("Has customer : " + OrderValidator.ValidateOrder(order, hasCustomer));

// ---------- Part 4: Action<> ----------
Console.WriteLine("\n--- Part 4: Action<Order> ---");
Action<Order> printOrder = o => Console.WriteLine($"Order {o.Id} processed.");
Action<Order> sendConfirm = o => Console.WriteLine($"Confirmation sent to {o.CustomerName} for order {o.Id}.");
Action<Order> writeAudit = o => Console.WriteLine($"[AUDIT] {DateTime.Now:HH:mm:ss} - order {o.Id} processed.");

// same method, different behaviors - ProcessOrder is never modified
OrderActions.ProcessOrder(order, printOrder);
OrderActions.ProcessOrder(order, sendConfirm);
OrderActions.ProcessOrder(order, writeAudit);

// ---------- Parts 5 & 6: Events + subscribe / unsubscribe ----------
Console.WriteLine("\n--- Parts 5 & 6: Events ---");
OrderService service = new OrderService(normal);

Action<Order> handler1 = o => Console.WriteLine($"Handler1 (message)      : Order {o.Id} completed.");
Action<Order> handler2 = o => Console.WriteLine($"Handler2 (notification) : Notify {o.CustomerName}.");
Action<Order> handler3 = o => Console.WriteLine($"Handler3 (audit)        : Order {o.Id} logged.");

service.OrderProcessed += handler1;
service.OrderProcessed += handler2;
service.OrderProcessed += handler3;

Console.WriteLine("With 3 handlers:");
service.ProcessOrder(order);

service.OrderProcessed -= handler1;
Console.WriteLine("\nAfter unsubscribing Handler1:");
service.ProcessOrder(order);

service.OrderProcessed -= handler2;
service.OrderProcessed -= handler3;

// ---------- Part 7: Final application ----------
Console.WriteLine("\n--- Part 7: Final application ---");

List<Predicate<Order>> rules = new List<Predicate<Order>> { hasQuantity, hasPrice, hasCustomer };

OrderService finalService = new OrderService(discount);
finalService.OrderProcessed += o => Console.WriteLine($"  -> Message     : Order {o.Id} completed.");
finalService.OrderProcessed += o => Console.WriteLine($"  -> Notification: Sent to {o.CustomerName}.");
finalService.OrderProcessed += o => Console.WriteLine($"  -> Audit       : Order {o.Id} saved to log.");

List<Order> orders = new List<Order>
{
    new Order { Id = 10, CustomerName = "Ahmed", Price = 100m, Quantity = 2 },
    new Order { Id = 11, CustomerName = "",      Price = 50m,  Quantity = 1 },   // invalid: no customer
    new Order { Id = 12, CustomerName = "Sara",  Price = 75m,  Quantity = 0 },   // invalid: quantity 0
};

foreach (Order o in orders)
{
    Console.WriteLine($"\nOrder {o.Id}:");
    bool isValid = rules.TrueForAll(rule => OrderValidator.ValidateOrder(o, rule));
    Console.WriteLine($"  Valid: {isValid}");

    // the validity result decides whether to process; the pricing / handlers are never chosen by if/else
    Action<Order> pipeline = isValid ? (x => finalService.ProcessOrder(x)) : (x => Console.WriteLine("  Skipped (invalid order)."));
    pipeline(o);
}

// ---------- Bonus: pricing strategies chosen at runtime ----------
Console.WriteLine("\n--- Bonus: pricing strategies ---");
Dictionary<string, Func<Order, decimal>> strategies = new Dictionary<string, Func<Order, decimal>>
{
    ["Normal"] = o => o.Price * o.Quantity,
    ["10% Discount"] = o => o.Price * o.Quantity * 0.90m,
    ["20% Discount"] = o => o.Price * o.Quantity * 0.80m,
    ["VIP"] = o => o.Price * o.Quantity * 0.70m - 10m,   // 30% off + 10 voucher
};

Order bonusOrder = new Order { Id = 99, CustomerName = "VIP Customer", Price = 100m, Quantity = 5 };

foreach (var strategy in strategies)
{
    // OrderService does not know how the price is calculated - it just receives the Func
    OrderService s = new OrderService(strategy.Value);
    decimal total = s.ProcessOrder(bonusOrder);
    Console.WriteLine($"{strategy.Key,-13}: {total}");
}


// =====================================================================
//                       SECTION 01 - CLASSES
// =====================================================================
public class Book
{
    public string ISBN { get; set; }
    public string Title { get; set; }
    public string[] Authors { get; set; }
    public DateTime PublicationDate { get; set; }
    public decimal Price { get; set; }

    public Book(string _ISBN, string _Title, string[] _Authors, DateTime _PublicationDate, decimal _Price)
    {
        ISBN = _ISBN;
        Title = _Title;
        Authors = _Authors;
        PublicationDate = _PublicationDate;
        Price = _Price;
    }

    public override string ToString()
    {
        return $"ISBN: {ISBN} | Title: {Title} | Authors: {string.Join(", ", Authors)} | " +
               $"Published: {PublicationDate:yyyy-MM-dd} | Price: {Price}";
    }
}

public class BookFunctions
{
    public static string GetTitle(Book B)
    {
        return B.Title;
    }

    public static string GetAuthors(Book B)
    {
        return string.Join(", ", B.Authors);
    }

    public static string GetPrice(Book B)
    {
        return B.Price.ToString();
    }
}

// (a) User-defined delegate with the same signature as the BookFunctions methods
public delegate string BookFunctionDelegate(Book B);

public class LibraryEngine
{
    // (a) user-defined delegate
    public static void ProcessBooks(List<Book> bList, BookFunctionDelegate fPtr)
    {
        foreach (Book B in bList)
        {
            Console.WriteLine(fPtr(B));
        }
    }

    // (b) built-in delegate: Func<Book, string>
    public static void ProcessBooksFunc(List<Book> bList, Func<Book, string> fPtr)
    {
        foreach (Book B in bList)
        {
            Console.WriteLine(fPtr(B));
        }
    }
}

// =====================================================================
//                       SECTION 02 - CLASSES
// =====================================================================
public class Order
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}

// Part 1: user-defined delegate
public delegate decimal PriceCalculator(Order order);

// Methods that match the PriceCalculator delegate
public static class PriceCalculations
{
    public static decimal CalculateTotal(Order order)
    {
        return order.Price * order.Quantity;
    }

    public static decimal CalculateTotalWithDiscount(Order order)
    {
        decimal discount = order.Price * order.Quantity * 0.10m;   // 10% discount
        return order.Price * order.Quantity - discount;
    }
}

// Parts 1 & 2: calculate price using a supplied behavior
public static class PriceService
{
    // Part 1: user-defined delegate
    public static decimal CalculateOrderPrice(Order order, PriceCalculator calculator)
    {
        return calculator(order);
    }

    // Part 2: built-in Func<> (different name: a method group like CalculateTotal would be ambiguous between the two overloads)
    public static decimal CalculateOrderPriceFunc(Order order, Func<Order, decimal> calculator)
    {
        return calculator(order);
    }
}

// Part 3: validation
public static class OrderValidator
{
    public static bool ValidateOrder(Order order, Predicate<Order> validationRule)
    {
        return validationRule(order);
    }
}

// Part 4: run any action after processing
public static class OrderActions
{
    public static void ProcessOrder(Order order, Action<Order> action)
    {
        // ... order is processed here ...
        action(order);
    }
}

// Parts 5 & Bonus: the service raises an event and receives its pricing behavior from outside
public class OrderService
{
    private readonly Func<Order, decimal> _pricingStrategy;

    public event Action<Order>? OrderProcessed;

    public OrderService(Func<Order, decimal> pricingStrategy)
    {
        _pricingStrategy = pricingStrategy;
    }

    public decimal ProcessOrder(Order order)
    {
        decimal total = _pricingStrategy(order);   // service does not know how the price is calculated
        OrderProcessed?.Invoke(order);
        return total;
    }
}