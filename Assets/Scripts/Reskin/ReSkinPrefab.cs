using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReSkinPrefab : MonoBehaviour
{
    public Reskin skin;
    private SpriteRenderer render;
    void Start()
    {
        render = GetComponent<SpriteRenderer>();
        render.sprite = skin.texture;
    }
}
