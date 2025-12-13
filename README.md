Batman Night Patrol
Project Overview:
Batman Night Patrol is a simple night patrol simulation developed using the Unity game engine. The project allows the player to control Batman in a dark, nighttime environment inspired by the city of Gotham. By switching between different behavior states, the player can experience variations in movement speed, lighting, and alert effects that simulate a realistic patrol scenario.
The main objective of this project is to practice fundamental game development concepts such as character control, state-based behavior management, dynamic lighting, and audio-visual feedback.
________________________________________
How to Run the Game:
1.	Open the project in Unity.
2.	Load the main scene from the Project panel.
3.	Press the Play button to start the game.
4.	Use the keyboard controls to move Batman and switch between the available behavior states.
________________________________________
Controls:
Movement
•	W – Move forward
•	S – Move backward
•	A – Rotate left
•	D – Rotate right
Movement is relative to Batman’s facing direction, meaning Batman moves forward or backward based on his current orientation.
Speed Control
•	Shift – Speed boost (available only in Normal mode)
State Switching
•	N – Normal mode
•	C – Stealth mode
•	Space – Alert mode
Bat-Signal
•	B – Toggle the Bat-Signal on or off
________________________________________
Batman Behavior States:
Normal Mode
•	Default gameplay state
•	Balanced movement speed
•	Normal head light intensity
•	Speed boost enabled
Stealth Mode
•	Reduced movement speed
•	Reduced light intensity to simulate stealth
•	No alert lights or alarm sound
Alert Mode
•	Emergency alert state
•	Batman’s main light is disabled
•	Red and blue alert lights blink alternately
•	Alarm (siren) sound is played
________________________________________
Lighting and Visual Effects:
•	Red and blue alert lights alternate during Alert mode to simulate police-style warning lights.
•	Light intensities and colors are carefully adjusted to prevent unwanted color blending.
•	The ground material and ambient lighting are darkened to enhance the nighttime atmosphere.
•	The overall scene lighting emphasizes a dark and moody Gotham-inspired environment.
________________________________________
Bat-Signal:
The Bat-Signal is implemented using a Spot Light combined with a Light Cookie texture. The light is positioned above the scene and can be toggled by the player. Although the skybox has no physical surface to project onto, the camera angle and light direction visually convey the presence of the Bat-Signal in the scene.
________________________________________
Summary of Implemented Features:
•	Character-based movement and rotation system
•	Three behavior states: Normal, Stealth, and Alert
•	State-dependent movement speed and lighting
•	Speed boost functionality in Normal mode
•	Alternating red and blue alert lights
•	Alarm sound synchronized with Alert mode
•	Bat-Signal implemented using a spotlight and light cookie
•	Environment lighting and materials adjusted for a nighttime setting
________________________________________
Engine and Tools:
•	Unity
•	C#

