using System;
using UnityEngine;

[System.Serializable]
public class HracData
{
    public string jmeno;
    public int splnenoUkolu;
    public float cas;
    public string datum;
}

[System.Serializable]
public class HracDataList
{
    public HracData[] hraci;
}