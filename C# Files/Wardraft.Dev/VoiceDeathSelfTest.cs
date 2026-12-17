// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private class VoiceDeathSelfTest.World // TypeDefIndex: 1529
{
	// Fields
	public string name; // 0x10
	public Vector3 origin; // 0x18
	public FakeCombatServer.Client client; // 0x28
	public CombatNetwork core; // 0x30
	public readonly Dictionary<int, PlayerCombatState> models; // 0x38
	public readonly Dictionary<int, VoiceSpeakerSetup> speakers; // 0x40
	public readonly Dictionary<int, GameObject> roots; // 0x48

	// Methods

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_int__PlayerCombatState__o *__this_00;
		System_Collections_Generic_Dictionary_int__VoiceSpeakerSetup__o *__this_01;
		System_Collections_Generic_Dictionary_int__GameObject__o *__this_02;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_PlayerCombatState>_TypeInfo,method);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>__ctor__);
		this.models = __this_00;
		func_0x026009b8(&this.models,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>__ctor__);
		this.speakers = __this_01;
		func_0x026009b8(&this.speakers,__this_01);
		__this_02 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_GameObject>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_02,  Method_System_Collections_Generic_Dictionary<int,_GameObject>__ctor__);
		this.roots = __this_02;
		func_0x026009b8(&this.roots,__this_02);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class VoiceDeathSelfTest.<>c // TypeDefIndex: 1530
{
	// Fields
	public static readonly VoiceDeathSelfTest.<>c <>9; // 0x0
	public static Func<int, GunData> <>9__24_0; // 0x8
	public static Func<int, bool> <>9__28_2; // 0x10
	public static Func<int, bool> <>9__28_3; // 0x18

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_VoiceDeathSelfTest___c_o *this;
		Wardraft_Dev_VoiceDeathSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_VoiceDeathSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_VoiceDeathSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_VoiceDeathSelfTest_<>c_TypeInfo.static_fields;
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

	public void .ctor()
	{
		return;
	}

	internal GunData <MakeWorld>b__24_0(int _)
	{
		return 0x0;
	}

	internal bool <PartPlayers>b__28_2(int a)
	{
		return a == 3;
	}

	internal bool <PartPlayers>b__28_3(int a)
	{
		return a == 2;
	}
}

// Namespace: 
[CompilerGenerated]
private struct VoiceDeathSelfTest.<>c__DisplayClass23_0 // TypeDefIndex: 1531
{
	// Fields
	public GameObject root; // 0x0
	public GameObject go; // 0x8
}

// Namespace: 
[CompilerGenerated]
private sealed class VoiceDeathSelfTest.<>c__DisplayClass28_0 // TypeDefIndex: 1532
{
	// Fields
	public bool offOnDeathFrame; // 0x10
	public Recorder recorder; // 0x18
	public bool onAfterRespawn; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <PartPlayers>b__0(int k)
	{
		if (this.recorder != null) {
			this.offOnDeathFrame = (bool)(this.recorder.transmitEnabled ^ 1);
			return;
		}
		ThrowNullReferenceException(this,k);
	}

