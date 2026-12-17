// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum TMPro_InstructionOverlay.FpsCounterAnchorPositions // TypeDefIndex: 59
{
	// Fields
	public int value__; // 0x0
	public const TMPro_InstructionOverlay.FpsCounterAnchorPositions TopLeft = 0;
	public const TMPro_InstructionOverlay.FpsCounterAnchorPositions BottomLeft = 1;
	public const TMPro_InstructionOverlay.FpsCounterAnchorPositions TopRight = 2;
	public const TMPro_InstructionOverlay.FpsCounterAnchorPositions BottomRight = 3;
}

// Namespace: TMPro.Examples
public class TMPro_InstructionOverlay : MonoBehaviour // TypeDefIndex: 60
{
	// Fields
	public TMPro_InstructionOverlay.FpsCounterAnchorPositions AnchorPosition; // 0x20
	private const string instructions = "Camera Control - <#ffff00>Shift + RMB\n</color>Zoom - <#ffff00>Mouse wheel.";
	private TextMeshPro m_TextMeshPro; // 0x28
	private TextContainer m_textContainer; // 0x30
	private Transform m_frameCounter_transform; // 0x38
	private Camera m_camera; // 0x40

	// Methods

	private void Awake()
	{
		bool bVar1;
		UnityEngine_Camera_o *pUVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar3;
		TMPro_TextMeshPro_o *pTVar4;
		TMPro_TMP_FontAsset_o *value;
		Il2CppObject *pIVar5;
		TMPro_TextContainer_o *pTVar6;
		MethodInfo *method_00;
		UnityEngine_Transform_o **ppUVar7;
		TMPro_TextMeshPro_o **ppTVar8;
		UnityEngine_Transform_o *__this_01;

		bVar1 = UnityEngine_Behaviour.get_enabled(this);
		if (bVar1) {
			pUVar2 = UnityEngine_Camera.get_main();
			this.m_camera = pUVar2;
			func_0x026009b8();
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"Frame Counter");
			if (__this_00 != null) {
				pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
				ppUVar7 = &this.m_frameCounter_transform;
				*ppUVar7 = pUVar3;
				func_0x026009b8(ppUVar7,pUVar3);
				if (this.m_camera != null) {
					__this_01 = *ppUVar7;
					pUVar3 = UnityEngine_Component.get_transform(this.m_camera);
					if (__this_01 != null) {
						UnityEngine_Transform.set_parent(__this_01,pUVar3);
						pUVar3 = *ppUVar7;
						if (pUVar3 != null) {
							UnityEngine_Transform.set_localRotation(pUVar3,UnityEngine_Quaternion.identityQuaternion);
							pTVar4 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
							ppTVar8 = &this.m_TextMeshPro;
							*ppTVar8 = pTVar4;
							func_0x026009b8(ppTVar8,pTVar4);
							pTVar4 = *ppTVar8;
							value =  UnityEngine_Resources.Load<object>("Fonts & Materials/LiberationSans SDF",  Method_UnityEngine_Resources_Load<TMP_FontAsset>__);
							if (pTVar4 != null) {
								TMPro_TMP_Text.set_font(pTVar4,value);
								pTVar4 = *ppTVar8;
								pIVar5 = UnityEngine_Resources.Load<object>("Fonts & Materials/LiberationSans SDF - Overlay",  Method_UnityEngine_Resources_Load<Material>__);
								if (pTVar4 != null) {
									(*(pTVar4.klass.vtable)._68_set_fontSharedMaterial.methodPtr) (pTVar4,pIVar5,(pTVar4.klass.vtable)._68_set_fontSharedMaterial.method);
									if (*ppTVar8 != null) {
										TMPro_TMP_Text.set_fontSize(*ppTVar8,30.0);
										if (*ppTVar8 != null) {
											method_00 = 0x0;
											TMPro_TMP_Text.set_isOverlay(*ppTVar8,true);
											pTVar6 =  UnityEngine_GameObject.GetComponent<object>(__this_00,  Method_UnityEngine_GameObject_GetComponent<TextContainer>__);
											this.m_textContainer = pTVar6;
											func_0x026009b8();
											TMPro_Examples_TMPro_InstructionOverlay.Set_FrameCounter_Position(this,this.AnchorPosition,method_00);
											pTVar4 = this.m_TextMeshPro;
											if (pTVar4 != null) {
												(*(pTVar4.klass.vtable)._66_set_text.methodPtr) (pTVar4,"Camera Control - <#ffff00>Shift + RMB\n</color>Zoom - <#ffff00>Mouse wheel.", (pTVar4.klass.vtable)._66_set_text.method);
												return;
											}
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
		return;
	}

	private void Set_FrameCounter_Position(TMPro_InstructionOverlay.FpsCounterAnchorPositions anchor_position)
	{
		UnityEngine_Camera_o *pUVar1;
		undefined4 uVar2;
		UnityEngine_Transform_o *pUVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uStack_30;
		undefined4 uStack_2c;
		undefined4 uStack_28;

		switch(anchor_position) {
		case 0:
			if (this.m_textContainer == null) goto code_r0x026b9dec;
			FUN_052c8e34(this.m_textContainer,0,0);
			pUVar1 = this.m_camera;
			if (pUVar1 == null) goto code_r0x026b9dec;
			pUVar3 = this.m_frameCounter_transform;
			uVar4 = 0;
			break;
		case 1:
			if (this.m_textContainer == null) goto code_r0x026b9dec;
			FUN_052c8e34(this.m_textContainer,6,0);
			pUVar1 = this.m_camera;
			if (pUVar1 == null) goto code_r0x026b9dec;
			pUVar3 = this.m_frameCounter_transform;
			uVar4 = 0;
			goto code_r0x026b9dc8;
		case 2:
			if (this.m_textContainer == null) goto code_r0x026b9dec;
			FUN_052c8e34(this.m_textContainer,2,0);
			pUVar1 = this.m_camera;
			if (pUVar1 == null) goto code_r0x026b9dec;
			pUVar3 = this.m_frameCounter_transform;
			uVar4 = 0x3f800000;
			break;
		case 3:
			if (this.m_textContainer == null) goto code_r0x026b9dec;
			FUN_052c8e34(this.m_textContainer,8,0);
			pUVar1 = this.m_camera;
			if (pUVar1 == null) goto code_r0x026b9dec;
			pUVar3 = this.m_frameCounter_transform;
			uVar4 = 0x3f800000;
		code_r0x026b9dc8:
			uVar5 = 0;
			goto code_r0x026b9dcc;
		default:
			return;
		}
		uVar5 = 0x3f800000;
		code_r0x026b9dcc:
		uVar2 = 0x42c80000;
		uStack_30 = FUN_054372a4(uVar4,pUVar1,0);
		if (pUVar3 != null) {
			uStack_2c = uVar5;
			uStack_28 = uVar2;
			if (pcRam0000000005e1b328 == (code *)0x0) {
				pcRam0000000005e1b328 = (code *)func_0x026009d0(&UNK_011700ad /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
			}
			(*pcRam0000000005e1b328)(pUVar3,&uStack_30);
			return;
		}
		code_r0x026b9dec:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.AnchorPosition = 1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

