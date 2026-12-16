# Escape the Clocktower

## Group Members

- Danna Bundogji
- Anwar Bakhos

## Game Description

- First person 3D escape room game made in Unity (URP)
- You play as Arthur Vance, a journalist who broke into the St. Jude Municipal Clocktower after getting an anonymous tip that Julian Cross, the man who built the clock in 1996, never actually left the tower
- You get knocked out and wake up locked in the study at 11:45 PM
- At midnight the "Midnight Protocol" goes off and seals the tower, so you have 15 minutes to get out
- Notes and Cross's journal around the tower tell the story of what happened to him
- Levels:
  - **The Study**: starting room with a grandfather clock puzzle
  - **The Clockwork Shaft**: a tall tower shaft with spiral stairs, a gear drive machine against the wall, an open pit full of churning gears in the middle, a swinging pendulum and steam pistons that shove you off the stairs
  - **The Lantern Room**: a glass lantern room at the very top with a painted star-map ceiling, a turning brass orrery, candle sconces, a huge see-through clock face with the moon behind it and the great bell in the middle. Three stage final puzzle, then you ring the bell to escape
- Outside the windows there is a whole city at night (lit windows, street lamps, fog) so the tower doesn't feel like it's floating in nothing

## Current Project Target

- Playable build from the main menu all the way to the ending
- Two working puzzles (clock puzzle and gear train puzzle)
- Moving obstacle (pendulum that knocks you back)
- 15 minute timer with win and lose screens
- Main menu, instructions, settings (volume, mouse sensitivity, fullscreen, handwritten or printed notes), pause menu, win screen and lose screen
- Directional light (moonlight) plus point and spot lights inside the rooms; the study has a fireplace with a flickering fire light, wall sconces, a chandelier and moonlight coming through the window
- Animations made in Unity's Animation window with Animator Controllers: study door (open + locked rattle), grandfather clock case door + pendulum, gear machine start-up and run, pit gears, orrery, pistons, pendulum, wall clock second hand, bell rope, bell ring, moon glyphs, blackout screen

## Final Project Goals

- Build out the lantern room at the top (bell, rope, big clock) as the final room - done
- More puzzles and more story notes - done (moon shadow clock, glyph memory + weights puzzle)
- Music and more sound effects - sound effects done (steam, piston slams, machinery, bell, UI clicks, wind and machine ambience)
- More decoration and polish in every room - study redone (wallpaper, wood panelling, curtains, paintings, fireplace, coffered ceiling)
- Gameplay video

## Group Responsibilities

### Danna Bundogji (environment, presentation and documentation)

- Room design and decoration
- Lighting
- Materials and colors
- Main menu, instructions screen, pause menu and win screen
- Audio
- README and testing

### Anwar Bakhos (gameplay and code)

- Player movement and camera
- Key and object interaction
- Door opening logic
- Puzzle code
- Moving obstacle (pendulum)
- Main gameplay scene

Both of us test the game and commit to the repo.

## How to Play

### Controls

- **WASD** - move
- **Mouse** - look around
- **Shift** - sprint
- **Space** - jump
- **E** - interact (read notes, pick up, open, place gears, pull lever)
- **Q** - turn the clock hands back (when looking at a clock you can turn)
- **G** - drop the gear / weight you are holding
- **F** - flashlight
- **Esc** - pause

### Goal

- Get out of the tower before the clock hits 12:00 AM
- Read the notes, they have the hints you need
- If the timer runs out you lose
- Getting hit by the pendulum or thrown off the stairs by a piston costs 20 seconds and sends you back to the last checkpoint

### Running it

- Open the project in Unity **6000.5.9f1**
- Open `Assets/Scenes/MainMenu` and press Play

## Secret Solutions (spoilers!)

<details>
<summary>Click to show the full solution</summary>

### The Study

- Read Cross's journal on the desk, he says the clock case opens at the hour he finally leaves
- Read the train ticket on the desk, it says it departs at **1:45 AM**
- Go to the grandfather clock and set it to **1:45** (E moves it forward 15 min, Q moves it back)
- The clock case door swings open and the **Study Key** drops out
- Use the key on the study door and go up the stairwell

### The Clockwork Shaft

- The gear machine is against the wall on the right as you come in. Its brass plate and the maintenance log pinned to it say the great wheel has to turn once for every 3 turns of the drive, and the middle (idler) gear doesn't matter
- There are 5 gears around the shaft:
  - 18 tooth gear - on the floor to the left when you walk in
  - 14 tooth gear - on the floor past the machine, near the pit edge
  - 10 tooth gear - on the bottom part of the stairs
  - 6 tooth gear - about 2/3 of the way up the first loop of stairs
  - 20 tooth gear - near the top of the first loop
- Put the **6 tooth** gear on the **left** arbor (DRIVE)
- Put **any** gear on the **middle** arbor (IDLER)
- Put the **18 tooth** gear on the **right** arbor (GREAT WHEEL)
- 18 / 6 = 3 so the ratio works
- Pull the lever, the great wheel and the ratio gauge spin up, the tower starts and the belfry hatch opens
- Don't fall in the pit in the middle, it sends you back to the last checkpoint

### The Spiral Stairs

- Once the clock is running the pendulum starts swinging and 20 telescoping steam pistons along the upper loops start firing. Each one reaches all the way across the stairs
- Wait for the pendulum to swing away before you walk past
- Each piston pulls back and vents steam right before it fires, walk past right after it slams and pulls back in. They fire in waves, so time your run. Between the pistons there are brass floor plates by the wall with green lamps, the rams can't reach you there
- If a piston gets you, you fall into the clockwork and wake up at the bottom of the last loop (-20 seconds)
- The last flight is chained shut. Hop from the stairs onto the turning gear, ride the counterweight up, jump to the second gear, then cross the catwalk and climb the ladder through the hatch into the lantern room. Falling sends you back to the gate. The gears, the counterweight and the hatch are run by the clockwork, so none of it works until the gear machine is fixed

### The Lantern Room

- **Stage 1 - the moon clock:** read Cross's page on the stand right next to the hatch you climb out of. "When my shadow touches my name"... the moon shines through the big clock and the hands cast shadows on the floor. One brass floor plate is engraved **J. C.**. Set the big clock to **1:45** (same time as the train) and the minute hand's shadow lands on his initials
- **Stage 2 - the moon remembers:** three hooks drop down under the bell frame (I, II, III). Every so often the moon lights up three floor plates one after another: **train, then key, then moon**. A chime plays with each plate. If you miss it just wait, it repeats every 12 seconds
- Five clock weights are lying around the room (train, key, moon, bell, hourglass). Hang **train on I, key on II, moon on III**
- **Stage 3:** the lashing snaps and the bell rope drops. Pull it and the bell rings early - the camera pulls out of the lantern room while the bell tolls and you see the tower against the moon, then the ending screen

</details>

## Credits

- City buildings: Kenney City Kit (Commercial) and City Kit (Industrial), CC0 (night window textures edited by us)
- Door, pistons, clue props, gear machine, shaft pit, clock case door, lantern room, ceiling, orrery, bell, weights and stair supports modeled by us in Blender
- Textures: Poly Haven (CC0), fonts for the paper clues: Special Elite, Homemade Apple, Ultra (Google Fonts, OFL)
- See `Assets/ThirdParty/CREDITS.txt` for the rest

## Gameplay Video

https://drive.google.com/file/d/17qvkBjwoiEk8J0TfuWNedIILljGULxzO/view?usp=sharing
