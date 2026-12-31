using Unity.Netcode;
using UnityEngine;

[CreateAssetMenu(fileName = "LobbyProperties", menuName = "Scriptable Objects/LobbyProperties")]
public class LobbyProperties : ScriptableObject
{
    public string StateKey = "STATE_KEY";
    public string Ready = "READY";
    public string Wait = "WAIT";
    public string Host = "HOST";

    public string NameKey = "NAME_KEY";

    public string SkinKey = "SKIN_KEY";
    public PlayerPrefabContext[] SkinNames;

    public RenderTexture SearchSkinByName(string name)
    {
        for(int i = 0; i < SkinNames.Length; i++)
        {
            if (SkinNames[i].SkinName == name) return SkinNames[i].SkinImage;
        }

        return null;
    }

    public NetworkObject SearchPrefabByName(string name)
    {
        for (int i = 0; i < SkinNames.Length; i++)
        {
            if (SkinNames[i].SkinName == name) return SkinNames[i].PlayerPrefab;
        }

        return null;
    }
}
