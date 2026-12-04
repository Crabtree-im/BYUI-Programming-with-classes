# Foundation 4 Programs - Quick Reference Card

## Program 1: YouTube Videos (Abstraction)
```
PURPOSE: Track videos and comments
PRINCIPLE: Hide implementation complexity

CLASSES:
  Video
    ├─ Attributes: _title, _author, _length, _comments
    └─ Methods: GetTitle(), GetAuthor(), GetLength()
               AddComment(), GetCommentCount(), DisplayVideo()
  
  Comment
    ├─ Attributes: _commenter, _text
    └─ Methods: GetCommenter(), GetText(), DisplayComment()

INTERACTION:
  Program → Creates Videos
         → Adds Comments to Videos (via AddComment)
         → Displays all Videos (which display their comments)

KEY CONCEPT: Video manages its own list of comments
             Clients don't manipulate the list directly
```

---

## Program 2: Online Ordering (Encapsulation)
```
PURPOSE: Process customer orders with shipping
PRINCIPLE: Hide business logic and rules

CLASSES:
  Order
    ├─ Attributes: _products, _customer
    └─ Methods: AddProduct(), GetTotal() [+ shipping],
               GetPackingLabel(), GetShippingLabel()
  
  Product
    ├─ Attributes: _name, _productId, _pricePerUnit, _quantity
    └─ Methods: GetName(), GetProductId(), GetPrice(), GetQuantity()
               GetTotalCost()
  
  Customer
    ├─ Attributes: _name, _address
    └─ Methods: GetName(), GetAddress(), IsInUSA()
  
  Address
    ├─ Attributes: _street, _city, _state, _country
    └─ Methods: GetFullAddress(), IsInUSA()

BUSINESS RULES (Encapsulated):
  Shipping: USA = $5, International = $35
  Total = Sum(Products) + Shipping

INTERACTION:
  Order contains Products + Customer
  Customer contains Address
  Shipping cost calculated by Order based on Customer's Address
```

---

## Program 3: Event Planning (Inheritance)
```
PURPOSE: Manage different event types
PRINCIPLE: Code reuse through inheritance

INHERITANCE HIERARCHY:
           ┌─────────────────┐
           │  Event (Base)   │
           │ ─────────────── │
           │ _title          │
           │ _description    │
           │ _date           │
           │ _time           │
           │ _address        │
           │ ─────────────── │
           │ GetStandardDetails()
           │ GetFullDetails() [virtual]
           │ GetShortDescription() [virtual]
           └────────┬────────┘
                    │
         ┌──────────┼──────────┐
         │          │          │
         ▼          ▼          ▼
      Lecture   Reception  OutdoorGathering
      (speaker) (email)    (weather)
      capacity

SHARED: GetStandardDetails() - all events use same code
UNIQUE: GetFullDetails(), GetShortDescription() - each overrides

INTERACTION:
  Program creates one of each event type
  Calls GetStandardDetails() [same for all]
  Calls GetFullDetails() [unique output per type]
  Calls GetShortDescription() [unique output per type]
```

---

## Program 4: Exercise Tracking (Polymorphism)
```
PURPOSE: Track different exercise types with unified interface
PRINCIPLE: Different types, same method, different behaviors

INHERITANCE HIERARCHY:
           ┌──────────────────────┐
           │  Activity (Base)     │
           │ ────────────────────│
           │ _date                │
           │ _minutes             │
           │ ────────────────────│
           │ GetDistance() [v]    │
           │ GetSpeed() [v]       │
           │ GetPace() [v]        │
           │ GetSummary()         │
           └────────┬─────────────┘
                    │
         ┌──────────┼──────────┐
         │          │          │
         ▼          ▼          ▼
      Running   Cycling    Swimming
      (distance) (speed)    (laps)

VIRTUAL METHODS (each type computes differently):
  Running:   GetDistance() → stored
             GetSpeed() → distance/minutes*60
             GetPace() → minutes/distance
  
  Cycling:   GetDistance() → speed/60*minutes
             GetSpeed() → stored
             GetPace() → 60/speed
  
  Swimming:  GetDistance() → (laps*50/1000)*0.62
             GetSpeed() → distance/minutes*60
             GetPace() → minutes/distance

POLYMORPHIC USAGE:
  List<Activity> activities = new List<Activity>();
  activities.Add(new Running(...));
  activities.Add(new Cycling(...));
  activities.Add(new Swimming(...));
  
  foreach(Activity a in activities) {
      Console.WriteLine(a.GetSummary());  // Each calls its own version
  }

INTERACTION:
  Single list stores different types
  Same method call, different behaviors
  New types can be added without changing loop code
```

