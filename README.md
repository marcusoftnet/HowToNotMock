# How To Not Mock

A .NET teaching repository demonstrating different approaches to testing without relying heavily on mocking frameworks. This project explores various testing strategies that can provide better confidence, maintainability, and test stability.

## 🎯 Learning Objectives

After exploring this repository, you'll understand:

- **Why excessive mocking can be problematic** in tests
- **Alternative testing strategies** that provide better confidence
- **Functional Core, Imperative Shell** pattern for testable code
- **Fakes vs Mocks** and when to use each
- **Contract testing** for verifying fake implementations
- **How to structure code** for better testability

## 📁 Project Structure

```text
HowToNotMock/
├── Domain/                           # Business logic and entities
│   ├── Entities.cs                   # Domain entities (Basket, Order, etc.)
│   ├── OrderService.cs               # Traditional service with dependencies
│   ├── OrderService_FunctionalCore.cs # Functional core implementation
│   ├── IRepository.cs                # Repository interface
│   ├── FileRepository.cs             # File-based repository implementation
│   ├── IUriComposer.cs               # URI composition interface
│   └── EvilUriComposer.cs            # "Evil" implementation that always fails
├── Tests/                            # Test implementations
│   ├── 1_OrderServiceTests.cs        # ❌ Failing test with real dependencies
│   ├── 2_OrderServiceTests_Mocks.cs  # 🔧 Mock-based testing approach
│   ├── 3_OrderServiceTests_Fakes.cs  # ✅ Fake-based testing approach
│   ├── 4_OrderServiceTests_FunctionalCore_ImperativeShell.cs # 🚀 Functional core approach
│   ├── OrderServiceFakes.cs          # Fake implementations
│   └── 3_RepositoryContractTests_ForFakes.cs # Contract tests for fakes
└── README.md                         # This file
```

## 🏗️ Domain Model

The project implements a simple e-commerce order creation system:

- **Basket**: Contains items a customer wants to purchase
- **CatalogItem**: Available products with prices
- **Order**: Created from a basket with calculated totals
- **OrderService**: Orchestrates the order creation process

## 🧪 Testing Approaches Demonstrated

### 1. ❌ The Problem: Real Dependencies (File 1)

```csharp
// This test fails because it uses real file system and "evil" dependencies
[Fact(Skip = "This test would fail since it is using IO and un-testable version of dependencies")]
public async Task CreateOrder_Fails_When_Using_Real_Implementations()
{
    var basketRepo = new FileRepository<Basket>(Path.Combine(basePath, "baskets.json"));
    var evilUriComposer = new EvilUriComposer(); // Always throws!
    // ... test fails
}
```

#### Problems

- Uses real file system (slow, requires cleanup)
- Uses `EvilUriComposer` that always throws exceptions
- Hard to control test data
- Brittle and unreliable

### 2. 🔧 Mock-Based Testing (File 2)

```csharp
[Fact]
public async Task CreateOrder_WithMocks_Should_Create_Order()
{
    // Arrange - Mock all dependencies
    var basketRepoMock = new Mock<IRepository<Basket>>();
    basketRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(basket);

    var uriComposerMock = new Mock<IUriComposer>();
    uriComposerMock.Setup(x => x.ComposePicUri(It.IsAny<string>()))
                   .Returns<string>(path => $"http://mocked.local/{path}");

    // Act & Assert
    orderRepoMock.Verify(x => x.AddAsync(It.IsAny<Order>()), Times.Once);
}
```

#### Pros

- Fast execution
- High isolation
- Easy to set up

#### Cons

- Tests implementation details, not behavior
- Brittle - breaks when refactoring internals
- Low confidence - mocks might not match real behavior
- Complex setup for simple scenarios

### 3. ✅ Fake-Based Testing (File 3)

