using System;
using System.Collections.Generic;
using UnityEngine;

namespace CoffeeShopSim {
    public enum Ingredient { CoffeeBeans, Milk, PalmSugar, Sugar, Ice, Chocolate, Tea, Water, Cup, Straw, Lid }
    public enum StaffRole { Barista, Cashier, Waiter, Cleaner, StockKeeper }
    public enum StaffState { Working, Idle, Break }
    public enum CustomerState { Entering, Ordering, WaitingDrink, WaitingPayment, Leaving }
    public enum PaymentMethod { Cash, QRIS }
    public enum MenuDrink { KopiSusu, Americano, Chocolate, IcedTea }

    [Serializable] public class StockItem { public Ingredient ingredient; public int quantity; public int lowAt=8; }
    [Serializable] public class StaffMember {
        public string id; public string displayName; public StaffRole role; public StaffState state;
        public int level=1, exp, dailyWage=45000; public float speed=1f;
    }
    [Serializable] public class DailyLedger {
        public string date; public int revenue, ingredientCost, wages, upgradeCost, operatingCost, customers;
        public float ratingTotal; public int reviews;
        public int Profit => revenue-ingredientCost-wages-upgradeCost-operatingCost;
        public float AverageRating => reviews==0 ? 0 : ratingTotal/reviews;
    }
    [Serializable] public class SaveData {
        public int balance=750000, day=1, month=1, year=2026, minuteOfDay=420;
        public bool isOpen, wifiWorking=true;
        public int wifiLevel=1, equipmentLevel=1, seatingLevel=1, cleanliness=100, reputation=50;
        public int totalCustomers;
        public List<StockItem> stock=new List<StockItem>();
        public List<StaffMember> staff=new List<StaffMember>();
        public List<DailyLedger> history=new List<DailyLedger>();
        public DailyLedger today=new DailyLedger();
    }
    [Serializable] public class CustomerOrder {
        public MenuDrink drink; public int price; public float patience=100;
        public string customerName;
    }
    public static class GameConfig {
        public const int OpenMinute=420, CloseMinute=1140;
        public const float GameMinutesPerRealSecond=0.8f;
        public static readonly Dictionary<Ingredient,int> PurchasePrice=new Dictionary<Ingredient,int> {
            {Ingredient.CoffeeBeans,18000},{Ingredient.Milk,12000},{Ingredient.PalmSugar,9000},
            {Ingredient.Sugar,6000},{Ingredient.Ice,5000},{Ingredient.Chocolate,14000},
            {Ingredient.Tea,8000},{Ingredient.Water,4000},{Ingredient.Cup,5000},
            {Ingredient.Straw,3000},{Ingredient.Lid,3000}
        };
        public static readonly Dictionary<MenuDrink,int> MenuPrice=new Dictionary<MenuDrink,int> {
            {MenuDrink.KopiSusu,28000},{MenuDrink.Americano,24000},
            {MenuDrink.Chocolate,26000},{MenuDrink.IcedTea,18000}
        };
    }
}