---

## Comparison Table

| Feature | Program 1 | Program 2 | Program 3 | Program 4 |
|---------|-----------|----------|----------|-----------|
| **Principle** | Abstraction | Encapsulation | Inheritance | Polymorphism |
| **Classes** | 2 | 4 | 5 | 4 |
| **Key Class** | Video | Order | Event | Activity |
| **Data Hiding** | Comment list hidden | All fields private | Base/Derived split | Polymorphic calculation |
| **Reuse Method** | Simple interface | Public methods | Base class inheritance | Virtual methods |
| **Main Loop** | For each Video | For each Order | For each Event | For each Activity |
| **Output** | Video + comments | Totals + labels | Event details | Activity summary |

---

## Implementation Checklist

### All Programs
- [ ] Create separate .cs file for each class
- [ ] Use `_camelCase` for all private fields
- [ ] Use `PascalCase` for class and method names
- [ ] Add constructors to all classes
- [ ] All fields are `private`, access via methods
- [ ] No expression bodies or lambdas
- [ ] Include comments for non-obvious logic

### Program 1
- [ ] Video maintains List<Comment>
- [ ] AddComment() adds to list
- [ ] GetCommentCount() returns list.Count
- [ ] DisplayVideo() shows all comments

### Program 2
- [ ] All fields in all classes are private
- [ ] Order.GetTotal() calculates sum + shipping
- [ ] IsInUSA() logic: country == "USA"
- [ ] Product.GetTotalCost() = price × quantity

### Program 3
- [ ] Event is base class
- [ ] Lecture, Reception, OutdoorGathering inherit Event
- [ ] Use `protected` for fields subclasses access
- [ ] GetStandardDetails() in base only
- [ ] Override GetFullDetails() in each derived
- [ ] Override GetShortDescription() in each derived

### Program 4
- [ ] Activity is base class with virtual methods
- [ ] Running, Cycling, Swimming inherit Activity
- [ ] Each overrides GetDistance(), GetSpeed(), GetPace()
- [ ] GetSummary() uses virtual methods
- [ ] Add all three types to List<Activity>
- [ ] Loop through list calling GetSummary()

---

## Expected Output Examples

### Program 1
```
Video: "Introduction to C#"
  Author: Jane Smith
  Length: 600 seconds
  Comments: 2
  - User123: "Very helpful tutorial!"
  - CodeMaster: "Thanks for the clear explanation"
```

### Program 2
```
Packing Label:
Laptop (LAPTOP001)
Mouse (MOUSE001)

Shipping Label:
John Doe
123 Main Street
Springfield, IL
USA

Total: $1059.98
```

### Program 3
```
=== Lecture: Tech Talk (15 Nov 2022) ===
Speaker: Dr. Smith
Capacity: 100

=== Reception: Networking Event (20 Nov 2022) ===
RSVP: rsvp@example.com

=== Outdoor Gathering: Park Picnic (22 Nov 2022) ===
Weather: Sunny, 75°F
```

### Program 4
```
03 Nov 2022 Running (30 min)- Distance 3.0 miles, Speed 6.0 mph, Pace: 10.0 min per mile
03 Nov 2022 Cycling (45 min)- Distance 9.0 miles, Speed 12.0 mph, Pace: 5.0 min per mile
03 Nov 2022 Swimming (30 min)- Distance 0.62 miles, Speed 1.24 mph, Pace: 48.4 min per mile
```

---

## Critical Design Points

✅ **Program 1:** Clients never see List<Comment> directly  
✅ **Program 2:** Business rules (shipping, totals) are hidden in methods  
✅ **Program 3:** Common code exists once in Event base class  
✅ **Program 4:** New activity types add without changing loop code  

**Remember:** Each principle is about code organization, reusability, and maintainability!
