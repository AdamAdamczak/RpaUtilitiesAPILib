# RpaUtilities

## About

**RpaUtilities** is a personal C# learning project.

It originally started as a small utility library for RPA-related experiments, but during development I decided to shift the focus toward general .NET backend concepts instead of targeting a specific RPA platform.

This project is mainly about learning by building, not about creating a production-ready framework.

---

## What this project focuses on

This repository is used to practice and understand:

- clean project structure in C#
- Dependency Injection
- HTTP communication using HttpClient
- retry logic and basic resilience patterns
- logging with Serilog
- configuration via appsettings.json
- async programming, timeouts and cancellation tokens
- writing unit tests for async code

---

## Project structure

The solution contains three main parts:

- Core library – the actual implementation  
- Tests – unit tests (xUnit + FluentAssertions)  
- Console app – a small sandbox to manually test behavior and logs  

The console app is intentionally simple and is only used to observe how retry, logging and cancellation work in practice.

---

## Notes

- This is a learning project, not a production library
- Some design decisions favor clarity over minimalism
- The code evolved over time together with my understanding of the topics

---

## What I learned

Working on this project helped me better understand:

- how Dependency Injection is typically used in .NET projects
- how to design testable code
- how retry and cancellation should work together
- why logging and correlation IDs matter
- how configuration-driven behavior simplifies code changes

---

## Status

Learning project  
Actively evolved while experimenting
