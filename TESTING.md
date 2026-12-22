# Save/Load file test cases

## MacCatalyst check

| # | Case | Expected | Result |
| :-: |:-:|:-:|:-:|
|1|Blank file directory| HighScore 0; Not corrupt; No files in directory | As Expected |
|2|File saving|savedata.json in a readable format in AppData directory; Saved HighScore 123;| As Expected|
|3|File reading|savedata.json is read and deserealized; HighScore 123; Not corrupt|As Expected|
|4|Corrupt file processing|Invalid savedata.json is read and renamed into savedata.json.crpt; HighScore 0; Corrupt| As expected|
|5|Restart after corruption|No savedata.json, but with savedata.json.crpt present; HighScore 0; Not Corrupt|As Expected|
|6|0-byte savedata|Isn't a valid .json, will be marked as corrupt; HighScore 0; Corrupted;|As Expected|
|7|Wrong type of field|Incorrect field ("HighScore": "abc") is treated as corrupt; HighScore 0; Corrupt;|As Expected|
|8|'null' literal in the file|Should be treated as null, causing a default case to fire. HighScore 0; Not Corrupt;|As Expected|
|9|Missing fields|'{}' .json is valid; Missing fields are set to default values; HighScore 0; Not Corrupt|As Expected|
|10|Additional Fields|Given {"HighScore": 5, "Foo": 10}, extra unused fields shall be ignored; Highscore 5; Not Corrupt|As Expected|

#### Case-by-case explanation
```
 1.  Not corrupted and HighScore is 0. 
 
 2.  Save file is .json and is in a readable format.
 
 3.  Save file opens and shows 123 as the high score.
 
 4.  Save file opens, marked as corrupt and is renamed into .json.crpt
 
 5.  Save file is not opened, as it does not exist. Not corrupted, highscore 0.
 
 6.  Was treated as corrupt. Renamed into .json.crpt
 
 7.  Same as 6.
 
 8.  Treated as the null case defined in code. Not corrupt, highscore 0.
 
 9.  Not corrupted, is blank.
 
10.  Not corrupted, highscore is 5; Extra field is present, but ignored.
```

## Android Release check

|#|Case|Expected|Result|
|:-:|:-:|:-:|:-:|
|1|Saving|Same behaviour as on MacCatalyst|As Expected|
|2|Loading|Same behaviour as on MacCatalyst|As Expected|

#### Case-by-case explanation
```
 1. Check MacCatalyst CBCE 2.
 
 2. Check MacCatalyst CBCE 3.
```

## Windows check

|#|Case|Expected|Result|
|:-:|:-:|:-:|:-:|
|1|Blank File Directory|Same behaviour as on MacCatalyst|As Expected|
|2|File Saving|Same behaviour as on MacCatalyst|As Expected|
|3|File Reading|Same behaviour as on MacCatalyst|As Expected|
|4|Corrupt File Processing|Same behaviour as on MacCatalyst|As Expected|

#### Case-by-case explanation
```
 1. Check MacCatalyst CBCE 1.
 
 2. Check MacCatalyst CBCE 2.
 
 3. Check MacCatalyst CBCE 3.
 
 4. Check MacCatalyst CBCE 4.
```
# ProgressService tests

## Loading tests

|#|Case|Expected|Result|
|:-:|:-:|:-:|:-:|
|1|No existing file|HighScore is 0; No alert|As Expected|
|2|File from previous section|HighScore is 123|As Expected|
|3|Garbage file|Alert **once**; HighScore is 0; No second alert|As Expected|

#### Case-by-case explanation

```
 1. The program does not crash/alert. It uses default values set in the service, including HighScore.
 
 2. The file that contains "HighScore": 123 properly transfers information, with it displayed on the main screen.
 
 3. Garbage file with random characters makes the main page display the error alert, but does not crash the program and sets the default values. When going to game page and back, the alert is not displayed again
```

## Loading edge case tests (checked via the savedata.json)

