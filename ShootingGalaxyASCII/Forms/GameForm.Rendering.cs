using System.Drawing.Text;
using ShootingGalaxy.Entities;

namespace ShootingGalaxy.Forms;

/// <summary>
/// 화면 그리기: 모든 그래픽을 문자(ASCII 아트)로 표현한다.
/// 검은 배경 위에 별 문자가 끝없이 흘러내리고, 기체·적·탄·폭발도 모두 글자로 그린다.
/// </summary>
public partial class GameForm
{
    // ---------- 문자 스프라이트 ----------
    static readonly string[] PlayerArt =
    {
        "  A  ",
        " /^\\ ",
        "/|o|\\",
        "^/ \\^",
    };

    static readonly string[] SwayArt =
    {
        "/\\(oo)/\\",
        "  \\vv/  ",
    };

    static readonly string[] SpreadArt =
    {
        "\\=V=/",
        " \\|/ ",
    };

    static readonly string[] CurveArt = { ">(o)<" };

    static readonly string[] TurretArtA = { " .-. ", "(-@-)", " '-' " };
    static readonly string[] TurretArtB = { " .-. ", "(\\@/)", " '-' " };

    static readonly string[] BossArt =
    {
        "  __/\\____/\\__  ",
        " /=|  (@@)  |=\\ ",
        "<==|=<####>=|==>",
        " \\_/\\  vv  /\\_/ ",
        "     \\/  \\/     ",
    };

    static readonly string[] MoonArt =
    {
        "   _.--._  ",
        "  /  .-'   ",
        " |  (      ",
        " |   '.    ",
        "  \\    '-._",
        "   '-.___.'",
    };

    static readonly string[] TitleArt =
    {
        "+=================================+",
        "|                                 |",
        "|    S  H  O  O  T  I  N  G       |",
        "|          G  A  L  A  X  Y       |",
        "|                                 |",
        "+=================================+",
    };

    static readonly char[] SparkChars = { '*', '+', 'x', '.', '\'', '`' };

    readonly Font monoFont = new("Consolas", 10, FontStyle.Bold);
    float charW, lineH;

    // ---------- 색상 ----------
    static readonly Color PlayerColor = Color.FromArgb(120, 220, 255);
    static readonly Color SwayColor = Color.FromArgb(255, 110, 120);
    static readonly Color SpreadColor = Color.FromArgb(255, 170, 60);
    static readonly Color CurveColor = Color.FromArgb(80, 230, 170);
    static readonly Color TurretColor = Color.FromArgb(200, 140, 255);
    static readonly Color HudColor = Color.FromArgb(230, 230, 230);

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        g.Clear(Color.Black);
        if (charW == 0) MeasureFont(g);

        DrawBackground(g);

        if (state == State.Title) { DrawTitle(g); return; }

        foreach (var en in enemies) DrawEnemy(g, en);
        if (boss != null) DrawBoss(g, boss);
        foreach (var b in bullets) DrawBullet(g, b);
        if (state == State.Playing && (invincible == 0 || frame / 4 % 2 == 0)) DrawSprite(g, PlayerArt, px, py, PlayerColor);
        if (state == State.Playing) DrawFlame(g, px, py + lineH * 2);
        foreach (var p in particles)
        {
            char c = SparkChars[(int)((1 - p.Life) * SparkChars.Length) % SparkChars.Length];
            DrawChar(g, c, p.X, p.Y, Color.FromArgb((int)(p.Life * 255), p.Color));
        }

        DrawHud(g);

        if (state == State.Playing && phase == Phase.Warning && frame / 15 % 2 == 0)
        {
            DrawCenteredMono(g, "!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!", Color.Red, H / 2f - 40);
            DrawCentered(g, "W A R N I N G", titleFont, Color.Red, H / 2f - 22);
            DrawCenteredMono(g, "!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!", Color.Red, H / 2f + 26);
        }
        if (state == State.Playing && bannerTimer > 0 && phase != Phase.Warning)
            DrawCentered(g, banner, subFont, helpColor, H / 2f - 10);

