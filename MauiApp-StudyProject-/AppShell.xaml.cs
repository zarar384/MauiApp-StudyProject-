using MauiApp_StudyProject_.Services;
using MauiApp_StudyProject_.Views;
using Microsoft.Extensions.Logging;

namespace MauiApp_StudyProject_;

public partial class AppShell : Shell
{
    public const string BeersRoute = "//beers";

    private readonly AuthSessionStore _sessions;
    private readonly ILogger<AppShell> _logger;

    private bool _isCheckingAccess;

    public AppShell(
        AuthSessionStore sessions,
        ILogger<AppShell> logger)
    {
        _sessions = sessions;
        _logger = logger;

        InitializeComponent();

        // Register pages outside the Shell visual hierarchy.
        Routing.RegisterRoute(
            nameof(BeerDetailPage),
            typeof(BeerDetailPage));

        Routing.RegisterRoute(
            nameof(LoginPage),
            typeof(LoginPage));
    }

    // override life cycle method to intercept navigation requests to the protected section of the app
    protected override async void OnNavigating(
        ShellNavigatingEventArgs args)
    {
        base.OnNavigating(args);

        // Only intercept cancellable navigation requests.
        if (!args.CanCancel || args.Cancelled)
            return;

        // Only check access when entering the protected section.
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
                var session = await _sessions.GetValidSessionAsync();

                // Allow the original navigation request.
                if (session is not null)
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
                // Always release the pending navigation request.
                deferral.Complete();
            }

            // Start a new navigation request after releasing the deferral.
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

        return path == BeersRoute ||
               path?.StartsWith(BeersRoute + "/", StringComparison.Ordinal) == true;
    }
}