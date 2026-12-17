# Portfolio restyle: Zion's own look

Status: approved by Zion on 2026-12-17 (decisions below settled). Nothing below is built yet; the live site still has the old paper-and-orange look.

## Intent and the why
The current UI (typewriter font, cream paper cards, orange accent, hand-drawn squiggle, rubber-stamp buttons, "admit one" tickets, bouncy pop/shake motion) reads as a generic template and, in Zion's words, as clearly made by an AI. He wants a look that is recognisably his, drawn from his own work: the Babilanur identity (black ink, one yellow drop), his Chet Baker game font, and the materials he likes (grainy black, grainy pearl white).

## Goals
- Every panel, label, button, menu and the code box share one new look.
- The look comes from Zion's own material: Babilanur colors and logo, Amatic SC from his Chet Baker game.
- The fortune machine becomes a real-feeling 3D object in his palette, in the shape of the classic slot machine he showed (arched top with bulbs, sign band, framed reel window, three buttons on a ledge, sloped lower panel with stars, coin tray, side lever).
- The 3D workshop room is left exactly as it is; the grain lives only in the black UI surfaces.

## Non-goals
- No change to the workshop's 3D models, layout, navigation or content structure.
- No redrawn alphabet in the Babilanur logo lettering (see Open items).

## Anti-goals (failure even if it works)
- Anything that still looks like paper, stamps, tickets, typewriter text or hand-drawn squiggles.
- Heavy decoration. Calm and restrained is the point (straight lines, fades, grain).
- A readability loss: body text must stay easy to read on the dark surface.

## Decided look
| Element | Decision |
|---|---|
| Surface | Darkest walnut/near-black with fine film-noise grain **baked into the black surfaces only** (panels, cards, buttons), **no vertical wood stripes**. No grain layer over the whole screen or the 3D room (Zion, 2026-12-17) |
| Text colors | Ink-cream `#EFE9DC` for titles and body |
| Second color | Babilanur yellow `#F8D23B`: buttons, active/selected states, key highlights |
| Lines and frames | Brass `#C4A165`: thin straight dividers that fade out at both ends; no squiggles or hand-drawn marks |
| Title and sub headline | Amatic SC (the Chet Baker font). Title cream and large; **sub headline smaller, in yellow with a gradient** (yellow `#F8D23B` fading, not a flat fill) |
| Body text | Work Sans (already in the project), cream on the dark surface |
| Motion | Fades only (panels, images, messages). Remove pop-in bounce, the wrong-code shake and stamp-press feel. A wrong code fades in a short message |
| Logo | The Babilanur logo (cream, with its yellow drop kept) **only on the intro screen**, not on panels and not in About |
| Workshop room | Unchanged: no grain over the room |
| Buttons | **Every UI button is a black grainy body with text on it.** Hover/press shows a thin yellow line; no yellow slabs or outlines at rest |
| Icons | No orange anywhere: the lightning bolt and the reel icons are recolored (dark paper ink to cream, orange to yellow) |

## Fortune machine
- Real-time 3D in Unity: modelled and textured in Blender, shown inside the panel through a second camera and a render texture; reels rotate, the lever pulls, bulbs along the arch and the window glow warm yellow on three of a kind.
- Colors: grainy black, grainy pearl white, yellow (not walnut and brass). Our own marks replace the reference's text and symbols.
- Baked lighting (textures from Blender) with live emission for the glow, to keep the WebGL build light.
- Opens in a window over the game (not a camera zoom into the room).

## Approaches considered
1. **Restyle through the existing skin (chosen).** The UI already reads colors, fonts and sprites from `UISkin` (a ScriptableObject built from `UI_Workshop.psd`). Replace the sprite set with generated dark-grain panels, brass lines and yellow buttons; change the color tokens and fonts; then fix the few scripts that hard-code colors or motion. Least risk, keeps all behavior.
2. **Rebuild the UI in UI Toolkit.** A cleaner long-term base, but it rewrites every panel and is much more work for the same look.
3. **Patch each script by hand.** Fast for one panel, but the style would drift between screens.

## Constraints
- Unity 6000.6, URP, WebGL; the build must stay light (currently about 82 MB).
- Fonts must be free to ship (Amatic SC and Work Sans are OFL).
- Never regenerate `Workshop.unity`; no change to the Moon Active test material; no Coco Code course projects; the CV must not reveal there are two versions.
- Publishing or pushing needs Zion's OK each time.

## Decisions settled with Zion
1. Logo: only on the intro screen.
2. Sub headline: yellow, as a gradient. Because it is now yellow, yellow no longer means "pressable" alone: buttons stay solid yellow, active chips keep a yellow outline, and the sub headline's gradient fades out so it never looks like a control.
3. Fortune machine: as close as possible to the reference picture Zion uploaded (arch with bulbs, sign band, framed reel window, three buttons on a ledge, sloped lower panel with stars, coin tray, side lever), in grainy black, grainy pearl and yellow.

## Still open
- Titles in the Babilanur lettering are not available (the logo has only some of the letters). If Zion draws the five station titles later, they replace the Amatic titles without layout changes.
- The fortune machine draft still needs a pass (readable reels, flat sun band, stronger grain) and Zion's OK before it is built into the site.

## Left to the builder
- Tooling to generate the new skin sprites (dark grain panel with 9-slice border, brass fading line, yellow button states, chips) and import them into `UISkin`.
- Importing Amatic SC as a TextMeshPro font asset and setting it as the title/label font.
- Grain baked into the surface sprites (large enough that stretching does not blur it).
- Replacing Pop/Shake/stamp coroutines with one shared fade helper.
- Checking contrast (cream on near-black, brass sub headline) on the real build.
