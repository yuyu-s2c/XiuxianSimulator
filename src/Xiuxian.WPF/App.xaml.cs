using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xiuxian.Core.Models;
using Xiuxian.Data.Repositories;
using Xiuxian.Data.Validation;
using Xiuxian.Engine.Conditions;
using Xiuxian.Engine.Effects;
using Xiuxian.Engine.Interfaces;
using Xiuxian.Engine.Services;
using Xiuxian.WPF.ViewModels;

namespace Xiuxian.WPF
{
    public partial class App : Application
    {
        private readonly ServiceProvider _serviceProvider = null!;

        public App()
        {
            try
            {
                InitializeComponent();
                var services = new ServiceCollection();
                ConfigureServices(services);
                _serviceProvider = services.BuildServiceProvider();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"应用程序初始化失败：{ex.Message}", "启动错误", MessageBoxButton.OK, MessageBoxImage.Error);
                Environment.Exit(1);
            }
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;

            services.AddSingleton<IRandomService>(_ => new RandomService());
            services.AddSingleton<IReadOnlyList<Realm>>(_ => new RealmRepository(Path.Combine(baseDir, "Data", "realms.json")).GetAll());
            services.AddSingleton<IReadOnlyList<Fate>>(_ => new FateRepository(Path.Combine(baseDir, "Data", "fates.json")).GetAll());
            services.AddSingleton<IReadOnlyList<GameEvent>>(_ => new GameEventRepository(Path.Combine(baseDir, "Data", "events.json")).GetAll());
            services.AddSingleton<IReadOnlyList<Outcome>>(_ => new OutcomeRepository(Path.Combine(baseDir, "Data", "outcomes.json")).GetAll());

            services.AddSingleton<IConditionEvaluator, AttributeConditionEvaluator>();
            services.AddSingleton<IConditionEvaluator, RealmConditionEvaluator>();
            services.AddSingleton<IConditionEvaluator, ItemConditionEvaluator>();
            services.AddSingleton<IConditionEvaluator, LifespanConditionEvaluator>();
            services.AddSingleton<IConditionEvaluator, ActiveOutcomeConditionEvaluator>();

            services.AddSingleton<IEffectHandler, ChangeAttributeEffectHandler>();
            services.AddSingleton<IEffectHandler, ChangeLifespanEffectHandler>();
            services.AddSingleton<IEffectHandler, AddItemEffectHandler>();
            services.AddSingleton<IEffectHandler, GainTechniqueEffectHandler>();
            services.AddSingleton<IEffectHandler, TriggerEndingEffectHandler>();
            services.AddSingleton<IEffectHandler, TryBreakthroughEffectHandler>();

            services.AddSingleton<IEventEngine, EventEngine>();
            services.AddSingleton<ICultivationService, CultivationService>();
            services.AddSingleton<IBreakthroughService, BreakthroughService>();
            services.AddSingleton<IOutcomeChecker, OutcomeChecker>();
            services.AddSingleton<IGameSession, GameSession>();
            services.AddSingleton<MainViewModel>();

            services.AddLogging(builder => builder.AddDebug());
        }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            base.OnStartup(e);
            try
            {
                var events = _serviceProvider.GetRequiredService<IReadOnlyList<GameEvent>>();
                var realms = _serviceProvider.GetRequiredService<IReadOnlyList<Realm>>();
                var fates = _serviceProvider.GetRequiredService<IReadOnlyList<Fate>>();
                var outcomes = _serviceProvider.GetRequiredService<IReadOnlyList<Outcome>>();
                var logger = _serviceProvider.GetRequiredService<ILogger<App>>();
                var errors = ConfigurationValidator.ValidateAll(events, realms, fates, outcomes);
                foreach (var error in errors)
                {
                    logger.LogWarning("Configuration validation: {Error}", error);
                }

                var mainWindow = new MainWindow { DataContext = _serviceProvider.GetRequiredService<MainViewModel>() };
                mainWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"应用程序启动失败：{ex.Message}", "启动错误", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }
}
