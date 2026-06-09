# Project Guidelines

## Project Goal

Build a C# LLM Agent that demonstrates:

* Tool Calling Loop
* Structured JSON Output
* Multiple Sequential Tool Calls
* Iteration Logging

The project is a learning assignment and should remain simple, readable and easy to explain.

---

## Development Principles

* Prefer simple solutions over complex architectures.
* Keep the code understandable for junior and mid-level developers.
* Avoid unnecessary abstractions.
* Avoid premature optimization.
* Favor readability over clever code.

---

## Architecture Rules

Do NOT introduce:

* Dependency Injection frameworks
* Databases
* ORMs
* CQRS
* MediatR
* Event sourcing
* Microservices
* Enterprise patterns that are not required

Only add components that directly support the assignment requirements.

---

## Coding Style

* Use file-scoped namespaces.
* Use async/await where appropriate.
* Use meaningful names.
* Remove unused code.
* Remove duplicated code.
* Keep methods focused and small.
* Prefer explicit code over excessive abstraction.

---

## Error Handling

* Add basic validation.
* Add clear error messages.
* Prevent application crashes when possible.
* Handle invalid model responses gracefully.

---

## Logging

Every agent iteration should log:

* Iteration number
* Model response
* Tool call detected
* Tool execution result
* Final answer

Use simple Console.WriteLine logging.

---

## Agent Requirements

The agent must:

1. Receive a user request.
2. Send messages to the LLM.
3. Detect tool calls.
4. Execute tools.
5. Send tool results back to the LLM.
6. Repeat until a final answer is returned.
7. Return a structured JSON response.

---

## Structured Output

Final responses should be valid JSON.

Prefer strongly typed C# models over dynamic objects.

---

## Tooling

Current tools are based on country information:

* get_capital
* get_language
* get_population

Reuse existing tools whenever possible.

---

## Refactoring Rules

Before major code changes:

1. Analyze the existing implementation.
2. Explain the planned changes briefly.
3. Implement the smallest change that solves the problem.

Avoid rewriting large parts of the project unless necessary.

---

## Definition of Done

The solution is complete when:

* The project builds successfully.
* Tool calling works.
* Multiple tool calls are supported.
* Final answers are valid JSON.
* Iterations are logged.
* The code is easy to explain during a homework review or interview.
