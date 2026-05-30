using System.ComponentModel.DataAnnotations;
using EventEase.Models;

namespace EventEase.Services;

public sealed class UserSessionService
{
    private const string StorageKey = "eventease.session.v1";

    private readonly LocalStorageService _storage;

    private bool _initialized;
    private SessionState _state = new();

    public event Action? Changed;

    public UserSessionService(LocalStorageService storage)
    {
        _storage = storage;
    }

    public Guid SessionId => _state.SessionId;

    public string SessionIdShort
        => _state.SessionId == Guid.Empty ? "" : _state.SessionId.ToString("N")[..8];

    public int RegisteredCount => _state.Registrations.Count;

    public int AttendedCount => _state.AttendedEventIds.Count;

    public async Task EnsureInitializedAsync()
    {
        if (_initialized)
        {
            return;
        }

        var loaded = await _storage.GetItemAsync<SessionState>(StorageKey);
        if (loaded is null || loaded.SessionId == Guid.Empty)
        {
            _state = new SessionState
            {
                SessionId = Guid.NewGuid(),
            };

            await PersistAsync();
        }
        else
        {
            loaded.Registrations ??= new Dictionary<int, RegistrationInfo>();
            loaded.AttendedEventIds ??= new HashSet<int>();
            _state = loaded;
        }

        _initialized = true;
    }

    public RegistrationInfo? GetRegistration(int eventId)
        => _state.Registrations.TryGetValue(eventId, out var reg) ? reg : null;

    public bool IsRegistered(int eventId)
        => _state.Registrations.ContainsKey(eventId);

    public bool IsAttended(int eventId)
        => _state.AttendedEventIds.Contains(eventId);

    public async Task RegisterAsync(int eventId, RegistrationInfo registration)
    {
        await EnsureInitializedAsync();

        var sanitized = new RegistrationInfo
        {
            FullName = registration.FullName?.Trim() ?? string.Empty,
            Email = registration.Email?.Trim() ?? string.Empty,
        };

        var results = new List<ValidationResult>();
        if (!Validator.TryValidateObject(sanitized, new ValidationContext(sanitized), results, validateAllProperties: true))
        {
            var message = results.FirstOrDefault()?.ErrorMessage ?? "Invalid registration.";
            throw new ValidationException(message);
        }

        _state.Registrations[eventId] = sanitized;
        await PersistAsync();
        Changed?.Invoke();
    }

    public async Task ToggleAttendanceAsync(int eventId)
    {
        await EnsureInitializedAsync();

        if (_state.AttendedEventIds.Contains(eventId))
        {
            _state.AttendedEventIds.Remove(eventId);
        }
        else
        {
            _state.AttendedEventIds.Add(eventId);
        }

        await PersistAsync();
        Changed?.Invoke();
    }

    private Task PersistAsync() => _storage.SetItemAsync(StorageKey, _state);

    public sealed class SessionState
    {
        public Guid SessionId { get; set; }

        public Dictionary<int, RegistrationInfo> Registrations { get; set; } = new();

        public HashSet<int> AttendedEventIds { get; set; } = new();
    }
}
