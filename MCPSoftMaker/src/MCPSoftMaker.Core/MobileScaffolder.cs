namespace MCPSoftMaker.Core;

/// <summary>Writes the first files of an application for phones and tablets, and of .NET MAUI for computers.</summary>
internal static class MobileScaffolder
{
    private const string Avalonia = "12.2.2", Blazor = "11.0.1", Maui = "11.0.20";
    private static readonly string Dotnet = $"net{Environment.Version.Major}.0";

    /// <summary>The identifier of the application in the stores. It cannot change after the first publication.</summary>
    private static string Id(SoftProject p) => Scaffolder.JavaPackage(p);

    public static Dictionary<string, string> Files(SoftProject p, bool tests) => p.Framework switch
    {
        "avalonia-mobile" => AvaloniaFiles(p, tests),
        "maui" or Catalog.MauiDesktop => MauiFiles(p, tests),
        "pwa" => PwaFiles(p, tests),
        "kivy" => KivyFiles(p, tests),
        "expo" => ExpoFiles(p, tests),
        "dioxus" => RustScaffolder.Files(p, tests),
        _ => AndroidFiles(p, tests)
    };

    public static (string Install, string Start, string Test) Commands(SoftProject p) => p.Framework switch
    {
        "avalonia-mobile" => ("", $"dotnet run --project src/{p.Name}.Desktop", "dotnet test"),
        "maui" => ("dotnet workload install maui-android", $"dotnet build src/{p.Name} -t:Run -f {Dotnet}-android", $"dotnet test tests/{p.Name}.Tests"),
        Catalog.MauiDesktop => ("dotnet workload install maui-windows", $"dotnet run --project src/{p.Name}", $"dotnet test tests/{p.Name}.Tests"),
        "pwa" => ("", $"dotnet run --project src/{p.Name}", "dotnet test"),
        "kivy" => ("python -m pip install -r requirements.txt", "python -m app.main", "python -m pytest"),
        "expo" => ("npm install", "npm start", "npm test"),
        "dioxus" => ("", "cargo run", "cargo test"),
        _ => ("", "gradle installDebug", "gradle test")
    };

    /// <summary>What the developer needs to put the program on a phone, or on a Mac.</summary>
    public static string Phone(SoftProject p) => p.Framework switch
    {
        "avalonia-mobile" => $"""
            The command above shows the application in a window of the computer. The phone programs are not in the solution, because they need more tools:

            - Android: `dotnet workload install android`, then `dotnet build src/{p.Name}.Android -t:Run` with a phone or an emulator connected.
              The Android SDK and Java come with Visual Studio (mobile development) or Android Studio.
            - iPhone and iPad: on a Mac with Xcode, `dotnet workload install ios`, then `dotnet build src/{p.Name}.iOS -t:Run`.
            """,
        "maui" => """
            The Android SDK and Java come with Visual Studio (mobile development) or Android Studio. Connect a phone or start an emulator first.
            The iPhone version is built on a Mac with Xcode, after `dotnet workload install maui`.
            """,
        Catalog.MauiDesktop => $"""
            On Windows, the first command asks for administrator rights. Visual Studio installs the same tools with ".NET MAUI" development.

            On a Mac with Xcode, `dotnet workload install maui`, then `dotnet build src/{p.Name} -t:Run`. .NET MAUI has no Linux version.
            """,
        "pwa" => $"""
            `dotnet publish src/{p.Name} -c Release` writes a web site. Put it on a server with HTTPS, open it on the phone, then choose "Install" or
            "Add to Home Screen". No store is needed. The published application also starts without a connection.
            """,
        "kivy" => """
            The command above shows the application in a window of the computer. On Linux or in WSL, `buildozer android debug` writes the Android file,
            from the settings in `buildozer.spec`. The iPhone version needs a Mac and kivy-ios.
            """,
        "expo" => """
            `npm start` shows a code. Read it with the application Expo Go on the phone. `npm run android` and `npm run ios` use an emulator.
            """,
        "dioxus" => $"""
            The command above shows the application in a window of the computer. On Linux, first install the packages
            `{RustScaffolder.LinuxPackages(p)}`.

            For a phone, `cargo install dioxus-cli`, then:

            - Android: `rustup target add aarch64-linux-android`, install the Android SDK and NDK with Android Studio, connect a phone
              or start an emulator, then `dx serve --platform android`.
            - iPhone and iPad: on a Mac with Xcode, `rustup target add aarch64-apple-ios aarch64-apple-ios-sim`, then `dx serve --platform ios`.
            """,
        _ => """
            Open the folder in Android Studio, which brings Java, Gradle and the Android SDK. For the commands above, set `ANDROID_HOME`
            to the folder of the Android SDK, and connect a phone or start an emulator.
            """
    };

    private static string Icon(SoftProject p) => $"""
        <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 512 512">
          <rect width="512" height="512" fill="#206939" />
          <text x="256" y="350" font-family="sans-serif" font-size="280" font-weight="bold" fill="#ffffff" text-anchor="middle">{char.ToUpperInvariant(p.Name[0])}</text>
        </svg>

        """;

