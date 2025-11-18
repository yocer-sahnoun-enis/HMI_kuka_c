using CommunityToolkit.Mvvm.Messaging;
using HMI_kuka.Models;
using HMI_kuka.Services;
using HMI_kuka.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HMI_kuka.Services
{
    public class DefautDetectionService
    {
        private readonly AlarmeDataService _alarmeDataService;
        private readonly DefautDataService _defautDataService;
        private bool[,] _previousDefautState = new bool[6,30]; 
        private bool _isInitialized = false;

        public DefautDetectionService(AlarmeDataService alarmeDataService, DefautDataService defautDataService)
        {
            _alarmeDataService = alarmeDataService;
            _defautDataService = defautDataService;
            InitializePreviousState();
        }

        private void InitializePreviousState()
        {
            _previousDefautState = new bool[6, 30];

            for (int systemId = 1; systemId <= 6; systemId++)
            {
                for (int colonne = 0; colonne < 30; colonne++)
                {
                    _previousDefautState[systemId - 1, colonne] = false;
                }
            }
            _isInitialized = true;
        }

        public void ProcessDefautTable(string rawData)
        {
            if (!_isInitialized)
            {
                Console.WriteLine("Service non initialisé !");
                return;
            }

            try
            {
                Console.WriteLine($"Données brutes reçues: {rawData}");

                bool[,] currentDefautState = ParseDefautData(rawData);

                bool changementDetecte = false;

                // Vérifier toutes les 30 colonnes
                for (int systemId = 1; systemId <= 6; systemId++)
                {
                    for (int colonne = 0; colonne < 30; colonne++)
                    { 
                        int arrayIndex = systemId - 1;

                        bool currentState = currentDefautState[arrayIndex, colonne];
                        bool previousState = _previousDefautState[arrayIndex, colonne];

                        // Log pour débogage
                        if (currentState != previousState)
                        {
                            Console.WriteLine($"Changement: System {systemId}, Colonne {colonne} : {previousState} -> {currentState}");
                        }

                        // Détection front montant (0 → 1)
                        if (currentState && !previousState)
                        {
                            Console.WriteLine($"DÉFAUT DÉTECTÉ - SystemId: {systemId}, Colonne: {colonne}");
                            OnDefautDetected(systemId, colonne);
                            changementDetecte = true;
                        }

                        _previousDefautState[arrayIndex, colonne] = currentState;
                    }
                }

                if (!changementDetecte)
                {
                    Console.WriteLine($"Aucun nouveau défaut détecté dans ces données");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur traitement défauts: {ex.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");
            }

        }


        private bool[,] ParseDefautData(string rawData)
        {
            var defautState = new bool[6, 30];

            if (string.IsNullOrEmpty(rawData) || rawData.Length < 3)
            {
                Console.WriteLine("[Parsing] Données de défauts vides ou trop courtes.");
                return defautState;
            }

            try
            {
                string cleanData = rawData.Trim();
                Console.WriteLine($"[Parsing] Données brutes reçues: {cleanData}");

                string[] allValues = cleanData.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                Console.WriteLine($"[Parsing] {allValues.Length} valeurs détectées");

                int valueIndex = 0;
                int maxValues = 6 * 30; // 6 systèmes × 30 colonnes = 180 valeurs attendues

                for (int systemId = 0; systemId < 6; systemId++)
                {
                    for (int colonne = 0; colonne < 30; colonne++)
                    {
                        if (valueIndex < allValues.Length && valueIndex < maxValues)
                        {
                            string value = allValues[valueIndex].Trim().ToUpper();
                            bool boolValue = false;

                            // Conversion des valeurs
                            if (value == "TRUE" || value == "VRAI" || value == "1")
                            {
                                boolValue = true;
                            }
                            else if (value == "FALSE" || value == "FAUX" || value == "0")
                            {
                                boolValue = false;
                            }
                            else
                            {
                                Console.WriteLine($"[Parsing] Valeur inattendue à l'index {valueIndex}: '{value}'");
                            }

                            defautState[systemId, colonne] = boolValue;

                            // Log pour débogage (uniquement les TRUE pour éviter trop de logs)
                            if (boolValue)
                            {
                                Console.WriteLine($"[Parsing] DÉFAUT ACTIF - Système {systemId + 1}, Colonne {colonne}");
                            }

                            valueIndex++;
                        }
                        else
                        {
                            // Moins de valeurs que prévu
                            defautState[systemId, colonne] = false;
                        }
                    }
                }

                // Log du nombre total de valeurs traitées
                Console.WriteLine($"[Parsing] Traitement terminé: {valueIndex} valeurs traitées sur {maxValues} attendues");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Parsing] Erreur critique lors de la conversion: {ex.Message}");
                Console.WriteLine($"[Parsing] StackTrace: {ex.StackTrace}");
            }

            return defautState;
        }
        private void OnDefautDetected(int systemId, int colonne)
        {
            try
            {
                int colonneDatabase = colonne + 1 ;
                var alerte = _defautDataService.GetAlerteByPosition(systemId, colonneDatabase);

                if (alerte != null)
                {
                    var alarme = new Alarme
                    {
                        Temps = DateTime.Now,
                        Message = alerte.CodeDefaut,
                        Description = alerte.Description,
                        Source = GetSourceFromSystemId(systemId)
                    };

                    _alarmeDataService.Add(alarme);

                    NotifyDefautDetection(systemId, colonneDatabase, alerte.CodeDefaut, alerte.Description, alarme.Source);
                }
                else
                {
                    NotifyDefautDetection(systemId, colonneDatabase,
                        $"Défaut système {systemId}",
                        $"Position: SystemId={systemId}, Colonne={colonneDatabase} - Défaut non configuré",
                        GetSourceFromSystemId(systemId));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la gestion du défaut: {ex.Message}");
            }
        }

        private void NotifyDefautDetection(int systemId, int colonne, string codeDefaut, string description, string source)
        {
            try
            {
                var message = new DefautDetectionMessage(systemId, colonne, codeDefaut, description, source);

                // Vérifications multiples avant d'envoyer la notification
                if (System.Windows.Application.Current != null)
                {
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        try
                        {
                            WeakReferenceMessenger.Default.Send(new NewAlarmeAddedMessage());
                            WeakReferenceMessenger.Default.Send(message);
                            Console.WriteLine($"Notification défaut envoyée: {codeDefaut}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Erreur envoi message défaut: {ex.Message}");
                        }
                    });
                }
                else
                {
                    Console.WriteLine($"Application.Current null - notification non envoyée");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur préparation notification défaut: {ex.Message}");
            }
        }

        private string GetSourceFromSystemId(int systemId)
        {
            return systemId switch
            {
                1 => "Émerisage",
                2 => "Déchargement",
                3 => "Découpe Scie",
                4 => "Scie à Ruban",
                5 => "Plateaux",
                6 => "Système Général",
                _ => $"Système {systemId}"
            };
        }
    }

}