using UnityEngine;

[System.Serializable]
public class EUStock
{
    [SerializeField]
    private int id;

    [SerializeField]
    private int bidPrice; //market's buying price
    public int BidPrice { get { return bidPrice; } }

    [SerializeField]
    private int askPrice; //market's selling price
    public int AskPrice { get { return askPrice; } }

    [SerializeField]
    private int baseBid;

    [SerializeField]
    private int baseAsk;

    [SerializeField]
    private int quantity;
    public int Quantity { get { return quantity; } set { quantity = value; } }

    public EUStock(int i, int bid, int ask, int q)
    {
        id = i;
        bidPrice = baseBid = bid;
        askPrice = baseAsk = ask;
        quantity = q;
    }

    // Prices are now an absolute offset from the starting price, based on how far the
    // stock is from normal. The old version *added* the offset on every call, so prices
    // ratcheted up/down every turn and with every trade until they hit the cap.
    // Returns true when the price actually changed.
    public bool UpdatePrice(int offset)
    {
        int oldBid = bidPrice;

        int spread = Mathf.Max(1, baseAsk - baseBid);
        bidPrice = Mathf.Clamp(baseBid + offset, 1, 19);
        askPrice = Mathf.Clamp(bidPrice + spread, 1, 20);

        return bidPrice != oldBid;
    }

    public void UpdateQuantity(int increment)
    {
        quantity += increment;
        if (quantity < 0)
            quantity = 0;
    }
}
