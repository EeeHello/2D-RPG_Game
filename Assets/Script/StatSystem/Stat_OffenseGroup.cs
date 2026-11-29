using System;
using UnityEngine;

[Serializable]
public class Stat_OffenseGroup
{

    public Stat attackSpeed;

    // Phys DMG
    public Stat physicalDamage;
    public Stat critDamage;
    public Stat critChance;

    public Stat armorReduction;

    // Elemental DMG
    public Stat fireDMG;
    public Stat iceDMG;
    public Stat lightningDMG;
}

