// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public sealed class HitSoundProbe.Tick // TypeDefIndex: 1092
{
	// Fields
	public int frame; // 0x10
	public int landedFrame; // 0x14
	public float time; // 0x18
	public AudioSource src; // 0x20
	public string set; // 0x28
	public bool sampled1; // 0x30
	public bool playing1; // 0x31
	public bool virtual1; // 0x32
	public bool sampled50; // 0x33
	public bool playing50; // 0x34
	public bool virtual50; // 0x35
	public bool done; // 0x36
	public string group; // 0x38
	public int priority; // 0x40
	public float volume; // 0x44
	public float peak; // 0x48

	// Methods

	public string Line()
	{
		System_Object_array *pSVar1;
		long lVar2;
		Il2CppObject *pIVar3;
		System_String_o *str1;
		undefined8 uVar4;
		System_String_o *pSVar5;
		int iStack_70;
		int iStack_6c;
		undefined1 auStack_68 [4];
		float fStack_64;
		float fStack_60;
		int iStack_5c;
		undefined1 auStack_58 [4];
		undefined1 auStack_54 [4];
		undefined1 auStack_48 [4];
		undefined1 auStack_44 [4];

		pSVar1 = func_0x02600adc(object___TypeInfo,8);
		if (pSVar1 == null) {
		LAB_029d4d08:
			ThrowNullReferenceException();
		}
		pSVar5 = this.set;
		if ((pSVar5 != null) && (lVar2 = func_0x02600b70(pSVar5,(((pSVar1.obj).klass)._1).element_class), lVar2 == 0)) {
		LAB_029d4cfc:
			uVar4 = func_0x02600cac();
			FUN_02600b5c(uVar4,0);
		}
		if ((int)pSVar1.Length != 0) {
			pSVar1[0] = pSVar5;
			func_0x026009b8(pSVar1.m_Items,pSVar5);
			auStack_44[0] = this.playing1;
			pIVar3 = func_0x02600b74(bool_TypeInfo,auStack_44);
			if ((pIVar3 != null) && (lVar2 = func_0x02600b70(pIVar3,(((pSVar1.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d4cfc;
			if (1 < (uint)pSVar1.Length) {
				pSVar1[1] = pIVar3;
				func_0x026009b8(pSVar1.m_Items + 1,pIVar3);
				auStack_48[0] = this.virtual1;
				pIVar3 = func_0x02600b74(bool_TypeInfo,auStack_48);
				if ((pIVar3 != null) && (lVar2 = func_0x02600b70(pIVar3,(((pSVar1.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d4cfc;
				if (2 < (uint)pSVar1.Length) {
					pSVar1[2] = pIVar3;
					func_0x026009b8(pSVar1.m_Items + 2,pIVar3);
					auStack_54[0] = this.playing50;
					pIVar3 = func_0x02600b74(bool_TypeInfo,auStack_54);
					if ((pIVar3 != null) && (lVar2 = func_0x02600b70(pIVar3,(((pSVar1.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d4cfc;
					if (3 < (uint)pSVar1.Length) {
						pSVar1[3] = pIVar3;
						func_0x026009b8(pSVar1.m_Items + 3,pIVar3);
						auStack_58[0] = this.virtual50;
						pIVar3 = func_0x02600b74(bool_TypeInfo,auStack_58);
						if ((pIVar3 != null) && (lVar2 = func_0x02600b70(pIVar3,(((pSVar1.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d4cfc;
						if (4 < (uint)pSVar1.Length) {
							pSVar1[4] = pIVar3;
							func_0x026009b8(pSVar1.m_Items + 4,pIVar3);
							pSVar5 = this.group;
							if ((pSVar5 != null) && (lVar2 = func_0x02600b70(pSVar5,(((pSVar1.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d4cfc;
							if (5 < (uint)pSVar1.Length) {
								pSVar1[5] = pSVar5;
								func_0x026009b8(pSVar1.m_Items + 5,pSVar5);
								iStack_5c = this.priority;
								pIVar3 = func_0x02600b74(int_TypeInfo,&iStack_5c);
								if ((pIVar3 != null) && (lVar2 = func_0x02600b70(pIVar3,(((pSVar1.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d4cfc;
								if (6 < (uint)pSVar1.Length) {
									pSVar1[6] = pIVar3;
									func_0x026009b8(pSVar1.m_Items + 6,pIVar3);
									fStack_60 = this.volume;
									pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_60);
									if ((pIVar3 != null) && (lVar2 = func_0x02600b70(pIVar3,(((pSVar1.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d4cfc;
									if (7 < (uint)pSVar1.Length) {
										pSVar1[7] = pIVar3;
										func_0x026009b8(pSVar1.m_Items + 7,pIVar3);
										pSVar5 = System_String.Format("set={0} playing1={1} virtual1={2} playing50={3} virtual50={4} group={5} prio={6} vol={7:F2} ",pSVar1);
										pSVar1 = func_0x02600adc(object___TypeInfo,4);
										fStack_64 = this.peak;
										pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_64);
										if (pSVar1 == null) goto LAB_029d4d08;
										if ((pIVar3 != null) && (lVar2 = func_0x02600b70(pIVar3,(((pSVar1.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d4cfc;
										if ((int)pSVar1.Length != 0) {
											pSVar1[0] = pIVar3;
											func_0x026009b8(pSVar1.m_Items,pIVar3);
											auStack_68[0] = 0.02 <= this.peak;
											pIVar3 = func_0x02600b74(bool_TypeInfo,auStack_68);
											if ((pIVar3 != null) && (lVar2 = func_0x02600b70(pIVar3,(((pSVar1.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d4cfc;
											if (1 < (uint)pSVar1.Length) {
												pSVar1[1] = pIVar3;
												func_0x026009b8(pSVar1.m_Items + 1,pIVar3);
												iStack_6c = this.landedFrame;
												pIVar3 = func_0x02600b74(int_TypeInfo,&iStack_6c);
												if ((pIVar3 != null) && (lVar2 = func_0x02600b70(pIVar3,(((pSVar1.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d4cfc;
												if (2 < (uint)pSVar1.Length) {
													pSVar1[2] = pIVar3;
													func_0x026009b8(pSVar1.m_Items + 2,pIVar3);
													iStack_70 = this.frame;
													pIVar3 = func_0x02600b74(int_TypeInfo,&iStack_70);
													if ((pIVar3 != null) && (lVar2 = func_0x02600b70(pIVar3,(((pSVar1.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d4cfc;
													if (3 < (uint)pSVar1.Length) {
														pSVar1[3] = pIVar3;
														func_0x026009b8(pSVar1.m_Items + 3,pIVar3);
														str1 = System_String.Format("peak={0:F3} peakOk={1} landedFrame={2} frame={3}",pSVar1);
														pSVar5 = System_String.Concat(pSVar5,str1);
														return pSVar5;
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
		ThrowIndexOutOfRangeException();
	}

	public void .ctor()
	{
		this.set = "";
		func_0x026009b8();
		this.group = "-";
		func_0x026009b8();
		return;
	}
}

// Namespace: 
private sealed class HitSoundProbe.Runner : MonoBehaviour // TypeDefIndex: 1093
{
	// Fields
	private static HitSoundProbe.Runner inst; // 0x0
	private readonly float[] buf; // 0x20

	// Methods

	public static void Ensure()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Dev_HitSoundProbe_Runner_StaticFields *pWVar4;
		Wardraft_Dev_HitSoundProbe_Runner_o *pWVar5;

		pWVar5 = Wardraft_Dev_HitSoundProbe_Runner.inst;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pWVar5,null);
		if (bVar3) {
			target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"[HitSoundProbe]");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DontDestroyOnLoad(target);
			if (target != null) {
				pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<HitSoundProbe_Runner>__);
				Wardraft_Dev_HitSoundProbe_Runner.inst = pWVar5;
				pWVar4 = Wardraft_Dev_HitSoundProbe_Runner_TypeInfo.static_fields;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)pWVar4 >> 0xc & 0x3f);
							cVar2 = ExclusiveMonitorsStatus();
						}
					} while (cVar2 != '\0');
				}
				return;
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private void LateUpdate()
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		int iVar3;
		System_Collections_Generic_List_object__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_00;
		Il2CppClass *pIVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		fVar5 = UnityEngine_Time.get_realtimeSinceStartup();
		if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 =  Wardraft_Dev_HitSoundProbe.ticks;
		if (__this_00 != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_00,  Method_System_Collections_Generic_List<HitSoundProbe_Tick>_GetEnumerator__);
			fVar6 = -1.0;
			SStack_80._index = SStack_98._index;
			SStack_80._version = SStack_98._version;
			SStack_80._list = SStack_98._list;
			SStack_80._current = SStack_98._current;
			while( true ) {
				bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HitSoundProbe_Tick>_MoveNext__);
				pIVar1 = SStack_80._current;
				if (!bVar2) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HitSoundProbe_Tick>_Dispose__);
					return;
				}
				if (SStack_80._current == null) break;
				if (*(char *)((long)&SStack_80._current[3].klass + 6) == '\0') {
					method_00 = extraout_x1;
					if ((*(char *)&SStack_80._current[3].klass == '\0') && (iVar3 = UnityEngine_Time.get_frameCount(), method_00 = extraout_x1_00, *(int *)&pIVar1[1].klass < iVar3)) {
						*(undefined1 *)&pIVar1[3].klass = 1;
						pIVar4 = pIVar1[2].klass;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pIVar4,null);
						if (bVar2) {
							bVar2 = UnityEngine_AudioSource.get_isPlaying(pIVar1[2].klass);
						}
						else {
							bVar2 = false;
						}
						*(bool *)((long)&pIVar1[3].klass + 1) = bVar2;
						pIVar4 = pIVar1[2].klass;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pIVar4,null);
						if (bVar2) {
							bVar2 = UnityEngine_AudioSource.get_isVirtual(pIVar1[2].klass);
							method_00 = extraout_x1_02;
						}
						else {
							bVar2 = false;
							method_00 = extraout_x1_01;
						}
						*(bool *)((long)&pIVar1[3].klass + 2) = bVar2;
					}
					if ((*(char *)((long)&pIVar1[3].klass + 3) == '\0') && (0.05 <= fVar5 - *(float *)&pIVar1[1].monitor)) {
						*(undefined1 *)((long)&pIVar1[3].klass + 3) = 1;
						pIVar4 = pIVar1[2].klass;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pIVar4,null);
						if (bVar2) {
							bVar2 = UnityEngine_AudioSource.get_isPlaying(pIVar1[2].klass);
						}
						else {
							bVar2 = false;
						}
						*(bool *)((long)&pIVar1[3].klass + 4) = bVar2;
						pIVar4 = pIVar1[2].klass;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pIVar4,null);
						if (bVar2) {
							bVar2 = UnityEngine_AudioSource.get_isVirtual(pIVar1[2].klass);
							method_00 = extraout_x1_04;
						}
						else {
							bVar2 = false;
							method_00 = extraout_x1_03;
						}
						*(bool *)((long)&pIVar1[3].klass + 5) = bVar2;
					}
					if (fVar5 - *(float *)&pIVar1[1].monitor <= 0.12) {
						if (fVar6 < 0.0) {
							fVar6 = Wardraft_Dev_HitSoundProbe_Runner.OutputPeak(this,method_00);
						}
						fVar7 = *(float *)&pIVar1[4].monitor;
						if (*(float *)&pIVar1[4].monitor <= fVar6) {
							fVar7 = fVar6;
						}
						*(float *)&pIVar1[4].monitor = fVar7;
					}
					else if ((*(char *)&pIVar1[3].klass != '\0') && (*(char *)((long)&pIVar1[3].klass + 3) != '\0')) {
						*(undefined1 *)((long)&pIVar1[3].klass + 6) = 1;
					}
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private float OutputPeak()
	{
		uint uVar1;
		float *pfVar2;
		System_Single_array *samples;
		ulong uVar3;
		int channel;
		float fVar4;

		samples = this.buf;
		channel = 0;
		fVar4 = 0.0;
		do {
			UnityEngine_AudioListener.GetOutputData(samples,channel);
			samples = this.buf;
			uVar1 = (uint)samples.Length;
			if (0 < (long)((ulong)uVar1 << 0x20)) {
				uVar3 = 0;
				do {
					pfVar2 = samples.m_Items + uVar3;
					uVar3 = uVar3 + 1;
					if (fVar4 <= ABS(*pfVar2)) {
						fVar4 = ABS(*pfVar2);
					}
				} while ((long)uVar3 < (long)(int)uVar1);
			}
			channel = channel + 1;
		} while (channel != 2);
		return fVar4;
	}

	public void .ctor()
	{
		System_Single_array *pSVar1;

		pSVar1 = func_0x02600adc(float___TypeInfo,0x100);
		this.buf = pSVar1;
		func_0x026009b8();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

// Namespace: 
public struct HitSoundProbe.TapState // TypeDefIndex: 1094
{
	// Fields
	public bool found; // 0x0
	public bool muted; // 0x1
	public bool spectator; // 0x2
	public bool shown; // 0x3
	public bool dead; // 0x4
	public string line; // 0x8
}

// Namespace: 
[CompilerGenerated]
private sealed class HitSoundProbe.<>c__DisplayClass23_0 // TypeDefIndex: 1095
{
	// Fields
	public bool left; // 0x10
	public int decisions; // 0x14
	public bool known; // 0x18
	public SurfaceType surface; // 0x1C

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Slap>b__0(bool isLeft, bool k, SurfaceType sf, Collider c)
	{
		if (this.left == isLeft) {
			this.known = k;
			this.surface = sf;
			this.decisions = this.decisions + 1;
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class HitSoundProbe.<Slap>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1096
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public bool left; // 0x20
	public StringBuilder into; // 0x28
	private HitSoundProbe.<>c__DisplayClass23_0 <>8__1; // 0x30
	private Player <loco>5__2; // 0x38
	private Transform <t>5__3; // 0x40
	private Behaviour[] <tracking>5__4; // 0x48
	private bool[] <was>5__5; // 0x50
	private Vector3 <oldPos>5__6; // 0x58
	private Quaternion <oldRot>5__7; // 0x64
	private Action<bool, bool, SurfaceType, Collider> <onTap>5__8; // 0x78
	private int <taps0>5__9; // 0x80
	private bool <muted>5__10; // 0x84
	private bool <contact>5__11; // 0x85
	private int <played>5__12; // 0x88
	private int <i>5__13; // 0x8C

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
		System_String_o **ppSVar1;
		uint uVar2;
		undefined1 auVar3 [12];
		Wardraft_Player_HandTapSounds_c *pWVar4;
		bool bVar5;
		Wardraft_Dev_HitSoundProbe___c__DisplayClass23_0_o *pWVar6;
		System_Object_array *args;
		long lVar7;
		Il2CppObject *pIVar8;
		System_String_o *pSVar9;
		UnityEngine_Behaviour_o *pUVar10;
		Wardraft_Dev_HitSoundProbe_c *method_00;
		undefined8 uVar11;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		int iVar12;
		UnityEngine_Vector3_StaticFields *pUVar13;
		UnityEngine_Behaviour_array *pUVar14;
		System_Boolean_array *pSVar15;
		Wardraft_Dev_HitSoundProbe___c__DisplayClass23_0_o **ppWVar16;
		UnityEngine_Transform_o *pUVar17;
		System_Action_bool__bool__SurfaceType__Collider__o *pSVar18;
		UnityEngine_Object_o *pUVar19;
		System_Text_StringBuilder_o *__this_00;
		GorillaLocomotion_Player_o **ppGVar20;
		ulong uVar21;
		UnityEngine_Transform_o **ppUVar22;
		GorillaLocomotion_Player_o *x;
		System_Boolean_array **ppSVar23;
		System_Action_bool__bool__SurfaceType__Collider__o **ppSVar24;
		System_String_o *pSVar25;
		UnityEngine_Behaviour_array **ppUVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar32;
		Wardraft_Dev_HitSoundProbe_TapState_o WVar33;
		undefined1 auStack_90 [4];
		int iStack_8c;
		undefined1 auStack_88 [4];
		int iStack_84;
		int iStack_48;
		undefined1 auStack_44 [4];

		switch(this.__1__state) {
		case 0:
			break;
		case 1:
			this._contact_5__11 = false;
			this.__1__state = -1;
			this._i_5__13 = 0;
		code_r0x029da2dc:
			pUVar17 = this._t_5__3;
			if (pUVar17 != null) {
				UVar31 = UnityEngine_Transform.get_localPosition(pUVar17);
				pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar28 = (pUVar13.downVector).x;
				fVar29 = (pUVar13.downVector).y;
				fVar30 = (pUVar13.downVector).z;
				fVar27 = UnityEngine_Time.get_deltaTime();
				fVar27 = fVar27 * 1.6;
				value.x = UVar31.x + fVar28 * fVar27;
				value.y = UVar31.y + fVar29 * fVar27;
				value.z = UVar31.z + fVar30 * fVar27;
				UnityEngine_Transform.set_localPosition(pUVar17,value);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar12 = 2;
				goto code_r0x029da8fc;
			}
			goto code_r0x029dabc4;
		case 2:
			this.__1__state = -1;
			if ((this.__8__1 == null) || (this._loco_5__2 == null)) goto code_r0x029dabc4;
			lVar7 = 0xf8;
			if (this.__8__1.left == false) {
				lVar7 = 0xf9;
			}
			if (*(char *)((long)&this._loco_5__2.klass + lVar7) == '\0') {
				iVar12 = this._i_5__13 + 1;
				this._i_5__13 = iVar12;
				if (iVar12 < 300) goto code_r0x029da2dc;
			}
			else {
				this._contact_5__11 = true;
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 3;
		code_r0x029da8fc:
			this.__1__state = iVar12;
			return true;
		case 3:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 4;
			goto code_r0x029da8fc;
		case 4:
			this.__1__state = -1;
			if (this.__8__1 != null) {
				bVar5 = this.__8__1.left;
				if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Player_HandTapSounds_TypeInfo,method);
					method = extraout_x1_00;
				}
				pWVar4 = Wardraft_Player_HandTapSounds_TypeInfo;
				lVar7 = 0x74;
				if (bVar5 != false) {
					lVar7 = 0x70;
				}
				pSVar18 = this._onTap_5__8;
				this._played_5__12 = *(int *)((long)&Wardraft_Player_HandTapSounds.overlap + lVar7) - this._taps0_5__9;
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c(pWVar4,method);
				}
				Wardraft_Player_HandTapSounds.remove_LocalTap(pSVar18);
				if (this._t_5__3 != null) {
					UnityEngine_Transform.set_localPosition(this._t_5__3,this._oldPos_5__6);
					if (this._t_5__3 != null) {
						UnityEngine_Transform.set_localRotation(this._t_5__3,this._oldRot_5__7);
						pUVar14 = this._tracking_5__4;
						if (pUVar14 != null) {
							uVar21 = 0;
							do {
								uVar2 = (uint)pUVar14.Length;
								if ((long)(int)uVar2 <= (long)uVar21) {
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar12 = 5;
									goto code_r0x029da8fc;
								}
								if (uVar2 <= uVar21) goto code_r0x029dad98;
								pUVar19 = pUVar14[uVar21];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar5 = UnityEngine_Object.op_Inequality(pUVar19,null);
								if (bVar5) {
									pUVar14 = this._tracking_5__4;
									if (pUVar14 == null) break;
									if ((uint)pUVar14.Length <= uVar21) goto code_r0x029dad98;
									pSVar15 = this._was_5__5;
									if (pSVar15 == null) break;
									if ((uint)pSVar15.Length <= uVar21) goto code_r0x029dad98;
									if (pUVar14[uVar21] == null) break;
									UnityEngine_Behaviour.set_enabled(pUVar14[uVar21],pSVar15[uVar21]);
								}
								pUVar14 = this._tracking_5__4;
								uVar21 = uVar21 + 1;
							} while (pUVar14 != null);
						}
					}
				}
			}
			goto code_r0x029dabc4;
		case 5:
			this.__1__state = -1;
			__this_00 = this.into;
			args = func_0x02600adc(object___TypeInfo,7);
			pSVar9 = "slap {0}: contact={1} decision={2} played={3} known={4} surface={5} mutedBefore={6}";
			if (this.__8__1 == null) goto code_r0x029dabc4;
			ppSVar1 = &"R";
			if (this.__8__1.left != false) {
				ppSVar1 = &"L";
			}
			if (args == null) goto code_r0x029dabc4;
			pSVar25 = *ppSVar1;
			if ((pSVar25 != null) && (lVar7 = func_0x02600b70(pSVar25,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x029dad9c;
			if ((int)args.Length == 0) goto code_r0x029dad98;
			args[0] = pSVar25;
			func_0x026009b8(args.m_Items,pSVar25);
			auStack_44[0] = this._contact_5__11;
			pIVar8 = func_0x02600b74(bool_TypeInfo,auStack_44);
			if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x029dad9c;
			if ((uint)args.Length < 2) goto code_r0x029dad98;
			args[1] = pIVar8;
			func_0x026009b8(args.m_Items + 1,pIVar8);
			if (this.__8__1 == null) goto code_r0x029dabc4;
			iStack_48 = this.__8__1.decisions;
			pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_48);
			if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x029dad9c;
			if ((uint)args.Length < 3) goto code_r0x029dad98;
			args[2] = pIVar8;
			func_0x026009b8(args.m_Items + 2,pIVar8);
			iStack_84 = this._played_5__12;
			pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_84);
			if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x029dad9c;
			if ((uint)args.Length < 4) goto code_r0x029dad98;
			args[3] = pIVar8;
			func_0x026009b8(args.m_Items + 3,pIVar8);
			if (this.__8__1 == null) goto code_r0x029dabc4;
			auStack_88[0] = this.__8__1.known;
			pIVar8 = func_0x02600b74(bool_TypeInfo,auStack_88);
			if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x029dad9c;
			if ((uint)args.Length < 5) goto code_r0x029dad98;
			args[4] = pIVar8;
			func_0x026009b8(args.m_Items + 4,pIVar8);
			if (this.__8__1 == null) goto code_r0x029dabc4;
			iStack_8c = this.__8__1.surface;
			pIVar8 = func_0x02600b74(Wardraft_Effects_SurfaceType_TypeInfo,&iStack_8c);
			if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x029dad9c;
			if ((uint)args.Length < 6) goto code_r0x029dad98;
			args[5] = pIVar8;
			func_0x026009b8(args.m_Items + 5,pIVar8);
			auStack_90[0] = this._muted_5__10;
			pIVar8 = func_0x02600b74(bool_TypeInfo,auStack_90);
			if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x029dad9c;
			if ((uint)args.Length < 7) goto code_r0x029dad98;
			args[6] = pIVar8;
			func_0x026009b8(args.m_Items + 6,pIVar8);
			pSVar9 = System_String.Format(pSVar9,args);
		joined_r0x029da7bc:
			if (__this_00 != null) {
				System_Text_StringBuilder.Append(__this_00,pSVar9);
		LAB_029da7d0:
				return false;
			}
			goto code_r0x029dabc4;
		default:
			goto LAB_029da7d0;
		}
		this.__1__state = -1;
		pWVar6 =  func_0x02600c80(Wardraft_Dev_HitSoundProbe_<>c__DisplayClass23_0_TypeInfo);
		System_Object.ctor(pWVar6);
		ppWVar16 = &this.__8__1;
		*ppWVar16 = pWVar6;
		func_0x026009b8(ppWVar16,pWVar6);
		if (*ppWVar16 == null) goto code_r0x029dabc4;
		(*ppWVar16).left = this.left;
		ppGVar20 = &this._loco_5__2;
		*ppGVar20 = GorillaLocomotion_Player._instance;
		func_0x026009b8(ppGVar20);
		x = *ppGVar20;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(x,null);
		if (bVar5) {
			__this_00 = this.into;
			pSVar9 = "slap: no rig";
			goto joined_r0x029da7bc;
		}
		if ((*ppWVar16 == null) || (*ppGVar20 == null)) goto code_r0x029dabc4;
		lVar7 = 0x40;
		if ((*ppWVar16).left != false) {
			lVar7 = 0x48;
		}
		ppUVar22 = &this._t_5__3;
		*ppUVar22 = *(UnityEngine_Transform_o **)((long)&(*ppGVar20).klass + lVar7);
		func_0x026009b8(ppUVar22);
		pUVar14 = func_0x02600adc(UnityEngine_Behaviour___TypeInfo,3);
		if ((*ppUVar22 == null) || (pUVar10 = FUN_05461088(*ppUVar22,"XRController",0), pUVar14 == null)) goto code_r0x029dabc4;
		if (pUVar10 == null) {
		code_r0x029da8cc:
			pUVar10 = 0x0;
		}
		else {
			if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar10.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar10.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar7 = func_0x02600b70(pUVar10,(((pUVar14.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x029dad9c;
			if ((byte)pUVar10.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x029da8cc;
			if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar10.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
				pUVar10 = 0x0;
			}
		}
		if ((int)pUVar14.Length == 0) goto code_r0x029dad98;
		pUVar14[0] = pUVar10;
		func_0x026009b8();
		if (*ppUVar22 == null) goto code_r0x029dabc4;
		pUVar10 = FUN_05461088(*ppUVar22,"ActionBasedController",0);
		if (pUVar10 == null) {
		code_r0x029da9d0:
			pUVar10 = 0x0;
		}
		else {
			if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar10.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar10.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar7 = func_0x02600b70(pUVar10,(((pUVar14.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x029dad9c;
			if ((byte)pUVar10.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x029da9d0;
			if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar10.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
				pUVar10 = 0x0;
			}
		}
		if ((uint)pUVar14.Length < 2) goto code_r0x029dad98;
		pUVar14[1] = pUVar10;
		func_0x026009b8();
		if (*ppUVar22 == null) goto code_r0x029dabc4;
		pUVar10 = FUN_05461088(*ppUVar22,"TrackedPoseDriver",0);
		if (pUVar10 == null) {
		code_r0x029daa80:
			pUVar10 = 0x0;
		}
		else {
			if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar10.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar10.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar7 = func_0x02600b70(pUVar10,(((pUVar14.obj).klass)._1).element_class), lVar7 == 0)) {
		code_r0x029dad9c:
				uVar11 = func_0x02600cac();
				FUN_02600b5c(uVar11,0);
			}
			if ((byte)pUVar10.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x029daa80;
			if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar10.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
				pUVar10 = 0x0;
			}
		}
		if ((uint)pUVar14.Length < 3) {
		code_r0x029dad98:
			ThrowIndexOutOfRangeException();
		}
		pUVar14[2] = pUVar10;
		func_0x026009b8();
		ppUVar26 = &this._tracking_5__4;
		*ppUVar26 = pUVar14;
		func_0x026009b8(ppUVar26,pUVar14);
		if (*ppUVar26 != null) {
			pSVar15 = func_0x02600adc(bool_.TypeInfo,(int)(*ppUVar26).Length);
			ppSVar23 = &this._was_5__5;
			*ppSVar23 = pSVar15;
			func_0x026009b8(ppSVar23,pSVar15);
			pUVar14 = this._tracking_5__4;
			if (pUVar14 != null) {
				uVar21 = 0;
				do {
					uVar2 = (uint)pUVar14.Length;
					if ((long)(int)uVar2 <= (long)uVar21) {
						if (*ppUVar22 != null) {
							UVar31 = UnityEngine_Transform.get_localPosition(*ppUVar22);
							pUVar17 = this._t_5__3;
							(this._oldPos_5__6).x = UVar31.x;
							(this._oldPos_5__6).y = UVar31.y;
							(this._oldPos_5__6).z = UVar31.z;
							if (pUVar17 != null) {
								UVar32 = UnityEngine_Transform.get_localRotation(pUVar17);
								pWVar6 = this.__8__1;
								(this._oldRot_5__7).x = UVar32.x;
								(this._oldRot_5__7).y = UVar32.y;
								(this._oldRot_5__7).z = UVar32.z;
								(this._oldRot_5__7).w = UVar32.w;
								if (pWVar6 != null) {
									pWVar6.decisions = 0;
									pWVar6.known = false;
									pWVar6.surface = 1;
									pSVar18 =  func_0x02600c80(System_Action<bool,_bool,_SurfaceType,_Collider>_TypeInfo);
									FUN_04440694(pSVar18,pWVar6, Method_Wardraft_Dev_HitSoundProbe_<>c__DisplayClass23_0_<Slap>b__0__,0);
									ppSVar24 = &this._onTap_5__8;
									*ppSVar24 = pSVar18;
									func_0x026009b8(ppSVar24,pSVar18);
									pSVar18 = *ppSVar24;
									if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Player_HandTapSounds.add_LocalTap(pSVar18);
									if (*ppWVar16 != null) {
										bVar5 = (*ppWVar16).left;
										if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										lVar7 = 0x74;
										if (bVar5 != false) {
											lVar7 = 0x70;
										}
										this._taps0_5__9 = *(int *)((long)&Wardraft_Player_HandTapSounds. overlap + lVar7);
										method_00 = Wardraft_Dev_HitSoundProbe_TypeInfo;
										if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
											method_00 = func_0x02600b6c();
										}
										WVar33 = Wardraft_Dev_HitSoundProbe.Taps(method_00);
										this._muted_5__10 = (bool)(WVar33.muted & 1);
										if ((this.__8__1 != null) && (this._t_5__3 != null)) {
											UVar31.x = *(undefined4 *) (&UNK_01157c88 /* constant table: float[] {-0.3, 0.3, 7100, 300} or int[] {-1097229926, 1050253722, 1172168704, 1133903872} */ + (ulong)(this.__8__1.left == false) * 4);
											UVar31.y = 0.2;
											UVar31.z = 0.2;
											UnityEngine_Transform.set_localPosition(this._t_5__3,UVar31);
											if (*ppWVar16 != null) {
												pUVar17 = *ppUVar22;
												auVar3._4_8_ = 0;
												auVar3._0_4_ = *(uint *)(&UNK_01156520 /* constant table: float[] {-1.570796, 1.570796, 0, 0.05} or int[] {-1077342245, 1070141403, 0, 1028443341} */ + (ulong)((*ppWVar16).left == false) * 4);
												UVar32 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar3 << 0x40));
												if (pUVar17 != null) {
													UnityEngine_Transform.set_localRotation(pUVar17,UVar32);
													pIVar8 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
													UnityEngine_WaitForSeconds.ctor(pIVar8,0.4);
													this.__2__current = pIVar8;
													func_0x026009b8(&this.__2__current,pIVar8);
													this.__1__state = 1;
													return true;
												}
											}
										}
									}
								}
							}
						}
						break;
					}
					if (uVar2 <= uVar21) goto code_r0x029dad98;
					pUVar19 = pUVar14[uVar21];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(pUVar19,null);
					if (bVar5) {
						pUVar14 = *ppUVar26;
						if (pUVar14 == null) break;
						if ((uint)pUVar14.Length <= uVar21) goto code_r0x029dad98;
						if (pUVar14[uVar21] == null) break;
						pSVar15 = *ppSVar23;
						bVar5 = UnityEngine_Behaviour.get_enabled(pUVar14[uVar21]);
						if (pSVar15 == null) break;
						if ((uint)pSVar15.Length <= uVar21) goto code_r0x029dad98;
						pSVar15[uVar21] = bVar5;
						pUVar14 = *ppUVar26;
						if (pUVar14 == null) break;
						if ((uint)pUVar14.Length <= uVar21) goto code_r0x029dad98;
						if (pUVar14[uVar21] == null) break;
						UnityEngine_Behaviour.set_enabled(pUVar14[uVar21],false);
					}
					pUVar14 = *ppUVar26;
					uVar21 = uVar21 + 1;
				} while (pUVar14 != null);
			}
		}
		code_r0x029dabc4:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HitSoundProbe_<Slap>d__23_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public static class HitSoundProbe // TypeDefIndex: 1097
{
	// Fields
	private static readonly List<HitSoundProbe.Tick> ticks; // 0x0
	private static bool hooked; // 0x8
	[CompilerGenerated]
	private static int <TickCount>k__BackingField; // 0xC

	// Properties
	public static int TickCount { get; set; }
	public static HitSoundProbe.Tick LastTick { get; }
	public static bool CanHearOutput { get; }

	// Methods

	[CompilerGenerated]
	public static int get_TickCount()
	{
		if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HitSoundProbe._TickCount_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_TickCount(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HitSoundProbe_TypeInfo,method);
		}
		Wardraft_Dev_HitSoundProbe._TickCount_k__BackingField = value;
		return;
	}

	public static HitSoundProbe.Tick get_LastTick()
	{
		uint uVar1;
		System_Collections_Generic_List_HitSoundProbe_Tick__o *pSVar2;
		long lVar3;

		if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 = Wardraft_Dev_HitSoundProbe.ticks;
		if (pSVar2 != null) {
			if (*(int *)(pSVar2 + 0x18) < 1) {
				return 0x0;
			}
			if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar2 = Wardraft_Dev_HitSoundProbe.ticks;
				if (pSVar2 == null) goto LAB_029d4860;
			}
			uVar1 = *(int *)(pSVar2 + 0x18) - 1;
			if (*(uint *)(pSVar2 + 0x18) <= uVar1) {
				FUN_04b71db8(0,uVar1,Method_System_Collections_Generic_List<HitSoundProbe_Tick>_get_Item__);
			}
			lVar3 = *(long *)(pSVar2 + 0x10);
			if (lVar3 != 0) {
				if (uVar1 < *(uint *)(lVar3 + 0x18)) {
					return *(Wardraft_Dev_HitSoundProbe_Tick_o **)(lVar3 + (long)(int)uVar1 * 8 + 0x20);
				}
				ThrowIndexOutOfRangeException();
			}
			ThrowNullReferenceException();
		}
		LAB_029d4860:
		ThrowNullReferenceException();
	}

	public static bool get_CanHearOutput()
	{
		bool bVar1;
		int iVar2;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Application.get_isBatchMode();
		if (bVar1) {
			bVar1 = false;
		}
		else {
			iVar2 = UnityEngine_AudioSettings.get_outputSampleRate();
			bVar1 = 0 < iVar2;
		}
		return bVar1;
	}

	public static string AudioOut()
	{
		System_Object_array *args;
		Il2CppObject *pIVar1;
		long lVar2;
		Wardraft_Dev_HitSoundProbe_c *method_00;
		System_String_o *pSVar3;
		undefined8 uVar4;
		UnityEngine_AudioConfiguration_o UStack_50;
		undefined1 auStack_3c [4];
		undefined1 auStack_38 [4];
		int iStack_34;

		args = func_0x02600adc(object___TypeInfo,4);
		iStack_34 = UnityEngine_AudioSettings.get_outputSampleRate();
		pIVar1 = func_0x02600b74(int_TypeInfo,&iStack_34);
		if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) {
		LAB_029d8380:
			uVar4 = func_0x02600cac();
			FUN_02600b5c(uVar4,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pIVar1;
			func_0x026009b8(args.m_Items,pIVar1);
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			auStack_38[0] = UnityEngine_Application.get_isBatchMode();
			pIVar1 = func_0x02600b74(bool_TypeInfo,auStack_38);
			if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d8380;
			if (1 < (uint)args.Length) {
				args[1] = pIVar1;
				func_0x026009b8(args.m_Items + 1,pIVar1);
				method_00 = Wardraft_Dev_HitSoundProbe_TypeInfo;
				if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				auStack_3c[0] = Wardraft_Dev_HitSoundProbe.get_CanHearOutput(method_00);
				pIVar1 = func_0x02600b74(bool_TypeInfo,auStack_3c);
				if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d8380;
				if (2 < (uint)args.Length) {
					args[2] = pIVar1;
					func_0x026009b8(args.m_Items + 2,pIVar1);
					UnityEngine_AudioSettings.GetConfiguration(&UStack_50);
					UStack_50.speakerMode = UStack_50.dspBufferSize;
					pIVar1 = func_0x02600b74(int_TypeInfo,&UStack_50);
					if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d8380;
					if (3 < (uint)args.Length) {
						args[3] = pIVar1;
						func_0x026009b8(args.m_Items + 3,pIVar1);
						pSVar3 = System_String.Format("sampleRate={0} batch={1} canMeasurePeak={2} dsp={3}",args);
						return pSVar3;
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	public static void Arm()
	{
		int length;
		System_Action_AudioSource__SoundSet__o *value;
		Wardraft_Dev_HitSoundProbe_c *method_00;
		System_Collections_Generic_List_HitSoundProbe_Tick__o *pSVar1;

		if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = Wardraft_Dev_HitSoundProbe_TypeInfo;
		if (Wardraft_Dev_HitSoundProbe.hooked == false) {
			value =  func_0x02600c80(System_Action<AudioSource,_SoundSet>_TypeInfo);
			System_Action<object,_object>.ctor(value,0x0, (longlong)Method_Wardraft_Dev_HitSoundProbe_OnPlayed__,null);
			Wardraft_Audio_SfxPool.add_Played(value);
			if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = Wardraft_Dev_HitSoundProbe_TypeInfo;
			Wardraft_Dev_HitSoundProbe.hooked = true;
		}
		Wardraft_Dev_HitSoundProbe_Runner.Ensure(method_00);
		if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = Wardraft_Dev_HitSoundProbe.ticks;
		if (pSVar1 != null) {
			length = *(int *)(pSVar1 + 0x18);
			*(undefined4 *)(pSVar1 + 0x18) = 0;
			*(int *)(pSVar1 + 0x1c) = *(int *)(pSVar1 + 0x1c) + 1;
			if (0 < length) {
				System_Array.Clear(*(System_Array_o **)(pSVar1 + 0x10),0,length);
			}
			if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_HitSoundProbe._TickCount_k__BackingField = 0;
			return;
		}
		ThrowNullReferenceException();
	}

	private static void OnPlayed(AudioSource s, SoundSet set)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Combat_CombatSettings_o *x;
		Wardraft_Dev_HitSoundProbe_Tick_o *this;
		UnityEngine_Object_o *pUVar5;
		System_String_o *pSVar6;
		System_Collections_Generic_List_object__o *pSVar7;
		System_String_o **ppSVar8;
		System_Object_array *pSVar9;
		float fVar10;
		undefined1 auVar11 [16];

		x = Wardraft_Combat_CombatSettings.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if ((set == null) || (bVar3)) {
			return;
		}
		if (x != null) {
			if (((set != x.hitmarker) && (set != x.headshotHit)) && (set != x.headshotHitLayer)) {
				return;
			}
			if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 =  Wardraft_Dev_HitSoundProbe.ticks;
			if (pSVar7 != null) {
				if (0x1e < pSVar7._size) {
					if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pSVar7 =  Wardraft_Dev_HitSoundProbe.ticks;
						if (pSVar7 == null) goto LAB_029d9468;
					}
					System_Collections_Generic_List<object>.RemoveAt(pSVar7,0, Method_System_Collections_Generic_List<HitSoundProbe_Tick>_RemoveAt__);
				}
				if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 =  Wardraft_Dev_HitSoundProbe.ticks;
				auVar11 = func_0x02600c80(Wardraft_Dev_HitSoundProbe_Tick_TypeInfo);
				this = auVar11._0_8_;
				Wardraft_Dev_HitSoundProbe_Tick.ctor(this,auVar11._8_8_);
				iVar4 = UnityEngine_Time.get_frameCount();
				if (this != null) {
					this.frame = iVar4;
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					this.landedFrame = Wardraft_Combat_CombatNetwork._LastLandedFrame_k__BackingField;
					fVar10 = UnityEngine_Time.get_realtimeSinceStartup();
					this.src = s;
					this.time = fVar10;
					func_0x026009b8(&this.src,s);
					if (set == x.hitmarker) {
						ppSVar8 = &"hitmarker";
					}
					else {
						ppSVar8 = &"headshot";
						if (set != x.headshotHit) {
							ppSVar8 = &"headshotLayer";
						}
					}
					this.set = *ppSVar8;
					func_0x026009b8();
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(s,null);
					pSVar6 = "-";
					if (bVar3) {
						if (s == null) goto LAB_029d9468;
						pUVar5 =  UnityEngine_AudioSource.get_outputAudioMixerGroup(s);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
						pSVar6 = "-";
						if (bVar3) {
							pUVar5 =  UnityEngine_AudioSource.get_outputAudioMixerGroup(s);
							if (pUVar5 == null) goto LAB_029d9468;
							pSVar6 = UnityEngine_Object.get_name(pUVar5);
						}
					}
					this.group = pSVar6;
					func_0x026009b8();
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(s,null);
					if (bVar3) {
						if (s == null) goto LAB_029d9468;
						iVar4 = UnityEngine_AudioSource.get_priority(s);
					}
					else {
						iVar4 = -1;
					}
					this.priority = iVar4;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(s,null);
					fVar10 = -1.0;
					if (bVar3) {
						if (s == null) goto LAB_029d9468;
						fVar10 = UnityEngine_AudioSource.get_volume(s);
					}
					this.volume = fVar10;
					pMVar2 = Method_System_Collections_Generic_List<HitSoundProbe_Tick>_Add__;
					if (pSVar7 != null) {
						pSVar9 = pSVar7._items;
						pSVar7._version = pSVar7._version + 1;
						if (pSVar9 != null) {
							uVar1 = pSVar7._size;
							if (uVar1 < (uint)pSVar9.Length) {
								pSVar7._size = uVar1 + 1;
								pSVar9[(int)uVar1] = this;
								func_0x026009b8(pSVar9.m_Items + (int)uVar1,this);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar7,this, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
							if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar4 = Wardraft_Dev_HitSoundProbe._TickCount_k__BackingField;
							if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_HitSoundProbe._TickCount_k__BackingField = iVar4 + 1;
							return;
						}
					}
				}
			}
		}
		LAB_029d9468:
		ThrowNullReferenceException();
	}

	private static HandTapSounds LocalTaps()
	{
		uint uVar1;
		bool bVar2;
		System_Object_array *pSVar3;
		UnityEngine_Object_o *x;
		Wardraft_Player_HandTapSounds_o *this;
		uint uVar4;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<HandTapSounds>__);
		if (pSVar3 == null) {
		LAB_029d9604:
			ThrowNullReferenceException();
		}
		uVar1 = (uint)pSVar3.Length;
		if (0 < (int)uVar1) {
			uVar4 = 0;
			do {
				this = pSVar3[(int)uVar4];
				if (this == null) goto LAB_029d9604;
				x =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<FirstPersonVisibility>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					if (x == null) goto LAB_029d9604;
					if (*(char *)((long)&x[2].monitor + 4) != '\0') {
						return this;
					}
				}
				uVar1 = (uint)pSVar3.Length;
				uVar4 = uVar4 + 1;
			} while ((int)uVar4 < (int)uVar1);
		}
		return 0x0;
	}

	public static HitSoundProbe.TapState Taps()
	{
		long lVar1;
		Wardraft_Dev_HitSoundProbe_TapState_o WVar2;
		bool bVar3;
		bool bVar4;
		Wardraft_Dev_HitSoundProbe_c *method_00;
		Wardraft_Player_HandTapSounds_o *x;
		Wardraft_Combat_PlayerCombatState_o *this;
		System_Object_array *args;
		Il2CppObject *pIVar5;
		long lVar6;
		System_String_o *pSVar7;
		undefined8 uVar8;
		int iStack_80;
		int iStack_7c;
		byte abStack_78 [4];
		byte abStack_74 [4];
		byte abStack_70 [4];
		byte abStack_6c [4];
		undefined1 auStack_68 [4];
		byte bStack_64;
		byte bStack_60;
		byte bStack_5c;
		undefined1 uStack_58;
		byte bStack_57;
		byte bStack_56;
		byte bStack_55;
		undefined4 uStack_54;
		undefined4 uStack_50;
		undefined4 uStack_4c;
		undefined7 uStack_48;
		undefined4 uStack_41;
		long lStack_38;

		lVar1 = tpidr_el0;
		lStack_38 = *(long *)(lVar1 + 0x28);
		uStack_58 = 0;
		bStack_57 = 0;
		bStack_56 = 0;
		bStack_55 = 0;
		uStack_54 = 0;
		uStack_50 = 0;
		uStack_4c = 0;
		bStack_5c = 0;
		bStack_60 = 0;
		method_00 = Wardraft_Dev_HitSoundProbe_TypeInfo;
		if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		x = Wardraft_Dev_HitSoundProbe.LocalTaps(method_00);
		if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_PlayerCombatState_TypeInfo);
		}
		this = Wardraft_Combat_PlayerCombatState.get_LocalMain();
		bStack_64 = 0;
		uStack_48 = 0;
		uStack_41 = 0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		bVar4 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar4) {
			if (x == null) goto LAB_029d60b8;
			bStack_5c = x._Muted_k__BackingField != false;
		}
		else {
			bStack_5c = false;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(this,null);
		if (bVar4) {
			if (this == null) goto LAB_029d60b8;
			bStack_60 = this._Spectator_k__BackingField != false;
		}
		else {
			bStack_60 = false;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(this,null);
		if (bVar4) {
			if (this == null) goto LAB_029d60b8;
			bStack_64 = Wardraft_Combat_PlayerCombatState.get_ModelShown(this);
		}
		else {
			bStack_64 = false;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(this,null);
		if (bVar4) {
			if (this == null) goto LAB_029d60b8;
			bVar4 = this._IsDead_k__BackingField != false;
		}
		else {
			bVar4 = false;
		}
		bStack_57 = bStack_5c;
		bStack_56 = bStack_60;
		bStack_55 = bStack_64;
		uStack_54 = CONCAT31((int3)uStack_48,bVar4);
		uStack_50 = (undefined4)((uint7)uStack_48 >> 0x18);
		uStack_4c = uStack_41;
		uStack_58 = bVar3;
		args = func_0x02600adc(object___TypeInfo,7);
		auStack_68[0] = bVar3;
		pIVar5 = func_0x02600b74(bool_TypeInfo,auStack_68);
		if (args == null) {
		LAB_029d60b8:
			ThrowNullReferenceException();
		}
		if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) {
		LAB_029d60ac:
			uVar8 = func_0x02600cac();
			FUN_02600b5c(uVar8,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pIVar5;
			func_0x026009b8(args.m_Items,pIVar5);
			abStack_6c[0] = bStack_57 & 1;
			pIVar5 = func_0x02600b74(bool_TypeInfo,abStack_6c);
			if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_029d60ac;
			if (1 < (uint)args.Length) {
				args[1] = pIVar5;
				func_0x026009b8(args.m_Items + 1,pIVar5);
				abStack_70[0] = bStack_56 & 1;
				pIVar5 = func_0x02600b74(bool_TypeInfo,abStack_70);
				if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_029d60ac;
				if (2 < (uint)args.Length) {
					args[2] = pIVar5;
					func_0x026009b8(args.m_Items + 2,pIVar5);
					abStack_74[0] = bStack_55 & 1;
					pIVar5 = func_0x02600b74(bool_TypeInfo,abStack_74);
					if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_029d60ac;
					if (3 < (uint)args.Length) {
						args[3] = pIVar5;
						func_0x026009b8(args.m_Items + 3,pIVar5);
						abStack_78[0] = (byte)uStack_54 & 1;
						pIVar5 = func_0x02600b74(bool_TypeInfo,abStack_78);
						if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_029d60ac;
						if (4 < (uint)args.Length) {
							args[4] = pIVar5;
							func_0x026009b8(args.m_Items + 4,pIVar5);
							if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iStack_7c = Wardraft_Player_HandTapSounds.LocalLeftTaps;
							pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_7c);
							if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_029d60ac;
							if (5 < (uint)args.Length) {
								args[5] = pIVar5;
								func_0x026009b8(args.m_Items + 5,pIVar5);
								iStack_80 = Wardraft_Player_HandTapSounds.LocalRightTaps;
								pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_80);
								if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_029d60ac;
								if (6 < (uint)args.Length) {
									args[6] = pIVar5;
									func_0x026009b8(args.m_Items + 6,pIVar5);
									pSVar7 = System_String.Format("taps found={0} muted={1} spectator={2} shown={3} dead={4} localL={5} localR={6}",args);
									uStack_50 = SUB84(pSVar7,0);
									uStack_4c = (undefined4)((ulong)pSVar7 >> 0x20);
									func_0x026009b8(&uStack_50);
									WVar2.muted = (bool)bStack_57;
									WVar2.found = (bool)uStack_58;
									WVar2.spectator = (bool)bStack_56;
									WVar2.shown = (bool)bStack_55;
									WVar2._4_4_ = uStack_54;
									WVar2.line._0_4_ = uStack_50;
									WVar2.line._4_4_ = uStack_4c;
									if (*(long *)(lVar1 + 0x28) == lStack_38) {
										return WVar2;
									}
									FUN_05699c00();
								}
							}
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private static float Db(string p)
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		float fStack_24;

		fStack_24 = 0.0;
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioMix_TypeInfo,method);
		}
		x = Wardraft_Audio_AudioMix.get_Mixer();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			bVar1 = UnityEngine_Audio_AudioMixer.GetFloat(x,p,&fStack_24);
			if (!bVar1) {
				fStack_24 = NAN;
			}
		}
		else {
			fStack_24 = NAN;
		}
		return fStack_24;
	}

	public static string MixerLine()
	{
		Il2CppObject *pIVar1;
		long lVar2;
		System_String_o *pSVar3;
		System_Object_array *pSVar4;
		System_String_o *str1;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		undefined1 auVar6 [16];
		int iStack_5c;
		undefined1 auStack_58 [4];
		float fStack_54;
		float fStack_50;
		float fStack_4c;
		float fStack_48;
		float fStack_44;
		float fStack_38;
		float fStack_34;

		auVar6 = func_0x02600adc(object___TypeInfo,5);
		method_00 = auVar6._8_8_;
		pSVar4 = auVar6._0_8_;
		if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HitSoundProbe_TypeInfo);
			method_00 = extraout_x1;
		}
		fStack_34 = Wardraft_Dev_HitSoundProbe.Db("WD_Master",method_00);
		pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_34);
		if (pSVar4 == null) {
		LAB_029d65f8:
			ThrowNullReferenceException();
		}
		if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((pSVar4.obj).klass)._1).element_class), lVar2 == 0)) {
		LAB_029d65ec:
			uVar5 = func_0x02600cac();
			FUN_02600b5c(uVar5,0);
		}
		if ((int)pSVar4.Length != 0) {
			pSVar4[0] = pIVar1;
			func_0x026009b8(pSVar4.m_Items,pIVar1);
			fStack_38 = Wardraft_Dev_HitSoundProbe.Db("WD_UI",method_01);
			pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_38);
			if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((pSVar4.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d65ec;
			if (1 < (uint)pSVar4.Length) {
				pSVar4[1] = pIVar1;
				func_0x026009b8(pSVar4.m_Items + 1,pIVar1);
				fStack_44 = Wardraft_Dev_HitSoundProbe.Db("WD_Impacts",method_02);
				pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_44);
				if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((pSVar4.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d65ec;
				if (2 < (uint)pSVar4.Length) {
					pSVar4[2] = pIVar1;
					func_0x026009b8(pSVar4.m_Items + 2,pIVar1);
					fStack_48 = Wardraft_Dev_HitSoundProbe.Db("WD_Guns",method_03);
					pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_48);
					if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((pSVar4.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d65ec;
					if (3 < (uint)pSVar4.Length) {
						pSVar4[3] = pIVar1;
						func_0x026009b8(pSVar4.m_Items + 3,pIVar1);
						fStack_4c = Wardraft_Dev_HitSoundProbe.Db("WD_Voice",method_04);
						pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_4c);
						if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((pSVar4.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d65ec;
						if (4 < (uint)pSVar4.Length) {
							pSVar4[4] = pIVar1;
							func_0x026009b8(pSVar4.m_Items + 4,pIVar1);
							pSVar3 = System_String.Format("mixer master={0:F1} ui={1:F1} impacts={2:F1} guns={3:F1} voice={4:F1} dB ",pSVar4);
							pSVar4 = func_0x02600adc(object___TypeInfo,4);
							if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
							}
							if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fStack_50 = Wardraft_CargoPlane_TabletSettings.loadGate;
							pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_50);
							if (pSVar4 == null) goto LAB_029d65f8;
							if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((pSVar4.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d65ec;
							if ((int)pSVar4.Length != 0) {
								pSVar4[0] = pIVar1;
								func_0x026009b8(pSVar4.m_Items,pIVar1);
								fStack_54 = UnityEngine_AudioListener.get_volume();
								pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_54);
								if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((pSVar4.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d65ec;
								if (1 < (uint)pSVar4.Length) {
									pSVar4[1] = pIVar1;
									func_0x026009b8(pSVar4.m_Items + 1,pIVar1);
									auStack_58[0] = UnityEngine_AudioListener.get_pause();
									pIVar1 = func_0x02600b74(bool_TypeInfo,auStack_58);
									if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((pSVar4.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d65ec;
									if (2 < (uint)pSVar4.Length) {
										pSVar4[2] = pIVar1;
										func_0x026009b8(pSVar4.m_Items + 2,pIVar1);
										if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										iStack_5c = Wardraft_Audio_AudioRecovery. _Recoveries_k__BackingField;
										pIVar1 = func_0x02600b74(int_TypeInfo,&iStack_5c);
										if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((pSVar4.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029d65ec;
										if (3 < (uint)pSVar4.Length) {
											pSVar4[3] = pIVar1;
											func_0x026009b8(pSVar4.m_Items + 3,pIVar1);
											str1 = System_String.Format("gate={0:F2} listenerVol={1:F2} listenerPause={2} recoveries={3}",pSVar4);
											pSVar3 = System_String.Concat(pSVar3,str1);
											return pSVar3;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	public static bool MixerAudible(out string why)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Collections_Generic_List_object__o *this;
		Il2CppObject *pIVar4;
		System_String_o *pSVar5;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		System_Object_array *pSVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fStack_64;
		float fStack_58;
		float fStack_54;

		if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		fVar7 = Wardraft_Dev_HitSoundProbe.Db("WD_Master",method);
		fVar8 = Wardraft_Dev_HitSoundProbe.Db("WD_UI",method_00);
		this =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,Method_System_Collections_Generic_List<string>__ctor__);
		if ((fVar7 < -40.0) && ((uint)ABS(fVar7) < 0x7f800001)) {
			fStack_54 = fVar7;
			pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_54);
			pSVar5 = System_String.Format("master {0:F0} dB",pIVar4);
			pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
			if (this == null) goto LAB_029d6e88;
			pSVar6 = this._items;
			this._version = this._version + 1;
			if (pSVar6 == null) goto LAB_029d6e88;
			uVar1 = this._size;
			if (uVar1 < (uint)pSVar6.Length) {
				this._size = uVar1 + 1;
				pSVar6[(int)uVar1] = pSVar5;
				func_0x026009b8();
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(this,pSVar5, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
			}
		}
		if ((fVar8 < -40.0) && ((uint)ABS(fVar8) < 0x7f800001)) {
			fStack_54 = fVar8;
			pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_54);
			pSVar5 = System_String.Format("ui {0:F0} dB",pIVar4);
			pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
			if (this == null) goto LAB_029d6e88;
			pSVar6 = this._items;
			this._version = this._version + 1;
			if (pSVar6 == null) goto LAB_029d6e88;
			uVar1 = this._size;
			if (uVar1 < (uint)pSVar6.Length) {
				this._size = uVar1 + 1;
				pSVar6[(int)uVar1] = pSVar5;
				func_0x026009b8();
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(this,pSVar5, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
			}
		}
		fVar9 = UnityEngine_AudioListener.get_volume();
		if (fVar9 < 0.99) {
			fStack_54 = UnityEngine_AudioListener.get_volume();
			pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_54);
			pSVar5 = System_String.Format("listener volume {0:F2}",pIVar4);
			pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
			if (this == null) goto LAB_029d6e88;
			pSVar6 = this._items;
			this._version = this._version + 1;
			if (pSVar6 == null) goto LAB_029d6e88;
			uVar1 = this._size;
			if (uVar1 < (uint)pSVar6.Length) {
				this._size = uVar1 + 1;
				pSVar6[(int)uVar1] = pSVar5;
				func_0x026009b8();
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(this,pSVar5, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
			}
		}
		bVar3 = UnityEngine_AudioListener.get_pause();
		pSVar5 = "listener paused";
		pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
		if (bVar3) {
			if (this == null) goto LAB_029d6e88;
			pSVar6 = this._items;
			this._version = this._version + 1;
			if (pSVar6 == null) goto LAB_029d6e88;
			uVar1 = this._size;
			if (uVar1 < (uint)pSVar6.Length) {
				this._size = uVar1 + 1;
				pSVar6[(int)uVar1] = pSVar5;
				func_0x026009b8();
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(this,pSVar5, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
			}
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (0.99 <= Wardraft_CargoPlane_TabletSettings.loadGate) {
			if (this != null) {
		LAB_029d6ea0:
				if (this._size == 0) {
					fStack_54 = fVar7;
					pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_54);
					fStack_58 = fVar8;
					arg1 = func_0x02600b74(float_TypeInfo,&fStack_58);
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
					}
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fStack_64 = Wardraft_CargoPlane_TabletSettings.loadGate;
					arg2 = func_0x02600b74(float_TypeInfo,&fStack_64);
					pSVar5 = System_String.Format("master {0:F1} dB, ui {1:F1} dB, gate {2:F2}",pIVar4,arg1,arg2);
				}
				else {
					pSVar5 = System_String.Join(", ", this);
				}
				*why = pSVar5;
				func_0x026009b8(why,pSVar5);
				return this._size == 0;
			}
		}
		else {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fStack_54 = Wardraft_CargoPlane_TabletSettings.loadGate;
			pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_54);
			pSVar5 = System_String.Format("load gate {0:F2}",pIVar4);
			pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
			if (this != null) {
				pSVar6 = this._items;
				this._version = this._version + 1;
				if (pSVar6 != null) {
					uVar1 = this._size;
					if (uVar1 < (uint)pSVar6.Length) {
						this._size = uVar1 + 1;
						pSVar6[(int)uVar1] = pSVar5;
						func_0x026009b8();
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(this,pSVar5, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					goto LAB_029d6ea0;
				}
			}
		}
		LAB_029d6e88:
		ThrowNullReferenceException();
	}

	public static string VoicesLine()
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		System_Object_array *pSVar4;
		Il2CppObject *pIVar5;
		long lVar6;
		System_String_o *pSVar7;
		undefined8 uVar8;
		ulong uVar9;
		UnityEngine_Object_o *x;
		int iVar10;
		int iVar11;
		int iVar12;
		ulong uVar13;
		UnityEngine_AudioConfiguration_o UStack_68;
		int iStack_54;
		int iStack_48;
		int iStack_44;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<AudioSource>__);
		if (pSVar4 != null) {
			if ((int)pSVar4.Length < 1) {
				iVar12 = 0;
				iVar11 = 0;
				iVar10 = 0;
			}
			else {
				iVar10 = 0;
				iVar11 = 0;
				iVar12 = 0;
				uVar13 = 0;
				uVar9 = pSVar4.Length & 0xffffffff;
				do {
					if (uVar9 <= uVar13) goto LAB_029d68cc;
					x = pSVar4[uVar13];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar2) {
						if (x == null) goto LAB_029d68d0;
						bVar2 = UnityEngine_AudioSource.get_isPlaying(x);
						if (bVar2) {
							iVar12 = iVar12 + 1;
							iVar3 = UnityEngine_AudioSource.get_priority(x);
							if (iVar3 < 0x80) {
								iVar11 = iVar11 + 1;
							}
							bVar2 = UnityEngine_AudioSource.get_isVirtual(x);
							iVar10 = iVar10 + (uint)bVar2;
						}
					}
					uVar1 = (uint)pSVar4.Length;
					uVar9 = (ulong)uVar1;
					uVar13 = uVar13 + 1;
				} while ((long)uVar13 < (long)(int)uVar1);
			}
			pSVar4 = func_0x02600adc(object___TypeInfo,4);
			iStack_44 = iVar12;
			pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_44);
			if (pSVar4 != null) {
				if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((pSVar4.obj).klass)._1).element_class), lVar6 == 0)) {
		LAB_029d68d4:
					uVar8 = func_0x02600cac();
					FUN_02600b5c(uVar8,0);
				}
				if ((int)pSVar4.Length != 0) {
					pSVar4[0] = pIVar5;
					func_0x026009b8(pSVar4.m_Items,pIVar5);
					iStack_48 = iVar11;
					pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_48);
					if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((pSVar4.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_029d68d4;
					if (1 < (uint)pSVar4.Length) {
						pSVar4[1] = pIVar5;
						func_0x026009b8(pSVar4.m_Items + 1,pIVar5);
						iStack_54 = iVar10;
						pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_54);
						if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((pSVar4.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_029d68d4;
						if (2 < (uint)pSVar4.Length) {
							pSVar4[2] = pIVar5;
							func_0x026009b8(pSVar4.m_Items + 2,pIVar5);
							UnityEngine_AudioSettings.GetConfiguration(&UStack_68);
							UStack_68.speakerMode = UStack_68.numRealVoices;
							pIVar5 = func_0x02600b74(int_TypeInfo,&UStack_68);
							if ((pIVar5 != null) && (lVar6 = func_0x02600b70(pIVar5,(((pSVar4.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_029d68d4;
							if (3 < (uint)pSVar4.Length) {
								pSVar4[3] = pIVar5;
								func_0x026009b8(pSVar4.m_Items + 3,pIVar5);
								pSVar7 = System_String.Format("voices playing={0} prio<128={1} virtual={2} realVoices={3}",pSVar4);
								return pSVar7;
							}
						}
					}
				}
		LAB_029d68cc:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_029d68d0:
		ThrowNullReferenceException();
	}

	public static string Report()
	{
		int iVar1;
		System_Text_StringBuilder_o *this;
		Wardraft_Dev_HitSoundProbe_c *pWVar2;
		System_Text_StringBuilder_o *pSVar3;
		Il2CppObject *pIVar4;
		System_String_o *pSVar5;
		System_Collections_Generic_List_object__o *pSVar6;
		Il2CppObject *pIVar7;
		Wardraft_Dev_HitSoundProbe_c *__this_00;
		Wardraft_Dev_HitSoundProbe_Tick_o *__this_01;
		MethodInfo *method_00;
		System_Collections_Generic_List_HitSoundProbe_Tick__o *pSVar8;
		uint uVar9;
		Wardraft_Dev_HitSoundProbe_TapState_o WVar10;
		undefined1 auStack_5c [4];
		uint uStack_58;
		int iStack_54;

		this = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(this);
		pWVar2 = Wardraft_Dev_HitSoundProbe_TypeInfo;
		if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
			pWVar2 = func_0x02600b6c();
		}
		WVar10 = Wardraft_Dev_HitSoundProbe.Taps(pWVar2);
		pWVar2 = WVar10._0_8_;
		if ((this != null) && (pSVar3 = System_Text_StringBuilder.Append(this,WVar10.line), pWVar2 = 0x0, pSVar3 != null)) {
			pSVar3 = System_Text_StringBuilder.Append(pSVar3," | ");
			pWVar2 =  Wardraft_Dev_HitSoundProbe.MixerLine(pSVar3);
			if ((pSVar3 != null) && (pSVar3 = System_Text_StringBuilder.Append(pSVar3,pWVar2), pWVar2 = 0x0, pSVar3 != null))
			{
				pSVar3 = System_Text_StringBuilder.Append(pSVar3," | ");
				pWVar2 =  Wardraft_Dev_HitSoundProbe.VoicesLine(pSVar3);
				if ((pSVar3 != null) && (pSVar3 = System_Text_StringBuilder.Append(pSVar3,pWVar2), pWVar2 = 0x0, pSVar3 != null)) {
					pSVar3 = System_Text_StringBuilder.Append(pSVar3," | ");
					pWVar2 =  Wardraft_Dev_HitSoundProbe.AudioOut(pSVar3);
					if (pSVar3 != null) {
						System_Text_StringBuilder.Append(pSVar3,pWVar2);
						if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iStack_54 = Wardraft_Dev_HitSoundProbe._TickCount_k__BackingField;
						pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_54);
						pSVar5 = System_String.Format(" | ticks={0}",pIVar4);
						System_Text_StringBuilder.Append(this,pSVar5);
						pSVar8 = Wardraft_Dev_HitSoundProbe.ticks;
						pWVar2 = Wardraft_Dev_HitSoundProbe_TypeInfo;
						if (pSVar8 != null) {
							uVar9 = *(int *)(pSVar8 + 0x18) - 6;
							uVar9 = uVar9 & ((int)uVar9 >> 0x1f ^ 0xffffffffU);
							while( true ) {
								if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar8 = Wardraft_Dev_HitSoundProbe.ticks;
								pWVar2 = Wardraft_Dev_HitSoundProbe_TypeInfo;
								if (pSVar8 == null) break;
								if (*(int *)(pSVar8 + 0x18) <= (int)uVar9) {
									pSVar5 =  (*(this.klass.vtable)._3_ToString.methodPtr) (this,(this.klass.vtable)._3_ToString.method);
									return pSVar5;
								}
								uStack_58 = uVar9;
								pIVar4 = func_0x02600b74(int_TypeInfo,&uStack_58);
								if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Dev_HitSoundProbe_TypeInfo);
								}
								pSVar6 =  Wardraft_Dev_HitSoundProbe.ticks;
								pWVar2 = 0x0;
								if (((pSVar6 == null) || (pWVar2 =  System_Collections_Generic_List<object>.get_Item(pSVar6,uVar9,  Method_System_Collections_Generic_List<HitSoundProbe_Tick>_get_Item__), pWVar2 == null)) || (pSVar6 =  Wardraft_Dev_HitSoundProbe.ticks, pSVar6 == null)) break;
								iVar1 = *(int *)&(pWVar2._1).name;
								pIVar7 = System_Collections_Generic_List<object>.get_Item(pSVar6,uVar9,  Method_System_Collections_Generic_List<HitSoundProbe_Tick>_get_Item__);
								pWVar2 = 0x0;
								if (pIVar7 == null) break;
								auStack_5c[0] = iVar1 == *(int *)((long)&pIVar7[1].klass + 4);
								pIVar7 = func_0x02600b74(bool_TypeInfo,auStack_5c);
								pSVar5 = System_String.Format(" | tick{0}: started={1} ",pIVar4,pIVar7);
								__this_00 =  System_Text_StringBuilder.Append(this,pSVar5);
								pSVar6 =  Wardraft_Dev_HitSoundProbe.ticks;
								pWVar2 = __this_00;
								if (((pSVar6 == null) || (__this_01 =  System_Collections_Generic_List<object>.get_Item(pSVar6,uVar9,  Method_System_Collections_Generic_List<HitSoundProbe_Tick>_get_Item__), pWVar2 = 0x0, __this_01 == null)) || (pWVar2 =  Wardraft_Dev_HitSoundProbe_Tick.Line(__this_01,method_00), __this_00 == null)) break;
								System_Text_StringBuilder.Append(__this_00,pWVar2);
								uVar9 = uVar9 + 1;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException(pWVar2);
	}

	[IteratorStateMachine(typeof(HitSoundProbe.<Slap>d__23))]
	public static IEnumerator Slap(bool left, StringBuilder into)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_HitSoundProbe_<Slap>d__23_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(bool *)&this[1].monitor = left;
		*(System_Text_StringBuilder_o **)&this[1].field_0x10 = into;
		func_0x026009b8(&this[1].field_0x10,into);
		return this;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_object__o *this;
		Wardraft_Dev_HitSoundProbe_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<HitSoundProbe_Tick>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<HitSoundProbe_Tick>__ctor__);
		Wardraft_Dev_HitSoundProbe.ticks = this;
		pWVar4 = Wardraft_Dev_HitSoundProbe_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

