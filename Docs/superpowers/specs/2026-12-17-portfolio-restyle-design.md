# Portfolio restyle: Zion's own look

Status: draft for approval. Nothing below is built yet; the live site still has the old paper-and-orange look.

## Intent and the why
The current UI (typewriter font, cream paper cards, orange accent, hand-drawn squiggle, rubber-stamp buttons, "admit one" tickets, bouncy pop/shake motion) reads as a generic template and, in Zion's words, as clearly made by an AI. He wants a look that is recognisably his, drawn from his own work: the Babilanur identity (black ink, one yellow drop), his Chet Baker game font, and the materials he likes (grainy black, grainy pearl white).

## Goals
- Every panel, label, button, menu and the code box share one new look.
- The look comes from Zion's own material: Babilanur colors and logo, Amatic SC from his Chet Baker game.
- The fortune machine becomes a real-feeling 3D object in his palette, in the shape of the classic slot machine he showed (arched top with bulbs, sign band, framed reel window, three buttons on a ledge, sloped lower panel with stars, coin tray, side lever).
- The 3D workshop room keeps its models and lighting; it only gets a fine film grain so it sits in the same world as the UI.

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
| Surface | Darkest walnut/near-black with fine film-noise grain (a light noise layer), **no vertical wood stripes** |
| Text colors | Ink-cream `#EFE9DC` for titles and body |
| Second color | Babilanur yellow `#F8D23B`: buttons, active/selected states, key highlights |
| Lines and frames | Brass `#C4A165`: thin straight dividers that fade out at both ends; no squiggles or hand-drawn marks |
| Title and sub headline | Amatic SC (the Chet Baker font). Title cream and large; sub headline smaller |
| Body text | Work Sans (already in the project), cream on the dark surface |
| Motion | Fades only (panels, images, messages). Remove pop-in bounce, the wrong-code shake and stamp-press feel. A wrong code fades in a short message |
| Logo | The Babilanur logo (cream, with its yellow drop kept) on the intro screen and About |
| Workshop room | Same model and lighting, plus a fine grain pass |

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

## Open items for Zion
1. Logo on every panel (A) or only on the intro and About (B). Recommendation: B.
2. Sub headline color: brass (recommended, keeps yellow for "pressable") or yellow.
3. Fortune machine: the draft render has a wrong reel look and a flat sun band; the final model still needs one more pass and his OK.
4. Titles in the Babilanur lettering: not available (the logo has only some letters). If he draws the five station titles later, they replace the Amatic titles without layout changes.

## Left to the builder
- Tooling to generate the new skin sprites (dark grain panel with 9-slice border, brass fading line, yellow button states, chips) and import them into `UISkin`.
- Importing Amatic SC as a TextMeshPro font asset and setting it as the title/label font.
- A grain overlay for the room and the UI (one full-screen layer).
- Replacing Pop/Shake/stamp coroutines with one shared fade helper.
- Checking contrast (cream on near-black, brass sub headline) on the real build.
