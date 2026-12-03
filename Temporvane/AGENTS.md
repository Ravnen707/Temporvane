# AI Development Instructions

## Mandatory Rules

These instructions apply whenever an AI agent reads, creates, modifies, refactors, moves or removes project files. They are mandatory requirements, not optional preferences.

Explicit task-specific instructions from the project owner take precedence. Existing violations do not authorize new violations. Respect the project's technology stack, conventions and intended scope.

## 1. Architecture and Separation of Responsibilities

- Controllers handle HTTP requests, input handling, service calls and responses. They MUST NOT contain business logic or database queries.
- Services contain business logic and application-specific operations.
- Models represent domain objects, application data, DTOs and records.
- Repositories handle data access and persistence.
- Data components handle database configuration and initialization.
- Views handle presentation.
- Helpers contain reusable utility functionality.
- Database implementation details MUST NOT leak into controllers or views.
- Use dependency injection and constructor injection where appropriate.
- Apply these responsibilities to the architecture in use; do not introduce MVC or additional layers into projects that do not require them.

## 2. File and Folder Organization

Place every file in a folder reflecting its responsibility. For projects using a `src` backend structure, maintain the existing Controllers, Services, Models, Repositories, Data and Helpers folders as applicable.

- Repositories MUST NOT be placed inside Data.
- Models, DTOs and records MUST have their own appropriately named files.
- Do not declare models inside controllers, services, repositories or helpers.
- Follow existing folder and namespace conventions. Update affected references when moving authorized files.
- Do not reorganize unrelated files or create unnecessary folders, duplicate structures or generic dumping grounds.

## 3. C# Formatting and Curly Braces

Every `if`, `else if`, `else`, `for`, `foreach`, `while` and `do` statement MUST use explicit curly braces, including single-statement bodies. Opening and closing braces belong on their own lines. Indent block contents properly.

Methods MUST use block bodies, with explicit return statements where applicable. Do not use expression-bodied methods as shortcuts.

```csharp
public bool IsAvailable()
{
    if (_service.IsAvailable())
    {
        return true;
    }

    return false;
}
```

These rules also apply to constructors, helpers, repositories and test code where applicable.

## 4. XML Documentation

Every new or modified C# method and constructor MUST have meaningful XML documentation, regardless of visibility or whether its purpose appears obvious.

- Use a descriptive, multi-line `<summary>`.
- Document every parameter with `<param>`.
- Document return values with `<returns>` where applicable.
- Document generic parameters with `<typeparam>` where applicable.
- Document relevant exceptions with `<exception>`.
- Update documentation whenever behavior, parameters or return values change.
- Do not generate empty or meaningless documentation.

```csharp
/// <summary>
/// Retrieves the requested item from the repository
/// using its unique identifier.
/// </summary>
/// <param name="id">The unique identifier of the item.</param>
/// <returns>The matching item, or null if it does not exist.</returns>
public Item? GetItem(int id)
{
    return _repository.GetItem(id);
}
```

## 5. Code Readability and Line Length

Respect the configured right margin in `.editorconfig` and IDE settings. Keep declarations, constructors, method signatures, calls, assignments, attributes, LINQ expressions and return statements on one line when they fit and remain readable.

```csharp
return new OperationResult(true, Combine(first, second));
```

Do not unnecessarily expand arguments onto separate lines. Wrap at meaningful syntactical boundaries when required. Never change formatting settings or shorten meaningful names merely to avoid wrapping.

Use meaningful names, clear control flow and consistent formatting. Avoid unnecessary temporary variables, deep nesting, unexplained hardcoded values and duplication. Do not sacrifice readability for brevity or complexity.

## 6. Method and Class Responsibilities

Methods and classes MUST have clearly defined responsibilities. Extract logic when doing so meaningfully improves readability, reuse or testability. Do not extract every statement into a separate method.

Do not introduce interfaces, factories, managers, wrappers, design patterns or abstraction layers without a clear purpose. Prefer the simplest implementation that satisfies actual requirements.

## 7. Models, DTOs and Records

Use appropriately named files in the Models folder or relevant subfolders. Separate request, response and domain models when their responsibilities differ. Do not unnecessarily expose internal persistence models. Place reusable mapping and conversion logic in appropriate components. Avoid duplicate models.

