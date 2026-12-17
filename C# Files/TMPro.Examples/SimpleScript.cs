// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: TMPro.Examples
public class SimpleScript : MonoBehaviour // TypeDefIndex: 47
{
	// Fields
	private TextMeshPro m_textMeshPro; // 0x20
	private const string label = "The <#0050FF>count is: </color>{0:2}";
	private float m_frame; // 0x28

	// Methods

	private void Start()
	{
		UnityEngine_GameObject_o *__this_00;
		TMPro_TextMeshPro_o *pTVar1;
		TMPro_TextMeshPro_o **ppTVar2;

		__this_00 = UnityEngine_Component.get_gameObject(this);
		if (__this_00 != null) {
			pTVar1 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
			ppTVar2 = &this.m_textMeshPro;
			*ppTVar2 = pTVar1;
			func_0x026009b8(ppTVar2,pTVar1);
			pTVar1 = *ppTVar2;
			if (pTVar1 != null) {
				(*(pTVar1.klass.vtable)._76_set_autoSizeTextContainer.methodPtr) (pTVar1,1,(pTVar1.klass.vtable)._76_set_autoSizeTextContainer.method);
				if (*ppTVar2 != null) {
					TMPro_TMP_Text.set_fontSize(*ppTVar2,48.0);
					if (*ppTVar2 != null) {
						TMPro_TMP_Text.set_alignment(*ppTVar2,0x202);
						pTVar1 = *ppTVar2;
						if (pTVar1 != null) {
							if (*(char *)&pTVar1.m_lineSpacing == '\0') {
								return;
							}
							*(undefined1 *)&pTVar1.m_lineSpacing = 0;
							*(undefined1 *)&pTVar1.m_marginLeft = 1;
							(*(pTVar1.klass.vtable)._28_SetVerticesDirty.methodPtr) (pTVar1,(pTVar1.klass.vtable)._28_SetVerticesDirty.method,0);
							(*(pTVar1.klass.vtable)._27_SetLayoutDirty.methodPtr) (pTVar1,(pTVar1.klass.vtable)._27_SetLayoutDirty.method);
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		System_String_o *sourceText;
		TMPro_TextMeshPro_o *__this_00;
		float fVar1;
		float fVar2;
		undefined1 auVar3 [16];

		auVar3._8_8_ = method;
		auVar3._0_8_ = this;
		sourceText = "The <#0050FF>count is: </color>{0:2}";
		__this_00 = this.m_textMeshPro;
		if (__this_00 != null) {
			fVar1 = (float)FUN_05699b10(this.m_frame,0x447a0000);
			TMPro_TMP_Text.SetText(__this_00,sourceText,fVar1);
			fVar2 = this.m_frame;
			fVar1 = UnityEngine_Time.get_deltaTime();
			this.m_frame = fVar2 + fVar1;
			return;
		}
		ThrowNullReferenceException(auVar3._0_8_,auVar3._8_8_);
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

