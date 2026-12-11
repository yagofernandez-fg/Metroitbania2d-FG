using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

[Serializable]
public class GameData
{
    [Header("Vida")] 
    [SerializeField] private float life;
    [SerializeField]private float maxLife;
    private bool Isdeath = false;
    [SerializeField] private int potionCount;
    [SerializeField] private int maxPotions;
    [Header("Mana")] 
    [SerializeField] private float mana;
    [SerializeField]private float maxMana;
    [Header("Movility")]
    [SerializeField]private float maxJump;
    [SerializeField]private bool hasDash = false;
    [Header("Damage")]
    [SerializeField]private float dmg;
    [SerializeField]private float magicDmg;
    [Header("Currensy")]
    [SerializeField]private int currency;
    [SerializeField] private int timesBuyDefence = 0;
    [SerializeField] private int timesBuyAttack = 0;
    
    [Header("SaveData")]
    [SerializeField] private string Sceneloc; 
    [SerializeField] private Vector3 SpawnPoints;
    [SerializeField] private bool boss1Defeted;
    [SerializeField] private bool questGiven,questCompleted,canBrakeWalls;
    [SerializeField] private bool boss1D,boss2D,boss3D;
    [SerializeField] private bool isLampColected;
    [SerializeField] private bool canCastMagic;


    public GameData()
    {
        this.life = 10;
        this.maxLife = 10;
        Isdeath = false;
        this.potionCount = 3;
        this.maxPotions = 3;
        this.mana = 5;
        this.maxMana = 5;
        this.maxJump = 1;
        this.dmg = 1.5f;
        this.currency = 0;
        Sceneloc = "StartLvl";
    }
    public int TimesBuyDefence
    {
        get { return timesBuyDefence; }
        set { timesBuyDefence = value; }
    }
    public int TimesBuyAttack
    {
        get { return timesBuyAttack; }
        set { timesBuyAttack = value; }
    }


    public bool CanCastMagic
    {
        get { return canCastMagic; }
        set { canCastMagic = value; }
    }

    public bool IsLampColected
    {
        get { return isLampColected; }
        set { isLampColected = value; }
    }

    public bool Boss1D
    {
        get { return this.boss1D; }
        set { boss1D = value; }
    }
    public bool Boss2D
    {
        get { return this.boss2D; }
        set { boss2D = value; }
    }
    public bool Boss3D
    {
        get { return this.boss3D; }
        set { boss3D = value; }
    }


    public bool IsBoss1Defeted
    {
        get { return boss1Defeted; }
        set { boss1Defeted = value; }
    }

    public bool CanBrakeWalls
    {
        get { return canBrakeWalls; }
        set { canBrakeWalls = value; }
    }
    
    public bool IsQuestGiven
    {
        get { return questGiven; }
        set { questGiven = value; }
    }

    public bool IsQuestCompleted
    {
        get { return questCompleted; }
        set { questCompleted = value; }
    }

    public int MaxPotions
    {
        get { return maxPotions; }
        set { maxPotions = value; }
    }

    public float Life
    {
        get { return life; }
        set { life = value; }
    }
    
    public float MaxLife
    {
        get { return maxLife; }
        set { maxLife = value; }
    }

    public bool IsDeath
    {
        get { return Isdeath; }
        set { Isdeath = value; }
    }

    public float Mana
    {
        get { return mana; }
        set { mana = value; }
    }

    public float MaxMana
    {
        get { return maxMana; }
        set { maxMana = value; }
    }
    public float MaxJump
    {
        get { return maxJump; }
        set { maxJump = value; }
    }

    public float Dmg
    {
        get { return dmg; }
        set { dmg = value; }
    }
    
    public int Currency
    {
        get { return currency; }
        set { currency = value; }
    }
    
    public int PotionCount
    {
        get { return potionCount; }
        set { potionCount = value; }
    }

    public string SceneLoc
    {
        get { return Sceneloc; }
        set { Sceneloc = value; }
    }
    public Vector3 SpawnPoint
    {
        get { return SpawnPoints; }
        set { SpawnPoints = value; }
    }

    public float MagicDmg
    {
        get { return magicDmg; }
        set { magicDmg = value; }
    }

    public bool HasDash
    {
        get { return hasDash; }
        set { hasDash = value; }
    }
}
