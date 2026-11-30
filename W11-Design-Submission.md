# W11 Final Project Design - Foundation 4

## Overview
This document presents the design for all four Foundation 4 programs as part of the Final Project Design Activity. Each program demonstrates one of the four OOP principles: Abstraction, Encapsulation, Inheritance, and Polymorphism.

---

## Program 1: Abstraction with YouTube Videos

### Project Description
A program to track YouTube videos and their comments. The system maintains a collection of videos, each with metadata (title, author, length) and associated comments from viewers.

### Class Diagram

See `W11-Program1-YouTube.puml` for PlantUML source.

```
        ┌─────────────────────────────┐
        │          Video              │
        ├─────────────────────────────┤
        │ - _title: string            │
        │ - _author: string           │
        │ - _length: int              │
        │ - _comments: List<Comment>  │
        ├─────────────────────────────┤
        │ + Video(string, string, int)│
        │ + GetTitle(): string        │
        │ + GetAuthor(): string       │
        │ + GetLength(): int          │
        │ + AddComment(Comment): void │
        │ + GetCommentCount(): int    │
        │ + DisplayVideo(): void      │
        └──────────┬──────────────────┘
                   │ contains many
                   │
                   v
        ┌─────────────────────────────┐
        │       Comment               │
        ├─────────────────────────────┤
        │ - _commenter: string        │
        │ - _text: string             │
        ├─────────────────────────────┤
        │ + Comment(string, string)   │
        │ + GetCommenter(): string    │
        │ + GetText(): string         │
        │ + DisplayComment(): void    │
        └─────────────────────────────┘
```

### Classes and Responsibilities

#### Video
**Attributes:**
- `_title: string` - The title of the video
- `_author: string` - The author/creator of the video
- `_length: int` - Length of video in seconds
- `_comments: List<Comment>` - Collection of comments on this video

**Behaviors:**
- `Video(string title, string author, int length)` - Constructor
- `GetTitle(): string` - Returns the video title
- `GetAuthor(): string` - Returns the author name
- `GetLength(): int` - Returns the length in seconds
- `AddComment(Comment comment): void` - Adds a comment to the video
- `GetCommentCount(): int` - Returns the number of comments
- `DisplayVideo(): void` - Displays video information with all comments

#### Comment
**Attributes:**
- `_commenter: string` - Name of the person commenting
- `_text: string` - Text content of the comment

**Behaviors:**
- `Comment(string commenter, string text)` - Constructor
- `GetCommenter(): string` - Returns the commenter's name
- `GetText(): string` - Returns the comment text
- `DisplayComment(): void` - Displays the comment in formatted output

### Program Interaction

The Program class will:
1. Create 3-4 Video objects with title, author, and length
2. For each video, create 3-4 Comment objects and add them to the video
3. Store all videos in a List<Video>
4. Iterate through the list and call DisplayVideo() on each video
5. DisplayVideo() will show: title, author, length, comment count, and all individual comments

---

## Program 2: Encapsulation with Online Ordering

### Project Description
An ordering system that manages products, customers, addresses, and orders. The system calculates shipping costs, generates packing and shipping labels, and computes order totals based on encapsulated business logic.

### Class Diagram

```
+----------------------+
|      Program         |
+----------------------+
| + Main(string[]):    |
|   - Create orders    |
|   - Calculate totals |
|   - Generate labels  |
+----------------------+
        |
        | creates
        v
+-------------------+       +-------------------+
|      Order        | ----> |    Customer       |
+-------------------+       +-------------------+
| - _products: List | 1   * | - _name: string   |
| - _customer: Cust |       | - _address: Addr  |
+-------------------+       +-------------------+
| + Order(Customer) |       | + GetName(): str  |
| + AddProduct(...) |       | + GetAddress()... |
| + GetTotal(): dec |       | + IsInUSA(): bool |
| + GetPacking...() |       +-------------------+
| + GetShipping...()          |
+-------------------+         | contains 1
        |                     v
        | contains many  +-------------------+
        v                |    Address        |
+-------------------+    +-------------------+
|    Product        |    | - _street: string |
+-------------------+    | - _city: string   |
| - _name: string   |    | - _state: string  |
| - _productId: str |    | - _country: string|
| - _price: decimal |    +-------------------+
| - _quantity: int  |    | + Address(...)
+-------------------+    | + GetFullAddress()
| + GetName(): str  |    | + IsInUSA(): bool
| + GetProductId()  |    +-------------------+
| + GetPrice(): dec |
| + GetQuantity()   |
| + GetTotalCost(): |
+-------------------+
```

