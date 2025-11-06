using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CommunicationTestTool.Service;

public class ApplicationHostService(IServiceProvider serviceProvider) : BackgroundService
{
    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        await base.StartAsync(cancellationToken);
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await base.StopAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var jobService = serviceProvider.GetRequiredService<JobService>();
        var logger = serviceProvider.GetRequiredService<ILogger<ApplicationHostService>>();
        long times = 0;
        while (true)
        {
            var jobs = jobService.GetJob();
            foreach (var job in jobs)
            {
                if (times % job.Key != 0) continue;
                foreach (var action in job.Value)
                {
                    try
                    {
                        action.Value.Invoke();
                    }
                    catch (Exception e)
                    {
                        logger.LogError(e, "Error in job {job}", job.Key);
                    }
                }
            }
            await Task.Delay(1, cancellationToken);
            times++;
        }
    }
}