        if (state == State.GameOver)
        {
            DrawCenteredMono(g, "+-------------------------------+", Color.Gray, H / 2f - 60);
            DrawCentered(g, "G A M E   O V E R", titleFont, Color.OrangeRed, H / 2f - 40);
            DrawCentered(g, $"FINAL SCORE {score}  (STAGE {stage})", subFont, helpColor, H / 2f + 5);
            DrawCentered(g, "PRESS ENTER TO RETRY", subFont, Color.White, H / 2f + 30);
            DrawCenteredMono(g, "+-------------------------------+", Color.Gray, H / 2f + 55);
        }

        if (state == State.Clear)
        {
            // 별 테두리와 글자 색이 번갈아 반짝인다.
            bool blink = frame / 15 % 2 == 0;
            string border = blink ? "*  .  *  .  *  .  *  .  *  .  *  .  *" : ".  *  .  *  .  *  .  *  .  *  .  *  .";
            DrawCenteredMono(g, border, helpColor, H / 2f - 70);
            DrawCentered(g, "G A M E  C L E A R !", titleFont, blink ? Color.Gold : Color.White, H / 2f - 45);
            DrawCentered(g, $"FINAL SCORE {score}", subFont, Color.FromArgb(120, 220, 255), H / 2f + 5);
            DrawCentered(g, "PRESS ENTER TO PLAY AGAIN", subFont, Color.White, H / 2f + 30);
            DrawCenteredMono(g, border, helpColor, H / 2f + 60);
        }
    }

    void MeasureFont(Graphics g)
    {
        // 고정폭 글꼴의 한 글자 폭: 긴 문자열을 재서 평균을 낸다.
        var size = g.MeasureString(new string('M', 20), monoFont, PointF.Empty, StringFormat.GenericTypographic);
        charW = size.Width / 20;
        lineH = monoFont.GetHeight(g);
    }

    // ---------- 배경 ----------
    void DrawBackground(Graphics g)
    {
        // 달은 프레임 수만으로 위치가 정해져 천천히 내려오고, 화면을 벗어나면 다시 위에서 나타난다.
        float moonY = frame * 0.25f % (H + 140) - 120;
        DrawSprite(g, MoonArt, 340, moonY, Color.FromArgb(150, 240, 230, 180));

        foreach (var s in stars)
        {
            // 빠른 별은 긴 줄(|), 중간은 +, 느린 별은 점으로 그려 깊이감을 준다.
            char c = s.Speed > 4.5f ? '|' : s.Speed > 3f ? ':' : s.Speed > 1.8f ? '+' : '.';
            DrawChar(g, c, s.X, s.Y, s.Color);
        }
    }

    // ---------- 문자 그리기 도우미 ----------
    void DrawSprite(Graphics g, string[] art, float cx, float cy, Color color)
    {
        using var br = new SolidBrush(color);
        float top = cy - art.Length * lineH / 2;
        for (int i = 0; i < art.Length; i++)
        {
            float left = cx - art[i].Length * charW / 2;
            g.DrawString(art[i], monoFont, br, left, top + i * lineH, StringFormat.GenericTypographic);
        }
    }

    void DrawChar(Graphics g, char c, float cx, float cy, Color color)
    {
        using var br = new SolidBrush(color);
        g.DrawString(c.ToString(), monoFont, br, cx - charW / 2, cy - lineH / 2, StringFormat.GenericTypographic);
    }

    void DrawFlame(Graphics g, float x, float y)
    {
        string f = (frame / 3 % 3) switch { 0 => "'", 1 => "\"", _ => "*" };
        DrawChar(g, f[0], x, y + 4, Color.FromArgb(255, 200, 80));
    }

    void DrawCenteredMono(Graphics g, string text, Color color, float y)
    {
        using var br = new SolidBrush(color);
        g.DrawString(text, monoFont, br, (W - text.Length * charW) / 2, y, StringFormat.GenericTypographic);
    }

    void DrawCentered(Graphics g, string text, Font font, Color color, float y)
    {
        var size = g.MeasureString(text, font, PointF.Empty, StringFormat.GenericTypographic);
        using var br = new SolidBrush(color);
        g.DrawString(text, font, br, (W - size.Width) / 2, y, StringFormat.GenericTypographic);
    }

    // ---------- 화면 구성 ----------
    void DrawTitle(Graphics g)
    {
        for (int i = 0; i < TitleArt.Length; i++)
        {
            var color = i is 2 ? Color.White : i is 3 ? helpColor : Color.FromArgb(90, 160, 255);
            DrawCenteredMono(g, TitleArt[i], color, 130 + i * lineH);
        }
        DrawSprite(g, PlayerArt, W / 2f, 300, PlayerColor);
        DrawFlame(g, W / 2f, 300 + lineH * 2);
        DrawSprite(g, SwayArt, 110, 250 + (float)Math.Sin(frame * 0.05) * 6, SwayColor);
        DrawSprite(g, SpreadArt, 340, 240 + (float)Math.Sin(frame * 0.05 + 1) * 6, SpreadColor);
        if (frame / 30 % 2 == 0) DrawCenteredMono(g, "> PRESS ENTER TO START <", Color.White, 390);
        DrawHelp(g);
    }

    void DrawHud(Graphics g)
    {
        using var white = new SolidBrush(HudColor);
        g.DrawString("SCORE", hudFont, white, 8, 16);
        g.DrawString(score.ToString("D6"), hudFont, white, 120, 16);
        g.DrawString("LIFE", hudFont, white, 262, 16);
        using (var red = new SolidBrush(Color.FromArgb(255, 60, 80)))
            g.DrawString(string.Concat(Enumerable.Repeat("<3", life)), hudFont, red, 320, 16);
        g.DrawString($"STAGE {stage}", smallFont, white, 10, 46);

        if (boss != null)
        {
            // 보스 체력 바도 문자로: [##########------]
            const int cells = 30;
            int filled = (int)Math.Ceiling(cells * (double)boss.Hp / boss.MaxHp);
            Color fill = boss.Pattern switch { 0 => Color.LimeGreen, 1 => Color.Orange, _ => Color.Red };
            using var lbl = new SolidBrush(Color.OrangeRed);
            using var bar = new SolidBrush(fill);
            using var empty = new SolidBrush(Color.FromArgb(70, 70, 70));
            float x = 110, y = 46;
            g.DrawString("BOSS", smallFont, lbl, x - 42, y);
            g.DrawString("[" + new string('#', filled), monoFont, bar, x, y, StringFormat.GenericTypographic);
            g.DrawString(new string('-', cells - filled) + "]", monoFont, empty, x + (filled + 1) * charW, y, StringFormat.GenericTypographic);
        }
        DrawHelp(g);
    }

    void DrawHelp(Graphics g) =>
        DrawCentered(g, "MOVE:←→↑↓  ATTACK:SPACE  MAIN:R  EXIT:Q", helpFont, helpColor, H - 22);

    void DrawBullet(Graphics g, Bullet b)
    {
        if (b.Enemy) DrawChar(g, 'o', b.X, b.Y, b.Color);
        else DrawChar(g, '|', b.X, b.Y, Color.FromArgb(90, 200, 255));
    }

    void DrawEnemy(Graphics g, Enemy e)
    {
        switch (e.Type)
        {
            case EnemyType.Sway:
                // 날갯짓: 프레임에 따라 날개 문자를 바꾼다.
                var art = (frame / 8 + (int)(e.Phase * 10)) % 2 == 0 ? SwayArt : new[] { "\\/(oo)\\/", "  \\vv/  " };
                DrawSprite(g, art, e.X, e.Y, SwayColor);
                break;
            case EnemyType.Spread: DrawSprite(g, SpreadArt, e.X, e.Y, SpreadColor); break;
            case EnemyType.Curve: DrawSprite(g, CurveArt, e.X, e.Y, CurveColor); break;
            case EnemyType.Turret: DrawSprite(g, frame / 10 % 2 == 0 ? TurretArtA : TurretArtB, e.X, e.Y, TurretColor); break;
        }
    }

    void DrawBoss(Graphics g, Boss b)
    {
        Color c = b.Flash > 0 ? Color.White : b.Pattern switch
        {
            0 => Color.FromArgb(220, 120, 200),
            1 => Color.FromArgb(255, 150, 60),
            _ => Color.FromArgb(255, 50, 60)
        };
        DrawSprite(g, BossArt, b.X, b.Y, c);
        // 분노 단계에서는 눈이 깜빡인다.
        if (b.Pattern == 2 && frame / 6 % 2 == 0) DrawSprite(g, new[] { "(XX)" }, b.X, b.Y - lineH, Color.Yellow);
    }
}
