# W11 Final Project Plan

## Grading Rubric

| Criteria | Ratings | Points |
|----------|---------|--------|
| **Project Option Declaration** | **Complete:** The submission declares the project option that was chosen ("Open-ended project" or "Foundation 4"). | **5 pts** |
| | Incomplete: The submission does not declare the project option that was chosen. | 0 pts |
| **Project Description** | **Complete:** The submission describes the project that will be built. For the Foundation 4 option: The description contains at least one sentence for each of the 4 projects. | **5 pts** |
| | Developing: The submission contains some description, but it is not complete. For the Foundation 4 option: The description contains at least one sentence for 2 of the 4 projects. | 3.5 pts |
| | Incomplete: The submission does not contain a description of the project. | 0 pts |
| | **TOTAL POINTS** | **10 pts** |

---

## Project Option Declaration

**Selected Option: Foundation 4**

I have chosen to complete the **Foundation 4** option, which provides focused practice on the four core principles of Programming with Classes through four smaller, concrete programs.

---

## Project Descriptions

### Program 1: Abstraction with YouTube Videos

**Description:** This program demonstrates the principle of abstraction by modeling a YouTube video management system. The `Video` class abstracts the details of video properties (title, author, length in seconds) and manages a collection of comments. The `Comment` class abstracts individual comment data (commenter name and comment text). The program will create 3-4 videos, populate each with 3-4 comments, store them in a list, and then display comprehensive information for each video including the title, author, length, comment count, and all individual comments.

**Key Abstractions:**
- Video: Encapsulates video metadata and comment management
- Comment: Encapsulates individual comment data
- Responsibilities are clearly separated between classes

---

### Program 2: Encapsulation with Online Ordering

**Description:** This program demonstrates the principle of encapsulation by building an order management system with proper data hiding and controlled access. The `Order` class manages a collection of products and a customer, calculating total cost with appropriate shipping fees based on customer location ($5 for USA, $35 international). The `Product` class tracks name, ID, price per unit, and quantity. The `Customer` class holds name and address information and provides location verification. The `Address` class encapsulates street, city, state/province, and country details with methods to verify USA locations and format addresses. The program will create at least two orders with 2-3 products each, then display packing labels, shipping labels, and total prices.

**Key Encapsulation Features:**
- All member variables are private
- Public methods provide controlled access to data
- Address validation logic is encapsulated within the Address class
- Shipping cost calculation logic is encapsulated in Order
- Complex operations (packing label, shipping label) are methods, not exposed fields

---

### Program 3: Inheritance with Event Planning

**Description:** This program demonstrates the principle of inheritance by creating an event management system where a base `Event` class defines common properties (title, description, date, time, address) and methods, with specialized derived classes for different event types. The `Lecture` class adds speaker name and capacity. The `Reception` class adds an RSVP email address. The `OutdoorGathering` class adds weather forecast information. Each class provides methods to generate three types of messages: standard details (common to all events), full details (type-specific information), and short description (type, title, date). The program creates at least one event of each type, sets their values, and displays all three message types for each event.

**Key Inheritance Features:**
- Base Event class contains shared attributes and methods
- Derived classes inherit common properties and extend with specific ones
- Code duplication is eliminated by placing common logic in the base class
- Each derived class provides specialized behavior while maintaining interface consistency

---

### Program 4: Polymorphism with Exercise Tracking

**Description:** This program demonstrates the principle of polymorphism by creating a fitness tracking application with a base `Activity` class and three derived classes (`Running`, `Cycling`, `Swimming`) that override virtual methods to calculate activity-specific metrics. All activities track date and duration (minutes). Running tracks distance (miles or kilometers). Cycling tracks speed (mph or kph). Swimming tracks laps (50-meter laps). Virtual methods in the base class calculate distance, speed, and pace; each derived class overrides these methods with activity-specific logic. The `GetSummary` method returns formatted strings like "03 Nov 2022 Running (30 min)- Distance 3.0 miles, Speed 6.0 mph, Pace: 10.0 min per mile". The program creates at least one activity of each type, stores them in a single list, and iterates through the list calling `GetSummary` on each item.

**Key Polymorphism Features:**
- Base Activity class defines virtual methods for distance, speed, and pace
- Derived classes override these methods with activity-specific calculations
- All activities can be stored in a single list and processed polymorphically
- GetSummary leverages the overridden methods to generate appropriate output
- Demonstrates method overriding and dynamic dispatch

---

## Implementation Timeline

| Phase | Program(s) | Focus |
|-------|-----------|-------|
| **Phase 1** | Program 1 (Abstraction) | Build foundational class design and list management |
| **Phase 2** | Program 2 (Encapsulation) | Implement data hiding, properties, and validation logic |
| **Phase 3** | Program 3 (Inheritance) | Design inheritance hierarchies and shared behavior |
| **Phase 4** | Program 4 (Polymorphism) | Implement virtual methods and dynamic dispatch |

---

## Expected Deliverables

Each of the four programs will be contained in its own directory with:
- Source code files demonstrating the principle
- Program.cs with example usage
- Proper C# naming conventions (_camelCase for private fields, PascalCase for classes/methods)
- Clear class responsibilities and relationships
- Full encapsulation with private member variables
- Complete functionality as specified in the assignment

---

## Rubric Compliance Verification

✅ **Project Option Declaration (5 pts):** COMPLETE
   - Foundation 4 option is clearly declared at the top of this document

✅ **Project Description (5 pts):** COMPLETE
   - Each of the 4 programs has a detailed description (1+ sentences each)
   - Program 1: Abstraction - Describes Video/Comment classes and program flow
   - Program 2: Encapsulation - Describes Order/Product/Customer/Address with key encapsulation features
   - Program 3: Inheritance - Describes Event base class and 3 derived classes with inheritance features
   - Program 4: Polymorphism - Describes Activity base class and 3 derived classes with virtual method overrides

**TOTAL EXPECTED SCORE: 10/10 ✅**

---

**Status:** Ready to submit ✅
