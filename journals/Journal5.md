### Nov 19

While brainstorming and looking online for examples of looping game. I found themes such as *infinite hallways*, *never ending platforms*, *supermarket worker*, and many more. The one that called out to me the most is the *supermarket loop* where the player clocks in and plays as a store employee, completing tasks until closing time.
The loop in this case is the constant repetition of opening and closing the shop every day for a week or so. I think this could be an interesting, but simple enough prototype to work on. 

The plan:
- It'll be a 2D game with very simple visual graphics.
- The tasks will be: restocking shelves, mopping the floors and manning the register.
- The looping mechaning will be the opening and closing cycle of the shop.
- I'm thinking of adding disturbances like shadows, customers who speak gibberish, and the shelves rearanging themselves, moving or just dissapearing.

Extra:
- If I have time, I want to create different endings: a normal, a bad and a good ending.

I'm taking inspirations from previous supermarket horror games like *Night of The Consumers*, *Shift at Mightnight* and *Hellmart*. Although I won't be adding the anomaly or dopplegager detection aspect because I want the changes to be gradual over the days.

Vadim recommended moving it to a night employee to make the prototype easier. The player would be cleaning and restoking shelves only without having to talk to customers.
In this case, I'm going to map larger than the camera view so that it follows the player chracter around. This way I can have falling shelves, moving or dissapearing items that the player just used or placed down, shadows and creatures appearing from the corner of the screen. 

___

### Nov 22

I started brainstorming for ideas before starting anything. I was thinking of having using a task-based check to call the end of a shift rather than using time. This way, I can play as fast as I want without feeling rushed. It would give me time to explore and experience the whole scale of the prototype.

*However*, it made me worry that if I implemented this, some players could spend too much time on a singular task without moving on.
So a possible solution would to utilise both: 
- I have a timer that gives players enough time to complete all their tasks, espcially towards the last days when players will have to face anomalies. 
- I will still keep the task-based idea where players can end the night shift earlier if they complete all tasks. 

I also thought of a few things and changes to the anomalies that appear over days. I asked: "What else can I add? Other than shadows and moving objects?"
Then an idea poped up. What if towards the last 2 or 3 days, I had a monster/anomaly appear periodically to prevent the players from completing their tasks quickly? 
The monster's appearence would be anounced by a sound effect or message, then it would patrol around the shop in an attempt to catch the player. If the player's caught, the day restarts. 
It would appear periodically for 2 days, and on the last day, it would be constantly patroling the shop. 

All of this would play over the vanishing objects and the anomalies. The player's goal would be to finish their tasks before the timer runs out *and* without being caught by the monster. 