### Classes and Responsibilities

#### Address
**Attributes:**
- `_street: string` - Street address
- `_city: string` - City name
- `_state: string` - State or province
- `_country: string` - Country name

**Behaviors:**
- `Address(string street, string city, string state, string country)` - Constructor
- `IsInUSA(): bool` - Returns true if country is "USA"
- `GetFullAddress(): string` - Returns formatted full address with newlines

#### Customer
**Attributes:**
- `_name: string` - Customer's name
- `_address: Address` - Customer's address object

**Behaviors:**
- `Customer(string name, Address address)` - Constructor
- `GetName(): string` - Returns customer name
- `GetAddress(): Address` - Returns address object
- `IsInUSA(): bool` - Calls IsInUSA() on address

#### Product
**Attributes:**
- `_name: string` - Product name
- `_productId: string` - Unique product identifier
- `_pricePerUnit: decimal` - Price per unit
- `_quantity: int` - Quantity ordered

**Behaviors:**
- `Product(string name, string productId, decimal price, int quantity)` - Constructor
- `GetName(): string` - Returns product name
- `GetProductId(): string` - Returns product ID
- `GetPrice(): decimal` - Returns price per unit
- `GetQuantity(): int` - Returns quantity
- `GetTotalCost(): decimal` - Returns price × quantity

#### Order
**Attributes:**
- `_products: List<Product>` - List of products in order
- `_customer: Customer` - Customer for this order

**Behaviors:**
- `Order(Customer customer)` - Constructor
- `AddProduct(Product product): void` - Adds a product to the order
- `GetTotal(): decimal` - Calculates total (all products + shipping)
  - Shipping: $5 if USA, $35 if not USA
- `GetPackingLabel(): string` - Returns string with product names and IDs
- `GetShippingLabel(): string` - Returns customer name and address

### Program Interaction

The Program class will:
1. Create at least 2 Customer objects with addresses
2. Create at least 2-3 Product objects
3. Create Order objects, adding products to each
4. Call GetTotal(), GetPackingLabel(), and GetShippingLabel() on each order
5. Display all results showing encapsulated calculations and business logic

---

## Program 3: Inheritance with Event Planning

### Project Description
An event management system that tracks different types of events (Lectures, Receptions, Outdoor Gatherings) through a common Event base class. Each event type has specific attributes and can generate different marketing messages.

### Class Diagram

```
+----------------------------------+
|          Event (Base)            |
+----------------------------------+
| # _title: string                 |
| # _description: string           |
| # _date: string                  |
| # _time: string                  |
| # _address: Address              |
+----------------------------------+
| + Event(string, string, string,  |
|   string, Address)               |
| + GetTitle(): string             |
| + GetDescription(): string       |
| + GetDate(): string              |
| + GetTime(): string              |
| + GetAddress(): Address          |
| + GetStandardDetails(): string   |
| + GetFullDetails(): virtual      |
| + GetShortDescription(): virtual |
+----------------------------------+
       /            |            \
      /             |             \
     /              |              \
    v               v               v
+----------+ +-----------+ +-----------------+
| Lecture  | | Reception | | OutdoorGathering|
+----------+ +-----------+ +-----------------+
|_speaker  | |_email     | |_weather         |
|_capacity | |           | |                 |
+----------+ +-----------+ +-----------------+
|GetFull() | |GetFull()  | |GetFull()        |
|GetShort()| |GetShort() | |GetShort()       |
+----------+ +-----------+ +-----------------+

+----------------------------------+
|          Address                 |
+----------------------------------+
| - _street: string                |
| - _city: string                  |
| - _state: string                 |
| - _country: string               |
+----------------------------------+
| + GetFullAddress(): string       |
+----------------------------------+

+----------------------------------+
|          Program                 |
+----------------------------------+
| + Main(string[]):                |
|   - Create events of each type   |
|   - Call GetStandardDetails()    |
|   - Call GetFullDetails()        |
|   - Call GetShortDescription()   |
+----------------------------------+
```

