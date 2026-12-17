// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class RemoteRespawnSelfTest.FakeTransport : ICombatTransport // TypeDefIndex: 1401
{
	// Fields
	public readonly int actor; // 0x10
	public readonly List<CombatNetwork> peers; // 0x18

	// Properties
	public bool Online { get; }
	public int LocalActor { get; }

	// Methods

	public void .ctor(int a)
	{
		System_Collections_Generic_List_CombatNetwork__o *__this_00;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<CombatNetwork>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<CombatNetwork>__ctor__);
		this.peers = __this_00;
		func_0x026009b8(&this.peers,__this_00);
		System_Object.ctor(this);
		this.actor = a;
		return;
	}

	public bool get_Online()
	{
		return true;
	}

	public int get_LocalActor()
	{
		return this.actor;
	}

	public bool IsActorInRoom(int a)
	{
		return true;
	}

	public string GetPlayerName(int a)
	{
		System_String_o *pSVar1;
		int iStack_14;

		iStack_14 = a;
		pSVar1 = System_Int32.ToString((int)&iStack_14);
		pSVar1 = System_String.Concat("P",pSVar1);
		return pSVar1;
	}

	public void Send(CombatMessage kind, byte[] payload, int target = 0)
	{
		Il2CppObject *__this_00;
		bool bVar1;
		int iVar2;
		System_Collections_Generic_List_Enumerator_T__o SStack_58;

		SStack_58._list = 0x0;
		SStack_58._index = 0;
		SStack_58._version = 0;
		SStack_58._current = 0x0;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_58,this.peers,  Method_System_Collections_Generic_List<CombatNetwork>_GetEnumerator__);
		LAB_02ae6bd0:
		bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<CombatNetwork>_MoveNext__);
		__this_00 = SStack_58._current;
		if (!bVar1) {
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<CombatNetwork>_Dispose__);
			return;
		}
		if (target != 0) goto code_r0x02ae6be8;
		goto LAB_02ae6c08;
		code_r0x02ae6be8:
		iVar2 = Wardraft_Combat_CombatNetwork.get_LocalActor(SStack_58._current);
		if (iVar2 == target) {
		LAB_02ae6c08:
			Wardraft_Combat_CombatNetwork.OnMessage(__this_00,kind,this.actor,payload);
		}
		goto LAB_02ae6bd0;
	}
}

// Namespace: 
private struct RemoteRespawnSelfTest.PoseSim.Snap // TypeDefIndex: 1402
{
	// Fields
	public float time; // 0x0
	public Vector3 pos; // 0x4
	public Quaternion rot; // 0x10
	public int teleport; // 0x20
}

// Namespace: 
private sealed class RemoteRespawnSelfTest.PoseSim // TypeDefIndex: 1403
{
	// Fields
	private readonly List<RemoteRespawnSelfTest.PoseSim.Snap> snaps; // 0x10
	public readonly Transform target; // 0x18

	// Properties
	public static float Delay { get; }
	public bool Empty { get; }

	// Methods

	public static float get_Delay()
	{
		return 0.075;
	}

