# Portfolio Restyle (Skin) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Give the whole portfolio UI Zion's new look (dark grain surface, cream text, Amatic SC titles with a yellow-gradient sub headline, brass fading lines, yellow buttons, fade-only motion, film grain over everything, logo on the intro only).

**Architecture:** The UI already draws from one `UISkin` asset (color tokens, fonts, sprites by name). Replace the sprite set with generated sprites, change the tokens and fonts, then fix the scripts that hard-code paper-era colors, shadows or bounce/shake motion. The 3D fortune machine is a separate plan; its current 2D screen stays as it is until then.

**Tech Stack:** Unity 6000.6 (URP, WebGL), uGUI + TextMeshPro, C# editor tools run in batch mode.

**Spec:** `Docs/superpowers/specs/2026-12-17-portfolio-restyle-design.md`

## Global Constraints

- Palette: dark surface `#0D0805` (panels) / `#17100B` (cards), cream `#EFE9DC` text, soft cream `#B9AD98`, yellow `#F8D23B`, brass `#C4A165`.
- Fonts: Amatic SC (titles, sub headlines, ticket titles, chips); Work Sans (all body and small labels). Courier Prime is no longer used. Both fonts are OFL.
- No squiggle, no stamp, no pop/bounce, no shake. Motion is fades only, driven by `Time.unscaledDeltaTime`.
- Logo only on the intro screen.
- Never regenerate `Workshop.unity`; never edit the 3D room models or lighting.
- Build run: `"/c/Program Files/Unity/Hub/Editor/6000.6.0f1/Editor/Unity.exe" -batchmode -nographics -projectPath "E:\games\PortfolioGame" -executeMethod <Method> -quit -logFile <log>`; check `Temp/UnityLockfile` first. Full build: `Portfolio.EditorTools.WebBuild.BuildCli` (no `-quit`).
- Pushing or publishing needs Zion's OK each time.

## Review Focus

1. A sprite name a script asks for but the new skin lacks (`skin.Get` returns null and that element falls back to the old flat look): the builder must log any missing name.
2. Characters Amatic SC lacks (`→`, `·`, `&`, `’`) show as boxes: Amatic needs Work Sans as a TMP fallback.
3. The grain overlay blocking clicks, or not covering the screen after a resize: it must not raycast and must stretch to the canvas.
4. Fades that never finish when time is paused (panels use unscaled time): every fade uses `unscaledDeltaTime` and ends at exactly alpha 1 / 0.
5. Wrong-code feedback disappearing with the shake removed: the message must still appear and the box must stay usable.

---

### Task 1: Fonts, tokens and the sprite-name contract

**Files:**
- Modify: `Assets/_Portfolio/Scripts/UI/UISkin.cs`, `Assets/_Portfolio/Editor/PortfolioFonts.cs`
- Create: `Assets/_Portfolio/Art/Fonts/AmaticSC-Bold.ttf` (copy from `E:\games\ChatBakerHiddenObject\Assets\Fonts\AmaticSC-Bold.ttf`, plus an OFL note), `Assets/_Portfolio/Art/Fonts/AmaticSC-Bold SDF.asset`
- Modify: `Assets/_Portfolio/Resources/UISkin.asset` (through the tool, not by hand)

**Interfaces:**
- Produces: `UISkin.title` and `UISkin.body` (`TMP_FontAsset`); `UISkin.brass` and `UISkin.yellow` (`Color`); `UISkin.Default.RequiredSprites` (`static readonly string[]`) listing the 13 names: `BG_Paper, BG_Card, Btn_Close_Normal, Btn_Close_Hover, Logo_Stroke, Underline_Stroke, Stamp_Normal, Stamp_Inked, Ticket_Shadow, Ticket_Play_Normal, Ticket_Play_Pressed, Perforation, Art_Area`.
- Token values (same field names, new colors): `paper #0D0805`, `paperEdge #241812`, `card #17100B`, `ink #EFE9DC` (now the light text color), `inkSoft #B9AD98`, `accent #F8D23B`, `brass #C4A165`.

- [ ] **Step 1:** Add the four fields and `RequiredSprites` to `UISkin`; keep `typewriter` and `label` serialized but unused (no asset break).
- [ ] **Step 2:** In `PortfolioFonts`, add an editor method `SetUpRestyleFonts()` that imports the Amatic TTF as a TMP SDF asset, sets its fallback list to `[Work Sans SDF]`, and assigns `UISkin.title = Amatic`, `UISkin.body = Work Sans`, and the new token values.
- [ ] **Step 3:** Run `Portfolio.EditorTools.PortfolioFonts.SetUpRestyleFonts` in batch mode. Expected log: no `error CS`; `UISkin.asset` contains `brass:` and both font GUIDs.
- [ ] **Step 4:** Commit (`git add` the font files, `UISkin.cs`, `PortfolioFonts.cs`, `UISkin.asset`).