```csharp
[Fact]
public async Task CreateOrder_WitFakes_Should_Create_Order()
{
    // Arrange - Use fake implementations
    var basketRepoFake = new InMemoryRepository<Basket>();
    var uriComposerFake = new FakeUriComposer("http://faked.local");

    // Setup real data in fakes
    var basket = new Basket { Id = 1, Items = [...] };
    await basketRepoFake.AddAsync(basket);

    // Act & Assert - Test real behavior
    Assert.Equal(20m, result.Total);
    Assert.Contains(result, orderRepoFake.Items);
}
```

#### Pros

- Tests real behavior end-to-end
- Catches integration issues
- More stable than mocks
- Higher confidence

#### Cons

- Slightly more setup required
- Need to maintain fake implementations

### 4. 🚀 Functional Core, Imperative Shell (File 4)

```csharp
[Fact]
public void CreateOrder_Should_Create_Order_From_Basket_And_Items()
{
    // Arrange - Pure data, no dependencies
    var basket = new Basket { Id = 1, Items = [...] };
    var catalogItems = new List<CatalogItem> { ... };
    var uriComposer = new FakeUriComposer("https://functional.core");

    // Act - Pure function, no async, no side effects
    var order = OrderCreator.CreateOrder(basket, catalogItems, address, uriComposer);

    // Assert - Test pure business logic
    Assert.Equal(20m, order.Total);
}
```

#### Pros

- Super fast (no async, no I/O)
- Immune to infrastructure changes
- Tests pure business logic
- Easy to understand and maintain
- No mocks needed for core logic

#### Cons

- Requires architectural discipline
- Need separate tests for shell components

## 🔍 Key Concepts Explained

### Mocks vs Fakes

| Aspect | Mocks | Fakes |
|--------|-------|-------|
| **Purpose** | Verify interactions | Provide working implementations |
| **Behavior** | Stubbed responses | Real behavior |
| **Confidence** | Tests wiring | Tests actual logic |
| **Maintenance** | Brittle to refactoring | Stable to refactoring |
| **Setup** | Complex for simple cases | Simple, reusable |

### Functional Core, Imperative Shell

This pattern separates:

- **Functional Core**: Pure business logic with no side effects
- **Imperative Shell**: Handles I/O, database access, external services

Benefits:

- Core logic is easily testable (no mocks needed)
- Shell components are simple and focused
- High test coverage with fast, reliable tests

### Contract Testing

The repository includes contract tests that verify fake implementations behave correctly:

```csharp
public abstract class RepositoryContractTests_ForFakes<T> where T : class, new()
{
    [Fact]
    public async Task AddAsync_Should_Persist_Entity() { ... }
    [Fact]
    public async Task GetByIdAsync_Should_Return_Entity_When_It_Exists() { ... }
}
```

This ensures fakes behave like real implementations, giving confidence in tests.

## 🚀 Running the Tests

```bash
# Run all tests
dotnet test

# Run specific test file
dotnet test --filter "OrderServiceTests_Fakes"

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"
```

## 📚 Further Reading

- [Growing Object-Oriented Software, Guided by Tests](http://www.growing-object-oriented-software.com/)
- [Working Effectively with Legacy Code](https://www.oreilly.com/library/view/working-effectively-with/0131177052/)
- [Functional Core, Imperative Shell](https://www.destroyallsoftware.com/screencasts/catalog/functional-core-imperative-shell)
- [The Testing Pyramid](https://martinfowler.com/articles/practical-test-pyramid.html)

## 🎓 Teaching Notes

This repository is designed for:

1. **Beginners**: Start with the failing test to understand the problem
2. **Intermediate**: Compare mock vs fake approaches
3. **Advanced**: Study the functional core pattern and contract testing

Each test file builds upon the previous, showing evolution from problematic to excellent testing practices.

## 🤝 Contributing

Feel free to:

- Add more test scenarios
- Improve fake implementations
- Add more domain complexity
- Create additional testing patterns

## 📄 License

This project is for educational purposes. Use it freely in your own learning and teaching.
