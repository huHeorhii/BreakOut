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
|1|Blank File Directory|Same behaviour as on MacCatalyst|TODO|
|2|File Saving|Same behaviour as on MacCatalyst|TODO|
|3|File Reading|Same behaviour as on MacCatalyst|TODO|
|4|Corrupt File Processing|Same behaviour as on MacCatalyst|TODO|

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
|1|Clear all 3 levels|Same behaviour as 5R in MacCatalyst/Android|TODO|
```
```
