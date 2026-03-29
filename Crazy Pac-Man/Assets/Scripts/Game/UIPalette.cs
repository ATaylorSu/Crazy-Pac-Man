using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Central palette for Crazy Pac-Man greybox UI + 3D accents.
/// Hex values are documented for mood boards / style tiles (PROG2001).
/// </summary>
public static class UIPalette
{
    // ── Brand & UI (mood board: 5 swatches) ─────────────────────────────
    /// <summary>Deep navy — menu header, nav bar background. #12182A</summary>
    public static readonly Color ArcadeNavy = new Color(0.071f, 0.094f, 0.165f, 1f);

    /// <summary>Warm gold — coin accent, secondary highlights. #FFD129</summary>
    public static readonly Color ArcadeGold = new Color(1f, 0.82f, 0.16f, 1f);

    /// <summary>Electric cyan — hover, links, pause title accent. #33D9EB</summary>
    public static readonly Color MazeCyan = new Color(0.2f, 0.85f, 0.92f, 1f);

    /// <summary>Muted purple — panel borders / tertiary. #5C4D8C</summary>
    public static readonly Color PanelPlum = new Color(0.36f, 0.30f, 0.55f, 1f);

    /// <summary>Soft cream — readable body text on dark. #F4F1E8</summary>
    public static readonly Color TextCream = new Color(0.96f, 0.95f, 0.91f, 1f);

    // ── Screen backgrounds ─────────────────────────────────────────────────
    /// <summary>Menu camera clear colour. #0A0F1F</summary>
    public static readonly Color MenuBackdrop = new Color(0.039f, 0.059f, 0.122f, 1f);

    /// <summary>Pause / end-screen dim overlay (alpha). #000000B8</summary>
    public static Color PauseOverlay => new Color(0f, 0f, 0f, 0.72f);

    /// <summary>Victory / game-over full-screen dim. #000000A6</summary>
    public static Color EndScreenDim => new Color(0f, 0f, 0f, 0.65f);

    // ── 3D gameplay (match mood board “world” samples) ─────────────────────
    public static readonly Color PlayerSphere = new Color(0.92f, 0.18f, 0.14f, 1f);   // #EB2E24
    public static readonly Color CoinSphere     = new Color(1f, 0.88f, 0.12f, 1f);   // #FFE01F
    public static readonly Color GoalMarker     = new Color(0.1f, 0.85f, 0.35f, 0.55f);
    public static readonly Color EnemySphere    = new Color(0.95f, 0.12f, 0.1f, 1f); // #F21F1A
    public static readonly Color ArenaFloor     = new Color(0.48f, 0.48f, 0.52f, 1f);
    public static readonly Color ArenaWall      = new Color(0.88f, 0.88f, 0.92f, 1f);

    // ── HUD ───────────────────────────────────────────────────────────────
    public static Color HudPanelBackground => new Color(0.05f, 0.06f, 0.10f, 0.82f);
    public static Color HudCoinText        => ArcadeGold;

    // ── End-screen buttons ─────────────────────────────────────────────────
    public static readonly Color ButtonTryAgain = new Color(0.22f, 0.52f, 0.38f, 1f); // #388569
    public static readonly Color ButtonHome     = new Color(0.52f, 0.30f, 0.22f, 1f);   // #854D38

    /// <summary>Primary action buttons (Play, pause menu actions).</summary>
    public static ColorBlock PrimaryButtonColors()
    {
        var cb = ColorBlock.defaultColorBlock;
        cb.normalColor     = new Color(0.14f, 0.38f, 0.58f, 1f);  // #246694
        cb.highlightedColor = MazeCyan;
        cb.pressedColor    = new Color(0.09f, 0.24f, 0.40f, 1f);
        cb.selectedColor   = cb.highlightedColor;
        cb.disabledColor   = new Color(0.35f, 0.35f, 0.35f, 0.45f);
        cb.colorMultiplier = 1f;
        cb.fadeDuration    = 0.1f;
        return cb;
    }
}