    private const string AndroidIcon = """
        <vector xmlns:android="http://schemas.android.com/apk/res/android"
            android:width="108dp" android:height="108dp" android:viewportWidth="108" android:viewportHeight="108">
          <path android:fillColor="#206939" android:pathData="M0,0h108v108h-108z" />
          <path android:fillColor="#FFFFFF" android:pathData="M34,34h40v40h-40z" />
        </vector>

        """;

    private static string AppInfo(SoftProject p) => $$"""
        namespace {{Names.Identifier(p.Name)}};

        public static class AppInfo
        {
            public const string Name = "{{p.Name}}";
        }

        """;

    private static void Tests(SoftProject p, Dictionary<string, string> files, string reference)
    {
        var ns = Names.Identifier(p.Name);
        files[$"tests/{p.Name}.Tests/{p.Name}.Tests.csproj"] = $"""
            <Project Sdk="Microsoft.NET.Sdk">

              <PropertyGroup>
                <TargetFramework>{Dotnet}</TargetFramework>
                <Nullable>enable</Nullable>
                <ImplicitUsings>enable</ImplicitUsings>
                <IsPackable>false</IsPackable>
              </PropertyGroup>

              <ItemGroup>
                <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.14.1" />
                <PackageReference Include="xunit" Version="2.9.3" />
                <PackageReference Include="xunit.runner.visualstudio" Version="3.1.4" />
                {reference}
              </ItemGroup>

            </Project>

            """;
        files[$"tests/{p.Name}.Tests/AppInfoTests.cs"] = $$"""
            using {{ns}};
            using Xunit;

            namespace {{ns}}.Tests;

            public class AppInfoTests
            {
                [Fact]
                public void Name_is_the_project_name() => Assert.Equal("{{p.Name}}", AppInfo.Name);
            }

            """;
    }

    private static string Solution(params string?[] projects) =>
        "<Solution>\n" + string.Concat(projects.Where(x => x is not null).Select(x => $"  <Project Path=\"{x}\" />\n")) + "</Solution>\n";

    // ---------------------------------------------------------- Avalonia

