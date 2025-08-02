using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.Identity.Commands;
using CoWork.Core.Domain.Tests.Extension;
using CoWork.Framework.MediatR.Contracts;

using Shouldly;

using Xunit.Abstractions;

namespace CoWork.Core.Domain.Tests;

public class CommandQueryTests
{
    private readonly ITestOutputHelper _testOutputHelper;
    private readonly Assembly _domainAssembly;
    private readonly Assembly _applicationAssembly;

    public CommandQueryTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
        _domainAssembly = typeof(LoginUserCommand).Assembly;
        _applicationAssembly = Assembly.Load("CoWork.Core.Application");
    }

    [Fact]
    public void All_Commands_And_Queries_Should_Be_Records()
    {
        // Find all types implementing ICommand or IQuery
        var types = _domainAssembly.GetTypes()
            .Where(t => typeof(ICommand).IsAssignableFrom(t) || typeof(IQuery).IsAssignableFrom(t))
            .ToList();

        _testOutputHelper.WriteLine($"Processing the {types.Count} types.");

        // Assert that they are all records
        foreach (var type in types)
        {
            try
            {
                type.IsValueType.ShouldBeFalse();
                type.IsClass.ShouldBeTrue();
                type.IsRecord().ShouldBeTrue($"Type {type.FullName} failed the record check."); // Using reflection to determine if it's a record
            }
            catch (Exception)
            {
                _testOutputHelper.WriteLine($"Type {type.FullName} failed the record check.");
                throw;
            }
        }
    }
    
    [Fact]
    public void All_Commands_And_Queries_Should_Have_Handlers()
    {
        // Find all types implementing ICommand or IQuery
        var types = _domainAssembly.GetTypes()
            .Where(t => typeof(ICommand).IsAssignableFrom(t) || typeof(IQuery).IsAssignableFrom(t))
            .ToList();

        // Find all handler types in the application assembly
        var handlerTypes = _applicationAssembly.GetTypes()
            .Where(t => t.BaseType is { IsGenericType: true } &&
                        (t.BaseType.GetGenericTypeDefinition() == typeof(CommandHandler<,>) ||
                         t.BaseType.GetGenericTypeDefinition() == typeof(QueryHandler<,>)))
            .ToList();
        
        _testOutputHelper.WriteLine($"Processing the {types.Count} Requests.");

        _testOutputHelper.WriteLine($"Processing the {handlerTypes.Count} Handlers.");
        
        // Assert that each command and query has a corresponding handler
        foreach (var type in types)
        {
            var hasHandler = handlerTypes.Exists(handlerType => handlerType?.BaseType?.GetGenericArguments().FirstOrDefault() == type);

            if (!hasHandler)
            {
                _testOutputHelper.WriteLine($"Type {type.FullName} does not have a corresponding handler.");
            }

            hasHandler.ShouldBeTrue();
        }
    }
}
