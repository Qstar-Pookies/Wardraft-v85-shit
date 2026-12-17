// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum TMP_FrameRateCounter.FpsCounterAnchorPositions // TypeDefIndex: 63
{
	// Fields
	public int value__; // 0x0
	public const TMP_FrameRateCounter.FpsCounterAnchorPositions TopLeft = 0;
	public const TMP_FrameRateCounter.FpsCounterAnchorPositions BottomLeft = 1;
	public const TMP_FrameRateCounter.FpsCounterAnchorPositions TopRight = 2;
	public const TMP_FrameRateCounter.FpsCounterAnchorPositions BottomRight = 3;
}

// Namespace: TMPro.Examples
public class TMP_FrameRateCounter : MonoBehaviour // TypeDefIndex: 64
{
	// Fields
	public float UpdateInterval; // 0x20
	private float m_LastInterval; // 0x24
	private int m_Frames; // 0x28
	public TMP_FrameRateCounter.FpsCounterAnchorPositions AnchorPosition; // 0x2C
	private string htmlColorTag; // 0x30
	private const string fpsLabel = "{0:2}</color> <#8080ff>FPS \n<#FF8000>{1:2} <#8080ff>MS";
	private TextMeshPro m_TextMeshPro; // 0x38
	private Transform m_frameCounter_transform; // 0x40
	private Camera m_camera; // 0x48
	private TMP_FrameRateCounter.FpsCounterAnchorPositions last_AnchorPosition; // 0x50

	// Methods

