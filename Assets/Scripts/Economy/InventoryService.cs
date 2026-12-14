using System.Collections.Generic;
namespace CoffeeShopSim {
    public static class InventoryService {
        public static List<StockItem> GetLowStock() {
            var result=new List<StockItem>();
            if(CoffeeShopGame.I==null)return result;
            foreach(var s in CoffeeShopGame.I.Data.stock)if(s.quantity<=s.lowAt)result.Add(s);
            return result;
        }
    }
}
