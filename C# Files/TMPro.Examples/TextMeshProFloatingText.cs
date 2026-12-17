// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class TextMeshProFloatingText.<DisplayTextMeshFloatingText>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 55
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public TextMeshProFloatingText <>4__this; // 0x20
	private float <CountDuration>5__2; // 0x28
	private float <starting_Count>5__3; // 0x2C
	private float <current_Count>5__4; // 0x30
	private Vector3 <start_pos>5__5; // 0x34
	private Color32 <start_color>5__6; // 0x40
	private float <alpha>5__7; // 0x44
	private float <fadeDuration>5__8; // 0x48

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
		int iVar2;
		uint uVar3;
		System_String_o *value;
		System_Collections_IEnumerator_o *routine;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		TMPro_Examples_TextMeshProFloatingText_o *__this_00;
		UnityEngine_WaitForSeconds_array *pUVar4;
		UnityEngine_TextMesh_o *__this_01;
		UnityEngine_Transform_o *pUVar5;
		float fVar6;
		float fVar7;
		undefined4 uVar8;
		undefined8 in_d2;
		undefined4 uVar9;
		undefined8 in_d3;
		undefined4 uVar10;
		float fVar11;
		UnityEngine_Color_o UVar12;
		UnityEngine_Quaternion_o q2;
		UnityEngine_Quaternion_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o value_00;
		int iStack_44;

		uVar10 = (undefined4)((ulong)in_d3 >> 0x20);
		uVar9 = (undefined4)((ulong)in_d2 >> 0x20);
		iVar2 = this.__1__state;
		__this_00 = this.__4__this;
		if (iVar2 == 2) {
			this.__1__state = -1;
			if ((__this_00 != null) && (__this_00.m_floatingText_Transform != null)) {
				UnityEngine_Transform.set_position(__this_00.m_floatingText_Transform,this._start_pos_5__5);
				routine = TMPro_Examples_TextMeshProFloatingText.DisplayTextMeshFloatingText(__this_00,method_00);
				UnityEngine_MonoBehaviour.StartCoroutine(__this_00,routine);
				return false;
			}
			goto LAB_026b9254;
		}
		if (iVar2 == 1) {
			this.__1__state = -1;
		}
		else {
			if (iVar2 != 0) {
				return false;
			}
			uVar8 = 0;
			this.__1__state = -1;
			this._CountDuration_5__2 = 2.0;
			fVar6 = UnityEngine_Random.Range(5.0,20.0);
			this._starting_Count_5__3 = fVar6;
			this._current_Count_5__4 = fVar6;
			if ((__this_00 == null) || (__this_00.m_floatingText_Transform == null)) goto LAB_026b9254;
			UVar14 = UnityEngine_Transform.get_position(__this_00.m_floatingText_Transform);
			(this._start_pos_5__5).x = UVar14.x;
			(this._start_pos_5__5).y = UVar14.y;
			(this._start_pos_5__5).z = UVar14.z;
			if (__this_00.m_textMesh == null) goto LAB_026b9254;
			UVar12 = UnityEngine_TextMesh.get_color(__this_00.m_textMesh);
			iVar2 = func_0x026bdcf4(UVar12.r,CONCAT44(uVar8,UVar12.g),CONCAT44(uVar9,UVar12.b), CONCAT44(uVar10,UVar12.a),0);
			fVar7 = this._CountDuration_5__2;
			fVar6 = this._starting_Count_5__3;
			(this._start_color_5__6).rgba = iVar2;
			(this._start_color_5__6).r = 0;
			(this._start_color_5__6).g = 0;
			(this._start_color_5__6).b = 0x7f;
			(this._start_color_5__6).a = 0x43;
			this._alpha_5__7 = (3.0 / fVar6) * fVar7;
			method = extraout_x1_00;
		}
		fVar6 = this._current_Count_5__4;
		if (fVar6 <= 0.0) {
			if ((TMPro_Examples_TextMeshProFloatingText_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(TMPro_Examples_TextMeshProFloatingText_TypeInfo,method);
			}
			pUVar4 = TMPro_Examples_TextMeshProFloatingText.k_WaitForSecondsRandom;
			uVar3 = UnityEngine_Random.Range(0,0x14);
			if (pUVar4 != null) {
				this.__2__current = pUVar4[(int)uVar3];
				func_0x026009b8(&this.__2__current);
				this.__1__state = 2;
				return true;
			}
		}
		else {
			fVar7 = UnityEngine_Time.get_deltaTime();
			fVar6 = fVar6 - (fVar7 / this._CountDuration_5__2) * this._starting_Count_5__3;
			this._current_Count_5__4 = fVar6;
			if (fVar6 <= 3.0) {
				fVar11 = *(float *)&(this._start_color_5__6).r;
				fVar7 = UnityEngine_Time.get_deltaTime();
				fVar6 = this._current_Count_5__4;
				fVar11 = fVar11 - (fVar7 / this._alpha_5__7) * 255.0;
				fVar7 = fVar11;
				if (255.0 < fVar11) {
					fVar7 = 255.0;
				}
				if (fVar11 < 0.0) {
					fVar7 = 0.0;
				}
				*(float *)&(this._start_color_5__6).r = fVar7;
			}
			iStack_44 = -0x80000000;
			if (fVar6 != INFINITY) {
				iStack_44 = (int)fVar6;
			}
			if (__this_00 == null) goto LAB_026b9254;
			__this_01 = __this_00.m_textMesh;
			value = System_Int32.ToString((int)&iStack_44);
			if (__this_01 == null) goto LAB_026b9254;
			UnityEngine_TextMesh.set_text(__this_01,value);
			if (__this_00.m_textMesh == null) goto LAB_026b9254;
			fVar6 = (float)NEON_ucvtf((uint)*(byte *)((long)&(this._start_color_5__6).rgba + 2));
			fVar7 = (float)NEON_ucvtf((uint)*(byte *)((long)&(this._start_color_5__6).rgba + 1));
			fVar11 = (float)NEON_ucvtf((uint)(byte)(this._start_color_5__6).rgba);
			UVar12.b = fVar6 / 255.0;
			UVar12.g = fVar7 / 255.0;
			UVar12.a = (float)((int)*(float *)&(this._start_color_5__6).r & 0xff) / 255.0;
			UVar12.r = fVar11 / 255.0;
			UnityEngine_TextMesh.set_color(__this_00.m_textMesh,UVar12);
			pUVar5 = __this_00.m_floatingText_Transform;
			if (pUVar5 == null) goto LAB_026b9254;
			UVar14 = UnityEngine_Transform.get_position(pUVar5);
			fVar7 = this._starting_Count_5__3;
			fVar6 = UnityEngine_Time.get_deltaTime();
			UVar15.x = UVar14.x + 0.0;
			UVar15.y = UVar14.y + fVar7 * fVar6;
			UVar15.z = UVar14.z + 0.0;
			UnityEngine_Transform.set_position(pUVar5,UVar15);
			if (__this_00.m_cameraTransform == null) goto LAB_026b9254;
			UVar14 = __this_00.lastPOS;
			UVar15 = UnityEngine_Transform.get_position(__this_00.m_cameraTransform);
			bVar1 = TMPro_TMPro_ExtensionMethods.Compare(UVar14,UVar15,1000);
			if (bVar1) {
				if (__this_00.m_cameraTransform == null) goto LAB_026b9254;
				UVar13 = __this_00.lastRotation;
				q2 = UnityEngine_Transform.get_rotation(__this_00.m_cameraTransform);
				bVar1 = TMPro_TMPro_ExtensionMethods.Compare(UVar13,q2,1000);
				if (bVar1) goto LAB_026b9158;
			}
			if (__this_00.m_cameraTransform != null) {
				UVar14 = UnityEngine_Transform.get_position(__this_00.m_cameraTransform);
				pUVar5 = __this_00.m_cameraTransform;
				(__this_00.lastPOS).x = UVar14.x;
				(__this_00.lastPOS).y = UVar14.y;
				(__this_00.lastPOS).z = UVar14.z;
				if (pUVar5 != null) {
					UVar13 = UnityEngine_Transform.get_rotation(pUVar5);
					pUVar5 = __this_00.m_floatingText_Transform;
					(__this_00.lastRotation).x = UVar13.x;
					(__this_00.lastRotation).y = UVar13.y;
					(__this_00.lastRotation).z = UVar13.z;
					(__this_00.lastRotation).w = UVar13.w;
					if (pUVar5 != null) {
						UnityEngine_Transform.set_rotation(pUVar5,UVar13);
						if (__this_00.m_transform != null) {
							UVar14 = UnityEngine_Transform.get_position(__this_00.m_transform);
							if (__this_00.m_transform != null) {
								value_00.z = UVar14.z - (__this_00.lastPOS).z;
								value_00.x = UVar14.x - (__this_00.lastPOS).x;
								value_00.y = 0.0;
								UnityEngine_Transform.set_forward(__this_00.m_transform,value_00);
		LAB_026b9158:
								if ((TMPro_Examples_TextMeshProFloatingText_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								this.__2__current =  TMPro_Examples_TextMeshProFloatingText. k_WaitForEndOfFrame;
								func_0x026009b8(&this.__2__current);
								this.__1__state = 1;
								return true;
							}
						}
					}
				}
			}
		}
		LAB_026b9254:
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
		uVar1 = func_0x02600a20(& Method_TMPro_Examples_TextMeshProFloatingText_<DisplayTextMeshFloatingText>d__16_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class TextMeshProFloatingText.<DisplayTextMeshProFloatingText>d__15 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 56
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public TextMeshProFloatingText <>4__this; // 0x20
	private float <CountDuration>5__2; // 0x28
	private float <starting_Count>5__3; // 0x2C
	private float <current_Count>5__4; // 0x30
	private Vector3 <start_pos>5__5; // 0x34
	private Color32 <start_color>5__6; // 0x40
	private float <alpha>5__7; // 0x44
	private float <fadeDuration>5__8; // 0x48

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
		int iVar2;
		uint uVar3;
		TMPro_TextMeshPro_o *pTVar4;
		System_String_o *pSVar5;
		System_Collections_IEnumerator_o *routine;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		TMPro_Examples_TextMeshProFloatingText_o *__this_00;
		UnityEngine_WaitForSeconds_array *pUVar6;
		UnityEngine_Transform_o *pUVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o q2;
		UnityEngine_Quaternion_o UVar13;
		int iStack_44;

		iVar2 = this.__1__state;
		__this_00 = this.__4__this;
		if (iVar2 == 2) {
			this.__1__state = -1;
			if ((__this_00 != null) && (__this_00.m_floatingText_Transform != null)) {
				UnityEngine_Transform.set_position(__this_00.m_floatingText_Transform,this._start_pos_5__5);
				routine = TMPro_Examples_TextMeshProFloatingText.DisplayTextMeshProFloatingText(__this_00,method_00);
				UnityEngine_MonoBehaviour.StartCoroutine(__this_00,routine);
				return false;
			}
			goto LAB_026b96e4;
		}
		if (iVar2 == 1) {
			this.__1__state = -1;
		}
		else {
			if (iVar2 != 0) {
				return false;
			}
			this.__1__state = -1;
			this._CountDuration_5__2 = 2.0;
			fVar8 = UnityEngine_Random.Range(5.0,20.0);
			this._starting_Count_5__3 = fVar8;
			this._current_Count_5__4 = fVar8;
			if ((__this_00 == null) || (__this_00.m_floatingText_Transform == null)) goto LAB_026b96e4;
			UVar11 = UnityEngine_Transform.get_position(__this_00.m_floatingText_Transform);
			(this._start_pos_5__5).x = UVar11.x;
			(this._start_pos_5__5).y = UVar11.y;
			(this._start_pos_5__5).z = UVar11.z;
			pTVar4 = __this_00.m_textMeshPro;
			if (pTVar4 == null) goto LAB_026b96e4;
			(*(pTVar4.klass.vtable)._22_get_color.methodPtr) (pTVar4,(pTVar4.klass.vtable)._22_get_color.method);
			iVar2 = func_0x026bdcf4(0);
			fVar9 = this._CountDuration_5__2;
			fVar8 = this._starting_Count_5__3;
			(this._start_color_5__6).rgba = iVar2;
			(this._start_color_5__6).r = 0;
			(this._start_color_5__6).g = 0;
			(this._start_color_5__6).b = 0x7f;
			(this._start_color_5__6).a = 0x43;
			this._alpha_5__7 = (3.0 / fVar8) * fVar9;
			method = extraout_x1_00;
		}
		fVar8 = this._current_Count_5__4;
		if (fVar8 <= 0.0) {
			if ((TMPro_Examples_TextMeshProFloatingText_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(TMPro_Examples_TextMeshProFloatingText_TypeInfo,method);
			}
			pUVar6 = TMPro_Examples_TextMeshProFloatingText.k_WaitForSecondsRandom;
			uVar3 = UnityEngine_Random.Range(0,0x13);
			if (pUVar6 != null) {
				this.__2__current = pUVar6[(int)uVar3];
				func_0x026009b8(&this.__2__current);
				this.__1__state = 2;
				return true;
			}
		}
		else {
			fVar9 = UnityEngine_Time.get_deltaTime();
			fVar8 = fVar8 - (fVar9 / this._CountDuration_5__2) * this._starting_Count_5__3;
			this._current_Count_5__4 = fVar8;
			if (fVar8 <= 3.0) {
				fVar10 = *(float *)&(this._start_color_5__6).r;
				fVar9 = UnityEngine_Time.get_deltaTime();
				fVar8 = this._current_Count_5__4;
				fVar10 = fVar10 - (fVar9 / this._alpha_5__7) * 255.0;
				fVar9 = fVar10;
				if (255.0 < fVar10) {
					fVar9 = 255.0;
				}
				if (fVar10 < 0.0) {
					fVar9 = 0.0;
				}
				*(float *)&(this._start_color_5__6).r = fVar9;
			}
			iStack_44 = -0x80000000;
			if (fVar8 != INFINITY) {
				iStack_44 = (int)fVar8;
			}
			if (__this_00 == null) goto LAB_026b96e4;
			pTVar4 = __this_00.m_textMeshPro;
			pSVar5 = System_Int32.ToString((int)&iStack_44);
			if (pTVar4 == null) goto LAB_026b96e4;
			(*(pTVar4.klass.vtable)._66_set_text.methodPtr) (pTVar4,pSVar5,(pTVar4.klass.vtable)._66_set_text.method);
			pTVar4 = __this_00.m_textMeshPro;
			if (pTVar4 == null) goto LAB_026b96e4;
			fVar10 = (float)NEON_ucvtf((uint)(byte)(this._start_color_5__6).rgba);
			fVar8 = (float)NEON_ucvtf((uint)*(byte *)((long)&(this._start_color_5__6).rgba + 2));
			fVar9 = (float)NEON_ucvtf((uint)*(byte *)((long)&(this._start_color_5__6).rgba + 1));
			(*(pTVar4.klass.vtable)._23_set_color.methodPtr) (fVar10 / 255.0,fVar9 / 255.0,fVar8 / 255.0, (float)((int)*(float *)&(this._start_color_5__6).r & 0xff) / 255.0,pTVar4, (pTVar4.klass.vtable)._23_set_color.method);
			pUVar7 = __this_00.m_floatingText_Transform;
			if (pUVar7 == null) goto LAB_026b96e4;
			UVar11 = UnityEngine_Transform.get_position(pUVar7);
			fVar9 = this._starting_Count_5__3;
			fVar8 = UnityEngine_Time.get_deltaTime();
			UVar12.x = UVar11.x + 0.0;
			UVar12.y = UVar11.y + fVar9 * fVar8;
			UVar12.z = UVar11.z + 0.0;
			UnityEngine_Transform.set_position(pUVar7,UVar12);
			if (__this_00.m_cameraTransform == null) goto LAB_026b96e4;
			UVar11 = __this_00.lastPOS;
			UVar12 = UnityEngine_Transform.get_position(__this_00.m_cameraTransform);
			bVar1 = TMPro_TMPro_ExtensionMethods.Compare(UVar11,UVar12,1000);
			if (bVar1) {
				if (__this_00.m_cameraTransform == null) goto LAB_026b96e4;
				UVar13 = __this_00.lastRotation;
				q2 = UnityEngine_Transform.get_rotation(__this_00.m_cameraTransform);
				bVar1 = TMPro_TMPro_ExtensionMethods.Compare(UVar13,q2,1000);
				if (bVar1) goto LAB_026b95e8;
			}
			if (__this_00.m_cameraTransform != null) {
				UVar11 = UnityEngine_Transform.get_position(__this_00.m_cameraTransform);
				pUVar7 = __this_00.m_cameraTransform;
				(__this_00.lastPOS).x = UVar11.x;
				(__this_00.lastPOS).y = UVar11.y;
				(__this_00.lastPOS).z = UVar11.z;
				if (pUVar7 != null) {
					UVar13 = UnityEngine_Transform.get_rotation(pUVar7);
					pUVar7 = __this_00.m_floatingText_Transform;
					(__this_00.lastRotation).x = UVar13.x;
					(__this_00.lastRotation).y = UVar13.y;
					(__this_00.lastRotation).z = UVar13.z;
					(__this_00.lastRotation).w = UVar13.w;
					if (pUVar7 != null) {
						UnityEngine_Transform.set_rotation(pUVar7,UVar13);
						if (__this_00.m_transform != null) {
							UVar11 = UnityEngine_Transform.get_position(__this_00.m_transform);
							if (__this_00.m_transform != null) {
								value.z = UVar11.z - (__this_00.lastPOS).z;
								value.x = UVar11.x - (__this_00.lastPOS).x;
								value.y = 0.0;
								UnityEngine_Transform.set_forward(__this_00.m_transform,value);
		LAB_026b95e8:
								if ((TMPro_Examples_TextMeshProFloatingText_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								this.__2__current =  TMPro_Examples_TextMeshProFloatingText. k_WaitForEndOfFrame;
								func_0x026009b8(&this.__2__current);
								this.__1__state = 1;
								return true;
							}
						}
					}
				}
			}
		}
		LAB_026b96e4:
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
		uVar1 = func_0x02600a20(& Method_TMPro_Examples_TextMeshProFloatingText_<DisplayTextMeshProFloatingText>d__15_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: TMPro.Examples
public class TextMeshProFloatingText : MonoBehaviour // TypeDefIndex: 57
{
	// Fields
	public Font TheFont; // 0x20
	private GameObject m_floatingText; // 0x28
	private TextMeshPro m_textMeshPro; // 0x30
	private TextMesh m_textMesh; // 0x38
	private Transform m_transform; // 0x40
	private Transform m_floatingText_Transform; // 0x48
	private Transform m_cameraTransform; // 0x50
	private Vector3 lastPOS; // 0x58
	private Quaternion lastRotation; // 0x64
	public int SpawnType; // 0x74
	public bool IsTextObjectScaleStatic; // 0x78
	private static WaitForEndOfFrame k_WaitForEndOfFrame; // 0x0
	private static WaitForSeconds[] k_WaitForSecondsRandom; // 0x8

	// Methods

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Transform_o **ppUVar5;

		pUVar4 = UnityEngine_Component.get_transform(this);
		ppUVar5 = &this.m_transform;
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
		uint uVar1;
		uint uVar2;
		uint uVar3;
		TMPro_TextMeshPro_o *pTVar4;
		UnityEngine_RectTransform_o *__this_00;
		UnityEngine_Transform_o *pUVar5;
		System_Collections_IEnumerator_o *pSVar6;
		UnityEngine_TextMesh_o *pUVar7;
		UnityEngine_Font_o *pUVar8;
		UnityEngine_Renderer_o *__this_01;
		UnityEngine_Material_o *value;
		ulong uVar9;
		undefined8 uVar10;
		undefined8 uVar11;
		MethodInfo *method_00;
		MethodInfo *method_01;
		TMPro_TextMeshPro_o **ppTVar12;
		UnityEngine_TextMesh_o **ppUVar13;
		UnityEngine_Transform_o **ppUVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Color_o value_02;

		if (this.SpawnType == 1) {
			if (this.m_floatingText != null) {
				pUVar5 = UnityEngine_GameObject.get_transform(this.m_floatingText);
				ppUVar14 = &this.m_floatingText_Transform;
				*ppUVar14 = pUVar5;
				func_0x026009b8(ppUVar14,pUVar5);
				if (this.m_transform != null) {
					pUVar5 = *ppUVar14;
					UVar15 = UnityEngine_Transform.get_position(this.m_transform);
					if (pUVar5 != null) {
						value_01.z = UVar15.z + 0.0;
						value_01.y = UVar15.y + 15.0;
						value_01.x = UVar15.x + 0.0;
						UnityEngine_Transform.set_position(pUVar5,value_01);
						if (this.m_floatingText != null) {
							pUVar7 =  UnityEngine_GameObject.AddComponent<object>(this.m_floatingText,  Method_UnityEngine_GameObject_AddComponent<TextMesh>__);
							ppUVar13 = &this.m_textMesh;
							*ppUVar13 = pUVar7;
							func_0x026009b8(ppUVar13,pUVar7);
							pUVar7 = *ppUVar13;
							pUVar8 =  UnityEngine_Resources.Load<object>("Fonts/ARIAL", Method_UnityEngine_Resources_Load<Font>__);
							if (pUVar7 != null) {
								UnityEngine_TextMesh.set_font(pUVar7,pUVar8);
								if (*ppUVar13 != null) {
									__this_01 =  UnityEngine_Component.GetComponent<object>(*ppUVar13,  Method_UnityEngine_Component_GetComponent<Renderer>__);
									if (((*ppUVar13 != null) && (pUVar8 = UnityEngine_TextMesh.get_font(*ppUVar13), pUVar8 != null)) && (value = UnityEngine_Font.get_material(pUVar8), __this_01 != null)) {
										UnityEngine_Renderer.set_sharedMaterial(__this_01,value);
										pUVar7 = *ppUVar13;
										uVar1 = UnityEngine_Random.Range(0,0xff);
										uVar2 = UnityEngine_Random.Range(0,0xff);
										uVar3 = UnityEngine_Random.Range(0,0xff);
										if (pUVar7 != null) {
											value_02.b = (float)(uVar3 & 0xff) / 255.0;
											value_02.g = (float)(uVar2 & 0xff) / 255.0;
											value_02.r = (float)(uVar1 & 0xff) / 255.0;
											value_02.a = 1.0;
											UnityEngine_TextMesh.set_color(pUVar7,value_02);
											if (*ppUVar13 != null) {
												UnityEngine_TextMesh.set_anchor(*ppUVar13,7);
												if (*ppUVar13 != null) {
													UnityEngine_TextMesh.set_fontSize(*ppUVar13,0x18);
													pSVar6 = TMPro_Examples_TextMeshProFloatingText.DisplayTextMeshFloatingText(this,method_01);
		LAB_026b86c4:
													if (pSVar6 == null) {
														func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
														uVar10 = func_0x02600c80();
														uVar11 = func_0x02600a20(&"routine is null");
														FUN_04b526d4(uVar10,uVar11,0);
													}
													else {
														if (pcRam0000000005e1aed0 == (code *)0x0) {
															pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
														}
														uVar9 = (*pcRam0000000005e1aed0)(this);
														if ((uVar9 & 1) != 0) {
															if (pcRam0000000005e1aee0 == (code *)0x0) {
																pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
															}
															(*pcRam0000000005e1aee0)(this,pSVar6);
															return;
														}
														func_0x02600a20(&System_ArgumentException_TypeInfo);
														uVar10 = func_0x02600c80();
														uVar11 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
														FUN_04aa56bc(uVar10,uVar11,0);
													}
													uVar11 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
													FUN_02600b5c(uVar10,uVar11);
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		else {
			if (this.SpawnType != 0) {
				return;
			}
			if (this.m_floatingText != null) {
				pTVar4 =  UnityEngine_GameObject.AddComponent<object>(this.m_floatingText,  Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
				ppTVar12 = &this.m_textMeshPro;
				*ppTVar12 = pTVar4;
				func_0x026009b8(ppTVar12,pTVar4);
				if ((*ppTVar12 != null) && (__this_00 = TMPro_TMP_Text.get_rectTransform(*ppTVar12), __this_00 != null)) {
					UnityEngine_RectTransform.set_sizeDelta(__this_00,(UnityEngine_Vector2_o)0x4040000040400000);
					if (this.m_floatingText != null) {
						pUVar5 = UnityEngine_GameObject.get_transform(this.m_floatingText);
						ppUVar14 = &this.m_floatingText_Transform;
						*ppUVar14 = pUVar5;
						func_0x026009b8(ppUVar14,pUVar5);
						if (this.m_transform != null) {
							pUVar5 = *ppUVar14;
							UVar15 = UnityEngine_Transform.get_position(this.m_transform);
							if (pUVar5 != null) {
								value_00.z = UVar15.z + 0.0;
								value_00.y = UVar15.y + 15.0;
								value_00.x = UVar15.x + 0.0;
								UnityEngine_Transform.set_position(pUVar5,value_00);
								if (*ppTVar12 != null) {
									TMPro_TMP_Text.set_alignment(*ppTVar12,0x202);
									pTVar4 = *ppTVar12;
									uVar1 = UnityEngine_Random.Range(0,0xff);
									uVar2 = UnityEngine_Random.Range(0,0xff);
									uVar3 = UnityEngine_Random.Range(0,0xff);
									if (pTVar4 != null) {
										(*(pTVar4.klass.vtable)._23_set_color.methodPtr) ((float)(uVar1 & 0xff) / 255.0,(float)(uVar2 & 0xff) / 255.0, (float)(uVar3 & 0xff) / 255.0,0x3f800000,pTVar4, (pTVar4.klass.vtable)._23_set_color.method);
										if (*ppTVar12 != null) {
											TMPro_TMP_Text.set_fontSize(*ppTVar12,24.0);
											if (*ppTVar12 != null) {
												TMPro_TMP_Text.set_enableKerning(*ppTVar12,false);
												pTVar4 = *ppTVar12;
												if (pTVar4 != null) {
													(*(pTVar4.klass.vtable)._66_set_text.methodPtr) (pTVar4,string.Empty, (pTVar4.klass.vtable)._66_set_text.method);
													if (*ppTVar12 != null) {
														TMPro_TMP_Text.set_isTextObjectScaleStatic(*ppTVar12,this.IsTextObjectScaleStatic);
														pSVar6 = TMPro_Examples_TextMeshProFloatingText.DisplayTextMeshProFloatingText(this,method_00);
														goto LAB_026b86c4;
													}
												}
											}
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

	[IteratorStateMachine(typeof(TextMeshProFloatingText.<DisplayTextMeshProFloatingText>d__15))]
	public IEnumerator DisplayTextMeshProFloatingText()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(TMPro_Examples_TextMeshProFloatingText_<DisplayTextMeshProFloatingText>d__15_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(TextMeshProFloatingText.<DisplayTextMeshFloatingText>d__16))]
	public IEnumerator DisplayTextMeshFloatingText()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(TMPro_Examples_TextMeshProFloatingText_<DisplayTextMeshFloatingText>d__16_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
		float fVar1;
		float fVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar3;
		UnityEngine_Quaternion_StaticFields *pUVar4;
		float fVar5;

		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar1 = (pUVar3.zeroVector).y;
		fVar5 = (pUVar3.zeroVector).z;
		(this.lastPOS).x = (pUVar3.zeroVector).x;
		(this.lastPOS).y = fVar1;
		(this.lastPOS).z = fVar5;
		pUVar4 = UnityEngine_Quaternion_TypeInfo.static_fields;
		fVar1 = (pUVar4.identityQuaternion).w;
		fVar5 = (pUVar4.identityQuaternion).x;
		fVar2 = (pUVar4.identityQuaternion).y;
		(this.lastRotation).z = (pUVar4.identityQuaternion).z;
		(this.lastRotation).w = fVar1;
		(this.lastRotation).x = fVar5;
		(this.lastRotation).y = fVar2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_WaitForEndOfFrame_o *this;
		TMPro_Examples_TextMeshProFloatingText_StaticFields *pTVar4;

		this =  func_0x02600c80(UnityEngine_WaitForEndOfFrame_TypeInfo);
		UnityEngine_WaitForEndOfFrame.ctor(this);
		TMPro_Examples_TextMeshProFloatingText.k_WaitForEndOfFrame = this;
		pTVar4 = TMPro_Examples_TextMeshProFloatingText_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pTVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pTVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

