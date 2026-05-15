using BibliotecaVirtual.Application.Interfaces;

namespace BibliotecaVirtual.API.Services;

public class FileCleanupBackgroundService
    : BackgroundService
{
    private readonly IServiceScopeFactory
        _scopeFactory;

    public FileCleanupBackgroundService(
        IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        while (!stoppingToken
               .IsCancellationRequested)
        {
            using var scope =
                _scopeFactory.CreateScope();

            var fileService =
                scope.ServiceProvider
                    .GetRequiredService<IFileService>();

            await fileService
                .CleanupDeletedFilesAsync();

            await Task.Delay(
                TimeSpan.FromSeconds(30),
                stoppingToken);
        }
    }
}