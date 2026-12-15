# W14 Prove: Articulate - Programming with Classes

## The Four Principles of Programming with Classes

### 1. Abstraction

**Definition:** Abstraction is the principle of hiding complex implementation details behind a simple, well-defined interface. It allows users to interact with objects through meaningful methods without needing to understand how those methods work internally.

**Use in My Final Project:**
In Foundation1 (YouTube Videos), I used abstraction with the Video class. Instead of allowing external code to directly access the internal `List<Comment>` collection, I created a simple public interface with methods like `AddComment()` and `GetCommentCount()`. When someone uses my Video class, they don't need to know that comments are stored in a List or how that List is managed internally. They simply call `AddComment(new Comment(...))` and the complexity is hidden. The `DisplayVideo()` method abstracts away all the formatting details—callers just request video information without worrying about how it's displayed.

**Example:**
```csharp
// User just calls simple methods - doesn't need to know about the internal List
video.AddComment(new Comment("Alice", "Great tutorial!"));
Console.WriteLine(video.GetCommentCount()); // Returns 1
```

---

### 2. Encapsulation

**Definition:** Encapsulation is the principle of bundling data and methods together while protecting data from direct access. All member variables are kept private, and controlled access is provided through public getter and setter methods. This protects data integrity and allows the class to enforce rules when data changes.

**Use in My Final Project:**
In Foundation2 (Online Ordering), every class strictly uses encapsulation. The Order class has a private `_products` list and private `_customer` reference. These cannot be accessed directly from outside the class. Instead, public methods like `AddProduct()` control how products are added. The shipping cost calculation is completely encapsulated inside the `GetTotal()` method—if the company later decides to change shipping costs, I only change code in one place. The `GetShippingLabel()` method encapsulates the logic for determining whether a customer is in the USA (by calling `_customer.IsInUSA()`), which in turn checks the country through `_address.GetCountry()`. This layered encapsulation ensures data consistency and makes the system robust against change.

**Example:**
```csharp
private List<Product> _products;  // Private - cannot access directly
private Customer _customer;        // Private - cannot access directly

public void AddProduct(Product product)  // Public method controls access
{
    _products.Add(product);
}

public decimal GetTotal()  // Shipping logic encapsulated here
{
    decimal total = 0;
    foreach (Product product in _products)
    {
        total += product.GetTotalCost();
    }
    if (_customer.IsInUSA())
    {
        total += 5;      // $5 for USA
    }
    else
    {
        total += 15;     // $15 international
    }
    return total;
}
```

---

### 3. Inheritance

**Definition:** Inheritance is the principle of creating a base class that contains shared attributes and methods, then deriving new classes from it that inherit those properties and can add their own unique attributes and methods. This eliminates code duplication and creates a logical hierarchy of classes.

**Use in My Final Project:**
In Foundation3 (Event Planning), I created an Event base class with properties shared by all events: `_title`, `_description`, `_date`, `_time`, and `_address`. All events have these in common. The base class includes the method `GetStandardDetails()`, which every event displays the same way. Rather than duplicating this code in Lecture, Reception, and OutdoorGathering classes, I inherit from Event once and reuse it everywhere. Each derived class then adds its own unique properties: Lecture adds `_speaker` and `_capacity`, Reception adds `_rsvpEmail`, and OutdoorGathering adds `_weatherForecast`. Without inheritance, I would have written the same title/description/date/time code four times. With inheritance, the base class defines it once, and all derived classes benefit.

**Example:**
```csharp
class Event  // Base class with shared code
{
    protected string _title;
    protected string _description;
    protected string _date;
    protected string _time;
    protected Address _address;
    
    public string GetStandardDetails()
    {
        // This code runs for ALL event types - written once!
        string details = $"Title: {_title}\n";
        details += $"Description: {_description}\n";
        details += $"Date: {_date}\n";
        details += $"Time: {_time}\n";
        details += $"Address: {_address.GetFullAddress()}";
        return details;
    }
}

class Lecture : Event  // Derived class - inherits all base properties and methods
{
    private string _speaker;    // Unique to Lecture
    private int _capacity;      // Unique to Lecture
}

class Reception : Event  // Different derived class
{
    private string _rsvpEmail;  // Unique to Reception
}
```

---

