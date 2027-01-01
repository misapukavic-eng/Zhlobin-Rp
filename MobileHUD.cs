using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MobileHUD : MonoBehaviour
{
    public PlayerMotor motor;
    Text status;
    void Start()
    {
        MakeButton("▲",new Vector2(.12f,.20f),new Vector2(110,110),()=>motor.mobileMove=new Vector2(motor.mobileMove.x,1));
        MakeButton("▼",new Vector2(.12f,.06f),new Vector2(110,90),()=>motor.mobileMove=new Vector2(motor.mobileMove.x,-1));
        MakeButton("◀",new Vector2(.045f,.13f),new Vector2(90,100),()=>motor.mobileMove=new Vector2(-1,motor.mobileMove.y));
        MakeButton("▶",new Vector2(.195f,.13f),new Vector2(90,100),()=>motor.mobileMove=new Vector2(1,motor.mobileMove.y));
        MakeButton("JUMP",new Vector2(.88f,.16f),new Vector2(150,100),()=>motor.Jump());
        MakeButton("RUN",new Vector2(.88f,.29f),new Vector2(150,80),()=>motor.sprintHeld=true);
        var t=new GameObject("Hint",typeof(RectTransform),typeof(Text)).GetComponent<Text>();
        t.transform.SetParent(transform,false); t.font=Resources.GetBuiltinResource<Font>("Arial.ttf");
        t.text="ZHLOBIN RP  •  Prototype";t.fontSize=26;t.color=Color.white;
        t.rectTransform.anchorMin=new Vector2(.02f,.94f);t.rectTransform.anchorMax=new Vector2(.5f,.99f);
    }
    void MakeButton(string label,Vector2 anchor,Vector2 size,UnityEngine.Events.UnityAction action)
    {
        var go=new GameObject(label,typeof(RectTransform),typeof(Image),typeof(Button));
        go.transform.SetParent(transform,false);
        var rt=go.GetComponent<RectTransform>();rt.anchorMin=rt.anchorMax=anchor;rt.anchoredPosition=Vector2.zero;rt.sizeDelta=size;
        go.GetComponent<Image>().color=new Color(.05f,.08f,.12f,.72f);
        go.GetComponent<Button>().onClick.AddListener(action);
        var tx=new GameObject("Text",typeof(RectTransform),typeof(Text)).GetComponent<Text>();tx.transform.SetParent(go.transform,false);
        tx.font=Resources.GetBuiltinResource<Font>("Arial.ttf");tx.text=label;tx.alignment=TextAnchor.MiddleCenter;tx.fontSize=24;tx.color=Color.white;
        tx.rectTransform.anchorMin=Vector2.zero;tx.rectTransform.anchorMax=Vector2.one;tx.rectTransform.offsetMin=tx.rectTransform.offsetMax=Vector2.zero;
    }
}
