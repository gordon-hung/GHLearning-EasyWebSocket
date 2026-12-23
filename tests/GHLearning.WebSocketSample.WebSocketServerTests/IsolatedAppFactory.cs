using GHLearning.WebSocketSample.WebSocketServer.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace GHLearning.WebSocketSample.WebSocketServerTests;

/// <summary>
/// Hosts the real startup pipeline in memory. Addresses point at unresolvable hosts and everything that would leave
/// the process is replaced or removed.
/// </summary>
public sealed class IsolatedAppFactory : WebApplicationFactory<UsersController>
{
	protected override void ConfigureWebHost(IWebHostBuilder builder)
		=> builder
			.UseEnvironment("Development")
			.UseSetting("OtelExporterOtlpEndpoint", "http://otlp.invalid:4317/")
			.ConfigureTestServices(services =>
			{
				// Background services that would open connections: the OpenTelemetry exporters.
				foreach (var descriptor in services
					.Where(x => x.ServiceType == typeof(IHostedService) && (x.ImplementationType ?? x.ImplementationFactory?.Method.DeclaringType)?.Assembly.GetName().Name is { } name && (name.StartsWith("OpenTelemetry", StringComparison.Ordinal)))
					.ToArray())
				{
					services.Remove(descriptor);
				}
			});
}
