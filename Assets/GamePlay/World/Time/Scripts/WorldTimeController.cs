using UnityEngine;

public class WorldTimeController : MonoBehaviour
{
    [Header("Time Settings")]
    // converts our day into real-world seconds
    [SerializeField] private float dayDurationMinutes = 20f;

    private const int DaysPerCadence = 5;
    private const int CadencesPerCelestial = 6;
    private const int CelestialsPerTurn = 4;
    private const int TurnsPerGame = 4;

    private const int DaysPerCelestial = DaysPerCadence * CadencesPerCelestial;
    private const int DaysPerTurn = DaysPerCelestial * CelestialsPerTurn;
    private const int DaysPerGame = DaysPerTurn * TurnsPerGame;

    [Header("Current Time")]
    // start at 6AM for now
    [SerializeField, Range(0f, 24f)] private float currentHour = 6f;
    [SerializeField] private int totalDaysElapsed = 0;

    [Header("Debug")]
    [Tooltip("For debugging only, do not change!")]
    [SerializeField] private Weekday currentWeekday;
    [SerializeField] private Cadence currentCadence;
    [SerializeField] private Celestial currentCelestial;
    [SerializeField] private Turn currentTurn;

    public int TotalDaysElapsed => totalDaysElapsed;
    public float CurrentHour => currentHour;

    // ---------- weekdays ----------- //
    public int DayOfCadence => (totalDaysElapsed % DaysPerCadence) + 1;
    // cast the integer to the corresponding enum value
    public Weekday CurrentWeekday => (Weekday)DayOfCadence;
    
    // ---------- cadences ---------- //
    public int CadenceOfCelestial =>
        (totalDaysElapsed / DaysPerCadence) % CadencesPerCelestial + 1;
    public Cadence CurrentCadence => (Cadence)CadenceOfCelestial;

    // ---------- celestials --------- //
    public int CelestialOfTurn =>
        (totalDaysElapsed / DaysPerCelestial) % CelestialsPerTurn + 1;
    public Celestial CurrentCelestial => (Celestial)CelestialOfTurn;

    // ------------ turns ------------- //
    public int TurnNumber => totalDaysElapsed / DaysPerTurn + 1;
    public Turn CurrentTurn => (Turn)TurnNumber;

    // give other scripts access to world clock
    public static WorldTimeController Instance { get; private set; }
    // to identify how much time has passes
    public event System.Action<float> OnTimeElapsed;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            // prevent duplicate clocks from running if another scene contains this script
            Destroy(gameObject);
            return;
        }

        Instance = this;
        // preserve the clock and it's current time across scene transitions
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        // Time.deltaTime = elapsed time since previous frame
        // 24f / (dayDurationMinutes * 60f) = how many in-game hours pass per real world second
        float elapsedHours = Time.deltaTime * (24f / (dayDurationMinutes * 60f));
        
        currentHour += elapsedHours;

        // restart current hour at 0 when we reach midnight
        if(currentHour >= 24f)
        {
            currentHour -= 24f;
            totalDaysElapsed++;
        }

        currentWeekday = CurrentWeekday;
        currentCadence = CurrentCadence;
        currentCelestial = CurrentCelestial;
        currentTurn = CurrentTurn;
        OnTimeElapsed?.Invoke(elapsedHours);
    }

    public void AdvanceToNextDay(float hourToWake = 6f)
    {
        totalDaysElapsed++;
        currentHour = hourToWake;
    }
}
