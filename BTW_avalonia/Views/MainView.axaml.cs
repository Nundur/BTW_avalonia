using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;

namespace BTW_avalonia.Views;

public partial class MainView : UserControl
{
    private enum merre { sehova, balra, jobbra, fel, le }

    private readonly List<Rectangle> _akadalyok = new();
    private bool _bal, _jobb, _fel, _le;

    private readonly DispatcherTimer _jatekTimer = new();
    private readonly DispatcherTimer _playerAnimation = new();
    private int _playerAnimationTimerCucc = 1;

    private const double PlayerSpeed = 4;

    private readonly DispatcherTimer _ugrasAnimationXd = new();
    private int _szamlalo = 0;
    private bool _ugrasIgazE = false;
    private readonly Dictionary<string, Bitmap> _kepCache = new();

    public MainView()
    {
        InitializeComponent();

        KeyDown += MainView_KeyDown;
        KeyUp += MainView_KeyUp;

        azEnCanvasom.Focus();

        _jatekTimer.Tick += JatekTimerEvent;
        _jatekTimer.Interval = TimeSpan.FromMilliseconds(16); // ~60 FPS körül stabilabb, mint az 5 ms
        _jatekTimer.Start();

        _playerAnimation.Tick += PlayerAnimation_Tick;
        _playerAnimation.Interval = TimeSpan.FromMilliseconds(80);

        _ugrasAnimationXd.Tick += UgrasAnimationXd_Tick;
        _ugrasAnimationXd.Interval = TimeSpan.FromMilliseconds(16);

        _akadalyok.AddRange(new[] { akadaly, akadaly2, akadaly3, akadaly4, akadaly5 });
    }

