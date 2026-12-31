using MauiApp_StudyProject_.Services;
using MauiApp_StudyProject_.Views;
using Microsoft.Extensions.Logging;

namespace MauiApp_StudyProject_;

public partial class AppShell : Shell
{
    public const string BeersRoute = "//beers/home";

    private readonly BeerDataSourceState _dataSource;
    private readonly ILogger<AppShell> _logger;

    private bool _isCheckingAccess;

    public AppShell(
        BeerDataSourceState dataSource,
        ILogger<AppShell> logger)
    {
        _dataSource = dataSource;
        _logger = logger;

        InitializeComponent();

        Routing.RegisterRoute(
            nameof(BeerDetailPage),
            typeof(BeerDetailPage));

        Routing.RegisterRoute(
            nameof(LoginPage),
            typeof(LoginPage));
    }

    protected override async void OnNavigating(
        ShellNavigatingEventArgs args)
    {
        base.OnNavigating(args);

        // Only intercept cancellable navigation requests.
        if (!args.CanCancel || args.Cancelled)
            return;

        // Check the source only when entering the beer section
        if (!IsBeerSection(args.Target) ||
            IsBeerSection(args.Current))
        {
            return;
        }

        // Prevent duplicate access checks.
        if (_isCheckingAccess)
        {
            args.Cancel();
            return;
        }

        _isCheckingAccess = true;

        try
        {
            // Suspend navigation while checking the saved session.
            var deferral = args.GetDeferral();

            try
            {
                // Select Local, Remote, or require login
                var source = await _dataSource.SelectAsync();

                // Allow the original navigation request.
                if (source is not null)
                    return;

                // Cancel navigation to the protected section.
                args.Cancel();
            }
            catch
            {
                // Deny access if the session check fails.
                args.Cancel();
                throw;
            }
            finally
            {
                deferral.Complete();
            }

            // The API is online, but the user is not authenticated
            await GoToAsync(nameof(LoginPage));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,"Failed to navigate to the protected section.");

            await DisplayAlertAsync(
                "Navigation error",
                "Unable to open the requested page.",
                "OK");
        }
        finally
        {
            _isCheckingAccess = false;
        }
    }

    private static bool IsBeerSection(ShellNavigationState? state)
    {
        var path = state?.Location?.OriginalString
            .Split('?', '#')[0];

        return path == "//beers" || path?.StartsWith("//beers/", StringComparison.Ordinal) == true;
    }
}