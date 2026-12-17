// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum TMP_UiFrameRateCounter.FpsCounterAnchorPositions // TypeDefIndex: 69
{
	// Fields
	public int value__; // 0x0
	public const TMP_UiFrameRateCounter.FpsCounterAnchorPositions TopLeft = 0;
	public const TMP_UiFrameRateCounter.FpsCounterAnchorPositions BottomLeft = 1;
	public const TMP_UiFrameRateCounter.FpsCounterAnchorPositions TopRight = 2;
	public const TMP_UiFrameRateCounter.FpsCounterAnchorPositions BottomRight = 3;
}

// Namespace: TMPro.Examples
public class TMP_UiFrameRateCounter : MonoBehaviour // TypeDefIndex: 70
{
	// Fields
	public float UpdateInterval; // 0x20
	private float m_LastInterval; // 0x24
	private int m_Frames; // 0x28
	public TMP_UiFrameRateCounter.FpsCounterAnchorPositions AnchorPosition; // 0x2C
	private string htmlColorTag; // 0x30
	private const string fpsLabel = "{0:2}</color> <#8080ff>FPS \n<#FF8000>{1:2} <#8080ff>MS";
	private TextMeshProUGUI m_TextMeshPro; // 0x38
	private RectTransform m_frameCounter_transform; // 0x40
	private TMP_UiFrameRateCounter.FpsCounterAnchorPositions last_AnchorPosition; // 0x48

	// Methods

	private void Awake()
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_RectTransform_o *pUVar2;
		UnityEngine_Transform_o *parent;
		TMPro_TextMeshProUGUI_o *pTVar3;
		TMPro_TMP_FontAsset_o *value;
		Il2CppObject *pIVar4;
		MethodInfo *method_00;
		TMPro_TextMeshProUGUI_o **ppTVar5;
		UnityEngine_RectTransform_o **ppUVar6;

