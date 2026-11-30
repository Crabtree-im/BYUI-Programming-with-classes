# Develop04: Mindfulness Activities - Design Submission

## Class Diagram

![Mindfulness Program UML Class Diagram](./mindfulness-class-diagram.png)

## Design Overview

The Mindfulness program uses inheritance to manage three different mindfulness activities (Breathing, Reflecting, and Listing) that share common behavior through an abstract `Activity` base class.

### Class Hierarchy

**Abstract Base Class: Activity**
- Stores common attributes: activity name, description, and duration
- Provides shared methods for user interaction (displaying messages, showing spinner/countdown)
- Defines abstract `Run()` method that each activity must implement

**Derived Classes: BreathingActivity, ReflectingActivity, ListingActivity**
- Each inherits from Activity
- Each implements its own version of `Run()` with activity-specific logic
- ReflectingActivity and ListingActivity have private lists of prompts
- Each has private helper methods for activity-specific operations

**Program Class**
- Contains the `Main()` method and menu system
- Creates activity objects based on user selection
- Calls the appropriate activity's `Run()` method

---

## How the Design Elements Interact

### Program Flow and Interaction

1. **Program Start**
   - `Main()` starts and displays the menu
   - Program loops until user chooses to quit

2. **Menu Selection (Program.DisplayMenu())**
   - User chooses 1-4 (Breathing, Reflecting, Listing, or Quit)
   - Program calls `RunActivity(choice)`

3. **Activity Creation and Execution (Program.RunActivity())**
   - Based on choice, creates appropriate Activity object:
     - `new BreathingActivity()` → runs breathing activity
     - `new ReflectingActivity()` → runs reflecting activity
     - `new ListingActivity()` → runs listing activity
   - Calls `activity.Run()` - polymorphically calls the derived class implementation

4. **Activity Execution (Activity.Run() - implemented in each derived class)**

   **For BreathingActivity.Run():**
   - Calls `DisplayStartingMessage()` (from base class)
   - Guides user through breathing in/out cycles
   - Calls `ShowSpinner()` for each pause
   - Calls `DisplayEndingMessage()` (from base class)

   **For ReflectingActivity.Run():**
   - Calls `DisplayStartingMessage()` (from base class)
   - Gets random prompt using `GetRandomPrompt()`
   - Displays prompt using `DisplayPrompt()`
   - Gets random question using `GetRandomQuestion()`
   - Shows countdown with `ShowCountDown()` while user reflects
   - Repeats questions until time is up
   - Calls `DisplayEndingMessage()` (from base class)

   **For ListingActivity.Run():**
   - Calls `DisplayStartingMessage()` (from base class)
   - Gets random prompt using `GetRandomPrompt()`
   - Displays prompt using `DisplayPrompt()`
   - Calls `ShowCountDown()` to give user time
   - Calls `GetListFromUser()` to collect user entries
   - Displays count of items listed
   - Calls `DisplayEndingMessage()` (from base class)

5. **Return to Menu**
   - After activity completes, control returns to Program
   - Menu displays again for next activity selection

### Key Interaction Design Patterns

**Inheritance for Code Reuse**
- Common UI elements (displaying messages, pausing) in base class
- Derived classes focus only on activity-specific logic
- Eliminates duplicate code for start/end messages and pause mechanics

**Template Method Pattern**
- `DisplayStartingMessage()` and `DisplayEndingMessage()` provide consistent user experience
- Shared `ShowSpinner()` and `ShowCountDown()` methods handle timing
- Each activity's unique flow is implemented in its own `Run()` method

**Encapsulation with Private Methods**
- Private helper methods (`GetRandomPrompt()`, `DisplayPrompt()`, etc.) handle internal logic
- Public interface (`Run()`) is simple and clean
- Each class manages its own data (like `_prompts` lists)

**Data Storage**
- Base class stores common properties: `_name`, `_description`, `_duration`
- Derived classes store activity-specific data: ReflectingActivity and ListingActivity maintain `_prompts` lists
- Constructors initialize all necessary data for each activity type

### Naming Conventions Used

- **Classes:** `PascalCase` (Activity, BreathingActivity, Program)
- **Private fields:** `_camelCase` (_name, _description, _duration, _prompts)
- **Public methods:** `PascalCase` (Run(), DisplayStartingMessage(), GetName())
- **Private methods:** `PascalCase` (GetRandomPrompt(), DisplayPrompt())
- **Parameters:** `camelCase` (duration, choice, args)

---

## Summary

This inheritance-based design allows the Mindfulness program to:
1. Share common behavior through the Activity base class
2. Support different activity types with minimal code duplication
3. Add new activities in the future by creating new derived classes
4. Maintain a simple, consistent user interface across all activities
5. Keep each activity's logic encapsulated and modular
