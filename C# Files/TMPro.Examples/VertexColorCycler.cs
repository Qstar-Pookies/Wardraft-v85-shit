// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class VertexColorCycler.<AnimateVertexColors>d__3 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 71
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public VertexColorCycler <>4__this; // 0x20
	private TMP_TextInfo <textInfo>5__2; // 0x28
	private int <currentCharacter>5__3; // 0x30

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
		uint uVar1;
		uint uVar2;
		int iVar3;
		TMPro_TMP_Text_o *pTVar4;
		Il2CppObject *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		uint uVar5;
		TMPro_TMP_CharacterInfo_array *pTVar6;
		TMPro_TMP_TextInfo_o *pTVar7;
		TMPro_TMP_MeshInfo_array *pTVar8;
		long lVar9;
		int iVar10;
		TMPro_Examples_VertexColorCycler_o *pTVar11;
		UnityEngine_Color32_array *pUVar12;

		iVar10 = this.__1__state;
		pTVar11 = this.__4__this;
		if ((iVar10 == 2) || (iVar10 == 1)) {
			this.__1__state = -1;
		}
		else {
			if (iVar10 != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((pTVar11 == null) || (pTVar4 = pTVar11.m_TextComponent, pTVar4 == null)) goto LAB_026be46c;
			(*(pTVar4.klass.vtable)._106_ForceMeshUpdate.methodPtr) (pTVar4,0,0,(pTVar4.klass.vtable)._106_ForceMeshUpdate.method);
			if (pTVar11.m_TextComponent == null) goto LAB_026be46c;
			this._textInfo_5__2 = *(TMPro_TMP_TextInfo_o **)&(pTVar11.m_TextComponent.m_margin).z;
			func_0x026009b8(&this._textInfo_5__2);
			this._currentCharacter_5__3 = 0;
			pTVar4 = pTVar11.m_TextComponent;
			if (pTVar4 == null) goto LAB_026be46c;
			(*(pTVar4.klass.vtable)._22_get_color.methodPtr) (pTVar4,(pTVar4.klass.vtable)._22_get_color.method);
			func_0x026bdcf4(0);
			method = extraout_x1_00;
		}
		pTVar7 = this._textInfo_5__2;
		if (pTVar7 == null) {
		LAB_026be46c:
			ThrowNullReferenceException();
		}
		iVar10 = pTVar7.characterCount;
		if (iVar10 == 0) {
			__this_00 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
			UnityEngine_WaitForSeconds.ctor(__this_00,0.25);
			this.__2__current = __this_00;
			iVar10 = 1;
		}
		else {
			pTVar6 = pTVar7.characterInfo;
			if (pTVar6 == null) goto LAB_026be46c;
			uVar5 = this._currentCharacter_5__3;
			if ((uint)pTVar6.Length <= uVar5) goto LAB_026be470;
			pTVar8 = pTVar7.meshInfo;
			if (pTVar8 == null) goto LAB_026be46c;
			lVar9 = (long)(int)uVar5;
			uVar1 = (&pTVar6[0].materialReferenceIndex)[lVar9 * 0x5e];
			if ((uint)pTVar8.Length <= uVar1) goto LAB_026be470;
			if ((char)(&pTVar6[0].highlightColor)[lVar9 * 0x2f].rgba != '\0') {
				pUVar12 = pTVar8[(int)uVar1].colors32;
				uVar5 = (&pTVar6[0].vertexIndex)[lVar9 * 0x5e];
				uVar1 = UnityEngine_Random.Range(0,0xff);
				uVar2 = UnityEngine_Random.Range(0,0xff);
				iVar3 = UnityEngine_Random.Range(0,0xff);
				if (pUVar12 == null) goto LAB_026be46c;
				if ((uint)pUVar12.Length <= uVar5) {
		LAB_026be470:
					ThrowIndexOutOfRangeException();
				}
				uVar1 = uVar1 & 0xff | (uVar2 & 0xff) << 8 | iVar3 << 0x10 | 0xff000000;
				(&pUVar12[0].rgba)[(int)uVar5] = uVar1;
				if ((uint)pUVar12.Length <= uVar5 + 1) goto LAB_026be470;
				(&pUVar12[0].rgba)[(int)(uVar5 + 1)] = uVar1;
				if ((uint)pUVar12.Length <= uVar5 + 2) goto LAB_026be470;
				(&pUVar12[0].rgba)[(int)(uVar5 + 2)] = uVar1;
				if ((uint)pUVar12.Length <= uVar5 + 3) goto LAB_026be470;
				(&pUVar12[0].rgba)[(int)(uVar5 + 3)] = uVar1;
				if ((pTVar11 == null) || (pTVar4 = pTVar11.m_TextComponent, pTVar4 == null)) goto LAB_026be46c;
				(*(pTVar4.klass.vtable)._108_UpdateVertexData.methodPtr) (pTVar4,0x10,(pTVar4.klass.vtable)._108_UpdateVertexData.method);
				uVar5 = this._currentCharacter_5__3;
				method = extraout_x1_01;
			}
			iVar3 = 0;
			if (iVar10 != 0) {
				iVar3 = (int)(uVar5 + 1) / iVar10;
			}
			this._currentCharacter_5__3 = (uVar5 + 1) - iVar3 * iVar10;
			__this_00 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
			UnityEngine_WaitForSeconds.ctor(__this_00,0.05);
			this.__2__current = __this_00;
			iVar10 = 2;
		}
		func_0x026009b8(&this.__2__current,__this_00);
		this.__1__state = iVar10;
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
		uVar1 = func_0x02600a20(& Method_TMPro_Examples_VertexColorCycler_<AnimateVertexColors>d__3_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: TMPro.Examples
public class VertexColorCycler : MonoBehaviour // TypeDefIndex: 72
{
	// Fields
	private TMP_Text m_TextComponent; // 0x20

	// Methods

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		TMPro_TMP_Text_o *pTVar4;
		TMPro_TMP_Text_o **ppTVar5;

		pTVar4 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<TMP_Text>__);
		ppTVar5 = &this.m_TextComponent;
		*ppTVar5 = pTVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppTVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppTVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void Start()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;

		pSVar1 = TMPro_Examples_VertexColorCycler.AnimateVertexColors(this,method);
		if (pSVar1 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar3,uVar4,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar2 = (*pcRam0000000005e1aed0)(this);
			if ((uVar2 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(this,pSVar1);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar3,uVar4,0);
		}
		uVar4 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar3,uVar4);
	}

	[IteratorStateMachine(typeof(VertexColorCycler.<AnimateVertexColors>d__3))]
	private IEnumerator AnimateVertexColors()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(TMPro_Examples_VertexColorCycler_<AnimateVertexColors>d__3_TypeInfo, method);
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

