# Save/Load file test cases

## MacCatalyst check

| # | Case | Expected | Result |
| :-: |:-:|:-:|:-:|
|1|Blank file directory| HighScore 0; Not corrupt; No files in directory | As Expected |
|2|File saving|savefile.json in a readable format in AppData directory; Saved HighScore 123;| As Expected|
|3|File reading|savefile.json is read and deserealized; HighScore 123; Not corrupt|As Expected|
|4|Corrupt file processing|Invalid savefile.json is read and renamed into savefile.json.crpt; HighScore 0; Corrupt| As expected|
|5|Restart after corruption|No savefile.json, but with savefile.json.crpt present; HighScore 0; Not Corrupt|As Expected|
|6|0-byte savefile|Isn't a valid .json, will be marked as corrupt; HighScore 0; Corrupted;|As Expected|
|7|Wrong type of field|Incorrect field ("HighScore": "abc") is treated as corrupt; HighScore 0; Corrupt;|As Expected|
|8|'null' literal in the file|Should be treated as null, causing a default case to fire. HighScore 0; Not Corrupt;|As Expected|
|9|Missing fields|'{}' .json is valid; Missing fields are set to default values; HighScore 0; Not Corrupt|As Expected|
|10|Additional Fields|Given {"HighScore": 5, "Foo": 10}, extra unused fields shall be ignored; Highscore 5; Not Corrupt|As Expected|

#### Case-by-case explanation
```
 1. √. Not corrupted and HighScore is 0. 
 2. √. Save file is .json and is in a readable format.
 3. √. Save file opens and shows 123 as the high score.
 4. √. Save file opens, marked as corrupt and is renamed into .json.crpt
 5. √. Save file is not opened, as it does not exist. Not corrupted, highscore 0.
 6. √. Was treated as corrupt. Renamed into .json.crpt
 7. √. Same as 6.
 8. √. Treated as the null case defined in code. Not corrupt, highscore 0.
 9. √. Not corrupted, is blank.
10. √. Not corrupted, highscore is 5; Extra field is present, but ignored.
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