### Classes and Responsibilities

#### Address
**Attributes:**
- `_street: string` - Street address
- `_city: string` - City name
- `_state: string` - State or province
- `_country: string` - Country name

**Behaviors:**
- `Address(string street, string city, string state, string country)` - Constructor
- `GetFullAddress(): string` - Returns formatted full address with newlines

#### Event (Base Class)
**Attributes:**
- `_title: string` - Event title
- `_description: string` - Event description
- `_date: string` - Event date
- `_time: string` - Event time
- `_address: Address` - Event address

**Behaviors:**
- `Event(string title, string description, string date, string time, Address address)` - Constructor
- `GetTitle(): string` - Returns title
- `GetDescription(): string` - Returns description
- `GetDate(): string` - Returns date
- `GetTime(): string` - Returns time
- `GetAddress(): Address` - Returns address object
- `GetStandardDetails(): string` - Returns title, description, date, time, address
- `GetFullDetails(): virtual string` - Overridden by derived classes
- `GetShortDescription(): virtual string` - Overridden by derived classes

#### Lecture (Derived)
**Additional Attributes:**
- `_speaker: string` - Speaker name
- `_capacity: int` - Maximum attendees

**Additional Behaviors:**
- `Lecture(...)` - Constructor
- `GetSpeaker(): string` - Returns speaker name
- `GetCapacity(): int` - Returns capacity
- `GetFullDetails(): string` - Overrides base; returns all event details + speaker and capacity
- `GetShortDescription(): string` - Overrides base; returns "Lecture: [title] [date]"

#### Reception (Derived)
**Additional Attributes:**
- `_email: string` - RSVP email address

**Additional Behaviors:**
- `Reception(...)` - Constructor
- `GetEmail(): string` - Returns email
- `GetFullDetails(): string` - Overrides base; returns all event details + RSVP email
- `GetShortDescription(): string` - Overrides base; returns "Reception: [title] [date]"

#### OutdoorGathering (Derived)
**Additional Attributes:**
- `_weather: string` - Weather forecast

**Additional Behaviors:**
- `OutdoorGathering(...)` - Constructor
- `GetWeather(): string` - Returns weather forecast
- `GetFullDetails(): string` - Overrides base; returns all event details + weather forecast
- `GetShortDescription(): string` - Overrides base; returns "Outdoor Gathering: [title] [date]"

### Program Interaction

The Program class will:
1. Create one or more Lecture object(s) with speaker and capacity
2. Create one or more Reception object(s) with RSVP email
3. Create one or more OutdoorGathering object(s) with weather forecast
4. For each event, call GetStandardDetails() and display the result
5. For each event, call GetFullDetails() and display the result
6. For each event, call GetShortDescription() and display the result
7. Use polymorphism to handle all event types uniformly through virtual methods

---

## Program 4: Polymorphism with Exercise Tracking

### Project Description
A fitness tracking system that records different types of exercise activities (Running, Cycling, Swimming). Each activity type calculates distance, speed, and pace differently, demonstrating polymorphic behavior through method overriding.

### Class Diagram

```
+------------------------------+
|    Activity (Base)           |
+------------------------------+
| # _date: string              |
| # _minutes: int              |
+------------------------------+
| + Activity(string, int)      |
| + GetDate(): string          |
| + GetMinutes(): int          |
| + GetDistance(): virtual     |
| + GetSpeed(): virtual        |
| + GetPace(): virtual         |
| + GetSummary(): string       |
+------------------------------+
       /           |           \
      /            |            \
     /             |             \
    v              v              v
+----------+  +----------+ +----------+
| Running  |  | Cycling  | | Swimming |
+----------+  +----------+ +----------+
|_distance |  |_speed    | |_laps     |
|          |  |          | |          |
+----------+  +----------+ +----------+
|GetDist() |  |GetDist() | |GetDist() |
|GetSpeed()   |GetSpeed()| |GetSpeed()|
|GetPace()    |GetPace() | |GetPace() |
+----------+  +----------+ +----------+

+------------------------------+
|       Program                |
+------------------------------+
| + Main(string[]):            |
|   - Create activities        |
|   - Add to List<Activity>    |
|   - Iterate & call GetSum()  |
+------------------------------+
```

