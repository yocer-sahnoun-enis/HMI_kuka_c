using System;
using System.Timers;
using CommunityToolkit.Mvvm.Messaging;
using static HMI_kuka.ViewModels.accueilViewModel;

public class SessionService
{
    private static SessionService _instance;
    public static SessionService Instance => _instance ??= new SessionService();

    public string RoleUtilisateur { get; set; }
    private SessionService() { }
}