		bVar1 = UnityEngine_Behaviour.get_enabled(this);
		if (!bVar1) {
			return;
		}
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Application.set_targetFrameRate(1000);
		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,"Frame Counter");
		if (__this_00 != null) {
			pUVar2 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<RectTransform>__);
			ppUVar6 = &this.m_frameCounter_transform;
			*ppUVar6 = pUVar2;
			func_0x026009b8(ppUVar6,pUVar2);
			pUVar2 = *ppUVar6;
			parent = UnityEngine_Component.get_transform(this);
			if (pUVar2 != null) {
				UnityEngine_Transform.SetParent(pUVar2,parent,false);
				pTVar3 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<TextMeshProUGUI>__);
				ppTVar5 = &this.m_TextMeshPro;
				*ppTVar5 = pTVar3;
				func_0x026009b8(ppTVar5,pTVar3);
				pTVar3 = *ppTVar5;
				value =  UnityEngine_Resources.Load<object>("Fonts & Materials/LiberationSans SDF", Method_UnityEngine_Resources_Load<TMP_FontAsset>__);
				if (pTVar3 != null) {
					TMPro_TMP_Text.set_font(pTVar3,value);
					pTVar3 = *ppTVar5;
					pIVar4 = UnityEngine_Resources.Load<object>("Fonts & Materials/LiberationSans SDF - Overlay", Method_UnityEngine_Resources_Load<Material>__);
					if (pTVar3 != null) {
						(*(pTVar3.klass.vtable)._68_set_fontSharedMaterial.methodPtr) (pTVar3,pIVar4,(pTVar3.klass.vtable)._68_set_fontSharedMaterial.method);
						if (*ppTVar5 != null) {
							TMPro_TMP_Text.set_enableWordWrapping(*ppTVar5,false);
							if (*ppTVar5 != null) {
								TMPro_TMP_Text.set_fontSize(*ppTVar5,36.0);
								if (*ppTVar5 != null) {
									method_00 = 0x0;
									TMPro_TMP_Text.set_isOverlay(*ppTVar5,true);
									TMPro_Examples_TMP_UiFrameRateCounter.Set_FrameCounter_Position(this,this.AnchorPosition,method_00);
									this.last_AnchorPosition = this.AnchorPosition;
									return;
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Start()
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_realtimeSinceStartup();
		this.m_LastInterval = fVar1;
		this.m_Frames = 0;
		return;
	}

	private void Update()
	{
		TMPro_TextMeshProUGUI_o *__this_00;
		System_String_o *sourceText;
		int anchor_position;
		MethodInfo *in_x2;
		System_String_o **ppSVar1;
		float fVar2;
		float arg0;

		anchor_position = this.AnchorPosition;
		if (anchor_position != this.last_AnchorPosition) {
			TMPro_Examples_TMP_UiFrameRateCounter.Set_FrameCounter_Position(this,anchor_position,in_x2);
			anchor_position = this.AnchorPosition;
		}
		this.last_AnchorPosition = anchor_position;
		this.m_Frames = this.m_Frames + 1;
		fVar2 = UnityEngine_Time.get_realtimeSinceStartup();
		if (this.m_LastInterval + this.UpdateInterval < fVar2) {
			arg0 = (float)this.m_Frames / (fVar2 - this.m_LastInterval);
			if (30.0 <= arg0) {
				if (10.0 <= arg0) {
					ppSVar1 = &"<color=green>";
				}
				else {
					ppSVar1 = &"<color=red>";
				}
			}
			else {
				ppSVar1 = &"<color=yellow>";
			}
			this.htmlColorTag = *ppSVar1;
			func_0x026009b8();
			__this_00 = this.m_TextMeshPro;
			sourceText = System_String.Concat(this.htmlColorTag,"{0:2}</color> <#8080ff>FPS \n<#FF8000>{1:2} <#8080ff>MS");
			TMPro_TMP_Text.SetText(__this_00,sourceText,arg0,1000.0 / arg0);
			this.m_Frames = 0;
			this.m_LastInterval = fVar2;
		}
		return;
	}

	private void Set_FrameCounter_Position(TMP_UiFrameRateCounter.FpsCounterAnchorPositions anchor_position)
	{
		UnityEngine_RectTransform_o *pUVar1;

		switch(anchor_position) {
		case 0:
			if (this.m_TextMeshPro == null) goto code_r0x026bdb60;
			TMPro_TMP_Text.set_alignment(this.m_TextMeshPro,0x101);
			if (this.m_frameCounter_transform == null) goto code_r0x026bdb60;
			UnityEngine_RectTransform.set_pivot(this.m_frameCounter_transform,(UnityEngine_Vector2_o)0x3f80000000000000);
			if (this.m_frameCounter_transform == null) goto code_r0x026bdb60;
			UnityEngine_RectTransform.set_anchorMin(this.m_frameCounter_transform,(UnityEngine_Vector2_o)0x3f7d70a43c23d70a);
			if (this.m_frameCounter_transform == null) goto code_r0x026bdb60;
			UnityEngine_RectTransform.set_anchorMax(this.m_frameCounter_transform,(UnityEngine_Vector2_o)0x3f7d70a43c23d70a);
			pUVar1 = this.m_frameCounter_transform;
			break;
		case 1:
			if (this.m_TextMeshPro == null) goto code_r0x026bdb60;
			TMPro_TMP_Text.set_alignment(this.m_TextMeshPro,0x401);
			if (this.m_frameCounter_transform == null) goto code_r0x026bdb60;
			UnityEngine_RectTransform.set_pivot(this.m_frameCounter_transform,(UnityEngine_Vector2_o)0x0);
			if (this.m_frameCounter_transform == null) goto code_r0x026bdb60;
			UnityEngine_RectTransform.set_anchorMin(this.m_frameCounter_transform,(UnityEngine_Vector2_o)0x3c23d70a3c23d70a);
			if (this.m_frameCounter_transform == null) goto code_r0x026bdb60;
			UnityEngine_RectTransform.set_anchorMax(this.m_frameCounter_transform,(UnityEngine_Vector2_o)0x3c23d70a3c23d70a);
			pUVar1 = this.m_frameCounter_transform;
			break;
		case 2:
			if (this.m_TextMeshPro == null) goto code_r0x026bdb60;
			TMPro_TMP_Text.set_alignment(this.m_TextMeshPro,0x104);
			if (this.m_frameCounter_transform == null) goto code_r0x026bdb60;
			UnityEngine_RectTransform.set_pivot(this.m_frameCounter_transform,(UnityEngine_Vector2_o)0x3f8000003f800000);
			if (this.m_frameCounter_transform == null) goto code_r0x026bdb60;
			UnityEngine_RectTransform.set_anchorMin(this.m_frameCounter_transform,(UnityEngine_Vector2_o)0x3f7d70a43f7d70a4);
			if (this.m_frameCounter_transform == null) goto code_r0x026bdb60;
			UnityEngine_RectTransform.set_anchorMax(this.m_frameCounter_transform,(UnityEngine_Vector2_o)0x3f7d70a43f7d70a4);
			pUVar1 = this.m_frameCounter_transform;
			break;
		case 3:
			if (this.m_TextMeshPro == null) goto code_r0x026bdb60;
			TMPro_TMP_Text.set_alignment(this.m_TextMeshPro,0x404);
			if (this.m_frameCounter_transform == null) goto code_r0x026bdb60;
			UnityEngine_RectTransform.set_pivot(this.m_frameCounter_transform,(UnityEngine_Vector2_o)0x3f800000);
			if (this.m_frameCounter_transform == null) goto code_r0x026bdb60;
			UnityEngine_RectTransform.set_anchorMin(this.m_frameCounter_transform,(UnityEngine_Vector2_o)0x3c23d70a3f7d70a4);
			if (this.m_frameCounter_transform == null) goto code_r0x026bdb60;
			UnityEngine_RectTransform.set_anchorMax(this.m_frameCounter_transform,(UnityEngine_Vector2_o)0x3c23d70a3f7d70a4);
			pUVar1 = this.m_frameCounter_transform;
			break;
		default:
			return;
		}
		if (pUVar1 != null) {
			if (pcRam0000000005e1b278 == (code *)0x0) {
				pcRam0000000005e1b278 = (code *)func_0x026009d0(&UNK_01163101 /* constant table: int[] {1953066581, 1735279993, 778399337, 1952671058} */,0);
			}
			(*pcRam0000000005e1b278)(pUVar1,&stack0xffffffffffffffe8);
			return;
		}
		code_r0x026bdb60:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.UpdateInterval = 5.0;
		this.AnchorPosition = 2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

