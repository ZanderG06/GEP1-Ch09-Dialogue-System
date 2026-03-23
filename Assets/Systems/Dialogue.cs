using UnityEngine;

[System.Serializable]
public class Dialogue
{
    public string name;

    [TextArea(1, 3)]
    public string[] sentences;
}