|#|Case|Expected|Result|
|:-:|:-:|:-:|:-:|
|1|"Levels" is null|No crash; 3 empty levels; HighScore is kept|As Expected|
|2|"Levels" is []|Same as 1|As Expected|
|3|2 sequential "Levels" entries|The first 2 entries are stored, the 3rd is an empty level|As Expected|
|4|5 sequential "Levels" entries|The first 3 entries are stored, the others are discarded|As Expected|
|5|"Levels" contains a null entry|The null entry is replaced with an empty level, the others are stored|As Expected|
|6|"Version" is 99|The version gets overwritten to 1 on loading; Does not break|As Expected|

#### Case-by-case explanation

```
 1. The program does not crash and the file is set to default with the exception of the high score that was set previously.
 
 2. Same as 1.
 
 3. The levels that were saved in the file are transfered, while the missing ones are new empty ones.
 
 4. The levels that were not outside of defined bounds are saved, while the others are unused.
 
 5. The null entry does not crash the program and the level is set to the default values.
 
 6. The version does not affect the current program much, the values stored in previously defined fields are transfered, while the version is overwritten to 1 (current version of the format as of Dec 18).
```

# Saving Game Progress

```
 Tests started with an empty savedata.json and only 1 brick per each level
```
## Saving initiated by GamePage

|#|Case|Expected|Result|
|:-:|:-:|:-:|:-:|
|1|Only 1st level completed, then quit|Best score for level saved; HighScore is 0|As Expected|
|2|Clear 1st level, lose level 2|Best score for level 2 is not saved; Highscore is saved|As Expected|
|3|Clear 1st level with a lower score|Previous best score for level is unchanged|As Expected|
|4|Lose on level 2 with a lower score|Previous high score for game is unchanged|As Expected|
|5|Clear all 3 levels|Levels 2 and 3 marked as complete; High score is saved if higher|As Expected; With A But|
|6|Restart from previous game|After C6, restart the game; The score and level score are 0|As Expected|
|7|Quit to menu while playing|Progress for the level/game is not saved|As Expected|

```
 1. The level is marked as complete in the JSON file, and contains the best score of 300. Other levels are unaffected and High Score is not set.
 
 2. The second level is not marked as saved, and its score is not saved to the JSON file. The score obtained from the first level is saved as the High Score (300 in this case).
 
 3. Since only the best score for the level is saved, the lower score is not saved. 200 points that were obtained (by losing a life) did not overwrite the 300 previously saved.
 4. Done immediately after 3. High Score remains at 300 and does not get overwritten to 200, as it is lower.
 
 5. The game was cleared with the High Score of 1200. It does get saved in the file, and is displayed on the main menu page. BUT: Since the game saves both the level data and the game data at the same time, it makes the game page display an alert.
 
 6. The scores displayed in the game page are 0, meaning that the scores saved in the game engine are also all 0.
 
 7. The game design is that the game and level progress is not saved if you quit to menu. The file reflects the design choice.
```


## Retry of test 5
|#|Case|Expected|Result|
|:-:|:-:|:-:|:-:|
|R5|Clear all 3 levels|Same expectation as 5 above|As Expected|

```
 R5. The game now adheres to the expectations as 5 above, without BUTs. The alert/debug message was caused by SaveAsync<> being run twice at the same time. It did save on MacCatalyst/Andoid as they have a different approach to files. Windows would not have saved the high score. This was fixed using semaphore.
```

## Windows check

|#|Case|Expected|Result|
|:-:|:-:|:-:|:-:|
|1|Clear all 3 levels|Same behaviour as 5R in MacCatalyst/Android|As Expected|

