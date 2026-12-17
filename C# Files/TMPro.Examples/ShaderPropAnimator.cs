// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class ShaderPropAnimator.<AnimateProperties>d__6 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 45
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ShaderPropAnimator <>4__this; // 0x20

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
		UnityEngine_WaitForEndOfFrame_o *__this_00;
		UnityEngine_Material_o *__this_01;
		TMPro_Examples_ShaderPropAnimator_o *pTVar1;
		float fVar2;
		float fVar3;
		float fVar4;

		pTVar1 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			if (pTVar1 == null) goto LAB_026b6768;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			fVar2 = UnityEngine_Random.Range(0.0,1.0);
			if (pTVar1 == null) goto LAB_026b6768;
			pTVar1.m_frame = fVar2;
		}
		if (pTVar1.GlowCurve != null) {
			fVar2 = UnityEngine_AnimationCurve.Evaluate(pTVar1.GlowCurve,pTVar1.m_frame);
			__this_01 = pTVar1.m_Material;
			if ((TMPro_ShaderUtilities_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (__this_01 != null) {
				UnityEngine_Material.SetFloat(__this_01,TMPro_ShaderUtilities.ID_GlowPower,fVar2);
				fVar4 = pTVar1.m_frame;
				fVar2 = UnityEngine_Time.get_deltaTime();
				fVar3 = UnityEngine_Random.Range(0.2,0.3);
				pTVar1.m_frame = fVar4 + fVar2 * fVar3;
				__this_00 =  func_0x02600c80(UnityEngine_WaitForEndOfFrame_TypeInfo);
				UnityEngine_WaitForEndOfFrame.ctor(__this_00);
				this.__2__current = __this_00;
				func_0x026009b8(&this.__2__current,__this_00);
				this.__1__state = 1;
				return true;
			}
		}
		LAB_026b6768:
		ThrowNullReferenceException();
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
		uVar1 = func_0x02600a20(& Method_TMPro_Examples_ShaderPropAnimator_<AnimateProperties>d__6_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: TMPro.Examples
public class ShaderPropAnimator : MonoBehaviour // TypeDefIndex: 46
{
	// Fields
	private Renderer m_Renderer; // 0x20
	private Material m_Material; // 0x28
	public AnimationCurve GlowCurve; // 0x30
	public float m_frame; // 0x38

	// Methods

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Renderer_o *pUVar4;
		UnityEngine_Renderer_o **ppUVar5;

		pUVar4 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Renderer>__);
		ppUVar5 = &this.m_Renderer;
		*ppUVar5 = pUVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppUVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppUVar5 >> 0xc & 0x3f);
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

		pSVar1 = TMPro_Examples_ShaderPropAnimator.AnimateProperties(this,method);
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

	[IteratorStateMachine(typeof(ShaderPropAnimator.<AnimateProperties>d__6))]
	private IEnumerator AnimateProperties()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(TMPro_Examples_ShaderPropAnimator_<AnimateProperties>d__6_TypeInfo, method);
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