    private static Dictionary<string, string> AvaloniaFiles(SoftProject p, bool tests)
    {
        var ns = Names.Identifier(p.Name);
        var (root, desktop, android, ios) = ($"src/{p.Name}/", $"src/{p.Name}.Desktop/", $"src/{p.Name}.Android/", $"src/{p.Name}.iOS/");
        var files = new Dictionary<string, string>
        {
            [$"{p.Name}.slnx"] = Solution($"src/{p.Name}/{p.Name}.csproj", $"src/{p.Name}.Desktop/{p.Name}.Desktop.csproj", tests ? $"tests/{p.Name}.Tests/{p.Name}.Tests.csproj" : null),
            [root + $"{p.Name}.csproj"] = $"""
                <Project Sdk="Microsoft.NET.Sdk">

                  <PropertyGroup>
                    <TargetFramework>{Dotnet}</TargetFramework>
                    <RootNamespace>{ns}</RootNamespace>
                    <Nullable>enable</Nullable>
                    <ImplicitUsings>enable</ImplicitUsings>
                    <AvaloniaUseCompiledBindingsByDefault>true</AvaloniaUseCompiledBindingsByDefault>
                  </PropertyGroup>

                  <ItemGroup>
                    <PackageReference Include="Avalonia" Version="{Avalonia}" />
                    <PackageReference Include="Avalonia.Themes.Fluent2" Version="{Avalonia}" />
                    <PackageReference Include="Avalonia.Fonts.Inter" Version="{Avalonia}" />
                  </ItemGroup>

                </Project>

                """,
            [root + "AppInfo.cs"] = AppInfo(p),
            [root + "App.axaml"] = $"""
                <Application xmlns="https://github.com/avaloniaui"
                             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                             x:Class="{ns}.App"
                             RequestedThemeVariant="Default">
                  <Application.Styles>
                    <Fluent2Theme />
                  </Application.Styles>
                </Application>

                """,
            [root + "App.axaml.cs"] = $$"""
                using Avalonia;
                using Avalonia.Controls;
                using Avalonia.Controls.ApplicationLifetimes;
                using Avalonia.Markup.Xaml;

                namespace {{ns}};

                public partial class App : Application
                {
                    public override void Initialize() => AvaloniaXamlLoader.Load(this);

                    public override void OnFrameworkInitializationCompleted()
                    {
                        switch (ApplicationLifetime)
                        {
                            // A window with the size of a phone, to work on the computer.
                            case IClassicDesktopStyleApplicationLifetime desktop:
                                desktop.MainWindow = new Window { Title = AppInfo.Name, Width = 390, Height = 780, Content = new MainView() };
                                break;
                            case IActivityApplicationLifetime android:
                                android.MainViewFactory = () => new MainView();
                                break;
                            case ISingleViewApplicationLifetime phone:
                                phone.MainView = new MainView();
                                break;
                        }
                        base.OnFrameworkInitializationCompleted();
                    }
                }

                """,
            [root + "MainView.axaml"] = $"""
                <UserControl xmlns="https://github.com/avaloniaui"
                             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                             x:Class="{ns}.MainView">
                  <TextBlock Text="{p.Name}" FontSize="24" HorizontalAlignment="Center" VerticalAlignment="Center" />
                </UserControl>

                """,
            [root + "MainView.axaml.cs"] = $$"""
                using Avalonia.Controls;

                namespace {{ns}};

                public partial class MainView : UserControl
                {
                    public MainView() => InitializeComponent();
                }

                """,
            [desktop + $"{p.Name}.Desktop.csproj"] = $"""
                <Project Sdk="Microsoft.NET.Sdk">

                  <PropertyGroup>
                    <OutputType>WinExe</OutputType>
                    <TargetFramework>{Dotnet}</TargetFramework>
                    <RootNamespace>{ns}.Desktop</RootNamespace>
                    <Nullable>enable</Nullable>
                    <ImplicitUsings>enable</ImplicitUsings>
                  </PropertyGroup>

                  <ItemGroup>
                    <PackageReference Include="Avalonia.Desktop" Version="{Avalonia}" />
                    <ProjectReference Include="../{p.Name}/{p.Name}.csproj" />
                  </ItemGroup>

                </Project>

                """,
            [desktop + "Program.cs"] = $$"""
                using Avalonia;

                namespace {{ns}}.Desktop;

                internal static class Program
                {
                    [STAThread]
                    public static void Main(string[] args) => BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

                    public static AppBuilder BuildAvaloniaApp() =>
                        AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().LogToTrace();
                }

                """,
            [android + $"{p.Name}.Android.csproj"] = $"""
                <Project Sdk="Microsoft.NET.Sdk">

                  <PropertyGroup>
                    <OutputType>Exe</OutputType>
                    <TargetFramework>{Dotnet}-android</TargetFramework>
                    <SupportedOSPlatformVersion>24</SupportedOSPlatformVersion>
                    <RootNamespace>{ns}.Android</RootNamespace>
                    <Nullable>enable</Nullable>
                    <ImplicitUsings>enable</ImplicitUsings>
                    <ApplicationId>{Id(p)}</ApplicationId>
                    <ApplicationVersion>1</ApplicationVersion>
                    <ApplicationDisplayVersion>0.1</ApplicationDisplayVersion>
                    <AndroidPackageFormat>apk</AndroidPackageFormat>
                  </PropertyGroup>

                  <ItemGroup>
                    <PackageReference Include="Avalonia.Android" Version="{Avalonia}" />
                    <ProjectReference Include="../{p.Name}/{p.Name}.csproj" />
                  </ItemGroup>

                </Project>

                """,
            [android + "MainActivity.cs"] = $$"""
                using Android.App;
                using Android.Content.PM;
                using Android.Runtime;
                using Avalonia;
                using Avalonia.Android;

                namespace {{ns}}.Android;

                [Activity(Label = "{{p.Name}}", Theme = "@style/AppTheme", Icon = "@drawable/icon", MainLauncher = true,
                    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
                public class MainActivity : AvaloniaMainActivity;

                [Application]
                public class MainApplication(nint handle, JniHandleOwnership transfer) : AvaloniaAndroidApplication<App>(handle, transfer)
                {
                    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder) => base.CustomizeAppBuilder(builder).WithInterFont();
                }

                """,
            [android + "Properties/AndroidManifest.xml"] = $"""
                <?xml version="1.0" encoding="utf-8"?>
                <manifest xmlns:android="http://schemas.android.com/apk/res/android" android:installLocation="auto">
                  <uses-permission android:name="android.permission.INTERNET" />
                  <application android:label="{p.Name}" android:icon="@drawable/icon" />
                </manifest>

                """,
            [android + "Resources/drawable/icon.xml"] = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n" + AndroidIcon,
            [android + "Resources/values/styles.xml"] = """
                <?xml version="1.0" encoding="utf-8"?>
                <resources>
                  <style name="AppTheme" parent="@style/Theme.AppCompat.DayNight.NoActionBar" />
                </resources>

                """,
            [ios + $"{p.Name}.iOS.csproj"] = $"""
                <Project Sdk="Microsoft.NET.Sdk">

                  <PropertyGroup>
                    <OutputType>Exe</OutputType>
                    <TargetFramework>{Dotnet}-ios</TargetFramework>
                    <SupportedOSPlatformVersion>15.0</SupportedOSPlatformVersion>
                    <RootNamespace>{ns}.iOS</RootNamespace>
                    <Nullable>enable</Nullable>
                    <ImplicitUsings>enable</ImplicitUsings>
                    <ApplicationId>{Id(p)}</ApplicationId>
                  </PropertyGroup>

                  <ItemGroup>
                    <PackageReference Include="Avalonia.iOS" Version="{Avalonia}" />
                    <ProjectReference Include="../{p.Name}/{p.Name}.csproj" />
                  </ItemGroup>

                </Project>

                """,
            [ios + "AppDelegate.cs"] = $$"""
                using Avalonia;
                using Avalonia.iOS;
                using Foundation;
                using UIKit;

                namespace {{ns}}.iOS;

                [Register("AppDelegate")]
                public partial class AppDelegate : AvaloniaAppDelegate<App>
                {
                    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder) => base.CustomizeAppBuilder(builder).WithInterFont();
                }

                public static class Program
                {
                    private static void Main(string[] args) => UIApplication.Main(args, null, typeof(AppDelegate));
                }

                """,
            [ios + "Info.plist"] = Plist(p, "15.0", "")
        };
        if (tests) Tests(p, files, $"<ProjectReference Include=\"../../src/{p.Name}/{p.Name}.csproj\" />");
        return files;
    }

