using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Text;
namespace CoffeeShopSim {
    public class CoffeeShopUI : MonoBehaviour {
        Text hud,body;GameObject panel;Font font;Canvas canvas;
        void Start(){font=Resources.GetBuiltinResource<Font>("Arial.ttf");Build();CoffeeShopGame.I.Changed+=Refresh;Refresh();}
        void OnDestroy(){if(CoffeeShopGame.I!=null)CoffeeShopGame.I.Changed-=Refresh;}
        void Build(){
            if(FindObjectOfType<EventSystem>()==null){var e=new GameObject("EventSystem");e.AddComponent<EventSystem>();e.AddComponent<StandaloneInputModule>();}
            var go=new GameObject("Coffee Shop HUD");canvas=go.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=go.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);go.AddComponent<GraphicRaycaster>();
            hud=Label(canvas.transform,"HUD",new Vector2(.5f,1),new Vector2(.5f,1),new Vector2(0,-45),new Vector2(1150,75),25,Color.white);
            Button(canvas.transform,"OPEN / CLOSE",new Vector2(.88f,.91f),new Vector2(245,72),ToggleShop);
            Button(canvas.transform,"MAKE KOPI SUSU",new Vector2(.88f,.81f),new Vector2(245,72),()=>MakePlayerDrink(MenuDrink.KopiSusu));
            Button(canvas.transform,"MENU / INVENTORY",new Vector2(.88f,.71f),new Vector2(245,72),ShowInventory);
            Button(canvas.transform,"STAFF",new Vector2(.88f,.61f),new Vector2(245,72),ShowStaff);
            Button(canvas.transform,"UPGRADES",new Vector2(.88f,.51f),new Vector2(245,72),ShowUpgrades);
            Button(canvas.transform,"FINANCE",new Vector2(.88f,.41f),new Vector2(245,72),ShowFinance);
            Button(canvas.transform,"CALENDAR",new Vector2(.88f,.31f),new Vector2(245,72),ShowCalendar);
            Button(canvas.transform,"SAVE",new Vector2(.88f,.21f),new Vector2(245,72),()=>{CoffeeShopGame.I.SaveNow();ShowMessage("Game saved.");});
            Button(canvas.transform,"LOAD",new Vector2(.88f,.11f),new Vector2(245,72),()=>{CoffeeShopGame.I.LoadNow();ShowMessage("Load requested.");});
            panel=new GameObject("Management Panel");panel.transform.SetParent(canvas.transform,false);
            var bg=panel.AddComponent<Image>();bg.color=new Color(.12f,.075f,.055f,.97f);
            var rt=panel.GetComponent<RectTransform>();rt.anchorMin=new Vector2(.03f,.12f);rt.anchorMax=new Vector2(.55f,.82f);rt.offsetMin=rt.offsetMax=Vector2.zero;
            body=Label(panel.transform,"Panel Content",Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero,22,Color.white);
            body.rectTransform.anchorMin=new Vector2(.04f,.04f);body.rectTransform.anchorMax=new Vector2(.96f,.96f);body.rectTransform.offsetMin=body.rectTransform.offsetMax=Vector2.zero;
            Button(panel.transform,"CLOSE PANEL",new Vector2(.85f,.04f),new Vector2(190,58),()=>panel.SetActive(false));
            panel.SetActive(false);
        }
        Text Label(Transform p,string n,Vector2 amin,Vector2 amax,Vector2 pos,Vector2 size,int fs,Color color){
            var g=new GameObject(n);g.transform.SetParent(p,false);var t=g.AddComponent<Text>();t.font=font;t.fontSize=fs;t.color=color;t.alignment=TextAnchor.MiddleCenter;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Overflow;
            var r=t.rectTransform;r.anchorMin=amin;r.anchorMax=amax;r.anchoredPosition=pos;r.sizeDelta=size;return t;
        }
        void Button(Transform p,string title,Vector2 anchor,Vector2 size,UnityEngine.Events.UnityAction action){
            var g=new GameObject(title);g.transform.SetParent(p,false);var im=g.AddComponent<Image>();im.color=new Color(.43f,.24f,.13f);var b=g.AddComponent<Button>();b.targetGraphic=im;b.onClick.AddListener(action);
            var r=g.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=anchor;r.anchoredPosition=Vector2.zero;r.sizeDelta=size;
            Label(g.transform,"Text",Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero,20,Color.white).text=title;
        }
        void Refresh(){if(hud==null)return;var g=CoffeeShopGame.I;hud.text=$"☕ Rp {g.Data.balance:N0}   {g.ClockText}   DAY {g.Data.day} {g.DateLabel()}   {(g.Data.isOpen?"OPEN":"CLOSED")}   CUSTOMERS {g.ActiveCustomers}   WIFI {(g.Data.wifiWorking?"ON":"OFF")}";}
        void ToggleShop(){var g=CoffeeShopGame.I;if(g.Data.isOpen)g.CloseShop();else if(!g.OpenShop())ShowMessage("Operating hours: 07:00–19:00.");}
        void MakePlayerDrink(MenuDrink d){var g=CoffeeShopGame.I;if(g.Make(d)){g.Pay(GameConfig.MenuPrice[d],g.Data.wifiWorking?PaymentMethod.QRIS:PaymentMethod.Cash);ShowMessage("Drink prepared and sold.");}else ShowMessage("Ingredients are insufficient.");}
        void Show(string s){panel.SetActive(true);body.text=s;}
        void ShowMessage(string s)=>Show("COFFEE SHOP\n\n"+s);
        void ShowInventory(){
            var g=CoffeeShopGame.I;var sb=new StringBuilder("INVENTORY & SHOP\n\n");
            foreach(Ingredient i in System.Enum.GetValues(typeof(Ingredient)))sb.AppendLine(i+" : "+g.FindStock(i).quantity+"   Rp "+GameConfig.PurchasePrice[i]+" / unit");
            sb.AppendLine("\nUse SHOP buttons below to purchase stock.");Show(sb.ToString());
            foreach(Ingredient i in System.Enum.GetValues(typeof(Ingredient)))Button(panel.transform,"BUY "+i,new Vector2(.5f,.9f-(int)i*.065f),new Vector2(260,48),()=>{g.BuyStock(i,5);ShowInventory();});
        }
        void ShowStaff(){
            var g=CoffeeShopGame.I;var sb=new StringBuilder("STAFF MANAGEMENT\n\n");
            foreach(var s in g.Data.staff)sb.AppendLine(s.displayName+" | "+s.role+" | Lv."+s.level+" | "+s.state);
            sb.AppendLine("\nHire staff: buttons below. Wages are paid at closing.");Show(sb.ToString());
            int idx=0;foreach(StaffRole r in System.Enum.GetValues(typeof(StaffRole))){int y=idx++;Button(panel.transform,"HIRE "+r,new Vector2(.5f,.9f-y*.065f),new Vector2(250,48),()=>{g.Hire(r);ShowStaff();});}
        }
        void ShowUpgrades(){
            var g=CoffeeShopGame.I;
            Show("EQUIPMENT & PROPERTY UPGRADES\n\nEquipment level: "+g.Data.equipmentLevel+"\nSeating level: "+g.Data.seatingLevel+"\nWiFi level: "+g.Data.wifiLevel+"\n\nEquipment increases drink speed.\nSeats increase customer capacity.\nWiFi upgrade restores QRIS.");
            Button(panel.transform,"UPGRADE EQUIPMENT",new Vector2(.5f,.85f),new Vector2(300,52),()=>{g.UpgradeEquipment();ShowUpgrades();});
            Button(panel.transform,"UPGRADE SEATS",new Vector2(.5f,.75f),new Vector2(300,52),()=>{g.UpgradeSeats();ShowUpgrades();});
            Button(panel.transform,"UPGRADE WIFI",new Vector2(.5f,.65f),new Vector2(300,52),()=>{g.UpgradeWifi();ShowUpgrades();});
            Button(panel.transform,"WIFI FAULT TEST",new Vector2(.5f,.55f),new Vector2(300,52),()=>{g.ToggleWifiFault();ShowUpgrades();});
        }
        void ShowFinance(){
            var d=CoffeeShopGame.I.Data.today;
            Show($"FINANCE REPORT\n\nRevenue: Rp {d.revenue:N0}\nIngredients: Rp {d.ingredientCost:N0}\nWages: Rp {d.wages:N0}\nUpgrades: Rp {d.upgradeCost:N0}\nOperating: Rp {d.operatingCost:N0}\nProfit: Rp {d.Profit:N0}\nCustomers: {d.customers}\nRating: {d.AverageRating:0.0}/5");
        }
        void ShowCalendar(){
            var d=CoffeeShopGame.I.Data;var sb=new StringBuilder("BUSINESS CALENDAR\n\nToday: "+CoffeeShopGame.I.DateLabel()+"\nDay index: "+d.day+"\nWeekend event: "+(CoffeeShopGame.I.IsWeekend?"ACTIVE":"No")+"\n\nHISTORY\n");
            foreach(var h in d.history)sb.AppendLine(h.date+" | Revenue Rp "+h.revenue+" | Profit Rp "+h.Profit);
            sb.AppendLine("\nAdvance day is available after closing.");Show(sb.ToString());
            Button(panel.transform,"NEXT DAY",new Vector2(.5f,.12f),new Vector2(230,55),()=>{CoffeeShopGame.I.AdvanceDay();ShowCalendar();});
        }
    }
}
