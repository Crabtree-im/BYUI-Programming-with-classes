# Program Interaction and Flow Diagrams

## Program 1: YouTube Video Abstraction - Execution Flow

```
Program.Main()
    │
    ├─► Create Video objects (3-4 videos)
    │   Each with title, author, length
    │
    ├─► For each Video:
    │   └─► AddComment() 3-4 times
    │       └─► Create Comment objects
    │
    ├─► Add all Videos to List<Video>
    │
    └─► Iterate List and DisplayVideo()
        For each Video:
        ├─► Print: Title, Author, Length
        ├─► Call GetCommentCount()
        └─► For each Comment in video:
            └─► DisplayComment()
                (Print Commenter & Text)

Data Flow:
    Comment
       │
       ├─ _commenter: "User Name"
       └─ _text: "Comment text here"

    Video
       │
       ├─ _title: "Video Title"
       ├─ _author: "Creator Name"
       ├─ _length: 320 (seconds)
       └─ _comments: [ Comment, Comment, ... ]

    List<Video>: [ Video, Video, Video, Video ]
```

## Program 2: Online Ordering Encapsulation - Execution Flow

```
Program.Main()
    │
    ├─► Create Address objects
    │   └─ For USA: country = "USA"
    │   └─ For International: country = "Canada", etc.
    │
    ├─► Create Customer objects
    │   └─► Customer(name, address)
    │
    ├─► Create Product objects (2-3 per order)
    │   └─► Product(name, id, price, quantity)
    │
    ├─► Create Order objects
    │   └─► For each Order:
    │       └─► AddProduct() 2-3 times
    │
    ├─► For each Order:
    │   ├─► GetTotal()
    │   │   └─► Sum all products' GetTotalCost()
    │   │   └─► Add shipping: $5 (USA) or $35 (not USA)
    │   │
    │   ├─► GetPackingLabel()
    │   │   └─► Return: Product Name + Product ID for each
    │   │
    │   └─► GetShippingLabel()
    │       └─► Return: Customer Name + Customer Address
    │
    └─► Display all results

Shipping Cost Decision Logic:
    customer.IsInUSA()
        └─► address.IsInUSA()
            └─► return (_country == "USA")

Total Calculation:
    total = 0
    for each product in _products:
        total += product.GetTotalCost()
    
    if customer.IsInUSA():
        total += 5.00  // USA shipping
    else:
        total += 35.00 // International shipping
    
    return total
```

## Program 3: Event Planning Inheritance - Execution Flow

```
Program.Main()
    │
    ├─► Create Address objects
    │
    ├─► Create Event objects (at least one of each):
    │
    │   ├─► Lecture(title, description, date, time, address, speaker, capacity)
    │   │
    │   ├─► Reception(title, description, date, time, address, email)
    │   │
    │   └─► OutdoorGathering(title, description, date, time, address, weather)
    │
    ├─► For each Event (uses polymorphism):
    │   │
    │   ├─► GetStandardDetails()
    │   │   └─► Returns: Title, Description, Date, Time, Address
    │   │   └─► Same implementation for ALL event types
    │   │   └─► Defined in Event base class
    │   │
    │   ├─► GetFullDetails() [virtual/polymorphic]
    │   │   │
    │   │   ├─ Lecture:
    │   │   │  └─► Standard + Speaker Name + Capacity
    │   │   │
    │   │   ├─ Reception:
    │   │   │  └─► Standard + RSVP Email
    │   │   │
    │   │   └─ OutdoorGathering:
    │   │      └─► Standard + Weather Forecast
    │   │
    │   └─► GetShortDescription() [virtual/polymorphic]
    │       └─► Returns: "EventType: Title (Date)"
    │
    └─► Display all messages for each event

Inheritance Hierarchy:
    Event (Base)
       ├─ _title, _description, _date, _time, _address
       ├─ GetStandardDetails() [same for all]
       ├─ GetFullDetails() [override per type]
       └─ GetShortDescription() [override per type]
       
       ├─► Lecture
       │   ├─ _speaker, _capacity
       │   └─ GetFullDetails() returns standard + speaker info
       │
       ├─► Reception
       │   ├─ _email
       │   └─ GetFullDetails() returns standard + email
       │
       └─► OutdoorGathering
           ├─ _weather
           └─ GetFullDetails() returns standard + weather
```

## Program 4: Exercise Tracking Polymorphism - Execution Flow

```
Program.Main()
    │
    ├─► Create Activity objects of different types:
    │   │
    │   ├─► Running("03 Nov 2022", 30, 3.0)
    │   ├─► Cycling("03 Nov 2022", 45, 12.0)
    │   └─► Swimming("03 Nov 2022", 30, 20)
    │
    ├─► Add ALL to single List<Activity>
    │   └─► List can hold any Activity subtype
    │
    ├─► Iterate through List<Activity>:
    │   └─► foreach(Activity a in activities)
    │       │
    │       └─► a.GetSummary() [POLYMORPHIC]
    │           └─► Calls GetDistance(), GetSpeed(), GetPace()
    │           └─► EACH subtype calculates differently
    │           └─► Returns formatted string
    │
    └─► Display all summaries

Polymorphic Calculations:

Running (distance stored):
    GetDistance() → return _distance
    GetSpeed() → (_distance / _minutes) * 60
    GetPace() → _minutes / _distance

Cycling (speed stored):
    GetDistance() → (_speed / 60) * _minutes
    GetSpeed() → return _speed
    GetPace() → 60 / _speed

Swimming (laps stored, distance calculated):
    GetDistance() → (_laps * 50 / 1000) * 0.62
    GetSpeed() → (GetDistance() / _minutes) * 60
    GetPace() → _minutes / GetDistance()

Virtual Method Overriding:
    Activity (base class defines virtual methods)
           ↓
    Running, Cycling, Swimming each override:
       - GetDistance()
       - GetSpeed()
       - GetPace()
       
    But GetSummary() stays in base class:
       It calls the virtual methods
       Each subtype's implementations are called
       Result: Same method call, different behaviors

Example Summary Output:
    "03 Nov 2022 Running (30 min)- Distance 3.0 miles, Speed 6.0 mph, Pace: 10.0 min per mile"
    "03 Nov 2022 Cycling (45 min)- Distance 9.0 miles, Speed 12.0 mph, Pace: 5.0 min per mile"
    "03 Nov 2022 Swimming (30 min)- Distance 0.62 miles, Speed 1.24 mph, Pace: 48.4 min per mile"
```

## Key Design Patterns Summary

### Program 1: Abstraction
- **Pattern**: Encapsulation of complexity
- **Interaction**: Client code doesn't manage List<Comment> directly
- **Benefit**: Video handles comment storage and retrieval

### Program 2: Encapsulation
- **Pattern**: Data hiding with business logic
- **Interaction**: Order doesn't expose products list; uses AddProduct() method
- **Benefit**: Shipping cost calculation is hidden; customers don't create incorrect orders

### Program 3: Inheritance
- **Pattern**: IS-A relationship
- **Interaction**: All events inherit common attributes; override display methods
- **Benefit**: Code reuse; common functionality in base class

### Program 4: Polymorphism
- **Pattern**: Compile-time known, runtime-determined behavior
- **Interaction**: Single List<Activity> stores different types; GetSummary() works for all
- **Benefit**: New activity types can be added without changing loop code