    private static string Plist(SoftProject p, string minimum, string more) => $"""
        <?xml version="1.0" encoding="UTF-8"?>
        <!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
        <plist version="1.0">
        <dict>
          <key>CFBundleDisplayName</key>
          <string>{p.Name}</string>
        {(minimum.Length == 0 ? "" : $"  <key>LSRequiresIPhoneOS</key>\n  <true/>\n  <key>MinimumOSVersion</key>\n  <string>{minimum}</string>\n")}          <key>UILaunchScreen</key>
          <dict/>
          <key>UIDeviceFamily</key>
          <array>
            <integer>1</integer>
            <integer>2</integer>
          </array>
          <key>UIRequiredDeviceCapabilities</key>
          <array>
            <string>arm64</string>
          </array>
          <key>UISupportedInterfaceOrientations</key>
          <array>
            <string>UIInterfaceOrientationPortrait</string>
            <string>UIInterfaceOrientationPortraitUpsideDown</string>
            <string>UIInterfaceOrientationLandscapeLeft</string>
            <string>UIInterfaceOrientationLandscapeRight</string>
          </array>
        {more}</dict>
        </plist>

        """;

    // -------------------------------------------------------------- MAUI

    private static Dictionary<string, string> MauiFiles(SoftProject p, bool tests)
    {
        var ns = Names.Identifier(p.Name);
        var root = $"src/{p.Name}/";
        var desktop = p.Framework == Catalog.MauiDesktop;
        // One target per computer, so that "dotnet run" needs no option. The program for Windows starts without being installed.
        var targets = desktop
            ? $"""
                    <TargetFramework>{Dotnet}-windows10.0.19041.0</TargetFramework>
                    <TargetFramework Condition="$([MSBuild]::IsOSPlatform('osx'))">{Dotnet}-maccatalyst</TargetFramework>
                    <WindowsPackageType>None</WindowsPackageType>
                    <WindowsAppSDKSelfContained Condition="!$([MSBuild]::IsOSPlatform('osx'))">true</WindowsAppSDKSelfContained>
                """
            : $"""
                    <TargetFrameworks>{Dotnet}-android</TargetFrameworks>
                    <TargetFrameworks Condition="$([MSBuild]::IsOSPlatform('osx'))">$(TargetFrameworks);{Dotnet}-ios</TargetFrameworks>
                """;
        var minimums = string.Join('\n', (desktop ? new[] { ("windows", "10.0.17763.0"), ("maccatalyst", "15.0") } : [("android", "24.0"), ("ios", "15.0")]).Select(x =>
            $"    <SupportedOSPlatformVersion Condition=\"$([MSBuild]::GetTargetPlatformIdentifier('$(TargetFramework)')) == '{x.Item1}'\">{x.Item2}</SupportedOSPlatformVersion>"));
        var files = new Dictionary<string, string>
        {
            [$"{p.Name}.slnx"] = Solution($"src/{p.Name}/{p.Name}.csproj", tests ? $"tests/{p.Name}.Tests/{p.Name}.Tests.csproj" : null),
            [root + $"{p.Name}.csproj"] = $"""
                <Project Sdk="Microsoft.NET.Sdk">

                  <PropertyGroup>
                {targets}
                    <OutputType>Exe</OutputType>
                    <RootNamespace>{ns}</RootNamespace>
                    <UseMaui>true</UseMaui>
                    <SingleProject>true</SingleProject>
                    <ImplicitUsings>enable</ImplicitUsings>
                    <Nullable>enable</Nullable>
                    <ApplicationTitle>{p.Name}</ApplicationTitle>
                    <ApplicationId>{Id(p)}</ApplicationId>
                    <ApplicationDisplayVersion>0.1</ApplicationDisplayVersion>
                    <ApplicationVersion>1</ApplicationVersion>
                {minimums}
                  </PropertyGroup>

                  <ItemGroup>
                    <MauiIcon Include="Resources/appicon.svg" />
                    <PackageReference Include="Microsoft.Maui.Controls" Version="{Maui}" />
                  </ItemGroup>

                </Project>

                """,
            [root + "AppInfo.cs"] = AppInfo(p),
            [root + "Resources/appicon.svg"] = Icon(p),
            [root + "MauiProgram.cs"] = $$"""
                namespace {{ns}};

                public static class MauiProgram
                {
                    public static MauiApp CreateMauiApp() => MauiApp.CreateBuilder().UseMauiApp<App>().Build();
                }

                public class App : Application
                {
                    protected override Window CreateWindow(IActivationState? activationState) => new(new NavigationPage(new MainPage())){{(desktop ? " { Title = AppInfo.Name, Width = 800, Height = 500 }" : "")}};
                }

                """,
            [root + "MainPage.xaml"] = $"""
                <?xml version="1.0" encoding="utf-8" ?>
                <ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
                             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
                             x:Class="{ns}.MainPage"
                             Title="{p.Name}">
                  <Label Text="{p.Name}" FontSize="24" HorizontalOptions="Center" VerticalOptions="Center" />
                </ContentPage>

                """,
            [root + "MainPage.xaml.cs"] = $$"""
                namespace {{ns}};

                public partial class MainPage : ContentPage
                {
                    public MainPage() => InitializeComponent();
                }

                """
        };
        if (desktop)
        {
            files[root + "Platforms/Windows/App.xaml"] = $"""
                <maui:MauiWinUIApplication x:Class="{ns}.WinUI.App"
                                           xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                                           xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                                           xmlns:maui="using:Microsoft.Maui" />

                """;
            files[root + "Platforms/Windows/App.xaml.cs"] = $$"""
                namespace {{ns}}.WinUI;

                public partial class App : MauiWinUIApplication
                {
                    public App() => InitializeComponent();

                    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
                }

                """;
            files[root + "Platforms/Windows/app.manifest"] = $"""
                <?xml version="1.0" encoding="utf-8"?>
                <assembly manifestVersion="1.0" xmlns="urn:schemas-microsoft-com:asm.v1">
                  <assemblyIdentity version="1.0.0.0" name="{Id(p)}" />
                  <application xmlns="urn:schemas-microsoft-com:asm.v3">
                    <windowsSettings>
                      <dpiAwareness xmlns="http://schemas.microsoft.com/SMI/2016/WindowsSettings">PerMonitorV2</dpiAwareness>
                      <longPathAware xmlns="http://schemas.microsoft.com/SMI/2016/WindowsSettings">true</longPathAware>
                    </windowsSettings>
                  </application>
                </assembly>

                """;
        }
        else
        {
            files[root + "Platforms/Android/MainActivity.cs"] = $$"""
                using Android.App;
                using Android.Content.PM;
                using Android.Runtime;

                namespace {{ns}};

                [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop,
                    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout
                                           | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
                public class MainActivity : MauiAppCompatActivity;

                [Application]
                public class MainApplication(IntPtr handle, JniHandleOwnership ownership) : MauiApplication(handle, ownership)
                {
                    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
                }

                """;
            files[root + "Platforms/Android/AndroidManifest.xml"] = """
                <?xml version="1.0" encoding="utf-8"?>
                <manifest xmlns:android="http://schemas.android.com/apk/res/android">
                  <application android:allowBackup="true" android:icon="@mipmap/appicon" android:roundIcon="@mipmap/appicon_round" android:supportsRtl="true" />
                  <uses-permission android:name="android.permission.ACCESS_NETWORK_STATE" />
                  <uses-permission android:name="android.permission.INTERNET" />
                </manifest>

                """;
        }
        var apple = desktop ? "MacCatalyst" : "iOS";
        files[root + $"Platforms/{apple}/AppDelegate.cs"] = $$"""
            using Foundation;
            using UIKit;

            namespace {{ns}};

            [Register("AppDelegate")]
            public class AppDelegate : MauiUIApplicationDelegate
            {
                protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
            }

            [Register("SceneDelegate")]
            public class SceneDelegate : MauiUISceneDelegate;

            public static class Program
            {
                private static void Main(string[] args) => UIApplication.Main(args, null, typeof(AppDelegate));
            }

            """;
        files[root + $"Platforms/{apple}/Info.plist"] = Plist(p, desktop ? "" : "15.0", """
              <key>UIApplicationSceneManifest</key>
              <dict>
                <key>UIApplicationSupportsMultipleScenes</key>
                <false/>
                <key>UISceneConfigurations</key>
                <dict>
                  <key>UIWindowSceneSessionRoleApplication</key>
                  <array>
                    <dict>
                      <key>UISceneConfigurationName</key>
                      <string>__MAUI_DEFAULT_SCENE_CONFIGURATION__</string>
                      <key>UISceneDelegateClassName</key>
                      <string>SceneDelegate</string>
                    </dict>
                  </array>
                </dict>
              </dict>
              <key>XSAppIconAssets</key>
              <string>Assets.xcassets/appicon.appiconset</string>

            """);
        // The tests read the code itself: they run without the tools for phones.
        if (tests) Tests(p, files, $"<Compile Include=\"../../src/{p.Name}/AppInfo.cs\" />");
        return files;
    }

