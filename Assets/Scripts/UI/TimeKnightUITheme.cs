using UnityEngine;

/// <summary>
/// Centralized Dark Clockpunk visual design tokens for Time Knight UI.
/// Matches MainMenu.unity (#12151F slate, #F0B24A burnished brass, #F4F1EA ivory)
/// and the Time Knight Art Bible.
/// </summary>
public static class TimeKnightUITheme
{
    // Surface colors
    public static readonly Color PanelDark = new Color32(18, 21, 31, 244);        // #12151FF4
    public static readonly Color PanelCard = new Color32(26, 31, 44, 236);        // #1A1F2CEC
    public static readonly Color PanelTrack = new Color32(11, 13, 20, 245);       // #0B0D14F5
    public static readonly Color Scrim = new Color32(8, 10, 16, 208);             // #080A10D0

    // Accent & borders
    public static readonly Color BrassGold = new Color32(240, 178, 74, 255);      // #F0B24A
    public static readonly Color BrassBright = new Color32(255, 216, 128, 255);   // #FFD880
    public static readonly Color BrassDim = new Color32(132, 98, 44, 220);        // #84622CDC
    public static readonly Color RustOrange = new Color32(217, 119, 6, 255);      // #D97706
    public static readonly Color NeonViolet = new Color32(232, 121, 249, 255);    // #E879F9

    // Semantic gameplay gauges
    public static readonly Color HealthFill = new Color32(214, 62, 56, 255);      // #D63E38
    public static readonly Color HealthLow = new Color32(248, 113, 113, 255);     // #F87171
    public static readonly Color HealthDelay = new Color32(245, 174, 58, 230);    // #F5AE3AE6
    public static readonly Color EnergyFill = new Color32(56, 189, 248, 255);     // #38BDF8
    public static readonly Color BossFill = new Color32(185, 28, 28, 255);        // #B91C1C
    public static readonly Color BossDelay = new Color32(245, 158, 11, 230);      // #F59E0BE6

    // Text hierarchy
    public static readonly Color TextPrimary = new Color32(244, 241, 234, 255);   // #F4F1EA
    public static readonly Color TextSecondary = new Color32(166, 176, 195, 255); // #A6B0C3
    public static readonly Color TextMuted = new Color32(104, 116, 138, 255);     // #68748A
    public static readonly Color TextOnGold = new Color32(18, 20, 28, 255);       // #12141C

    // Key & icon states
    public static readonly Color KeyLockedTint = new Color32(72, 82, 100, 155);
    public static readonly Color KeyUnlockedTint = new Color32(255, 255, 255, 255);
    public static readonly Color SlotLockedBg = new Color32(20, 24, 34, 224);
    public static readonly Color SlotUnlockedBg = new Color32(82, 58, 24, 248);

    // Button ColorBlocks
    public static UnityEngine.UI.ColorBlock CreateGoldButtonColors()
    {
        return new UnityEngine.UI.ColorBlock
        {
            normalColor = BrassGold,
            highlightedColor = BrassBright,
            pressedColor = new Color32(198, 138, 42, 255),
            selectedColor = BrassBright,
            disabledColor = new Color32(90, 82, 68, 160),
            colorMultiplier = 1f,
            fadeDuration = 0.12f
        };
    }

    public static UnityEngine.UI.ColorBlock CreateSlateButtonColors()
    {
        return new UnityEngine.UI.ColorBlock
        {
            normalColor = new Color32(34, 41, 58, 245),
            highlightedColor = new Color32(54, 65, 92, 255),
            pressedColor = new Color32(24, 29, 42, 255),
            selectedColor = new Color32(62, 74, 104, 255),
            disabledColor = new Color32(24, 28, 38, 140),
            colorMultiplier = 1f,
            fadeDuration = 0.12f
        };
    }

    public static UnityEngine.UI.ColorBlock CreateDangerButtonColors()
    {
        return new UnityEngine.UI.ColorBlock
        {
            normalColor = new Color32(76, 30, 34, 245),
            highlightedColor = new Color32(120, 42, 48, 255),
            pressedColor = new Color32(54, 20, 24, 255),
            selectedColor = new Color32(128, 46, 52, 255),
            disabledColor = new Color32(42, 26, 28, 140),
            colorMultiplier = 1f,
            fadeDuration = 0.12f
        };
    }

    // Type scale (1920x1080 reference)
    public const float FontCaption = 14f;
    public const float FontBody = 18f;
    public const float FontLabel = 22f;
    public const float FontHeading = 30f;
    public const float FontDisplay = 42f;
}
