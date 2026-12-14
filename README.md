# Axiom — Revit API Abstraction Framework

Axiom is a lightweight, extensible C# abstraction framework designed to simplify Autodesk Revit API development through a consistent, interface-driven architecture.

The framework encapsulates native Revit API objects and operations, reducing direct API dependencies and promoting maintainable, reusable, and scalable BIM automation solutions.

## Objectives

- Simplify native Revit API interactions.
- Reduce tight coupling between business logic and platform-specific APIs.
- Establish a consistent interface-driven architecture.
- Centralize document, view, element, and connectivity operations.
- Promote reusable components across multiple BIM automation tools.
- Establish a foundation for future CAD and BIM platform integrations.

## Architecture

Axiom follows a layered abstraction architecture.

```text
         Client Application / Add-in
                     |
             Business Logic
                     |
         Axiom Abstraction Layer
                     |
    +-------------------------------+
    | IAxiomApplication             |
    | IAxiomDocument                |
    | IAxiomPlanView                |
    | IAxiomElement                 |
    +-------------------------------+
                     |
         Concrete Implementations
                     |
    +-------------------------------+
    | AxiomApplication              |
    | AxiomDocument                 |
    | AxiomPlanView                 |
    | AxiomElement                  |
    +-------------------------------+
                     |
              Native Revit API
```

## Core Components

| Component | Responsibility |
|---|---|
| IAxiomApplication | Application information and document management |
| IAxiomDocument | Document properties, lifecycle, and element retrieval |
| IAxiomPlanView | View-specific element retrieval and MEP connectivity |
| IAxiomElement | Element properties and category abstraction |
| AxiomEnum | Platform-independent enumeration definitions |

## Current Features

### Application Management

- Application version name and number.
- Active document retrieval.
- Document opening and activation.
- Native application encapsulation.

### Document Management

- Document name and file path retrieval.
- Parent application access.
- Document closing operations.
- Element retrieval by identifier.
- Active plan view access.
- Plan view retrieval by name.

### Plan View Management

- Plan view identification and properties.
- Parent document access.
- View-specific element collection.
- Element retrieval by identifier.
- Category-based element filtering.
- MEP connector-based element retrieval.

### Element Management

- Element identification.
- Element name retrieval.
- Native element encapsulation.
- Revit-to-Axiom category mapping.
- Handling of unsupported or unavailable categories.

### MEP Connectivity

Connector-based retrieval is currently implemented for:

- Pipes
- Ducts
- Cable trays

Conduit connectivity and complete connected-network traversal are planned for further development.

## Design Patterns and Principles

| Pattern / Principle | Application |
|---|---|
| Adapter Pattern | Translates native Revit objects into Axiom-compatible abstractions. |
| Facade Pattern | Provides simplified access to underlying Revit API operations. |
| Repository-like Abstraction | Encapsulates element collection, filtering, and retrieval logic. |
| Dependency Inversion | Allows consuming applications to depend on interfaces rather than concrete implementations. |
| Encapsulation | Restricts direct access to native Revit API objects. |
| Constructor Injection | Supplies required dependencies through constructors. |

## Getting Started

Initialize the Axiom application using the native Revit UIApplication instance.

```csharp
IAxiomApplication application =
    new AxiomApplication(uiApplication);
```

Retrieve the active document.

```csharp
IAxiomDocument document =
    application.GetActiveDocument();
```

Retrieve the active plan view.

```csharp
IAxiomPlanView planView =
    document.ActiveView;
```

Retrieve all element instances within the plan view.

```csharp
List<IAxiomElement> elements =
    planView.GetAllElementsInView();
```

Access individual element properties.

```csharp
foreach (IAxiomElement element in elements)
{
    int id = element.Id;
    string name = element.Name;
    var category = element.GetElementCategory();
}
```

Retrieve a specific element from the document.

```csharp
IAxiomElement element =
    document.GetElementFromDocument(elementId);
```

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Core framework development |
| .NET | Application runtime |
| Autodesk Revit API | Native BIM operations |
| LINQ | Element querying and filtering |
| Object-Oriented Programming | Abstraction and encapsulation |

## Development Roadmap

### Phase 1 — Core Abstraction

- [x] Application abstraction
- [x] Document abstraction
- [x] Plan view abstraction
- [x] Element abstraction
- [x] Category mapping
- [x] View-based element collection
- [x] Basic MEP connector retrieval
- [ ] Complete MEP connectivity support
- [ ] Connected element deduplication
- [ ] Consistent exception handling

### Phase 2 — Extended Revit Abstraction

- [ ] Generic view abstraction
- [ ] Geometry abstraction
- [ ] Parameter management
- [ ] Transaction management
- [ ] Selection management
- [ ] Unit conversion utilities
- [ ] Dedicated element repository
- [ ] Connected MEP network traversal using BFS

### Phase 3 — Advanced Integration

- [ ] Multi-version Revit API compatibility
- [ ] Automated unit testing
- [ ] Structured logging
- [ ] Reusable BIM automation services
- [ ] AI-assisted BIM automation integration
- [ ] Exploration of cross-platform CAD/BIM adapters

## Project Status

**Under Active Development**

Axiom is currently in its foundational development stage. The architecture, interfaces, and implementations may evolve as additional capabilities are introduced.

## Current Limitations

- Active view abstraction currently focuses on plan views.
- Element identifiers currently use 32-bit integers.
- MEP connectivity retrieval is category-based rather than full network traversal.
- Category mappings currently cover a limited set of supported categories.
- The concrete implementation currently depends on the Autodesk Revit API.

## Vision

Axiom aims to establish a unified abstraction layer for engineering software development, enabling developers to focus on engineering logic and automation workflows rather than platform-specific API complexities.

## Author

**Chayan Paul**

Engineering Software Developer | BIM Automation | Revit API | C#/.NET | AI & Data Science

## License

Copyright © 2026 Chayan Paul.
All rights reserved.

Axiom is currently under private development.
Unauthorized use, modification, or distribution
of the source code is not permitted.

---

**Axiom — Simplifying Engineering Software Development Through Abstraction.**