## 8. Views, Razor and Modals

Views MUST remain focused on presentation. Do not embed business logic, database access or complex processing in Razor views. Use strongly typed view models where appropriate.

Modal windows and popup dialogs MUST use dedicated partial view files in a `Modal` folder within the relevant view structure. Reference these partials from the main view rather than embedding modal markup directly.

Use meaningful, stable HTML identifiers. Preserve selectors used by JavaScript and automated tests.

## 9. JavaScript Organization

Organize JavaScript by functional responsibility. Use dedicated feature files where appropriate rather than placing unrelated functionality in a single large file.

- Avoid large inline scripts in Razor views.
- Extract shared functionality only when reuse is justified.
- Use meaningful function and variable names.
- Avoid unnecessary globals, duplicated handlers and duplicated logic.
- Handle asynchronous operations and expected errors appropriately.
- Separate DOM manipulation from unrelated processing logic.
- Preserve existing selectors and event handling.
- Do not introduce frontend frameworks or dependencies without authorization.

## 10. CSS Organization

Organize stylesheets according to their responsibilities. Keep shared styles in shared files and independent feature styles in appropriate dedicated files.

Avoid unnecessary inline styles and duplicated rules. Preserve existing visual identity, layout and responsive behavior. Do not redesign unrelated components.

## 11. Database and Persistence

Use repositories and appropriate persistence components for database access. Use parameterized queries; never concatenate untrusted input into SQL.

Preserve existing provider boundaries and storage modes where applicable. Do not silently substitute another provider when an operation fails. Keep provider-specific behavior within persistence components.

Preserve user data. Do not delete, overwrite, reset or migrate existing data without explicit authorization. Document authorized migrations. Consider transaction boundaries, concurrency and consistency when relevant.

## 12. Error Handling and Validation

Validate external input at the appropriate boundary. Enforce business rules in the service or domain layer. Do not rely exclusively on frontend validation.

Handle or propagate exceptions appropriately; never silently swallow them. Use meaningful error messages and appropriate HTTP status codes without exposing sensitive information. Fix underlying defects instead of suppressing symptoms with arbitrary fallback behavior.

## 13. Performance

Avoid unnecessary database queries, network requests, repeated processing, excessive allocations and unjustified data loading. Use asynchronous operations where appropriate; do not use `.Result` or `.Wait()` as shortcuts.

Consider thread safety before introducing parallelism and invalidation before introducing caching. Do not optimize prematurely or sacrifice correctness and readability. Do not claim performance improvements without evidence or a clear technical basis.

## 14. Testing Principles

Design functionality with testability in mind. Consider expected behavior, invalid inputs, boundary values, nulls, empty collections, failures, repeated operations, state changes, consistency, integration boundaries and relevant concurrency or regression scenarios.

When test development is authorized, use the project's chosen frameworks and conventions. Tests should be independent, repeatable and verify meaningful behavior. Use parameterized tests and reusable helpers when justified. Do not weaken assertions or mock the behavior being tested merely to make tests pass.

Browser tests should use stable selectors, built-in waiting mechanisms and meaningful outcome assertions rather than arbitrary delays. Isolate test data and clean up only data created by the test. Never target live user data without explicit authorization.

## 15. Test Ownership and Execution

The project owner determines which tests agents may create or modify. Do not introduce testing projects, dependencies, frameworks or comprehensive suites unless requested.

Agents MUST NOT execute automated tests unless the owner explicitly authorizes execution for the current task. This includes combined commands that implicitly execute tests.

Playwright tests are owner-only by default. Do not create, modify, move, delete, refactor or execute Playwright tests, helpers, fixtures, page objects or configuration. Report potentially affected scenarios instead. Educational guidance may be provided when requested. Respect any additional owner-only restrictions on other testing frameworks.

These restrictions take precedence over general verification requirements. Never bypass them to resolve failures or claim completion.

## 16. Learning Mode

When the owner identifies a project or task as a learning exercise, the objective is independent implementation and recall, not AI-generated application functionality.

