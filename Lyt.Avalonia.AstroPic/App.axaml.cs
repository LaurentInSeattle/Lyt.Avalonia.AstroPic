namespace Lyt.Avalonia.AstroPic;

using Lyt.Avalonia.Mvvm.Input;

public partial class App : ApplicationBase
{
    public const string Organization = "Lyt";
    public const string Application = "AstroPic";
    public const string RootNamespace = "Lyt.Avalonia.AstroPic";
    public const string AssemblyName = "Lyt.Avalonia.AstroPic";
    public const string AssetsFolder = "Assets";

    public App(
        IWallpaperService wallpaperService,
        IAutoStartService autoStartService,
        IGraphicsDiagnosticsService graphicsDiagnosticsService) :
        base(
            App.Organization,
            App.Application,
            App.RootNamespace,
            InitializeHosting,
            GetModelTypes,
            singleInstanceRequested: false,
            splashImageUri: null,
            appSplashWindow: new SplashWindow()
        )
    {
        // This should be empty, use the OnStartup override
        Instance = this;

        // For these services we dont know the actual type of the instance, therefore we cannot
        // register them easily, and we just keep them available as global statics
        App.WallpaperService = wallpaperService;
        App.AutoStartService = autoStartService;
        App.GraphicsDiagnosticsService = graphicsDiagnosticsService; 

        Debug.WriteLine("App Instance created");
    }

#pragma warning disable CS8618
    // Non-nullable field must contain a non-null value when exiting constructor.
    // Consider adding the 'required' modifier or declaring as nullable.
    
    public static App Instance { get; private set; }

    // For these services we dont know the actual type of the instance, therefore we cannot
    // register them easily, and we just keep them available as global statics
    public static IWallpaperService WallpaperService { get; set; }
    public static IAutoStartService AutoStartService { get; set; }
    public static IGraphicsDiagnosticsService GraphicsDiagnosticsService { get; set; }

#pragma warning restore CS8618

    public bool RestartRequired { get; set; }

    public static List<Type> GetModelTypes()
        => [typeof(FileManagerModel), typeof(AstroPicModel)];

    public static IHost InitializeHosting()
    {
        IServiceCollection? registeredServices = null;
        var host = Host.CreateDefaultBuilder()
            .ConfigureServices((_0, services) =>
            {
                // Register the app
                _ = services.AddSingleton<IApplicationBase>(App.Instance);

                // Always Main Window 
                _ = services.AddSingleton<Window, MainWindow>();

                // The Application Model, also  a singleton, no need here to also add it without the inferface  
                _ = services.AddSingleton<IApplicationModel, ApplicationModelBase>(); // Top level model

                // Models 
                _ = services.AddSingleton<FileManagerModel>();
                _ = services.AddSingleton<AstroPicModel>();

                // Singletons, they do not need an interface. 
                //
                // Shell 
                _ = services.AddSingleton<Keyboard>();
                _ = services.AddSingleton<ShellViewModel>();
                //
                // Views and ViewModels 
                _ = services.AddSingleton<GalleryViewModel>();
                _ = services.AddSingleton<GalleryToolbarViewModel>();
                _ = services.AddSingleton<CollectionViewModel>();
                _ = services.AddSingleton<CollectionToolbarViewModel>();
                _ = services.AddSingleton<SettingsViewModel>();
                _ = services.AddSingleton<SettingsToolbarViewModel>();
                _ = services.AddSingleton<IntroViewModel>();
                _ = services.AddSingleton<IntroToolbarViewModel>();
                _ = services.AddSingleton<LanguageViewModel>();
                _ = services.AddSingleton<LanguageToolbarViewModel>();
                //
                // Services without an interface 
                _ = services.AddSingleton<TranslatorService>();
                _ = services.AddSingleton<AstroPicService>();
                //
                // Services with an interface 
                _ = services.AddSingleton<IAnimationService, AnimationService>();
                _ = services.AddSingleton<IFocuser, Focuser>();
                _ = services.AddSingleton<ILocalizer, LocalizerModel>();
                _ = services.AddSingleton<IDialogService, DialogService>();
                _ = services.AddSingleton<IDispatch, Dispatch>();
                _ = services.AddSingleton<IProfiler, Profiler>();
                _ = services.AddSingleton<IToaster, Toaster>();
                _ = services.AddSingleton<IRandomizer, Randomizer>();
                //
                // Logging Services, pick one 
#if DEBUG
                if (Debugger.IsAttached)
                {
                    _ = services.AddSingleton<ILogger, BasicLogger>();
                }
                else
                {
                    _ = services.AddSingleton<ILogger, LogViewerWindow>();
                }
#else
                Lyt.FileLogger.FileLogger.AppName = Application; 
                _ = services.AddSingleton<ILogger, Lyt.FileLogger.FileLogger>();
#endif

                registeredServices = services;

            }).Build();

        return host;
    }

    protected override async Task OnStartupBegin()
    {
        ViewModel.TypeInitialize(ApplicationBase.AppHost); 

        var logger = App.GetRequiredService<ILogger>();
        logger.Debug("OnStartupBegin begins");

        // This needs to complete before all models are initialized.
        var fileManager = App.GetRequiredService<FileManagerModel>();
        await fileManager.Configure(
            new FileManagerConfiguration(
                App.Organization, App.Application, App.RootNamespace, App.AssemblyName, App.AssetsFolder));

        // The localizer needs the File Manager, do not change the order.
        var localizer = App.GetRequiredService<ILocalizer>();
        await localizer.Configure(
            new LocalizerConfiguration
            {
                Assembly = Assembly.GetExecutingAssembly(),
                AssemblyName = App.AssemblyName,
                Languages = 
                [
                    "en-US", "hu-HU",
                    "fr-FR", "it-IT", "es-ES", "de-DE",
                    "uk-UA", "bg-BG", "el-GR", 
                    // "hy-AM", 
                    "jp-JP", "ko-KO", "zh-CN", "zh-TW", 
                    "hi-IN", "bn-BD"
                ],
                // Use default for all other config parameters 
            });

        if (Debugger.IsAttached)
        {
            var graphics = App.GraphicsDiagnosticsService;
            if (graphics.TryGetActiveRenderingMode(out ActiveRenderingMode? renderingMode))
            {
                logger.Debug("Rendering Mode: " + renderingMode);
            }

            if (graphics.TryGetActiveCompositionMode(out CompositionMode? compositionMode))
            {
                logger.Debug("Composition Mode: " + compositionMode);
            }
        }

        var model = App.GetRequiredService<AstroPicModel>();
        model.SetWallpaperService(App.WallpaperService); 

        logger.Debug("OnStartupBegin complete");
    }

    protected override Task OnShutdownComplete()
    {
        var logger = App.GetRequiredService<ILogger>();
        logger.Debug("On Shutdown Complete");

        if (this.RestartRequired)
        {
            logger.Debug("On Shutdown Complete: Restart Required");
            var process = Process.GetCurrentProcess();
            if ((process is not null) && (process.MainModule is not null))
            {
                Process.Start(process.MainModule.FileName);
            }
        }

        return Task.CompletedTask;
    }

    // Why does it need to be there ??? 
    public override void Initialize() => AvaloniaXamlLoader.Load(this);
}
