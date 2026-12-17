// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class TeleType.<Start>d__4 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 50
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public TeleType <>4__this; // 0x20
	private int <totalVisibleCharacters>5__2; // 0x28
	private int <counter>5__3; // 0x2C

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
		int iVar1;
		undefined1 auVar2 [16];
		undefined1 auVar3 [16];
		undefined1 auVar4 [16];
		undefined1 auVar5 [16];
		TMPro_TMP_Text_o *pTVar6;
		Il2CppObject *__this_00;
		ulong uVar7;
		long lVar8;
		int iVar9;
		TMPro_Examples_TeleType_o *pTVar10;
		undefined1 auVar11 [16];

		auVar11._8_8_ = method;
		auVar11._0_8_ = this;
		uVar7 = auVar11._8_8_;
		if (4 < (uint)this.__1__state) {
			return false;
		}
		pTVar10 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (pTVar10 == null) goto code_r0x026b7a28;
			pTVar6 = pTVar10.m_textMeshPro;
			auVar2._8_8_ = 0;
			auVar2._0_8_ = uVar7;
			auVar11 = auVar2 << 0x40;
			if (pTVar6 == null) goto code_r0x026b7a28;
			auVar11 = (*(pTVar6.klass.vtable)._106_ForceMeshUpdate.methodPtr) (pTVar6,0,0,(pTVar6.klass.vtable)._106_ForceMeshUpdate.method);
			uVar7 = auVar11._8_8_;
			if ((pTVar10.m_textMeshPro == null) || (lVar8 = *(long *)&(pTVar10.m_textMeshPro.m_margin).z, lVar8 == 0)) goto code_r0x026b7a28;
			iVar9 = 0;
			this._totalVisibleCharacters_5__2 = *(int *)(lVar8 + 0x18);
			this._counter_5__3 = 0;
			break;
		case 1:
			this.__1__state = -1;
			if (pTVar10 == null) goto code_r0x026b7a28;
			pTVar6 = pTVar10.m_textMeshPro;
			auVar3._8_8_ = 0;
			auVar3._0_8_ = uVar7;
			auVar11 = auVar3 << 0x40;
			if (pTVar6 == null) goto code_r0x026b7a28;
			(*(pTVar6.klass.vtable)._66_set_text.methodPtr) (pTVar6,pTVar10.label02,(pTVar6.klass.vtable)._66_set_text.method);
			__this_00 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(__this_00,1.0);
			this.__2__current = __this_00;
			iVar9 = 2;
			goto code_r0x026b7a0c;
		case 2:
			this.__1__state = -1;
			if (pTVar10 != null) {
				pTVar6 = pTVar10.m_textMeshPro;
				auVar4._8_8_ = 0;
				auVar4._0_8_ = uVar7;
				auVar11 = auVar4 << 0x40;
				if (pTVar6 != null) {
					(*(pTVar6.klass.vtable)._66_set_text.methodPtr) (pTVar6,pTVar10.label01,(pTVar6.klass.vtable)._66_set_text.method);
					__this_00 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(__this_00,1.0);
					this.__2__current = __this_00;
					iVar9 = 3;
					goto code_r0x026b7a0c;
				}
			}
			goto code_r0x026b7a28;
		case 3:
			this.__1__state = -1;
			goto code_r0x026b79a0;
		case 4:
			this.__1__state = -1;
			if (pTVar10 == null) goto code_r0x026b7a28;
			iVar9 = this._totalVisibleCharacters_5__2 + 1;
			iVar1 = 0;
			if (iVar9 != 0) {
				iVar1 = this._counter_5__3 / iVar9;
			}
			iVar9 = this._counter_5__3 - iVar1 * iVar9;
		}
		auVar5._8_8_ = 0;
		auVar5._0_8_ = uVar7;
		auVar11 = auVar5 << 0x40;
		if (pTVar10.m_textMeshPro == null) {
		code_r0x026b7a28:
			ThrowNullReferenceException(auVar11._0_8_,auVar11._8_8_);
		}
		TMPro_TMP_Text.set_maxVisibleCharacters(pTVar10.m_textMeshPro,iVar9);
		if (iVar9 < this._totalVisibleCharacters_5__2) {
		code_r0x026b79a0:
			this._counter_5__3 = this._counter_5__3 + 1;
			__this_00 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(__this_00,0.05);
			this.__2__current = __this_00;
			iVar9 = 4;
		}
		else {
			__this_00 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(__this_00,1.0);
			this.__2__current = __this_00;
			iVar9 = 1;
		}
		code_r0x026b7a0c:
		func_0x026009b8(&this.__2__current,__this_00);
		this.__1__state = iVar9;
		return true;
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
		uVar1 = func_0x02600a20(& Method_TMPro_Examples_TeleType_<Start>d__4_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: TMPro.Examples
public class TeleType : MonoBehaviour // TypeDefIndex: 51
{
	// Fields
	private string label01; // 0x20
	private string label02; // 0x28
	private TMP_Text m_textMeshPro; // 0x30

	// Methods

	private void Awake()
	{
		TMPro_TMP_Text_o *pTVar1;
		TMPro_TMP_Text_o **ppTVar2;

		pTVar1 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<TMP_Text>__);
		ppTVar2 = &this.m_textMeshPro;
		*ppTVar2 = pTVar1;
		func_0x026009b8(ppTVar2,pTVar1);
		pTVar1 = *ppTVar2;
		if (pTVar1 != null) {
			(*(pTVar1.klass.vtable)._66_set_text.methodPtr) (pTVar1,this.label01,(pTVar1.klass.vtable)._66_set_text.method);
			if (this.m_textMeshPro != null) {
				TMPro_TMP_Text.set_enableWordWrapping(this.m_textMeshPro,true);
				pTVar1 = *ppTVar2;
				if (pTVar1 != null) {
					if ((*(int *)&pTVar1.m_IsAutoSizePointSizeSet == 2) && (pTVar1.m_fontSizeMin == 3.58732e-43)) {
						return;
					}
					pTVar1.m_fontSizeMin = 3.58732e-43;
					*(undefined4 *)&pTVar1.m_IsAutoSizePointSizeSet = 2;
					*(undefined1 *)&pTVar1.m_marginLeft = 1;
					(*(pTVar1.klass.vtable)._28_SetVerticesDirty.methodPtr) (pTVar1,(pTVar1.klass.vtable)._28_SetVerticesDirty.method);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(TeleType.<Start>d__4))]
	private IEnumerator Start()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(TMPro_Examples_TeleType_<Start>d__4_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
		this.label01 = "Example <sprite=2> of using <sprite=7> <#ffa000>Graphics Inline</color> <sprite=5> with Text in <font=\"Bangers SDF\" material=\"Bangers SDF - Drop Shadow\">TextMesh<#40a0ff>Pro</color></font><sprite=0> and Unity<sprite=1>";
		func_0x026009b8();
		this.label02 = "Example <sprite=2> of using <sprite=7> <#ffa000>Graphics Inline</color> <sprite=5> with Text in <font=\"Bangers SDF\" material=\"Bangers SDF - Drop Shadow\">TextMesh<#40a0ff>Pro</color></font><sprite=0> and Unity<sprite=2>";
		func_0x026009b8();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