### Task 2: Generated skin sprites

**Files:**
- Create: `Assets/_Portfolio/Editor/RestyleSkinBuilder.cs`, `Assets/_Portfolio/Art/UI/Restyle/*.png` (generated)
- Modify: `Assets/_Portfolio/Resources/UISkin.asset` (its `sprites` list)

**Interfaces:**
- Consumes: `UISkin.RequiredSprites`, `UISkin.SetSprites(List<Sprite>)`, `UISkin.paper/card/ink/accent/brass` from Task 1.
- Produces: `public static void RestyleSkinBuilder.Build()` (menu `Portfolio/UI/Build Restyle Skin`) that writes one PNG per required name (sprite name = file name without extension) and fills the skin.

- [ ] **Step 1:** Implement `Build()`; one helper `static Texture2D Grain(int size, Color baseColor, float amount)` (fine mono noise, seamless). Names and looks: `BG_Paper` 256² dark grain, 9-slice friendly (flat edge, no border art); `BG_Card` 256² slightly lighter grain; `Underline_Stroke` 512×4, brass with horizontal alpha fade (0 → 1 at 18% → 1 at 55% → 0); `Stamp_Normal` / `Stamp_Inked` solid yellow `#F8D23B` / a 10% darker yellow, 64² with a 1px lighter top edge; `Ticket_Play_Normal` yellow outline pill on transparent, `Ticket_Play_Pressed` filled yellow; `Btn_Close_Normal` / `Btn_Close_Hover` a thin straight cream X (hover: yellow); `Art_Area` darker inset; `Ticket_Shadow` soft black radial; `Logo_Stroke` and `Perforation` fully transparent 4×4 (they are the squiggle and the paper perforation).
- [ ] **Step 2:** After writing PNGs, import each as a Sprite (`TextureImporter`: Sprite, no compression, point filter off, `alphaIsTransparency`), call `UISkin.SetSprites`, then log every name in `RequiredSprites` that has no sprite.
- [ ] **Step 3:** Run `Portfolio.EditorTools.RestyleSkinBuilder.Build` in batch mode. Expected: log line `Restyle skin: 13/13 sprites`, no `missing` lines.
- [ ] **Step 4:** Commit.

### Task 3: Panels, titles and the sub headline gradient

**Files:**
- Modify: `Scripts/UI/StationPanel.cs`, `Scripts/UI/ProjectViewer.cs`, `Scripts/UI/QuickNav.cs`, `Scripts/UI/StampButton.cs`, `Scripts/UI/TicketCard.cs`, `Scripts/UI/HudSkin.cs`, `Scripts/World/PaperTag.cs`, `Scripts/NPC/HRDialog.cs`, `Scripts/Slot/VisitorSelect.cs`

**Interfaces:**
- Consumes: `UISkin.title/body/brass/accent`, the sprite names from Task 2.
- Produces: `public static void UISkin.ApplySubheadGradient(TMP_Text t)` — sets `t.enableVertexGradient = true` and `t.colorGradient = new VertexGradient(accent, accent, accent*0.55f with alpha 1, accent*0.55f with alpha 1)` (top yellow, bottom a deeper yellow, never transparent).

- [ ] **Step 1:** Station title and ticket/project titles use `skin.title`; the subtitle ("Experience & education") uses `skin.title` at about 40% of the title size and `ApplySubheadGradient`; all other text uses `skin.body`. Chips: Work Sans caps, outline yellow when active.
- [ ] **Step 2:** Drop-shadow `effectColor` in `StationPanel`, `QuickNav`, `ProjectViewer`, `StampButton` becomes black with alpha 0.45 (they were `skin.ink`, which is now cream). `ProjectViewer.Paper` and the pastel ticket tints in `TicketCard` become dark card tints derived from `skin.card`.
- [ ] **Step 3:** World labels (`PaperTag`) become `skin.paper` background with `skin.ink` text in `skin.title`; `HRDialog` and `VisitorSelect` panels follow the same tokens.
- [ ] **Step 4:** Compile check: Unity batch with only `-quit`. Expected: no `error CS`.
- [ ] **Step 5:** Commit.

### Task 4: Fade-only motion

**Files:**
- Create: `Scripts/UI/UIFade.cs`
- Modify: `Scripts/UI/StationPanel.cs`, `Scripts/UI/QuickNav.cs`, `Scripts/UI/TicketCard.cs`, `Scripts/UI/CvCodeEntry.cs`, `Scripts/UI/ProjectViewer.cs`