# Level select and progress tracking
```
Tests started with savedata.json deleted. The levels are replaced for easier testing.
```
|#|Case|Expected|Result|
|:-:|:-:|:-:|:-:|
|1|Fresh save|Level 1 is unlocked, the rest are blocked|As Expected|
|2|Trying to open a locked level|Nothing happens|As Expected|
|3|Clear Level 1, return|Level 1 is completed and has its best score displayed|As Expected|
|4|Start at Level 2|Level 2 is opened; If completed, the level's best score is displayed|As Expected|
|5|Lose Level 2|Displays a game over message and prompts to restart the level|Restarts the game and sets to campaign|
|6|Selecting the same level again|The level opens both times|As Expected|
|7|Corrupt save|Alert in the menu page, the game does not crash and behaves like a new save|As Expected|
|8|Incomplete level data in savedata.json|Program does not crash, Level 1 is marked as complete, Level 2 is unlocked, Level 3 is locked|As Expected|
|9|Campaign mode progresses|When choosing "Play", the levels progress unlike in level selection|As Expected|
```
 1. The game starts with a fresh save, with the first level open, while the rest are locked.
 
 2. The option is clickable, providing visual feedback, but does not go through to the level.
 
 3. The level is marked as cleared. The level does not progress further and when going back to the level menu, the first level is marked as complete, its best score is displayed in the block and level 2 is unlocked.
 
 4. The second level is opened, can be played through, and repeats the same story as the first level. (Win = score is saved and level 3 is unlocked).
 
 5. Instead of restarting the level, the engine starts a breakout campaign. This means that the game over state does not check if the current game is campaign or not. TODO: fix this.
 
 6. Going into the level, leaving and choosing the level again shows no abnormal behaviour. The level loads and the user can play it.
 
 7. The save is marked as corrupt, the program does not crash, the game progress is reset and the game state is identical to the fresh save from the very beginning.
 
 8. Empty level data is replaced with new level data when loading the save file. This prevents the program from crashing and lets the game from progressing properly.
 
 9. The campaign does not get stuck in the level, and it progresses to the next level as expected.
```

## Retry of test 5

|#|Case|Expected|Result|
|:-:|:-:|:-:|:-:|
|R5|Lose Level 2|Same as 5 above|As Expected|

```
 R5. The game now does not switch from single level mode to campaign when losing. With it now restarting in that level as expected.
```

**NOTE:** The game does call GameEnded event in single level mode. This is done **intentionally**. It only saves **per-level highscore**.

# Settings save/load testing
|#|Case|Expected|Result|
|:-:|:-:|:-:|:-:|
|1|Missing File|Default values|As Expected|
|2|Change all settings and save|All settings restored from file in the page|As Expected|
|3|Theme Change|Change is immediately reflected in the app|As Expected|
|4|Garbage File Info|Alert, restore defaults|As Expected|
|5|Difficulty set to invalid number|Set to Normal in the object|As Expected|
|6|Open and close without changes|Nothing changes in the file|As Expected|
|7|Revert after changes|Settings get back to their previous values|As Expected|
|8|Change then press back on android|Old values in the options|As Expected|
```
 1. This is what happens when first opening the game. 
 
 2. When pressing save, a settings.json file appears in the directory with saved values in it. When reopening the settings page, options remain the ones that were chosen.
 
 3. Theme change is done immediately; when chaning to light theme, the app takes on the default maui light theme, same with dark theme. Changing to system ("Unspecified" in the enum) makes the app take on the same theme as the system (Light for android and dark for maccatalyst for me).
 
 4. When the file loads, alerts on the main menu page and restores to defaults set in the settings service. The file is isolated as expected as well.
 
 5. The settings service sets the difficulty level to its default as defined. The same thing happens with other enum fields in the game settings object.
 
 6. The settings stay the same, even if some settings were changed. They all revert back to their previous value if the user does not save them. NEW: The settings page also shows a label that indicates if any changes were done to the settings. Does not disappear if the change is reverted back, and I do not see the point in doing so.
 
 7. The revert button sets the state of the settings before they were modified, as expected. This is not a restore defaults button, also see no point in making one.
 
 8. The behaviour is the same as 6; The file does not change and previous values set in the settings are reverted back to.
```

# Layout scaling test

