using UnityEngine;

[CreateAssetMenu(fileName ="NPCstats", menuName =" create stats",order =1)]
public class NPCstats : ScriptableObject

{
    [SerializeField] private NPCtype _type;
    [SerializeField] private NPCname _name;
    [SerializeField] private int _health;
    [SerializeField] private int _attack;
    [SerializeField] private float _speed;
    public int Health=> _health;
    public int Attack => _attack;
    public float Speed => _speed;
    public NPCtype Type => _type;
    public NPCname Name => _name;

}
public enum NPCtype
{
    enemy=0,
    friendly=1
}
public enum NPCname
{
    Zhenya=0,
    Vanya=Consts.enemyStart+1
}
public static class Consts
{
    public  const int enemyStart = 500;
}