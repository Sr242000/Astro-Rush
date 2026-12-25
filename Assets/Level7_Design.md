# Level 7 – "Sky Stairs" (hard version)

**Idea:** Level 7 brings in **height**. You climb a zigzag staircase into the sky, get through a tight slow slalom, time a jump off a boost ramp over a red landing trap, thread a narrow beam, and then pick a route to the finish.
It only uses scripts you already have: SpeedBoost, SlowDown, Slippery, Crash and Finish.

Total length: about 2,100 m (Level 6 is about 1,700 m).

## Side view (height of the track surface)

```
 y=10.2                  ___PLATEAU + SLOW SLALOM (5 red gates)___BOOST
 y=8.2              ___S4                                          \
 y=6.2         ___S3                                                \  drop 10 m
 y=4.2     ___S2                                                     \
 y=2.2 ___S1                                                    [RED TRAP]_CATCH PAD_TUNNEL_NEEDLE_FAN  LANES  FINISH
 y=0.2 RUNWAY
       0    205  305  405  505  605  675  705            1155 1235 1295 1355  1535  1613  1733 1803 2003 (z)
```

## Sections and what got harder

| # | Section | Challenge | Easy version → hard version |
|---|---|---|---|
| 1 | Runway | Reach full speed | 200 m → 160 m |
| 2 | Zigzag Sky Stairs | 5 steps, each 2 m higher, 30 m gaps. Each step is shifted 6 m sideways | 4 steps, 12 m wide, 20 m gaps, straight → **5 steps, 8 m wide, 30 m gaps, zigzag** |
| 3 | Red Slalom | Slow zone (40% speed) with 5 red tiles, each leaving only a 7 m opening | 4 tiles, 20 m long, 10 m opening → **5 tiles, 30 m long, 7 m opening** |
| 4 | Launch & Trap | Boost to 100 m/s, drop 10 m. **If you don't jump, you land on red and crash** | Any landing was safe → **you must jump in the last ~45 m of the boost (or double jump)** |
| 5 | Tunnel + Needle | Tunnel, then a **5 m wide beam for 120 m** at full speed | New |
| 6 | Choose Your Route | 30 m jump. **Left:** slippery (force 80). **Centre:** slow lane with 2 red half-tiles. **Right:** 6 m boost lane with a gap | Wider lanes, softer slippery, no red in centre |
| 7 | Finish | Approach, then 60 m finish, then 40 m run-out | Same |

## Checked with your ship's numbers
(maxSpeed 60, acceleration 15, jumpForce 8, mass 1, crashImpactSpeed 12)

- **Stairs:** you can jump anywhere in the last **0–48 m** of a step at 60 m/s, 0–35 m at 50 m/s and 0–22 m at 40 m/s. A double jump gives more room.
- **Launch:** no jump lands about 104 m out (on the trap), a jump at the edge lands about 167 m out, and a double jump about 228 m out. The safe pad starts at 120 m.
- **Slalom:** 50 m between tiles at 24 m/s gives about 2 s to switch sides.
- **Boost lane:** you always land on its first part after the fan jump. A jump at 100 m/s covers about 117 m, so it clears the 25 m gap.

## Tuning if it's too hard or too easy
- **Stairs:** gap size (30 → 25 easier, 35 harder) and sideways offset (±3).
- **Launch trap:** move where `16_CatchPad` starts. The trap ends where the pad begins.
- **Slalom:** spacing between gate z values (80) and tile width (9).
- **Needle:** width (5).
