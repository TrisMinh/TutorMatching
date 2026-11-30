using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace TutorMatching.BuildingBlocks.Hosting;
public static class DependencyReadinessExtensions // hàm đăng kí
{
    // Đăng ký phép kiểm tra có tên và hàm probe (trả true/false), chưa chạy kiểm tra tại đây.
    // Health check có nhãn ready và timeout 3 giây.
    public static IServiceCollection AddDependencyReadiness(this IServiceCollection services,string name,Func<IServiceProvider,CancellationToken,Task<bool>> probe){
        services.AddHealthChecks().Add(new HealthCheckRegistration(name,sp=>new DependencyReadiness(sp.GetRequiredService<IServiceScopeFactory>(),probe),null,["ready"],TimeSpan.FromSeconds(3)));
        return services;
    }
}
// hàm kiểm tra
public sealed class DependencyReadiness(IServiceScopeFactory scopes,Func<IServiceProvider,CancellationToken,Task<bool>> probe):IHealthCheck
{
    // Khi được health-check framework gọi, tạo scope rồi chạy probe đã đăng ký.
    // True → Healthy; false hoặc ngoại lệ được bắt → Unhealthy; scope được giải phóng khi xong.
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context,CancellationToken cancellationToken=default){
        try{await using var scope=scopes.CreateAsyncScope();return await probe(scope.ServiceProvider,cancellationToken)?HealthCheckResult.Healthy():HealthCheckResult.Unhealthy("Required dependency is unavailable.");}
        catch(Exception exception) when(exception is not OutOfMemoryException){return HealthCheckResult.Unhealthy("Required dependency is unavailable.",exception);}
    }
}
