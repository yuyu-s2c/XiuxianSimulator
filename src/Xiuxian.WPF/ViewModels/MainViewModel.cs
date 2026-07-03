using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Xiuxian.Core.Models;
using Xiuxian.Engine.Interfaces;
using Xiuxian.Engine.Models;

namespace Xiuxian.WPF.ViewModels
{
    public sealed class MainViewModel : INotifyPropertyChanged
    {
        private readonly IGameSession _gameSession;
        private readonly IEventEngine _eventEngine;
        private readonly IReadOnlyList<Realm> _realms;
        private GameState _state = new GameState();
        private GameEvent? _currentEvent;
        private bool _isSelectingFate = true;
        private ObservableCollection<Fate> _startingFates = new ObservableCollection<Fate>();

        public MainViewModel(IGameSession gameSession, IEventEngine eventEngine, IReadOnlyList<Realm> realms)
        {
            _gameSession = gameSession;
            _eventEngine = eventEngine;
            _realms = realms;
            StartGameCommand = new RelayCommand(_ => StartNewGame());
            SelectOptionCommand = new RelayCommand(o => SelectOption(o as EventOption));
            SelectFateCommand = new RelayCommand(o => SelectFate(o as Fate));
            NextMonthCommand = new RelayCommand(_ => AdvanceMonth(), _ => !IsGameOver && !IsSelectingFate && !HasPendingEvent);

            StartNewGame();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public ICommand StartGameCommand { get; }
        public ICommand SelectOptionCommand { get; }
        public ICommand SelectFateCommand { get; }
        public ICommand NextMonthCommand { get; }

        public PlayerState Player => _state.Player;
        public GameState State => _state;

        public GameEvent? CurrentEvent
        {
            get => _currentEvent;
            set
            {
                if (SetProperty(ref _currentEvent, value))
                {
                    OnPropertyChanged(nameof(HasPendingEvent));
                }
            }
        }

        public bool HasPendingEvent => CurrentEvent != null;

        public ObservableCollection<EventOption> CurrentOptions { get; } = new ObservableCollection<EventOption>();
        public ObservableCollection<string> LogEntries { get; } = new ObservableCollection<string>();
        public ObservableCollection<Fate> StartingFates => _startingFates;

        public bool IsGameOver => _state.IsGameOver;
        public bool IsSelectingFate
        {
            get => _isSelectingFate;
            set => SetProperty(ref _isSelectingFate, value);
        }

        public string GameOverText => _state.CurrentOutcome != null
            ? $"{_state.CurrentOutcome.Title}\n{_state.CurrentOutcome.Description}"
            : string.Empty;

        public string CurrentRealmName
        {
            get
            {
                var realm = _realms.FirstOrDefault(r => r.Type == _state.Player.CurrentRealm);
                return realm?.Name ?? _state.Player.CurrentRealm.ToString();
            }
        }

        public void StartNewGame()
        {
            var fates = _gameSession.RollStartingFates(3);
            _startingFates.Clear();
            foreach (var fate in fates)
                _startingFates.Add(fate);
            IsSelectingFate = true;
            _state = new GameState();
            CurrentEvent = null;
            CurrentOptions.Clear();
            LogEntries.Clear();
            OnPropertyChanged(nameof(IsGameOver));
            OnPropertyChanged(nameof(GameOverText));
            OnPropertyChanged(nameof(CurrentRealmName));
            OnPropertyChanged(nameof(Player));
            OnPropertyChanged(nameof(State));
            CommandManager.InvalidateRequerySuggested();
        }

        public void SelectFate(Fate? fate)
        {
            if (fate == null) return;
            _gameSession.StartGame(fate);
            _state = _gameSession.State;
            IsSelectingFate = false;
            CurrentEvent = null;
            CurrentOptions.Clear();
            LogEntries.Add($"你选择了命格：{fate.Name}");
            OnPropertyChanged(nameof(Player));
            OnPropertyChanged(nameof(State));
            OnPropertyChanged(nameof(CurrentRealmName));
            OnPropertyChanged(nameof(IsGameOver));
            CommandManager.InvalidateRequerySuggested();
        }

        public void AdvanceMonth()
        {
            if (_state.IsGameOver) return;

            var evt = _gameSession.PrepareEvent();
            _state = _gameSession.State;

            if (_state.IsGameOver)
            {
                CurrentEvent = null;
                CurrentOptions.Clear();
                OnPropertyChanged(nameof(Player));
                OnPropertyChanged(nameof(State));
                OnPropertyChanged(nameof(CurrentRealmName));
                OnPropertyChanged(nameof(IsGameOver));
                OnPropertyChanged(nameof(GameOverText));
                CommandManager.InvalidateRequerySuggested();
                return;
            }

            CurrentEvent = evt;
            CurrentOptions.Clear();
            if (evt != null)
            {
                var options = _eventEngine.GetAvailableOptions(_state.Player, evt);
                foreach (var option in options)
                    CurrentOptions.Add(option);

                if (CurrentOptions.Count == 0)
                {
                    LogEntries.Add("当前事件无可用选项。");
                    CurrentEvent = null;
                    OnPropertyChanged(nameof(Player));
                    OnPropertyChanged(nameof(State));
                    OnPropertyChanged(nameof(CurrentRealmName));
                    OnPropertyChanged(nameof(IsGameOver));
                    OnPropertyChanged(nameof(GameOverText));
                    CommandManager.InvalidateRequerySuggested();
                    return;
                }
            }

            OnPropertyChanged(nameof(Player));
            OnPropertyChanged(nameof(State));
            OnPropertyChanged(nameof(CurrentRealmName));
            OnPropertyChanged(nameof(IsGameOver));
            OnPropertyChanged(nameof(GameOverText));
            CommandManager.InvalidateRequerySuggested();
        }

        public void SelectOption(EventOption? option)
        {
            if (option == null || _state.IsGameOver || _state.LastMonthlyResult?.Event == null) return;

            var result = _gameSession.ResolveOption(option);
            _state = _gameSession.State;

            foreach (var entry in result.LogEntries)
                LogEntries.Add(entry);

            CurrentEvent = null;
            CurrentOptions.Clear();

            OnPropertyChanged(nameof(Player));
            OnPropertyChanged(nameof(State));
            OnPropertyChanged(nameof(CurrentRealmName));
            OnPropertyChanged(nameof(IsGameOver));
            OnPropertyChanged(nameof(GameOverText));
            CommandManager.InvalidateRequerySuggested();
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