    // --------------------------------------------- Installable web page

    private static Dictionary<string, string> PwaFiles(SoftProject p, bool tests)
    {
        var ns = Names.Identifier(p.Name);
        var root = $"src/{p.Name}/";
        var files = new Dictionary<string, string>
        {
            [$"{p.Name}.slnx"] = Solution($"src/{p.Name}/{p.Name}.csproj", tests ? $"tests/{p.Name}.Tests/{p.Name}.Tests.csproj" : null),
            [root + $"{p.Name}.csproj"] = $"""
                <Project Sdk="Microsoft.NET.Sdk.BlazorWebAssembly">

                  <PropertyGroup>
                    <TargetFramework>{Dotnet}</TargetFramework>
                    <RootNamespace>{ns}</RootNamespace>
                    <Nullable>enable</Nullable>
                    <ImplicitUsings>enable</ImplicitUsings>
                    <OverrideHtmlAssetPlaceholders>true</OverrideHtmlAssetPlaceholders>
                    <StaticWebAssetSpaFallbackEnabled>true</StaticWebAssetSpaFallbackEnabled>
                    <ServiceWorkerAssetsManifest>service-worker-assets.js</ServiceWorkerAssetsManifest>
                  </PropertyGroup>

                  <ItemGroup>
                    <PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly" Version="{Blazor}" />
                    <PackageReference Include="Microsoft.AspNetCore.Components.Gateway" Version="{Blazor}" PrivateAssets="all" />
                  </ItemGroup>

                  <ItemGroup>
                    <ServiceWorker Include="wwwroot/service-worker.js" PublishedContent="wwwroot/service-worker.published.js" />
                  </ItemGroup>

                </Project>

                """,
            [root + "AppInfo.cs"] = AppInfo(p),
            [root + "Program.cs"] = $$"""
                using Microsoft.AspNetCore.Components.Web;
                using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
                using {{ns}};

                var builder = WebAssemblyHostBuilder.CreateDefault(args);
                builder.RootComponents.Add<App>("#app");
                builder.RootComponents.Add<HeadOutlet>("head::after");
                builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

                await builder.Build().RunAsync();

                """,
            [root + "_Imports.razor"] = $"@using System.Net.Http.Json\n@using Microsoft.AspNetCore.Components.Forms\n@using Microsoft.AspNetCore.Components.Routing\n@using Microsoft.AspNetCore.Components.Web\n@using {ns}\n",
            [root + "App.razor"] = """
                <Router AppAssembly="typeof(App).Assembly" NotFoundPage="typeof(Pages.NotFound)">
                    <Found Context="routeData">
                        <RouteView RouteData="routeData" />
                    </Found>
                </Router>

                """,
            [root + "Pages/Home.razor"] = "@page \"/\"\n\n<PageTitle>@AppInfo.Name</PageTitle>\n\n<main>\n    <h1>@AppInfo.Name</h1>\n</main>\n",
            [root + "Pages/NotFound.razor"] = "@page \"/not-found\"\n\n<main>\n    <h1>Page not found</h1>\n    <a href=\"\">Home</a>\n</main>\n",
            [root + "wwwroot/icon.svg"] = Icon(p),
            [root + "wwwroot/css/site.css"] = "body {\n  margin: 0;\n  font-family: system-ui, sans-serif;\n}\n\nmain {\n  padding: 16px;\n}\n\n#blazor-error-ui {\n  display: none;\n  position: fixed;\n  bottom: 0;\n  width: 100%;\n  padding: 12px;\n  background: #8c2525;\n  color: #ffffff;\n}\n",
            [root + "wwwroot/index.html"] = $$"""
                <!DOCTYPE html>
                <html lang="en">
                <head>
                  <meta charset="utf-8" />
                  <meta name="viewport" content="width=device-width, initial-scale=1.0" />
                  <title>{{p.Name}}</title>
                  <base href="/" />
                  <link rel="preload" id="webassembly" />
                  <link rel="stylesheet" href="css/site.css" />
                  <link rel="manifest" href="manifest.webmanifest" />
                  <link rel="icon" href="icon.svg" />
                  <script type="importmap"></script>
                </head>
                <body>
                  <div id="app"><main>Loading...</main></div>
                  <div id="blazor-error-ui">The application has stopped. <a href="." class="reload">Start it again</a></div>
                  <script src="_framework/blazor.webassembly#[.{fingerprint}].js"></script>
                  <script>navigator.serviceWorker.register("service-worker.js", { updateViaCache: "none" });</script>
                </body>
                </html>

                """,
            [root + "wwwroot/manifest.webmanifest"] = $$"""
                {
                  "name": "{{p.Name}}",
                  "short_name": "{{p.Name}}",
                  "id": "./",
                  "start_url": "./",
                  "display": "standalone",
                  "background_color": "#ffffff",
                  "theme_color": "#206939",
                  "icons": [ { "src": "icon.svg", "type": "image/svg+xml", "sizes": "any" } ]
                }

                """,
            [root + "wwwroot/service-worker.js"] = "// During development, everything comes from the network.\nself.addEventListener(\"fetch\", () => { });\n",
            [root + "wwwroot/service-worker.published.js"] = """
                // The published application keeps its files: it starts without a connection.
                self.importScripts("./service-worker-assets.js");
                const prefix = "offline-";
                const cacheName = prefix + self.assetsManifest.version;
                const wanted = [/\.dll$/, /\.pdb$/, /\.wasm$/, /\.html$/, /\.js$/, /\.json$/, /\.css$/, /\.woff2?$/, /\.png$/, /\.svg$/, /\.jpe?g$/, /\.ico$/, /\.dat$/, /\.webmanifest$/];

                self.addEventListener("install", event => event.waitUntil(caches.open(cacheName).then(cache => cache.addAll(
                  self.assetsManifest.assets
                    .filter(asset => asset.url !== "service-worker.js" && wanted.some(pattern => pattern.test(asset.url)))
                    .map(asset => new Request(asset.url, { integrity: asset.hash, cache: "no-cache" }))))));

                self.addEventListener("activate", event => event.waitUntil(caches.keys().then(keys =>
                  Promise.all(keys.filter(key => key.startsWith(prefix) && key !== cacheName).map(key => caches.delete(key))))));

                self.addEventListener("fetch", event => {
                  if (event.request.method !== "GET") return;
                  event.respondWith((async () => {
                    const cache = await caches.open(cacheName);
                    const file = self.assetsManifest.assets.some(asset => new URL(asset.url, self.registration.scope).href === event.request.url);
                    const page = event.request.mode === "navigate" && !file;
                    return await cache.match(page ? "index.html" : event.request) ?? fetch(event.request);
                  })());
                });

                """
        };
        if (tests) Tests(p, files, $"<ProjectReference Include=\"../../src/{p.Name}/{p.Name}.csproj\" />");
        return files;
    }

