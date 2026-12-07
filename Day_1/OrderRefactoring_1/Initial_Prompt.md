Act as a senior .NET developer creating a legacy
codebase for a junior developer's refactoring exercise.

Generate a deliberately poorly written OrderController.cs
for an ASP.NET Core 10 Web API.

Requirements:

1. Approximately 300 lines of C# code.
2. One giant POST /api/orders action.
3. Mix business logic, EF Core database access,
   validation, and HTTP response handling inline.
4. Include four empty catch { } blocks that swallow
   exceptions.
5. Use synchronous EF Core methods inside an async action.
6. Return object instead of strongly typed responses.
7. Include at least two subtle bugs:
   - An off-by-one error.
   - A possible null reference exception.
8. Use poor naming and duplicated code in a few places.
9. Do not include unit tests.
10. Do not refactor or fix any mistakes.

Make the code compilable as far as possible.
Include realistic order creation, customer validation,
product checking, quantity calculation, and database
operations.

Save the generated output as OrderController.cs.
Preserve the original code exactly.