using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "TextSequence")]
public class TextSequence : ScriptableObject
{
    public string textSequenceID;
    public bool canBeRetriggered;

    public List<TextNode> nodes;
}