    // ------------------------------------------------------------- Kivy

    private static Dictionary<string, string> KivyFiles(SoftProject p, bool tests)
    {
        var files = new Dictionary<string, string>
        {
            ["requirements.txt"] = "Kivy>=2.3.1\n" + (tests ? "pytest>=9\n" : ""),
            ["app/__init__.py"] = $"APP_NAME = \"{p.Name}\"\n",
            ["app/main.py"] = """
                from kivy.app import App
                from kivy.uix.label import Label
                from kivy.uix.screenmanager import Screen, ScreenManager
                from kivy.utils import platform

                from app import APP_NAME


                class HomeScreen(Screen):
                    def __init__(self, **options) -> None:
                        super().__init__(**options)
                        self.add_widget(Label(text=APP_NAME, font_size="24sp"))


                class MainApp(App):
                    title = APP_NAME

                    def build(self) -> ScreenManager:
                        manager = ScreenManager()
                        manager.add_widget(HomeScreen(name="home"))
                        return manager


                def main() -> None:
                    if platform not in ("android", "ios"):
                        # A window with the size of a phone, to work on the computer.
                        from kivy.core.window import Window

                        Window.size = (390, 780)
                    MainApp().run()


                if __name__ == "__main__":
                    main()

                """,
            // Buildozer starts this file on the phone.
            ["main.py"] = "from app.main import main\n\nmain()\n",
            ["buildozer.spec"] = $"""
                [app]
                title = {p.Name}
                package.name = {Id(p)["app.".Length..]}
                package.domain = app
                source.dir = .
                source.include_exts = py,kv,png,jpg,json
                source.exclude_dirs = tests, bin, .venv, .buildozer
                version = 0.1
                requirements = python3,kivy
                orientation = portrait
                fullscreen = 0
                android.permissions = INTERNET

                [buildozer]
                log_level = 2

                """
        };
        if (tests) files["tests/test_app.py"] = $"from app import APP_NAME\n\n\ndef test_name() -> None:\n    assert APP_NAME == \"{p.Name}\"\n";
        return files;
    }

