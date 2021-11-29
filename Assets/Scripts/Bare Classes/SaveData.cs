using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class SaveData
{
    public int Money = 0;
    public int MaxLevelReached = 0;
    public int MaxScore = 0;
    public int CurrentKnifeIndex = 0;
    public List<int> KnifeCollectionIndexes = new List<int>() { 0 };
    public long LastTimeRewardedVideoWatched = 0;
}
