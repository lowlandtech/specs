# LowlandTech.Specs Summary

LowlandTech.Specs is a BDD (Behavior-Driven Development) testing framework for .NET that lets teams write executable specifications using Given/When/Then attributes and run them with xUnit. The library focuses on traceability (spec, user story, scenario, and UAT IDs) while producing valid Gherkin output that can be used as living documentation.

## Goals

- Provide a structured, attribute-driven way to capture scenarios in C#.
- Keep BDD specs executable through `dotnet test`, not separate tooling.
- Preserve traceability from specs and user stories down to individual assertions.
- Enable optional auto-application of preconditions and auto-validation of assertions.
- Output readable Gherkin for documentation, reporting, or UI visualization.

## What the Library Enables

- Scenario classes decorated with `[Scenario]` for spec metadata.
- Given/When/Then attributes that double as executable tests and documentation.
- A base class (`WhenTestingFor<T>`) that wires scenario setup, action, and execution.
- Auto-execution helpers to apply `[Given]` values and validate `[Then]` clauses.
- Gherkin-style `ToString()` output for specs, steps, and assertions.

## How It Fits Together

- `LowlandTech.Specs` (core library) defines the attributes, base class, and auto-execution engine.
- `LowlandTech.Specs.Tests` provides living examples and validates the framework.
- `LowlandTech.Specs.UI` offers a Blazor-based viewer that renders discovered scenarios with styling.

## Intended Use

This library is designed for teams that want to keep BDD specs close to production code while still communicating requirements clearly. It is especially suited to domains where traceability and UAT tagging matter, and where developers want a single source of truth for behavior, tests, and documentation.