    // ------------------------------------------------------------- Expo

    private static Dictionary<string, string> ExpoFiles(SoftProject p, bool tests)
    {
        var files = new Dictionary<string, string>
        {
            ["package.json"] = $$"""
                {
                  "name": "{{p.Name.ToLowerInvariant()}}",
                  "version": "0.1.0",
                  "private": true,
                  "main": "index.ts",
                  "scripts": {
                    "start": "expo start",
                    "android": "expo start --android",
                    "ios": "expo start --ios",
                    "build": "tsc --noEmit",
                    "test": "node --import tsx --test tests/*.test.ts"
                  },
                  "dependencies": {
                    "expo": "~58.1.5",
                    "expo-status-bar": "~58.0.6",
                    "react": "19.3.0",
                    "react-native": "0.88.2"
                  },
                  "devDependencies": {
                    "@types/node": "^26.6.12",
                    "@types/react": "~19.3.4",
                    "tsx": "^4.23.16",
                    "typescript": "~6.0.3"
                  }
                }

                """,
            ["app.json"] = $$"""
                {
                  "expo": {
                    "name": "{{p.Name}}",
                    "slug": "{{p.Name.ToLowerInvariant()}}",
                    "version": "0.1.0",
                    "orientation": "default",
                    "userInterfaceStyle": "automatic",
                    "ios": { "supportsTablet": true, "bundleIdentifier": "{{Id(p).Replace('_', '-')}}" },
                    "android": { "package": "{{Id(p)}}" }
                  }
                }

                """,
            ["tsconfig.json"] = "{\n  \"extends\": \"expo/tsconfig.base\",\n  \"compilerOptions\": {\n    \"strict\": true\n  },\n  \"include\": [\"index.ts\", \"src\"]\n}\n",
            ["index.ts"] = "import { registerRootComponent } from \"expo\";\nimport App from \"./src/App\";\n\nregisterRootComponent(App);\n",
            ["src/info.ts"] = $"export const appName = \"{p.Name}\";\n",
            ["src/App.tsx"] = """
                import { StatusBar } from "expo-status-bar";
                import { StyleSheet, Text, View } from "react-native";
                import { appName } from "./info";

                export default function App() {
                  return (
                    <View style={styles.page}>
                      <Text style={styles.title}>{appName}</Text>
                      <StatusBar style="auto" />
                    </View>
                  );
                }

                const styles = StyleSheet.create({
                  page: { flex: 1, alignItems: "center", justifyContent: "center", backgroundColor: "#ffffff" },
                  title: { fontSize: 24 }
                });

                """
        };
        if (tests)
        {
            files["tests/info.test.ts"] = $"import assert from \"node:assert/strict\";\nimport test from \"node:test\";\nimport {{ appName }} from \"../src/info\";\n\ntest(\"name\", () => assert.equal(appName, \"{p.Name}\"));\n";
        }
        return files;
    }