|#|Case|Expected|Result|
|:-:|:-:|:-:|:-:|
|1|Android Portrait|Visible without scrolling|As Expected|
|2|Android Landscape|Visible, possibly with scrolling|As Expected|
|3|MacCatalyst Windowed|Visible, possibly with scrolling|As Expected|
|4|MacCatalyst Fullscreen|Content centered, buttons stay reasonable size|As Expected, but...|
```
 1. The buttons are visible and look okay in portrait. 
 
 2. The buttons are also visible and look okay in landscape.
 
 3. The buttons look just like in android portrait.
 
 4. Since the screen is larger, the buttons look a little small in fullscreen. Minor point.
```

# Setting utilization test
|#|Case|Expected|Result|
|:-:|:-:|:-:|:-:|
|1|Easy difficulty|Text is green, starting lives are 5, ball speed is reduced, score obtained is reduced|As Expected|
|2|Normal difficulty|Text is white, starting lives are 3, ball speed is standard, score obtained is standard|As Expected|
|3|Hard difficulty|Text is red, starting lives are 1, ball speed is increased, score obtained is increased|As Expected|
|4|Paddle colour|Paddle changes colour based on the choice saved in the settings|As Expected|
|5|Haptic activation on brick break|Haptics activate on android when a brick is broken|As Expected|
|6|Haptic activation on windows|Activation of haptics on windows shouldn't crash the app|TODO|
```
 1. When starting a game, the information text is green, lives are set to 5. When launching the ball, it is slower than one defined by the level. When a ball breaks a brick, the score obtained is halved (equivalent to PointsPerBrick being 50). Since lives that are considered for the score are clamped between 1 and 3, the difference between easy and normal is bigger.
 
 2. When starting a game, the information text is white, lives are set to 3. When launching the ball, it has the same speed as one defined by the level. When a ball breaks a brick, the score obtained is normal (equivalent to PointsPerBrick being 100 [default]). Live calculation are done the same way as before. 
 
 3. When starting a game, the information text is red, lives are set to 1. When launching the ball, it is faster than the one defined by the level. When a ball breaks a brick, the score obtained is doubled (equivalent to PointsPerBrick being 200). Since the game starts with only one life, lives considered for calculation are 3, as losing a life would lead to a game over anyway.
 
 4. The paddle is filled the colour that is defined in the settings. It has a fallback clause that prevents the paddle from taking on a previous fill color.
 
 5. When a brick breaks, vibration is enabled and the subscribed event is fired, the debug output shows that the event has triggered. When checking emulator logs using 
     
     `adb shell dumpsys vibrator_manager`
     
it shows that the haptics have fired. This should also work on a physical device.

 6. Haptics are not available on windows. The safety guard should prevent haptic feedback from firing, as the brick breaking event is not subscribed to. Cannot check if the behaviour is prevented on maccatalyst, as it has haptic feedback available (but not used). TODO: Check on a windows machine.
```
## Additional check for paddle width
```
 Done separately as was added after tests above were done
```
|#|Case|Expected|Result|
|:-:|:-:|:-:|:-:|
|1|Easy difficulty|Paddle is bigger than default|As Expected|
|2|Normal difficulty|Paddle is the same as default|As Expected|
|3|Hard difficulty|Paddle is smaller than default|As Expected|

```
 1. The paddle is 200 units wide, making paddle aiming easier.
 
 2. The paddle is 150 units wide. This is the default size.
 
 3. The paddle is 100 units wide, making paddle aiming harder.
```

# Image file with FilePicker tests

|#|Case|Expected|Result|
|:-:|:-:|:-:|:-:|
|1|Saved paddle|Paddle image exists after save and restart|As Expected|
|2|Revert paddle|Paddle image that was set before changing is now the current paddle image|As Expected|
|3|Quit after removal|Paddle image is reverted to the image that was there previously|As Expected|
|4|Cancel FilePicker|Paddle image does not change|As Expected|
|5|Fake image file|The file rejects and the previous paddle image does not get overwritten|As Expected|

## Android test

