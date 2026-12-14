using UnityEngine;
using System.Collections;
namespace CoffeeShopSim {
    public class CustomerAgent : MonoBehaviour {
        public CustomerState State{get;private set;}=CustomerState.Entering;
        public CustomerOrder Order{get;private set;}
        Vector3 target;bool counted;float patience=100f;
        public void Init(Vector3 destination) {
            target=destination;counted=true;CoffeeShopGame.I.CustomerJoined();
            Order=new CustomerOrder{drink=(MenuDrink)Random.Range(0,4),customerName="Guest"};
            Order.price=GameConfig.MenuPrice[Order.drink];
            StartCoroutine(CustomerRoutine());
        }
        IEnumerator CustomerRoutine() {
            while(Vector3.Distance(transform.position,target)>.12f){transform.position=Vector3.MoveTowards(transform.position,target,2f*Time.deltaTime);transform.Rotate(0,70f*Time.deltaTime,0);yield return null;}
            State=CustomerState.Ordering;yield return new WaitForSeconds(1.5f);
            State=CustomerState.WaitingDrink;
            float wait=0;
            while(wait<18f && !CoffeeShopGame.I.CanMake(Order.drink)){wait+=Time.deltaTime;patience-=Time.deltaTime*3;yield return null;}
            if(wait>=18f){Leave();yield break;}
            yield return new WaitForSeconds(Mathf.Max(1.5f,4f/CoffeeShopGame.I.Data.equipmentLevel));
            if(!CoffeeShopGame.I.Make(Order.drink)){Leave();yield break;}
            State=CustomerState.WaitingPayment;yield return new WaitForSeconds(.8f);
            var method=CoffeeShopGame.I.Data.wifiWorking?PaymentMethod.QRIS:PaymentMethod.Cash;
            if(CoffeeShopGame.I.Pay(Order.price,method,Random.Range(3.5f,5f)))CoffeeShopGame.I.AddExp(FindStaff(StaffRole.Barista),15);
            yield return new WaitForSeconds(.7f);Leave();
        }
        StaffMember FindStaff(StaffRole role)=>CoffeeShopGame.I.Data.staff.Find(s=>s.role==role&&s.state==StaffState.Working);
        public void FinishForClosing(){if(State!=CustomerState.Leaving)Leave();}
        void Leave(){if(State==CustomerState.Leaving)return;if(counted){CoffeeShopGame.I.CustomerLeft();counted=false;}State=CustomerState.Leaving;target=new Vector3(0,0,-7);Destroy(gameObject,5f);}
        void Update(){if(State==CustomerState.Leaving)transform.position=Vector3.MoveTowards(transform.position,target,2.5f*Time.deltaTime);else transform.localScale=new Vector3(.65f,1f+Mathf.Sin(Time.time*2f)*.015f,.65f);}
    }
    public class CustomerDirector : MonoBehaviour {
        public static CustomerDirector I{get;private set;}
        public Transform spawnPoint,seatPoint;
        void Awake(){I=this;}
        public void SpawnCustomer(){
            if(!CoffeeShopGame.I.Data.isOpen)return;
            var go=GameObject.CreatePrimitive(PrimitiveType.Capsule);go.name="Customer";
            go.transform.position=spawnPoint?spawnPoint.position:new Vector3(0,0,-6);
            go.transform.localScale=new Vector3(.65f,1,.65f);
            var r=go.GetComponent<Renderer>();r.material.color=new Color(Random.Range(.45f,.9f),Random.Range(.35f,.75f),Random.Range(.3f,.7f));
            go.AddComponent<CustomerAgent>().Init(seatPoint?seatPoint.position:new Vector3(Random.Range(-2f,2f),0,1));
        }
    }
}
