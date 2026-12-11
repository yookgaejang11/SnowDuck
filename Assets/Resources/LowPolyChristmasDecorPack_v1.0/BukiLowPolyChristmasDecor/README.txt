LOW POLY CHRISTMAS - DECOR (13 ANIMATED MODELS)  -  v1.0
by Titanyum Games
============================================================

13 cozy Christmas decorations, ALL animated: Christmas tree (twinkling lights, spinning star), gift box (lid opens, shakes), gift stack (wiggle), snowman (breathes, waves, hops), candy cane, wreath with twinkling lights, Santa’s sleigh (ride), ornament bauble set (swing), street lantern (glow), fireplace (burning fire + candles, stockings), gingerbread house (door opens, glowing windows), Santa’s sack and an advent candle wreath (flicker).

All Titanyum Games low poly Christmas packs share ONE material and ONE 256x256 palette texture
(Textures/ChristmasPalette.png), so models from different packs batch together and match.

WHAT'S INSIDE (13 models, 340-2902 triangles)
----------------------------------------
  Mdl_Xmas_ChristmasTree      2902 tris   anim: Idle, Twinkle, StarSpin
  Mdl_Xmas_GiftBox             340 tris   anim: Idle, Open, Close, OpenIdle, Shake
  Mdl_Xmas_GiftStack           984 tris   anim: Idle, Wiggle
  Mdl_Xmas_Snowman            1518 tris   anim: Idle, Wave, Hop
  Mdl_Xmas_CandyCane           708 tris   anim: Idle, Sway
  Mdl_Xmas_Wreath             1184 tris   anim: Idle, Twinkle
  Mdl_Xmas_Sleigh             1012 tris   anim: Idle, Ride
  Mdl_Xmas_BaubleSet          1960 tris   anim: Idle, Swing
  Mdl_Xmas_StreetLantern       562 tris   anim: Idle, Glow
  Mdl_Xmas_Fireplace          1244 tris   anim: Idle, Burn
  Mdl_Xmas_GingerbreadHouse   1196 tris   anim: Idle, Open, Close, Lights
  Mdl_Xmas_SantaSack           928 tris   anim: Idle, Wiggle
  Mdl_Xmas_Candles             828 tris   anim: Idle, Flicker

CLEAN GEOMETRY
--------------
  - every part is a closed shell: no open edges, no zero-area or bent faces, no overlapping (z-fighting)
    faces, no duplicate vertices - checked automatically for every model
  - real-world scale in meters, pivot at the bottom center, smooth surfaces with hard edges above 33 degrees
  - animated models: every part is weighted 100% to one bone, so nothing stretches
  - see Previews/Wireframe

FORMATS
-------
  FBX/      one file per model; animated models carry all clips as separate takes
  GLB/      glTF binary with texture embedded (animations included) - Godot, Three.js, Blender, web
  OBJ/      static meshes (rest pose), texture path ../Textures/ChristmasPalette.png
  Textures/ ChristmasPalette.png (colours) + ChristmasEmission.png (glow map for lights, flames, windows and gold)
  BukiLowPolyChristmasDecor.blend           source scene (Blender 5.1+)
  BukiLowPolyChristmasDecor.unitypackage    Unity 2022.3+ (Built-in RP): prefabs, Animator Controllers, demo scene - no scripts needed
  Previews/ store images, one render per model, wireframe renders

UNITY
-----
  1. Assets > Import Package > Custom Package... > BukiLowPolyChristmasDecor.unitypackage
  2. Open Assets/BukiLowPolyChristmasDecor/Scenes/ChristmasDecorDemo.unity
  3. Props play their show loop by themselves (lights, flames, sway); set the "Idle" bool to rest them. Gift box / gingerbread house: SetTrigger("Open") / SetTrigger("Close"). Snowman: SetTrigger("Wave") / SetTrigger("Hop").

ANIMATION-READY - NO SETUP NEEDED
  - every animated prefab comes with its Animator Controller: parameters, transitions, blend tree and
    triggers already wired (Assets/BukiLowPolyChristmasDecor/Animations)
  - no runtime scripts: drive everything with Animator.SetBool / SetTrigger / SetFloat, so nothing can
    clash with other packs or with your own code
  - looping clips are bools, one-shot clips (Open, Wave, Hop ...) are triggers and blend back by themselves.
  - SNOW FX: Prefabs/FX_Snowfall (gentle drifting snowfall over 40 x 40 m - drop it ~12 m above your scene
    or parent it to the camera) and Prefabs/FX_SnowPuff (one-shot snow burst: Play() it when the snowman hops,
    a pine is shaken or the sled lands). Built-in Particle System, no scripts.
    All clips are also in the FBX files as separate takes for any other engine.
  URP / HDRP: select M_ChristmasPalette and switch the shader to "Universal Render Pipeline/Lit" (or Simple Lit),
  then put ChristmasPalette.png into Base Map and ChristmasEmission.png into Emission (tick Emission). Keep both textures on
  Filter Mode Point, Mip Maps off.

OTHER ENGINES
-------------
  Godot / web: use the GLB files.  Unreal: import the FBX files (animations come in as separate sequences),
  make one material with ChristmasPalette.png (Nearest filtering, no mipmaps) and assign it.

RECOLORING
----------
  Every face samples the center of one 32x32 cell of ChristmasPalette.png. Repaint a cell and every model
  using that color changes with it.

LICENSE
-------
  See LICENSE.txt. Unlimited personal and commercial projects; do not resell or redistribute the models.

Made with Blender by Buki, Titanyum Games' AI asset pipeline: modelled and animated procedurally, checked by hand.
