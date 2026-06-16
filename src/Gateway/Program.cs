using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.Transforms;
using Yarp.ReverseProxy;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromMemory(new[]
    {
        new ProxyRoute { RouteId = "products", ClusterId = "productCluster", Match = new ProxyMatch { Path = "/products/{**catch-all}" } },
        new ProxyRoute { RouteId = "orders", ClusterId = "orderCluster", Match = new ProxyMatch { Path = "/orders/{**catch-all}" } },
        new ProxyRoute { RouteId = "users", ClusterId = "userCluster", Match = new ProxyMatch { Path = "/users/{**catch-all}" } }
    },
    new[]
    {
        new Cluster { Id = "productCluster", Destinations = { { "dest1", new Destination { Address = "http://productservice:5001" } } } },
        new Cluster { Id = "orderCluster", Destinations = { { "dest1", new Destination { Address = "http://orderservice:5002" } } } },
        new Cluster { Id = "userCluster", Destinations = { { "dest1", new Destination { Address = "http://userservice:5003" } } } }
    });

var app = builder.Build();
app.MapGet("/", () => Results.Redirect("/swagger"));
app.UseRouting();
app.UseEndpoints(endpoints => endpoints.MapReverseProxy());
app.Run();