    private Bitmap BetoltKep(string relatívAssetUtvonal)
{
    string cleanPath = relatívAssetUtvonal.TrimStart('.', '/', '\\').Replace('\\', '/');
    if (!cleanPath.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
    {
        cleanPath = "Assets/" + cleanPath;
    }

    string uriString = $"avares://BTW_avalonia/{cleanPath}";
    if (_kepCache.TryGetValue(uriString, out var cached))
    {
        return cached;
    }

    var uri = new Uri(uriString);
    using var stream = AssetLoader.Open(uri);
    var bitmap = new Bitmap(stream);
    _kepCache[uriString] = bitmap;
    return bitmap;
}

    private void BeallitBobbyKepet(string relatívAssetUtvonal)
    {
        BOBBY.Fill = new ImageBrush
        {
            Source = BetoltKep(relatívAssetUtvonal),
            Stretch = Stretch.Fill
        };
    }

    private static double GetTopOrZero(Control c) => double.IsNaN(Canvas.GetTop(c)) ? 0 : Canvas.GetTop(c);
    private static double GetLeftOrZero(Control c) => double.IsNaN(Canvas.GetLeft(c)) ? 0 : Canvas.GetLeft(c);

    private void UgrasAnimationXd_Tick(object? sender, EventArgs e)
    {
        double currentTop = GetTopOrZero(BOBBY);
        Canvas.SetTop(BOBBY, _szamlalo >= 5 ? currentTop + 5 : currentTop - 5);

        kiiratas.Text = _szamlalo.ToString();
        _szamlalo++;

        if (_szamlalo >= 10)
        {
            _szamlalo = 0;
            _ugrasIgazE = false;
            _ugrasAnimationXd.Stop();
        }
    }

    private void PlayerAnimation_Tick(object? sender, EventArgs e)
    {
        _playerAnimationTimerCucc = _playerAnimationTimerCucc == 1 ? 2 : 1;

        if (_bal)
        {
            BeallitBobbyKepet(_playerAnimationTimerCucc == 1
                ? "images/bobby_balra_setal1.png"
                : "images/bobby_balra_setal2.png");
        }
        else if (_jobb)
        {
            BeallitBobbyKepet(_playerAnimationTimerCucc == 1
                ? "images/bobby_jobbra_setal1.png"
                : "images/bobby_jobbra_setal2.png");
        }
        else if (_fel)
        {
            BeallitBobbyKepet(_playerAnimationTimerCucc == 1
                ? "images/bobby_hatra_setal1.png"
                : "images/bobby_hatra_setal2.png");
        }
        else if (_le)
        {
            BeallitBobbyKepet(_playerAnimationTimerCucc == 1
                ? "images/bobby_elore_setal1.png"
                : "images/bobby_elore_setal2.png");
        }
    }

    private void JatekTimerEvent(object? sender, EventArgs e)
    {
        double left = GetLeftOrZero(BOBBY);
        double top = GetTopOrZero(BOBBY);
        var irany = IsColliding();

        if (_bal && irany != merre.balra)
        {
            left -= PlayerSpeed;
            Canvas.SetLeft(BOBBY, left);
        }
        if (_jobb && irany != merre.jobbra)
        {
            left += PlayerSpeed;
            Canvas.SetLeft(BOBBY, left);
        }
        if (_fel && irany != merre.fel)
        {
            top -= PlayerSpeed;
            Canvas.SetTop(BOBBY, top);
        }
        if (_le && irany != merre.le)
        {
            top += PlayerSpeed;
            Canvas.SetTop(BOBBY, top);
        }

        if (_bal || _jobb)
        {
            Canvas.SetLeft(bobby_shadow, left + 15);
            if (!_ugrasIgazE) Canvas.SetTop(bobby_shadow, top + 50);
        }
        if (_fel || _le)
        {
            Canvas.SetTop(bobby_shadow, top + 50);
            if (!_ugrasIgazE) Canvas.SetLeft(bobby_shadow, left + 15);
        }

        kiiratas.Text = irany.ToString();
    }

    private merre IsColliding()
    {
        double bLeft = GetLeftOrZero(BOBBY);
        double bTop = GetTopOrZero(BOBBY);
        double bWidth = BOBBY.Width;
        double bHeight = BOBBY.Height;

        foreach (var akadalycucc in _akadalyok)
        {
            double aLeft = GetLeftOrZero(akadalycucc);
            double aTop = GetTopOrZero(akadalycucc);
            double aWidth = akadalycucc.Width;
            double aHeight = akadalycucc.Height;

            if (bTop + bHeight - 10 >= aTop && bTop + bHeight - 10 <= aTop + aHeight)
            {
                if (bLeft + bWidth - 20 >= aLeft && bLeft + bWidth <= aLeft + aWidth)
                {
                    return merre.jobbra;
                }
                if (bLeft + bWidth - 40 <= aLeft + aWidth && bLeft >= aLeft)
                {
                    return merre.balra;
                }
            }
            else if (bLeft + bWidth - 10 >= aLeft && bLeft + bWidth - 50 <= aLeft + aWidth)
            {
                if (bTop + bHeight >= aTop && bTop + bHeight <= aTop + aHeight)
                {
                    return merre.le;
                }
                if (bTop + bHeight - 20 <= aTop + aHeight && bTop >= aTop)
                {
                    return merre.fel;
                }
            }
        }

        return merre.sehova;
    }

    private void MainView_KeyUp(object? sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.W:
                _fel = false;
                BeallitBobbyKepet("images/bobby_hatra.png");
                break;
            case Key.S:
                _le = false;
                BeallitBobbyKepet("images/bobby_elore.png");
                break;
            case Key.A:
                _bal = false;
                BeallitBobbyKepet("images/bobby_balra.png");
                break;
            case Key.D:
                _jobb = false;
                BeallitBobbyKepet("images/bobby_jobbra.png");
                break;
        }

        if (!_bal && !_jobb && !_fel && !_le)
        {
            _playerAnimation.Stop();
        }
    }

    private void MainView_KeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.W:
                _fel = true;
                break;
            case Key.S:
                _le = true;
                break;
            case Key.A:
                _bal = true;
                break;
            case Key.D:
                _jobb = true;
                break;
            case Key.Space:
                _ugrasIgazE = true;
                if (!_ugrasAnimationXd.IsEnabled)
                {
                    _szamlalo = 0;
                    _ugrasAnimationXd.Start();
                }
                break;
        }

        if (_bal || _jobb || _fel || _le)
        {
            if (!_playerAnimation.IsEnabled)
            {
                _playerAnimation.Start();
            }
        }
    }
}