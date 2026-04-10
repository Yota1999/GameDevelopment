using Godot;
using System;

public partial class Boar
{

    /// <summary>
    /// 野猪受击
    /// </summary>
    /// <param name="damage">伤害值（来源：HitBox————> onAreaEntered ————> damageInstance）</param>
    private void onHurtBoxEntered(Damage damage)
    {
        _pendingDamage = damage;
    }
}