	public void .ctor(Transform t)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_RemoteRespawnSelfTest_PoseSim_Snap__o *__this_00;
		System_Collections_Generic_List_RemoteRespawnSelfTest_PoseSim_Snap__o **ppSVar4;
		UnityEngine_Transform_o *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>_TypeInfo,t);
		System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>.ctor(__this_00,  Method_System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>__ctor__);
		ppSVar4 = &this.snaps;
		*ppSVar4 = __this_00;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public void Receive(Vector3 worldPos, Quaternion worldRot, int teleport)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Wardraft_Dev_RemoteRespawnSelfTest_PoseSim_Snap_array *pWVar3;
		System_Collections_Generic_List_RemoteRespawnSelfTest_PoseSim_Snap__o *pSVar4;
		float fVar5;
		Wardraft_Dev_RemoteRespawnSelfTest_PoseSim_Snap_o WStack_88;

		pSVar4 = this.snaps;
		fVar5 = UnityEngine_Time.get_time();
		pMVar2 = Method_System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>_Add__;
		if (pSVar4 != null) {
			pWVar3 = pSVar4._items;
			pSVar4._version = pSVar4._version + 1;
			if (pWVar3 != null) {
				uVar1 = pSVar4._size;
				if (uVar1 < (uint)pWVar3.Length) {
					pSVar4._size = uVar1 + 1;
					pWVar3[(int)uVar1].time = fVar5;
					pWVar3[(int)uVar1].pos.x = worldPos.x;
					pWVar3[(int)uVar1].pos.y = worldPos.y;
					pWVar3[(int)uVar1].pos.z = worldPos.z;
					pWVar3[(int)uVar1].rot.x = worldRot.x;
					pWVar3[(int)uVar1].rot.y = worldRot.y;
					pWVar3[(int)uVar1].rot.z = worldRot.z;
					pWVar3[(int)uVar1].rot.w = worldRot.w;
					pWVar3[(int)uVar1].teleport = teleport;
				}
				else {
					WStack_88.time = fVar5;
					WStack_88.pos.x = worldPos.x;
					WStack_88.pos.y = worldPos.y;
					WStack_88.pos.z = worldPos.z;
					WStack_88.rot.x = worldRot.x;
					WStack_88.rot.y = worldRot.y;
					WStack_88.rot.z = worldRot.z;
					WStack_88.rot.w = worldRot.w;
					WStack_88.teleport = teleport;
					System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>.AddWithResize(pSVar4,&WStack_88, *(MethodInfo_36D5358 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				pSVar4 = this.snaps;
				if (pSVar4 != null) {
					if (0x10 < pSVar4._size) {
						System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>.RemoveAt(pSVar4,0, Method_System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>_RemoveAt__);
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void Render()
	{
		UnityEngine_Quaternion_o b;
		float fVar1;
		int iVar2;
		System_Collections_Generic_List_RemoteRespawnSelfTest_PoseSim_Snap__o *pSVar3;
		UnityEngine_Transform_o *__this_00;
		int iVar4;
		float fVar5;
		undefined8 uVar7;
		float fVar11;
		float t;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o UVar12;
		UnityEngine_Quaternion_o rotation;
		Wardraft_Dev_RemoteRespawnSelfTest_PoseSim_Snap_o WStack_98;
		float fVar6;
		float fVar8;
		float fVar9;
		float fVar10;

		if (this.snaps != null)
		{
			if (this.snaps._size == 0) {
				return;
			}
			fVar5 = UnityEngine_Time.get_time();
			if (this.snaps != null) {
				System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>.get_Item(&WStack_98,this.snaps,0,  Method_System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>_get_Item__);
				if (this.snaps != null) {
					System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>.get_Item(&WStack_98,this.snaps,0,  Method_System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>_get_Item__);
					pSVar3 = this.snaps;
					if (pSVar3 != null)
					{
						iVar4 = 0;
						fVar5 = fVar5 + -0.075;
						do {
							if (pSVar3._size + -1 <= iVar4) {
								System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>.get_Item(&WStack_98,pSVar3,0,  Method_System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>_get_Item__);
								pSVar3 = this.snaps;
								if (pSVar3 != null) {
									if (WStack_98.time <= fVar5) {
										iVar4 = pSVar3._size + -1;
									}
									else {
										iVar4 = 0;
									}
									System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>.get_Item(&WStack_98,pSVar3,iVar4,  Method_System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>_get_Item__);
									__this_00 = this.target;
									uVar7 = WStack_98.pos._0_8_;
									fVar11 = WStack_98.pos.z;
									fVar6 = WStack_98.rot.x;
									fVar8 = WStack_98.rot.y;
									fVar9 = WStack_98.rot.z;
									fVar10 = WStack_98.rot.w;
		joined_r0x02ae6ef4:
									if (__this_00 != null) {
		LAB_02ae6ef8:
										position.z = fVar11;
										position.x = (float)uVar7;
										position.y = SUB84(uVar7,4);
										rotation.y = fVar8;
										rotation.x = fVar6;
										rotation.w = fVar10;
										rotation.z = fVar9;
										UnityEngine_Transform.SetPositionAndRotation(__this_00,position,rotation);
										return;
									}
								}
								break;
							}
							System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>.get_Item(&WStack_98,pSVar3,iVar4,  Method_System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>_get_Item__);
							if (WStack_98.time <= fVar5) {
								if (this.snaps == null) break;
								System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>.get_Item(&WStack_98,this.snaps,iVar4 + 1,  Method_System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>_get_Item__);
								if (fVar5 < WStack_98.time) {
									if (this.snaps != null) {
										System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>.get_Item(&WStack_98,this.snaps,iVar4,  Method_System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>_get_Item__);
										iVar2 = WStack_98.teleport;
										fVar10 = WStack_98.rot.w;
										fVar9 = WStack_98.rot.z;
										fVar8 = WStack_98.rot.y;
										fVar6 = WStack_98.rot.x;
										fVar11 = WStack_98.pos.z;
										uVar7 = WStack_98.pos._0_8_;
										fVar1 = WStack_98.time;
										if (this.snaps != null)
										{
											UVar12.y = WStack_98.rot.y;
											UVar12.x = WStack_98.rot.x;
											UVar12.z = WStack_98.rot.z;
											UVar12.w = WStack_98.rot.w;
											System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>.get_Item(&WStack_98,this.snaps,iVar4 + 1,  Method_System_Collections_Generic_List<RemoteRespawnSelfTest_PoseSim_Snap>_get_Item__);
											if (iVar2 != WStack_98.teleport) {
												__this_00 = this.target;
												goto joined_r0x02ae6ef4;
											}
											b.y = WStack_98.rot.y;
											b.x = WStack_98.rot.x;
											b.z = WStack_98.rot.z;
											b.w = WStack_98.rot.w;
											t = 0.0;
											if (fVar1 != WStack_98.time) {
												fVar5 = (fVar5 - fVar1) / (WStack_98.time - fVar1);
												t = 0.0;
												if ((0.0 <= fVar5) && (t = fVar5, 1.0 < fVar5)) {
													t = 1.0;
												}
											}
											__this_00 = this.target;
											UVar12 = UnityEngine_Quaternion.Slerp(UVar12,b,t);
											fVar10 = UVar12.w;
											fVar9 = UVar12.z;
											fVar8 = UVar12.y;
											fVar6 = UVar12.x;
											if (__this_00 != null) {
												if (t <= 0.0) {
													t = 0.0;
												}
												fVar5 = SUB84(uVar7,4);
												fVar11 = fVar11 + (WStack_98.pos.z - fVar11) * t;
												uVar7._0_4_ = (float)uVar7 + (WStack_98.pos.x - (float)uVar7) * t;
												uVar7._4_4_ = fVar5 + (WStack_98.pos.y - fVar5) * t;
												goto LAB_02ae6ef8;
											}
										}
									}
									break;
								}
							}
							iVar4 = iVar4 + 1;
							pSVar3 = this.snaps;
						} while (pSVar3 != null);
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public bool get_Empty()
	{
		undefined1 auVar1 [16];

		auVar1._8_8_ = method;
		auVar1._0_8_ = this;
		if (this.snaps != null)
		{
			return this.snaps._size == 0;
		}
		ThrowNullReferenceException(auVar1._0_8_,auVar1._8_8_);
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class RemoteRespawnSelfTest.<>c // TypeDefIndex: 1404
{
	// Fields
	public static readonly RemoteRespawnSelfTest.<>c <>9; // 0x0
	public static Func<int, GunData> <>9__39_1; // 0x8
	public static Func<int, GunData> <>9__39_2; // 0x10
	public static Predicate<Rigidbody> <>9__40_0; // 0x18

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_RemoteRespawnSelfTest___c_o *this;
		Wardraft_Dev_RemoteRespawnSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_RemoteRespawnSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_RemoteRespawnSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_RemoteRespawnSelfTest_<>c_TypeInfo.static_fields;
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

	internal GunData <Test>b__39_1(int _)
	{
		return 0x0;
	}

	internal GunData <Test>b__39_2(int _)
	{
		return 0x0;
	}

	internal bool <Scenario>b__40_0(Rigidbody rb)
	{
		bool bVar1;
		undefined1 uVar2;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(rb,null);
		if (!bVar1) {
			bVar1 = UnityEngine_Rigidbody.get_isKinematic(rb);
			if (!bVar1) {
				if (pcRam0000000005e1c520 == (code *)0x0) {
					pcRam0000000005e1c520 = (code *)func_0x026009d0(&UNK_0116d2ee /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */);
				}
				uVar2 = (*pcRam0000000005e1c520)(rb);
				return (bool)uVar2;
			}
		}
		return true;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class RemoteRespawnSelfTest.<Frame>d__38 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1405
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public RemoteRespawnSelfTest <>4__this; // 0x20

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
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		Wardraft_Dev_RemoteRespawnSelfTest_o *__this_00;
		float fVar1;

		__this_00 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			if ((__this_00 != null) && (__this_00.headView != null)) {
				Wardraft_Dev_RemoteRespawnSelfTest_PoseSim.Render(__this_00.headView,method);
				if (__this_00.leftView != null) {
					Wardraft_Dev_RemoteRespawnSelfTest_PoseSim.Render(__this_00.leftView,method_04);
					if (__this_00.rightView != null) {
						Wardraft_Dev_RemoteRespawnSelfTest_PoseSim.Render(__this_00.rightView,method_05);
						return false;
					}
				}
			}
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			fVar1 = UnityEngine_Time.get_time();
			if (__this_00 != null) {
				method_01 = method_00;
				if (__this_00.nextPacket <= fVar1) {
					Wardraft_Dev_RemoteRespawnSelfTest.Packet(__this_00,method_00);
					method_01 = extraout_x1;
				}
				if (__this_00.headView != null) {
					Wardraft_Dev_RemoteRespawnSelfTest_PoseSim.Render(__this_00.headView,method_01);
					if (__this_00.leftView != null) {
						Wardraft_Dev_RemoteRespawnSelfTest_PoseSim.Render(__this_00.leftView,method_02);
						if (__this_00.rightView != null) {
							Wardraft_Dev_RemoteRespawnSelfTest_PoseSim.Render(__this_00.rightView,method_03);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							this.__1__state = 1;
							return true;
						}
					}
				}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_RemoteRespawnSelfTest_<Frame>d__38_System_Collections_IEnumerator_Reset__);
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
private sealed class RemoteRespawnSelfTest.<Scenario>d__40 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1406
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public RemoteRespawnSelfTest <>4__this; // 0x20
	public string what; // 0x28
	public int order; // 0x30
	public Vector3 deathGround; // 0x34
	public float headH; // 0x40
	public Vector3 spawnGround; // 0x44
	public CombatNetwork a; // 0x50
	private bool <baseline>5__2; // 0x58
	private Vector3 <alive>5__3; // 0x5C
	private Vector3 <spawnHead>5__4; // 0x68
	private float <t0>5__5; // 0x74
	private CorpseView <corpse>5__6; // 0x78
	private float <delay>5__7; // 0x80
	private float <diedAt>5__8; // 0x84
	private Rigidbody[] <bodies>5__9; // 0x88
	private Transform[] <all>5__10; // 0x90
	private Vector3[] <settled>5__11; // 0x98
	private float <maxMove>5__12; // 0xA0
	private int <visibleWhileDead>5__13; // 0xA4
	private int <waits0>5__14; // 0xA8
	private int <timeouts0>5__15; // 0xAC
	private bool <corpseGoneOnMessage>5__16; // 0xB0
	private bool <corpseMovedBeforeMessage>5__17; // 0xB1
	private float <respawnAt>5__18; // 0xB4
	private float <worstVisibleOff>5__19; // 0xB8
	private float <worstJump>5__20; // 0xBC
	private float <shownAt>5__21; // 0xC0
	private Vector3 <lastHead>5__22; // 0xC4
	private bool <wasVisible>5__23; // 0xD0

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
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o *pUVar2;
		UnityEngine_Vector3_o *pUVar3;
		bool bVar4;
		System_Predicate_Rigidbody__o **ppSVar5;
		UnityEngine_Transform_o *pUVar6;
		Wardraft_Combat_CombatSettings_o *pWVar7;
		System_Collections_IEnumerator_o *pSVar8;
		Il2CppObject *pIVar9;
		Il2CppObject *pIVar10;
		System_String_o *pSVar11;
		System_String_o *what;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *in_x3;
		MethodInfo *pMVar12;
		char cVar13;
		int iVar14;
		UnityEngine_Vector3_c *pUVar15;
		UnityEngine_Transform_array *pUVar16;
		UnityEngine_Vector3_StaticFields *pUVar17;
		Wardraft_Combat_PlayerCombatState_o *pWVar18;
		UnityEngine_Vector3_array *pUVar19;
		Wardraft_Dev_RemoteRespawnSelfTest_o *__this_00;
		System_Text_StringBuilder_o *pSVar20;
		Wardraft_Combat_CorpseView_o **ppWVar21;
		UnityEngine_Rigidbody_array *pUVar22;
		UnityEngine_Vector3_array **ppUVar23;
		Wardraft_Combat_CorpseView_o *pWVar24;
		Wardraft_Combat_CombatNetwork_o *pWVar25;
		System_Predicate_object__o *__this_01;
		long lVar26;
		uint uVar27;
		Wardraft_Dev_RemoteRespawnSelfTest___c_o *object;
		long lVar28;
		float fVar29;
		float fVar30;
		undefined4 uVar31;
		undefined4 uVar32;
		undefined4 uVar33;
		undefined4 uVar34;
		undefined4 uVar35;
		undefined4 uVar36;
		undefined4 uVar37;
		undefined4 uVar38;
		undefined4 uVar39;
		undefined4 uVar40;
		undefined8 uVar41;
		undefined4 uVar42;
		undefined4 uVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		UnityEngine_Vector3_o head;
		UnityEngine_Vector3_o UVar49;
		UnityEngine_Vector3_o head_00;
		UnityEngine_Vector3_o forward;
		float fStack_90;
		float fStack_8c;
		float fStack_88;
		float fStack_84;

		if (6 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (__this_00 == null) goto code_r0x02ae862c;
			pSVar20 = __this_00.report;
			pSVar11 = System_String.Concat("-- ",this.what);
			if (pSVar20 == null) goto code_r0x02ae862c;
			System_Text_StringBuilder.AppendLine(pSVar20,pSVar11);
			uVar42 = (this.deathGround).x;
			uVar43 = (this.deathGround).y;
			fVar30 = (this.deathGround).z;
			this._baseline_5__2 = this.order == 3;
			pMVar12 = extraout_x1_00;
			pUVar15 = UnityEngine_Vector3_TypeInfo;
			fVar29 = this.headH;
			uVar37 = (this.spawnGround).x;
			uVar38 = (this.spawnGround).y;
			fVar47 = (this.spawnGround).z;
			pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar31 = (pUVar17.upVector).x;
			uVar34 = (pUVar17.upVector).y;
			head.x = (float)uVar42 + (float)uVar31 * fVar29;
			fVar45 = (float)uVar43 + (float)uVar34 * fVar29;
			head.y = fVar45;
			fVar30 = fVar30 + (pUVar17.upVector).z * fVar29;
			(this._alive_5__3).x = head.x;
			(this._alive_5__3).y = fVar45;
			(this._alive_5__3).z = fVar30;
			pUVar17 = pUVar15.static_fields;
			uVar32 = (pUVar17.upVector).x;
			uVar35 = (pUVar17.upVector).y;
			fVar45 = (pUVar17.upVector).z;
			(this._spawnHead_5__4).x = (float)uVar37 + (float)uVar32 * fVar29;
			(this._spawnHead_5__4).y = (float)uVar38 + (float)uVar35 * fVar29;
			(this._spawnHead_5__4).z = fVar47 + fVar45 * fVar29;
			head.z = fVar30;
			Wardraft_Dev_RemoteRespawnSelfTest.Pose(__this_00,head,pUVar15.static_fields.forwardVector,pMVar12);
			Wardraft_Dev_RemoteRespawnSelfTest.Packet(__this_00,method_00);
			fVar30 = UnityEngine_Time.get_time();
			this._t0_5__5 = fVar30 + 0.6;
			fVar30 = UnityEngine_Time.get_time();
			pMVar12 = extraout_x1_03;
			break;
		case 1:
			this.__1__state = -1;
			fVar30 = UnityEngine_Time.get_time();
			pMVar12 = extraout_x1_04;
			if (__this_00 == null) goto code_r0x02ae862c;
			break;
		case 2:
			this.__1__state = -1;
			if ((__this_00 == null) || (__this_00.state == null)) goto code_r0x02ae862c;
			ppWVar21 = &this._corpse_5__6;
			*ppWVar21 = __this_00.state.corpse;
			func_0x026009b8(ppWVar21);
			if (__this_00.state == null) goto code_r0x02ae862c;
			if (__this_00.state._IsDead_k__BackingField == false) {
				cVar13 = '\0';
			}
			else {
				bVar4 = Wardraft_Dev_RemoteRespawnSelfTest.get_Visible(__this_00,method_01);
				if (bVar4) {
					cVar13 = '\0';
				}
				else {
					pWVar24 = *ppWVar21;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pWVar24,null);
					if (bVar4) {
						if (*ppWVar21 == null) goto code_r0x02ae862c;
						cVar13 = (*ppWVar21).active;
					}
					else {
						cVar13 = '\0';
					}
				}
				if (__this_00 == null) goto code_r0x02ae862c;
			}
			Wardraft_Dev_RemoteRespawnSelfTest.Check(__this_00,cVar13 != '\0',"B sees A die: model hidden, corpse showing",in_x3);
			pWVar24 = *ppWVar21;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pWVar24,null);
			if (bVar4) {
				return false;
			}
			pWVar7 = Wardraft_Combat_CombatSettings.Get();
			if (pWVar7 == null) goto code_r0x02ae862c;
			this._delay_5__7 = pWVar7.respawnDelay;
			fVar30 = UnityEngine_Time.get_time();
			this._diedAt_5__8 = fVar30;
			if (this._corpse_5__6 == null) goto code_r0x02ae862c;
			pUVar22 =  UnityEngine_Component.GetComponentsInChildren<object>(this._corpse_5__6,true,  Method_UnityEngine_Component_GetComponentsInChildren<Rigidbody>__);
			this._bodies_5__9 = pUVar22;
			func_0x026009b8(&this._bodies_5__9,pUVar22);
			if (this._corpse_5__6 == null) goto code_r0x02ae862c;
			pUVar16 =  UnityEngine_Component.GetComponentsInChildren<object>(this._corpse_5__6,true,  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__);
			this._all_5__10 = pUVar16;
			func_0x026009b8();
			this._settled_5__11 = 0x0;
			func_0x026009b8(&this._settled_5__11,0);
			this._maxMove_5__12 = 0.0;
			this._visibleWhileDead_5__13 = 0;
			goto code_r0x02ae7dd4;
		case 3:
			this.__1__state = -1;
			if (__this_00 == null) goto code_r0x02ae862c;
			bVar4 = Wardraft_Dev_RemoteRespawnSelfTest.get_Visible(__this_00,method);
			if (bVar4) {
				this._visibleWhileDead_5__13 = this._visibleWhileDead_5__13 + 1;
			}
			pUVar22 = this._bodies_5__9;
			if ((Wardraft_Dev_RemoteRespawnSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 =  Wardraft_Dev_RemoteRespawnSelfTest_<>c.__9__40_0;
			if (__this_01 == null) {
				if ((Wardraft_Dev_RemoteRespawnSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_Dev_RemoteRespawnSelfTest_<>c.__9;
				__this_01 =  func_0x02600c80(System_Predicate<Rigidbody>_TypeInfo);
				in_x3 = 0x0;
				System_Predicate<object>.ctor(__this_01,object, (longlong)Method_Wardraft_Dev_RemoteRespawnSelfTest_<>c_<Scenario>b__40_0__, 0x0);
				ppSVar5 = &Wardraft_Dev_RemoteRespawnSelfTest_<>c.__9__40_0;
				*ppSVar5 = __this_01;
				func_0x026009b8(ppSVar5,__this_01);
			}
			bVar4 = System_Array.TrueForAll<object>(pUVar22,__this_01, Method_System_Array_TrueForAll<Rigidbody>__);
			ppUVar23 = &this._settled_5__11;
			pUVar19 = *ppUVar23;
			if ((bVar4) && (pUVar19 == null)) {
				fVar30 = UnityEngine_Time.get_time();
				if (this._diedAt_5__8 + 1.0 < fVar30) {
					if (this._all_5__10 != null) {
						pUVar19 =  func_0x02600adc(UnityEngine_Vector3___TypeInfo, (int)this._all_5__10.Length);
						this._settled_5__11 = pUVar19;
						func_0x026009b8(ppUVar23,pUVar19);
						pUVar16 = this._all_5__10;
						if (pUVar16 != null) {
							lVar26 = 0;
							lVar28 = 0;
							do {
								uVar1 = (uint)pUVar16.Length;
								if ((int)uVar1 <= (int)(uint)lVar28) goto code_r0x02ae7dd4;
								if (uVar1 <= (uint)lVar28) goto code_r0x02ae8630;
								if (pUVar16[lVar28] == null) break;
								pUVar19 = *ppUVar23;
								UVar49 = UnityEngine_Transform.get_position(pUVar16[lVar28]);
								if (pUVar19 == null) break;
								lVar28 = lVar28 + 1;
								if ((uint)pUVar19.Length <= (int)lVar28 - 1U) goto code_r0x02ae8630;
								*(float *)((long)&pUVar19[0].x + lVar26) = UVar49.x;
								*(float *)((long)&pUVar19[0].y + lVar26) = UVar49.y;
								*(float *)((long)&pUVar19[0].z + lVar26) = UVar49.z;
								pUVar16 = this._all_5__10;
								lVar26 = lVar26 + 0xc;
							} while (pUVar16 != null);
						}
					}
					goto code_r0x02ae862c;
				}
				pUVar19 = *ppUVar23;
			}
			if (pUVar19 != null) {
				pUVar16 = this._all_5__10;
				if (pUVar16 != null) {
					lVar26 = 0;
					lVar28 = 0;
					do {
						uVar1 = (uint)pUVar16.Length;
						uVar27 = (uint)lVar28;
						if ((int)uVar1 <= (int)uVar27) goto code_r0x02ae7dd4;
						pUVar19 = this._settled_5__11;
						if (pUVar19 == null) break;
						if (((uint)pUVar19.Length <= uVar27) || (uVar1 <= uVar27)) goto code_r0x02ae8630;
						if (pUVar16[lVar28] == null) break;
						fVar30 = this._maxMove_5__12;
						fVar45 = *(float *)((long)&pUVar19[0].x + lVar26);
						fVar47 = *(float *)((long)&pUVar19[0].y + lVar26);
						fVar29 = *(float *)((long)&pUVar19[0].z + lVar26);
						UVar49 = UnityEngine_Transform.get_position(pUVar16[lVar28]);
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar45 = fVar45 - UVar49.x;
						fVar47 = fVar47 - UVar49.y;
						fVar29 = fVar29 - UVar49.z;
						pUVar16 = this._all_5__10;
						fVar45 = SQRT(fVar29 * fVar29 + fVar45 * fVar45 + fVar47 * fVar47);
						lVar28 = lVar28 + 1;
						if (fVar30 <= fVar45) {
							fVar30 = fVar45;
						}
						lVar26 = lVar26 + 0xc;
						this._maxMove_5__12 = fVar30;
					} while (pUVar16 != null);
				}
				goto code_r0x02ae862c;
			}
		code_r0x02ae7dd4:
			fVar30 = UnityEngine_Time.get_time();
			if (fVar30 < this._diedAt_5__8 + this._delay_5__7) {
				fVar30 = UnityEngine_Time.get_time();
				if (this._corpse_5__6 != null) {
					fVar45 = this._diedAt_5__8;
					pUVar6 = Wardraft_Combat_CorpseView.get_BodyTransform(this._corpse_5__6);
					if (pUVar6 != null) {
						UVar49 = UnityEngine_Transform.get_position(pUVar6);
						func_0x05699b70((fVar30 - fVar45) * 1.3,&fStack_8c,&fStack_90);
						pMVar12 = extraout_x1_05;
						if (__this_00 != null) {
							pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
							forward.z = -fStack_8c;
							forward.x = -fStack_90;
							head_00.z = fStack_8c * 2.2 + UVar49.z + (pUVar17.upVector).z * 1.2;
							head_00.y = UVar49.y + 0.0 + (pUVar17.upVector).y * 1.2;
							head_00.x = fStack_90 * 2.2 + UVar49.x + (pUVar17.upVector).x * 1.2;
							forward.y = -0.0;
							Wardraft_Dev_RemoteRespawnSelfTest.Pose(__this_00,head_00,forward,pMVar12);
							pSVar8 = Wardraft_Dev_RemoteRespawnSelfTest.Frame(__this_00,method_03);
							this.__2__current = pSVar8;
							func_0x026009b8(&this.__2__current,pSVar8);
							iVar14 = 3;
							goto code_r0x02ae82f8;
						}
					}
				}
			}
			else {
				fVar30 = (float)this._visibleWhileDead_5__13;
				fStack_84 = fVar30;
				pIVar9 = func_0x02600b74(int_TypeInfo,&fStack_84);
				pSVar11 = System_String.Format("model hidden the whole time A is dead ({0} visible frames)",pIVar9);
				if (__this_00 != null) {
					Wardraft_Dev_RemoteRespawnSelfTest.Check(__this_00,fVar30 == 0.0,pSVar11,in_x3);
					pWVar18 = __this_00.state;
					if (pWVar18 != null) {
						iVar14 = pWVar18._RevealTimeouts_k__BackingField;
						UVar49 = this._spawnHead_5__4;
						this._waits0_5__14 = pWVar18._RevealWaits_k__BackingField;
						this._timeouts0_5__15 = iVar14;
						pMVar12 = extraout_x1_07;
						Wardraft_Dev_RemoteRespawnSelfTest.Pose(__this_00,UVar49,UnityEngine_Vector3.forwardVector, pMVar12);
						this._corpseGoneOnMessage_5__16 = false;
						if (this._baseline_5__2 == false) {
							__this_00.teleportCounter = __this_00.teleportCounter + 1;
						}
						if (this.order == 1) {
							Wardraft_Dev_RemoteRespawnSelfTest.Packet(__this_00,method_04);
							pSVar8 = Wardraft_Dev_RemoteRespawnSelfTest.Frame(__this_00,method_05);
							this.__2__current = pSVar8;
							func_0x026009b8(&this.__2__current,pSVar8);
							iVar14 = 4;
		code_r0x02ae82f8:
							this.__1__state = iVar14;
							return true;
						}
		code_r0x02ae8000:
						if (this._settled_5__11 == null) {
		code_r0x02ae80e8:
							pWVar25 = this.a;
							this._corpseMovedBeforeMessage_5__17 = 0.001 < this._maxMove_5__12;
							if (this._baseline_5__2 == false) {
								pUVar17 = (UnityEngine_Vector3_StaticFields *)&this._spawnHead_5__4;
								pUVar2 = &this._spawnHead_5__4;
								pUVar3 = &this._spawnHead_5__4;
							}
							else {
								pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
								pUVar2 = &pUVar17.zeroVector;
								pUVar3 = &pUVar17.zeroVector;
							}
							if (pWVar25 != null) {
								UVar49.x = (pUVar17.zeroVector).x;
								UVar49.y = pUVar2.y;
								UVar49.z = pUVar3.z;
								Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar25,0.0,UVar49);
								if (this._corpse_5__6 != null) {
									iVar14 = this.order;
									this._corpseGoneOnMessage_5__16 = (bool)(this._corpse_5__6.active ^ 1);
									if ((iVar14 == 0) || (iVar14 == 3)) {
										fVar30 = UnityEngine_Time.get_time();
										if (__this_00 == null) goto code_r0x02ae862c;
										__this_00.nextPacket = fVar30 + 0.05;
									}
									else if (iVar14 == 2) {
										if (__this_00 == null) goto code_r0x02ae862c;
										Wardraft_Dev_RemoteRespawnSelfTest.Packet(__this_00,method_06);
									}
									fVar30 = UnityEngine_Time.get_time();
									this._respawnAt_5__18 = fVar30;
									this._worstVisibleOff_5__19 = 0.0;
									this._worstJump_5__20 = 0.0;
									this._shownAt_5__21 = -1.0;
									if (((__this_00 != null) && (__this_00.state != null)) && (pUVar6 = Wardraft_Combat_PlayerCombatState.get_Head(__this_00.state), pUVar6 != null)) {
										UVar49 = UnityEngine_Transform.get_position(pUVar6);
										(this._lastHead_5__22).x = UVar49.x;
										(this._lastHead_5__22).y = UVar49.y;
										(this._lastHead_5__22).z = UVar49.z;
										bVar4 = Wardraft_Dev_RemoteRespawnSelfTest.get_Visible(__this_00,method_07);
										this._wasVisible_5__23 = bVar4;
										if (bVar4) {
											fVar30 = UnityEngine_Time.get_time();
											this._shownAt_5__21 = fVar30;
											if ((__this_00.state == null) || (pUVar6 = Wardraft_Combat_PlayerCombatState.get_Head(__this_00.state), pUVar6 == null)) goto code_r0x02ae862c;
											UVar49 = UnityEngine_Transform.get_position(pUVar6);
											fVar47 = (this._spawnHead_5__4).x;
											fVar45 = (this._spawnHead_5__4).y;
											fVar30 = (this._spawnHead_5__4).z;
											fVar47 = UVar49.x - fVar47;
											fVar45 = UVar49.y - fVar45;
											fVar30 = UVar49.z - fVar30;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											this._worstVisibleOff_5__19 = SQRT(fVar30 * fVar30 + fVar47 * fVar47 + fVar45 * fVar45);
										}
		code_r0x02ae82c0:
										fVar30 = UnityEngine_Time.get_time();
										if (fVar30 < this._respawnAt_5__18 + 2.0) {
											pSVar8 = Wardraft_Dev_RemoteRespawnSelfTest.Frame(__this_00,method_08);
											this.__2__current = pSVar8;
											func_0x026009b8(&this.__2__current,pSVar8);
											iVar14 = 6;
											goto code_r0x02ae82f8;
										}
										pSVar11 = "never";
										if (0.0 <= this._shownAt_5__21) {
											fStack_84 = (this._shownAt_5__21 - this._respawnAt_5__18) * 1000.0;
											pIVar9 = func_0x02600b74(float_TypeInfo,&fStack_84);
											pSVar11 = System_String.Format("{0:F0} ms after the message",pIVar9);
										}
										if (this._baseline_5__2 == false) {
											if (this._settled_5__11 == null) {
												bVar4 = false;
											}
											else {
												bVar4 = this._corpseMovedBeforeMessage_5__17 == false;
											}
											fStack_84 = this._maxMove_5__12 * 1000.0;
											pIVar9 = func_0x02600b74(float_TypeInfo,&fStack_84);
											what = System_String.Format("corpse settled and never moved before removal (max {0:F1} mm after settling)",pIVar9);
											Wardraft_Dev_RemoteRespawnSelfTest.Check(__this_00,bVar4,what,in_x3);
											Wardraft_Dev_RemoteRespawnSelfTest.Check(__this_00,this._corpseGoneOnMessage_5__16,"corpse disappears on the frame the Respawned message arrives", in_x3);
											fVar30 = this._shownAt_5__21;
											fStack_84 = this._worstVisibleOff_5__19;
											bVar4 = fStack_84 < 0.1;
											pIVar9 = func_0x02600b74(float_TypeInfo,&fStack_84);
											pMVar12 = 0x0;
											pSVar11 = System_String.Format("living model only ever visible AT the spawn (worst {0:F2} m from it), shown {1}",pIVar9,pSVar11);
											Wardraft_Dev_RemoteRespawnSelfTest.Check(__this_00,0.0 <= fVar30 && bVar4,pSVar11,pMVar12);
											fVar30 = this._worstJump_5__20;
											fStack_88 = fVar30;
											pIVar9 = func_0x02600b74(float_TypeInfo,&fStack_88);
											pSVar11 = System_String.Format("no glide / jump while visible (biggest per-frame move {0:F3} m)",pIVar9);
											Wardraft_Dev_RemoteRespawnSelfTest.Check(__this_00,fVar30 < 0.05,pSVar11,pMVar12);
											pWVar18 = __this_00.state;
											if (pWVar18 != null) {
												if ((pWVar18._RevealWaits_k__BackingField == this._waits0_5__14 + 1) && (pWVar18._RevealTimeouts_k__BackingField == this._timeouts0_5__15)) {
													if (0.0 <= this._shownAt_5__21) {
														bVar4 = this._shownAt_5__21 - this._respawnAt_5__18 < 0.35;
													}
													else {
														bVar4 = false;
													}
												}
												else {
													bVar4 = false;
												}
												fStack_84 = 1.5;
												pIVar9 = func_0x02600b74(float_TypeInfo,&fStack_84);
												if (__this_00.state != null) {
													fStack_88 = (float)(__this_00.state._RevealTimeouts_k__BackingField - this._timeouts0_5__15);
													pIVar10 = func_0x02600b74(int_TypeInfo,&fStack_88);
													pMVar12 = 0x0;
													pSVar11 = System_String.Format("waited for the pose, not the {0} s timeout (timeouts +{1})",pIVar9,pIVar10);
													if (__this_00 != null) {
														Wardraft_Dev_RemoteRespawnSelfTest.Check(__this_00,bVar4,pSVar11,pMVar12);
														return false;
													}
												}
											}
										}
										else {
											pSVar20 = __this_00.report;
											fStack_84 = this._worstVisibleOff_5__19;
											pIVar9 = func_0x02600b74(float_TypeInfo,&fStack_84);
											fStack_88 = this._worstJump_5__20;
											pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_88);
											pSVar11 = System_String.Format("  INFO  old behaviour: model visible {0:F1} m away from the spawn (at / gliding from the corpse), biggest per-frame move while visible {1:F2} m, shown {2}",pIVar9,pIVar10, pSVar11);
											if (pSVar20 != null) {
												System_Text_StringBuilder.AppendLine(pSVar20,pSVar11);
												return false;
											}
										}
									}
								}
							}
						}
						else {
							pUVar16 = this._all_5__10;
							if (pUVar16 != null) {
								lVar26 = 0;
								lVar28 = 0;
								do {
									uVar1 = (uint)pUVar16.Length;
									uVar27 = (uint)lVar28;
									if ((int)uVar1 <= (int)uVar27) goto code_r0x02ae80e8;
									pUVar19 = this._settled_5__11;
									if (pUVar19 == null) break;
									if (((uint)pUVar19.Length <= uVar27) || (uVar1 <= uVar27)) {
		code_r0x02ae8630:
										ThrowIndexOutOfRangeException();
									}
									if (pUVar16[lVar28] == null) break;
									fVar30 = this._maxMove_5__12;
									fVar45 = *(float *)((long)&pUVar19[0].x + lVar26);
									fVar47 = *(float *)((long)&pUVar19[0].y + lVar26);
									fVar29 = *(float *)((long)&pUVar19[0].z + lVar26);
									UVar49 = UnityEngine_Transform.get_position(pUVar16[lVar28]);
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar45 = fVar45 - UVar49.x;
									fVar47 = fVar47 - UVar49.y;
									fVar29 = fVar29 - UVar49.z;
									pUVar16 = this._all_5__10;
									fVar45 = SQRT(fVar29 * fVar29 + fVar45 * fVar45 + fVar47 * fVar47);
									lVar28 = lVar28 + 1;
									if (fVar30 <= fVar45) {
										fVar30 = fVar45;
									}
									lVar26 = lVar26 + 0xc;
									this._maxMove_5__12 = fVar30;
								} while (pUVar16 != null);
							}
						}
					}
				}
			}
			goto code_r0x02ae862c;
		case 4:
			this.__1__state = -1;
			if (__this_00 == null) goto code_r0x02ae862c;
			pSVar8 = Wardraft_Dev_RemoteRespawnSelfTest.Frame(__this_00,method);
			this.__2__current = pSVar8;
			func_0x026009b8(&this.__2__current,pSVar8);
			iVar14 = 5;
			goto code_r0x02ae82f8;
		case 5:
			this.__1__state = -1;
			goto code_r0x02ae8000;
		case 6:
			this.__1__state = -1;
			if (((__this_00 == null) || (__this_00.state == null)) || (pUVar6 = Wardraft_Combat_PlayerCombatState.get_Head(__this_00.state), pUVar6 == null)) goto code_r0x02ae862c;
			UVar49 = UnityEngine_Transform.get_position(pUVar6);
			fVar47 = UVar49.z;
			fVar45 = UVar49.y;
			fVar30 = UVar49.x;
			bVar4 = Wardraft_Dev_RemoteRespawnSelfTest.get_Visible(__this_00,method_02);
			if (bVar4) {
				if (this._shownAt_5__21 < 0.0) {
					fVar29 = UnityEngine_Time.get_time();
					this._shownAt_5__21 = fVar29;
				}
				fVar29 = this._worstVisibleOff_5__19;
				fVar44 = (this._spawnHead_5__4).x;
				fVar46 = (this._spawnHead_5__4).y;
				fVar48 = (this._spawnHead_5__4).z;
				fVar44 = fVar30 - fVar44;
				fVar46 = fVar45 - fVar46;
				fVar48 = fVar47 - fVar48;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar44 = SQRT(fVar48 * fVar48 + fVar44 * fVar44 + fVar46 * fVar46);
				if (fVar29 <= fVar44) {
					fVar29 = fVar44;
				}
				this._worstVisibleOff_5__19 = fVar29;
				if (this._wasVisible_5__23 != false) {
					fVar29 = this._worstJump_5__20;
					fVar44 = (this._lastHead_5__22).x;
					fVar46 = (this._lastHead_5__22).y;
					fVar48 = (this._lastHead_5__22).z;
					fVar44 = fVar30 - fVar44;
					fVar46 = fVar45 - fVar46;
					fVar48 = fVar47 - fVar48;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar44 = SQRT(fVar48 * fVar48 + fVar44 * fVar44 + fVar46 * fVar46);
					if (fVar29 <= fVar44) {
						fVar29 = fVar44;
					}
					this._worstJump_5__20 = fVar29;
				}
			}
			(this._lastHead_5__22).x = fVar30;
			(this._lastHead_5__22).y = fVar45;
			(this._lastHead_5__22).z = fVar47;
			this._wasVisible_5__23 = bVar4;
			goto code_r0x02ae82c0;
		}
		if (fVar30 < this._t0_5__5) {
			pSVar8 = Wardraft_Dev_RemoteRespawnSelfTest.Frame(__this_00,pMVar12);
			this.__2__current = pSVar8;
			func_0x026009b8(&this.__2__current,pSVar8);
			this.__1__state = 1;
			return true;
		}
		bVar4 = Wardraft_Dev_RemoteRespawnSelfTest.get_Visible(__this_00,pMVar12);
		if (bVar4) {
			if ((__this_00.state == null) || (pUVar6 = Wardraft_Combat_PlayerCombatState.get_Head(__this_00.state), pUVar6 == null)) goto code_r0x02ae862c;
			UVar49 = UnityEngine_Transform.get_position(pUVar6);
			fVar47 = (this._alive_5__3).x;
			fVar45 = (this._alive_5__3).y;
			fVar30 = (this._alive_5__3).z;
			fVar47 = UVar49.x - fVar47;
			fVar45 = UVar49.y - fVar45;
			fVar30 = UVar49.z - fVar30;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (0.05 <= SQRT(fVar30 * fVar30 + fVar47 * fVar47 + fVar45 * fVar45)) goto code_r0x02ae79ec;
			if (__this_00.state == null) goto code_r0x02ae862c;
			bVar4 = __this_00.state._IsDead_k__BackingField == false;
		}
		else {
		code_r0x02ae79ec:
			bVar4 = false;
		}
		if ((__this_00.state != null) && (pUVar6 = Wardraft_Combat_PlayerCombatState.get_Head(__this_00.state), pUVar6 != null)) {
			UVar49 = UnityEngine_Transform.get_position(pUVar6);
			fVar47 = (this._alive_5__3).x;
			fVar45 = (this._alive_5__3).y;
			fVar30 = (this._alive_5__3).z;
			fVar47 = UVar49.x - fVar47;
			fVar45 = UVar49.y - fVar45;
			fVar30 = UVar49.z - fVar30;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fStack_84 = SQRT(fVar30 * fVar30 + fVar47 * fVar47 + fVar45 * fVar45);
			pIVar9 = func_0x02600b74(float_TypeInfo,&fStack_84);
			pSVar11 = System_String.Format("alive at the death spot, visible (head {0:F2} m off)",pIVar9);
			Wardraft_Dev_RemoteRespawnSelfTest.Check(__this_00,bVar4,pSVar11,in_x3);
			pWVar25 = this.a;
			pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
			UVar49 = pUVar17.zeroVector;
			if (cRam0000000005e09133 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09133 = '\x01';
				pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			if (pWVar25 != null) {
				uVar39 = (pUVar17.forwardVector).x;
				uVar40 = (pUVar17.forwardVector).y;
				uVar33 = (this._alive_5__3).x;
				uVar36 = (this._alive_5__3).y;
				uVar41 = NEON_fmov(0x40a00000,4);
				origin.y = (float)uVar36 + (float)uVar40 * (float)((ulong)uVar41 >> 0x20);
				origin.x = (float)uVar33 + (float)uVar39 * (float)uVar41;
				origin.z = (this._alive_5__3).z + (pUVar17.forwardVector).z * 5.0;
				Wardraft_Combat_CombatNetwork.ApplyLocalDamage(pWVar25,100,3,0,1,UVar49,pUVar17.forwardVector,origin,0,false, "GlockData",false,0,(Wardraft_Combat_Gore_GoreHit_o)0x0);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 2;
				return true;
			}
		}
		code_r0x02ae862c:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_RemoteRespawnSelfTest_<Scenario>d__40_System_Collections_IEnumerator_Reset__);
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
private sealed class RemoteRespawnSelfTest.<Test>d__39 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1407
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public RemoteRespawnSelfTest <>4__this; // 0x20
	private CombatNetwork <a>5__2; // 0x28
	private CombatNetwork <b>5__3; // 0x30
	private Vector3 <deathGround>5__4; // 0x38
	private Vector3 <spawnGround>5__5; // 0x44
	private float <headH>5__6; // 0x50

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
		MethodInfo *pMVar2;
		bool bVar3;
		Wardraft_Dev_RemoteRespawnSelfTest_FakeTransport_o *__this_00;
		Wardraft_Dev_RemoteRespawnSelfTest_FakeTransport_o *__this_01;
		System_Func_int__GunData__o **ppSVar4;
		System_Collections_Generic_List_CombatNetwork__o *pSVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		Wardraft_Dev_RemoteRespawnSelfTest_PoseSim_o *pWVar9;
		Wardraft_Combat_PlayerCombatState_o *pWVar10;
		System_Object_array *pSVar11;
		long lVar12;
		System_Collections_IEnumerator_o *pSVar13;
		System_Type_o *pSVar14;
		ulong uVar15;
		System_Reflection_MethodInfo_o *left;
		UnityEngine_GameObject_o *pUVar16;
		Il2CppObject *pIVar17;
		System_String_o *pSVar18;
		UnityEngine_SkinnedMeshRenderer_array *pUVar19;
		Wardraft_Dev_RemoteRespawnSelfTest_c *pWVar20;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Combat_CombatNetwork_o *in_x2;
		MethodInfo *pMVar21;
		MethodInfo *in_x3;
		MethodInfo *in_x5;
		int iVar22;
		Wardraft_Dev_RemoteRespawnSelfTest_StaticFields *pWVar23;
		Wardraft_Combat_CombatNetwork_array *pWVar24;
		UnityEngine_Vector3_StaticFields *pUVar25;
		Wardraft_Combat_CombatNetwork_StaticFields *pWVar26;
		UnityEngine_Object_o *pUVar27;
		System_Text_StringBuilder_o *pSVar28;
		Wardraft_Dev_RemoteRespawnSelfTest_o *__this_02;
		UnityEngine_GameObject_o **ppUVar29;
		Wardraft_Combat_PlayerCombatState_o **ppWVar30;
		Wardraft_Combat_CombatNetwork_o *pWVar31;
		UnityEngine_GameObject_o **ppUVar32;
		System_Func_int__GunData__o *pSVar33;
		Wardraft_Combat_CombatNetwork_o **ppWVar34;
		uint uVar35;
		Wardraft_Dev_RemoteRespawnSelfTest___c_o *pWVar36;
		Wardraft_Combat_CombatNetwork_o **ppWVar37;
		float fVar38;
		undefined8 uVar39;
		undefined4 uVar40;
		undefined4 uVar41;
		undefined4 uVar42;
		undefined4 uVar43;
		undefined4 uVar44;
		undefined4 uVar45;
		undefined4 uVar46;
		undefined4 uVar47;
		undefined4 uVar48;
		undefined4 uVar49;
		undefined4 uVar50;
		undefined4 uVar51;
		undefined4 uVar52;
		undefined4 uVar53;
		undefined4 uVar54;
		undefined4 uVar55;
		undefined4 uVar56;
		undefined4 uVar57;
		float fVar58;
		UnityEngine_Vector3_o deathGround;
		UnityEngine_Vector3_o deathGround_00;
		UnityEngine_Vector3_o UVar59;
		UnityEngine_Vector3_o xz_00;
		UnityEngine_Vector3_o spawnGround;
		UnityEngine_Vector3_o spawnGround_00;
		UnityEngine_Vector3_o spawnGround_01;
		int iStack_88;
		undefined1 auStack_84 [4];
		undefined1 auStack_80 [4];
		undefined1 auStack_7c [4];
		undefined1 auStack_78 [4];
		undefined1 auStack_74 [4];
		UnityEngine_Vector3_o xz;

		if (5 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar23 = Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo.static_fields;
			pWVar23._Running_k__BackingField = true;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar23 = Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo.static_fields;
			}
			pWVar26 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
			pWVar23.keepSanity = pWVar26.HitSanityChecks;
			pWVar26.HitSanityChecks = false;
			if (__this_02 != null) {
				__this_02.failures = 0;
				pSVar28 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				pMVar21 = 0x0;
				System_Text_StringBuilder.ctor(pSVar28,"=== Remote respawn self-test (what others see) ===\n");
				__this_02.report = pSVar28;
				func_0x026009b8(&__this_02.report,pSVar28);
				__this_00 =  func_0x02600c80(Wardraft_Dev_RemoteRespawnSelfTest_FakeTransport_TypeInfo);
				Wardraft_Dev_RemoteRespawnSelfTest_FakeTransport.ctor(__this_00,2,pMVar21);
				__this_01 =  func_0x02600c80(Wardraft_Dev_RemoteRespawnSelfTest_FakeTransport_TypeInfo);
				Wardraft_Dev_RemoteRespawnSelfTest_FakeTransport.ctor(__this_01,3,pMVar21);
				pWVar31 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo);
				Wardraft_Combat_CombatNetwork.ctor(pWVar31,__this_00,"RespawnTestA");
				if ((Wardraft_Dev_RemoteRespawnSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar33 = Wardraft_Dev_RemoteRespawnSelfTest_<>c.__9__39_1;
				if (pSVar33 == null) {
					if ((Wardraft_Dev_RemoteRespawnSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar36 = Wardraft_Dev_RemoteRespawnSelfTest_<>c.__9;
					pSVar33 = func_0x02600c80(System_Func<int,_GunData>_TypeInfo);
					System_Func<int,_object>.ctor(pSVar33,pWVar36, (longlong)Method_Wardraft_Dev_RemoteRespawnSelfTest_<>c_<Test>b__39_1__, 0x0);
					ppSVar4 = &Wardraft_Dev_RemoteRespawnSelfTest_<>c.__9__39_1;
					*ppSVar4 = pSVar33;
					func_0x026009b8(ppSVar4,pSVar33);
				}
				if (pWVar31 != null) {
					pWVar31.GunLookup = pSVar33;
					func_0x026009b8(&pWVar31.GunLookup,pSVar33);
					ppWVar34 = &this._a_5__2;
					*ppWVar34 = pWVar31;
					func_0x026009b8(ppWVar34,pWVar31);
					pWVar31 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo);
					pMVar21 = 0x0;
					Wardraft_Combat_CombatNetwork.ctor(pWVar31,__this_01,"RespawnTestB");
					if ((Wardraft_Dev_RemoteRespawnSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar33 = Wardraft_Dev_RemoteRespawnSelfTest_<>c.__9__39_2;
					if (pSVar33 == null) {
						if ((Wardraft_Dev_RemoteRespawnSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar36 = Wardraft_Dev_RemoteRespawnSelfTest_<>c.__9;
						pSVar33 =  func_0x02600c80(System_Func<int,_GunData>_TypeInfo);
						pMVar21 = 0x0;
						System_Func<int,_object>.ctor(pSVar33,pWVar36, (longlong)Method_Wardraft_Dev_RemoteRespawnSelfTest_<>c_<Test>b__39_2__, 0x0);
						ppSVar4 = &Wardraft_Dev_RemoteRespawnSelfTest_<>c.__9__39_2;
						*ppSVar4 = pSVar33;
						func_0x026009b8(ppSVar4,pSVar33);
					}
					if (pWVar31 != null) {
						pWVar31.GunLookup = pSVar33;
						func_0x026009b8(&pWVar31.GunLookup,pSVar33);
						ppWVar37 = &this._b_5__3;
						*ppWVar37 = pWVar31;
						func_0x026009b8(ppWVar37,pWVar31);
						pMVar2 = Method_System_Collections_Generic_List<CombatNetwork>_Add__;
						if ((__this_00 != null) && (pSVar5 = __this_00.peers, pSVar5 != null)) {
							pWVar31 = *ppWVar37;
							pWVar24 = pSVar5._items;
							pSVar5._version = pSVar5._version + 1;
							if (pWVar24 != null) {
								uVar1 = pSVar5._size;
								if (uVar1 < (uint)pWVar24.Length) {
									pSVar5._size = uVar1 + 1;
									pWVar24[(int)uVar1] = pWVar31;
									func_0x026009b8(pWVar24.m_Items + (int)uVar1);
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(pSVar5, pWVar31, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
								pMVar2 = Method_System_Collections_Generic_List<CombatNetwork>_Add__;
								if ((__this_01 != null) && (pSVar5 = __this_01.peers, pSVar5 != null)) {
									pWVar31 = *ppWVar34;
									pWVar24 = pSVar5._items;
									pSVar5._version = pSVar5._version + 1;
									if (pWVar24 != null) {
										uVar1 = pSVar5._size;
										if (uVar1 < (uint)pWVar24.Length) {
											pSVar5._size = uVar1 + 1;
											pWVar24[(int)uVar1] = pWVar31;
											func_0x026009b8(pWVar24.m_Items + (int)uVar1);
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(pSVar5, pWVar31, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
										}
										if ((System_Type_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pSVar14 =  func_0x02600e64("Fusion.NetworkTransform, Fusion.Runtime",Method_System_Type_GetType__, Method_Wardraft_Dev_RemoteRespawnSelfTest_<Test>d__39_MoveNext__);
										uVar15 = FUN_04b68db8(pSVar14,0,0);
										if ((uVar15 & 1) == 0) {
											bVar3 = false;
										}
										else {
											if (pSVar14 == null) break;
											left = System_Type.GetMethod(pSVar14,"Teleport");
											bVar3 = System_Reflection_MethodInfo.op_Inequality(left,null);
										}
										Wardraft_Dev_RemoteRespawnSelfTest.Check(__this_02,bVar3,"Fusion NetworkTransform still has its networked Teleport (snap) for the respawn",pMVar21);
										pUVar16 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
										UnityEngine_GameObject.ctor(pUVar16,"RemoteRespawnTest");
										ppUVar32 = &__this_02.holder;
										*ppUVar32 = pUVar16;
										func_0x026009b8(ppUVar32,pUVar16);
										if (*ppUVar32 != null) {
											UnityEngine_GameObject.SetActive(*ppUVar32,false);
											pIVar17 = UnityEngine_Resources.Load<object>("PhotonVR/Player",  Method_UnityEngine_Resources_Load<GameObject>__);
											if (*ppUVar32 != null) {
												pUVar6 = UnityEngine_GameObject.get_transform(*ppUVar32);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Object_TypeInfo);
												}
												pUVar16 =  UnityEngine_Object.Instantiate<object>(pIVar17,pUVar6,  Method_UnityEngine_Object_Instantiate<GameObject>__);
												ppUVar29 = &__this_02.remote;
												*ppUVar29 = pUVar16;
												func_0x026009b8(ppUVar29,pUVar16);
												if (*ppUVar29 != null) {
													UnityEngine_Object.set_name(*ppUVar29,"RemotePlayerA");
													if ((*ppUVar29 != null) && (pSVar11 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar29,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__), pSVar11 != null)) {
														uVar1 = (uint)pSVar11.Length;
														if (0 < (int)uVar1) {
															uVar35 = 0;
															do {
																if (uVar1 <= uVar35) goto code_r0x02ae99d0;
																pUVar27 = pSVar11[(int)uVar35];
																if ((pUVar27 == null) || (pSVar14 = System_Object.GetType(pUVar27), pSVar14 == null)) goto code_r0x02ae99cc;
																pSVar18 =  (*(pSVar14.klass.vtable)._7_unknown.methodPtr) (pSVar14,(pSVar14.klass.vtable)._7_unknown. method);
																bVar3 = System_String.op_Equality(pSVar18,"NetworkedPlayer");
																if ((bVar3) || ((((bVar3 = System_String.op_Equality(pSVar18,"VoiceNetworkObject"), bVar3 || (bVar3 = System_String.op_Equality(pSVar18,"PhotonVRPlayerName"), bVar3)) || (bVar3 = System_String.op_Equality(pSVar18,"Speaker"), bVar3)) || ((bVar3 = System_String.op_Equality(pSVar18,"VoiceSpeakerSetup"), bVar3 || (bVar3 = System_String.op_Equality(pSVar18,"PhotonVRPlayerBody"), bVar3)))))) {
																	if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	UnityEngine_Object.DestroyImmediate(pUVar27);
																}
																uVar1 = (uint)pSVar11.Length;
																uVar35 = uVar35 + 1;
															} while ((int)uVar35 < (int)uVar1);
														}
														if (*ppUVar32 != null) {
															UnityEngine_GameObject.SetActive(*ppUVar32,true);
															this.__2__current = 0x0;
															func_0x026009b8(&this.__2__current,0);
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
						}
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if (((__this_02 == null) || (__this_02.remote == null)) || (pUVar6 = UnityEngine_GameObject.get_transform(__this_02.remote), pUVar6 == null)) break;
			pUVar6 = UnityEngine_Transform.Find(pUVar6,"Head");
			if ((__this_02.remote == null) || (pUVar7 = UnityEngine_GameObject.get_transform(__this_02.remote), pUVar7 == null)) break;
			pUVar7 = UnityEngine_Transform.Find(pUVar7,"LeftHand");
			if ((__this_02.remote == null) || (pUVar8 = UnityEngine_GameObject.get_transform(__this_02.remote), pUVar8 == null)) break;
			pUVar8 = UnityEngine_Transform.Find(pUVar8,"RightHand");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			pMVar21 = 0x0;
			bVar3 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar3) {
				pWVar9 =  func_0x02600c80(Wardraft_Dev_RemoteRespawnSelfTest_PoseSim_TypeInfo);
				Wardraft_Dev_RemoteRespawnSelfTest_PoseSim.ctor(pWVar9,pUVar6,pMVar21);
				__this_02.headView = pWVar9;
				func_0x026009b8(&__this_02.headView,pWVar9);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar21 = 0x0;
			bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
			if (bVar3) {
				pWVar9 =  func_0x02600c80(Wardraft_Dev_RemoteRespawnSelfTest_PoseSim_TypeInfo);
				Wardraft_Dev_RemoteRespawnSelfTest_PoseSim.ctor(pWVar9,pUVar7,pMVar21);
				__this_02.leftView = pWVar9;
				func_0x026009b8(&__this_02.leftView,pWVar9);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar21 = 0x0;
			bVar3 = UnityEngine_Object.op_Inequality(pUVar8,null);
			if (bVar3) {
				pWVar9 =  func_0x02600c80(Wardraft_Dev_RemoteRespawnSelfTest_PoseSim_TypeInfo);
				Wardraft_Dev_RemoteRespawnSelfTest_PoseSim.ctor(pWVar9,pUVar8,pMVar21);
				__this_02.rightView = pWVar9;
				func_0x026009b8(&__this_02.rightView,pWVar9);
			}
			if (__this_02.remote == null) break;
			pWVar10 =  UnityEngine_GameObject.GetComponentInChildren<object>(__this_02.remote,true,  Method_UnityEngine_GameObject_GetComponentInChildren<PlayerCombatState>__);
			ppWVar30 = &__this_02.state;
			*ppWVar30 = pWVar10;
			func_0x026009b8(ppWVar30,pWVar10);
			if (((__this_02.headView != null) && (__this_02.leftView != null)) && (__this_02.rightView != null)) {
				pWVar10 = *ppWVar30;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(pWVar10,null);
				if (!bVar3) {
					pWVar10 = *ppWVar30;
					if (pWVar10 == null) break;
					if (pWVar10._IsLocal_k__BackingField == false) {
						pMVar21 = 0x0;
						Wardraft_Combat_PlayerCombatState.Init(pWVar10,this._b_5__3,2,false);
						if (*ppWVar30 != null) {
							pUVar19 =  UnityEngine_Component.GetComponentsInChildren<object>(*ppWVar30,true,  Method_UnityEngine_Component_GetComponentsInChildren<SkinnedMeshRenderer>__);
							__this_02.renderers = pUVar19;
							func_0x026009b8(&__this_02.renderers,pUVar19);
							if (__this_02.state != null) {
								pIVar17 = UnityEngine_Component.GetComponent<object>(__this_02.state,  Method_UnityEngine_Component_GetComponent<PlayerCombatState_IRespawnPoseGate>__);
								pWVar31 = "the remote model has the network pose gate (PlayerModelNetwork)";
								Wardraft_Dev_RemoteRespawnSelfTest.Check(__this_02,pIVar17 != 0x0,"the remote model has the network pose gate (PlayerModelNetwork)",pMVar21);
								pWVar20 = Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo;
								if ((Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo._2).cctor_finished == 0) {
									pWVar20 = func_0x02600b6c();
								}
								xz.z = 44.0;
								xz.x = -6.0;
								xz.y = 0.0;
								UVar59 = Wardraft_Dev_RemoteRespawnSelfTest.<Test>g__Ground_39_0(xz,pWVar20);
								(this._deathGround_5__4).x = UVar59.x;
								(this._deathGround_5__4).y = UVar59.y;
								(this._deathGround_5__4).z = UVar59.z;
								xz_00.z = 58.0;
								xz_00.x = 14.0;
								xz_00.y = 0.0;
								UVar59 = Wardraft_Dev_RemoteRespawnSelfTest.<Test>g__Ground_39_0(xz_00,method_00);
								(this._spawnGround_5__5).x = UVar59.x;
								(this._spawnGround_5__5).y = UVar59.y;
								(this._spawnGround_5__5).z = UVar59.z;
								this._headH_5__6 = 1.45;
								pSVar13 = Wardraft_Dev_RemoteRespawnSelfTest.Scenario(__this_02,this._a_5__2,pWVar31,this._deathGround_5__4, UVar59,1.45,0,"Respawned message BEFORE the pose packet",in_x5);
								this.__2__current = pSVar13;
								func_0x026009b8(&this.__2__current,pSVar13);
								iVar22 = 2;
								goto code_r0x02ae9250;
							}
						}
						break;
					}
				}
			}
			pSVar11 = func_0x02600adc(object___TypeInfo,5);
			auStack_74[0] = __this_02.headView != 0x0;
			pIVar17 = func_0x02600b74(bool_TypeInfo,auStack_74);
			if (pSVar11 == null) break;
			if ((pIVar17 != null) && (lVar12 = func_0x02600b70(pIVar17,(((pSVar11.obj).klass)._1).element_class), lVar12 == 0))
			{
		code_r0x02ae99d4:
				uVar39 = func_0x02600cac();
				FUN_02600b5c(uVar39,0);
			}
			if ((int)pSVar11.Length == 0) {
		code_r0x02ae99d0:
				ThrowIndexOutOfRangeException();
			}
			pSVar11[0] = pIVar17;
			func_0x026009b8(pSVar11.m_Items,pIVar17);
			auStack_78[0] = __this_02.leftView != 0x0;
			pIVar17 = func_0x02600b74(bool_TypeInfo,auStack_78);
			if ((pIVar17 != null) && (lVar12 = func_0x02600b70(pIVar17,(((pSVar11.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02ae99d4;
			if ((uint)pSVar11.Length < 2) goto code_r0x02ae99d0;
			pSVar11[1] = pIVar17;
			func_0x026009b8(pSVar11.m_Items + 1,pIVar17);
			auStack_7c[0] = __this_02.rightView != 0x0;
			pIVar17 = func_0x02600b74(bool_TypeInfo,auStack_7c);
			if ((pIVar17 != null) && (lVar12 = func_0x02600b70(pIVar17,(((pSVar11.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02ae99d4;
			if ((uint)pSVar11.Length < 3) goto code_r0x02ae99d0;
			pSVar11[2] = pIVar17;
			func_0x026009b8(pSVar11.m_Items + 2,pIVar17);
			pWVar10 = *ppWVar30;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			auStack_80[0] = UnityEngine_Object.op_Inequality(pWVar10,null);
			pIVar17 = func_0x02600b74(bool_TypeInfo,auStack_80);
			if ((pIVar17 != null) && (lVar12 = func_0x02600b70(pIVar17,(((pSVar11.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02ae99d4;
			if ((uint)pSVar11.Length < 4) goto code_r0x02ae99d0;
			pSVar11[3] = pIVar17;
			func_0x026009b8(pSVar11.m_Items + 3,pIVar17);
			bVar3 = UnityEngine_Object.op_Inequality(*ppWVar30,null);
			pSVar18 = "remote copy: head {0}, hands {1}/{2}, combat {3}, not mine {4}";
			if (bVar3) {
				if (*ppWVar30 == null) break;
				auStack_84[0] = (*ppWVar30)._IsLocal_k__BackingField == false;
			}
			else {
				auStack_84[0] = false;
			}
			pIVar17 = func_0x02600b74(bool_TypeInfo,auStack_84);
			if ((pIVar17 != null) && (lVar12 = func_0x02600b70(pIVar17,(((pSVar11.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02ae99d4;
			if ((uint)pSVar11.Length < 5) goto code_r0x02ae99d0;
			pSVar11[4] = pIVar17;
			func_0x026009b8(pSVar11.m_Items + 4,pIVar17);
			pSVar18 = System_String.Format(pSVar18,pSVar11);
			Wardraft_Dev_RemoteRespawnSelfTest.Check(__this_02,false,pSVar18,in_x3);
			goto code_r0x02ae9638;
		case 2:
			this.__1__state = -1;
			pWVar31 = this._a_5__2;
			uVar52 = (this._deathGround_5__4).x;
			uVar55 = (this._deathGround_5__4).y;
			fVar58 = (this._deathGround_5__4).z;
			if (__this_02 != null) {
				uVar40 = (this._spawnGround_5__5).x;
				uVar43 = (this._spawnGround_5__5).y;
				pUVar25 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar38 = (pUVar25.rightVector).z;
				uVar46 = (pUVar25.rightVector).x;
				uVar49 = (pUVar25.rightVector).y;
				deathGround.z = fVar58 + fVar38 + fVar38;
				uVar39 = NEON_fmov(0xc0400000,4);
				deathGround.x = (float)uVar52 + (float)uVar46 + (float)uVar46;
				spawnGround.z = (this._spawnGround_5__5).z + fVar38 * -3.0;
				spawnGround.x = (float)uVar40 + (float)uVar46 * (float)uVar39;
				deathGround.y = (float)uVar55 + (float)uVar49 + (float)uVar49;
				spawnGround.y = (float)uVar43 + (float)uVar49 * (float)((ulong)uVar39 >> 0x20);
				pSVar13 = Wardraft_Dev_RemoteRespawnSelfTest.Scenario(__this_02,pWVar31,in_x2,deathGround,spawnGround,this._headH_5__6,1, "pose packet BEFORE the Respawned message",in_x5);
				this.__2__current = pSVar13;
				func_0x026009b8(&this.__2__current,pSVar13);
				this.__1__state = 3;
				return true;
			}
			break;
		case 3:
			this.__1__state = -1;
			pWVar31 = this._a_5__2;
			uVar53 = (this._deathGround_5__4).x;
			uVar56 = (this._deathGround_5__4).y;
			fVar58 = (this._deathGround_5__4).z;
			if (__this_02 != null) {
				uVar41 = (this._spawnGround_5__5).x;
				uVar44 = (this._spawnGround_5__5).y;
				pUVar25 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar38 = (pUVar25.forwardVector).z;
				uVar47 = (pUVar25.forwardVector).x;
				uVar50 = (pUVar25.forwardVector).y;
				deathGround_00.z = fVar58 + fVar38 + fVar38;
				uVar39 = NEON_fmov(0x40400000,4);
				deathGround_00.x = (float)uVar53 + (float)uVar47 + (float)uVar47;
				spawnGround_00.z = (this._spawnGround_5__5).z + fVar38 * 3.0;
				spawnGround_00.x = (float)uVar41 + (float)uVar47 * (float)uVar39;
				deathGround_00.y = (float)uVar56 + (float)uVar50 + (float)uVar50;
				spawnGround_00.y = (float)uVar44 + (float)uVar50 * (float)((ulong)uVar39 >> 0x20);
				pSVar13 = Wardraft_Dev_RemoteRespawnSelfTest.Scenario(__this_02,pWVar31,in_x2,deathGround_00,spawnGround_00,this._headH_5__6,2,"both in the same frame",in_x5);
				this.__2__current = pSVar13;
				func_0x026009b8(&this.__2__current,pSVar13);
				iVar22 = 4;
		code_r0x02ae9250:
				this.__1__state = iVar22;
				return true;
			}
			break;
		case 4:
			this.__1__state = -1;
			pWVar31 = this._a_5__2;
			uVar54 = (this._deathGround_5__4).x;
			uVar57 = (this._deathGround_5__4).y;
			fVar58 = (this._deathGround_5__4).z;
			if (__this_02 != null) {
				uVar42 = (this._spawnGround_5__5).x;
				uVar45 = (this._spawnGround_5__5).y;
				pUVar25 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar38 = (pUVar25.forwardVector).z;
				uVar48 = (pUVar25.forwardVector).x;
				uVar51 = (pUVar25.forwardVector).y;
				UVar59.z = fVar58 - (fVar38 + fVar38);
				uVar39 = NEON_fmov(0xc0400000,4);
				UVar59.x = (float)uVar54 - ((float)uVar48 + (float)uVar48);
				spawnGround_01.z = (this._spawnGround_5__5).z + fVar38 * -3.0;
				spawnGround_01.x = (float)uVar42 + (float)uVar48 * (float)uVar39;
				UVar59.y = (float)uVar57 - ((float)uVar51 + (float)uVar51);
				spawnGround_01.y = (float)uVar45 + (float)uVar51 * (float)((ulong)uVar39 >> 0x20);
				pSVar13 = Wardraft_Dev_RemoteRespawnSelfTest.Scenario(__this_02,pWVar31,in_x2,UVar59,spawnGround_01,this._headH_5__6,3, "BASELINE without the fix (no spawn head = old behaviour), info only",in_x5);
				this.__2__current = pSVar13;
				func_0x026009b8(&this.__2__current,pSVar13);
				iVar22 = 5;
				goto code_r0x02ae9250;
			}
			break;
		case 5:
			this.__1__state = -1;
			if (__this_02 == null) break;
		code_r0x02ae9638:
			pUVar27 = __this_02.holder;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar27,null);
			if (bVar3) {
				pUVar27 = __this_02.holder;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(pUVar27);
			}
			pSVar28 = __this_02.report;
			pSVar18 = "ALL PASSED";
			if (__this_02.failures != 0) {
				iStack_88 = __this_02.failures;
				pIVar17 = func_0x02600b74(int_TypeInfo,&iStack_88);
				pSVar18 = System_String.Format("{0} FAILED",pIVar17);
			}
			if (pSVar28 != null) {
				System_Text_StringBuilder.AppendLine(pSVar28,pSVar18);
				pSVar28 = __this_02.report;
				if (pSVar28 != null) {
					pSVar18 =  (*(pSVar28.klass.vtable)._3_ToString.methodPtr) (pSVar28,(pSVar28.klass.vtable)._3_ToString.method);
					if ((Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo);
					}
					if ((Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_RemoteRespawnSelfTest._LastReport_k__BackingField = pSVar18;
					func_0x026009b8(Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo.static_fields,pSVar18);
					iVar22 = __this_02.failures;
					if ((Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar20 = Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo;
					Wardraft_Dev_RemoteRespawnSelfTest._Failures_k__BackingField = iVar22;
					if ((pWVar20._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar20 = Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo;
					}
					pSVar18 = pWVar20.static_fields._LastReport_k__BackingField;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar18);
					bVar3 = Wardraft_Dev_RemoteRespawnSelfTest.keepSanity;
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_CombatNetwork.HitSanityChecks = bVar3;
					if ((Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_RemoteRespawnSelfTest._Running_k__BackingField = false;
					return false;
				}
			}
		}
		code_r0x02ae99cc:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_RemoteRespawnSelfTest_<Test>d__39_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class RemoteRespawnSelfTest : MonoBehaviour // TypeDefIndex: 1408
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
	public const float PoseSendRate = 20;
	private GameObject holder; // 0x30
	private GameObject remote; // 0x38
	private RemoteRespawnSelfTest.PoseSim headView; // 0x40
	private RemoteRespawnSelfTest.PoseSim leftView; // 0x48
	private RemoteRespawnSelfTest.PoseSim rightView; // 0x50
	private int teleportCounter; // 0x58
	private PlayerCombatState state; // 0x60
	private SkinnedMeshRenderer[] renderers; // 0x68
	private Vector3 headPos; // 0x70
	private Vector3 leftPos; // 0x7C
	private Vector3 rightPos; // 0x88
	private Quaternion headRot; // 0x94
	private float nextPacket; // 0xA4

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }
	private bool Visible { get; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_RemoteRespawnSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_RemoteRespawnSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_RemoteRespawnSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_RemoteRespawnSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_RemoteRespawnSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_RemoteRespawnSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_RemoteRespawnSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_RemoteRespawnSelfTest._Running_k__BackingField != false)
		{
			return;
		}
		pSVar1 = Wardraft_Dev_RemoteRespawnSelfTest.Test(this,method);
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
		Wardraft_Dev_RemoteRespawnSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_RemoteRespawnSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo.static_fields;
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

	private bool get_Visible()
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_GameObject_o *__this_00;
		int iVar3;
		ulong uVar4;
		UnityEngine_Object_o *x;
		UnityEngine_SkinnedMeshRenderer_array *pUVar5;
		bool bVar6;
		ulong uVar7;

		pUVar5 = this.renderers;
		if (pUVar5 != null) {
			iVar3 = (int)pUVar5.Length;
			bVar6 = 0 < iVar3;
			if (0 < iVar3) {
				uVar7 = 0;
				uVar4 = pUVar5.Length & 0xffffffff;
				do {
					x = pUVar5[uVar7];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						if (x == null) goto LAB_02ae60a8;
						bVar2 = UnityEngine_Renderer.get_enabled(x);
						if (bVar2) {
							__this_00 = UnityEngine_Component.get_gameObject(x);
							if (__this_00 == null) goto LAB_02ae60a8;
							bVar2 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
							if ((bVar2) && (bVar2 = UnityEngine_Renderer.get_forceRenderingOff(x), !bVar2)) {
								return bVar6;
							}
						}
					}
					uVar1 = (uint)pUVar5.Length;
					uVar4 = (ulong)uVar1;
					uVar7 = uVar7 + 1;
					bVar6 = (long)uVar7 < (long)(int)uVar1;
				} while ((long)uVar7 < (long)(int)uVar1);
			}
			return bVar6;
		}
		LAB_02ae60a8:
		ThrowNullReferenceException();
	}

	private void Pose(Vector3 head, Vector3 forward)
	{
		UnityEngine_Vector3_c *pUVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		UnityEngine_Vector3_StaticFields *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o forward_00;
		UnityEngine_Quaternion_o UVar15;

		fVar10 = forward.z;
		fVar11 = forward.y;
		fVar12 = forward.x;
		fVar7 = head.z;
		fVar5 = head.y;
		fVar3 = head.x;
		(this.headPos).x = fVar3;
		(this.headPos).y = fVar5;
		(this.headPos).z = fVar7;
		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar9 = (pUVar2.upVector).x;
		fVar14 = (pUVar2.upVector).y;
		fVar13 = (pUVar2.upVector).z;
		fVar4 = fVar13 * fVar13 + fVar9 * fVar9 + fVar14 * fVar14;
		if (UnityEngine_Mathf.Epsilon <= fVar4) {
			fVar6 = fVar10 * fVar13 + fVar12 * fVar9 + fVar11 * fVar14;
			fVar12 = fVar12 - (fVar9 * fVar6) / fVar4;
			fVar11 = fVar11 - (fVar14 * fVar6) / fVar4;
			fVar10 = fVar10 - (fVar13 * fVar6) / fVar4;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		fVar9 = SQRT(fVar10 * fVar10 + fVar12 * fVar12 + fVar11 * fVar11);
		if (fVar9 <= 1e-05) {
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar12 = (pUVar2.zeroVector).x;
			fVar11 = (pUVar2.zeroVector).y;
			fVar10 = (pUVar2.zeroVector).z;
		}
		else {
			fVar12 = fVar12 / fVar9;
			fVar11 = fVar11 / fVar9;
			fVar10 = fVar10 / fVar9;
		}
		if (fVar12 * fVar12 + fVar11 * fVar11 + fVar10 * fVar10 < 0.01) {
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar12 = (pUVar2.forwardVector).x;
			fVar11 = (pUVar2.forwardVector).y;
			fVar10 = (pUVar2.forwardVector).z;
		}
		forward_00.y = fVar11;
		forward_00.x = fVar12;
		forward_00.z = fVar10;
		UVar15 = UnityEngine_Quaternion.LookRotation(forward_00);
		(this.headRot).x = UVar15.x;
		(this.headRot).y = UVar15.y;
		(this.headRot).z = UVar15.z;
		(this.headRot).w = UVar15.w;
		pUVar1 = UnityEngine_Vector3_TypeInfo;
		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar9 = (pUVar2.upVector).x;
		fVar13 = (pUVar2.upVector).y;
		fVar14 = (pUVar2.upVector).z;
		fVar6 = (fVar10 * fVar13 - fVar11 * fVar14) * 0.25;
		fVar8 = (fVar12 * fVar14 - fVar10 * fVar9) * 0.25;
		fVar4 = (fVar11 * fVar9 - fVar12 * fVar13) * 0.25;
		(this.leftPos).x = (fVar12 * 0.25 + (fVar3 - fVar9 * 0.55)) - fVar6;
		(this.leftPos).y = (fVar11 * 0.25 + (fVar5 - fVar13 * 0.55)) - fVar8;
		(this.leftPos).z = (fVar10 * 0.25 + (fVar7 - fVar14 * 0.55)) - fVar4;
		pUVar2 = pUVar1.static_fields;
		fVar9 = (pUVar2.upVector).y;
		fVar13 = (pUVar2.upVector).z;
		(this.rightPos).x = fVar6 + fVar12 * 0.25 + (fVar3 - (pUVar2.upVector).x * 0.55);
		(this.rightPos).y = fVar8 + fVar11 * 0.25 + (fVar5 - fVar9 * 0.55);
		(this.rightPos).z = fVar4 + fVar10 * 0.25 + (fVar7 - fVar13 * 0.55);
		return;
	}

	private void Packet()
	{
		MethodInfo *in_x2;
		float fVar1;

		if (this.headView != null) {
			Wardraft_Dev_RemoteRespawnSelfTest_PoseSim.Receive(this.headView,this.headPos,this.headRot,this.teleportCounter,in_x2);
			if (this.leftView != null) {
				Wardraft_Dev_RemoteRespawnSelfTest_PoseSim.Receive(this.leftView,this.leftPos,this.headRot,this.teleportCounter,in_x2);
				if (this.rightView != null) {
					Wardraft_Dev_RemoteRespawnSelfTest_PoseSim.Receive(this.rightView,this.rightPos,this.headRot,this.teleportCounter,in_x2);
					fVar1 = UnityEngine_Time.get_time();
					this.nextPacket = fVar1 + 0.05;
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OwnerTeleport()
	{
		this.teleportCounter = this.teleportCounter + 1;
		return;
	}

	[IteratorStateMachine(typeof(RemoteRespawnSelfTest.<Frame>d__38))]
	private IEnumerator Frame()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_RemoteRespawnSelfTest_<Frame>d__38_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(RemoteRespawnSelfTest.<Test>d__39))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_RemoteRespawnSelfTest_<Test>d__39_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(RemoteRespawnSelfTest.<Scenario>d__40))]
	private IEnumerator Scenario(CombatNetwork a, CombatNetwork b, Vector3 deathGround, Vector3 spawnGround, float headH, int order, string what)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_RemoteRespawnSelfTest_<Scenario>d__40_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		__this_00[3].monitor = a;
		func_0x026009b8(&__this_00[3].monitor,a);
		*(float *)((long)&__this_00[2].klass + 4) = deathGround.x;
		*(float *)&__this_00[2].monitor = deathGround.y;
		*(float *)&__this_00[2].field_0x14 = spawnGround.x;
		*(float *)&__this_00[3].klass = spawnGround.y;
		*(float *)((long)&__this_00[3].klass + 4) = spawnGround.z;
		*(float *)((long)&__this_00[2].monitor + 4) = deathGround.z;
		*(float *)&__this_00[2].field_0x10 = headH;
		*(int *)&__this_00[2].klass = order;
		*(System_String_o **)&__this_00[1].field_0x10 = what;
		func_0x026009b8(&__this_00[1].field_0x10,what);
		return __this_00;
	}

	public void .ctor()
	{
		float fVar1;
		float fVar2;
		float fVar3;
		UnityEngine_Quaternion_StaticFields *pUVar4;

		pUVar4 = UnityEngine_Quaternion_TypeInfo.static_fields;
		fVar1 = (pUVar4.identityQuaternion).w;
		fVar2 = (pUVar4.identityQuaternion).x;
		fVar3 = (pUVar4.identityQuaternion).y;
		(this.headRot).z = (pUVar4.identityQuaternion).z;
		(this.headRot).w = fVar1;
		(this.headRot).x = fVar2;
		(this.headRot).y = fVar3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Dev_RemoteRespawnSelfTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_RemoteRespawnSelfTest_TypeInfo.static_fields,"");
		Wardraft_Dev_RemoteRespawnSelfTest.keepSanity = true;
		return;
	}

	[CompilerGenerated]
	internal static Vector3 <Test>g__Ground|39_0(Vector3 xz)
	{
		bool bVar1;
		int layerMask;
		UnityEngine_Vector3_StaticFields *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_RaycastHit_o UStack_90;

		fVar4 = xz.z;
		fVar3 = xz.x;
		UStack_90.m_UV.y = 0.0;
		UStack_90.m_Collider = 0;
		UStack_90.m_UV.x = 0.0;
		UStack_90.m_Point.z = 0.0;
		UStack_90.m_Normal.x = 0.0;
		UStack_90.m_Point.x = 0.0;
		UStack_90.m_Point.y = 0.0;
		UStack_90.m_FaceID = 0;
		UStack_90.m_Distance = 0.0;
		UStack_90.m_Normal.y = 0.0;
		UStack_90.m_Normal.z = 0.0;
		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar5 = (pUVar2.upVector).x;
		fVar6 = (pUVar2.upVector).y;
		fVar7 = (pUVar2.upVector).z;
		if (cRam0000000005e09130 == '\0') {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
			cRam0000000005e09130 = '\x01';
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		}
		UVar8 = pUVar2.downVector;
		if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		layerMask = Wardraft_Combat_PlayerCombatState.get_GroundMask();
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo);
		}
		origin.y = xz.y + fVar6 * 60.0;
		origin.x = fVar3 + fVar5 * 60.0;
		origin.z = fVar4 + fVar7 * 60.0;
		bVar1 = UnityEngine_Physics.Raycast(origin,UVar8,&UStack_90,120.0,layerMask,1);
		if (bVar1) {
			UVar8 = UnityEngine_RaycastHit.get_point(&UStack_90);
			fVar4 = UVar8.z;
			fVar5 = UVar8.y;
			fVar3 = UVar8.x;
		}
		else {
			fVar5 = 2.27;
		}
		UVar8.y = fVar5;
		UVar8.x = fVar3;
		UVar8.z = fVar4;
		return UVar8;
	}
}

