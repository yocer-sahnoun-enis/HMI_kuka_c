using HMI_kuka.Contracts.Activation;
using HMI_kuka.Contracts.Services;
using HMI_kuka.Contracts.Views;
using HMI_kuka.ViewModels;
using Microsoft.Extensions.Hosting;
using System.Net;
using System.Linq;

namespace HMI_kuka.Services;

public class ApplicationHostService : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly INavigationService _navigationService;
    private readonly IEnumerable<IActivationHandler> _activationHandlers;
    private IShellWindow _shellWindow;
    private bool _isInitialized;

    private readonly RobotCommunicationService _robotService;

    public ApplicationHostService(RobotCommunicationService robotService, IServiceProvider serviceProvider, IEnumerable<IActivationHandler> activationHandlers, INavigationService navigationService)
    {
        _serviceProvider = serviceProvider;
        _activationHandlers = activationHandlers;
        _navigationService = navigationService;
        _robotService = robotService;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await StartupAsync();
        await InitializeAsync();
        await HandleActivationAsync();

        _isInitialized = true;
        const string KUKA_IP = "172.31.1.147";
        const int KUKA_PORT = 7000;

        Console.WriteLine($"Tentative de connexion au robot KUKA sur {KUKA_IP}:{KUKA_PORT}...");

        try
        {
            bool connected = await _robotService.ConnectAsync(KUKA_IP, KUKA_PORT);

            if (connected)
            {
                Console.WriteLine($"Connexion au robot KUKA réussie.");
                await Task.Delay(200);
            }
            else
            {
                Console.WriteLine($"La connexion au robot KUKA a échoué.");
                Console.WriteLine($"Vérifiez que le robot est allumé et accessible sur {KUKA_IP}:{KUKA_PORT}");
            }

            await _robotService.EnsureFaultPollingStarted();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de la connexion : {ex.Message}");

            try { await _robotService.EnsureFaultPollingStarted(); }
            catch {  }
        }

        await Task.CompletedTask;
    }
    public async Task StopAsync(CancellationToken cancellationToken)
    {
        // Le service gère l'arrêt du polling interne
        _robotService.Disconnect();
        await Task.CompletedTask;
    }

    private async Task InitializeAsync()
    {
        if (!_isInitialized)
        {
            await Task.CompletedTask;
        }
    }

    private async Task StartupAsync()
    {
        if (!_isInitialized)
        {
            await Task.CompletedTask;
        }
    }

    private async Task HandleActivationAsync()
    {
        var activationHandler = _activationHandlers.FirstOrDefault(h => h.CanHandle());

        if (activationHandler != null)
        {
            await activationHandler.HandleAsync();
        }

        await Task.CompletedTask;

        if (App.Current.Windows.OfType<IShellWindow>().Count() == 0)
        {
            // Default activation that navigates to the apps default page
            _shellWindow = _serviceProvider.GetService(typeof(IShellWindow)) as IShellWindow;
            _navigationService.Initialize(_shellWindow.GetNavigationFrame());
            _shellWindow.ShowWindow();
            _navigationService.NavigateTo(typeof(accueilViewModel).FullName);
        }
    }
}

