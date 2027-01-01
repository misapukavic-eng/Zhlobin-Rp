using UnityEngine;

public class CityGenerator : MonoBehaviour
{
    [Header("Prototype city grid")]
    public int blocks = 7;
    public float blockSize = 34f;
    public float roadWidth = 9f;

    void Start() => Generate();

    void Generate()
    {
        var ground = Cube("Ground", new Vector3(0,-0.6f,0), new Vector3(blocks*blockSize+roadWidth,1,blocks*blockSize+roadWidth), new Color(.28f,.32f,.29f));
        for (int i=-blocks/2; i<=blocks/2; i++)
        {
            float p=i*blockSize;
            Cube("Road X", new Vector3(0,0,p), new Vector3(blocks*blockSize+roadWidth,.12f,roadWidth), new Color(.12f,.13f,.14f));
            Cube("Road Z", new Vector3(p,0,0), new Vector3(roadWidth,.12f,blocks*blockSize+roadWidth), new Color(.12f,.13f,.14f));
            Cube("Sidewalk X", new Vector3(0,.08f,p+roadWidth*.62f), new Vector3(blocks*blockSize+roadWidth,.2f,2.2f), new Color(.48f,.48f,.45f));
            Cube("Sidewalk Z", new Vector3(p+roadWidth*.62f,.08f,0), new Vector3(2.2f,.2f,blocks*blockSize+roadWidth), new Color(.48f,.48f,.45f));
        }

        for (int x=-blocks/2; x<=blocks/2; x++)
        for (int z=-blocks/2; z<=blocks/2; z++)
        {
            if (Mathf.Abs(x)+Mathf.Abs(z)<2) continue;
            float px=x*blockSize+blockSize*.5f, pz=z*blockSize+blockSize*.5f;
            int count=Random.Range(2,5);
            for(int n=0;n<count;n++)
            {
                float ox=Random.Range(-8f,8f), oz=Random.Range(-8f,8f);
                float h=Random.Range(8f,25f);
                var b=Cube("Building — placeholder",new Vector3(px+ox,h/2,pz+oz),
                    new Vector3(Random.Range(8f,13f),h,Random.Range(8f,13f)),
                    new Color(Random.Range(.35f,.7f),Random.Range(.35f,.65f),Random.Range(.35f,.6f)));
                b.AddComponent<BoxCollider>();
            }
        }

        // Street lamps at selected intersections
        for(int i=-3;i<=3;i+=2)
        for(int j=-3;j<=3;j+=2)
        {
            Vector3 p=new Vector3(i*blockSize+6,0,j*blockSize+6);
            Cube("Lamp post",p+Vector3.up*2,new Vector3(.18f,4,.18f),new Color(.18f,.18f,.2f));
            var lamp=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            lamp.name="Lamp";
            lamp.transform.position=p+Vector3.up*4.1f;
            lamp.transform.localScale=Vector3.one*.5f;
            lamp.GetComponent<Renderer>().material.color=new Color(1f,.82f,.55f);
        }
    }

    GameObject Cube(string name, Vector3 pos, Vector3 scale, Color color)
    {
        var o=GameObject.CreatePrimitive(PrimitiveType.Cube);
        o.name=name; o.transform.SetParent(transform); o.transform.position=pos; o.transform.localScale=scale;
        o.GetComponent<Renderer>().material=new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")) { color=color };
        return o;
    }
}
