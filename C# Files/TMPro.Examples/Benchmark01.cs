// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class Benchmark01.<Start>d__10 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 33
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Benchmark01 <>4__this; // 0x20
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
		Il2CppType *handle;
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		TMPro_TextMeshPro_o *pTVar3;
		UnityEngine_Material_o *pUVar4;
		UnityEngine_Component_o *__this_00;
		System_Type_o *systemTypeInstance;
		UnityEngine_Renderer_o *__this_01;
		UnityEngine_Object_o *x;
		System_String_o *pSVar5;
		int iVar6;
		TMPro_TextMeshPro_o *pTVar7;
		TMPro_TextMeshPro_c *pTVar8;
		TMPro_Examples_Benchmark01_o *__this_02;
		UnityEngine_TextMesh_o *pUVar9;
		TMPro_TextMeshPro_o **ppTVar10;
		UnityEngine_TextMesh_o **ppUVar11;
		TMPro_TMP_FontAsset_o *pTVar12;
		UnityEngine_Font_o *pUVar13;
		UnityEngine_Object_o *y;
		int iStack_34;

		iStack_34 = 0;
		iVar6 = this.__1__state;
		bVar1 = false;
		if (iVar6 == 2) {
			iVar6 = -1;
		}
		else {
			__this_02 = this.__4__this;
			if (iVar6 == 1) {
				iStack_34 = this._i_5__2;
				this.__1__state = -1;
				iVar6 = iStack_34 + 1;
				this._i_5__2 = iVar6;
				if (1000000 < iVar6) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					bVar1 = true;
					iVar6 = 2;
					goto LAB_026b40c4;
				}
				if (__this_02 == null) goto LAB_026b40dc;
			}
			else {
				if (iVar6 != 0) {
					return false;
				}
				this.__1__state = -1;
				if (__this_02 == null) goto LAB_026b40dc;
				if (__this_02.BenchmarkType == 1) {
					pUVar2 = UnityEngine_Component.get_gameObject(__this_02);
					if (pUVar2 == null) goto LAB_026b40dc;
					pUVar9 =  UnityEngine_GameObject.AddComponent<object>(pUVar2, Method_UnityEngine_GameObject_AddComponent<TextMesh>__);
					ppUVar11 = &__this_02.m_textMesh;
					*ppUVar11 = pUVar9;
					func_0x026009b8(ppUVar11,pUVar9);
					pUVar13 = __this_02.TextMeshFont;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar13,null);
					handle = UnityEngine_Font_var;
					pUVar9 = *ppUVar11;
					if (bVar1) {
						if (pUVar9 == null) goto LAB_026b40dc;
						UnityEngine_TextMesh.set_font(pUVar9,__this_02.TextMeshFont);
						__this_00 = __this_02.m_textMesh;
					}
					else {
						if ((System_Type_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						systemTypeInstance = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
						pUVar13 =  UnityEngine_Resources.Load("Fonts/ARIAL",systemTypeInstance);
						if (pUVar9 == null) goto LAB_026b40dc;
						if (pUVar13 == null) {
							pUVar13 = 0x0;
						}
						else if (pUVar13.klass != UnityEngine_Font_TypeInfo) {
							pUVar13 = 0x0;
						}
						UnityEngine_TextMesh.set_font(pUVar9,pUVar13);
						__this_00 = *ppUVar11;
					}
					if (__this_00 == null) goto LAB_026b40dc;
					__this_01 =  UnityEngine_Component.GetComponent<object>(__this_00,  Method_UnityEngine_Component_GetComponent<Renderer>__);
					if (((*ppUVar11 == null) || (pUVar13 = UnityEngine_TextMesh.get_font(*ppUVar11), pUVar13 == null)) || (pUVar4 = UnityEngine_Font.get_material(pUVar13), __this_01 == null)) goto LAB_026b40dc;
					UnityEngine_Renderer.set_sharedMaterial(__this_01,pUVar4);
					if (*ppUVar11 == null) goto LAB_026b40dc;
					UnityEngine_TextMesh.set_fontSize(*ppUVar11,0x30);
					if (*ppUVar11 == null) goto LAB_026b40dc;
					UnityEngine_TextMesh.set_anchor(*ppUVar11,4);
				}
				else if (__this_02.BenchmarkType == 0) {
					pUVar2 = UnityEngine_Component.get_gameObject(__this_02);
					if (pUVar2 == null) goto LAB_026b40dc;
					pTVar3 =  UnityEngine_GameObject.AddComponent<object>(pUVar2, Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
					ppTVar10 = &__this_02.m_textMeshPro;
					*ppTVar10 = pTVar3;
					func_0x026009b8(ppTVar10,pTVar3);
					pTVar3 = *ppTVar10;
					if (pTVar3 == null) goto LAB_026b40dc;
					(*(pTVar3.klass.vtable)._76_set_autoSizeTextContainer.methodPtr) (pTVar3,1,(pTVar3.klass.vtable)._76_set_autoSizeTextContainer.method);
					pTVar12 = __this_02.TMProFont;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pTVar12,null);
					if (bVar1) {
						if (*ppTVar10 == null) goto LAB_026b40dc;
						TMPro_TMP_Text.set_font(*ppTVar10,__this_02.TMProFont);
					}
					if (*ppTVar10 == null) goto LAB_026b40dc;
					TMPro_TMP_Text.set_fontSize(*ppTVar10,48.0);
					if (*ppTVar10 == null) goto LAB_026b40dc;
					TMPro_TMP_Text.set_alignment(*ppTVar10,0x202);
					if (*ppTVar10 == null) goto LAB_026b40dc;
					TMPro_TMP_Text.set_extraPadding(*ppTVar10,true);
					if (*ppTVar10 == null) goto LAB_026b40dc;
					TMPro_TMP_Text.set_enableWordWrapping(*ppTVar10,false);
					if ((*ppTVar10 == null) || (pTVar12 = (*ppTVar10).m_fontAsset, pTVar12 == null)) goto LAB_026b40dc;
					__this_02.m_material01 = pTVar12.material;
					func_0x026009b8();
					pUVar4 =  UnityEngine_Resources.Load<object>("Fonts & Materials/LiberationSans SDF - Drop Shadow", Method_UnityEngine_Resources_Load<Material>__);
					__this_02.m_material02 = pUVar4;
					func_0x026009b8();
				}
				iVar6 = 0;
				this._i_5__2 = 0;
			}
			if (__this_02.BenchmarkType == 1) {
				pUVar9 = __this_02.m_textMesh;
				iStack_34 = iVar6 % 1000;
				pSVar5 = System_Int32.ToString((int)&iStack_34);
				pSVar5 = System_String.Concat("The <color=#0050FF>count is: </color>",pSVar5);
				if (pUVar9 == null) goto LAB_026b40dc;
				UnityEngine_TextMesh.set_text(pUVar9,pSVar5);
			}
			else if (__this_02.BenchmarkType == 0) {
				if (__this_02.m_textMeshPro == null) {
		LAB_026b40dc:
					ThrowNullReferenceException();
				}
				TMPro_TMP_Text.SetText(__this_02.m_textMeshPro,"The <#0050FF>count is: </color>{0}", (float)(iVar6 % 1000));
				if (this._i_5__2 % 1000 == 999) {
					pTVar3 = __this_02.m_textMeshPro;
					if (pTVar3 == null) goto LAB_026b40dc;
					x =  (*(pTVar3.klass.vtable)._67_get_fontSharedMaterial.methodPtr) (pTVar3,(pTVar3.klass.vtable)._67_get_fontSharedMaterial.method);
					y = __this_02.m_material01;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Equality(x,y);
					pTVar7 = __this_02.m_textMeshPro;
					if (bVar1) {
						if (pTVar7 == null) goto LAB_026b40dc;
						pTVar8 = pTVar7.klass;
						pUVar4 = __this_02.m_material02;
					}
					else {
						if (pTVar7 == null) goto LAB_026b40dc;
						pTVar8 = pTVar7.klass;
						pUVar4 = __this_02.m_material01;
					}
					(*(pTVar8.vtable)._68_set_fontSharedMaterial.methodPtr) (pTVar7,pUVar4,(pTVar8.vtable)._68_set_fontSharedMaterial.method);
					(*(pTVar3.klass.vtable)._68_set_fontSharedMaterial.methodPtr) (pTVar3,pUVar4,(pTVar3.klass.vtable)._68_set_fontSharedMaterial.method);
				}
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar6 = 1;
			bVar1 = true;
		}
		LAB_026b40c4:
		this.__1__state = iVar6;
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
		uVar1 = func_0x02600a20(& Method_TMPro_Examples_Benchmark01_<Start>d__10_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: TMPro.Examples
public class Benchmark01 : MonoBehaviour // TypeDefIndex: 34
{
	// Fields
	public int BenchmarkType; // 0x20
	public TMP_FontAsset TMProFont; // 0x28
	public Font TextMeshFont; // 0x30
	private TextMeshPro m_textMeshPro; // 0x38
	private TextContainer m_textContainer; // 0x40
	private TextMesh m_textMesh; // 0x48
	private const string label01 = "The <#0050FF>count is: </color>{0}";
	private const string label02 = "The <color=#0050FF>count is: </color>";
	private Material m_material01; // 0x50
	private Material m_material02; // 0x58

	// Methods

	[IteratorStateMachine(typeof(Benchmark01.<Start>d__10))]
	private IEnumerator Start()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(TMPro_Examples_Benchmark01_<Start>d__10_TypeInfo,method);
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

