using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIManager : MonoBehaviour
{
    public static AIManager instance;

    void Awake()
    {
        instance = this;
    }

    private void AutoMoveToHex(Unit unit)
    {
        unit.ShowHideSprite(true);

        if (unit.DestinationHex != null)
            unit.CheckMoveToDestination();
        else if (unit.Faction.AtPeaceWithPlayer == false)
        {
            Unit playerUnit = TryToFindPlayerUnit(unit);

            if (playerUnit != null)
                unit.AttackUnit(playerUnit.CurHex, playerUnit);
            else
                RandomMoveOneHex(unit);
        }
        else
            RandomMoveOneHex(unit);
    }

    private IEnumerator EnemyUnitMoves()
    {
        GameManager gm = GameManager.instance;
        foreach (Faction faction in gm.Factions)
        {
            gm.ResetAllUnits(faction);

            if (faction == gm.PlayerFaction)
                continue;

            // Iterate over a copy: units can die in combat while we are looping.
            foreach (Unit unit in new List<Unit>(faction.Units))
            {
                if (unit == null || unit.CurHex == null)
                    continue;

                if (unit.UnitStatus == UnitStatus.OnBoard)
                    continue;

                bool seen = unit.CurHex.Visible;
                gm.SelectAiUnit(unit);

                if (seen)
                    CameraController.instance.MoveCamera(unit.CurPos);

                AutoMoveToHex(unit);

                // Only pause for units the player can actually see; the AI turn used to
                // take 0.1s for each of the ~100 hidden native units.
                if (seen)
                    yield return new WaitForSeconds(0.15f);
            }
            yield return null;
        }

        // Let the last moves finish before handing control back.
        yield return new WaitForSeconds(0.3f);

        gm.GameTurn++;
        //New Turn Dialog and Focus on Player's unit
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        gm.StartNewTurn();
    }

    public void StartAITurn()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        StartCoroutine(EnemyUnitMoves());
    }

    public void RandomMoveOneHex(Unit unit)
    {
        Hex anyHex = null;

        int n = Random.Range(0, 6);

        //Move
        anyHex = HexCalculator.FindHexByDir(unit.CurHex, (HexDirection)n, GameManager.instance.AllHexes);

        if (anyHex == null)
            return;

        Unit otherUnit = HexCalculator.CheckIfThisHexHasOtherFactionUnit(anyHex, unit.Faction);

        if (otherUnit == null) //No other faction's unit in that hex
        {
            AIUnitPrepareToMove(unit, anyHex);
        }
        else if (otherUnit.Faction == GameManager.instance.PlayerFaction)//that other unit is player
        {
            if (!unit.Faction.AtPeaceWithPlayer && unit.CanAttack(otherUnit))
                unit.AttackUnit(anyHex, otherUnit);
            // at peace: just stay put
        }
        // Another AI faction: stay put. Random wandering used to start wars between
        // every native tribe and European AI, wiping out units all over the map and
        // spamming the player with battle reports.
    }

    private void AIUnitPrepareToMove(Unit unit, Hex targetHex)
    {
        // Virtual dispatch picks the Land/Naval rules.
        unit.PrepareMoveToHex(targetHex);
    }

    // Hostile AI looks for player units in the neighbouring hexes (it used to look only
    // in its own hex, so it practically never attacked).
    private Unit TryToFindPlayerUnit(Unit unit)
    {
        Faction player = GameManager.instance.PlayerFaction;
        foreach (Hex hex in HexCalculator.GetHexAround(GameManager.instance.AllHexes, unit.CurHex))
        {
            foreach (Unit other in hex.UnitsInHex)
            {
                if (other != null && other.Faction == player && other.UnitStatus != UnitStatus.OnBoard
                    && unit.CanAttack(other))
                    return other;
            }
        }
        return null;
    }
}