|#|Case|Expected|Result|
|:-:|:-:|:-:|:-:|
|1|Saved paddle|Same as 1|As Expected|
|2|Revert paddle|Same as 2|As Expected|
|3|Quit after removal|Same as 3|As Expected|
|4|Cancel FilePicker|Same as 4|As Expected|
|5|Fake image file|Same as 5|Fail|
```
 The file is treated as a valid png file. The app does not crash and the preview does not show.
```
|#|Case|Expected|Result|
|:-:|:-:|:-:|:-:|
|R5|Fake image file|Same as 5|As Expected|

```
 The test failed as android handles PlatformImage differently. It causes check stream to never be null, meaning the fake image is treated as valid file. Fixed by checking if the width and height of the image are above 0.
```

# Custom paddle rendering tests

|#|Case|Expected|Result|
|:-:|:-:|:-:|:-:|
|1|Image is set|Each difficulty has the paddle stretched to the width of the paddle|As Expected|
|2|Image is not set|Defaults to paddle colour|As Expected|
|3|Restart with image set|Paddle still has the image|As Expected|
|4|Delete the used paddle image in AppData|One alert to the user and fallback to saved colour|As Expected, but...|
|5|Replace the file with broken png|Same as 4, considered invalid file|As Expected, but...|
|6|Start a second game|After the initial failed attempt, no more alert with fallback to colour|As Expected|
```
 4. The image does alert when launching the game, but in settings, it is treated as successful and "Paddle image loaded" message is shown. As soon as the alert shows up, opening the settings shows a "No paddle image loaded, defaulting to colour" messaged then.
 5. Same issue as 4
```

## Redo of tests
|#|Case|Expected|Result|
|:-:|:-:|:-:|:-:|
|R4|Delete the used paddle image in AppData|Same as 4|As Expected|
|R5|Replace the file with broken png|Same as 5|As Expected|
```
 The fail was only notified in the game page, which, upon restart would also alert again, if the paddle image was not removed/replaced. The fix now also displays in the settings page if it was not successful and in the game page it triggers a save, to have the image not be marked as existing/valid
```

# What's left
```
 This is a section that covers miscellaneous things that were done. 
```
|#|Case|Expected|Result|
|:-:|:-:|:-:|:-:|
|1|Compilation|Windows and Android versions compile, don't crash and work stably. One platform's gimmick does not prevent another platform's version from compiling.|As Expected|
|2|Resize|The game pauses if it is needed|As Expected|

# Brief Info Section

## Power-ups
```
 Mix between an "ability" and "dropped power-up". When breaking a brick, there is a 70% chance to get a power-up. Obtain a power-up for some time and enter a cooldown period. The player can get another power-up after the cooldown.
```

|#|Name|What It Does|When It Ends|
|:-:|:-:|:-:|:-:|
|1|Multi-Ball|Adds 3 balls launched from the paddle|The balls stay, the duration is set purely for the player to see that they got Multi-Ball as a power-up|
|2|Wide Paddle|Widens the paddle by half of its width (aka 100, 75 and 50 based on difficulty)|The paddle returns back to its base size|
|3|Slow Motion|Slows down the speed of all balls in the field to 70% of their speed|The balls restore their speed back to normal|

## Flawless Clear
```
 When a player clears a level without losing any lives, the player gets an extra 10.000 points added to their score. Full campaign can earn it trice.
```

## FPS Tracker

```
 GamePage.xaml.cs and GameDrawable.cs contain a FpsLogger object, that helps in tracking the fps while managing game logic and fps while rendering the game view. The static value Enabled is set to false, meaning it does not do any logging. To see logging done during the game, set it to enabled in the FpsLogger file itself.
 
 The output of both loggers:
             GamePage.xaml.cs = Debug output of the program.
             
             GameDrawable.cs  = Rendered to the screen in the bottom-left corner
```

## Known Limitations
```
 When reducing the screen size, best seen in width, to some value less than 400 units, the pause and main menu buttons overlap greatly with the game field. 
 
 Due to how physics were implemented, the ball can do something called "Grazing". It is when a ball barely hits a brick, reduces its durability, but does not change its velocity direction. Although a bug, I do not see how it could be game-breaking and experience-ruining, so I decided to not overthink it.
```