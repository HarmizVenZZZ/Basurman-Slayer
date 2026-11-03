using UnityEngine;

namespace UI
{
    public class ShopSlotSell : ShopSlot
    {
        public override int GetCost()
        {
            return slot?.item?.data?.costGoldSell ?? 0;
        }
    }
}