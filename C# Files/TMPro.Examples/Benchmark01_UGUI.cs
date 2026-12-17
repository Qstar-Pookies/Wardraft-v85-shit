// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class Benchmark01_UGUI.<Start>d__10 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 35
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Benchmark01_UGUI <>4__this; // 0x20
	private int <i>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		TMPro_TextMeshProUGUI_o *pTVar3;
		UnityEngine_Material_o *pUVar4;
		UnityEngine_UI_Text_o *pUVar5;
		System_String_o *pSVar6;
		UnityEngine_Object_o *x;
		MethodInfo *pMVar7;
		int iVar8;
		TMPro_TextMeshProUGUI_o *pTVar9;
		TMPro_TextMeshProUGUI_c *pTVar10;
		code *pcVar11;
		TMPro_Examples_Benchmark01_UGUI_o *__this_00;
		TMPro_TextMeshProUGUI_o **ppTVar12;
		UnityEngine_UI_Text_o **ppUVar13;
		TMPro_TMP_FontAsset_o *pTVar14;
		UnityEngine_Font_o *x_00;
		UnityEngine_Object_o *y;
		int iStack_34;

		iStack_34 = 0;
		iVar8 = this.__1__state;
		bVar1 = false;
		if (iVar8 == 2) {
			iVar8 = -1;
			goto LAB_026b4650;
		}
		__this_00 = this.__4__this;
		if (iVar8 == 1) {
			iStack_34 = this._i_5__2;
			this.__1__state = -1;
			iVar8 = iStack_34 + 1;
			this._i_5__2 = iVar8;
			if (1000000 < iVar8) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				bVar1 = true;
				iVar8 = 2;
				goto LAB_026b4650;
			}
			if (__this_00 == null) goto LAB_026b4668;
		}
		else {
			if (iVar8 != 0) {
				return false;
			}
			this.__1__state = -1;
			if (__this_00 == null) goto LAB_026b4668;
			if (__this_00.BenchmarkType == 1) {
				pUVar2 = UnityEngine_Component.get_gameObject(__this_00);
				if (pUVar2 == null) goto LAB_026b4668;
				pUVar5 =  UnityEngine_GameObject.AddComponent<object>(pUVar2, Method_UnityEngine_GameObject_AddComponent<Text>__);
				ppUVar13 = &__this_00.m_textMesh;
				*ppUVar13 = pUVar5;
				func_0x026009b8(ppUVar13,pUVar5);
				x_00 = __this_00.TextMeshFont;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
				if (bVar1) {
					if (*ppUVar13 == null) goto LAB_026b4668;
					UnityEngine_UI_Text.set_font(*ppUVar13,__this_00.TextMeshFont);
				}
				if (*ppUVar13 == null) goto LAB_026b4668;
				UnityEngine_UI_Text.set_fontSize(*ppUVar13,0x30);
				if (*ppUVar13 == null) goto LAB_026b4668;
				UnityEngine_UI_Text.set_alignment(*ppUVar13,4);
			}
			else if (__this_00.BenchmarkType == 0) {
				pUVar2 = UnityEngine_Component.get_gameObject(__this_00);
				if (pUVar2 == null) goto LAB_026b4668;
				pTVar3 =  UnityEngine_GameObject.AddComponent<object>(pUVar2, Method_UnityEngine_GameObject_AddComponent<TextMeshProUGUI>__);
				ppTVar12 = &__this_00.m_textMeshPro;
				*ppTVar12 = pTVar3;
				func_0x026009b8(ppTVar12,pTVar3);
				pTVar14 = __this_00.TMProFont;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pTVar14,null);
				if (bVar1) {
					if (*ppTVar12 == null) goto LAB_026b4668;
					TMPro_TMP_Text.set_font(*ppTVar12,__this_00.TMProFont);
				}
				if (*ppTVar12 == null) goto LAB_026b4668;
				TMPro_TMP_Text.set_fontSize(*ppTVar12,48.0);
				if (*ppTVar12 == null) goto LAB_026b4668;
				TMPro_TMP_Text.set_alignment(*ppTVar12,0x202);
				if (*ppTVar12 == null) goto LAB_026b4668;
				TMPro_TMP_Text.set_extraPadding(*ppTVar12,true);
				if ((*ppTVar12 == null) || (pTVar14 = (*ppTVar12).m_fontAsset, pTVar14 == null)) goto LAB_026b4668;
				__this_00.m_material01 = pTVar14.material;
				func_0x026009b8();
				pUVar4 =  UnityEngine_Resources.Load<object>("Fonts & Materials/LiberationSans SDF - BEVEL", Method_UnityEngine_Resources_Load<Material>__);
				__this_00.m_material02 = pUVar4;
				func_0x026009b8();
			}
			iVar8 = 0;
			this._i_5__2 = 0;
		}
		if (__this_00.BenchmarkType == 1) {
			pTVar3 = __this_00.m_textMesh;
			iStack_34 = iVar8 % 1000;
			pSVar6 = System_Int32.ToString((int)&iStack_34);
			pSVar6 = System_String.Concat("The <color=#0050FF>count is: </color>",pSVar6);
			if (pTVar3 == null) goto LAB_026b4668;
			pcVar11 = (pTVar3.klass.vtable)._75_get_autoSizeTextContainer.methodPtr;
			pMVar7 = (pTVar3.klass.vtable)._75_get_autoSizeTextContainer.method;
		LAB_026b4634:
			(*pcVar11)(pTVar3,pSVar6,pMVar7);
		}
		else if (__this_00.BenchmarkType == 0) {
			pTVar3 = __this_00.m_textMeshPro;
			iStack_34 = iVar8 % 1000;
			pSVar6 = System_Int32.ToString((int)&iStack_34);
			pSVar6 = System_String.Concat("The <#0050FF>count is: </color>",pSVar6);
			if (pTVar3 == null) {
		LAB_026b4668:
				ThrowNullReferenceException();
			}
			(*(pTVar3.klass.vtable)._66_set_text.methodPtr) (pTVar3,pSVar6,(pTVar3.klass.vtable)._66_set_text.method);
			if (this._i_5__2 % 1000 == 999) {
				pTVar3 = __this_00.m_textMeshPro;
				if (pTVar3 == null) goto LAB_026b4668;
				x =  (*(pTVar3.klass.vtable)._67_get_fontSharedMaterial.methodPtr) (pTVar3,(pTVar3.klass.vtable)._67_get_fontSharedMaterial.method);
				y = __this_00.m_material01;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(x,y);
				pTVar9 = __this_00.m_textMeshPro;
				if (bVar1) {
					if (pTVar9 == null) goto LAB_026b4668;
					pTVar10 = pTVar9.klass;
					pSVar6 = __this_00.m_material02;
				}
				else {
					if (pTVar9 == null) goto LAB_026b4668;
					pTVar10 = pTVar9.klass;
					pSVar6 = __this_00.m_material01;
				}
				(*(pTVar10.vtable)._68_set_fontSharedMaterial.methodPtr) (pTVar9,pSVar6,(pTVar10.vtable)._68_set_fontSharedMaterial.method);
				pcVar11 = (pTVar3.klass.vtable)._68_set_fontSharedMaterial.methodPtr;
				pMVar7 = (pTVar3.klass.vtable)._68_set_fontSharedMaterial.method;
				goto LAB_026b4634;
			}
		}
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		iVar8 = 1;
		bVar1 = true;
		LAB_026b4650:
		this.__1__state = iVar8;
		return bVar1;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_TMPro_Examples_Benchmark01_UGUI_<Start>d__10_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: TMPro.Examples
public class Benchmark01_UGUI : MonoBehaviour // TypeDefIndex: 36
{
	// Fields
	public int BenchmarkType; // 0x20
	public Canvas canvas; // 0x28
	public TMP_FontAsset TMProFont; // 0x30
	public Font TextMeshFont; // 0x38
	private TextMeshProUGUI m_textMeshPro; // 0x40
	private Text m_textMesh; // 0x48
	private const string label01 = "The <#0050FF>count is: </color>";
	private const string label02 = "The <color=#0050FF>count is: </color>";
	private Material m_material01; // 0x50
	private Material m_material02; // 0x58

	// Methods

	[IteratorStateMachine(typeof(Benchmark01_UGUI.<Start>d__10))]
	private IEnumerator Start()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(TMPro_Examples_Benchmark01_UGUI_<Start>d__10_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

