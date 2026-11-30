# Design Implementation Guide - Quick Reference

This guide provides quick reference information for implementing the Foundation 4 programs based on the design.

## File Organization

Each program should be in its own directory within `/final/`:
- `final/Foundation1/` - YouTube Videos (Abstraction)
- `final/Foundation2/` - Online Ordering (Encapsulation)
- `final/Foundation3/` - Event Planning (Inheritance)
- `final/Foundation4/` - Exercise Tracking (Polymorphism)

## Class Files Per Program

### Foundation 1: YouTube Videos
```
Foundation1/
├── Program.cs          (Main entry point)
├── Video.cs            (Abstraction concept)
└── Comment.cs          (Supporting class)
```

### Foundation 2: Online Ordering
```
Foundation2/
├── Program.cs          (Main entry point)
├── Order.cs            (Core encapsulation)
├── Product.cs          (Product details)
├── Customer.cs         (Customer info)
└── Address.cs          (Reusable component)
```

### Foundation 3: Event Planning
```
Foundation3/
├── Program.cs          (Main entry point)
├── Event.cs            (Base class with shared code)
├── Lecture.cs          (Derived: adds speaker, capacity)
├── Reception.cs        (Derived: adds RSVP email)
├── OutdoorGathering.cs (Derived: adds weather)
└── Address.cs          (Reusable component)
```

### Foundation 4: Exercise Tracking
```
Foundation4/
├── Program.cs          (Main entry point)
├── Activity.cs         (Base class with virtual methods)
├── Running.cs          (Derived: stores distance)
├── Cycling.cs          (Derived: stores speed)
└── Swimming.cs         (Derived: stores laps)
```

## Naming Conventions (REQUIRED)

Follow these consistently throughout all code:

| Element | Convention | Example |
|---------|-----------|---------|
| Private fields | `_camelCase` | `_title`, `_distance`, `_comments` |
| Public properties/methods | `PascalCase` | `GetTitle()`, `AddComment()` |
| Parameters & local vars | `camelCase` | `title`, `distance`, `comments` |
| Class names | `PascalCase` | `Video`, `Order`, `Activity` |
| Constants | `SCREAMING_SNAKE_CASE` | `SHIPPING_USA = 5.00m` |

## Key Implementation Notes

### Foundation 1: Abstraction
- Video holds the List<Comment> internally
- Use `AddComment()` method, not direct list access
- GetCommentCount() returns list.Count
- DisplayVideo() encapsulates output formatting

### Foundation 2: Encapsulation
- **ALL member variables MUST be private** (`private` keyword)
- Provide public methods for data access
- GetTotal() calculates shipping based on IsInUSA()
- Shipping: $5 (USA), $35 (not USA)
- Product.GetTotalCost() = price × quantity

### Foundation 3: Inheritance
- Event is base class (can be abstract or concrete)
- Lecture, Reception, OutdoorGathering inherit from Event
- Use `protected` for attributes subclasses need to access
- GetStandardDetails() in base class (called by all)
- GetFullDetails() and GetShortDescription() are virtual
- Each derived class overrides virtual methods

### Foundation 4: Polymorphism
- Activity is base class with virtual methods
- Running, Cycling, Swimming override virtual methods
- GetSummary() stays in base class but calls virtual methods
- All activities go in List<Activity>
- For loop casts to Activity and calls GetSummary()

## Calculation Formulas

### Swimming Distance
```csharp
// If using miles (50-meter lap)
double distance = (laps * 50 / 1000) * 0.62;

// If using kilometers (50-meter lap)
double distance = (laps * 50 / 1000);
```

### Speed Calculations
```csharp
// Speed = distance / time * 60 (converts to per-hour)
double speed = (distance / minutes) * 60;
```

### Pace Calculations
```csharp
// Pace = time / distance (minutes per unit distance)
double pace = minutes / distance;
```

## Console Output Format

### Foundation 1 Example
```
Video: "My Title"
  Author: John Doe
  Length: 320 seconds
  Comments: 3
  - Commenter 1: "Great video!"
  - Commenter 2: "Thanks for sharing"
  - Commenter 3: "Very helpful"
```

### Foundation 2 Example
```
Packing Label:
  Laptop (PROD001)
  Mouse (PROD002)

Shipping Label:
  John Doe
  123 Main St
  New York, NY
  USA

Total: $1,059.97
```

### Foundation 3 Example
```
Standard Details:
  Tech Talk
  "Let's talk about programming"
  Date: 15 Nov 2022
  Time: 2:00 PM
  Location: 123 Main St, New York, NY, USA

Full Details:
  [Standard info above]
  Speaker: Dr. Smith
  Capacity: 100

Short Description:
  Lecture: Tech Talk (15 Nov 2022)
```

### Foundation 4 Example
```
03 Nov 2022 Running (30 min)- Distance 3.0 miles, Speed 6.0 mph, Pace: 10.0 min per mile
03 Nov 2022 Cycling (45 min)- Distance 9.0 miles, Speed 12.0 mph, Pace: 5.0 min per mile
03 Nov 2022 Swimming (30 min)- Distance 0.62 miles, Speed 1.24 mph, Pace: 48.4 min per mile
```

## Common Implementation Patterns

### Private Field with Public Getter/Setter
```csharp
private string _name;

public string GetName()
{
    return _name;
}

public void SetName(string name)
{
    _name = name;
}
```

### Constructor Pattern
```csharp
public ClassName(string param1, int param2)
{
    _field1 = param1;
    _field2 = param2;
}
```

### Virtual Method Pattern (Inheritance)
```csharp
// Base class
public virtual string GetDetails()
{
    return _title;
}

// Derived class
public override string GetDetails()
{
    return base.GetDetails() + " - " + _speaker;
}
```

### Polymorphic List Usage
```csharp
List<BaseClass> items = new List<BaseClass>();
items.Add(new DerivedClass1());
items.Add(new DerivedClass2());

foreach (BaseClass item in items)
{
    Console.WriteLine(item.VirtualMethod()); // Calls each type's version
}
```

## Testing Strategy

For each program:
1. Create objects of each class type
2. Set all attributes via constructors or setters
3. Call all public methods
4. Verify output matches requirements
5. Test edge cases (empty lists, special characters, etc.)

## Submission Checklist

- [ ] All class files created with proper naming
- [ ] All member variables are private with `_camelCase` names
- [ ] All classes have constructors
- [ ] All methods have proper names (`PascalCase`)
- [ ] All parameters and local variables use `camelCase`
- [ ] No lambdas or expression-bodied members
- [ ] No properties; use Get/Set methods
- [ ] Program.cs creates sample data and displays results
- [ ] Code follows inheritance (Program 3) and polymorphism (Program 4)
- [ ] All calculations are accurate
- [ ] Output formatting is clean and readable
- [ ] Comments explain non-obvious code
- [ ] Design file submitted to I-Learn

## References

- Complete Design: `FINAL-DESIGN-SUBMISSION.md`
- Interaction Flows: `W11-Interaction-Flows.md`
- Class Diagrams: `W11-Program*.puml` files
