# Assignment 11 - Delegates & Events (C#)

Console application. All the code is in `Program.cs`.

* **Section 01**: `Book`, `BookFunctions`, `LibraryEngine.ProcessBooks` with
  (a) a user-defined delegate, (b) `Func<>`, (c) an anonymous method (`GetISBN`), (d) a lambda (`GetPublicationDate`).
* **Section 02**: Order Processing System: `PriceCalculator` delegate, `Func`, `Predicate`, `Action`,
  `event Action<Order> OrderProcessed`, subscribe/unsubscribe, the final flow and the bonus pricing strategies.

## Answers

**Part 2 - What problem does `Func<>` solve compared with a custom delegate?**
It removes the need to declare a new delegate type for every signature. `Func<Order, decimal>` already means
"takes an Order, returns a decimal", so any code can use it without an extra declaration.

**Part 3 - Why is `Predicate<Order>` more expressive than `Func<Order, bool>`?**
Both have the same shape, but the name `Predicate` says what the parameter is for: a rule/condition that tests an object
and answers yes/no. The method signature `ValidateOrder(Order, Predicate<Order>)` documents the intent.

**Q1 - `PriceCalculator` vs `Func<Order, decimal>`**
Nothing in behavior: both point to a method that takes an `Order` and returns a `decimal`. `PriceCalculator` is a custom type
with a meaningful name that I must declare. `Func<Order, decimal>` is built in and reusable everywhere. They are
different types, so one cannot be assigned to the other directly (only through a lambda or a new delegate instance).

**Q2 - `Action<Order>` vs `Func<Order, decimal>`**
`Action<Order>` returns nothing (`void`), it is used to *do* something (print, send, log).
`Func<Order, decimal>` returns a value, it is used to *calculate* something.

**Q3 - Why does `Predicate<T>` return `bool`?**
It represents a condition/test on an object: "does this item satisfy the rule?". It is designed for validation,
filtering and searching (e.g. `List<T>.Find`, `FindAll`, `RemoveAll`, `TrueForAll`).

**Q4 - Delegate vs event**
A delegate is a type that holds references to methods and can be invoked by anyone who has it.
An event is a member built on a delegate that restricts access: outside the class one can only subscribe (`+=`) or
unsubscribe (`-=`), but cannot invoke it or replace the subscribers.

**Q5 - Why can't external code invoke an event declared in another class?**
Because the compiler only exposes the `add` and `remove` accessors to the outside; raising the event
(`OrderProcessed?.Invoke(...)`) is allowed only inside the class that declares it. This protects the publisher:
only the owner decides when the event happens.

**Q6 - What happens when multiple handlers subscribe to the same event?**
The event is a multicast delegate: all handlers are stored in an invocation list and are called one after another,
in the order they subscribed, when the event is raised. (If one throws, the remaining ones are not called.)

**Q7 - `orderService.OrderProcessed += HandleOrderProcessed;`**
* `orderService` : the publisher object that owns the event.
* `OrderProcessed` : the event, i.e. the notification "an order was completed".
* `+=` : subscribe, adds a method to the event's invocation list (it does not replace the existing ones).
* `HandleOrderProcessed` : the handler method (must match `Action<Order>`) that will be called when the event is raised.

**Q8 - `Action<Order>` vs `event Action<Order>`**
A public `Action<Order>` field/property can be called by anyone, set with `=` (which deletes all other subscribers), or set to null.
`event Action<Order>` has the same type but exposes only `+=` and `-=` to outside code; only the declaring class can raise it.
This is encapsulation: subscribers can listen but can't fire the notification or break other subscribers.

## Bonus
`OrderService` receives a `Func<Order, decimal> pricingStrategy` in its constructor and never knows how the price is
calculated. The caller picks Normal, 10% discount, 20% discount or VIP, without changing `OrderService`.