using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Portfolio.EditorTools
{
    /// <summary>
    /// Portfolio → Content → Import Design Projects: turns the images in Content/Projects/Images/&lt;Key&gt;/ into sprites,
    /// creates one ProjectData per design project (text from myPortfoliomk3.ai) and lists them in 03_Projects.
    /// Never overwrites a project asset that already exists, so edits in the Inspector are safe; delete an asset to rebuild it.
    /// </summary>
    public static class DesignProjectsImport
    {
        const string Root = "Assets/_Portfolio/Content/Projects";
        const string Images = Root + "/Images";
        const string Stations = "Assets/_Portfolio/Content/Stations";
        const string StationPath = Stations + "/03_Projects.asset";
        const string ExamplePath = Root + "/Example_Project.asset";

        class Seed
        {
            public string key, title, tagline, category, context, tools, challenge, solution, process, explodedCaption;
            public Color accent;
            public (string label, string value)[] facts = { };
            public Dictionary<string, string> captions = new();
            public (string label, string url)[] links = { };
            /// <summary>The station asset (in Content/Stations) whose ticket list this project joins.</summary>
            public string station = "03_Projects";
        }

        static readonly Seed[] Seeds =
        {
            new Seed
            {
                key = "AlexaMic", title = "Arri Alexa Camera Mic",
                tagline = "A camera microphone that plugs straight into the ARRI ALEXA Mini's line-level input.",
                category = "Product design · Audio",
                accent = new Color32(107, 140, 174, 255),
                challenge = "ARRI released the ALEXA Mini camera with only a LINE level audio input, making it challenging to directly connect a microphone for in-camera sound. Additionally, an elegant physical connection was needed to integrate smoothly with the camera's accessories.",
                solution = "I developed a camera microphone with a built-in LINE level amplifier, allowing direct connection without external sound syncing. The microphone body was designed to screw directly onto the XLR plug, creating a unified, sleek appearance that blends seamlessly with the camera setup.",
                process = "To reduce production costs, I used ready-made components like the XLR plug. Since the product is intended for small production runs, 3D printing the ergonomic body saves on expensive injection moulds.\n\nTogether with an electronics engineer, we ensured uncompromising sound quality by selecting a wide-frequency-range microphone capsule and integrating a compact preamp. We also provided a set of cables for different ALEXA models, so power and audio both run through a single connector.",
                tools = "3D printing, custom PCB and preamp, ready-made XLR housing",
                facts = new[] { ("Parts", "3D-printed body, main PCB, XLR housing, camera mount"), ("Electronics", "With an electronics engineer") },
                explodedCaption = "3D-printed body, main PCB, ready-made XLR housing and camera mount",
            },
            new Seed
            {
                key = "GiantSimon", title = "Giant Simon",
                tagline = "A one-metre Simon Says game for monday.com's Purim party for employees' kids.",
                category = "Interactive installation", context = "monday.com, Purim party",
                accent = new Color32(123, 92, 198, 255),
                challenge = "MONDAY.COM held a Purim party for employees' children, aiming to create engaging and experiential games to entertain the kids throughout the event.",
                solution = "I designed a giant Simon Says game, one meter in diameter, with large touch-sensitive buttons. The buttons light up in vibrant colors to attract children and engage them in the game, challenging them to follow light patterns in an exciting and interactive way.",
                process = "The structure was crafted from laser-cut wooden layers to ensure precision and seamless assembly. The illuminated buttons were made from acrylic (Perspex), painted in the colors of the MONDAY.COM logo to keep the brand identity. The electronics were built around an Arduino microcontroller, programmed to drive high-brightness LEDs that stay visible from a distance.",
                tools = "Laser-cut MDF, painted acrylic (Perspex), Arduino, LED strip",
                facts = new[] { ("Size", "1 m diameter") },
                explodedCaption = "Touch buttons, painted acrylic, MDF layer, LED strip and the main MCU",
                captions = { ["g2"] = "Kids playing at the party", ["g3"] = "Following the light pattern" },
            },
            new Seed
            {
                key = "Umasqu", title = "Umasqu portable lamp",
                tagline = "A rechargeable mask lamp that carries light through an acrylic layer.",
                category = "Lighting · Product design",
                accent = new Color32(201, 162, 39, 255),
                solution = "Designing decorative and ambient lighting fixtures. The process includes developing a unique concept that reflects the brand's values and design language, from creating mockups and a customized electrical circuit for the product to achieving the highest precision in the prototype and its components.",
                process = "Beyond the branding, product construction and circuit, I also led the development of the technical file, including certification and regulatory approvals according to FCC and CE standards.",
                tools = "Acrylic, LEDs, rechargeable battery, charging PCB",
                facts = new[] { ("Certification", "FCC and CE") },
                explodedCaption = "Acrylic light layer, LEDs, rechargeable battery and charging PCB",
            },
            new Seed
            {
                key = "HelenaRubinstein", title = "Helena Rubinstein's Miniature Rooms",
                tagline = "Modern lighting for 17 historical miniature rooms at the Tel Aviv Museum of Art.",
                category = "Exhibition lighting", context = "Tel Aviv Museum of Art, permanent exhibit",
                accent = new Color32(142, 107, 74, 255),
                challenge = "The Tel Aviv Museum's collection of 17 miniatures from Helena Rubinstein, over 100 years old, needed a lighting solution for a permanent 20-year exhibit. The LED lighting had to bring out the miniatures' colors while minimizing harmful UV light that could damage the fragile materials. Each room had its own needs: some take natural light through windows, others need specific interior lighting. Everything had to be installed without drilling or permanently altering the original structures, and stay easy for museum staff to replace and control.",
                solution = "Together with an electronics engineer, we developed custom LED circuits tailored to each room, with about 12 LEDs per room. Each LED sits on its own PCB that doubles as a heat sink, with connectors running through the miniature ceilings for discreet power. To preserve the original wood we reused the existing lighting infrastructure in some rooms, and in others designed custom plastic holders with foam to prevent damage.",
                process = "All LEDs connect to a six-channel dimming system, so the light balance of each room can be tuned, whether for natural light reflections or enclosed spaces. The result protects the rooms, raises their visual impact and stays easy to maintain.",
                tools = "Custom LED PCBs, 3D-printed holders, 6-channel dimmer, COB LEDs",
                facts = new[] { ("Rooms", "17 miniatures, over 100 years old"), ("LEDs", "About 12 per room"), ("Control", "6-channel dimming"), ("Lifetime", "Permanent 20-year exhibit") },
                explodedCaption = "Wiring: LED feeds, replaceable LEDs, LED driver and the dimmer control box",
                captions =
                {
                    ["g1"] = "The rooms installed in the museum", ["g3"] = "Wiring through the ceiling without drilling",
                    ["g4"] = "A replaceable LED on its holder", ["g5"] = "A COB LED beam that mimics sunlight through a window",
                    ["g6"] = "An LED panel simulating soft sky light reflected in a window",
                },
            },
            new Seed
            {
                key = "Babilanur", title = "Babilanur",
                tagline = "Interactive lighting fixtures you shape through touch.",
                category = "Lighting · Interactive",
                accent = new Color32(184, 134, 43, 255),
                solution = "Interactive lighting fixtures that invite the user to experience light in a personal way, shaping it through touch. Each fixture is a unique creation, combining meticulous craftsmanship with natural materials such as wood, iron and metals, alongside advanced technology like 3D printing and microcontrollers.",
                process = "The vision behind each piece is to bring the magic of light to life, not just as a means of illumination, but as an interactive partner in the space, evoking a sense of presence, as if you are not alone, but have something you can communicate with.",
                tools = "Wood, iron, metals, 3D printing, microcontrollers",
                facts = new[] { ("Interaction", "First pet turns it on, each extra pet adds brightness, a double tap turns it off") },
                captions = { ["g2"] = "Hand-finished glass and brass", ["g4"] = "In the workshop" },
            },
            new Seed
            {
                key = "LayersLamp", title = "Layers Lamp",
                tagline = "A build-it-yourself lamp for my light design workshop: layers of laser-cut acrylic around a glowing globe.",
                category = "Lighting · Workshop kit", context = "Babilanur light design workshop",
                accent = new Color32(232, 118, 38, 255),
                challenge = "Design a lamp that anyone can build in about an hour, inside a two-and-a-half-hour light design workshop. Simple tools only, no gluing or soldering, and a result people are proud to take home.",
                solution = "Five laser-cut acrylic panels hold an 8 cm light globe between them. The coloured layers stack and filter the light, so the glow changes as you walk around it. Spacers and screws hold it all together, and each participant stamps the logo into their own lamp with a punch and hammer.",
                process = "Every workshop opens with a short talk on light as a material: quality, intensity, colour, direction and contrast, with my Helena Rubinstein museum project as a case study. Then each participant builds their own lamp from a ready kit.\n\nThe parts for a whole workshop are nested on a single 1300 x 900 mm acrylic sheet, so the kit stays cheap and fast to cut.",
                tools = "Laser-cut acrylic, 8 cm LED globe, USB cable, spacers and screws",
                facts = new[] { ("Build time", "About an hour, inside a 2.5-hour workshop"), ("Kit", "5 acrylic panels, globe, cable, 8 spacers, 8 screws"), ("Tools", "Hex key, countersink, punch and hammer") },
                explodedCaption = "Assembly: back panel, acrylic layers, the globe holder, front panel, spacers and screws",
                captions = { ["g1"] = "Orange acrylic layers around the globe", ["g3"] = "The kit, ready on the table", ["g4"] = "One sheet, a whole workshop of parts", ["g5"] = "The workshop table: kits, tools and both prototypes" },
            },
            new Seed
            {
                key = "GothicBaseLamp", title = "Gothic Base Lamp",
                tagline = "The workshop's second design: a light globe resting on a base of interlocking acrylic fins.",
                category = "Lighting · Workshop kit", context = "Babilanur light design workshop",
                accent = new Color32(158, 62, 50, 255),
                solution = "Flat laser-cut fins slot into each other to form a sculptural base that cradles the globe. No glue and no screws: the slots hold the shape, and the clear fins catch the glow and throw their outline onto the table.",
                process = "Workshop participants choose one of two designs. This one goes together faster, which leaves more time to play: different acrylic colours, finishes and, for the curious, a simple sensor that makes the light respond.",
                tools = "Laser-cut acrylic, 8 cm LED globe",
                facts = new[] { ("Joints", "Slots only, no glue or screws") },
                explodedCaption = "A light globe on interlocking acrylic fins",
                captions = { ["g1"] = "Lit: the iridescent fins catch the glow", ["g2"] = "From above: four fin pairs around the globe", ["g3"] = "A black acrylic version with a clear globe", ["g4"] = "The first render", ["g5"] = "The prototype and fin sets at the workshop" },
            },
            new Seed
            {
                key = "LedLightEngine", title = "LED Light Engine",
                tagline = "The electronics inside my workshop lamps: a double-sided LED stick that plugs into a 12 mm USB-C base.",
                category = "Electronics · PCB design", context = "Babilanur light design workshop",
                accent = new Color32(52, 96, 160, 255),
                challenge = "The workshop lamps needed a light source that anyone can handle safely, that runs from any phone charger, and that fits a 12 mm opening.",
                solution = "I designed two small boards. A 10 x 35 mm LED stick carries six white LEDs, three on each side, so the globe glows evenly all around, and every LED has its own current-limiting resistor. It plugs with a 3-pin header into a 12 mm base that holds a USB-C socket, a resettable fuse and ESD protection, so it runs safely from a standard 5 V USB charger.",
                process = "Designed in EasyEDA with standard LCSC parts, and ordered assembled from the Gerber, BOM and pick-and-place files. The parts for each lamp cost well under a dollar, which keeps the workshop kit affordable.",
                tools = "EasyEDA, 2835 SMD LEDs, USB-C, PTC fuse, TVS diode",
                facts = new[] { ("Boards", "LED stick 10 x 35 mm, base 12 x 12 mm"), ("Power", "5 V from USB-C"), ("LEDs", "6 x 2835 white, 3 on each side"), ("Parts cost", "Under $0.25 per lamp, boards not included") },
                explodedCaption = "The LED stick plugs into the 12 mm USB-C base",
                captions = { ["g1"] = "The three parts: socket and cable, USB-C base, LED stick", ["g2"] = "The LED stick next to the base in its printed cap", ["g3"] = "The other side: three more LEDs, and USB-C under the base", ["g4"] = "The base board, screwed into a printed cap", ["g5"] = "Lighting a clear globe on the black fin base" },
            },
            new Seed
            {
                key = "ClawController", title = "Claw Controller",
                tagline = "A pocket arcade controller for my claw machine game: ball-top stick, two buttons and rumble, over Bluetooth.",
                category = "Product design · Electronics", context = "Personal project, built for my Claw Machine game",
                accent = new Color32(64, 150, 200, 255),
                challenge = "The claw game needed a controller that feels like an arcade, fits in one hand and needs no cable.",
                solution = "A 3D-printed box with a laser-cut acrylic top plate. Inside: a XIAO ESP32-S3 that works as a Bluetooth LE gamepad, a thumb stick under a printed ball top, two 19 mm arcade buttons, a vibration motor, a LiPo battery with USB-C charging, and a soft-latch power button. The game reads it like any gamepad and sends rumble back when the claw closes, catches or drops.",
                process = "The enclosure is generated by a SolidWorks macro, so every size is a named constant: when a measured part didn't fit, I changed the number and rebuilt the whole assembly with an interference check. The ball top prints in two halves with a key that locks onto the stick's flats.\n\nOn the firmware side, a dead zone and auto-recentre handle stick drift, and the controller reports its battery level to the computer.",
                tools = "SolidWorks (VBA macro), 3D printing, laser cutting, ESP32 Arduino C++, Blender renders",
                facts = new[] { ("Board", "Seeed XIAO ESP32-S3"), ("Connection", "Bluetooth LE gamepad with rumble"), ("Power", "LiPo, USB-C charging, soft-latch switch"), ("Height", "32 mm") },
                explodedCaption = "Everything that fits inside: battery, charger, XIAO, power switch, vibration and joystick boards",
                captions = { ["g1"] = "The finished controller, printed and assembled", ["g2"] = "The enclosure in SolidWorks", ["g3"] = "Inside, from above", ["g4"] = "The printed parts", ["g5"] = "The first prototype, wired on the desk", ["g6"] = "The ball top: two halves and a key" },
                links = new[] { ("Play the game", "https://zionbabila.github.io/claw-machine-web/") },
            },
            new Seed
            {
                key = "ClawMachine", title = "Claw Machine", station = "02_Games",
                tagline = "A 3D claw machine game that runs in the browser, played with a wireless controller I built for it.",
                category = "Game · Unity · WebGL", context = "Personal project",
                accent = new Color32(236, 72, 140, 255),
                challenge = "Make a claw machine that feels like the real thing: a claw that swings and slips, soft prizes that tumble and pile, and a controller you hold in your hand.",
                solution = "The claw hangs on a rope joint under a moving carriage, so it swings. The plush prizes are rag dolls (rigid bodies and character joints) with tuned friction, so they pile up, slip and sometimes drop at the last second. Four claw types, a top view, a start screen, win and lose popups with dancing dolls, and rumble on the controller.",
                process = "The scenes and the cabinet are built from code, and an editor test runs the physics in batch mode and saves pictures, so a change to the claw or the prizes can be checked without playing.\n\nThe same WebGL build runs in the browser and as a kiosk on a Raspberry Pi with a 7-inch touch screen. A lite mode turns off post effects and shadows so it stays smooth there.",
                tools = "Unity 6 (C#, Input System, UI Toolkit), Blender, WebGL, Raspberry Pi",
                facts = new[] { ("Controls", "My Bluetooth controller, any gamepad, keyboard or touch"), ("Claws", "Classic, Pincer, Four Prong, Long Reach"), ("Runs on", "Browser and a Raspberry Pi arcade") },
                explodedCaption = "The cabinet: a swinging claw, rag-doll prizes and the prize chute",
                captions = { ["g1"] = "Lining up a grab", ["g2"] = "Top view: hold B to aim", ["g3"] = "Four claw types", ["g4"] = "The prizes" },
                links = new[] { ("Play in the browser", "https://zionbabila.github.io/claw-machine-web/") },
            },
            // The other games: only what is on their own title screens and itch pages. Fill in role, challenge and process by hand.
            new Seed
            {
                key = "ShellBound", title = "ShellBound", station = "02_Games",
                tagline = "A 2D platform game in a ruined, misty world, played by a hermit crab.",
                category = "Game · Unity · WebGL",
                accent = new Color32(196, 164, 96, 255),
                tools = "Unity (C#)",
                captions = { ["g1"] = "The opening screen" },
                links = new[] { ("Play on itch.io", "https://zionbabila.itch.io/shellbound") },
            },
            new Seed
            {
                key = "Maskadu", title = "Maskadu", station = "02_Games",
                tagline = "A game made with three other people in a game jam.",
                category = "Game · Unity · WebGL", context = "Game jam, team of four",
                accent = new Color32(225, 116, 52, 255),
                tools = "Unity (C#)",
                captions = { ["g1"] = "The logo", ["g2"] = "Mask 1", ["g3"] = "Mask 2", ["g4"] = "Mask 3", ["g5"] = "Mask 4", ["g6"] = "Mask 5", ["g7"] = "Mask 6", ["g8"] = "Mask 7", ["g9"] = "Mask 8", ["g10"] = "Mask 9", ["g11"] = "Mask 10" },
                links = new[] { ("Play on itch.io", "https://hadarsa.itch.io/maskadu") },
            },
            new Seed
            {
                key = "WhereIsMyMind", title = "Where is my Mind", station = "02_Games",
                tagline = "A game made with three other people in a game jam, set among graves and zombie hands.",
                category = "Game · Unity · WebGL", context = "Game jam, team of four",
                accent = new Color32(120, 80, 170, 255),
                tools = "Unity (C#)",
                captions = { ["g1"] = "The opening screen" },
                links = new[] { ("Play on itch.io", "https://yoavidi.itch.io/where-is-my-mind") },
            },
            new Seed
            {
                key = "ChatBakerHiddenObject", title = "ChatBaker Hidden Objects", station = "02_Games",
                tagline = "Chet needs to play, but before the music he needs his medicine. Search the motel room for his scattered works.",
                category = "Game · Unity · WebGL",
                accent = new Color32(184, 140, 70, 255),
                tools = "Unity (C#)",
                captions = { ["g1"] = "The opening image" },
                links = new[] { ("Play on itch.io", "https://zionbabila.itch.io/chatbakerhiddenobject") },
            },
            new Seed
            {
                key = "KaasJourneyBack", title = "Kaa\u2019s Journey Back", station = "02_Games",
                tagline = "A game of mine you can play in the browser, starring a very green snake.",
                category = "Game · WebGL",
                accent = new Color32(110, 170, 70, 255),
                captions = { ["g1"] = "The snake" },
                links = new[] { ("Play on itch.io", "https://zionbabila.itch.io/kaas-journey-back") },
            },
        };

        [MenuItem("Portfolio/Content/Import Design Projects")]
        public static void Run()
        {
            AssetDatabase.Refresh();
            var created = new List<ProjectData>();
            int made = 0;
            foreach (var seed in Seeds)
            {
                var dir = $"{Images}/{seed.key}";
                if (!AssetDatabase.IsValidFolder(dir)) { Debug.LogWarning($"[Projects] No images at {dir}"); continue; }
                var sprites = ImportSprites(dir, seed.key);

                var path = $"{Root}/{seed.key}.asset";
                var data = AssetDatabase.LoadAssetAtPath<ProjectData>(path);
                if (!data)
                {
                    data = ScriptableObject.CreateInstance<ProjectData>();
                    Fill(data, seed, sprites);
                    AssetDatabase.CreateAsset(data, path);
                    made++;
                }
                created.Add(data);
            }

            StationData projectsStation = null;
            foreach (var group in created.GroupBy(p => Seeds.First(sd => sd.key == p.name).station))
            {
                var station = AssetDatabase.LoadAssetAtPath<StationData>($"{Stations}/{group.Key}.asset");
                if (!station) { Debug.LogWarning($"[Projects] No station {group.Key}"); continue; }
                // Keep the owner's order; only append projects that aren't listed yet.
                var order = (station.projects ?? new List<ProjectData>()).Where(p => p).ToList();
                foreach (var p in group) if (!order.Contains(p)) order.Add(p);
                station.projects = order;
                EditorUtility.SetDirty(station);
                if (station.name == "03_Projects") projectsStation = station;
            }
            var mainStation = projectsStation;
            if (mainStation)
            {
                if (mainStation.body.StartsWith("Highlights of projects"))
                    mainStation.body = "Industrial design and lighting: products, a museum installation and interactive pieces. Open a ticket to see the story behind each one.";
                if (mainStation.subtitle == "Selected work") mainStation.subtitle = "Industrial design";
                EditorUtility.SetDirty(mainStation);
            }
            if (AssetDatabase.LoadAssetAtPath<ProjectData>(ExamplePath)) AssetDatabase.DeleteAsset(ExamplePath);

            AssetDatabase.SaveAssets();
            Debug.Log($"[Projects] {made} new, {created.Count} listed in their stations.");
            Selection.activeObject = mainStation;
        }

        /// <summary>Re-reads the image files of existing projects (cover, exploded view, gallery + seed captions).
        /// Text the owner edited in the Inspector is left alone, but the gallery is rebuilt from the files,
        /// so images removed by hand come back: delete the file too, or pass only the keys you mean.</summary>
        [MenuItem("Portfolio/Content/Refresh Project Images (all)")]
        public static void RefreshAllImages() => RefreshImages();

        public static void RefreshImages(params string[] keys)
        {
            AssetDatabase.Refresh();
            foreach (var seed in Seeds)
            {
                if (keys.Length > 0 && !keys.Contains(seed.key)) continue;
                var dir = $"{Images}/{seed.key}";
                var data = AssetDatabase.LoadAssetAtPath<ProjectData>($"{Root}/{seed.key}.asset");
                if (!data || !AssetDatabase.IsValidFolder(dir)) continue;
                var sprites = ImportSprites(dir, seed.key);
                if (sprites.TryGetValue("cover", out var cover)) data.cover = cover;
                if (sprites.TryGetValue("exploded", out var ex)) data.explodedView = ex;
                var keep = data.gallery.Where(g => g.image).ToDictionary(g => g.image.name, g => g.caption);
                data.gallery = sprites.Keys.Where(k => k.StartsWith("g")).OrderBy(k => k).Select(k => new ProjectImage
                {
                    image = sprites[k],
                    caption = s(seed, k) ?? (keep.TryGetValue(sprites[k].name, out var c) ? c : ""),
                }).ToList();
                EditorUtility.SetDirty(data);
            }
            AssetDatabase.SaveAssets();
            Debug.Log("[Projects] Images refreshed.");

            static string s(Seed seed, string k) => seed.captions.TryGetValue(k, out var c) ? c : null;
        }

        /// <summary>Batch entry: import new projects, then refresh the images of the two lamp projects.</summary>
        public static void ImportAndRefreshLamps() { Run(); RefreshImages("GothicBaseLamp", "LedLightEngine"); }

        /// <summary>Batch entry: import new projects (the claw machine and its controller), refreshing nothing else.</summary>
        public static void ImportOnly() => Run();

        /// <summary>Batch entry: rebuild only the Claw Controller gallery (after adding a photo).</summary>
        public static void RefreshClawController() => RefreshImages("ClawController");

        /// <summary>Batch entry: rebuild only the Maskadu gallery (after adding mask drawings).</summary>
        public static void RefreshMaskadu() => RefreshImages("Maskadu");

        static Dictionary<string, Sprite> ImportSprites(string dir, string key)
        {
            var result = new Dictionary<string, Sprite>();
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { dir }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var imp = (TextureImporter)AssetImporter.GetAtPath(path);
                if (imp.textureType != TextureImporterType.Sprite || imp.spriteImportMode != SpriteImportMode.Single || imp.mipmapEnabled)
                {
                    imp.textureType = TextureImporterType.Sprite;
                    imp.spriteImportMode = SpriteImportMode.Single;
                    imp.mipmapEnabled = false;
                    imp.maxTextureSize = 2048;
                    imp.SaveAndReimport();
                }
                var name = Path.GetFileNameWithoutExtension(path); // e.g. Babilanur_g3
                var slot = name.StartsWith(key + "_") ? name.Substring(key.Length + 1) : name;
                result[slot] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }
            return result;
        }

        static void Fill(ProjectData d, Seed s, Dictionary<string, Sprite> sprites)
        {
            d.title = s.title; d.tagline = s.tagline; d.category = s.category; d.accent = s.accent;
            d.context = s.context ?? ""; d.tools = s.tools ?? "";
            d.challenge = s.challenge ?? ""; d.solution = s.solution ?? ""; d.process = s.process ?? "";
            d.year = ""; d.role = ""; d.duration = "";
            sprites.TryGetValue("cover", out d.cover);
            if (sprites.TryGetValue("exploded", out var ex)) { d.explodedView = ex; d.explodedCaption = s.explodedCaption ?? ""; }
            d.gallery = sprites.Keys.Where(k => k.StartsWith("g")).OrderBy(k => k)
                .Select(k => new ProjectImage { image = sprites[k], caption = s.captions.TryGetValue(k, out var c) ? c : "" }).ToList();
            d.facts = s.facts.Select(f => new ProjectFact { label = f.label, value = f.value }).ToList();
            d.links = s.links.Select(l => new StationLink { label = l.label, url = l.url }).ToList();
        }
    }
}
