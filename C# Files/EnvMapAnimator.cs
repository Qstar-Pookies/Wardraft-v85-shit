// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class EnvMapAnimator.<Start>d__4 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public EnvMapAnimator <>4__this; // 0x20
	private Matrix4x4 <matrix>5__2; // 0x28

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
		UnityEngine_Matrix4x4_o *__this_00;
		UnityEngine_Vector3_o pos;
		MethodInfo *extraout_x1;
		EnvMapAnimator_o *pEVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o euler;
		UnityEngine_Quaternion_o q;
		UnityEngine_Matrix4x4_o UStack_f0;
		UnityEngine_Matrix4x4_o UStack_b0;

		pEVar1 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			(this._matrix_5__2).m20 = 0.0;
			(this._matrix_5__2).m30 = 0.0;
			(this._matrix_5__2).m00 = 0.0;
			(this._matrix_5__2).m10 = 0.0;
			(this._matrix_5__2).m21 = 0.0;
			(this._matrix_5__2).m31 = 0.0;
			(this._matrix_5__2).m01 = 0.0;
			(this._matrix_5__2).m11 = 0.0;
			(this._matrix_5__2).m22 = 0.0;
			(this._matrix_5__2).m32 = 0.0;
			(this._matrix_5__2).m02 = 0.0;
			(this._matrix_5__2).m12 = 0.0;
			(this._matrix_5__2).m23 = 0.0;
			(this._matrix_5__2).m33 = 0.0;
			(this._matrix_5__2).m03 = 0.0;
			(this._matrix_5__2).m13 = 0.0;
		}
		pos = UnityEngine_Vector3.zeroVector;
		fVar2 = UnityEngine_Time.get_time();
		if (pEVar1 != null) {
			fVar5 = (pEVar1.RotationSpeeds).x;
			__this_00 = &this._matrix_5__2;
			fVar3 = UnityEngine_Time.get_time();
			fVar6 = (pEVar1.RotationSpeeds).y;
			fVar4 = UnityEngine_Time.get_time();
			euler.x = fVar2 * fVar5 * 0.017453292;
			euler.y = fVar3 * fVar6 * 0.017453292;
			euler.z = fVar4 * (pEVar1.RotationSpeeds).z * 0.017453292;
			q = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
			UnityEngine_Matrix4x4.SetTRS(__this_00,pos,q,UnityEngine_Vector3.oneVector);
			UStack_f0.m22 = (this._matrix_5__2).m22;
			UStack_f0.m32 = (this._matrix_5__2).m32;
			UStack_f0.m02 = (this._matrix_5__2).m02;
			UStack_f0.m12 = (this._matrix_5__2).m12;
			UStack_f0.m23 = (this._matrix_5__2).m23;
			UStack_f0.m33 = (this._matrix_5__2).m33;
			UStack_f0.m03 = (this._matrix_5__2).m03;
			UStack_f0.m13 = (this._matrix_5__2).m13;
			UStack_f0.m20 = (this._matrix_5__2).m20;
			UStack_f0.m30 = (this._matrix_5__2).m30;
			UStack_f0.m00 = __this_00.m00;
			UStack_f0.m10 = __this_00.m10;
			UStack_f0.m21 = (this._matrix_5__2).m21;
			UStack_f0.m31 = (this._matrix_5__2).m31;
			UStack_f0.m01 = (this._matrix_5__2).m01;
			UStack_f0.m11 = (this._matrix_5__2).m11;
			UStack_b0._0_8_ = UStack_f0._0_8_;
			UStack_b0._8_8_ = UStack_f0._8_8_;
			UStack_b0._16_8_ = UStack_f0._16_8_;
			UStack_b0._24_8_ = UStack_f0._24_8_;
			UStack_b0._32_8_ = UStack_f0._32_8_;
			UStack_b0._40_8_ = UStack_f0._40_8_;
			UStack_b0._48_8_ = UStack_f0._48_8_;
			UStack_b0._56_8_ = UStack_f0._56_8_;
			if (pEVar1.m_material != null) {
				UnityEngine_Material.SetMatrix(pEVar1.m_material,"_EnvMatrix",&UStack_f0);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
		}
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
		uVar1 = func_0x02600a20(&Method_EnvMapAnimator_<Start>d__4_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
public class EnvMapAnimator : MonoBehaviour // TypeDefIndex: 22
{
	// Fields
	public Vector3 RotationSpeeds; // 0x20
	private TMP_Text m_textMeshPro; // 0x30
	private Material m_material; // 0x38

	// Methods

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		TMPro_TMP_Text_o *pTVar4;
		TMPro_TMP_Text_o **ppTVar5;

		pTVar4 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<TMP_Text>__);
		ppTVar5 = &this.m_textMeshPro;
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

	[IteratorStateMachine(typeof(EnvMapAnimator.<Start>d__4))]
	private IEnumerator Start()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(EnvMapAnimator_<Start>d__4_TypeInfo,method);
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

