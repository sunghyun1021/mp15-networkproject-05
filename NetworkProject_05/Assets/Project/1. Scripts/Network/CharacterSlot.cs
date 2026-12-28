using System.Threading.Tasks;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.UI;

public class CharacterSlot : MonoBehaviour
{
    public Button CharacterSelectButton;
    private LobbyProperties _lobbyProperty;
    private PlayerPrefabContext _playerPrefabContext;

    public void InitSlot(LobbyProperties lobbyProperties, PlayerPrefabContext playerPrefabContext)
    {
        _lobbyProperty = lobbyProperties;
        _playerPrefabContext = playerPrefabContext;
    }

    public async Task SetIconPropertyAsync(ISession session)
    {
        try
        {
            IPlayer player = session.CurrentPlayer;

            player.SetProperty(
                _lobbyProperty.SkinKey,
                new PlayerProperty(_playerPrefabContext.SkinName, VisibilityPropertyOptions.Member)
                );

            await session.SaveCurrentPlayerDataAsync();
        }
        catch (SessionException e)
        {
            Debug.Log($"{name} : 플레이어 아이콘 설정 오류 - {e.Error} / {e.Message}");
        }
    }

    public void SetInteractable(bool interactable)
    {
        CharacterSelectButton.interactable = interactable;
    }

    public RenderTexture GetSlot()
    {
        return _playerPrefabContext.SkinImage;
    }
}
