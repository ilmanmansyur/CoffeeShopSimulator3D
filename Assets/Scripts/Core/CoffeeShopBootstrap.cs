using UnityEngine;
namespace CoffeeShopSim {
    public class CoffeeShopBootstrap : MonoBehaviour {
        void Awake() {
            if(FindObjectOfType<CoffeeShopGame>()==null)new GameObject("Game Systems").AddComponent<CoffeeShopGame>();
            if(FindObjectOfType<ShopWorldBuilder>()==null)new GameObject("Coffee Shop World").AddComponent<ShopWorldBuilder>();
            if(FindObjectOfType<CoffeeShopUI>()==null)new GameObject("Coffee Shop UI").AddComponent<CoffeeShopUI>();
        }
    }
}
