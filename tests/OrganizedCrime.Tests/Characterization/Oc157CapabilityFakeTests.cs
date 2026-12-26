using OrganizedCrime.Runtime;
using System.Linq.Expressions;
using System.Reflection;
using OrganizedCrime.Model;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.Tests.TestKit;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class Oc157CapabilityFakeTests
{
    [Theory]
    [InlineData(typeof(FakeGameTimeWorld), typeof(IGameTimeWorld))]
    [InlineData(typeof(FakeProductCatalogWorld), typeof(IProductCatalogWorld))]
    [InlineData(typeof(FakeDeadDropWorld), typeof(IDeadDropWorld))]
    [InlineData(typeof(FakeDeadDropCashSlotWorld), typeof(IDeadDropCashSlotWorld))]
    [InlineData(typeof(FakeHoldRoomWorld), typeof(IHoldRoomWorld))]
    [InlineData(typeof(FakeWalletWorld), typeof(IWalletWorld))]
    [InlineData(typeof(FakeLockdownWorld), typeof(ILockdownWorld))]
    [InlineData(typeof(FakeProductionActivityWorld), typeof(IProductionActivityWorld))]
    [InlineData(typeof(FakeFieldContactWorld), typeof(IFieldContactWorld))]
    public void Oc157_capability_fake_throws_until_configured_and_forwards_arguments_outputs_and_status(Type fakeType, Type capability)
    {
        var fake = Activator.CreateInstance(fakeType)!;
        Assert.Equal(new[] { capability }, fakeType.GetInterfaces());
        foreach (var method in fakeType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).Where(m => !m.IsSpecialName))
        {
            var parameters = method.GetParameters();
            var args = parameters.Select(p => Sample(p.ParameterType.IsByRef ? p.ParameterType.GetElementType()! : p.ParameterType)).ToArray();
            Assert.IsType<NotSupportedException>(Assert.Throws<TargetInvocationException>(() => method.Invoke(fake, args)).InnerException);
            var handler = fakeType.GetProperty(method.Name + "Handler")!;
            var invoke = handler.PropertyType.GetMethod("Invoke")!;
            var lambdaArgs = invoke.GetParameters().Select(p => Expression.Parameter(p.ParameterType, p.Name)).ToArray();
            object?[]? observed = null;
            var calls = 0;
            Action<object?[]> capture = values => { observed = values; calls++; };
            var body = new List<Expression>
            {
                Expression.Invoke(Expression.Constant(capture), Expression.NewArrayInit(typeof(object),
                    lambdaArgs.Where((_, i) => !parameters[i].IsOut).Select(p => Expression.Convert(p, typeof(object)))))
            };
            foreach (var (parameter, index) in parameters.Select((p, i) => (p, i)).Where(x => x.p.IsOut))
            {
                var outputType = parameter.ParameterType.GetElementType()!;
                body.Add(Expression.Assign(lambdaArgs[index], Expression.Constant(Sample(outputType), outputType)));
            }
            var status = Enum.Parse(method.ReturnType, "Unavailable");
            body.Add(Expression.Constant(status, method.ReturnType));
            handler.SetValue(fake, Expression.Lambda(handler.PropertyType, Expression.Block(body), lambdaArgs).Compile());
            Assert.Equal(status, method.Invoke(fake, args));
            Assert.Equal(args.Where((_, i) => !parameters[i].IsOut), observed!);
            foreach (var (parameter, index) in parameters.Select((p, i) => (p, i)).Where(x => x.p.IsOut))
                Assert.Equal(Sample(parameter.ParameterType.GetElementType()!), args[index]);
            Assert.Equal(status, method.Invoke(fake, args)); Assert.Equal(2, calls);
            var failure = Expression.Throw(Expression.New(typeof(InvalidOperationException)), method.ReturnType);
            handler.SetValue(fake, Expression.Lambda(handler.PropertyType, failure, lambdaArgs).Compile());
            Assert.IsType<InvalidOperationException>(Assert.Throws<TargetInvocationException>(() => method.Invoke(fake, args)).InnerException);
        }
    }

    [Fact]
    public void Oc157_wallet_keeps_the_interface_default_bound_overload()
    {
        var seen = 0f;
        IWalletWorld world = new FakeWalletWorld { TryDebitCashBalanceHandler = amount => { seen = amount; return Release1SmallCourtesyWorldMutationStatus.Succeeded; } };
        Assert.Equal(Release1SmallCourtesyWorldMutationStatus.Succeeded, world.TryDebitCashBalance(-12f, 100f));
        Assert.Equal(-12f, seen);
    }

    private static object? Sample(Type type)
    {
        if (type == typeof(string)) return "sample";
        if (type == typeof(int)) return 7;
        if (type == typeof(float)) return 7.5f;
        if (type == typeof(double)) return 12.5d;
        if (type == typeof(bool)) return true;
        if (type == typeof(Release1ProductionActivitySnapshot)) return Release1ProductionActivitySnapshot.Empty;
        if (type == typeof(Release1StoryHostContextSnapshot)) return new Release1StoryHostContextSnapshot(Guid.Empty, 3, "player", "folder");
        return type.IsValueType ? Activator.CreateInstance(type) : null;
    }
}
