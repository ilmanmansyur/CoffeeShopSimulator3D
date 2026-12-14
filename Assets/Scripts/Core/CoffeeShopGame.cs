using System;
using System.Collections.Generic;
using UnityEngine;

namespace CoffeeShopSim {
    public class CoffeeShopGame : MonoBehaviour {
        public static CoffeeShopGame I {get; private set;}
        public SaveData Data {get; private set;}
        public event Action Changed;
        float clockAccumulator,autosaveTimer,spawnTimer;
        public int Hour=>Data.minuteOfDay/60;
        public int Minute=>Data.minuteOfDay%60;
        public string ClockText=>$"{Hour:00}:{Minute:00}";
        public int ActiveCustomers {get;private set;}
        public string DateLabel()=>$"{Data.day:00}/{Data.month:00}/{Data.year}";
        public bool IsWeekend=>((Data.day-1)%7==5)||((Data.day-1)%7==6);

        void Awake() {
            if(I!=null && I!=this){Destroy(gameObject);return;}
            I=this; DontDestroyOnLoad(gameObject);
            if(!SaveService.TryLoad(out var loaded)){Data=new SaveData();Seed();}
            else {Data=loaded;RepairData();}
        }
        void Seed() {
            foreach(Ingredient i in Enum.GetValues(typeof(Ingredient)))
                Data.stock.Add(new StockItem{ingredient=i,quantity=25,lowAt=8});
            Data.today=new DailyLedger{date=DateLabel()};
        }
        void RepairData() {
            if(Data.stock==null)Data.stock=new List<StockItem>();
            if(Data.staff==null)Data.staff=new List<StaffMember>();
            if(Data.history==null)Data.history=new List<DailyLedger>();
            if(Data.today==null)Data.today=new DailyLedger{date=DateLabel()};
            foreach(Ingredient i in Enum.GetValues(typeof(Ingredient)))
                if(FindStock(i)==null)Data.stock.Add(new StockItem{ingredient=i,quantity=0,lowAt=8});
        }
        void Update() {
            if(Data.isOpen) {
                clockAccumulator+=GameConfig.GameMinutesPerRealSecond*Time.deltaTime;
                int elapsed=Mathf.FloorToInt(clockAccumulator);
                if(elapsed>0){Data.minuteOfDay+=elapsed;clockAccumulator-=elapsed;}
                if(Data.minuteOfDay>=GameConfig.CloseMinute){Data.minuteOfDay=GameConfig.CloseMinute;CloseShop();}
                spawnTimer+=Time.deltaTime;
                float interval=Mathf.Max(9f,25f-Data.seatingLevel*2f);
                if(spawnTimer>=interval && ActiveCustomers<2+Data.seatingLevel*2) {
                    spawnTimer=0; CustomerDirector.I?.SpawnCustomer();
                }
            }
            autosaveTimer+=Time.unscaledDeltaTime;
            if(autosaveTimer>=25f){autosaveTimer=0;SaveService.Save(Data);}
        }
        public bool OpenShop() {
            if(Data.minuteOfDay<GameConfig.OpenMinute)Data.minuteOfDay=GameConfig.OpenMinute;
            if(Data.minuteOfDay>=GameConfig.CloseMinute)return false;
            Data.isOpen=true;Notify();return true;
        }
        public void CloseShop() {
            if(!Data.isOpen)return;
            Data.isOpen=false;
            foreach(var c in FindObjectsOfType<CustomerAgent>())c.FinishForClosing();
            int wages=0;
            foreach(var s in Data.staff)wages+=s.dailyWage;
            Data.today.wages+=wages;Data.balance-=wages;
            Data.history.Add(Data.today);
            Data.today=new DailyLedger{date=DateLabel()};
            SaveService.Save(Data);Notify();
        }
        public void AdvanceDay() {
            if(Data.isOpen)CloseShop();
            Data.day++;
            if(Data.day>30){Data.day=1;Data.month++;if(Data.month>12){Data.month=1;Data.year++;}}
            Data.minuteOfDay=GameConfig.OpenMinute;
            Data.today=new DailyLedger{date=DateLabel()};
            Notify();
        }
        public StockItem FindStock(Ingredient i)=>Data.stock.Find(x=>x.ingredient==i);
        public bool Has(Ingredient i,int n=1){var s=FindStock(i);return s!=null&&s.quantity>=n;}
        public bool Consume(Ingredient i,int n) {
            var s=FindStock(i);if(s==null||s.quantity<n)return false;
            s.quantity-=n;Notify();return true;
        }
        public bool BuyStock(Ingredient i,int amount) {
            if(amount<=0)return false;
            int cost=GameConfig.PurchasePrice[i]*amount;
            if(Data.balance<cost)return false;
            Data.balance-=cost;Data.today.ingredientCost+=cost;
            FindStock(i).quantity+=amount;Notify();return true;
        }
        public bool CanMake(MenuDrink d) {
            switch(d) {
                case MenuDrink.KopiSusu:return Has(Ingredient.CoffeeBeans)&&Has(Ingredient.Milk)&&Has(Ingredient.PalmSugar)&&Has(Ingredient.Cup)&&Has(Ingredient.Lid);
                case MenuDrink.Americano:return Has(Ingredient.CoffeeBeans)&&Has(Ingredient.Water)&&Has(Ingredient.Cup)&&Has(Ingredient.Lid);
                case MenuDrink.Chocolate:return Has(Ingredient.Chocolate)&&Has(Ingredient.Milk)&&Has(Ingredient.Cup)&&Has(Ingredient.Lid);
                default:return Has(Ingredient.Tea)&&Has(Ingredient.Water)&&Has(Ingredient.Ice)&&Has(Ingredient.Cup)&&Has(Ingredient.Straw)&&Has(Ingredient.Lid);
            }
        }
        public bool Make(MenuDrink d) {
            if(!CanMake(d))return false;
            switch(d) {
                case MenuDrink.KopiSusu:Consume(Ingredient.CoffeeBeans,1);Consume(Ingredient.Milk,1);Consume(Ingredient.PalmSugar,1);break;
                case MenuDrink.Americano:Consume(Ingredient.CoffeeBeans,1);Consume(Ingredient.Water,1);break;
                case MenuDrink.Chocolate:Consume(Ingredient.Chocolate,1);Consume(Ingredient.Milk,1);break;
                case MenuDrink.IcedTea:Consume(Ingredient.Tea,1);Consume(Ingredient.Water,1);Consume(Ingredient.Ice,1);Consume(Ingredient.Straw,1);break;
            }
            Consume(Ingredient.Cup,1);Consume(Ingredient.Lid,1);return true;
        }
        public bool Pay(int amount,PaymentMethod method,float rating=4.5f) {
            if(method==PaymentMethod.QRIS&&!Data.wifiWorking)return false;
            Data.balance+=amount;Data.today.revenue+=amount;Data.today.customers++;
            Data.today.ratingTotal+=rating;Data.today.reviews++;Data.totalCustomers++;
            Data.reputation=Mathf.Clamp(Data.reputation+Mathf.RoundToInt(rating-3),0,100);
            Notify();return true;
        }
        public bool UpgradeEquipment() {
            int cost=150000*Data.equipmentLevel;if(Data.balance<cost)return false;
            Data.balance-=cost;Data.today.upgradeCost+=cost;Data.equipmentLevel++;Notify();return true;
        }
        public bool UpgradeSeats() {
            int cost=100000*Data.seatingLevel;if(Data.balance<cost)return false;
            Data.balance-=cost;Data.today.upgradeCost+=cost;Data.seatingLevel++;Notify();return true;
        }
        public bool UpgradeWifi() {
            int cost=90000*Data.wifiLevel;if(Data.balance<cost)return false;
            Data.balance-=cost;Data.today.upgradeCost+=cost;Data.wifiLevel++;Data.wifiWorking=true;Notify();return true;
        }
        public void ToggleWifiFault(){Data.wifiWorking=!Data.wifiWorking;Notify();}
        public bool Hire(StaffRole role) {
            if(Data.balance<100000)return false;
            Data.balance-=100000;Data.today.operatingCost+=100000;
            Data.staff.Add(new StaffMember{id=Guid.NewGuid().ToString(),displayName=role+" "+(Data.staff.Count+1),role=role,state=StaffState.Working,dailyWage=45000});
            Notify();return true;
        }
        public void Fire(string id){Data.staff.RemoveAll(s=>s.id==id);Notify();}
        public void SetStaffState(string id,StaffState state){var s=Data.staff.Find(x=>x.id==id);if(s!=null){s.state=state;Notify();}}
        public void AddExp(StaffMember s,int amount){if(s==null)return;s.exp+=amount;while(s.exp>=100*s.level){s.exp-=100*s.level;s.level++;s.speed+=.08f;}Notify();}
        public void CustomerJoined(){ActiveCustomers++;Notify();}
        public void CustomerLeft(){ActiveCustomers=Mathf.Max(0,ActiveCustomers-1);Notify();}
        public void RecordOperatingCost(int amount){Data.today.operatingCost+=amount;Data.balance-=amount;Notify();}
        public void Notify()=>Changed?.Invoke();
        public void SaveNow()=>SaveService.Save(Data);
        public void LoadNow(){if(SaveService.TryLoad(out var d)){Data=d;RepairData();Notify();}}
    }
}
