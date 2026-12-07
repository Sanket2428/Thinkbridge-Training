# AI Reflection – Day 1
## Real AI-Assisted Development

### 1. Claude Code Experience

I used Claude Code to refactor the coupon logic inside the OrderService using the Strategy Design Pattern. Previously, coupon processing was handled inside the service, making it difficult to maintain and extend. Claude helped separate the coupon logic into three individual strategy classes: Save10, Save5, and Welcome. This improved code organization and made adding new coupon rules easier without modifying the existing service.

However, I learned that AI-generated code requires careful review. I would check whether the correct coupon strategy is selected and whether discount calculations produce accurate results. I would also test different coupon scenarios to catch incorrect calculations or strategy selection.

### 2. GitHub Copilot Experience

I used GitHub Copilot to help generate unit tests for order quantity validation. I tested three scenarios: negative quantity, zero quantity, and positive quantity. All three tests passed successfully.

One issue I noticed in the initial test suggestions was the use of NUnit-style attributes and assertions, even though my project uses xUnit. I had to verify and adapt the tests using xUnit syntax, including Fact, ThrowsAsync, and Equal.

### 3. My Comparison and Learning

Claude Code was more useful for larger code refactoring, while GitHub Copilot helped with writing repetitive unit tests. If I had to debug a production issue at 2 AM IST, I would first use Claude Code to understand complex code and investigate the problem. I would then use Copilot to assist with targeted fixes and tests.

This experience taught me that AI can improve development speed, but understanding the code, reviewing every diff, and testing changes are always the developer's responsibility.