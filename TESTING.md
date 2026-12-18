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

```
 1. The program does not crash and the file is set to default with the exception of the high score that was set previously.
 2. Same as 1.
 3. The levels that were saved in the file are transfered, while the missing ones are new empty ones.
 4. The levels that were not outside of defined bounds are saved, while the others are unused.
 5. The null entry does not crash the program and the level is set to the default values.
 6. The version does not affect the current program much, the values stored in previously defined fields are transfered, while the version is overwritten to 1 (current version of the format as of Dec 18).
```