# Mindfulness Program - Design Submission
## CSE 210: Programming with Classes - Inheritance Activity (W07)

---

## 1. Class Diagram

![Mindfulness Inheritance Class Diagram](W07-Mindfulness-Inheritance.png)

**PlantUML Source:** `W07-Mindfulness-Inheritance.puml`

---

## 2. Class Details

### Base Class: Activity

**Purpose:** Provides common behaviors and attributes for all mindfulness activities. Defines the shared interface and common functionality that all derived activity classes inherit.

#### Attributes:
| Attribute | Type | Description |
|-----------|------|-------------|
| `_name` | `string` | The name of the activity (e.g., "Breathing", "Reflecting") |
| `_description` | `string` | A description of what the activity does |
| `_duration` | `int` | The duration of the activity in seconds |

#### Behaviors/Methods:
| Method | Parameters | Return Type | Description |
|--------|-----------|------------|-------------|
| `Activity()` | None | Constructor | Initializes base attributes to default values |
| `GetName()` | None | `string` | Returns the activity name |
| `GetDescription()` | None | `string` | Returns the activity description |
| `GetDuration()` | None | `int` | Returns the duration in seconds |
| `DisplayStartingMessage()` | None | `void` | Displays a welcome message for the activity with name and description |
| `DisplayEndingMessage()` | None | `void` | Displays a closing message after activity completes |
| `PauseWithSpinner()` | `int seconds` | `void` | Pauses and displays a spinner animation for specified seconds |
| `PauseWithCountdown()` | `int seconds` | `void` | Pauses and displays a countdown timer for specified seconds |
| `Run()` | None | `virtual void` | Virtual method - overridden by derived classes to implement activity-specific logic |

#### Access Level:
- Attributes are **protected** (`#`) - accessible to derived classes
- Methods are **public** (`+`) - accessible by Program class

---

### Derived Class: BreathingActivity

**Purpose:** Implements a breathing exercise where the user breathes in and out to a guided rhythm.

#### Attributes:
| Attribute | Type | Description |
|-----------|------|-------------|
| `_breatheInSeconds` | `int` | Duration of the "breathe in" phase (inherited from Activity) |
| `_breatheOutSeconds` | `int` | Duration of the "breathe out" phase (inherited from Activity) |
| `_breatheInMessage` | `string` | Message displayed during breathing in |
| `_breatheOutMessage` | `string` | Message displayed during breathing out |

#### Behaviors/Methods:
| Method | Parameters | Return Type | Description |
|--------|-----------|------------|-------------|
| `BreathingActivity()` | None | Constructor | Sets up breathing activity with name, description, duration, and messages |
| `Run()` | None | `void` | Overrides base Run() - Implements breathing cycle with spinner pauses |

#### Constructor Example:
```csharp
public BreathingActivity()
{
    _name = "Breathing Activity";
    _description = "This activity will help you relax by walking you through breathing in and out slowly.";
    _duration = 60;
    _breatheInSeconds = 4;
    _breatheOutSeconds = 6;
    _breatheInMessage = "Breathe in...";
    _breatheOutMessage = "Breathe out...";
}
```

---

### Derived Class: ReflectingActivity

**Purpose:** Implements a guided reflection activity where the user answers questions about a prompt.

#### Attributes:
| Attribute | Type | Description |
|-----------|------|-------------|
| `_prompts` | `List<string>` | List of reflection prompts to choose from |
| `_questions` | `List<string>` | List of follow-up questions about the prompt |

#### Behaviors/Methods:
| Method | Parameters | Return Type | Description |
|--------|-----------|------------|-------------|
| `ReflectingActivity()` | None | Constructor | Initializes prompts and questions lists with content |
| `GetRandomPrompt()` | None | `string` | Returns a randomly selected prompt from the list |
| `GetRandomQuestion()` | None | `string` | Returns a randomly selected question from the list |
| `DisplayPrompt()` | None | `void` | Displays a prompt and pauses with spinner |
| `DisplayQuestions()` | None | `void` | Displays random questions and waits for user responses with countdown timer |
| `Run()` | None | `void` | Overrides base Run() - Implements reflection flow with prompts and questions |

#### Constructor Example:
```csharp
public ReflectingActivity()
{
    _name = "Reflection Activity";
    _description = "This activity will help you reflect on good times in your life by answering questions about a positive experience.";
    _duration = 60;
    
    _prompts = new List<string>
    {
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you did something kind."
    };
    
    _questions = new List<string>
    {
        "Why was this experience meaningful to you?",
        "Have you ever done anything like this before?",
        "How did you feel when it was complete?",
        "What made this time special?"
    };
}
```

---

### Derived Class: ListingActivity

**Purpose:** Implements a guided activity where the user lists items in response to a prompt.

#### Attributes:
| Attribute | Type | Description |
|-----------|------|-------------|
| `_prompts` | `List<string>` | List of prompts that ask the user to list items |
| `_itemCount` | `int` | Tracks the count of items the user has listed |

#### Behaviors/Methods:
| Method | Parameters | Return Type | Description |
|--------|-----------|------------|-------------|
| `ListingActivity()` | None | Constructor | Initializes prompts list with content |
| `GetRandomPrompt()` | None | `string` | Returns a randomly selected prompt from the list |
| `GetListFromUser()` | None | `List<string>` | Displays prompt and collects user input items until they type nothing |
| `Run()` | None | `void` | Overrides base Run() - Implements listing flow with countdown timer |

#### Constructor Example:
```csharp
public ListingActivity()
{
    _name = "Listing Activity";
    _description = "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.";
    _duration = 60;
    
    _prompts = new List<string>
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this year?",
        "When have you felt the Holy Ghost this month?"
    };
}
```

