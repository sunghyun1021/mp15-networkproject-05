using System;
using Unity.Netcode;
using UnityEngine;

[Serializable]
public struct PlayerPrefabContext
{
    public string SkinName;
    public RenderTexture SkinImage;
    public NetworkObject PlayerPrefab;
}
