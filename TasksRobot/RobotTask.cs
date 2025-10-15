using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

public class RobotTasks : IDisposable
{
    private readonly IRobotPrimitives _primitives;
    private CancellationTokenSource _pollingCts;
    private Task _pollingLoopTask;
    private readonly int _pollingIntervalMs = 200;

    public RobotTasks(IRobotPrimitives primitives)
    {
        _primitives = primitives ?? throw new ArgumentNullException(nameof(primitives));
    }

    public async Task StartPollingTask(IEnumerable<RobotVariable> variablesToPoll, Action<RobotVariable, string> onVariableRead)
    {
        Console.WriteLine($"StartPollingTask appelé avec {variablesToPoll?.Count()} variables");

        if (_pollingLoopTask != null && !_pollingLoopTask.IsCompleted)
        {
            Console.WriteLine("Polling déjà en cours. Arrêt et redémarrage forcé.");
            await StopPollingAsync(); // On attend que la tâche précédente s'arrête
        }

        _pollingCts = new CancellationTokenSource();
        var polledVariables = variablesToPoll.ToList();


        _pollingLoopTask = Task.Run(async () =>
        {
            var token = _pollingCts.Token;
            

            while (!token.IsCancellationRequested)
            {

                try
                {
                    var results = await _primitives.ReadVariablesAsync(polledVariables).ConfigureAwait(false);

                    foreach (var result in results)
                    {
                        onVariableRead(result.Key, result.Value);
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur pendant le Polling : {ex.Message}. Tentative de redémarrage.");
                    // Attendre un peu en cas d'erreur grave
                    await Task.Delay(100, token).ConfigureAwait(false);
                }

                try
                {
                    await Task.Delay(_pollingIntervalMs, token).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }

            Console.WriteLine("Boucle de polling terminée");
        }, _pollingCts.Token);

        // NOUVEAU : On ne retourne la tâche qu'une fois lancée
        await Task.CompletedTask;
    }

    public async Task StopPollingAsync()
    {
        if (_pollingLoopTask != null)
        {
            Console.WriteLine("Arrêt du polling demandé");
            _pollingCts?.Cancel();
            try
            {
                // Attend que la tâche se termine (temps imparti pour éviter le blocage)
                await _pollingLoopTask.ConfigureAwait(false);
            }
            catch { /* Ignorer les exceptions d'annulation */ }
            finally
            {
                _pollingLoopTask = null;
            }
        }
    }

    public void StopPolling() 
    {
        StopPollingAsync().Wait();
    }


    public Task<TaskState> RunProgramTaskAsync(string taskName, CancellationToken cancellationToken)
    {
        return _primitives.ExecuteC3TaskAsync(taskName, cancellationToken);
    }
    public void Dispose()
    {
        Console.WriteLine("Dispose RobotTasks");
        StopPolling();
        _pollingCts?.Dispose();
    }
}