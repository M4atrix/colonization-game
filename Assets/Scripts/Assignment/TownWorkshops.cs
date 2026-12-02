using UnityEngine;

// Production rules are independent of UI and shared by the runtime and editor checks.
public static class WorkshopRules
{
    public static readonly string[] Names = {"Armory", "Blacksmith's House", "Carpenter's Shop", "Church", "Dock", "Fur Trader's House", "Printing Press", "Rum Distiller's House", "Schoolhouse", "Stable", "Tobacconist's House", "Town Hall", "Warehouse", "Weaver's House", "Stockade", "Custom House"};
    public static readonly int[] Inputs = {14,6,5,-1,-1,4,-1,1,-1,-1,2,-1,-1,3,-1,-1};
    public static readonly int[] Outputs = {15,14,16,-1,-1,12,-1,9,-1,-1,10,-1,-1,11,-1,-1};
    public static readonly LandUnitType[] Experts = {LandUnitType.Gunsmiths,LandUnitType.Blacksmiths,LandUnitType.Carpenters,LandUnitType.Missionaries,LandUnitType.Fishermen,LandUnitType.FurTraders,LandUnitType.Statesmen,LandUnitType.RumDistillers,LandUnitType.FreeColonists,LandUnitType.Ranchers,LandUnitType.Tobacconists,LandUnitType.Statesmen,LandUnitType.FreeColonists,LandUnitType.CottonWeavers,LandUnitType.VeteranSoldiers,LandUnitType.FreeColonists};
    public static int Convert(int[] stock, int input, int output, int limit)
    {
        if(stock == null || input < 0 || input >= stock.Length || output < 0 || output >= stock.Length || input == output || limit <= 0) return 0;
        int amount = Mathf.Min(Mathf.Max(0,stock[input]),limit);
        stock[input] -= amount; stock[output] += amount; return amount;
    }
}

public class TownWorkshops : MonoBehaviour
{
    public LandUnit[] Workers = new LandUnit[16];
    public int Hammers;
    public string LastReport = "Drag an idle unit onto a workshop. Production happens at the end of each turn.";
    public void Release(LandUnit unit)
    {
        for(int i=0;i<Workers.Length;i++) if(Workers[i]==unit) Workers[i]=null;
    }
    public bool Assign(int slot, LandUnit unit)
    {
        var town=GetComponent<Town>();
        if(slot<0 || slot>=16 || WorkshopRules.Inputs[slot]<0 || unit==null || unit.CurHex!=town.CurHex || unit.Faction!=town.Faction || Workers[slot]!=null) return false;
        Release(unit);Workers[slot]=unit;unit.UnitStatus=UnitStatus.WorkInTown;return true;
    }
    public void Produce()
    {
        var town=GetComponent<Town>();
        // Work from opening stock: one unit of ore cannot traverse both workshops in a single turn.
        var available=(int[])town.Warehouse.Clone();var gained=new int[16];
        int total=0;
        for(int i=0;i<16;i++)
        {
            var worker=Workers[i];
            if(worker==null) continue;
            if(worker.UnitStatus!=UnitStatus.WorkInTown || worker.CurHex!=town.CurHex || worker.Faction!=town.Faction){Workers[i]=null;continue;}
            int input=WorkshopRules.Inputs[i],output=WorkshopRules.Outputs[i];
            if(input<0)continue;
            int rate=worker.LandUnitType==WorkshopRules.Experts[i]?6:3;
            int amount=Mathf.Min(Mathf.Max(0,available[input]),rate);
            available[input]-=amount;
            if(output==16)Hammers+=amount;else gained[output]+=amount;
            total+=amount;
        }
        for(int i=0;i<16;i++)town.Warehouse[i]=available[i]+gained[i];
        LastReport=total>0?$"Workshops produced {total} goods this turn. Hammers: {Hammers}":"Workshops need assigned workers and raw materials in the warehouse.";
    }
}
