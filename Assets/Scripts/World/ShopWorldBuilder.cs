using UnityEngine;
namespace CoffeeShopSim {
    public class ShopWorldBuilder : MonoBehaviour {
        Material wood,cream,espresso,caramel,green,metal,glass;
        void Awake(){wood=Mat(new Color(.34f,.19f,.11f));cream=Mat(new Color(.91f,.83f,.69f));espresso=Mat(new Color(.10f,.055f,.04f));caramel=Mat(new Color(.66f,.37f,.17f));green=Mat(new Color(.25f,.42f,.29f));metal=Mat(new Color(.48f,.52f,.54f));glass=Mat(new Color(.48f,.72f,.76f,.35f));Build();}
        Material Mat(Color c){var m=new Material(Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard"));m.color=c;return m;}
        GameObject Box(string n,Vector3 p,Vector3 s,Material m){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.SetParent(transform);g.transform.localPosition=p;g.transform.localScale=s;g.GetComponent<Renderer>().material=m;return g;}
        void Build(){
            Box("Wood floor",new Vector3(0,-.15f,0),new Vector3(14,.3f,12),wood);
            Box("Back wall",new Vector3(0,2.5f,5.8f),new Vector3(14,5,.25f),cream);
            Box("Left wall",new Vector3(-7,2.5f,0),new Vector3(.25f,5,12),cream);
            Box("Right wall",new Vector3(7,2.5f,0),new Vector3(.25f,5,12),cream);
            Box("Front counter",new Vector3(0,1,2),new Vector3(6,1.6f,1.1f),caramel);
            Box("Counter top",new Vector3(0,1.85f,2),new Vector3(6.2f,.18f,1.2f),espresso);
            Box("Coffee machine",new Vector3(-1.4f,2.35f,2),new Vector3(1.2f,.85f,.75f),metal);
            Box("Grinder",new Vector3(-2.5f,2.25f,2),new Vector3(.45f,.7f,.45f),espresso);
            Box("Blender",new Vector3(-.1f,2.35f,2),new Vector3(.5f,.9f,.5f),glass);
            Box("Fridge",new Vector3(4,1.2f,4.5f),new Vector3(1.2f,2.4f,1),metal);
            Box("Cup shelf",new Vector3(2.7f,2.6f,5.4f),new Vector3(1.5f,1.2f,.4f),wood);
            Box("WiFi modem",new Vector3(5,2.2f,5.4f),new Vector3(.5f,.3f,.25f),green);
            Box("Trash bin",new Vector3(5,.5f,-3),new Vector3(.6f,1,.6f),espresso);
            for(int i=0;i<3;i++){float x=-4+i*4;Box("Table",new Vector3(x,.8f,-1.5f),new Vector3(1.5f,.15f,1),wood);for(int j=0;j<2;j++){Box("Chair",new Vector3(x+(j==0?-1:1),.45f,-1.5f),new Vector3(.65f,.8f,.65f),green);}}
            for(int i=0;i<4;i++)Box("Window",new Vector3(-4.5f+i*3,2.7f,5.63f),new Vector3(1.7f,1.5f,.04f),glass);
            var light=new GameObject("Warm pendant light").AddComponent<Light>();light.type=LightType.Point;light.color=new Color(1f,.72f,.45f);light.intensity=2.2f;light.range=16;light.transform.position=new Vector3(0,4,1);
            var sun=new GameObject("Soft key light").AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=.65f;sun.transform.rotation=Quaternion.Euler(45,-25,0);
            var cam=Camera.main;if(cam==null){var c=new GameObject("Main Camera");cam=c.AddComponent<Camera>();c.tag="MainCamera";}cam.transform.position=new Vector3(0,8,-11);cam.transform.rotation=Quaternion.Euler(28,0,0);cam.fieldOfView=55;
            Transform spawn=Marker("Customer spawn",new Vector3(0,0,-5));
            Transform order=Marker("Order counter",new Vector3(0,0,0));
            var director=new GameObject("Customer Director").AddComponent<CustomerDirector>();director.spawnPoint=spawn;director.seatPoint=order;
        }
        Transform Marker(string n,Vector3 p){var g=new GameObject(n);g.transform.position=p;return g.transform;}
    }
}