	internal void <PartPlayers>b__1()
	{
		if (this.recorder != null) {
			this.onAfterRespawn = this.recorder.transmitEnabled;
			return;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class VoiceDeathSelfTest.<PartPlayers>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1533
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public VoiceDeathSelfTest <>4__this; // 0x20
	private VoiceDeathSelfTest.<>c__DisplayClass28_0 <>8__1; // 0x28
	private VoiceTransmitGate <gate>5__2; // 0x30
	private bool <originalTransmit>5__3; // 0x38
	private VoiceDeathSelfTest.World <A>5__4; // 0x40
	private VoiceDeathSelfTest.World <B>5__5; // 0x48
	private VoiceDeathSelfTest.World <C>5__6; // 0x50
	private VoiceDeathSelfTest.World <D>5__7; // 0x58
	private Func<int, bool> <oldExcluded>5__8; // 0x60
	private int <errBefore>5__9; // 0x68
	private PlayerCombatState <bOnC>5__10; // 0x70
	private bool <corpseBefore>5__11; // 0x78
	private Func<int, bool> <oldEx>5__12; // 0x80
	private CombatNetwork <offline>5__13; // 0x88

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
		Wardraft_Combat_CombatNetwork_o *pWVar2;
		System_Collections_Generic_Dictionary_int__PlayerCombatState__o *pSVar3;
		System_Func_int__bool__o **ppSVar4;
		System_Collections_Generic_Dictionary_int__GameObject__o *pSVar5;
		UnityEngine_Object_o *pUVar6;
		long *plVar7;
		Wardraft_Dev_VoiceDeathSelfTest_o *__this_00;
		Wardraft_Dev_VoiceDeathSelfTest_o *extraout_x0;
		Photon_Voice_Unity_Recorder_o *pPVar8;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_01;
		System_Int32_array *pSVar9;
		System_Object_array *args;
		long lVar10;
		System_String_o *pSVar11;
		System_Action_int__o *__this_02;
		System_Action_o *__this_03;
		Wardraft_Dev_FakeCombatServer_o *__this_04;
		System_Collections_Generic_Dictionary_int__VoiceSpeakerSetup__o *pSVar12;
		Wardraft_Voice_VoiceSpeakerSetup_o *pWVar13;
		Il2CppObject *pIVar14;
		undefined8 uVar15;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		MethodInfo *pMVar16;
		MethodInfo *in_x4;
		int iVar17;
		Wardraft_Dev_FakeCombatServer_Client_o *pWVar18;
		ulong uVar19;
		Wardraft_Combat_PlayerCombatState_o *pWVar20;
		System_Collections_Generic_List_VoiceDeathSelfTest_World__o *pSVar21;
		Wardraft_Dev_FakeCombatServer_Client_o *pWVar22;
		Wardraft_Dev_FakeCombatServer_Client_o *pWVar23;
		Wardraft_Dev_VoiceDeathSelfTest_o *__this_05;
		Wardraft_Combat_CombatNetwork_o **ppWVar24;
		Wardraft_Combat_PlayerCombatState_o **ppWVar25;
		Wardraft_Dev_VoiceDeathSelfTest_World_o *pWVar26;
		Wardraft_Dev_VoiceDeathSelfTest_World_o **ppWVar27;
		System_Func_int__bool__o *pSVar28;
		Wardraft_Dev_VoiceDeathSelfTest___c__DisplayClass28_0_o **ppWVar29;
		Wardraft_Combat_CorpseView_o *pWVar30;
		Wardraft_Dev_VoiceDeathSelfTest___c_o *pWVar31;
		Wardraft_Voice_VoiceTransmitGate_o **ppWVar32;
		ulong uVar33;
		Wardraft_Dev_VoiceDeathSelfTest___c__DisplayClass28_0_o *pWVar34;
		Wardraft_Voice_VoiceTransmitGate_o *pWVar35;
		Wardraft_Combat_PlayerHitboxes_o *x;
		Wardraft_Dev_VoiceDeathSelfTest_World_o **ppWVar36;
		Wardraft_Dev_VoiceDeathSelfTest_World_o **ppWVar37;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o origin_01;
		UnityEngine_Vector3_o origin_02;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_e0;
		undefined1 auStack_c4 [4];
		undefined1 auStack_c0 [4];
		undefined1 auStack_bc [4];
		undefined1 auStack_b8 [4];
		undefined1 auStack_b4 [4];
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_b0;
		System_Collections_Generic_List_Enumerator_T__o SStack_90;

		SStack_90._list = 0x0;
		SStack_90._index = 0;
		SStack_90._version = 0;
		SStack_90._current = 0x0;
		SStack_b0._dictionary = 0x0;
		SStack_b0._index = 0;
		SStack_b0._version = 0;
		SStack_b0._currentValue = 0x0;
		if (0x1e < (uint)this.__1__state) {
			return false;
		}
		__this_05 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar34 =  func_0x02600c80(Wardraft_Dev_VoiceDeathSelfTest_<>c__DisplayClass28_0_TypeInfo,method);
			System_Object.ctor(pWVar34);
			ppWVar29 = &this.__8__1;
			*ppWVar29 = pWVar34;
			func_0x026009b8(ppWVar29,pWVar34);
			if ((__this_05 != null) && (__this_05.report != null)) {
				System_Text_StringBuilder.AppendLine(__this_05.report,"2. 3 simulated players (A listener, B victim + real Recorder, C killer)");
				ppWVar32 = &this._gate_5__2;
				*ppWVar32 = Wardraft_Voice_VoiceTransmitGate._Main_k__BackingField;
				func_0x026009b8(ppWVar32);
				pWVar35 = *ppWVar32;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar35,null);
				if (bVar1) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar6 =  UnityEngine_Object.FindObjectOfType<object>(true, Method_UnityEngine_Object_FindObjectOfType<Recorder>__);
					bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
					pWVar35 = 0x0;
					if (bVar1) {
						if (pUVar6 == null) break;
						pWVar35 =  UnityEngine_Component.GetComponent<object>(pUVar6,  Method_UnityEngine_Component_GetComponent<VoiceTransmitGate>__);
					}
					*ppWVar32 = pWVar35;
					func_0x026009b8(ppWVar32);
				}
				pWVar35 = *ppWVar32;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar35,null);
				if (bVar1) {
					if (*ppWVar32 == null) break;
					pPVar8 = (*ppWVar32).recorder;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pPVar8,null);
				}
				else {
					bVar1 = false;
				}
				Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,bVar1,"the scene's Photon Voice Recorder has a VoiceTransmitGate (auto-added)",in_x3);
				pWVar35 = *ppWVar32;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar35,null);
				if (bVar1) {
					return false;
				}
				if (*ppWVar32 != null) {
					pPVar8 = (*ppWVar32).recorder;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pPVar8,null);
					if (bVar1) {
						return false;
					}
					if ((*ppWVar32 != null) && (*ppWVar29 != null)) {
						(*ppWVar29).recorder = (*ppWVar32).recorder;
						func_0x026009b8();
						if ((*ppWVar29 != null) && (pPVar8 = (*ppWVar29).recorder, pPVar8 != null)) {
							this._originalTransmit_5__3 = pPVar8.transmitEnabled;
							__this_04 =  func_0x02600c80(Wardraft_Dev_FakeCombatServer_TypeInfo);
							Wardraft_Dev_FakeCombatServer.ctor(__this_04);
							__this_05.server = __this_04;
							func_0x026009b8(&__this_05.server,__this_04);
							pSVar9 = func_0x02600adc(int___TypeInfo,3);
							System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar9, _Field_<PrivateImplementationDetails>_4636993D3E1DA4E9D6B8F87B79E8F7C6D018580D52661950EABC3845C5897A4D);
							origin_00.z = 5000.0;
							origin_00.x = 5000.0;
							origin_00.y = 300.0;
							pWVar26 = Wardraft_Dev_VoiceDeathSelfTest.MakeWorld(__this_05,"A",1,origin_00,pSVar9,in_x4);
							ppWVar37 = &this._A_5__4;
							*ppWVar37 = pWVar26;
							func_0x026009b8(ppWVar37,pWVar26);
							origin_01.z = 5000.0;
							origin_01.x = 5100.0;
							origin_01.y = 300.0;
							pWVar26 = Wardraft_Dev_VoiceDeathSelfTest.MakeWorld(__this_05,"B",2,origin_01,pSVar9,in_x4);
							ppWVar36 = &this._B_5__5;
							*ppWVar36 = pWVar26;
							func_0x026009b8(ppWVar36);
							origin_02.z = 5000.0;
							origin_02.x = 5200.0;
							origin_02.y = 300.0;
							pWVar26 = Wardraft_Dev_VoiceDeathSelfTest.MakeWorld(__this_05,"C",3,origin_02,pSVar9,in_x4);
							ppWVar27 = &this._C_5__6;
							*ppWVar27 = pWVar26;
							func_0x026009b8(ppWVar27,pWVar26);
							if ((((*ppWVar37 != null) && (*ppWVar36 != null)) && (*ppWVar27 != null)) && (pWVar18 = (*ppWVar27).client, pWVar18 != null)) {
								pWVar23 = (*ppWVar36).client;
								pWVar22 = (*ppWVar37).client;
								pWVar18.Connected = true;
								if ((pWVar23 != null) && (pWVar23.Connected = true, pWVar22 != null)) {
									pWVar22.Connected = true;
									if ((*ppWVar29 != null) && (pPVar8 = (*ppWVar29).recorder, pPVar8 != null))
									{
										Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar8,true);
										if ((*ppWVar36 != null) && (*ppWVar32 != null)) {
											(*ppWVar32).OverrideNetwork = (*ppWVar36).core;
											func_0x026009b8();
											pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
											UnityEngine_WaitForSeconds.ctor(pIVar14,0.3);
											this.__2__current = pIVar14;
											func_0x026009b8(&this.__2__current,pIVar14);
											this.__1__state = 1;
											return true;
										}
									}
								}
							}
						}
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pPVar8 = this.__8__1.recorder, pPVar8 != null)) && (__this_05 != null)) {
				Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,pPVar8.transmitEnabled,"alive: B's mic transmits",in_x3);
				if (((this._A_5__4 != null) && (pSVar12 = this._A_5__4.speakers, pSVar12 != null)) && (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 != null)) {
					bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
					if (bVar1) {
						bVar1 = false;
					}
					else {
						if (((this._C_5__6 == null) || (pSVar12 = this._C_5__6.speakers, pSVar12 == null)) || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2, Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)) break;
						bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
						bVar1 = !bVar1;
					}
					Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,bVar1,"alive: A and C hear B",in_x3);
					pWVar34 = this.__8__1;
					if (pWVar34 != null) {
						pWVar34.offOnDeathFrame = false;
						__this_02 = func_0x02600c80(System_Action<int>_TypeInfo);
						pMVar16 = 0x0;
						System_Action<int>.ctor(__this_02,pWVar34, (longlong) Method_Wardraft_Dev_VoiceDeathSelfTest_<>c__DisplayClass28_0_<PartPlayers>b__0__,null);
						if ((this._B_5__5 != null) && (pWVar2 = this._B_5__5.core, pWVar2 != null)) {
							method_00 = 0x0;
							Wardraft_Combat_CombatNetwork.add_LocalDied(pWVar2,__this_02);
							pWVar26 = this._B_5__5;
							if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_VoiceDeathSelfTest.Kill(pWVar26,3,method_00);
							if ((this._B_5__5 != null) && (pWVar2 = this._B_5__5.core, pWVar2 != null)) {
								Wardraft_Combat_CombatNetwork.remove_LocalDied(pWVar2,__this_02);
								if ((this._B_5__5 != null) && ((pWVar2 = this._B_5__5.core, pWVar2 != 0x0 && (this.__8__1 != null)))) {
									Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05, (bool)(this.__8__1.offOnDeathFrame & pWVar2._LocalDead_k__BackingField),"B dies: transmit OFF in the same frame (death event)",pMVar16);
									if ((this._B_5__5 != null) && ((pSVar12 = this._B_5__5.speakers, pSVar12 != 0x0 && (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item( pSVar12,1,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 != null))))
									{
										bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
										if (bVar1) {
											bVar1 = false;
										}
										else {
											if (((this._B_5__5 == null) || (pSVar12 = this._B_5__5.speakers, pSVar12 == null)) || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,3,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)) break;
											bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
											bVar1 = !bVar1;
										}
										Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,bVar1,"dead B still hears A and C",pMVar16);
										pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
										UnityEngine_WaitForSeconds.ctor(pIVar14,0.2);
										this.__2__current = pIVar14;
										func_0x026009b8(&this.__2__current,pIVar14);
										iVar17 = 2;
										goto code_r0x02b5f294;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			if (((this._A_5__4 == null) || (pSVar3 = this._A_5__4.models, pSVar3 == null)) || (pIVar14 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar3,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar14 == null)) break;
			if (*(char *)((long)&pIVar14[5].monitor + 4) == '\0') {
		code_r0x02b5e1f0:
				bVar1 = false;
			}
			else {
				if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.speakers, pSVar12 == null)) || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)) break;
				bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
				if (!bVar1) goto code_r0x02b5e1f0;
				if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.speakers, pSVar12 == null)) || (pIVar14 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pIVar14 == null)) break;
				bVar1 = *(char *)((long)&pIVar14[2].monitor + 5) != '\0';
			}
			if (__this_05 != null) {
				Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,bVar1,"A: B's speaker muted (backup)",in_x3);
				if (((this._C_5__6 != null) && (pSVar12 = this._C_5__6.speakers, pSVar12 != null)) && (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 != null)) {
					bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
					Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,bVar1,"C: B's speaker muted",in_x3);
					if (((this._A_5__4 != null) && (pSVar12 = this._A_5__4.speakers, pSVar12 != null)) && (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,3,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 != null)) {
						bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
						if (bVar1) {
							bVar1 = false;
						}
						else {
							if (((this._C_5__6 == null) || (pSVar12 = this._C_5__6.speakers, pSVar12 == null)) || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item( pSVar12,1,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)) break;
							bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
							bVar1 = !bVar1;
						}
						Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,bVar1,"living players still hear each other",in_x3);
						if ((this.__8__1 != null) && (pPVar8 = this.__8__1.recorder, pPVar8 != null)) {
							Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar8,true);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar17 = 3;
		code_r0x02b5eb44:
							this.__1__state = iVar17;
							return true;
						}
					}
				}
			}
			break;
		case 3:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar17 = 4;
			goto code_r0x02b5f294;
		case 4:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pPVar8 = this.__8__1.recorder, pPVar8 != null)) && (__this_05 != null)) {
				Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,pPVar8.transmitEnabled == false,"while dead: turned back off if something switches it on",in_x3);
				pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar14,1.0);
				this.__2__current = pIVar14;
				func_0x026009b8(&this.__2__current,pIVar14);
				iVar17 = 5;
				goto code_r0x02b5f294;
			}
			break;
		case 5:
			this.__1__state = -1;
			if ((this.__8__1 == null) || (pPVar8 = this.__8__1.recorder, pPVar8 == null)) break;
			if (pPVar8.transmitEnabled == false) {
				if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.speakers, pSVar12 == null)) || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)) break;
				bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
				if (!bVar1) goto code_r0x02b5e0c4;
				if (((this._C_5__6 == null) || (pSVar12 = this._C_5__6.speakers, pSVar12 == null)) || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)) break;
				bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
			}
			else {
		code_r0x02b5e0c4:
				bVar1 = false;
			}
			if (__this_05 != null) {
				Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,bVar1,"still cut 1.2 s after death",in_x3);
				pSVar9 = func_0x02600adc(int___TypeInfo,4);
				System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar9, _Field_<PrivateImplementationDetails>_CF97ADEEDB59E05BFD73A2B4C2A8885708C4F4F70C84C64B27120E72AB733B72);
				origin.z = 5000.0;
				origin.x = 5300.0;
				origin.y = 300.0;
				pWVar26 = Wardraft_Dev_VoiceDeathSelfTest.MakeWorld(__this_05,"D",4,origin,pSVar9,in_x4);
				this._D_5__7 = pWVar26;
				func_0x026009b8();
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar17 = 6;
				goto code_r0x02b5f294;
			}
			break;
		case 6:
			this.__1__state = -1;
			if ((this._D_5__7 == null) || (pWVar18 = this._D_5__7.client, pWVar18 == null)) break;
			pWVar18.Connected = true;
			plVar7 = (long *)func_0x02600adc(Wardraft_Dev_VoiceDeathSelfTest_World___TypeInfo,3);
			if (plVar7 == (long *)0x0) break;
			pWVar26 = this._A_5__4;
			if ((pWVar26 != null) && (lVar10 = func_0x02600b70(pWVar26,*(undefined8 *)(*plVar7 + 0x40)), lVar10 == 0)) goto code_r0x02b5f3ac;
			if ((int)plVar7[3] != 0) {
				plVar7[4] = (long)pWVar26;
				func_0x026009b8(plVar7 + 4,pWVar26);
				pWVar26 = this._B_5__5;
				if ((pWVar26 != null) && (lVar10 = func_0x02600b70(pWVar26,*(undefined8 *)(*plVar7 + 0x40)), lVar10 == 0)) goto code_r0x02b5f3ac;
				if (1 < *(uint *)(plVar7 + 3)) {
					plVar7[5] = (long)pWVar26;
					func_0x026009b8(plVar7 + 5,pWVar26);
					pWVar26 = this._C_5__6;
					if ((pWVar26 != null) && (lVar10 = func_0x02600b70(pWVar26,*(undefined8 *)(*plVar7 + 0x40)), lVar10 == 0)) goto code_r0x02b5f3ac;
					if (2 < *(uint *)(plVar7 + 3)) {
						plVar7[6] = (long)pWVar26;
						__this_00 = func_0x026009b8(plVar7 + 6,pWVar26);
						if (0 < (int)plVar7[3]) {
							uVar33 = 0;
							uVar19 = plVar7[3] & 0xffffffff;
							do {
								if (uVar19 <= uVar33) goto code_r0x02b5f394;
								if (__this_05 == null) goto code_r0x02b5f374;
								Wardraft_Dev_VoiceDeathSelfTest.MakePlayer(__this_00,plVar7[uVar33 + 4],4, false,in_x4);
								uVar19 = (ulong)*(uint *)(plVar7 + 3);
								uVar33 = uVar33 + 1;
								__this_00 = extraout_x0;
							} while ((long)uVar33 < (long)(int)*(uint *)(plVar7 + 3));
						}
						pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar14,0.3);
						this.__2__current = pIVar14;
						func_0x026009b8(&this.__2__current,pIVar14);
						iVar17 = 7;
						goto code_r0x02b5f294;
					}
				}
			}
			goto code_r0x02b5f394;
		case 7:
			this.__1__state = -1;
			if (((this._D_5__7 != null) && (pSVar3 = this._D_5__7.models, pSVar3 != null)) && (pIVar14 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar3,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar14 != null)) {
				if (*(char *)((long)&pIVar14[5].monitor + 4) == '\0') {
					bVar1 = false;
				}
				else {
					if (((this._D_5__7 == null) || (pSVar12 = this._D_5__7.speakers, pSVar12 == null)) || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)) break;
					bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
				}
				if (__this_05 != null) {
					Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,bVar1,"late joiner D: dead B is muted for them",in_x3);
					if (((this._D_5__7 != null) && (pSVar12 = this._D_5__7.speakers, pSVar12 != null)) && (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,1,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 != null)) {
						bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
						if (bVar1) {
							bVar1 = false;
						}
						else {
							if (((this._D_5__7 == null) || (pSVar12 = this._D_5__7.speakers, pSVar12 == null)) || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item( pSVar12,3,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)) break;
							bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
							bVar1 = !bVar1;
						}
						Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,bVar1,"late joiner D hears the living players",in_x3);
						if (((this._B_5__5 != null) && (pSVar12 = this._B_5__5.speakers, pSVar12 != null)) && (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,4, Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 != null)) {
							bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
							Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,(bool)(~bVar1 & 1),"dead B hears the new player D",in_x3);
							pWVar34 = this.__8__1;
							if (pWVar34 != null) {
								pWVar34.onAfterRespawn = false;
								__this_03 = func_0x02600c80(System_Action_TypeInfo);
								pMVar16 = 0x0;
								System_Action.ctor(__this_03,pWVar34, (longlong) Method_Wardraft_Dev_VoiceDeathSelfTest_<>c__DisplayClass28_0_<PartPlayers>b__1__);
								if ((this._B_5__5 != null) && (pWVar2 = this._B_5__5.core, pWVar2 != null))
								{
									Wardraft_Combat_CombatNetwork.add_LocalRespawned(pWVar2,__this_03);
									if ((this._B_5__5 != null) && (pWVar2 = this._B_5__5.core, pWVar2 != null)) {
										Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar2,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
										if ((this._B_5__5 != null) && (pWVar2 = this._B_5__5.core, pWVar2 != null)) {
											Wardraft_Combat_CombatNetwork.remove_LocalRespawned(pWVar2,__this_03);
											if (this.__8__1 != null) {
												Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,this.__8__1.onAfterRespawn,"B respawns: transmit ON in the same frame (respawn event)", pMVar16);
												pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
												UnityEngine_WaitForSeconds.ctor(pIVar14,0.2);
												this.__2__current = pIVar14;
												func_0x026009b8(&this.__2__current,pIVar14);
												iVar17 = 8;
												goto code_r0x02b5f294;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			break;
		case 8:
			this.__1__state = -1;
			if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.speakers, pSVar12 == null)) || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)) break;
			bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
			if (bVar1) {
		code_r0x02b5dd0c:
				bVar1 = false;
			}
			else {
				if (((this._C_5__6 == null) || (pSVar12 = this._C_5__6.speakers, pSVar12 == null)) || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)) break;
				bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
				if (bVar1) goto code_r0x02b5dd0c;
				if (((this._D_5__7 == null) || (pSVar12 = this._D_5__7.speakers, pSVar12 == null)) || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)) break;
				bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
				bVar1 = !bVar1;
			}
			if (__this_05 != null) {
				pSVar11 = "after respawn A, C and D hear B again";
				Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,bVar1,"after respawn A, C and D hear B again",in_x3);
				pWVar26 = this._B_5__5;
				if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_VoiceDeathSelfTest.Kill(pWVar26,1,pSVar11);
				if ((this.__8__1 != null) && (pPVar8 = this.__8__1.recorder, pPVar8 != null)) {
					Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,pPVar8.transmitEnabled == false,"dies again right after respawn: transmit off",in_x3);
					pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar14,0.2);
					this.__2__current = pIVar14;
					func_0x026009b8(&this.__2__current,pIVar14);
					iVar17 = 9;
					goto code_r0x02b5f294;
				}
			}
			break;
		case 9:
			this.__1__state = -1;
			if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.speakers, pSVar12 == null)) || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)) break;
			bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
			if (bVar1) {
				if (((this._C_5__6 == null) || (pSVar12 = this._C_5__6.speakers, pSVar12 == null)) || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)) break;
				bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
				if (!bVar1) goto code_r0x02b5e16c;
				if (((this._D_5__7 == null) || (pSVar12 = this._D_5__7.speakers, pSVar12 == null)) || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)) break;
				bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
			}
			else {
		code_r0x02b5e16c:
				bVar1 = false;
			}
			if (__this_05 != null) {
				Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,bVar1,"...and muted for everybody again",in_x3);
				if ((this._B_5__5 != null) && (pWVar2 = this._B_5__5.core, pWVar2 != null)) {
					Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar2,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
					pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar14,0.2);
					this.__2__current = pIVar14;
					func_0x026009b8(&this.__2__current,pIVar14);
					iVar17 = 10;
					goto code_r0x02b5f294;
				}
			}
			break;
		case 10:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pPVar8 = this.__8__1.recorder, pPVar8 != null)) {
				bVar1 = false;
				if (pPVar8.transmitEnabled != false) {
					if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.speakers, pSVar12 == null)) || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)) break;
					bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
					bVar1 = !bVar1;
				}
				if (__this_05 != null) {
					Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,bVar1,"second respawn: back on",in_x3);
					if ((this.__8__1 != null) && (pPVar8 = this.__8__1.recorder, pPVar8 != null)) {
						Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar8,false);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar17 = 0xb;
						goto code_r0x02b5f294;
					}
				}
			}
			break;
		case 0xb:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar17 = 0xc;
			goto code_r0x02b5f294;
		case 0xc:
			this.__1__state = -1;
			pWVar26 = this._B_5__5;
			if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_VoiceDeathSelfTest.Kill(pWVar26,3,in_x2);
			pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar14,0.2);
			this.__2__current = pIVar14;
			func_0x026009b8(&this.__2__current,pIVar14);
			iVar17 = 0xd;
			goto code_r0x02b5f294;
		case 0xd:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pPVar8 = this.__8__1.recorder, pPVar8 != null)) && (__this_05 != null)) {
				Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,pPVar8.transmitEnabled == false,"muted mic + death: off",in_x3);
				if ((this._B_5__5 != null) && (pWVar2 = this._B_5__5.core, pWVar2 != null)) {
					Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar2,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar17 = 0xe;
					goto code_r0x02b5f294;
				}
			}
			break;
		case 0xe:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar17 = 0xf;
			goto code_r0x02b5f294;
		case 0xf:
			this.__1__state = -1;
			if (((this.__8__1 == null) || (pPVar8 = this.__8__1.recorder, pPVar8 == null)) || (__this_05 == null)) break;
			Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,pPVar8.transmitEnabled == false,"muted mic: respawn does NOT force it on (previous state restored)",in_x3);
			if ((this.__8__1 == null) || (pPVar8 = this.__8__1.recorder, pPVar8 == null)) break;
			Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar8,true);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar17 = 0x10;
			goto code_r0x02b5eb44;
		case 0x10:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar17 = 0x11;
			goto code_r0x02b5f294;
		case 0x11:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pPVar8 = this.__8__1.recorder, pPVar8 != null)) && (__this_05 != null)) {
				Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,pPVar8.transmitEnabled,"unmuting after respawn works",in_x3);
				if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this._oldExcluded_5__8 = Wardraft_Combat_PlayerCombatState.ExcludedActor;
				func_0x026009b8();
				if ((Wardraft_Dev_VoiceDeathSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar28 = Wardraft_Dev_VoiceDeathSelfTest_<>c.__9__28_2;
				if (pSVar28 == null) {
					if ((Wardraft_Dev_VoiceDeathSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar31 = Wardraft_Dev_VoiceDeathSelfTest_<>c.__9;
					pSVar28 = func_0x02600c80(System_Func<int,_bool>_TypeInfo);
					System_Func<int,_bool>.ctor(pSVar28,pWVar31, (longlong)Method_Wardraft_Dev_VoiceDeathSelfTest_<>c_<PartPlayers>b__28_2__, 0x0);
					ppSVar4 = &Wardraft_Dev_VoiceDeathSelfTest_<>c.__9__28_2;
					*ppSVar4 = pSVar28;
					func_0x026009b8(ppSVar4,pSVar28);
				}
				if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_PlayerCombatState.ExcludedActor = pSVar28;
				func_0x026009b8(Wardraft_Combat_PlayerCombatState_TypeInfo.static_fields,pSVar28);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar17 = 0x12;
				goto code_r0x02b5f294;
			}
			break;
		case 0x12:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar17 = 0x13;
			goto code_r0x02b5f294;
		case 0x13:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar17 = 0x14;
			goto code_r0x02b5f294;
		case 0x14:
			this.__1__state = -1;
			if ((this._A_5__4 == null) || (pSVar3 = this._A_5__4.models, pSVar3 == null)) break;
			pWVar20 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar3,3,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__);
			if ((this._A_5__4 == null) || ((pSVar12 = this._A_5__4.speakers, pSVar12 == 0x0 || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,3,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)))) break;
			bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
			if (bVar1) {
				if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.speakers, pSVar12 == null)) || (pIVar14 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,3,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pIVar14 == null)) break;
				if (*(char *)&pIVar14[5].monitor == '\0') goto code_r0x02b5e288;
				if (((this._B_5__5 == null) || (pSVar12 = this._B_5__5.speakers, pSVar12 == null)) || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,3,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)) break;
				bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
			}
			else {
		code_r0x02b5e288:
				bVar1 = false;
			}
			if (__this_05 == null) break;
			Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,bVar1,"(S4d) an excluded player's voice is muted on every honest machine",in_x3);
			if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.speakers, pSVar12 == null)) || (pIVar14 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pIVar14 == null)) break;
			if (*(char *)&pIVar14[5].monitor == '\0') {
				if (((this._B_5__5 == null) || (pSVar12 = this._B_5__5.speakers, pSVar12 == null)) || (pIVar14 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,1,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pIVar14 == null)) break;
				if (*(char *)&pIVar14[5].monitor != '\0') goto code_r0x02b5e304;
				if (((this._B_5__5 == null) || (pSVar12 = this._B_5__5.speakers, pSVar12 == null)) || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,1,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)) break;
				bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
				if (bVar1) {
					bVar1 = false;
				}
				else {
					if (((this._A_5__4 == null) || (pSVar3 = this._A_5__4.models, pSVar3 == null)) || (pIVar14 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar3,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar14 == null)) break;
					if (*(char *)((long)&pIVar14[5].monitor + 4) == '\0') {
						if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.speakers, pSVar12 == null)) || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2, Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)) break;
						bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
						bVar1 = !bVar1;
					}
					else {
						bVar1 = true;
					}
				}
			}
			else {
		code_r0x02b5e304:
				bVar1 = false;
			}
			args = func_0x02600adc(object___TypeInfo,6);
			if (((this._A_5__4 != null) && (pSVar12 = this._A_5__4.speakers, pSVar12 != null)) && (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 != null)) {
				SStack_e0._dictionary._0_1_ = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
				pIVar14 = func_0x02600b74(bool_TypeInfo,&SStack_e0);
				if (args != null) {
					if ((pIVar14 != null) && (lVar10 = func_0x02600b70(pIVar14,(((args.obj).klass)._1).element_class), lVar10 == 0))
					{
		code_r0x02b5f3ac:
						uVar15 = func_0x02600cac();
						FUN_02600b5c(uVar15,0);
					}
					if ((int)args.Length == 0) {
		code_r0x02b5f394:
						ThrowIndexOutOfRangeException();
					}
					args[0] = pIVar14;
					func_0x026009b8(args.m_Items,pIVar14);
					if (((this._A_5__4 != null) && (pSVar12 = this._A_5__4.speakers, pSVar12 != null)) && (pIVar14 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pIVar14 != null)) {
						auStack_b4[0] = *(undefined1 *)&pIVar14[5].monitor;
						pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_b4);
						if ((pIVar14 != null) && (lVar10 = func_0x02600b70(pIVar14,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02b5f3ac;
						if ((uint)args.Length < 2) goto code_r0x02b5f394;
						args[1] = pIVar14;
						func_0x026009b8(args.m_Items + 1,pIVar14);
						if (((this._A_5__4 != null) && (pSVar3 = this._A_5__4.models, pSVar3 != null)) && (pIVar14 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar3,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar14 != null)) {
							auStack_b8[0] = *(undefined1 *)((long)&pIVar14[5].monitor + 4);
							pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_b8);
							if ((pIVar14 != null) && (lVar10 = func_0x02600b70(pIVar14,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02b5f3ac;
							if ((uint)args.Length < 3) goto code_r0x02b5f394;
							args[2] = pIVar14;
							func_0x026009b8(args.m_Items + 2,pIVar14);
							if (((this._B_5__5 != null) && (pSVar12 = this._B_5__5.speakers, pSVar12 != null)) && (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item( pSVar12,1,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 != null)) {
								auStack_bc[0] = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
								pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_bc);
								if ((pIVar14 != null) && (lVar10 = func_0x02600b70(pIVar14,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02b5f3ac;
								if ((uint)args.Length < 4) goto code_r0x02b5f394;
								args[3] = pIVar14;
								func_0x026009b8(args.m_Items + 3,pIVar14);
								if (((this._B_5__5 != null) && (pSVar12 = this._B_5__5.speakers, pSVar12 != null)) && (pIVar14 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,1,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pIVar14 != null)) {
									auStack_c0[0] = *(undefined1 *)&pIVar14[5].monitor;
									pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_c0);
									if ((pIVar14 != null) && (lVar10 = func_0x02600b70(pIVar14,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02b5f3ac;
									if ((uint)args.Length < 5) goto code_r0x02b5f394;
									args[4] = pIVar14;
									func_0x026009b8(args.m_Items + 4,pIVar14);
									if (((this._B_5__5 != null) && (pSVar3 = this._B_5__5.models, pSVar3 != null)) && (pIVar14 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar3,1,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar14 != null)) {
										auStack_c4[0] = *(undefined1 *)((long)&pIVar14[5].monitor + 4);
										pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_c4);
										if ((pIVar14 != null) && (lVar10 = func_0x02600b70(pIVar14,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02b5f3ac;
										if ((uint)args.Length < 6) goto code_r0x02b5f394;
										args[5] = pIVar14;
										func_0x026009b8(args.m_Items + 5,pIVar14);
										pSVar11 = System_String.Format("(S4d) everybody else is still heard (A hears B: muted {0} ex {1} dead {2}; B hears A: muted {3} ex {4} dead {5})",args);
										if ((__this_05 != null) && (Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,bVar1,pSVar11,in_x3), pWVar20 != null)) {
											if ((pWVar20.excluded == false) || (bVar1 = Wardraft_Combat_PlayerCombatState.get_ModelShown(pWVar20), bVar1)) {
												bVar1 = false;
											}
											else if (pWVar20.gearMode == 2) {
												x = pWVar20.hitboxes;
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar1 = UnityEngine_Object.op_Equality(x,null);
												if (bVar1) {
													bVar1 = true;
												}
												else {
													if (pWVar20.hitboxes == null) break;
													bVar1 = pWVar20.hitboxes._Enabled_k__BackingField == false;
												}
											}
											else {
												bVar1 = false;
											}
											if (__this_05 != null) {
												Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,bVar1,"(S4d) the excluded player's model + all gear hidden, hitboxes off (ModelShown false)",in_x3);
												if (((this._C_5__6 != null) && (pSVar3 = this._C_5__6.models, pSVar3 != null)) && (pIVar14 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar3,3,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar14 != null)) {
													pSVar11 = "(S4d) never the local player itself (C on its own machine)";
													Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,*(char *)&pIVar14[7].klass == '\0', "(S4d) never the local player itself (C on its own machine)",in_x3);
													pSVar28 = this._oldExcluded_5__8;
													if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													Wardraft_Combat_PlayerCombatState.ExcludedActor = pSVar28;
													func_0x026009b8(Wardraft_Combat_PlayerCombatState_TypeInfo.static_fields, pSVar28);
													pWVar26 = this._B_5__5;
													if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													Wardraft_Dev_VoiceDeathSelfTest.Kill(pWVar26,3,pSVar11);
													pIVar14 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
													UnityEngine_WaitForSeconds.ctor(pIVar14,0.2);
													this.__2__current = pIVar14;
													func_0x026009b8(&this.__2__current,pIVar14);
													iVar17 = 0x15;
													goto code_r0x02b5f294;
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
			break;
		case 0x15:
			this.__1__state = -1;
			if (__this_05 != null) {
				this._errBefore_5__9 = __this_05.errors;
				if ((this._A_5__4 != null) && (pSVar5 = this._A_5__4.roots, pSVar5 != null)) {
					pUVar6 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar5,2,  Method_System_Collections_Generic_Dictionary<int,_GameObject>_get_Item__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					UnityEngine_Object.Destroy(pUVar6);
					pWVar26 = this._D_5__7;
					if ((pWVar26 != null) && (pWVar26.client != null)) {
						pWVar26.client.Connected = false;
						if (pWVar26.roots != null) {
							pUVar6 =  System_Collections_Generic_Dictionary<int,_object>.get_Item( pWVar26.roots,1,  Method_System_Collections_Generic_Dictionary<int,_GameObject>_get_Item__);
							UnityEngine_Object.Destroy(pUVar6);
							if ((this._D_5__7 != null) && (pSVar5 = this._D_5__7.roots, pSVar5 != null)) {
								pUVar6 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar5,2,  Method_System_Collections_Generic_Dictionary<int,_GameObject>_get_Item__);
								UnityEngine_Object.Destroy(pUVar6);
								if ((this._D_5__7 != null) && (pSVar5 = this._D_5__7.roots, pSVar5 != null)) {
									pUVar6 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar5,3, Method_System_Collections_Generic_Dictionary<int,_GameObject>_get_Item__);
									UnityEngine_Object.Destroy(pUVar6);
									if ((this._D_5__7 != null) && (pSVar5 = this._D_5__7.roots, pSVar5 != null)) {
										pUVar6 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar5,4, Method_System_Collections_Generic_Dictionary<int,_GameObject>_get_Item__);
										UnityEngine_Object.Destroy(pUVar6);
										pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
										UnityEngine_WaitForSeconds.ctor(pIVar14,0.2);
										this.__2__current = pIVar14;
										func_0x026009b8(&this.__2__current,pIVar14);
										iVar17 = 0x16;
										goto code_r0x02b5f294;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 0x16:
			this.__1__state = -1;
			if (__this_05 != null) {
				Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,__this_05.errors == this._errBefore_5__9,"players leaving while someone is dead: no errors",in_x3);
				if (((this._C_5__6 != null) && (pSVar12 = this._C_5__6.speakers, pSVar12 != null)) && (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 != null)) {
					bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
					if (bVar1) {
						if ((this.__8__1 == null) || (pPVar8 = this.__8__1.recorder, pPVar8 == null)) break;
						bVar1 = pPVar8.transmitEnabled == false;
					}
					else {
						bVar1 = false;
					}
					Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,bVar1,"the others are unaffected (C still has B muted)",in_x3);
					if ((this._B_5__5 != null) && (pWVar2 = this._B_5__5.core, pWVar2 != null)) {
						Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar2,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
						pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar14,0.2);
						this.__2__current = pIVar14;
						func_0x026009b8(&this.__2__current,pIVar14);
						iVar17 = 0x17;
						goto code_r0x02b5f294;
					}
				}
			}
			break;
		case 0x17:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pPVar8 = this.__8__1.recorder, pPVar8 != null)) {
				bVar1 = false;
				if (pPVar8.transmitEnabled != false) {
					if (((this._C_5__6 == null) || (pSVar12 = this._C_5__6.speakers, pSVar12 == null)) || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)) break;
					bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
					bVar1 = !bVar1;
				}
				if (__this_05 != null) {
					pSVar11 = "respawn after others left: back on";
					Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,bVar1,"respawn after others left: back on",in_x3);
					pWVar26 = this._B_5__5;
					if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_VoiceDeathSelfTest.Kill(pWVar26,3,pSVar11);
					pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar14,0.3);
					this.__2__current = pIVar14;
					func_0x026009b8(&this.__2__current,pIVar14);
					iVar17 = 0x18;
					goto code_r0x02b5f294;
				}
			}
			break;
		case 0x18:
			this.__1__state = -1;
			if ((this._C_5__6 != null) && (pSVar3 = this._C_5__6.models, pSVar3 != null)) {
				pWVar20 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar3,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__);
				ppWVar25 = &this._bOnC_5__10;
				*ppWVar25 = pWVar20;
				func_0x026009b8(ppWVar25,pWVar20);
				if (*ppWVar25 != null) {
					pWVar30 = (*ppWVar25).corpse;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pWVar30,null);
					if (bVar1) {
						if ((*ppWVar25 == null) || (pWVar30 = (*ppWVar25).corpse, pWVar30 == null)) break;
						bVar1 = pWVar30.active != false;
					}
					else {
						bVar1 = false;
					}
					this._corpseBefore_5__11 = bVar1;
					if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					this._oldEx_5__12 = Wardraft_Combat_PlayerCombatState.ExcludedActor;
					func_0x026009b8();
					if ((Wardraft_Dev_VoiceDeathSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar28 = Wardraft_Dev_VoiceDeathSelfTest_<>c.__9__28_3;
					if (pSVar28 == null) {
						if ((Wardraft_Dev_VoiceDeathSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar31 = Wardraft_Dev_VoiceDeathSelfTest_<>c.__9;
						pSVar28 = func_0x02600c80(System_Func<int,_bool>_TypeInfo);
						System_Func<int,_bool>.ctor(pSVar28,pWVar31, (longlong)Method_Wardraft_Dev_VoiceDeathSelfTest_<>c_<PartPlayers>b__28_3__, 0x0);
						ppSVar4 = &Wardraft_Dev_VoiceDeathSelfTest_<>c.__9__28_3;
						*ppSVar4 = pSVar28;
						func_0x026009b8(ppSVar4,pSVar28);
					}
					if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_PlayerCombatState.ExcludedActor = pSVar28;
					func_0x026009b8(Wardraft_Combat_PlayerCombatState_TypeInfo.static_fields,pSVar28);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar17 = 0x19;
					goto code_r0x02b5f294;
				}
			}
			break;
		case 0x19:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar17 = 0x1a;
		code_r0x02b5f294:
			this.__1__state = iVar17;
			return true;
		case 0x1a:
			this.__1__state = -1;
			if (this._corpseBefore_5__11 == false) {
		code_r0x02b5e788:
				bVar1 = false;
			}
			else {
				pWVar20 = this._bOnC_5__10;
				if (pWVar20 == null) break;
				if (pWVar20.excluded == false) goto code_r0x02b5e788;
				if (pWVar20.corpse == null) break;
				if (pWVar20.corpse.active == false) {
					if (((this._C_5__6 == null) || (pSVar12 = this._C_5__6.speakers, pSVar12 == null)) || (pWVar13 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_get_Item__), pWVar13 == null)) break;
					bVar1 = Wardraft_Voice_VoiceSpeakerSetup.get_IsMuted(pWVar13);
				}
				else {
					bVar1 = false;
				}
			}
			if (__this_05 != null) {
				Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,bVar1,"(S4d) a player banned while dead: corpse hidden, voice muted",in_x3);
				pSVar28 = this._oldEx_5__12;
				if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_PlayerCombatState.ExcludedActor = pSVar28;
				func_0x026009b8(Wardraft_Combat_PlayerCombatState_TypeInfo.static_fields,pSVar28);
				if ((this._B_5__5 != null) && (pWVar2 = this._B_5__5.core, pWVar2 != null)) {
					Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar2,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
					pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar14,0.2);
					this.__2__current = pIVar14;
					func_0x026009b8(&this.__2__current,pIVar14);
					iVar17 = 0x1b;
					goto code_r0x02b5f294;
				}
			}
			break;
		case 0x1b:
			this.__1__state = -1;
			pWVar2 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			Wardraft_Combat_CombatNetwork.ctor(pWVar2,0x0,"VoiceTest-Offline");
			ppWVar24 = &this._offline_5__13;
			*ppWVar24 = pWVar2;
			func_0x026009b8(ppWVar24,pWVar2);
			if (this._gate_5__2 != null) {
				this._gate_5__2.OverrideNetwork = *ppWVar24;
				func_0x026009b8();
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar17 = 0x1c;
				goto code_r0x02b5f294;
			}
			break;
		case 0x1c:
			this.__1__state = -1;
			if (__this_05 != null) {
				this._errBefore_5__9 = __this_05.errors;
				if (this._offline_5__13 != null) {
					Wardraft_Combat_CombatNetwork.DebugDamageLocal(this._offline_5__13,100);
					if (this._offline_5__13 != null) {
						if (this._offline_5__13._LocalDead_k__BackingField == false) {
							bVar1 = false;
						}
						else {
							if ((this.__8__1 == null) || (pPVar8 = this.__8__1.recorder, pPVar8 == null)) break;
							bVar1 = pPVar8.transmitEnabled == false;
						}
						Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,bVar1,"offline death: transmit off",in_x3);
						if (this._offline_5__13 != null) {
							Wardraft_Combat_CombatNetwork.LocalRespawn(this._offline_5__13,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
							if ((this.__8__1 != null) && (pPVar8 = this.__8__1.recorder, pPVar8 != null)) {
								Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,pPVar8.transmitEnabled,"offline respawn: back on",in_x3);
								Wardraft_Dev_VoiceDeathSelfTest.Check(__this_05,__this_05.errors == this._errBefore_5__9, "offline: no errors",in_x3);
								if (this._gate_5__2 != null) {
									ppWVar24 = &this._gate_5__2.OverrideNetwork;
									*ppWVar24 = 0x0;
									func_0x026009b8(ppWVar24,0);
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar17 = 0x1d;
									goto code_r0x02b5f294;
								}
							}
						}
					}
				}
			}
			break;
		case 0x1d:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pPVar8 = this.__8__1.recorder, pPVar8 != null)) {
				Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar8,this._originalTransmit_5__3);
				if ((this._gate_5__2 != null) && ((Wardraft_Voice_VoiceTransmitGate.Refresh(this._gate_5__2), __this_05 != 0x0 && (__this_05.worlds != null)))) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_e0, __this_05.worlds,  Method_System_Collections_Generic_List<VoiceDeathSelfTest_World>_GetEnumerator__);
					SStack_90._list =  CONCAT71(SStack_e0._dictionary._1_7_,SStack_e0._dictionary._0_1_);
					SStack_90._index = SStack_e0._index;
					SStack_90._version = SStack_e0._version;
					SStack_90._current = SStack_e0._currentValue;
					while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<VoiceDeathSelfTest_World>_MoveNext__), bVar1) {
						__this_01 = System_Collections_Generic_Dictionary<int,_object>.get_Values( (((long)SStack_90._current + 0x48)).klass,  Method_System_Collections_Generic_Dictionary<int,_GameObject>_get_Values__);
						System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_e0,__this_01,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_GameObject>_GetEnumerator__);
						SStack_b0._dictionary =  CONCAT71(SStack_e0._dictionary._1_7_,SStack_e0._dictionary._0_1_);
						SStack_b0._index = SStack_e0._index;
						SStack_b0._version = SStack_e0._version;
						SStack_b0._currentValue = SStack_e0._currentValue;
						while (bVar1 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_GameObject>_MoveNext__), pIVar14 = SStack_b0._currentValue, bVar1) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(pIVar14,null);
							if (bVar1) {
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.Destroy(pIVar14);
							}
						}
						System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_GameObject>_Dispose__);
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<VoiceDeathSelfTest_World>_Dispose__);
					pSVar21 = __this_05.worlds;
					if (pSVar21 != null) {
						iVar17 = pSVar21._size;
						pSVar21._size = 0;
						pSVar21._version = pSVar21._version + 1;
						if (0 < iVar17) {
							System_Array.Clear(pSVar21._items,0,iVar17);
						}
						__this_05.server = 0x0;
						func_0x026009b8(&__this_05.server,0);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar17 = 0x1e;
						goto code_r0x02b5f294;
					}
				}
			}
			break;
		case 0x1e:
			this.__1__state = -1;
			return false;
		}
		code_r0x02b5f374:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_VoiceDeathSelfTest_<PartPlayers>d__28_System_Collections_IEnumerator_Reset__);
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
private sealed class VoiceDeathSelfTest.<Test>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1534
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public VoiceDeathSelfTest <>4__this; // 0x20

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
		bool bVar2;
		System_Text_StringBuilder_o *pSVar3;
		UnityEngine_Application_LogCallback_o *pUVar4;
		System_Collections_IEnumerator_o *pSVar5;
		Il2CppObject *pIVar6;
		System_String_o *pSVar7;
		Wardraft_Dev_VoiceDeathSelfTest_c *pWVar8;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Wardraft_Dev_VoiceDeathSelfTest_StaticFields *pWVar9;
		Wardraft_Combat_CombatNetwork_StaticFields *pWVar10;
		Wardraft_Dev_VoiceDeathSelfTest_o *__this_00;
		int iStack_28;
		int iStack_24;

		__this_00 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			pUVar4 =  func_0x02600c80(UnityEngine_Application_LogCallback_TypeInfo,method);
			method_02 = 0x0;
			UnityEngine_Application_LogCallback.ctor(pUVar4,__this_00, (longlong)Method_Wardraft_Dev_VoiceDeathSelfTest_OnLog__);
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Application.remove_logMessageReceived(pUVar4);
			if (__this_00 != null) {
				iVar1 = __this_00.errors;
				iStack_24 = iVar1;
				pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_24);
				pSVar7 = System_String.Format("no errors / exceptions logged during the test ({0})",pIVar6);
				Wardraft_Dev_VoiceDeathSelfTest.Check(__this_00,iVar1 == 0,pSVar7,method_02);
				pSVar3 = __this_00.report;
				pSVar7 = "ALL PASSED";
				if (__this_00.failures != 0) {
					iStack_28 = __this_00.failures;
					pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_28);
					pSVar7 = System_String.Format("{0} FAILED",pIVar6);
				}
				if (pSVar3 != null) {
					System_Text_StringBuilder.AppendLine(pSVar3,pSVar7);
					pSVar3 = __this_00.report;
					if (pSVar3 != null) {
						pSVar7 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_VoiceDeathSelfTest_TypeInfo);
						}
						if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_VoiceDeathSelfTest._LastReport_k__BackingField = pSVar7;
						func_0x026009b8(Wardraft_Dev_VoiceDeathSelfTest_TypeInfo.static_fields,pSVar7);
						iVar1 = __this_00.failures;
						if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar8 = Wardraft_Dev_VoiceDeathSelfTest_TypeInfo;
						Wardraft_Dev_VoiceDeathSelfTest._Failures_k__BackingField = iVar1;
						if ((pWVar8._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar8 = Wardraft_Dev_VoiceDeathSelfTest_TypeInfo;
						}
						pSVar7 = pWVar8.static_fields._LastReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar7);
						bVar2 = Wardraft_Dev_VoiceDeathSelfTest.keepSanity;
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_CombatNetwork.HitSanityChecks = bVar2;
						if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_VoiceDeathSelfTest_TypeInfo);
						}
						Wardraft_Dev_VoiceDeathSelfTest._Running_k__BackingField = false;
						return false;
					}
				}
			}
		LAB_02b5f970:
			ThrowNullReferenceException();
		}
		if (this.__1__state == 0) {
			this.__1__state = -1;
			if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_Dev_VoiceDeathSelfTest_TypeInfo.static_fields;
			pWVar9._Running_k__BackingField = true;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar9 = Wardraft_Dev_VoiceDeathSelfTest_TypeInfo.static_fields;
			}
			pWVar10 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
			pWVar9.keepSanity = pWVar10.HitSanityChecks;
			pWVar10.HitSanityChecks = false;
			if (__this_00 == null) goto LAB_02b5f970;
			__this_00.failures = 0;
			__this_00.errors = 0;
			pSVar3 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar3,"=== Voice death self-test (dead players can't talk) ===\n");
			__this_00.report = pSVar3;
			func_0x026009b8(&__this_00.report,pSVar3);
			pUVar4 =  func_0x02600c80(UnityEngine_Application_LogCallback_TypeInfo);
			UnityEngine_Application_LogCallback.ctor(pUVar4,__this_00, (longlong)Method_Wardraft_Dev_VoiceDeathSelfTest_OnLog__);
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Application.add_logMessageReceived(pUVar4);
			Wardraft_Dev_VoiceDeathSelfTest.PartLogic(__this_00,method_00);
			pSVar5 = Wardraft_Dev_VoiceDeathSelfTest.PartPlayers(__this_00,method_01);
			this.__2__current = pSVar5;
			func_0x026009b8(&this.__2__current,pSVar5);
			bVar2 = true;
			this.__1__state = 1;
		}
		else {
			bVar2 = false;
		}
		return bVar2;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_VoiceDeathSelfTest_<Test>d__26_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class VoiceDeathSelfTest : MonoBehaviour // TypeDefIndex: 1535
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	private static bool keepSanity; // 0x9
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder report; // 0x20
	private int failures; // 0x28
	private int errors; // 0x2C
	private FakeCombatServer server; // 0x30
	private readonly List<VoiceDeathSelfTest.World> worlds; // 0x38

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_VoiceDeathSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_VoiceDeathSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_VoiceDeathSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_VoiceDeathSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_VoiceDeathSelfTest_TypeInfo.static_fields;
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

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_VoiceDeathSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_VoiceDeathSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_VoiceDeathSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_VoiceDeathSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_VoiceDeathSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_VoiceDeathSelfTest._Failures_k__BackingField = value;
		return;
	}

	[ContextMenu("Run Test")]
	public void Run()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;

		if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_VoiceDeathSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_VoiceDeathSelfTest.Test(this,method);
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

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_VoiceDeathSelfTest_StaticFields *pWVar6;
		System_Text_StringBuilder_o *pSVar7;

		ppSVar2 = &"  PASS  ";
		if (!ok) {
			ppSVar2 = &"  FAIL  ";
		}
		pSVar7 = this.report;
		pSVar5 = System_String.Concat(*ppSVar2,what);
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar5);
			if (!ok) {
				this.failures = this.failures + 1;
			}
			pSVar7 = this.report;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_VoiceDeathSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_VoiceDeathSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_VoiceDeathSelfTest_TypeInfo.static_fields;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pWVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar3 = '\x01';
						bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar4) {
							*puVar1 = *puVar1 | 1L << ((ulong)pWVar6 >> 0xc & 0x3f);
							cVar3 = ExclusiveMonitorsStatus();
						}
					} while (cVar3 != '\0');
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnLog(string msg, string stack, LogType type)
	{
		if ((type | 4U) == 4) {
			this.errors = this.errors + 1;
		}
		return;
	}

	private void Update()
	{
		bool bVar1;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		if (this.server != null) {
			Wardraft_Dev_FakeCombatServer.Pump(this.server);
		}
		if (this.worlds != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,this.worlds,  Method_System_Collections_Generic_List<VoiceDeathSelfTest_World>_GetEnumerator__);
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<VoiceDeathSelfTest_World>_MoveNext__);
				if (!bVar1) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<VoiceDeathSelfTest_World>_Dispose__);
					return;
				}
				if (SStack_38._current == null) break;
				Wardraft_Combat_CombatNetwork.Tick(SStack_38._current[3].klass);
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private void MakePlayer(VoiceDeathSelfTest.World w, int actor, bool local)
	{
		uint uVar1;
		Il2CppType *handle;
		bool bVar2;
		UnityEngine_GameObject_o *pUVar3;
		Il2CppObject *pIVar4;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Object_o *obj;
		UnityEngine_Transform_o *pUVar6;
		System_Object_array *pSVar7;
		System_Type_o *pSVar8;
		Il2CppClass *parent;
		void *pvVar9;
		Il2CppClass *pIVar10;
		System_Reflection_FieldInfo_o *__this_01;
		Il2CppObject *value;
		Wardraft_Combat_PlayerCombatState_o *__this_02;
		UnityEngine_AudioSource_o *__this_03;
		ulong uVar11;
		System_Collections_Generic_Dictionary_int__VoiceSpeakerSetup__o *__this_04;
		System_String_o *pSVar12;
		UnityEngine_Object_o *x;
		ulong uVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_GameObject_o *pUStack_80;
		UnityEngine_Object_o *pUStack_78;
		int iStack_64;

		pUStack_80 = 0x0;
		pUStack_78 = 0x0;
		pUVar3 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
		if (w != null) {
			pSVar12 = w.name;
			iStack_64 = actor;
			pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_64);
			pSVar12 = System_String.Format("__VoiceTest_{0}_P{1}",pSVar12,pIVar4);
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,pSVar12);
			pUStack_80 = __this_00;
			func_0x026009b8(&pUStack_80,__this_00);
			if ((pUStack_80 != null) && (pUVar5 = UnityEngine_GameObject.get_transform(pUStack_80), pUVar5 != null)) {
				UVar14.z = (w.origin).z + 0.0;
				UVar14.y = (w.origin).y + 0.0;
				UVar14.x = (float)actor * 3.0 + (w.origin).x;
				UnityEngine_Transform.set_position(pUVar5,UVar14);
				obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(obj,"holder");
				if (obj != null) {
					UnityEngine_GameObject.SetActive(obj,false);
					pUVar5 = UnityEngine_GameObject.get_transform(obj);
					if ((((pUStack_80 != null) && (pUVar6 = UnityEngine_GameObject.get_transform(pUStack_80), pUVar5 != null)) && (UnityEngine_Transform.SetParent(pUVar5,pUVar6,false), pUVar3 != null)) && (pUVar5 = UnityEngine_GameObject.get_transform(pUVar3), pUVar5 != null)) {
						pUVar5 = UnityEngine_Transform.Find(pUVar5,"PlayerModel");
						if (pUVar5 != null) {
							pUVar3 = UnityEngine_Component.get_gameObject(pUVar5);
							pUVar5 = UnityEngine_GameObject.get_transform(obj);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							pUStack_78 =  UnityEngine_Object.Instantiate<object>(pUVar3,pUVar5,  Method_UnityEngine_Object_Instantiate<GameObject>__);
							func_0x026009b8(&pUStack_78,pUStack_78);
							if (pUStack_78 != null) {
								UnityEngine_Object.set_name(pUStack_78,"PlayerModel");
								if ((pUStack_78 != null) && (pSVar7 = UnityEngine_GameObject.GetComponents<object>(pUStack_78,  Method_UnityEngine_GameObject_GetComponents<MonoBehaviour>__), pSVar7 != null)) {
									if (0 < (int)pSVar7.Length) {
										uVar13 = 0;
										uVar11 = pSVar7.Length & 0xffffffff;
										do {
											x = pSVar7[uVar13];
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar2 = UnityEngine_Object.op_Inequality(x,null);
											if (bVar2) {
												if ((x == null) || (pSVar8 = System_Object.GetType(x), pSVar8 == null)) goto LAB_02b5be30;
												pSVar12 =  (*(pSVar8.klass.vtable)._7_unknown.methodPtr) (pSVar8,(pSVar8.klass.vtable)._7_unknown.method);
												bVar2 = System_String.op_Equality(pSVar12,"PlayerModelNetwork");
												if (!bVar2) {
													pSVar8 = System_Object.GetType(x);
													if (pSVar8 == null) goto LAB_02b5be30;
													pSVar12 =  (*(pSVar8.klass.vtable)._7_unknown.methodPtr) (pSVar8,(pSVar8.klass.vtable)._7_unknown.method);
													bVar2 = System_String.op_Equality(pSVar12,"LocalHandInput");
													if (!bVar2) goto LAB_02b5baac;
												}
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												UnityEngine_Object.DestroyImmediate(x);
											}
		LAB_02b5baac:
											uVar1 = (uint)pSVar7.Length;
											uVar11 = (ulong)uVar1;
											uVar13 = uVar13 + 1;
										} while ((long)uVar13 < (long)(int)uVar1);
									}
									if (pUStack_78 != null) {
										pUVar5 = UnityEngine_GameObject.get_transform(pUStack_78);
										if (((pUStack_80 != null) && (pUVar6 = UnityEngine_GameObject.get_transform(pUStack_80), pUVar6 != null)) && (UVar14 = UnityEngine_Transform.get_position(pUVar6), pUVar5 != null)) {
											UnityEngine_Transform.set_position(pUVar5,UVar14);
											if (pUStack_78 != null) {
												pUVar5 = UnityEngine_GameObject.get_transform(pUStack_78);
												if ((pUStack_80 != null) && (pUVar6 = UnityEngine_GameObject.get_transform(pUStack_80), pUVar5 != null)) {
													UnityEngine_Transform.SetParent(pUVar5,pUVar6,true);
													if (pUStack_78 != null) {
														pIVar4 = UnityEngine_GameObject.GetComponent<object>(pUStack_78,  Method_UnityEngine_GameObject_GetComponent<PlayerModelRig>__);
														if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(Wardraft_Dev_VoiceDeathSelfTest_TypeInfo);
														}
														parent =  Wardraft_Dev_VoiceDeathSelfTest.<MakePlayer>g__Target_23_0(0,0x3ee66666,0,"Head",&pUStack_80);
														if (pIVar4 != null) {
															pIVar4[2].klass = parent;
															func_0x026009b8(pIVar4 + 2,parent);
															pvVar9 = (void *)Wardraft_Dev_VoiceDeathSelfTest.<MakePlayer>g__Target_23_0(0xbe99999a,0xbd4ccccd,0x3e800000, "LeftHand",&pUStack_80);
															pIVar4[2].monitor = pvVar9;
															func_0x026009b8();
															pIVar10 =  Wardraft_Dev_VoiceDeathSelfTest.<MakePlayer>g__Target_23_0(0x3e99999a,0xbd4ccccd,0x3e800000, "RightHand",&pUStack_80);
															pIVar4[3].klass = pIVar10;
															func_0x026009b8(pIVar4 + 3,pIVar10);
															handle = Wardraft_Combat_PlayerCombatState_var;
															if ((System_Type_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															pSVar8 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
															if (pSVar8 != null) {
																__this_01 =  (*(pSVar8.klass.vtable)._87_unknown.methodPtr) (pSVar8,"hideWhenDead",0x24, (pSVar8.klass.vtable)._87_unknown.method);
																if (pUStack_78 != null) {
																	pIVar4 = UnityEngine_GameObject.GetComponent<object>(pUStack_78, 

																										Method_UnityEngine_GameObject_GetComponent<PlayerCombatState>__);
																	value =  func_0x02600adc(UnityEngine_GameObject___TypeInfo,0);
																	if (__this_01 != null) {
																		System_Reflection_FieldInfo.SetValue(__this_01,pIVar4,value);
																		UnityEngine_GameObject.SetActive(obj,true);
																		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		UnityEngine_Object.Destroy(obj);
																		if ((pUStack_78 != null) && (__this_02 =  UnityEngine_GameObject.GetComponent<object>(pUStack_78, 

																										Method_UnityEngine_GameObject_GetComponent<PlayerCombatState>__), __this_02 != null)) {
																			Wardraft_Combat_PlayerCombatState.Init(__this_02,w.core,actor,local);
																			if (w.models != null) {
																				System_Collections_Generic_Dictionary<int,_object>.set_Item(w.models,actor,__this_02,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_set_Item__);
																				if (w.roots != null) {
																					System_Collections_Generic_Dictionary<int,_object>.set_Item(w.roots,actor,pUStack_80,  Method_System_Collections_Generic_Dictionary<int,_GameObject>_set_Item__);
																					pUVar3 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
																					UnityEngine_GameObject.ctor(pUVar3,"Speaker");
																					if ((pUVar3 != null) && (pUVar5 = UnityEngine_GameObject.get_transform(pUVar3), pUVar5 != null)) {
																						UnityEngine_Transform.SetParent(pUVar5,parent,false);
																						__this_03 =  UnityEngine_GameObject.AddComponent<object>(pUVar3,

																										Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
																						if (__this_03 != null) {
																							UnityEngine_AudioSource.set_playOnAwake(__this_03,false);
																							__this_04 = w.speakers;
																							pIVar4 = UnityEngine_GameObject.AddComponent<object>(pUVar3,

																										Method_UnityEngine_GameObject_AddComponent<VoiceSpeakerSetup>__);
																							if (__this_04 != null) {
																								System_Collections_Generic_Dictionary<int,_object>.set_Item(__this_04,actor,pIVar4,  Method_System_Collections_Generic_Dictionary<int,_VoiceSpeakerSetup>_set_Item__);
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
		}
		LAB_02b5be30:
		ThrowNullReferenceException();
	}

	private VoiceDeathSelfTest.World MakeWorld(string name, int actor, Vector3 origin, int[] everyone)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Wardraft_Dev_VoiceDeathSelfTest_World_o *__this_00;
		Wardraft_Dev_FakeCombatServer_Client_o *pWVar3;
		System_String_o *name_00;
		Wardraft_Combat_CombatNetwork_o *__this_01;
		System_Func_int__GunData__o **ppSVar4;
		Wardraft_Dev_VoiceDeathSelfTest_o *__this_02;
		Wardraft_Dev_VoiceDeathSelfTest_o *extraout_x0;
		System_Collections_Generic_List_VoiceDeathSelfTest_World__o *__this_03;
		ulong uVar5;
		Wardraft_Dev_VoiceDeathSelfTest_World_array *pWVar6;
		ulong uVar7;
		Wardraft_Dev_FakeCombatServer_Client_o **ppWVar8;
		System_Func_int__GunData__o *__this_04;
		Wardraft_Combat_CombatNetwork_o **ppWVar9;
		Wardraft_Dev_VoiceDeathSelfTest___c_o *object;
		undefined1 auVar10 [16];

		auVar10 = func_0x02600c80(Wardraft_Dev_VoiceDeathSelfTest_World_TypeInfo);
		__this_00 = auVar10._0_8_;
		Wardraft_Dev_VoiceDeathSelfTest_World.ctor(__this_00,auVar10._8_8_);
		if (__this_00 != null) {
			__this_00.name = name;
			func_0x026009b8(&__this_00.name,name);
			(__this_00.origin).x = origin.x;
			(__this_00.origin).y = origin.y;
			(__this_00.origin).z = origin.z;
			if (this.server != null) {
				pWVar3 = Wardraft_Dev_FakeCombatServer.AddClient(this.server,actor);
				ppWVar8 = &__this_00.client;
				*ppWVar8 = pWVar3;
				func_0x026009b8(ppWVar8,pWVar3);
				pWVar3 = *ppWVar8;
				name_00 = System_String.Concat("VoiceTest-",name);
				__this_01 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo);
				Wardraft_Combat_CombatNetwork.ctor(__this_01,pWVar3,name_00);
				if (__this_01 != null) {
					(__this_01._WorldOrigin_k__BackingField).x = origin.x;
					(__this_01._WorldOrigin_k__BackingField).y = origin.y;
					(__this_01._WorldOrigin_k__BackingField).z = origin.z;
					if ((Wardraft_Dev_VoiceDeathSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_04 = Wardraft_Dev_VoiceDeathSelfTest_<>c.__9__24_0;
					if (__this_04 == null) {
						if ((Wardraft_Dev_VoiceDeathSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						object = Wardraft_Dev_VoiceDeathSelfTest_<>c.__9;
						__this_04 =  func_0x02600c80(System_Func<int,_GunData>_TypeInfo);
						System_Func<int,_object>.ctor(__this_04,object, (longlong)Method_Wardraft_Dev_VoiceDeathSelfTest_<>c_<MakeWorld>b__24_0__, 0x0);
						ppSVar4 = &Wardraft_Dev_VoiceDeathSelfTest_<>c.__9__24_0;
						*ppSVar4 = __this_04;
						func_0x026009b8(ppSVar4,__this_04);
					}
					__this_01.GunLookup = __this_04;
					func_0x026009b8(&__this_01.GunLookup,__this_04);
					ppWVar9 = &__this_00.core;
					*ppWVar9 = __this_01;
					func_0x026009b8(ppWVar9,__this_01);
					if (__this_00.client != null) {
						__this_00.client.Core = *ppWVar9;
						__this_02 = func_0x026009b8();
						if (everyone != null) {
							if (0 < (int)everyone.Length) {
								uVar7 = 0;
								uVar5 = everyone.Length & 0xffffffff;
								do {
									Wardraft_Dev_VoiceDeathSelfTest.MakePlayer(__this_02,__this_00,everyone[uVar7], everyone[uVar7] == actor,method);
									uVar1 = (uint)everyone.Length;
									uVar5 = (ulong)uVar1;
									uVar7 = uVar7 + 1;
									__this_02 = extraout_x0;
								} while ((long)uVar7 < (long)(int)uVar1);
							}
							pMVar2 = Method_System_Collections_Generic_List<VoiceDeathSelfTest_World>_Add__;
							__this_03 = this.worlds;
							if (__this_03 != null) {
								pWVar6 = __this_03._items;
								__this_03._version = __this_03._version + 1;
								if (pWVar6 != null) {
									uVar1 = __this_03._size;
									if (uVar1 < (uint)pWVar6.Length) {
										__this_03._size = uVar1 + 1;
										pWVar6[(int)uVar1] = __this_00;
										func_0x026009b8(pWVar6.m_Items + (int)uVar1,__this_00);
									}
									else {
										System_Collections_Generic_List<object>.AddWithResize(__this_03, __this_00, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									}
									return __this_00;
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static void Kill(VoiceDeathSelfTest.World victim, int killer)
	{
		UnityEngine_Vector3_o localPos;
		UnityEngine_Vector3_o localNormal;
		bool bVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		Wardraft_Combat_CombatNetwork_o *this;

		if (victim != null) {
			this = victim.core;
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			localPos = pUVar2.zeroVector;
			if (cRam0000000005e09133 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09133 = '\x01';
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				bVar1 = cRam0000000005e09062 == '\0';
			}
			else {
				bVar1 = false;
			}
			localNormal = pUVar2.forwardVector;
			if (bVar1) {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09062 = '\x01';
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			if (this != null) {
				Wardraft_Combat_CombatNetwork.ApplyLocalDamage(this,100,killer,1,0,localPos,localNormal,pUVar2.zeroVector,0,false, 0x0,false,0,(Wardraft_Combat_Gore_GoreHit_o)0x0);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(VoiceDeathSelfTest.<Test>d__26))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_VoiceDeathSelfTest_<Test>d__26_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void PartLogic()
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		bool bVar5;
		System_String_o *pSVar6;
		Wardraft_Dev_VoiceDeathSelfTest_StaticFields *pWVar7;
		Wardraft_Voice_VoiceTransmitState_o *pWVar8;
		MethodInfo *in_x3;
		System_Text_StringBuilder_o *pSVar9;

		if (this.report != null) {
			System_Text_StringBuilder.AppendLine(this.report,"1. VoiceTransmitState logic");
			pWVar8 =  func_0x02600c80(Wardraft_Voice_VoiceTransmitState_TypeInfo);
			Wardraft_Voice_VoiceTransmitState.ctor(pWVar8);
			if (pWVar8 != null) {
				bVar5 = Wardraft_Voice_VoiceTransmitState.Sync(pWVar8,true);
				if (bVar5) {
					bVar4 = pWVar8._Wanted_k__BackingField != false;
				}
				else {
					bVar4 = false;
				}
				Wardraft_Dev_VoiceDeathSelfTest.Check(this,bVar4,"alive + mic on: transmits",in_x3);
				Wardraft_Voice_VoiceTransmitState.SetBlocked(pWVar8,true);
				bVar5 = Wardraft_Voice_VoiceTransmitState.Sync(pWVar8,bVar5);
				if (bVar5) {
					bVar4 = false;
				}
				else {
					bVar4 = pWVar8._Wanted_k__BackingField != false;
				}
				Wardraft_Dev_VoiceDeathSelfTest.Check(this,bVar4,"dead: transmit off, remembers the mic was on",in_x3);
				bVar5 = Wardraft_Voice_VoiceTransmitState.Sync(pWVar8,bVar5);
				Wardraft_Dev_VoiceDeathSelfTest.Check(this,(bool)(~bVar5 & 1),"dead: stays off next frame",in_x3);
				bVar5 = Wardraft_Voice_VoiceTransmitState.Sync(pWVar8,true);
				Wardraft_Dev_VoiceDeathSelfTest.Check(this,(bool)(~bVar5 & 1),"dead: forced back off if something turns it on",in_x3);
				Wardraft_Voice_VoiceTransmitState.SetBlocked(pWVar8,false);
				bVar5 = Wardraft_Voice_VoiceTransmitState.Sync(pWVar8,bVar5);
				Wardraft_Dev_VoiceDeathSelfTest.Check(this,bVar5,"respawn: back on",in_x3);
				bVar4 = Wardraft_Voice_VoiceTransmitState.Sync(pWVar8,false);
				bVar5 = false;
				if (!bVar4) {
					bVar5 = pWVar8._Wanted_k__BackingField == false;
				}
				Wardraft_Dev_VoiceDeathSelfTest.Check(this,bVar5,"mic muted while alive is adopted",in_x3);
				Wardraft_Voice_VoiceTransmitState.SetBlocked(pWVar8,true);
				bVar5 = Wardraft_Voice_VoiceTransmitState.Sync(pWVar8,bVar4);
				Wardraft_Voice_VoiceTransmitState.SetBlocked(pWVar8,false);
				bVar5 = Wardraft_Voice_VoiceTransmitState.Sync(pWVar8,bVar5);
				Wardraft_Dev_VoiceDeathSelfTest.Check(this,(bool)(~bVar5 & 1),"muted -> die -> respawn: stays muted (not forced on)",in_x3);
				Wardraft_Voice_VoiceTransmitState.SetBlocked(pWVar8,true);
				bVar5 = Wardraft_Voice_VoiceTransmitState.Sync(pWVar8,bVar5);
				Wardraft_Voice_VoiceTransmitState.SetWanted(pWVar8,true);
				bVar5 = Wardraft_Voice_VoiceTransmitState.Sync(pWVar8,bVar5);
				Wardraft_Dev_VoiceDeathSelfTest.Check(this,(bool)(~bVar5 & 1),"unmute while dead: still off while dead",in_x3);
				Wardraft_Voice_VoiceTransmitState.SetBlocked(pWVar8,false);
				bVar5 = Wardraft_Voice_VoiceTransmitState.Sync(pWVar8,bVar5);
				Wardraft_Dev_VoiceDeathSelfTest.Check(this,bVar5,"...and on after respawn",in_x3);
				Wardraft_Voice_VoiceTransmitState.SetBlocked(pWVar8,true);
				bVar5 = Wardraft_Voice_VoiceTransmitState.Sync(pWVar8,bVar5);
				Wardraft_Voice_VoiceTransmitState.SetBlocked(pWVar8,false);
				bVar5 = Wardraft_Voice_VoiceTransmitState.Sync(pWVar8,bVar5);
				Wardraft_Voice_VoiceTransmitState.SetBlocked(pWVar8,true);
				bVar5 = Wardraft_Voice_VoiceTransmitState.Sync(pWVar8,bVar5);
				Wardraft_Dev_VoiceDeathSelfTest.Check(this,(bool)(~bVar5 & 1),"die again right after respawn: off",in_x3);
				pWVar8 =  func_0x02600c80(Wardraft_Voice_VoiceTransmitState_TypeInfo);
				Wardraft_Voice_VoiceTransmitState.ctor(pWVar8);
				if (pWVar8 != null) {
					Wardraft_Voice_VoiceTransmitState.SetBlocked(pWVar8,true);
					bVar4 = Wardraft_Voice_VoiceTransmitState.Sync(pWVar8,false);
					bVar5 = false;
					if (!bVar4) {
						bVar5 = pWVar8._Wanted_k__BackingField == false;
					}
					Wardraft_Dev_VoiceDeathSelfTest.Check(this,bVar5,"starting dead with the mic off: off",in_x3);
					Wardraft_Voice_VoiceTransmitState.SetBlocked(pWVar8,false);
					bVar5 = Wardraft_Voice_VoiceTransmitState.Sync(pWVar8,false);
					pSVar6 = "...stays off after respawn";
					ppSVar2 = &"  PASS  ";
					if ((~bVar5 & 1U) == 0) {
						ppSVar2 = &"  FAIL  ";
					}
					pSVar9 = this.report;
					pSVar6 = System_String.Concat(*ppSVar2,pSVar6);
					if (pSVar9 != null) {
						System_Text_StringBuilder.AppendLine(pSVar9,pSVar6);
						if ((~bVar5 & 1U) == 0) {
							this.failures = this.failures + 1;
						}
						pSVar9 = this.report;
						if (pSVar9 != null) {
							pSVar6 =  (*(pSVar9.klass.vtable)._3_ToString.methodPtr) (pSVar9,(pSVar9.klass.vtable)._3_ToString.method);
							if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_VoiceDeathSelfTest_TypeInfo);
							}
							if ((Wardraft_Dev_VoiceDeathSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_VoiceDeathSelfTest._LastReport_k__BackingField = pSVar6;
							pWVar7 = Wardraft_Dev_VoiceDeathSelfTest_TypeInfo.static_fields;
							if (iRam0000000006032b30 != 0) {
								puVar1 = (ulong *)(((ulong)pWVar7 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
								do {
									cVar3 = '\x01';
									bVar5 = (bool)ExclusiveMonitorPass(puVar1,0x10);
									if (bVar5) {
										*puVar1 = *puVar1 | 1L << ((ulong)pWVar7 >> 0xc & 0x3f);
										cVar3 = ExclusiveMonitorsStatus();
									}
								} while (cVar3 != '\0');
							}
							return;
						}
					}
					ThrowNullReferenceException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(VoiceDeathSelfTest.<PartPlayers>d__28))]
	private IEnumerator PartPlayers()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_VoiceDeathSelfTest_<PartPlayers>d__28_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_VoiceDeathSelfTest_World__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<VoiceDeathSelfTest_World>_TypeInfo, method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<VoiceDeathSelfTest_World>__ctor__);
		this.worlds = __this_00;
		func_0x026009b8(&this.worlds,__this_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Dev_VoiceDeathSelfTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_VoiceDeathSelfTest_TypeInfo.static_fields,"");
		Wardraft_Dev_VoiceDeathSelfTest.keepSanity = true;
		return;
	}

	[CompilerGenerated]
	internal static Transform <MakePlayer>g__Target|23_0(string n, Vector3 offset, ref VoiceDeathSelfTest.<>c__DisplayClass23_0 )
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Vector3_o UVar2;
		UnityEngine_Vector3_o value;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,param_4);
		if (this != null) {
			__this_00 = UnityEngine_GameObject.get_transform(this);
			if ((*param_5 != null) && (pUVar1 = UnityEngine_GameObject.get_transform(*param_5), __this_00 != null)) {
				UnityEngine_Transform.SetParent(__this_00,pUVar1,false);
				if ((param_5[1] != null) && (pUVar1 = UnityEngine_GameObject.get_transform(param_5[1]), pUVar1 != null)) {
					UVar2 = UnityEngine_Transform.get_position(pUVar1);
					value.x = param_1 + UVar2.x;
					value.y = param_2 + UVar2.y;
					value.z = param_3 + UVar2.z;
					UnityEngine_Transform.set_position(__this_00,value);
					return __this_00;
				}
			}
		}
		ThrowNullReferenceException();
	}
}

