PrismForge is a minimalist, zen-inspired 2D color-phase arcade game built in Unity for WebGL on mobile and PC

Itch.io profile: https://epicsnail17.itch.io/
Itch.io game link: https://epicsnail17.itch.io/prismforge

Gameplay:

You are a prism, stranded in the outskirts of space. You're composed of two sides; each with its own distinct colors. Random obstacles are
constantly coming at you! If their colors match the landing prism side, you gain points. If they aren't, your prism explodes. If the
obstacle hits the very corner on your prism side, you get double the points! Intensity climbs as you progress, and you can fully customize
your preferred colors

Controls:

On PC, you can hold either the left arrow button or the "A" button to rotate clockwise.
You can also hold either the right arrow button or the "D" button to rotate counterclockwise.

On mobile, you can hold the left side of the screen to rotate clockwise, and the right side to rotate counterclockwise

Click "P" or the pause button to pause
Click "H" or the ? button during the pause screen to read instructions

Purpose:

The purpose of this project was to test my ability to create a full on video game without the help of generative AI, as well as gain
experience in developing mobile games in specific

Obstacle types:

All obstacles spawn from a 360 degrees perimeter directly aiming at the prism in the center

Normal: Travels along a direct radial path at base beat speed
Phase Shifter: Has a triangle shape and switches colors mid-course. Warns the player by having a "bleep" sound
Ghost: An octagon that is almost invisible to the player until it reaches a certain distance
Stutter: Has a square shape and "stutters" in rhythmic sine-wave bursts rather than steady linear motion
Orbiter: Has a circle shape and rotates around the prism rather than traveling in a straight line
Duel: Two obstacles of opposing colors come rushing at you on opposite sides, slightly faster than base speed

Because some obstacles will travel off-screen, a line beams from each obstacle to the prism to alert the player than an obstacle
is approaching

Escalation & Nova mode:

As the game goes on, the intensity creeps up steadily until reaching x1.6 intensity after around 90 seconds of gameplay
As intensity increases, so does the spawn rate, obstacle speed, background color shifting and music pitch
Each difficulty tier (Easy, Normal, Hard) scale up in base speed and intensity

As the prism collects points, its size scales up slightly until it reaches 15 points. Then, it reaches a state of invincibility,
called "Nova", that causes it to glow white and absorb any obstacle for a couple of seconds, until it wears off and returns to normal 
size. Then the cycle continues