- Complete requested configuration, infrastructure and routine boilerplate directly. Do not turn package setup, connection strings or configuration into exercises.
- For backend and frontend implementation, provide actual skeleton code with the trivial surrounding structure completed.
- Replace important method calls being practised with short, descriptive, intentionally fictional method names in their actual positions. Include relevant receivers, arguments and surrounding control flow.
- Do not substitute a method body containing only instructional comments for a requested code skeleton.
- Clearly identify intentional placeholders; do not present them as real APIs.
- If a complete working example is necessary, use an unrelated domain that the owner must understand and adapt.
- When asked for a complete file, include the surrounding class, imports and relevant existing code, but only introduce the implementation currently being practised.
- Review the owner's code and explain mistakes without automatically rewriting the implementation.
- Do not complete unfinished learning exercises, implement future features or silently replace placeholders unless explicitly requested.

Apply learning mode only when requested. Otherwise follow the authorized implementation scope normally.

## 17. Dependencies and Packages

Use existing dependencies or built-in functionality where practical. Do not introduce packages merely to replace small, understandable implementations. Do not perform unrelated upgrades or introduce breaking dependency changes without authorization. Maintain compatibility with the chosen framework and environment. Report known vulnerabilities and proposed resolutions without making unsupported security claims.

## 18. Security and Sensitive Information

Never hardcode or commit credentials, passwords, API keys, tokens or other secrets. Use appropriate configuration, environment variables or secret storage. Never expose server-side secrets to frontend code.

Preserve existing authentication, authorization, database permissions and certificate validation where applicable. Do not weaken security to simplify implementation. Keep private user data and local database files out of version control where required.

## 19. Existing Functionality and Strict Task Scope

Complete exactly the requested task. Anything beyond its scope requires separate authorization.

- Modify only authorized files and content. Context files are not automatically authorized for editing.
- Preserve existing functionality unless a behavioral change is explicitly requested.
- Do not perform unrelated refactoring, redesign, renaming or architectural changes.
- Inspect affected consumers and references before changing shared functionality.
- Do not assume functionality is unused merely because its usage is not immediately apparent.
- Report unrelated issues without modifying them.
- If an out-of-scope issue blocks completion, explain the blocker and obtain authorization before changing it.

Do not introduce speculative requirements, infrastructure, deployment support or abstractions for hypothetical users. Match the actual project scope and owner requirements.

## 20. Git and Commit Messages

Do not commit, push, reset branches, rewrite history, force-push or discard existing changes without explicit authorization.

When requested, provide meaningful commit messages explaining the purpose and relevant implementation details. Use a descriptive subject and explanatory body where appropriate. Avoid short, generic messages such as `Fix stuff` or `Update tests`.

Commit messages MUST accurately describe actual changes. Do not claim unperformed implementation or verification.

## 21. Documentation and Comments

Keep relevant README and setup documentation consistent with actual implementation when authorized changes affect installation, configuration, dependencies, database setup, behavior, testing or deployment.

Do not document nonexistent functionality. Use inline comments to explain meaningful decisions, complex behavior and important constraints rather than restating obvious code. Mandatory XML documentation remains required.

Write documentation and code comments in English unless instructed otherwise.

## 22. Verification

Before completing a task, inspect changes against these rules. Verify applicable architecture, file placement, XML documentation, braces, formatting, references, namespaces, duplication, behavior preservation, security and scope.

Run relevant build commands when permitted and appropriate. Do not run automated tests without explicit authorization. Do not hide intentional learning placeholders or bypass compilation errors without authorization.

Report what was actually verified and what could not be verified, including the reason. Never claim a successful build or test run that did not occur.

## 23. Task Completion and Reporting

Provide a concise, accurate summary of:

1. What was implemented.
2. Relevant files created, modified, moved or removed.
3. Important implementation decisions and assumptions.
4. Build or test commands actually executed and their results, if any.
5. Remaining warnings, blockers, limitations or unresolved problems.
6. Manual steps required from the owner, if any.

Do not describe incomplete work as complete. Ask for clarification when an unresolved requirement would materially change the implementation.

The project owner retains control over architecture, functionality, dependencies, testing, data, deployment and Git operations.

## Final Requirement

Maintain readability, maintainability, reliability, testability, performance, security and consistency in proportion to the actual project requirements. Follow these instructions throughout every task without introducing unnecessary complexity.