**Interfaces:**
- Produces: `public static class UIFade { public static IEnumerator In(CanvasGroup g, float seconds = 0.35f); public static IEnumerator Out(CanvasGroup g, float seconds = 0.25f); }` — both lerp `alpha` with `Time.unscaledDeltaTime` and end exactly at 1 / 0.
- Remove: `Pop`, `Shake` coroutines and `UIEase.OutBack` scale animations in the listed scripts (`UIEase.OutBack` may stay for `SlotMachineUI`).

- [ ] **Step 1:** Write an EditMode test `UIFadeTests.In_EndsAtOne_WhenTimeScaleIsZero` in `Assets/_Portfolio/Tests/Editor/` that sets `Time.timeScale = 0`, drives the coroutine manually and asserts `group.alpha == 1f`; and `Out_EndsAtZero`. Run it; expected FAIL (class missing).
- [ ] **Step 2:** Implement `UIFade`; run the tests; expected PASS.
- [ ] **Step 3:** Replace panel open/close, ticket deal, quick-nav list and project viewer transitions with `UIFade`; in `CvCodeEntry`, replace `Pop` with a fade-in of the download stamp and replace `Shake` with a fade-in of `message` (the message text stays set as today).
- [ ] **Step 4:** Compile check; commit.

### Task 5: Film grain over the room and the UI

**Files:**
- Create: `Scripts/UI/GrainOverlay.cs`

**Interfaces:**
- Produces: `GrainOverlay` with `[RuntimeInitializeOnLoadMethod(AfterSceneLoad)] static void Create()` that builds a `ScreenSpaceOverlay` canvas (`sortingOrder = short.MaxValue`) holding one full-stretch `RawImage` with a runtime-generated 256² mono noise texture (`wrapMode = Repeat`), tiled by `uvRect`, alpha 0.07, `raycastTarget = false`; the `uvRect` offset jumps to a random value 12 times a second.

- [ ] **Step 1:** Test `GrainOverlayTests.Overlay_DoesNotBlockRaycasts` (EditMode): create the overlay, assert the `RawImage.raycastTarget == false` and the canvas `renderMode == ScreenSpaceOverlay`. Expected FAIL first, PASS after implementing.
- [ ] **Step 2:** Implement; guard against creating a second overlay after a scene reload.
- [ ] **Step 3:** Commit.

### Task 6: Intro logo

**Files:**
- Create: `Assets/_Portfolio/Art/UI/Restyle/Babilanur_Logo.png`
- Modify: `Scripts/Slot/VisitorSelect.cs`

**Interfaces:**
- Produces: `Babilanur_Logo.png`: the cream-ink logo with its yellow drop (made from `G:\My Drive\BabilaNur\לוגו וקבצים נוספים\WEB\NAME\PNG\BABILANUR_AA_300dpi.png`: recolor the near-black ink to `#EFE9DC`, keep the yellow, crop to the lettering).

- [ ] **Step 1:** Generate and import the PNG as a Sprite (transparent background).
- [ ] **Step 2:** In `VisitorSelect`, show it above the headline "Discover what you need to know." (about 220 px wide); no other screen uses it. Check no other script references a logo image.
- [ ] **Step 3:** Commit.

### Task 7: Build and verify

- [ ] **Step 1:** Run the full build (`Portfolio.EditorTools.WebBuild.BuildCli`). Expected log: `WebGL build Succeeded`.
- [ ] **Step 2:** Serve `Builds/WebGL` locally with gzip headers for `.unityweb` and open it in the browser pane at 1600×900. Check on screen: intro (logo, grain), Stations menu, each station panel (Career locked box, Games, Projects), a project page, the CV code box with a wrong code (message fades in), and that arrows and "·" in labels render (not boxes).
- [ ] **Step 3:** Read body text on dark: cream on near-black, sub headline gradient, brass line. Adjust token values only if text is hard to read.
- [ ] **Step 4:** Update `CLAUDE.md` (the "UI skin" and "fonts" sections) to the new look and name `Portfolio/UI/Build Restyle Skin` as the way to rebuild the skin; commit. Ask Zion before pushing or publishing.

## Self-review notes
- Spec coverage: surface/tokens (T1-T2), fonts and sub headline gradient (T1, T3), brass fading line and yellow buttons (T2), fade-only motion (T4), grain (T5), logo on intro only (T6), room unchanged (no task touches it), fortune machine (separate plan).
- Names consistent across tasks: `UISkin.title/body/brass`, `RequiredSprites`, `RestyleSkinBuilder.Build`, `UIFade.In/Out`, `GrainOverlay`.