### 4. Polymorphism

**Definition:** Polymorphism is the principle of allowing objects of different types to be treated uniformly through a common interface. It's achieved through method overriding, where derived classes override virtual methods defined in the base class. The correct version of a method is called based on the actual type of the object at runtime, not the type of the reference variable.

**Use in My Final Project:**
In Foundation4 (Exercise Tracking), I created an Activity base class with virtual methods: `GetDistance()`, `GetSpeed()`, `GetPace()`, and `GetSummary()`. Each activity type (Running, Cycling, Swimming) overrides these methods with its own calculation. Running stores distance directly, so its `GetDistance()` returns `_distance`. Cycling stores speed, so it calculates distance as `(_speed / 60) * _minutes`. Swimming stores laps, so it calculates distance as `(_laps * 50 / 1000) * 0.62`. The beautiful part: I can store all three types in a single `List<Activity>` and call `GetSummary()` on each one—the correct version automatically runs based on the actual object type:

**Example:**
```csharp
List<Activity> activities = new List<Activity>();
activities.Add(new Running("03 Nov 2022", 30, 3.0));      // Stores distance
activities.Add(new Cycling("04 Nov 2022", 45, 12.0));     // Stores speed
activities.Add(new Swimming("05 Nov 2022", 60, 50));      // Stores laps

foreach (Activity activity in activities)
{
    // GetSummary() calls the CORRECT version based on actual type
    Console.WriteLine(activity.GetSummary());
}
// Output:
// 03 Nov 2022 Running (30 min) - Distance 3.0 miles, Speed: 6.0 mph, Pace: 10.0 min per mile
// 04 Nov 2022 Cycling (45 min) - Distance 9.0 miles, Speed: 12.0 mph, Pace: 5.0 min per mile
// 05 Nov 2022 Swimming (60 min) - Distance 1.6 miles, Speed: 1.6 mph, Pace: 38.7 min per mile
```

---

## How These Principles Enable Flexibility for Change

These four principles work together to make my final project remarkably flexible for future changes. Here are specific examples:

### Scenario 1: Adding a New Comment Type to YouTube Videos
If the company wanted to add a "rating" property to comments, with traditional code, we'd need to modify the Comment class and update every place that creates or displays comments. But with abstraction, users of the Comment class don't know its internal structure. We can enhance the Comment class with rating support, and existing code using `GetText()` and `GetCommenter()` continues working without changes.

### Scenario 2: Changing Shipping Costs in Orders
The business calls and says: "We're opening distribution centers worldwide—USA is now $3, Canada is $5, everything else is $20." With encapsulation, all shipping logic is in one `GetTotal()` method. I modify the logic once:
```csharp
if (_customer.IsInUSA())
    total += 3;
else if (_customer.IsInCanada())
    total += 5;
else
    total += 20;
```
No other code is affected. Without encapsulation, shipping logic might be scattered across the codebase—a nightmare to change.

### Scenario 3: Adding New Event Types
The event company wants to add "Corporate Conference" and "Wedding" event types. With inheritance, I create two new classes that inherit from Event. They automatically get all base functionality: `GetStandardDetails()`, the properties, everything. I only write code specific to conferences and weddings. If I need to add a new common property (like "ticket_price"), I add it once to the Event base class and all existing and future event types automatically have it.

### Scenario 4: Adding New Exercise Activities
The fitness center wants to track "StairClimbing" and "Rowing" activities. With polymorphism, I create two new classes inheriting from Activity, override the calculation methods, and add them to the existing `List<Activity>`. The main program loop doesn't change—it continues iterating and calling `GetSummary()`, which automatically uses the correct version for each type. The polymorphic collection handles everything seamlessly.

### The Power of These Principles Together

These principles create a codebase where:
- **New features** can be added with minimal modification to existing code
- **Business logic changes** are isolated to one location
- **New types** can be added by creating new classes, not modifying old ones
- **Code is reused** rather than duplicated, so bugs fixed in one place benefit everywhere
- **Teams can work** on different classes without interfering with each other

This is what experienced programmers mean by "extensibility" and "maintainability." A program built on these principles can grow and change without becoming a tangled mess. Without these principles, every change requires touching many files, risking bugs, and making the code harder to understand. That's why these principles are fundamental to professional software development.

