// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Integration.SignalR.Test;

public class AutofacDependencyResolverTests
{
    [Fact]
    public void NullLifetimeScopeThrowsException()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => new AutofacDependencyResolver(null!));
        Assert.Equal("lifetimeScope", exception.ParamName);
    }
}