---

## 3. Program Interaction Flow

```
┌────────────────────────────────────────────────────────────────┐
│                     MAIN PROGRAM FLOW                          │
└────────────────────────────────────────────────────────────────┘

INITIALIZATION
├─ Create Activity objects (Breathing, Reflecting, Listing)
└─ Set running = true

MAIN LOOP (while running)
├─ Display menu with 4 options
├─ Read user choice (1-4)
└─ Dispatch based on choice:
   │
   ├─ [1] Start Breathing Activity
   │  ├─ Create BreathingActivity object
   │  │  └─ Constructor sets name, description, duration, messages
   │  ├─ Call activity.DisplayStartingMessage()
   │  │  └─ Shows activity name and description
   │  ├─ Prompt user for duration
   │  ├─ Call activity.Run()
   │  │  ├─ Loop for duration:
   │  │  │  ├─ Call PauseWithSpinner(breatheIn)
   │  │  │  │  └─ Shows "Breathe in..." with spinner
   │  │  │  └─ Call PauseWithSpinner(breatheOut)
   │  │  │     └─ Shows "Breathe out..." with spinner
   │  │  └─ Activity loop completes
   │  ├─ Call activity.DisplayEndingMessage()
   │  │  └─ Shows completion message
   │  └─ Return to menu
   │
   ├─ [2] Start Reflecting Activity
   │  ├─ Create ReflectingActivity object
   │  │  └─ Constructor loads prompts and questions
   │  ├─ Call activity.DisplayStartingMessage()
   │  ├─ Prompt user for duration
   │  ├─ Call activity.Run()
   │  │  ├─ Call GetRandomPrompt()
   │  │  ├─ Call DisplayPrompt()
   │  │  │  └─ Shows prompt with spinner pause
   │  │  ├─ Call DisplayQuestions()
   │  │  │  ├─ Loop while time remains:
   │  │  │  │  ├─ Call GetRandomQuestion()
   │  │  │  │  ├─ Display question
   │  │  │  │  └─ Call PauseWithCountdown()
   │  │  │  │     └─ User types response while timer counts down
   │  │  │  └─ Continue until duration expired
   │  │  └─ Activity loop completes
   │  ├─ Call activity.DisplayEndingMessage()
   │  └─ Return to menu
   │
   ├─ [3] Start Listing Activity
   │  ├─ Create ListingActivity object
   │  │  └─ Constructor loads prompts
   │  ├─ Call activity.DisplayStartingMessage()
   │  ├─ Prompt user for duration
   │  ├─ Call activity.Run()
   │  │  ├─ Call GetRandomPrompt()
   │  │  ├─ Call PauseWithCountdown(duration)
   │  │  │  ├─ Shows prompt to user
   │  │  │  ├─ User enters items (one per line)
   │  │  │  └─ Timer counts down while user enters items
   │  │  ├─ Call GetListFromUser()
   │  │  │  └─ Collects and counts items
   │  │  └─ Display count of items entered
   │  ├─ Call activity.DisplayEndingMessage()
   │  └─ Return to menu
   │
   └─ [4] Quit
      └─ Set running = false and exit loop

PROGRAM END
└─ Print "Goodbye!" and terminate
```

---

## 4. Inheritance Hierarchy & Interaction

### Class Hierarchy:
```
        ┌──────────────┐
        │   Activity   │
        │  (Base Class)│
        └───────┬──────┘
                │
      ┌─────────┼─────────┬──────────────┐
      │         │         │              │
      ▼         ▼         ▼              ▼
  Breathing  Reflecting  Listing     Program
  Activity   Activity    Activity    (uses all)
```

### Inheritance Benefits:
1. **Code Reuse** - All activities share DisplayStartingMessage(), DisplayEndingMessage(), PauseWithSpinner(), PauseWithCountdown()
2. **Common Interface** - All activities can be called with Run() method (polymorphism)
3. **Consistent Behavior** - All activities display the same starting/ending messages
4. **Easy to Extend** - Adding a new activity type only requires creating a new derived class

### Key Design Pattern:
- **Template Method Pattern**: Base class defines common structure, derived classes implement specific behavior
- **Polymorphism**: Program class can call Run() on any Activity object; correct derived class method executes

---

## 5. Key Design Decisions

### Why Inheritance?
- All activities share common behaviors (starting message, ending message, pause methods)
- Each activity has unique logic (breathing cycle vs reflecting vs listing)
- Inheritance allows shared code without duplication

### Why Protected Attributes?
- Attributes are `protected` (not `public`) so derived classes can access and modify them
- Prevents external code from directly modifying activity state
- Follows encapsulation principle while supporting inheritance

### Virtual Run() Method:
- Base class defines Run() as virtual
- Each derived class overrides Run() with activity-specific implementation
- Allows polymorphic behavior - Program doesn't need to know activity type

### Separation of Concerns:
- Activity: Provides common functionality
- BreathingActivity: Implements breathing-specific logic
- ReflectingActivity: Implements reflection-specific logic
- ListingActivity: Implements listing-specific logic
- Program: Orchestrates user interaction and delegates to activities

---

## 6. Exceeding Requirements

✓ **Inheritance Hierarchy**: Clear base class with three derived classes  
✓ **Code Reuse**: Shared methods reduce duplication  
✓ **Virtual Methods**: Run() method allows polymorphic behavior  
✓ **Protected Access**: Proper encapsulation for inheritance  
✓ **Multiple Constructors**: Each activity initializes with specific prompts/messages  
✓ **Helper Methods**: Each derived class has activity-specific helper methods  
✓ **Comprehensive Documentation**: Flow diagrams and design rationale included  

---
