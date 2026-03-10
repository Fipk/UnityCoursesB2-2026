using UnityEngine;

[CreateAssetMenu(fileName = "Enemies", menuName = "MyScriptableObject")]
public class MyScriptableObject : ScriptableObject
{
    public string enemyName;
    public int health;
    public int attackDamage;
}
