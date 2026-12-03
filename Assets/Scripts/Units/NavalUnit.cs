using System.Collections.Generic;
using UnityEngine;

public enum NavalUnitType
{
    Caravel,
    Merchantman,
    Galleon,
    Privateer,
    Frigate,
    ManOWar
}

public class NavalUnit : Unit
{
    [SerializeField]
    private NavalUnitType navalUnitType;
    public NavalUnitType NavalUnitType { get { return navalUnitType; } set { navalUnitType = value; } }

    [SerializeField]
    private bool armed = false;

    [SerializeField]
    private int cargoHoldNum;
    public int CargoHoldNum { get { return cargoHoldNum; } }

    [SerializeField]
    private List<LandUnit> passengers = new List<LandUnit>();
    public List<LandUnit> Passengers { get { return passengers; } set { passengers = value; } }

    [SerializeField]
    private GameObject passengerParent;
    public GameObject PassengerParent { get { return passengerParent; } }

    [SerializeField]
    private List<Cargo> cargoList = new List<Cargo>();
    public List<Cargo> CargoList { get { return cargoList; } set { cargoList = value; } }

    public void UnitInit(GameManager gameMgr, Faction fact, NavalUnitData data)
    {
        base.gameMgr = gameMgr;
        faction = fact;
        flagSprite.sprite = fact.ShieldIcon;

        unitName = data.unitName;
        movePointMax = data.movePointMax;
        movePoint = data.movePointMax;
        strength = data.strength;
        visualRange = data.visualRange;
        unitSprite.sprite = data.shipIcon;

        navalUnitType = data.navalUnitType;
        armed = data.armed;
        cargoHoldNum = data.cargoHoldNum;
    }

    public override void PrepareMoveToHex(Hex targetHex) //Begin to move by RC or AI auto movement
    {
        if (targetHex == null)
            return;

        // Ships stay on water, except to dock in one of their own colonies.
        // (Checked before moving: the old code started the move and then snapped
        // the ship back, which could also cancel a move already in progress.)
        if (targetHex.HexType != HexType.Ocean)
        {
            if (!targetHex.HasTown || targetHex.Town == null || targetHex.Town.Faction != faction)
                return;
        }

        base.PrepareMoveToHex(targetHex);
    }

    public override void StayOnHex(Hex hex)
    {
        base.StayOnHex(hex);

        passengers.RemoveAll(p => p == null);
        foreach (LandUnit passenger in passengers)
        {
            //Remove passenger from old ocean hex
            if (passenger.CurHex != null)
                passenger.CurHex.UnitsInHex.Remove(passenger);
            //Add passenger to new ocean hex
            if (!hex.UnitsInHex.Contains(passenger))
                hex.UnitsInHex.Add(passenger);

            passenger.CurHex = hex;
            passenger.CurPos = hex.Pos;
            passenger.transform.position = hex.Pos;
        }

        gameMgr.CheckUnmetFaction(this);

        gameMgr.CheckShipToEurope(this);

        if (faction == gameMgr.PlayerFaction)
            gameMgr.CheckIfFoundNewLand(hex);

        if (destinationHex != null)
            CheckMoveToDestination();
    }

    public int AddCargo(int id, Cargo newCargo)
    {
        //Debug.Log($"i:{id}, count:{cargoList.Count}");

        if (newCargo == null || newCargo.Quantity <= 0)
            return newCargo == null ? 0 : newCargo.Quantity;

        // Merge into the hold the player dropped on when it already carries this good.
        if (id >= 0 && id < cargoList.Count && cargoList[id].ProductID == newCargo.ProductID && cargoList[id].Quantity < 100)
        {
            int room = 100 - cargoList[id].Quantity;
            int moved = Mathf.Min(room, newCargo.Quantity);
            cargoList[id].Quantity += moved;
            return newCargo.Quantity - moved;
        }

        if (cargoList.Count + passengers.Count < cargoHoldNum) //a space left (passengers use holds too)
        {
            int load = Mathf.Min(100, newCargo.Quantity);
            cargoList.Add(new Cargo(newCargo.ProductID, load));
            return newCargo.Quantity - load;
        }

        //all holds taken (by other goods or passengers): nothing loaded
        return newCargo.Quantity;
    }
}