I found a [tileset asset](https://reakain.itch.io/gb-studio-7-11-tileset) by Reakain and followed this [tutorial](https://www.youtube.com/watch?v=DTp5zi8_u1U) to create the tileset tiles to draw on the grid and create my shop template. 
The retro style reminds me of Pokemon Green, a game that came out in 1996. The visual aesthetic fulfils both the familiar but creepy style I wanted. 

I decided to use tilemaps to make it easier to draw the whole scene. I'll layer the Obstacle, Wall and Ground layers and add colliders to make it possible to walk and complete tasks. 

For each day, I'll create - copy and paste the first scene - different scenes, starting with day 1 and add a Menu and ending scene for each day. For now, I made a prefab of the grid to place in every scene.

I'll work on the colliders and the player movement another time. I might reuse the player movement from my Prototype 2 and any script I've used that might work well for this specific project. 

___

### Nov 23

I had added a tilemap collider and a composite collider to all but the grouund tilemap. After doing some research to understand what the different composite operation types did, I seperated my shelves adn freezers into several tilemaps to use merge composite so that multiple grids making up a shape are merged into *one* collider. I made seperate tilemaps for the storage room, where the players will collide to trigger a box retrieval to restock shelves, and doors for the player to collide to trigger the end of their shift. 
I also created a playermovement script for the player, but I'll reuse what I can from the P2 project.

Another idea came to mind relating to the timer. Players will have a 15 or 30 second warning towards the end of the shift to leave the store. If they fail to reach the door by the end of their shift, they lose and have to restart the day. First time players won't be expecting it, so I'm hoping it'll be something unexpected. It will also make players more inclined to finish their tasks and exit as quickly as possible, even with the creature patrolling the store. 

I continued working on it later in the day. I had a look at the P2 snakes script and decided it would be better if I reused the player paddle script from my P1 instead. It was much simpler and fit the player movement more than the snake's. I placed the PlayerMovement on the player object and locked the RigidBody's Z rotation. It works smoothly.

I created a CameraFollow following this smooth camera follow [tutorial](https://youtu.be/8rnRvotQmdg?si=2v1nxoIGZDnxnqy1) to make the camera follow the player as they move around the store. 
The camera damping adds a small drag to the camera moement as it follows the player. I foudn it interesting, especially for a horro themed game where the player would have to move slow and steady to hide from the patrol.  I think it would encourage player to mvoe more carefully if the camera takes a few seconsd to complete the same moement as the player.
To compensate slightly with this handicap, I widened the camera range for the player to look at the next and/or rpevious rows. This way, the player will be able to watch the patrol's movement and path. 

I downloaded 2 orher asset packs from the same creator for extra sprites to use. It keeps the same GameBoy theme/style.

I picked the [first](https://reakain.itch.io/gb-studio-trains) one for the emotes and the character asset I can utilise later on.
The the [second](https://reakain.itch.io/gb-studio-outdoor-tileset) one was for the larger files of otudoor assets I could use as sprites for trash.

I duplicated the outdoor pack to trim out everything, but the sprite I need for the trash and converted it into an image. This way, I can creat multiple, individual gameObjects for the player to clean up.
Since I want a random amount of trash to spawn at the start of the scene at random position, I'll have to use Random.Range. I followed this [Unity](https://generalistprogrammer.com/tutorials/unity-spawn-object-at-random-position?) tutorial.
The amount randomiser works, but the random position doesn't, it keeps spawning at (0,0). I'll work on it tomorrow since it's getting late. 
___

### Nov 25

I figured out why the trash sprite always kept spawning at (0,0). I forgot to assign the max and min position in the empty object called TrashSpawner. That's why. Now I have to prevent it from spawning in the shelves. 

While the initial issue is fixed, another one that popped up is that some trash are created on shelves. I tried using OverlapBox(), but it still doesn't work. Worst case scenario, if I can't get it fixed because the use of tilemaps might create a complication, I'll draw the paths myself on Unity.


___

### Nov 26

I figured out a way to fix my position issue. Rather than using overlapBox() to prevent trash from overlapping on shelves when spawned in at the start of the scene; what if I just limitted the range to the ground tilemap? 
This way, I wouldn't need to use overlpaBox() and it would simplify my script. I used BoundsInt and cellBounds. I combined both this [reference](https://discussions.unity.com/t/how-do-you-randomly-spawn-an-object-on-the-unused-places-of-a-procedurally-generated-tilemap/) and this [one](https://discussions.unity.com/t/how-do-you-randomly-spawn-an-object-on-the-unused-places-of-a-procedurally-generated-tilemap/).

I used BoundsInt bounds to store the ground tilemap as boundary lines. 
Vector3Int cellBounds is used to create random positions for the x and y, with z permanently assigned as 0. 
The if (groundTilemap.HasTile(cellBounds)) checks for existing tiles and the GetCellCenterWorld(cellPosition) finds and gets the center of the selected tile. 

Now, I have a working random position spawner bound to the ground layer of my tilemap.

___

### Nov 30

To clean up trash, I decided to use the spacebar to trigger the act. Using a bool to assign the player tag, I called it true if the player triggers the trash's collision, and false if it isn't. This way, I can initiate trash clean up if they overlap.

I created a new one called ArrowCue in specific spots for arrows to spawn in and let the player know which shelves need to restock. After establishing the location, I reused the trashSpawner, changing the tilemap, prefab and amount variable name to fit the arrows.
The arrows will randomly select which space to spawn on within the range of 3-7 with 13 restockable objects.

I changed the amount from 3-7 to 5-9 arrow cues, because it felt like there wasn't a lot of shelves to restock. For that, I expanded the previous OnTrigger to include the arrow cues prefab. Both the shelves and arrow prefabs have boxColliders, but the restock will *only* trigger if the shelf's collider detect both player and arrow. 
When the player presses E, the shelf is restocked and the arrow's destroyed. 

The last thing I worked on today is adding a timer. By following this [reference](https://www.youtube.com/watch?v=aG17wJxFhyw), I made a working timer that counts time up, rather than down.
The shift starts at 9pm, so my timer = 540f (9 x 60 sec), and the Int min and Int sec will round the time number. 

For now, I commented out the StartTimer, StopTimer and ResetTimer, but I will intergrate them into the code to start the clock the moment the player object moves and will stop the timer when the player finishes all their tasks and leaves the store. 
I will have to create a script to check all tasks later on and an exit door script to manage clocking out. 

___

### Dec 1

Continuing on the timer, I created a temporary losing scene to call ocne the timer reaches the end. I added the scene.manager to the stopTimer() in timer.cs to load the lose scene. Seeing that it works, I created a new script called Restart to restart the scene and linked it to the button I created for that function. 
Both work as intended, although I might have to see if it's possible for Unity to recall the previous scene so that I can use the same script for all Days.

To get it cleared, I created a startGame scene with a script to call loadGame as a button function to start the Day1 scene. I wrote down basic instructions for players on the Menu scene, but I'm planning on having text appear when the player is triggering the option to restock shelves and clean floors.
I think that doing it this way would make playing the game easier, having an UI text appear to know what to click/press.

I want to create a task list to let players know what to do once in-game. I used this score controller [reference](https://www.youtube.com/watch?v=ToYQB8-hDe0) to make a cleaning controller. Rather than creating 2 different scripts for the count, I combined the UI and controller into one script called CleaningController.cs. 
Instead of counting up from 0, I used AddTrash() to call the trashAmount instantiated in trashSpawner with cleaningController.AddTrash();
To count down, I did the same as before, but with CleanTrash();. Calling it with cleaningController.CleanTrash(); in TrashSpawner.cs. 
AddTrash() increases the trashCount, while CleanTrash decreases trashCount when the player cleans the floor. 

I did exactly the same thing for restocking. Its the same method, but with different names. 

I tried using the same method for cleanign and restocking to make the storage door a collider to pick up boxes to restock the shelves, but it wouldn't worked. The script registered that the Ekey was ressed and that the player collided with the empty object, but when pressed the console showed that the player target wasn't rejistered and the box spawned is false. I tried putting the code into AI to see what I did wrong, but it said it was correct. 
I spent too long on this, so I'll come back to it later when I've established the main game. 

For the ghost, I'm using a red, rounded square so that it stands out against the neon lime of the store. I adapted this [script](https://youtu.be/40oTxM6cSYw?si=DibXxvcPEX2h2-tX) to make the Ghost game Object walk around the store. It's bound to the ground tilemap instead of waypoints (I wanted it to be able to walk all around at random, not just confined to walk between specific points) and can't walk outside the store's wall, but it can phase through shelves and obstacles *within* the store. 
While it might be inconvenient as a code, this phasing through objects situation can create a more intense or dificult game for players when they have to avoid being seen and caught by the ghost. If it can fly through walls, it can unsuspectantly catch you from across the  shelf. 

Although I'm going to have to make the shelves block it's view.

___

### Dec 2

I started with making the patrol, I followed this [tutorial](https://youtu.be/m1x9YFzTX2A?si=i60WGgJPWNOb3NFM) to make the monster follow the player, and reused pieces of my Prototype4's walkingMonster to make it *only* follow the player when its within sight range. If the player is outside of the ghost's range, it'll lose interest and continue patrolling the store until the player walks back withint sight range.
With Vector2 moveDirection implemented, the square will turn to face the direction it's moving. This way, the player will have an indication when the ghost is following it.

I reused my Prototype4 script to make the ghost's attack, with the playerInSight activated at 6f, and the playerInAtkRange = .5f, if the ghost's box collider hits the player's at .5f, it calls the lose scene.
Seeing that I'm using the same scene for the timer and beign caught, I expanded the retsart script to adapt the text liek I did with the RestockingController and CleanignController. However, seeing that they're static texts(the text won't change gradually) I started the function with public static void.

I used the same structure as the Restart and score controllers to make the text change when the tasks are triggered. The text will say "Press E to restock" when the player collides with a shelv that needs restocking, and it'll say "Press SPACE to clean." when colliding with trash gameObjects. 
The nexts tep will be to make the text follow the player gameObject as it moves around the store.
I tried usignt he same method as the cameraFollow, but it wouldn't work, so I manually moved the text to the right position since the camers will always be followign the player no matter the location. 
Ultimately, the text should appear in the same spot eahc time. If the player isn't interacting with any colliders, the script will call clearKey(); so that the space is clear of text.

To call the end of the shift once all tasks are completed, I made an empty gameObject with box colliders for each door and used the same method as the cleaning and restocking to trigger the win scene that I made by duplicating the Lose scene and changed the texts and script to NextShift to call the next day. 
To register the trash and shelves count, I used gameObject.FindGameObjectWithTag() to find the gameObjects with the Trash and Arrow tags. If all tasks are completed, (trashCount = 0 & arrowCount = 0) you can leave by colliding with the doors and call the win scene.
One issue with this would be that I might have to code using scenemanager.LoadScene("Day" + 1) to call the next shift sp that I don't have to create multiple win scenes. I'll see  if it's possible.

Rather than calling it directly in the scenemanager script, I'm calling the specific scene from the ClockOut script so that it can register which scene you're currently in. [GetActiveScene()](https://docs.unity3d.com/6000.1/Documentation/ScriptReference/SceneManagement.SceneManager.html).name will get the current day. The currentDay uses int.Parse to convert the text into number, so it'll replace "Day" and "(the number)". This way, NextShift.nextScene will call the next day with "Day" + (currentDay +1). 
Day 1 will become Day 2.
Day 2 will become Day 3.
Etc.

To increse the dificulty of the ghost, I made MonsterPresence to make the ghost appear and disapear at random with SpriteRender and Random.Range(5f, 20f). The Ghost will appear and disapear between 5 and 20 seconds in a loop. However, if the player is within range, the Ghost will remain visible unless the player moves outside of the GHost's range sight.
For the script, I reused previous scripts in this prototype.

I used the same method as the NextShift's code to roload the previous scene when you lose. Though I removed the Int currentDay because I wanted to recall the day, not move to the following day.

I finally got to the second anomaly: glitching shelves. Using the same reference for the monster presence, but changing it to TilemapRender instead of SpriteRender. With glitchspeed setting how fast the visibility should be, the Update's timer -= Time.deltaTime decreases the timer's value until timer <= 0, where the TilemapRender is reset. 
It makes the glitching continious and ignorable, but the point of it is that the store is getting weird. I'll gradually add more glitching as the days go on.

___

### Dec 3

I rewatched Markiplier's Night Shift video today and it gave me an idea. I could add an inventory to hold items for cleanign the floor and restokcing the shelves. It would make the player return to the storage room's door every time they want to restock a shelf. 
Instead of using regular gameObjects called in the scene, I was thinking of adding them to the canvas so that it would always be in the same position when created. 

I duplicated Day3 to make a Dayy4 scene. Then I went through each day starting with Day3 to add glitchingShelf to the Day 4 to 6. In this loop, the first 2 days are regular shifts. Day 3 is the one that introduces anomalies, starting with 2 glitching shelves. Day 4 sees even more glitches. Day 5 presents the constant and lingering danger of a ghost that will kill you. Day 6, the last day of the shift, has the ghost phasing in and out of view. The uncertanty of the ghost's presence can create tension because you won't be able to see it until you're within it's range.

I downloaded the [box.png](https://www.vecteezy.com/png/73046249-pixel-cardboard-box-package-icon-for-delivery-and-shipping-illustration) and the [mop.png](https://www.vecteezy.com/png/72636723-pixel-art-broom-for-cleaning-enthusiasts) from vecteezy.com. 

I prepared the inventory squares for the box and mop, each having an UI image to be setActive when the mop or box is picked up. I used the same method I used for to trigger the collider with a bool playerOver, and called the MopOver.cs in the cleaning.cs update. 
SpriteRender controls whether the sprite is visible or not, with mopRender.enable = false when picked up and mopRender.enable = true when dropped. Similarly with the mopCollider, this will call back the mop's collider so that its active again after being drop.
As of now, the player can only clean the floor if they picked up the mop. To drop the mop, I used the tabkey to enable the mop sprite in the player's position with trasnform.position = player.position. 

Since it works, I copy pased the Day1 mop into the rest of the day scenes.

I repeated the same for the box, colliding with the boxTrigger in the scene to call the boxUI in the canvas. I had a bit of issue at first. The debug message triggered but the boxUI load. I only realised my mistake when I looked at my Canvas prefab and saw that I hadn't created an image, but dragged the sprite into the canvas. That wa the reason it wouldn't appear.
After fixing this issue, I incorporated the BoxOver.hasBox into the Restock.cs update so that the player needs the box to restock the shelves. I added a BoxUIImage in the BoxOver to call the boxUI, so that it can be called in Restock.cs to destroy both the arrow and make the boxUI invisible.

Vadim recommended to make it possible to walk through glitching shelves and add an icon or srptie to let players know where to pick up the boxes.

I moved the storage door trigger to an actual box at the front of the store so that players know where to pick boxes up. I added Keybind texts, so when the player collides with trash without a mop it'll tell you to pick up the mop and pick up a box if the player doesn't have a box when interacting with shelves.

Before I took a break, I made a Ending scene with End script to return to the start scene to replay the loop.

I added an if statement in the ClockOut.cs that loads the End scene if the currentDay === 6.

The last thing I did today, is removing the arrowcues location and remove the rigidbody2D for glitching shelves. Players cna now walk through them. I also increased the ghost count in days. 
- Day 4 has a ghost.
- Day 5 has 2 ghosts.
- Day 6 has 2 always visible ghosts and 1 vanishing ghost.
My aim was to make the playthrough more dificult with multiple enemies. 

___

### Dec 4

I'm planning on finishing this today. I realised one thing while scaling my Unity scene, the canvas didn't scale to fit the screen size. So I looked online to see fi there was a way to do it and google told me I had to use Canvas Scale. I changed the UI scale mode to scale with screen, typed in 1920 x 1080 resolution and adjusted the match to width or height to 0.5. 
With that, the last thing I need is to add audio to my prototype.

I downloaded these audios:
- [Sweeping](https://freesound.org/people/BeaconStudio/sounds/856644/)
- [Bottle Clink](https://freesound.org/people/schoman3/sounds/506913/)
- [Ghost Moan](https://freesound.org/people/Billy_Storm/sounds/164285/)
- [Footstep](https://freesound.org/people/DWOBoyle/sounds/458367/)
- [Retro music](https://freesound.org/people/DominikBraun/sounds/483502/)
- [Box sound](https://freesound.org/people/DominikBraun/sounds/483502/)
- [Lose music](https://freesound.org/people/Volvion/sounds/324088/)

For the box, mop, restocking and ghost, I created empty objects in the scene with to call the audio object in their respective task. I used public AudioSource to call the object and (sound).Play(); when the keybind is pressed.
Cleaning took me a differnt path, I had to create a game object in Player with the sweep soun, then call it in cleaning with GameObject.Find("Sweep").GetComponent<AudioSource>();. I ran into the issue that I couldn't call an audio if it were a prefab and the trash sprite is a prefab so it can't find the scene audio without being placed in it first. This method sovles the issue, going straight to find the gameobject wihtout me having to assign it manualy. 
The start, lose, win and end scenes have an emptu object assigned since the music plays on loop. 
The store also plays the retro music on loop as backgroudn music.

The hardest part the player footsteps. I wanted to reuse the footstep script from the CART315FirstPerson, but I couldn't just attach it to my player prefab. So I tried to adapt it to fit my new script. 

I starrted by replacing variables that I didn't have with those I had, like the private FPController _player; with private PlayerMovement _player; and private Rigidbody2D _rigidBody;. In turn those variables also chane the rest of the script that used the previously assigned names.
Since I didn't need the movement if statements used for the previous prototype, I replaced it with _player == null || _rigidBody == null || _player.direction == Vector2.zero. 
I tried it once, like this and it wouldn't work, the audio wouldn't play and an error popped up in the console. I didn't really know what else I was missing, so I pasted it into ChatGPT. I asked it to explain what my mistake was. It told me that the way the movement distance was measure needed to be changed: _distance += _player.GroundDistanceThisFrame;. It recommended to use _rigidBody.linearVelocity.magnitude * Time.deltaTime. This fixed the problem I had, and now it works.
All that was left was to adjust the distance and volume. 

To save me time, I had AI write comments for all my scripts without changing my code. I also changed the time from 7:00 to 9:00 so players have a shorter time to complete all tasks, because I felt like 5 minutes gave players too much time to complete the tasks so I shortened it to 2 minutes.
I play-tested the whole week with 2 mintues, and most of the time, I was able to finish with at least 30 seconds to spare. It works and is finalised.
With all this, I think I'm done with this prototype.