    // -------------------------------------------------- Android in Java

    private static Dictionary<string, string> AndroidFiles(SoftProject p, bool tests)
    {
        var package = Id(p);
        var folder = package.Replace('.', '/');
        var files = new Dictionary<string, string>
        {
            ["settings.gradle"] = $$"""
                pluginManagement {
                    repositories {
                        google()
                        mavenCentral()
                        gradlePluginPortal()
                    }
                }
                dependencyResolutionManagement {
                    repositories {
                        google()
                        mavenCentral()
                    }
                }
                rootProject.name = "{{p.Name}}"
                include ":app"

                """,
            ["build.gradle"] = "plugins {\n    id \"com.android.application\" version \"9.5.3\" apply false\n}\n",
            ["gradle/wrapper/gradle-wrapper.properties"] = """
                distributionBase=GRADLE_USER_HOME
                distributionPath=wrapper/dists
                distributionUrl=https\://services.gradle.org/distributions/gradle-9.9.4-bin.zip
                zipStoreBase=GRADLE_USER_HOME
                zipStorePath=wrapper/dists

                """,
            ["app/build.gradle"] = $$"""
                plugins {
                    id "com.android.application"
                }

                android {
                    namespace = "{{package}}"
                    compileSdk = 36

                    defaultConfig {
                        applicationId = "{{package}}"
                        minSdk = 24
                        targetSdk = 36
                        versionCode = 1
                        versionName = "0.1"
                    }

                    compileOptions {
                        sourceCompatibility = JavaVersion.VERSION_17
                        targetCompatibility = JavaVersion.VERSION_17
                    }
                }

                dependencies {
                    testImplementation "junit:junit:4.13.2"
                }

                """,
            ["app/src/main/AndroidManifest.xml"] = """
                <?xml version="1.0" encoding="utf-8"?>
                <manifest xmlns:android="http://schemas.android.com/apk/res/android">
                  <uses-permission android:name="android.permission.INTERNET" />
                  <application android:label="@string/app_name" android:icon="@drawable/icon" android:theme="@style/AppTheme">
                    <activity android:name=".MainActivity" android:exported="true">
                      <intent-filter>
                        <action android:name="android.intent.action.MAIN" />
                        <category android:name="android.intent.category.LAUNCHER" />
                      </intent-filter>
                    </activity>
                  </application>
                </manifest>

                """,
            ["app/src/main/res/drawable/icon.xml"] = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n" + AndroidIcon,
            ["app/src/main/res/values/values.xml"] = $"""
                <?xml version="1.0" encoding="utf-8"?>
                <resources>
                  <string name="app_name">{p.Name}</string>
                  <style name="AppTheme" parent="android:Theme.Material.Light.NoActionBar" />
                </resources>

                """,
            ["app/src/main/res/layout/main.xml"] = """
                <?xml version="1.0" encoding="utf-8"?>
                <FrameLayout xmlns:android="http://schemas.android.com/apk/res/android"
                    android:layout_width="match_parent"
                    android:layout_height="match_parent"
                    android:fitsSystemWindows="true">
                  <TextView
                      android:layout_width="wrap_content"
                      android:layout_height="wrap_content"
                      android:layout_gravity="center"
                      android:text="@string/app_name"
                      android:textSize="24sp" />
                </FrameLayout>

                """,
            [$"app/src/main/java/{folder}/AppInfo.java"] = $"package {package};\n\npublic final class AppInfo {{\n    public static final String NAME = \"{p.Name}\";\n\n    private AppInfo() {{\n    }}\n}}\n",
            [$"app/src/main/java/{folder}/MainActivity.java"] = $$"""
                package {{package}};

                import android.app.Activity;
                import android.os.Bundle;

                public class MainActivity extends Activity {
                    @Override
                    protected void onCreate(Bundle state) {
                        super.onCreate(state);
                        setContentView(R.layout.main);
                    }
                }

                """
        };
        if (tests)
        {
            files[$"app/src/test/java/{folder}/AppInfoTest.java"] = $$"""
                package {{package}};

                import static org.junit.Assert.assertEquals;

                import org.junit.Test;

                public class AppInfoTest {
                    @Test
                    public void nameIsTheProjectName() {
                        assertEquals("{{p.Name}}", AppInfo.NAME);
                    }
                }

                """;
        }
        return files;
    }
}
