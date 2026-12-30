using Firebase.Database;
using UnityEngine;

[CreateAssetMenu(fileName = "FirebaseReference", menuName = "Scriptable Objects/FirebaseReference")]
public class FirebaseReference : ScriptableObject
{
    [Header("Path")]
    [SerializeField] private string _path;

    public DatabaseReference Value => GetRefrence();

    private DatabaseReference GetRefrence()
    {
        if(FirebaseDatabase.DefaultInstance == null)
        {
            Debug.LogError($"{name} : 레퍼런스를 불러올 수 없음.");
            return null;
        }

        return FirebaseDatabase.DefaultInstance.GetReference(_path);
    }
}