	private void Awake()
	{
		bool bVar1;
		UnityEngine_Camera_o *pUVar2;
		UnityEngine_GameObject_o *__this_00;
		TMPro_TextMeshPro_o *pTVar3;
		TMPro_TMP_FontAsset_o *value;
		Il2CppObject *pIVar4;
		UnityEngine_Transform_o *pUVar5;
		MethodInfo *method_00;
		TMPro_TextMeshPro_o **ppTVar6;
		UnityEngine_Transform_o **ppUVar7;
		UnityEngine_Transform_o *__this_01;

		bVar1 = UnityEngine_Behaviour.get_enabled(this);
		if (!bVar1) {
			return;
		}
		pUVar2 = UnityEngine_Camera.get_main();
		this.m_camera = pUVar2;
		func_0x026009b8();
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Application.set_targetFrameRate(9999);
		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,"Frame Counter");
		if (__this_00 != null) {
			pTVar3 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
			ppTVar6 = &this.m_TextMeshPro;
			*ppTVar6 = pTVar3;
			func_0x026009b8(ppTVar6,pTVar3);
			pTVar3 = *ppTVar6;
			value =  UnityEngine_Resources.Load<object>("Fonts & Materials/LiberationSans SDF", Method_UnityEngine_Resources_Load<TMP_FontAsset>__);
			if (pTVar3 != null) {
				TMPro_TMP_Text.set_font(pTVar3,value);
				pTVar3 = *ppTVar6;
				pIVar4 = UnityEngine_Resources.Load<object>("Fonts & Materials/LiberationSans SDF - Overlay", Method_UnityEngine_Resources_Load<Material>__);
				if (pTVar3 != null) {
					(*(pTVar3.klass.vtable)._68_set_fontSharedMaterial.methodPtr) (pTVar3,pIVar4,(pTVar3.klass.vtable)._68_set_fontSharedMaterial.method);
					pUVar5 = UnityEngine_GameObject.get_transform(__this_00);
					ppUVar7 = &this.m_frameCounter_transform;
					*ppUVar7 = pUVar5;
					func_0x026009b8(ppUVar7,pUVar5);
					if (this.m_camera != null) {
						__this_01 = *ppUVar7;
						pUVar5 = UnityEngine_Component.get_transform(this.m_camera);
						if (__this_01 != null) {
							UnityEngine_Transform.SetParent(__this_01,pUVar5);
							pUVar5 = *ppUVar7;
							if (pUVar5 != null) {
								UnityEngine_Transform.set_localRotation(pUVar5,UnityEngine_Quaternion.identityQuaternion);
								if (*ppTVar6 != null) {
									method_00 = 0x0;
									TMPro_TMP_Text.set_enableWordWrapping(*ppTVar6,false);
									if (*ppTVar6 != null) {
										TMPro_TMP_Text.set_fontSize(*ppTVar6,24.0);
										TMPro_Examples_TMP_FrameRateCounter.Set_FrameCounter_Position(this,this.AnchorPosition,method_00);
										this.last_AnchorPosition = this.AnchorPosition;
										return;
									}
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
		TMPro_TextMeshPro_o *__this_00;
		System_String_o *sourceText;
		int anchor_position;
		MethodInfo *in_x2;
		System_String_o **ppSVar1;
		float fVar2;
		float arg0;

		anchor_position = this.AnchorPosition;
		if (anchor_position != this.last_AnchorPosition) {
			TMPro_Examples_TMP_FrameRateCounter.Set_FrameCounter_Position(this,anchor_position,in_x2);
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

	private void Set_FrameCounter_Position(TMP_FrameRateCounter.FpsCounterAnchorPositions anchor_position)
	{
		TMPro_TextMeshPro_o *pTVar1;
		UnityEngine_RectTransform_o *pUVar2;
		UnityEngine_Camera_o *pUVar3;
		undefined4 uVar4;
		UnityEngine_Transform_o *pUVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined4 uStack_30;
		undefined4 uStack_2c;
		undefined4 uStack_28;

		pTVar1 = this.m_TextMeshPro;
		if (pTVar1 == null) goto LAB_026ba508;
		(*(pTVar1.klass.vtable)._74_set_margin.methodPtr) (0x3f800000,0x3f800000,0x3f800000,0x3f800000,pTVar1, (pTVar1.klass.vtable)._74_set_margin.method);
		switch(anchor_position) {
		case 0:
			if (this.m_TextMeshPro == null) goto LAB_026ba508;
			TMPro_TMP_Text.set_alignment(this.m_TextMeshPro,0x101);
			if ((this.m_TextMeshPro == null) || (pUVar2 = TMPro_TMP_Text.get_rectTransform(this.m_TextMeshPro), pUVar2 == null)) goto LAB_026ba508;
			UnityEngine_RectTransform.set_pivot(pUVar2,(UnityEngine_Vector2_o)0x3f80000000000000);
			pUVar3 = this.m_camera;
			if (pUVar3 == null) goto LAB_026ba508;
			pUVar5 = this.m_frameCounter_transform;
			uVar6 = 0;
			break;
		case 1:
			if (this.m_TextMeshPro == null) goto LAB_026ba508;
			TMPro_TMP_Text.set_alignment(this.m_TextMeshPro,0x401);
			if ((this.m_TextMeshPro == null) || (pUVar2 = TMPro_TMP_Text.get_rectTransform(this.m_TextMeshPro), pUVar2 == null)) goto LAB_026ba508;
			UnityEngine_RectTransform.set_pivot(pUVar2,(UnityEngine_Vector2_o)0x0);
			pUVar3 = this.m_camera;
			if (pUVar3 == null) goto LAB_026ba508;
			pUVar5 = this.m_frameCounter_transform;
			uVar6 = 0;
			goto code_r0x026ba4e0;
		case 2:
			if (this.m_TextMeshPro == null) goto LAB_026ba508;
			TMPro_TMP_Text.set_alignment(this.m_TextMeshPro,0x104);
			if ((this.m_TextMeshPro == null) || (pUVar2 = TMPro_TMP_Text.get_rectTransform(this.m_TextMeshPro), pUVar2 == null)) goto LAB_026ba508;
			UnityEngine_RectTransform.set_pivot(pUVar2,(UnityEngine_Vector2_o)0x3f8000003f800000);
			pUVar3 = this.m_camera;
			if (pUVar3 == null) goto LAB_026ba508;
			pUVar5 = this.m_frameCounter_transform;
			uVar6 = 0x3f800000;
			break;
		case 3:
			if (this.m_TextMeshPro == null) goto LAB_026ba508;
			TMPro_TMP_Text.set_alignment(this.m_TextMeshPro,0x404);
			if ((this.m_TextMeshPro == null) || (pUVar2 = TMPro_TMP_Text.get_rectTransform(this.m_TextMeshPro), pUVar2 == null)) goto LAB_026ba508;
			UnityEngine_RectTransform.set_pivot(pUVar2,(UnityEngine_Vector2_o)0x3f800000);
			pUVar3 = this.m_camera;
			if (pUVar3 == null) goto LAB_026ba508;
			pUVar5 = this.m_frameCounter_transform;
			uVar6 = 0x3f800000;
		code_r0x026ba4e0:
			uVar7 = 0;
			goto code_r0x026ba4e4;
		default:
			return;
		}
		uVar7 = 0x3f800000;
		code_r0x026ba4e4:
		uVar4 = 0x42c80000;
		uStack_30 = FUN_054372a4(uVar6,pUVar3,0);
		if (pUVar5 != null) {
			uStack_2c = uVar7;
			uStack_28 = uVar4;
			if (pcRam0000000005e1b328 == (code *)0x0) {
				pcRam0000000005e1b328 = (code *)func_0x026009d0(&UNK_011700ad /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
			}
			(*pcRam0000000005e1b328)(pUVar5,&uStack_30);
			return;
		}
		LAB_026ba508:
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

