# AI Reflection – Day 1
## Real AI-Assisted Development


Claude Code helped me refactor the coupon-discount logic in `OrderService` using the Strategy Pattern. It separated coupon rules into individual strategy classes, including Save10, Save5, and Welcome. This makes the code easier to extend because a new coupon rule can be added without putting all the discount conditions inside the service method.

One important thing I learned is that a successful refactoring is not just about making code look cleaner. I also had to check namespaces, project references, and file locations. For example, moving `SeedData.cs` into the Data folder required updating its namespace so that `Program.cs` could access it correctly. I also checked that the test project was excluded from the main application's compilation.

GitHub Copilot helped with the quantity-validation tests. I worked with cases for negative, zero, and positive quantities. Running the tests helped verify that invalid quantities were rejected and valid quantities were accepted.

I would not blindly trust generated test code. I would check that its test attributes, assertions, namespaces, and expected results match the actual project setup. A wrong test framework or incorrect expected result could make tests fail or give misleading confidence.

If I were debugging a production issue at 2 AM IST, I would first inspect the logs, reproduce the problem, and understand the affected code. I would then use Claude Code for structural investigation or Copilot for a focused code suggestion, while reviewing every change myself.

This session taught me that AI can speed up development, but responsibility for correctness remains with the developer.
