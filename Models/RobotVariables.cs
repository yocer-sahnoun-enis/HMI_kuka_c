using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Net;

public enum RobotVariable
{
    NumArticle,
    Quantity,

    I_AddSysEmerisage,
    I_CptGaletS1,
    I_CptGaletS2,
    I_CapAvVerindisque,
    I_CapArVerindisque,
    I_CapAvBlocage,
    I_CapArBlocage,
    O_V_Moteurdisc,
    O_V_sensrotationEmir,
    O_V_ActvVariateurEmir,
    I_AddSysDechargement,
    O_V_MoteurConvoyeur,
    I_AddSysDecoupagescie,
    O_V_MoteurScie,
    I_CptRubanScie,
    I_CptTendeurRuban,

    I_Cptavantplateau1,
    I_CptArrierePlateau1,
    I_CptAvantPlateau2,
    I_CptArrierePlateau2,
    I_CptAvantPlateau3,
    I_CptArrierePlateau3,
    I_CptAvantPlateau4,
    I_CptArrierePlateau4,
    I_CptAvantSep,
    I_CptArrieresep,

    O_V_VoyDefaut,
    O_V_ActvRelaissecurite,
    O_V_MiseSousPression,


    EtatRobot,           // Variable pour l'état 
    ModeAUTO,           // Variable pour le modeAuto
    ModeEXT,           // Variable pour le modeEXT
    ModeT1,           // Variable pour le modeT1
    ModeT2,           // Variable pour le modeT2    

    Stop_robot,   // Variable BOOL unique pour le contrôle Start/Stop
    TableauDefauts,    //Tableau des défauts

    NombrePiecesTraitees,
    TempsCycle,
    ValeurCadence,

    MoveEnable,
    SafetyGate,
    ProgState,       // $PRO_STATE
    DrivesReady,         // $DRIVES_ON
    OnPath,              // $ON_PATH
    ProgramActive,       // $PRO_ACT
    CollisionDetected,   // $COLLISION
    EstStopee,
}


public class VariableUpdateMessage
{
    public RobotVariable Variable { get; }
    public VariableValue Value { get; }

    public VariableUpdateMessage(RobotVariable variable, VariableValue value)
    {
        Variable = variable;
        Value = value;
    }
}

public class VariableValue
{
    public string Value { get; }

    public VariableValue(string value)
    {
        Value = value;
    }
}

public class DefautDetectionMessage
{
    public int SystemId { get; }
    public int Colonne { get; }
    public string CodeDefaut { get; }
    public string Description { get; }
    public string Source { get; }

    public DefautDetectionMessage(int systemId, int colonne, string codeDefaut, string description, string source)
    {
        SystemId = systemId;
        Colonne = colonne;
        CodeDefaut = codeDefaut;
        Description = description;
        Source = source;
    }
}
public enum TaskState
{
    Completed,
    Failed,
    Running,
    Canceled
}

public interface IRobotPrimitives
{
    bool IsConnected { get; }
    // Primitive de lecture synchronisée (utilisée par Polling)
    Task<Dictionary<RobotVariable, string>> ReadVariablesAsync(IEnumerable<RobotVariable> variables);
    // Primitive d'écriture synchronisée
    Task<bool> WriteVariableAsync(RobotVariable variable, string value);
    // Primitive d'exécution de tâche synchronisée (utilisée par RunProgramTaskAsync)
    Task<TaskState> ExecuteC3TaskAsync(string taskName, CancellationToken cancellationToken);
}