### Classes and Responsibilities

#### Activity (Base Class)
**Attributes:**
- `_date: string` - Date of activity (formatted as "DD Mon YYYY")
- `_minutes: int` - Duration in minutes

**Behaviors:**
- `Activity(string date, int minutes)` - Constructor
- `GetDate(): string` - Returns date
- `GetMinutes(): int` - Returns minutes
- `GetDistance(): virtual double` - Overridden by derived classes
- `GetSpeed(): virtual double` - Overridden by derived classes
  - Formula: (distance / minutes) × 60
- `GetPace(): virtual double` - Overridden by derived classes
  - Formula: minutes / distance
- `GetSummary(): string` - Returns formatted summary (can call virtual methods)
  - Format: "DD Mon YYYY Activity (XXX min)- Distance X.X miles, Speed X.X mph, Pace: X.X min per mile"

#### Running (Derived)
**Additional Attributes:**
- `_distance: double` - Distance in miles

**Additional Behaviors:**
- `Running(string date, int minutes, double distance)` - Constructor
- `GetDistance(): double` - Returns distance (stored value)
- `GetSpeed(): double` - Calculates and returns speed in mph
- `GetPace(): double` - Calculates and returns pace in minutes per mile

#### Cycling (Derived)
**Additional Attributes:**
- `_speed: double` - Speed in mph

**Additional Behaviors:**
- `Cycling(string date, int minutes, double speed)` - Constructor
- `GetDistance(): double` - Calculates: (speed / 60) × minutes
- `GetSpeed(): double` - Returns speed (stored value)
- `GetPace(): double` - Calculates: 60 / speed

#### Swimming (Derived)
**Additional Attributes:**
- `_laps: int` - Number of laps completed

**Additional Behaviors:**
- `Swimming(string date, int minutes, int laps)` - Constructor
- `GetDistance(): double` - Calculates: (laps × 50) / 1000 × 0.62 (miles)
- `GetSpeed(): double` - Calculates: (distance / minutes) × 60
- `GetPace(): double` - Calculates: minutes / distance

### Program Interaction

The Program class will:
1. Create at least one Running activity with date, minutes, and distance
2. Create at least one Cycling activity with date, minutes, and speed
3. Create at least one Swimming activity with date, minutes, and laps
4. Add all activities to a single `List<Activity>`
5. Iterate through the list using a foreach loop
6. Call GetSummary() on each activity (polymorphic call)
7. Display all summaries
8. Demonstrate that GetSummary() works for all activity types despite different internal calculations

---

## Design Summary

### Principles Demonstrated

**Abstraction (Program 1):**
- Video and Comment classes abstract away the details of data storage
- Clients interact with simple, high-level methods rather than managing raw collections

**Encapsulation (Program 2):**
- All member variables are private with appropriate getters/setters
- Order class encapsulates shipping cost calculation logic
- Address and Customer classes hide internal representation

**Inheritance (Program 3):**
- Event base class contains shared attributes and common methods
- Derived classes (Lecture, Reception, OutdoorGathering) inherit common structure
- Eliminates code duplication for common event information

**Polymorphism (Program 4):**
- Activity base class defines virtual methods for distance, speed, and pace
- Each activity type (Running, Cycling, Swimming) calculates these values differently
- GetSummary() uses virtual methods to work correctly with all activity types
- Single List<Activity> can store and process different activity types uniformly

### Consistency Notes

All programs follow:
- `_camelCase` for private fields
- `PascalCase` for class and method names
- `camelCase` for parameters and local variables
- Private member variables with public getters/setters
- Constructors for initialization
- No lambdas or expression-bodied members
- Clear separation of concerns with specific class responsibilities
