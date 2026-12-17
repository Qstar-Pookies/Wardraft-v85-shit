// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum TMP_ExampleScript_01.objectType // TypeDefIndex: 61
{
	// Fields
	public int value__; // 0x0
	public const TMP_ExampleScript_01.objectType TextMeshPro = 0;
	public const TMP_ExampleScript_01.objectType TextMeshProUGUI = 1;
}

// Namespace: TMPro.Examples
public class TMP_ExampleScript_01 : MonoBehaviour // TypeDefIndex: 62
{
	// Fields
	public TMP_ExampleScript_01.objectType ObjectType; // 0x20
	public bool isStatic; // 0x24
	private TMP_Text m_text; // 0x28
	private const string k_label = "The count is <#0080ff>{0}</color>";
	private int count; // 0x30

	// Methods

	private void Awake()
	{
		TMPro_TMP_Text_o *pTVar1;
		UnityEngine_GameObject_o *__this_00;
		TMPro_TMP_FontAsset_o *value;
		Il2CppObject *pIVar2;
		UnityEngine_RectTransform_o *pUVar3;
		MethodInfo **ppMVar4;
		TMPro_TMP_Text_o **ppTVar5;

		if (this.ObjectType == 0) {
			pTVar1 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<TextMeshPro>__);
			if (pTVar1 == null) {
				__this_00 = UnityEngine_Component.get_gameObject(this);
				if (__this_00 == null) goto LAB_026ba020;
				ppMVar4 = &Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__;
				goto LAB_026b9f00;
			}
		}
		else {
			pTVar1 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<TextMeshProUGUI>__);
			if (pTVar1 == null) {
				__this_00 = UnityEngine_Component.get_gameObject(this);
				if (__this_00 == null) goto LAB_026ba020;
				ppMVar4 = &Method_UnityEngine_GameObject_AddComponent<TextMeshProUGUI>__;
		LAB_026b9f00:
				pTVar1 =  UnityEngine_GameObject.AddComponent<object>(__this_00,*ppMVar4);
			}
		}
		ppTVar5 = &this.m_text;
		*ppTVar5 = pTVar1;
		func_0x026009b8(ppTVar5);
		pTVar1 = *ppTVar5;
		value =  UnityEngine_Resources.Load<object>("Fonts & Materials/Anton SDF", Method_UnityEngine_Resources_Load<TMP_FontAsset>__);
		if (pTVar1 != null) {
			TMPro_TMP_Text.set_font(pTVar1,value);
			pTVar1 = this.m_text;
			pIVar2 = UnityEngine_Resources.Load<object>("Fonts & Materials/Anton SDF - Drop Shadow", Method_UnityEngine_Resources_Load<Material>__);
			if (pTVar1 != null) {
				(*(pTVar1.klass.vtable)._68_set_fontSharedMaterial.methodPtr) (pTVar1,pIVar2,(pTVar1.klass.vtable)._68_set_fontSharedMaterial.method);
				if (this.m_text != null) {
					TMPro_TMP_Text.set_fontSize(this.m_text,120.0);
					pTVar1 = this.m_text;
					if (pTVar1 != null) {
						(*(pTVar1.klass.vtable)._66_set_text.methodPtr) (pTVar1,"A <#0080ff>simple</color> line of text.",(pTVar1.klass.vtable)._66_set_text.method);
						if (this.m_text != null) {
							TMPro_TMP_Text.GetPreferredValues(this.m_text,INFINITY,INFINITY);
							if ((this.m_text != null) && (pUVar3 = TMPro_TMP_Text.get_rectTransform(this.m_text), pUVar3 != null)) {
								if (pcRam0000000005e1b288 == (code *)0x0) {
									pcRam0000000005e1b288 = (code *)func_0x026009d0(&UNK_011615e2 /* constant table: int[] {1953066581, 1735279993, 778399337, 1952671058} */,0);
								}
								(*pcRam0000000005e1b288)(pUVar3,&stack0xffffffffffffffe8);
								return;
							}
						}
					}
				}
			}
		}
		LAB_026ba020:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		MethodInfo *extraout_x1;

		if (this.isStatic == false) {
			if (this.m_text == null) {
				ThrowNullReferenceException(0,method);
			}
			TMPro_TMP_Text.SetText(this.m_text,"The count is <#0080ff>{0}</color>",(float)(this.count % 1000));
			this.count = this.count + 1;
		}
		return;
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

