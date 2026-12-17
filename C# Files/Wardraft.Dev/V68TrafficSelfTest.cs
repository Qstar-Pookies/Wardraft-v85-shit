// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct V68TrafficSelfTest.Profile // TypeDefIndex: 1520
{
	// Fields
	public string name; // 0x0
	public float headPos; // 0x8
	public float headHz; // 0xC
	public float headRotDeg; // 0x10
	public float headRotHz; // 0x14
	public float handPos; // 0x18
	public float handHz; // 0x1C
	public float handRotDeg; // 0x20
	public float noisePos; // 0x24
	public float noiseRotDeg; // 0x28
	public int gunHands; // 0x2C
	public float supportWobble; // 0x30
}

// Namespace: 
public struct V68TrafficSelfTest.SimResult // TypeDefIndex: 1521
{
	// Fields
	public double wordsPerTick; // 0x0
	public double objectsPerTick; // 0x8
	public double meanPosMm; // 0x10
	public double maxPosMm; // 0x18
	public double meanRotDeg; // 0x20
	public double maxRotDeg; // 0x28
	public double holdWordsPerTick; // 0x30
	public double fingerWordsPerTick; // 0x38
}

// Namespace: 
[CompilerGenerated]
private struct V68TrafficSelfTest.<>c__DisplayClass20_0 // TypeDefIndex: 1522
{
	// Fields
	public Random rnd; // 0x0
}

// Namespace: 
[CompilerGenerated]
private sealed class V68TrafficSelfTest.<PartB>d__30 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1523
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public V68TrafficSelfTest <>4__this; // 0x20
	private NetworkedPlayer <me>5__2; // 0x28
	private Transform <src>5__3; // 0x30
	private Transform <dst>5__4; // 0x38
	private float <maxGap>5__5; // 0x40
	private float <maxAng>5__6; // 0x44
	private float <srcTravel>5__7; // 0x48
	private Vector3 <last>5__8; // 0x4C
	private int <writes>5__9; // 0x58
	private Vector3 <lastDst>5__10; // 0x5C
	private int <i>5__11; // 0x68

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
		ushort uVar1;
		UnityEngine_Vector3_o pos;
		UnityEngine_Quaternion_o rot;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		Il2CppType *handle;
		bool bVar6;
		bool bVar7;
		System_Object_array *args;
		Il2CppObject *pIVar8;
		System_String_o *pSVar9;
		System_Type_o *__this_00;
		System_Reflection_MethodInfo_o *__this_01;
		undefined8 uVar10;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__o *pSVar11;
		VirtualInvokeData *pVVar12;
		long *plVar13;
		undefined8 *puVar14;
		UnityEngine_GameObject_o *pUVar15;
		UnityEngine_Transform_o *pUVar16;
		UnityEngine_Object_o *pUVar17;
		int iVar18;
		UnityEngine_Vector3_StaticFields *pUVar19;
		UnityEngine_Quaternion_StaticFields *pUVar20;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__c *pSVar21;
		long lVar22;
		undefined4 uVar24;
		undefined4 uVar25;
		ulong uVar23;
		int *piVar26;
		Wardraft_Dev_V68TrafficSelfTest_o *__this_02;
		System_Text_StringBuilder_o *__this_03;
		Wardraft_Network_NetworkedPlayer_o **ppWVar27;
		Wardraft_Network_FusionSession_o *x;
		Wardraft_Network_NetworkedPlayer_o *pWVar28;
		UnityEngine_Transform_o *pUVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		UnityEngine_Vector3_o UVar39;
		UnityEngine_Vector3_o UVar40;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Quaternion_o UVar41;
		UnityEngine_Quaternion_o UVar42;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o rotation_00;
		float fStack_a0;
		float fStack_9c;
		int iStack_98;
		float fStack_94;

		iVar18 = this.__1__state;
		__this_02 = this.__4__this;
		if (iVar18 == 2) {
			this.__1__state = -1;
			if (this._dst_5__4 == null) goto LAB_02b58acc;
			fVar30 = this._maxGap_5__5;
			UVar39 = UnityEngine_Transform.get_position(this._dst_5__4);
			if (this._src_5__3 == null) goto LAB_02b58acc;
			UVar40 = UnityEngine_Transform.get_position(this._src_5__3);
			fVar38 = UVar39.x - UVar40.x;
			fVar32 = UVar39.y - UVar40.y;
			fVar31 = UVar39.z - UVar40.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar31 = SQRT(fVar31 * fVar31 + fVar38 * fVar38 + fVar32 * fVar32);
			if (fVar30 <= fVar31) {
				fVar30 = fVar31;
			}
			this._maxGap_5__5 = fVar30;
			if (this._dst_5__4 == null) goto LAB_02b58acc;
			fVar30 = this._maxAng_5__6;
			UVar41 = UnityEngine_Transform.get_rotation(this._dst_5__4);
			if (this._src_5__3 == null) goto LAB_02b58acc;
			UVar42 = UnityEngine_Transform.get_rotation(this._src_5__3);
			fVar31 = Wardraft_Network_NetDeadband.AngleDeg(UVar41,UVar42);
			if (fVar30 <= fVar31) {
				fVar30 = fVar31;
			}
			this._maxAng_5__6 = fVar30;
			if (this._src_5__3 == null) goto LAB_02b58acc;
			fVar32 = this._srcTravel_5__7;
			UVar39 = UnityEngine_Transform.get_position(this._src_5__3);
			fVar38 = (this._last_5__8).x;
			fVar31 = (this._last_5__8).y;
			fVar30 = (this._last_5__8).z;
			fVar38 = UVar39.x - fVar38;
			fVar31 = UVar39.y - fVar31;
			fVar30 = UVar39.z - fVar30;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this._srcTravel_5__7 = fVar32 + SQRT(fVar38 * fVar38 + fVar31 * fVar31 + fVar30 * fVar30);
			if (this._src_5__3 == null) goto LAB_02b58acc;
			UVar39 = UnityEngine_Transform.get_position(this._src_5__3);
			pUVar29 = this._dst_5__4;
			(this._last_5__8).x = UVar39.x;
			(this._last_5__8).y = UVar39.y;
			(this._last_5__8).z = UVar39.z;
			if (pUVar29 == null) goto LAB_02b58acc;
			UVar39 = UnityEngine_Transform.get_position(pUVar29);
			fVar30 = UVar39.x - (this._lastDst_5__10).x;
			fVar31 = UVar39.y - (this._lastDst_5__10).y;
			fVar32 = UVar39.z - (this._lastDst_5__10).z;
			if (9.9999994e-11 <= fVar32 * fVar32 + fVar30 * fVar30 + fVar31 * fVar31) {
				this._writes_5__9 = this._writes_5__9 + 1;
				if (this._dst_5__4 == null) goto LAB_02b58acc;
				UVar39 = UnityEngine_Transform.get_position(this._dst_5__4);
				(this._lastDst_5__10).x = UVar39.x;
				(this._lastDst_5__10).y = UVar39.y;
				(this._lastDst_5__10).z = UVar39.z;
			}
			iVar18 = this._i_5__11 + 1;
			this._i_5__11 = iVar18;
			if (0x77 < iVar18) {
				if (__this_02 == null) goto LAB_02b58acc;
				__this_03 = __this_02.r;
				args = func_0x02600adc(object___TypeInfo,4);
				fStack_94 = this._srcTravel_5__7 * 1000.0;
				pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_94);
				if (args == null) goto LAB_02b58acc;
				if ((pIVar8 != null) && (lVar22 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar22 == 0)) {
		LAB_02b57d7c:
					uVar10 = func_0x02600cac();
					FUN_02600b5c(uVar10,0);
				}
				if ((int)args.Length == 0) {
		LAB_02b57d78:
					ThrowIndexOutOfRangeException();
				}
				args[0] = pIVar8;
				func_0x026009b8(args.m_Items,pIVar8);
				iStack_98 = this._writes_5__9;
				pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_98);
				if ((pIVar8 != null) && (lVar22 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar22 == 0)) goto LAB_02b57d7c;
				if ((uint)args.Length < 2) goto LAB_02b57d78;
				args[1] = pIVar8;
				func_0x026009b8(args.m_Items + 1,pIVar8);
				fStack_9c = this._maxGap_5__5 * 1000.0;
				pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_9c);
				if ((pIVar8 != null) && (lVar22 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar22 == 0)) goto LAB_02b57d7c;
				if ((uint)args.Length < 3) goto LAB_02b57d78;
				args[2] = pIVar8;
				func_0x026009b8(args.m_Items + 2,pIVar8);
				fStack_a0 = this._maxAng_5__6;
				pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_a0);
				if ((pIVar8 != null) && (lVar22 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar22 == 0)) goto LAB_02b57d7c;
				if ((uint)args.Length < 4) goto LAB_02b57d78;
				args[3] = pIVar8;
				func_0x026009b8(args.m_Items + 3,pIVar8);
				pSVar9 = System_String.Format("  B2 real head: tracked head moved {0:F1} mm over 120 frames, networked head rewritten {1} times, max gap {2:F3} mm / {3:F3} deg",args);
				if (__this_03 == null) goto LAB_02b58acc;
				System_Text_StringBuilder.AppendLine(__this_03,pSVar9);
				if (this._maxGap_5__5 <= 0.0015) {
					bVar7 = this._maxAng_5__6 <= 0.11;
				}
				else {
					bVar7 = false;
				}
				Wardraft_Dev_V68TrafficSelfTest.Check(__this_02,bVar7,"B2 networked head stays within the deadband (+ one frame of motion) of the tracked head");
				Wardraft_Dev_V68TrafficSelfTest.Check(__this_02,this._writes_5__9 - 1U < 0x77,"B2 the networked head follows (rewritten) but not every frame");
				handle = Wardraft_Network_NetworkedPlayer_var;
				if ((System_Type_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_00 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
				if (__this_00 == null) goto LAB_02b58acc;
				__this_01 = System_Type.GetMethod(__this_00,"OnLocalRespawned",0x24);
				if (__this_01 != null) {
					System_Reflection_MethodBase.Invoke(__this_01,this._me_5__2, 0x0);
				}
				if (this._dst_5__4 == null) goto LAB_02b58acc;
				UVar39 = UnityEngine_Transform.get_position(this._dst_5__4);
				if (this._src_5__3 == null) goto LAB_02b58acc;
				UVar40 = UnityEngine_Transform.get_position(this._src_5__3);
				fVar32 = UVar39.x - UVar40.x;
				fVar31 = UVar39.y - UVar40.y;
				fVar30 = UVar39.z - UVar40.z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_V68TrafficSelfTest.Check(__this_02,SQRT(fVar30 * fVar30 + fVar32 * fVar32 + fVar31 * fVar31) < 1e-05, "B2 the real respawn teleport copies the pose exactly");
				UVar39 = UnityEngine_Vector3.oneVector;
				if (cRam0000000005e09066 == '\0') {
					func_0x02600a0c(&UnityEngine_Quaternion_TypeInfo);
					cRam0000000005e09066 = '\x01';
					bVar7 = cRam0000000005e09063 == '\0';
				}
				else {
					bVar7 = false;
				}
				UVar41 = UnityEngine_Quaternion.identityQuaternion;
				if (bVar7) {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09063 = '\x01';
				}
				pUVar19 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar30 = (pUVar19.oneVector).x;
				fVar31 = (pUVar19.oneVector).y;
				fVar32 = (pUVar19.oneVector).z;
				UVar42 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT412(0x379268a9));
				UVar40.y = fVar31 + 0.0;
				UVar40.x = fVar30 + 1e-06;
				UVar40.z = fVar32 + 0.0;
				bVar7 = Wardraft_Network_NetDeadband.HoldChanged(1,UVar39,UVar41,1,UVar40,UVar42);
				Wardraft_Dev_V68TrafficSelfTest.Check(__this_02,(bool)(~bVar7 & 1),"hold: float round-off is not a change");
				UVar39 = UnityEngine_Vector3.oneVector;
				if (cRam0000000005e09066 == '\0') {
					func_0x02600a0c(&UnityEngine_Quaternion_TypeInfo);
					cRam0000000005e09066 = '\x01';
					bVar7 = cRam0000000005e09063 == '\0';
				}
				else {
					bVar7 = false;
				}
				UVar41 = UnityEngine_Quaternion.identityQuaternion;
				bVar6 = false;
				if (bVar7) {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09063 = '\x01';
					bVar6 = cRam0000000005e09066 == '\0';
				}
				UVar40 = UnityEngine_Vector3.oneVector;
				if (bVar6) {
					func_0x02600a0c(&UnityEngine_Quaternion_TypeInfo);
					cRam0000000005e09066 = '\x01';
				}
				pUVar20 = UnityEngine_Quaternion_TypeInfo.static_fields;
				uVar24 = (pUVar20.identityQuaternion).z;
				uVar2 = (pUVar20.identityQuaternion).x;
				uVar3 = (pUVar20.identityQuaternion).y;
				UVar42.y = (float)uVar3;
				UVar42.x = (float)uVar2;
				UVar42.z = (float)uVar24;
				UVar42.w = (pUVar20.identityQuaternion).w;
				bVar7 = Wardraft_Network_NetDeadband.HoldChanged(1,UVar39,UVar41,2,UVar40,UVar42);
				Wardraft_Dev_V68TrafficSelfTest.Check(__this_02,bVar7,"hold: anchor change always sent");
				UVar39 = UnityEngine_Vector3.oneVector;
				if (cRam0000000005e09066 == '\0') {
					func_0x02600a0c(&UnityEngine_Quaternion_TypeInfo);
					cRam0000000005e09066 = '\x01';
					bVar7 = cRam0000000005e09063 == '\0';
				}
				else {
					bVar7 = false;
				}
				UVar41 = UnityEngine_Quaternion.identityQuaternion;
				bVar6 = false;
				if (bVar7) {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09063 = '\x01';
					bVar6 = cRam0000000005e09066 == '\0';
				}
				pUVar19 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar30 = (pUVar19.oneVector).x;
				fVar31 = (pUVar19.oneVector).y;
				fVar32 = (pUVar19.oneVector).z;
				if (bVar6) {
					func_0x02600a0c(&UnityEngine_Quaternion_TypeInfo);
					cRam0000000005e09066 = '\x01';
				}
				pUVar20 = UnityEngine_Quaternion_TypeInfo.static_fields;
				uVar25 = (pUVar20.identityQuaternion).z;
				uVar4 = (pUVar20.identityQuaternion).x;
				uVar5 = (pUVar20.identityQuaternion).y;
				rot.y = (float)uVar5;
				rot.x = (float)uVar4;
				pos.y = fVar31 + 0.0;
				pos.x = fVar30 + 0.0003;
				pos.z = fVar32 + 0.0;
				rot.z = (float)uVar25;
				rot.w = (pUVar20.identityQuaternion).w;
				bVar7 = Wardraft_Network_NetDeadband.HoldChanged(1,UVar39,UVar41,1,pos,rot);
				Wardraft_Dev_V68TrafficSelfTest.Check(__this_02,bVar7,"hold: 0.3 mm sent");
				bVar7 = Wardraft_Network_NetDeadband.FingersChanged(0x102030405060708,0x102030405060709);
				Wardraft_Dev_V68TrafficSelfTest.Check(__this_02,(bool)(~bVar7 & 1),"fingers: 1 step flicker not sent");
				bVar7 = Wardraft_Network_NetDeadband.FingersChanged(0x102030405060708,0x10203040506070a);
				Wardraft_Dev_V68TrafficSelfTest.Check(__this_02,bVar7,"fingers: 2 steps sent");
				bVar7 = Wardraft_Network_NetDeadband.FingersChanged(0x102030405060701,0x102030405060700);
				Wardraft_Dev_V68TrafficSelfTest.Check(__this_02,bVar7,"fingers: reaching 0 sent");
				bVar7 = Wardraft_Network_NetDeadband.FingersChanged(0x102030405060708,0x103030405060708);
				Wardraft_Dev_V68TrafficSelfTest.Check(__this_02,bVar7,"fingers: pose id change sent");
				UVar41 = UnityEngine_Quaternion.identityQuaternion;
				UVar42 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT412(0x3a09421e));
				fVar30 = Wardraft_Network_NetDeadband.AngleDeg(UVar41,UVar42);
				bVar7 = ABS(fVar30 + -0.03) < 0.002;
				pSVar9 = "small-angle measure exact at 0.03 deg (Quaternion.Angle says 0 there)";
				goto LAB_02b58140;
			}
		LAB_02b58968:
			pUVar29 = this._src_5__3;
			if (pUVar29 != null) {
				UVar39 = UnityEngine_Transform.get_position(pUVar29);
				pUVar16 = this._src_5__3;
				if (pUVar16 != null) {
					fVar30 = (float)func_0x05699af0((float)this._i_5__11 * 0.3);
					UVar41 = UnityEngine_Transform.get_rotation(pUVar16);
					fVar36 = UVar41.w;
					fVar34 = UVar41.z;
					fVar38 = UVar41.y;
					fVar31 = UVar41.x;
					UVar41 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x393702d3) << 0x20));
					fVar37 = UVar41.w;
					fVar35 = UVar41.z;
					fVar33 = UVar41.y;
					fVar32 = UVar41.x;
					rotation_00.x = (fVar38 * fVar35 + fVar36 * fVar32 + fVar31 * fVar37) - fVar34 * fVar33;
					rotation_00.y = (fVar34 * fVar32 + fVar36 * fVar33 + fVar38 * fVar37) - fVar31 * fVar35;
					rotation_00.z = (fVar31 * fVar33 + fVar36 * fVar35 + fVar34 * fVar37) - fVar38 * fVar32;
					rotation_00.w = ((fVar36 * fVar37 - fVar31 * fVar32) - fVar38 * fVar33) - fVar34 * fVar35;
					position_00.y = UVar39.y + 0.0001;
					position_00.x = UVar39.x + fVar30 * 0.0002;
					position_00.z = UVar39.z + 0.0;
					UnityEngine_Transform.SetPositionAndRotation(pUVar29,position_00,rotation_00);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 2;
					return true;
				}
			}
		}
		else {
			if (iVar18 == 1) {
				this.__1__state = -1;
				goto LAB_02b5800c;
			}
			if (iVar18 != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((__this_02 == null) || (__this_02.r == null)) goto LAB_02b58acc;
			System_Text_StringBuilder.AppendLine(__this_02.r,"B. real rig (offline player)");
			this._me_5__2 = 0x0;
			func_0x026009b8(&this._me_5__2,0);
			iVar18 = 0;
			this._i_5__11 = 0;
			while (iVar18 < 300) {
				ppWVar27 = &this._me_5__2;
				pWVar28 = *ppWVar27;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Equality(pWVar28,null);
				if (!bVar7) break;
				if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar11 = Wardraft_Network_NetworkedPlayer.get_All();
				if (pSVar11 == null) goto LAB_02b58acc;
				pSVar21 = pSVar11.klass;
				uVar1._0_1_ = (pSVar21._2).rank;
				uVar1._1_1_ = (pSVar21._2).minimumAlignment;
				uVar23 = (ulong)uVar1;
				if (uVar23 != 0) {
					piVar26 = &((pSVar21._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar26 + -2)).interfaceType == System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo) {
							pVVar12 = pSVar21.vtable + *piVar26;
							goto LAB_02b57dfc;
						}
						uVar23 = uVar23 - 1;
						piVar26 = piVar26 + 4;
					} while (uVar23 != 0);
				}
				pVVar12 = (VirtualInvokeData *) func_0x025e35b8(pSVar11, System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo,0);
		LAB_02b57dfc:
				plVar13 = (long *)(*pVVar12.methodPtr)(pSVar11,pVVar12.method);
		LAB_02b57e28:
				lVar22 = *plVar13;
				uVar23 = (ulong)*(ushort *)(lVar22 + 0x12e);
				if (uVar23 != 0) {
					piVar26 = (int *)(*(long *)(lVar22 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar26 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar14 = (undefined8 *)(lVar22 + (long)*piVar26 * 0x10 + 0x138);
							goto LAB_02b57e74;
						}
						uVar23 = uVar23 - 1;
						piVar26 = piVar26 + 4;
					} while (uVar23 != 0);
				}
				puVar14 = (undefined8 *)func_0x025e35b8(plVar13,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02b57e74:
				uVar23 = (*(code *)*puVar14)(plVar13,puVar14[1]);
				if ((uVar23 & 1) != 0) {
					lVar22 = *plVar13;
					uVar23 = (ulong)*(ushort *)(lVar22 + 0x12e);
					if (uVar23 != 0) {
						piVar26 = (int *)(*(long *)(lVar22 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_NetworkedPlayer__c **)(piVar26 + -2) == System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo) {
								puVar14 = (undefined8 *)(lVar22 + (long)*piVar26 * 0x10 + 0x138);
								goto LAB_02b57ed0;
							}
							uVar23 = uVar23 - 1;
							piVar26 = piVar26 + 4;
						} while (uVar23 != 0);
					}
					puVar14 = (undefined8 *) func_0x025e35b8(plVar13, System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo,0);
		LAB_02b57ed0:
					pWVar28 = (*(code *)*puVar14)(plVar13,puVar14[1]);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Object.op_Inequality(pWVar28,null);
					if (bVar7) {
						bVar7 = Wardraft_Network_NetworkedPlayer.get_IsLocal(pWVar28);
						if (bVar7) {
							*ppWVar27 = pWVar28;
							func_0x026009b8(ppWVar27,pWVar28);
						}
					}
					goto LAB_02b57e28;
				}
				if (plVar13 != (long *)0x0) {
					lVar22 = *plVar13;
					uVar23 = (ulong)*(ushort *)(lVar22 + 0x12e);
					if (uVar23 != 0) {
						piVar26 = (int *)(*(long *)(lVar22 + 0xb0) + 8);
						do {
							if (*(System_IDisposable_c **)(piVar26 + -2) == System_IDisposable_TypeInfo) {
								puVar14 = (undefined8 *)(lVar22 + (long)*piVar26 * 0x10 + 0x138);
								goto LAB_02b57fc8;
							}
							uVar23 = uVar23 - 1;
							piVar26 = piVar26 + 4;
						} while (uVar23 != 0);
					}
					puVar14 = (undefined8 *)func_0x025e35b8(plVar13,System_IDisposable_TypeInfo,0);
		LAB_02b57fc8:
					(*(code *)*puVar14)(plVar13,puVar14[1]);
				}
				pWVar28 = *ppWVar27;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Equality(pWVar28,null);
				if (bVar7) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
		LAB_02b5800c:
				iVar18 = this._i_5__11 + 1;
				this._i_5__11 = iVar18;
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar28 = this._me_5__2;
			x = Wardraft_Network_FusionSession._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Equality(pWVar28,null);
			if (!bVar7) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar7) {
					if (x == null) goto LAB_02b58acc;
					pUVar29 = x.Head;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Object.op_Equality(pUVar29,null);
					if (!bVar7) {
						this._src_5__3 = x.Head;
						func_0x026009b8(&this._src_5__3);
						if (this._me_5__2 == null) goto LAB_02b58acc;
						this._dst_5__4 = this._me_5__2.Head;
						func_0x026009b8();
						pUVar15 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(pUVar15,"v68_src");
						if (pUVar15 == null) goto LAB_02b58acc;
						pUVar29 = UnityEngine_GameObject.get_transform(pUVar15);
						pUVar15 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(pUVar15,"v68_dst");
						if (pUVar15 == null) goto LAB_02b58acc;
						pUVar16 = UnityEngine_GameObject.get_transform(pUVar15);
						UVar41 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT812(0x3eb2b8c23e32b8c2));
						if (pUVar29 == null) goto LAB_02b58acc;
						UVar39.z = 2.0;
						UVar39.x = 1.0;
						UVar39.y = 1.5;
						UnityEngine_Transform.SetPositionAndRotation(pUVar29,UVar39,UVar41);
						if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Network_NetworkedPlayer.CopyPose(pUVar16,pUVar29,false);
						if (pUVar16 == null) goto LAB_02b58acc;
						UVar39 = UnityEngine_Transform.get_position(pUVar16);
						UVar40 = UnityEngine_Transform.get_position(pUVar29);
						fVar30 = UVar39.x - UVar40.x;
						fVar31 = UVar39.y - UVar40.y;
						fVar32 = UVar39.z - UVar40.z;
						if (9.9999994e-11 <= fVar32 * fVar32 + fVar30 * fVar30 + fVar31 * fVar31) {
							bVar7 = false;
						}
						else {
							UVar41 = UnityEngine_Transform.get_rotation(pUVar16);
							UVar42 = UnityEngine_Transform.get_rotation(pUVar29);
							bVar7 = 0.999999 < UVar41.w * UVar42.w + UVar41.z * UVar42.z + UVar41.x * UVar42.x + UVar41.y * UVar42.y;
						}
						if (__this_02 == null) goto LAB_02b58acc;
						Wardraft_Dev_V68TrafficSelfTest.Check(__this_02,bVar7,"B1 a far pose is copied exactly");
						UVar39 = UnityEngine_Transform.get_position(pUVar16);
						UVar41 = UnityEngine_Transform.get_rotation(pUVar16);
						UVar40 = UnityEngine_Transform.get_position(pUVar29);
						UVar42 = UnityEngine_Transform.get_rotation(pUVar29);
						fVar35 = UVar42.w;
						fVar33 = UVar42.z;
						fVar32 = UVar42.y;
						fVar30 = UVar42.x;
						UVar42 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT412(0x3a64c388));
						fVar36 = UVar42.w;
						fVar34 = UVar42.z;
						fVar38 = UVar42.y;
						fVar31 = UVar42.x;
						rotation.x = (fVar32 * fVar34 + fVar35 * fVar31 + fVar30 * fVar36) - fVar33 * fVar38;
						rotation.y = (fVar33 * fVar31 + fVar35 * fVar38 + fVar32 * fVar36) - fVar30 * fVar34;
						rotation.z = (fVar30 * fVar38 + fVar35 * fVar34 + fVar33 * fVar36) - fVar32 * fVar31;
						rotation.w = ((fVar35 * fVar36 - fVar30 * fVar31) - fVar32 * fVar38) - fVar33 * fVar34;
						position.y = UVar40.y + 0.0;
						position.x = UVar40.x + 0.0005;
						position.z = UVar40.z + 0.0003;
						UnityEngine_Transform.SetPositionAndRotation(pUVar29,position,rotation);
						if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Network_NetworkedPlayer.CopyPose(pUVar16,pUVar29,false);
						UVar40 = UnityEngine_Transform.get_position(pUVar16);
						fVar32 = UVar40.z - UVar39.z;
						bVar7 = false;
						fVar30 = UVar40.x - UVar39.x;
						fVar31 = UVar40.y - UVar39.y;
						if (fVar32 * fVar32 + fVar30 * fVar30 + fVar31 * fVar31 < 9.9999994e-11) {
							UVar42 = UnityEngine_Transform.get_rotation(pUVar16);
							bVar7 = 0.999999 < UVar41.w * UVar42.w + UVar41.z * UVar42.z + UVar41.x * UVar42.x + UVar41.y * UVar42.y;
						}
						Wardraft_Dev_V68TrafficSelfTest.Check(__this_02,bVar7,"B1 a 0.58 mm / 0.05 deg move is NOT written");
						UVar39 = UnityEngine_Transform.get_position(pUVar29);
						value.y = UVar39.y + 0.0;
						value.z = UVar39.z + 0.0;
						value.x = UVar39.x + 0.0006;
						UnityEngine_Transform.set_position(pUVar29,value);
						if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Network_NetworkedPlayer.CopyPose(pUVar16,pUVar29,false);
						UVar39 = UnityEngine_Transform.get_position(pUVar16);
						UVar40 = UnityEngine_Transform.get_position(pUVar29);
						fVar30 = UVar39.x - UVar40.x;
						fVar31 = UVar39.y - UVar40.y;
						fVar32 = UVar39.z - UVar40.z;
						bVar7 = false;
						if (fVar32 * fVar32 + fVar30 * fVar30 + fVar31 * fVar31 < 9.9999994e-11) {
							UVar41 = UnityEngine_Transform.get_rotation(pUVar16);
							UVar42 = UnityEngine_Transform.get_rotation(pUVar29);
							bVar7 = 0.999999 < UVar41.w * UVar42.w + UVar41.z * UVar42.z + UVar41.x * UVar42.x + UVar41.y * UVar42.y;
						}
						Wardraft_Dev_V68TrafficSelfTest.Check(__this_02,bVar7,"B1 past 0.9 mm (total) it is written, exactly");
						UVar41 = UnityEngine_Transform.get_rotation(pUVar29);
						fVar35 = UVar41.w;
						fVar33 = UVar41.z;
						fVar32 = UVar41.y;
						fVar30 = UVar41.x;
						UVar41 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3ae4c388) << 0x20));
						fVar36 = UVar41.w;
						fVar34 = UVar41.z;
						fVar38 = UVar41.y;
						fVar31 = UVar41.x;
						UVar41.x = (fVar32 * fVar34 + fVar35 * fVar31 + fVar30 * fVar36) - fVar33 * fVar38;
						UVar41.y = (fVar33 * fVar31 + fVar35 * fVar38 + fVar32 * fVar36) - fVar30 * fVar34;
						UVar41.z = (fVar30 * fVar38 + fVar35 * fVar34 + fVar33 * fVar36) - fVar32 * fVar31;
						UVar41.w = ((fVar35 * fVar36 - fVar30 * fVar31) - fVar32 * fVar38) - fVar33 * fVar34;
						UnityEngine_Transform.set_rotation(pUVar29,UVar41);
						if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Network_NetworkedPlayer.CopyPose(pUVar16,pUVar29,false);
						UVar41 = UnityEngine_Transform.get_rotation(pUVar16);
						UVar42 = UnityEngine_Transform.get_rotation(pUVar29);
						Wardraft_Dev_V68TrafficSelfTest.Check(__this_02, 0.999999 < UVar41.w * UVar42.w + UVar41.z * UVar42.z + UVar41.x * UVar42.x + UVar41.y * UVar42.y, "B1 a 0.1 deg turn is written");
						UVar39 = UnityEngine_Transform.get_position(pUVar29);
						value_00.y = UVar39.y + 0.0;
						value_00.z = UVar39.z + 0.0;
						value_00.x = UVar39.x + 0.0003;
						UnityEngine_Transform.set_position(pUVar29,value_00);
						Wardraft_Network_NetworkedPlayer.CopyPose(pUVar16,pUVar29,true);
						UVar39 = UnityEngine_Transform.get_position(pUVar16);
						UVar40 = UnityEngine_Transform.get_position(pUVar29);
						fVar30 = UVar39.x - UVar40.x;
						fVar31 = UVar39.y - UVar40.y;
						fVar32 = UVar39.z - UVar40.z;
						Wardraft_Dev_V68TrafficSelfTest.Check(__this_02,fVar32 * fVar32 + fVar30 * fVar30 + fVar31 * fVar31 < 9.9999994e-11, "B1 force (spawn / respawn) copies a sub-deadband pose exactly");
						Wardraft_Network_NetworkedPlayer.LegacyPoseCopy = true;
						UVar39 = UnityEngine_Transform.get_position(pUVar29);
						value_01.y = UVar39.y + 0.0;
						value_01.z = UVar39.z + 0.0;
						value_01.x = UVar39.x + 0.0002;
						UnityEngine_Transform.set_position(pUVar29,value_01);
						Wardraft_Network_NetworkedPlayer.CopyPose(pUVar16,pUVar29,false);
						UVar39 = UnityEngine_Transform.get_position(pUVar16);
						UVar40 = UnityEngine_Transform.get_position(pUVar29);
						fVar30 = UVar39.x - UVar40.x;
						fVar31 = UVar39.y - UVar40.y;
						fVar32 = UVar39.z - UVar40.z;
						Wardraft_Dev_V68TrafficSelfTest.Check(__this_02,fVar32 * fVar32 + fVar30 * fVar30 + fVar31 * fVar31 < 9.9999994e-11, "B1 LegacyPoseCopy = the v67 copy every frame");
						Wardraft_Network_NetworkedPlayer.LegacyPoseCopy = false;
						pUVar17 =  UnityEngine_Component.get_gameObject(pUVar29);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						UnityEngine_Object.Destroy(pUVar17);
						pUVar17 =  UnityEngine_Component.get_gameObject(pUVar16);
						UnityEngine_Object.Destroy(pUVar17);
						this._maxGap_5__5 = 0.0;
						this._maxAng_5__6 = 0.0;
						this._srcTravel_5__7 = 0.0;
						if (this._src_5__3 == null) goto LAB_02b58acc;
						UVar39 = UnityEngine_Transform.get_position(this._src_5__3);
						pUVar29 = this._dst_5__4;
						(this._last_5__8).x = UVar39.x;
						(this._last_5__8).y = UVar39.y;
						(this._last_5__8).z = UVar39.z;
						this._writes_5__9 = 0;
						if (pUVar29 == null) goto LAB_02b58acc;
						UVar39 = UnityEngine_Transform.get_position(pUVar29);
						(this._lastDst_5__10).x = UVar39.x;
						(this._lastDst_5__10).y = UVar39.y;
						(this._lastDst_5__10).z = UVar39.z;
						this._i_5__11 = 0;
						goto LAB_02b58968;
					}
				}
			}
			if (__this_02 != null) {
				bVar7 = false;
				pSVar9 = "no local networked player / session head";
		LAB_02b58140:
				Wardraft_Dev_V68TrafficSelfTest.Check(__this_02,bVar7,pSVar9);
				return false;
			}
		}
		LAB_02b58acc:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_V68TrafficSelfTest_<PartB>d__30_System_Collections_IEnumerator_Reset__);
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
private sealed class V68TrafficSelfTest.<Test>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1524
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public V68TrafficSelfTest <>4__this; // 0x20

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
		System_Text_StringBuilder_o *__this_00;
		System_Collections_IEnumerator_o *pSVar2;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		undefined8 uVar3;
		Wardraft_Dev_V68TrafficSelfTest_o *__this_01;
		undefined1 auVar4 [16];

		auVar4._8_8_ = method;
		auVar4._0_8_ = this;
		uVar3 = auVar4._8_8_;
		iVar1 = this.__1__state;
		__this_01 = this.__4__this;
		if (iVar1 == 2) {
			this.__1__state = -1;
			if (__this_01 == null) goto LAB_02b58df8;
			Wardraft_Dev_V68TrafficSelfTest.Finish(__this_01);
		}
		else {
			if (iVar1 == 1) {
				this.__1__state = -1;
				if (__this_01 != null) {
					Wardraft_Dev_V68TrafficSelfTest.PartA(__this_01);
					pSVar2 = Wardraft_Dev_V68TrafficSelfTest.PartB(__this_01);
					this.__2__current = pSVar2;
					func_0x026009b8(&this.__2__current,pSVar2);
					this.__1__state = 2;
					return true;
				}
				ThrowNullReferenceException(auVar4._0_8_,uVar3);
			}
			if (iVar1 == 0) {
				this.__1__state = -1;
				if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar3 = extraout_x1;
				}
				if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar3 = extraout_x1_01;
				}
				auVar4._8_8_ = uVar3;
				auVar4._0_8_ = Wardraft_Dev_V68TrafficSelfTest_TypeInfo;
				Wardraft_Dev_V68TrafficSelfTest._Running_k__BackingField = true;
				if (__this_01 != null) {
					__this_01.fails = 0;
					__this_00 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo);
					System_Text_StringBuilder.ctor(__this_00,"=== v68 Photon traffic self-test ===\n");
					__this_01.r = __this_00;
					func_0x026009b8(&__this_01.r,__this_00);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
		LAB_02b58df8:
				ThrowNullReferenceException(auVar4._0_8_,auVar4._8_8_);
			}
		}
		return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_V68TrafficSelfTest_<Test>d__28_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class V68TrafficSelfTest : MonoBehaviour // TypeDefIndex: 1525
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder r; // 0x20
	private int fails; // 0x28
	public static readonly V68TrafficSelfTest.Profile[] Profiles; // 0x10

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_V68TrafficSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_V68TrafficSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_V68TrafficSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_V68TrafficSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_V68TrafficSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_V68TrafficSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_V68TrafficSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_V68TrafficSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_V68TrafficSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_V68TrafficSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_V68TrafficSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		System_String_o **ppSVar1;
		System_String_o *value;
		System_Text_StringBuilder_o *__this_00;

		ppSVar1 = &"  PASS  ";
		if (!ok) {
			ppSVar1 = &"  FAIL  ";
		}
		__this_00 = this.r;
		value = System_String.Concat(*ppSVar1,what);
		if (__this_00 != null) {
			System_Text_StringBuilder.AppendLine(__this_00,value);
			if (!ok) {
				this.fails = this.fails + 1;
			}
			return;
		}
		ThrowNullReferenceException();
	}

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

		if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_V68TrafficSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_V68TrafficSelfTest.Test(this,method);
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

	private void Start()
	{
		bool bVar1;
		System_Collections_IEnumerator_o *pSVar2;
		ulong uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;

		if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_V68TrafficSelfTest_TypeInfo,method);
			method = extraout_x1_04;
		}
		if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_V68TrafficSelfTest_TypeInfo,method);
			method = extraout_x1_06;
		}
		if (Wardraft_Dev_V68TrafficSelfTest._Running_k__BackingField == false) {
			if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_V68TrafficSelfTest_TypeInfo,method);
			}
			if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = System_String.op_Equality(Wardraft_Dev_V68TrafficSelfTest. _LastReport_k__BackingField,"");
			if (bVar1) {
				method_00 = extraout_x1_07;
				if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_00;
				}
				if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_02;
				}
				if (Wardraft_Dev_V68TrafficSelfTest._Running_k__BackingField != false) {
					return;
				}
				pSVar2 = Wardraft_Dev_V68TrafficSelfTest.Test(this,method_00);
				if (pSVar2 == null) {
					func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"routine is null");
					FUN_04b526d4(uVar4,uVar5,0);
				}
				else {
					if (pcRam0000000005e1aed0 == (code *)0x0) {
						pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
					}
					uVar3 = (*pcRam0000000005e1aed0)(this);
					if ((uVar3 & 1) != 0) {
						if (pcRam0000000005e1aee0 == (code *)0x0) {
							pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
						}
						(*pcRam0000000005e1aee0)(this,pSVar2);
						return;
					}
					func_0x02600a20(&System_ArgumentException_TypeInfo);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
					FUN_04aa56bc(uVar4,uVar5,0);
				}
				uVar5 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
				FUN_02600b5c(uVar4,uVar5);
			}
		}
		return;
	}

	public static V68TrafficSelfTest.SimResult Simulate(V68TrafficSelfTest.Profile p, bool legacy, int seed = 7, float poseM = 0.0009, float poseDeg = 0.09, bool compact = False)
	{
		UnityEngine_Quaternion_o *pUVar1;
		float *pfVar2;
		float *pfVar3;
		float *pfVar4;
		UnityEngine_Vector3_o *pUVar5;
		uint uVar6;
		ulong uVar7;
		ulong uVar8;
		ulong uVar9;
		ulong uVar10;
		undefined8 *puVar11;
		undefined8 *puVar12;
		bool bVar13;
		UnityEngine_Vector3_o pb;
		UnityEngine_Vector3_o pos;
		bool bVar14;
		bool bVar15;
		byte bVar16;
		bool bVar17;
		int iVar18;
		int iVar19;
		int iVar20;
		uint uVar21;
		int iVar22;
		System_Random_o *this;
		long lVar23;
		long lVar24;
		long lVar25;
		long lVar26;
		long lVar27;
		long lVar28;
		long lVar29;
		long lVar30;
		long lVar31;
		long lVar32;
		long lVar33;
		long lVar34;
		long lVar35;
		long lVar36;
		long lVar37;
		Wardraft_Dev_V68TrafficSelfTest_c *pWVar38;
		UnityEngine_Vector3_StaticFields *pUVar39;
		UnityEngine_Quaternion_StaticFields *pUVar40;
		long lVar41;
		float *pfVar42;
		long lVar43;
		int iVar44;
		float *pfVar45;
		ulong uVar46;
		undefined4 *puVar47;
		float *pfVar48;
		float *pfVar49;
		float *pfVar50;
		undefined4 *puVar51;
		ulong uVar52;
		float fVar54;
		float fVar55;
		float fVar56;
		float fVar57;
		float fVar58;
		float fVar59;
		float fVar60;
		float fVar61;
		float fVar62;
		float fVar63;
		undefined8 uVar64;
		double dVar65;
		double dVar66;
		float fVar68;
		float fVar69;
		undefined4 uVar70;
		float fVar73;
		double dVar74;
		float fVar75;
		double dVar76;
		float fVar77;
		double dVar78;
		float fVar79;
		float fVar80;
		float fVar81;
		float fVar82;
		double dVar83;
		double dVar84;
		float fVar85;
		UnityEngine_Vector3_o UVar86;
		UnityEngine_Vector3_o pa;
		UnityEngine_Vector3_o UVar87;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o a_00;
		UnityEngine_Vector3_o a_01;
		UnityEngine_Vector3_o v;
		UnityEngine_Quaternion_o UVar88;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o UVar89;
		UnityEngine_Quaternion_o q;
		UnityEngine_Quaternion_o q_00;
		UnityEngine_Quaternion_o a_02;
		UnityEngine_Quaternion_o a_03;
		UnityEngine_Quaternion_o q_01;
		UnityEngine_Quaternion_o q_02;
		UnityEngine_Quaternion_o a_04;
		UnityEngine_Quaternion_o a_05;
		UnityEngine_Quaternion_o a_06;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o point_00;
		UnityEngine_Vector3_o point_01;
		UnityEngine_Vector3_o point_02;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o b_00;
		UnityEngine_Vector3_o b_01;
		UnityEngine_Quaternion_o b_02;
		UnityEngine_Quaternion_o b_03;
		UnityEngine_Quaternion_o b_04;
		UnityEngine_Quaternion_o b_05;
		UnityEngine_Quaternion_o b_06;
		int iStack_2dc;
		double dStack_2d8;
		double dStack_2d0;
		double dStack_2c8;
		double dStack_2c0;
		float fStack_288;
		int iStack_284;
		ulong uStack_280;
		ulong uStack_228;
		double dStack_1e8;
		double dStack_1e0;
		double dStack_1d8;
		double dStack_1d0;
		float fStack_134;
		float fStack_130;
		float fStack_12c;
		float fStack_128;
		double dStack_e0;
		System_Random_o *pSStack_b0;
		double dStack_a8;
		float fVar53;
		float fVar67;
		float fVar71;
		float fVar72;
		UnityEngine_Quaternion_o UVar90;

		this = func_0x02600c80(System_Random_TypeInfo);
		System_Random.ctor(this,seed);
		pSStack_b0 = this;
		func_0x026009b8(&pSStack_b0,this);
		lVar23 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,3);
		lVar24 = func_0x02600adc(UnityEngine_Quaternion___TypeInfo,3);
		lVar25 = func_0x02600adc(bool___TypeInfo,3);
		lVar26 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,3);
		lVar27 = func_0x02600adc(UnityEngine_Quaternion___TypeInfo,3);
		lVar28 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,3);
		lVar29 = func_0x02600adc(UnityEngine_Quaternion___TypeInfo,3);
		lVar30 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,2);
		lVar31 = func_0x02600adc(UnityEngine_Quaternion___TypeInfo,2);
		if (lVar31 != 0) {
			if (*(int *)(lVar31 + 0x18) != 0) {
				uVar64 = *(undefined8 *)&UnityEngine_Quaternion.identityQuaternion;
				*(undefined8 *)(lVar31 + 0x28) = *(undefined8 *)&(UnityEngine_Quaternion.identityQuaternion).z;
				*(undefined8 *)(lVar31 + 0x20) = uVar64;
				if (*(int *)(lVar31 + 0x18) != 1) {
					uVar64 = *(undefined8 *)&UnityEngine_Quaternion.identityQuaternion;
					*(undefined8 *)(lVar31 + 0x38) = *(undefined8 *)&(UnityEngine_Quaternion.identityQuaternion).z;
					*(undefined8 *)(lVar31 + 0x30) = uVar64;
					lVar32 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,2);
					lVar33 = func_0x02600adc(UnityEngine_Quaternion___TypeInfo,2);
					if (lVar33 == 0) goto LAB_02b495a0;
					if (*(int *)(lVar33 + 0x18) != 0) {
						uVar64 = *(undefined8 *) &UnityEngine_Quaternion.identityQuaternion;
						*(undefined8 *)(lVar33 + 0x28) = *(undefined8 *) &(UnityEngine_Quaternion.identityQuaternion).z;
						*(undefined8 *)(lVar33 + 0x20) = uVar64;
						if (*(int *)(lVar33 + 0x18) != 1) {
							uVar64 = *(undefined8 *) &UnityEngine_Quaternion.identityQuaternion;
							*(undefined8 *)(lVar33 + 0x38) = *(undefined8 *) &(UnityEngine_Quaternion.identityQuaternion).z;
							*(undefined8 *)(lVar33 + 0x30) = uVar64;
							lVar34 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,3);
							lVar35 = func_0x02600adc(UnityEngine_Quaternion___TypeInfo,3);
							lVar36 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,3);
							lVar37 = func_0x02600adc(UnityEngine_Quaternion___TypeInfo,3);
							UVar87.z = 0.034906585;
							UVar87.x = -0.20943952;
							UVar87.y = 0.06981317;
							UVar88 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar87);
							fVar72 = UVar88.w;
							fVar71 = UVar88.z;
							fVar67 = UVar88.y;
							fVar53 = UVar88.x;
							pfVar2 = (float *)(lVar34 + 0x28);
							pfVar3 = (float *)(lVar24 + 0x2c);
							pfVar4 = (float *)(lVar23 + 0x28);
							iVar22 = 0;
							bVar16 = 0;
							uStack_280 = 0;
							uStack_228 = 0;
							bVar15 = false;
							iStack_284 = 0;
							iStack_2dc = 0;
							dStack_2c0 = 0.0;
							fStack_288 = 0.0;
							dStack_2c8 = 0.0;
							dStack_2d0 = 0.0;
							dStack_2d8 = 0.0;
							dStack_1e0 = 0.0;
							dStack_1d0 = 0.0;
							dStack_1e8 = 0.0;
							dStack_1d8 = 0.0;
							do {
								iVar44 = 0;
								uVar46 = 0;
								fVar79 = (float)iVar22 / 90.0;
								pfVar49 = (float *)(lVar35 + 0x2c);
								pfVar45 = pfVar4;
								pfVar50 = pfVar3;
								pfVar48 = pfVar2;
								do {
									lVar41 = 8;
									if (uVar46 == 0) {
										fStack_128 = 0.0;
										fVar54 = p.headHz;
										fVar75 = p.headRotHz;
										fStack_12c = 1.6;
										pfVar42 = &p.headRotDeg;
										fVar81 = 0.0;
									}
									else {
										lVar41 = 0x18;
										fStack_12c = 1.15;
										fStack_128 = 0.3;
										fVar75 = p.handHz * 0.8;
										fVar54 = *(float *)(&UNK_01156b40 /* constant table: float[] {0.93, 1.07, 1.2, 0.8} or int[] {1064178811, 1065940419, 1067030938, 1061997773} */ + (ulong)(uVar46 == 1) * 4) * p.handHz;
										pfVar42 = &p.handRotDeg;
										fVar81 = -0.25;
										if (uVar46 != 1) {
											fVar81 = 0.25;
										}
									}
									fVar68 = *(float *)((long)&p.name + lVar41);
									fVar54 = fVar54 * 6.2831855;
									fVar77 = (float)(int)uVar46;
									fVar69 = *pfVar42;
									fVar55 = (float)func_0x05699af0(fVar79 * fVar54 + fVar77);
									fVar56 = (float)func_0x05699af0(fVar79 * fVar54 * 1.7 + (float)iVar44);
									fVar54 = (float)func_0x05699b00(fVar79 * fVar54 * 0.6 + fVar77);
									if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar57 = (float)Wardraft_Dev_V68TrafficSelfTest.<Simulate>g__Gauss_20_0(&pSStack_b0);
									fVar58 = (float)Wardraft_Dev_V68TrafficSelfTest.<Simulate>g__Gauss_20_0(&pSStack_b0);
									fVar59 = (float)Wardraft_Dev_V68TrafficSelfTest.<Simulate>g__Gauss_20_0(&pSStack_b0);
									fVar75 = fVar75 * 6.2831855;
									fVar73 = p.noisePos;
									fVar60 = (float)func_0x05699af0(fVar79 * fVar75 * 1.3 + fVar77);
									fVar61 = (float)Wardraft_Dev_V68TrafficSelfTest.<Simulate>g__Gauss_20_0(&pSStack_b0);
									fVar85 = p.noiseRotDeg;
									fVar77 = (float)func_0x05699af0(fVar77 * 0.5 + fVar79 * fVar75);
									fVar62 = (float)Wardraft_Dev_V68TrafficSelfTest.<Simulate>g__Gauss_20_0(&pSStack_b0);
									fVar80 = p.noiseRotDeg;
									fVar75 = (float)func_0x05699af0(fVar79 * fVar75 * 0.7);
									fVar63 = (float)Wardraft_Dev_V68TrafficSelfTest.<Simulate>g__Gauss_20_0(&pSStack_b0);
									UVar86.y = (fVar69 * fVar77 + fVar62 * fVar80) * 0.017453292;
									UVar86.z = (fVar69 * 0.2 * fVar75 + fVar63 * p.noiseRotDeg) * 0.017453292;
									UVar86.x = (fVar69 * 0.4 * fVar60 + fVar61 * fVar85) * 0.017453292;
									UVar88 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar86);
									if (lVar34 == 0) goto LAB_02b495a0;
									if (*(uint *)(lVar34 + 0x18) <= uVar46) goto LAB_02b4959c;
									fVar55 = fVar68 * fVar55 + fVar81 + fVar57 * fVar73;
									fVar75 = fVar68 * fVar56 * 0.6 + fStack_12c + fVar58 * fVar73;
									pfVar48[-2] = fVar55;
									pfVar48[-1] = fVar75;
									fVar81 = fVar68 * fVar54 * 0.8 + fStack_128 + fVar59 * fVar73;
									*pfVar48 = fVar81;
									if (lVar35 == 0) goto LAB_02b495a0;
									if (*(uint *)(lVar35 + 0x18) <= uVar46) goto LAB_02b4959c;
									pfVar49[-3] = UVar88.x;
									pfVar49[-2] = UVar88.y;
									pfVar49[-1] = UVar88.z;
									*pfVar49 = UVar88.w;
									if (lVar25 == 0) goto LAB_02b495a0;
									if (*(uint *)(lVar25 + 0x18) <= uVar46) goto LAB_02b4959c;
									if ((*(char *)(lVar25 + 0x20 + uVar46) == '\0') || (legacy)) {
										if (lVar23 == 0) goto LAB_02b495a0;
		LAB_02b47dd0:
										if (*(uint *)(lVar23 + 0x18) <= uVar46) goto LAB_02b4959c;
										pfVar45[-2] = fVar55;
										pfVar45[-1] = fVar75;
										*pfVar45 = fVar81;
										if (lVar24 == 0) goto LAB_02b495a0;
										if (*(uint *)(lVar24 + 0x18) <= uVar46) goto LAB_02b4959c;
										pfVar50[-3] = UVar88.x;
										pfVar50[-2] = UVar88.y;
										pfVar50[-1] = UVar88.z;
										*pfVar50 = UVar88.w;
										if (*(uint *)(lVar25 + 0x18) <= uVar46) goto LAB_02b4959c;
										*(undefined1 *)(lVar25 + 0x20 + uVar46) = 1;
									}
									else {
										if (lVar23 == 0) goto LAB_02b495a0;
										if (*(uint *)(lVar23 + 0x18) <= uVar46) goto LAB_02b4959c;
										if (lVar24 == 0) goto LAB_02b495a0;
										if (*(uint *)(lVar24 + 0x18) <= uVar46) goto LAB_02b4959c;
										pa.z = *pfVar45;
										UVar90.z = pfVar50[-1];
										UVar90.w = *pfVar50;
										pb.y = fVar75;
										pb.x = fVar55;
										pb.z = fVar81;
										pa.x = pfVar45[-2];
										pa.y = pfVar45[-1];
										UVar90.x = pfVar50[-3];
										UVar90.y = pfVar50[-2];
										bVar17 = Wardraft_Network_NetDeadband.Moved(pa,UVar90,pb,UVar88,poseM,poseDeg);
										if (bVar17) goto LAB_02b47dd0;
									}
									uVar46 = uVar46 + 1;
									iVar44 = iVar44 + 2;
									pfVar48 = pfVar48 + 3;
									pfVar50 = pfVar50 + 4;
									pfVar45 = pfVar45 + 3;
									pfVar49 = pfVar49 + 4;
								} while (uVar46 != 3);
								fVar81 = (float)func_0x05699af0(fVar79 * 7.0);
								fVar54 = (float)func_0x05699af0(fVar79 * 5.3);
								bVar17 = false;
								uVar46 = 0;
								bVar13 = true;
								do {
									bVar14 = bVar13;
									bVar13 = 0 < p.gunHands;
									if (!bVar17) {
										bVar13 = p.gunHands == 2;
									}
									pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar75 = (pUVar39.zeroVector).x;
									fVar55 = (pUVar39.zeroVector).y;
									fVar56 = (pUVar39.zeroVector).z;
									if (cRam0000000005e09066 == '\0') {
										func_0x02600a0c(&UnityEngine_Quaternion_TypeInfo);
										cRam0000000005e09066 = '\x01';
										if (!bVar13) goto LAB_02b48058;
		LAB_02b47edc:
										if ((*(uint *)(lVar34 + 0x18) < 3) || (*(uint *)(lVar35 + 0x18) < 3)) goto LAB_02b4959c;
										pUVar1 = (lVar35 + 0x40);
										fVar56 = pUVar1.x;
										fVar68 = *(float *)(lVar35 + 0x44);
										fVar69 = *(float *)(lVar35 + 0x48);
										fVar77 = *(float *)(lVar35 + 0x4c);
										UVar90 = *pUVar1;
										UVar88 = *pUVar1;
										fVar75 = *(float *)(lVar34 + 0x38);
										fVar55 = *(float *)(lVar34 + 0x3c);
										fVar59 = *(float *)(lVar34 + 0x40);
										point.z = 0.054;
										point.x = 0.012;
										point.y = -0.031;
										UVar87 = UnityEngine_Quaternion.op_Multiply(*pUVar1,point);
										fStack_12c = fVar75 + UVar87.x;
										fStack_130 = fVar55 + UVar87.y;
										fStack_134 = fVar59 + UVar87.z;
										fVar58 = (fVar71 * fVar68 + fVar72 * fVar56 + fVar53 * fVar77) - fVar67 * fVar69;
										fVar57 = (fVar53 * fVar69 + fVar72 * fVar68 + fVar67 * fVar77) - fVar71 * fVar56;
										fVar60 = (fVar67 * fVar56 + fVar72 * fVar69 + fVar71 * fVar77) - fVar53 * fVar68;
										fVar61 = ((fVar72 * fVar77 - fVar53 * fVar56) - fVar67 * fVar68) - fVar71 * fVar69;
										if (bVar17) {
											rotation.y = fVar57;
											rotation.x = fVar58;
											rotation.w = fVar61;
											rotation.z = fVar60;
											point_00.z = 0.054;
											point_00.x = 0.012;
											point_00.y = -0.031;
											UVar87 = UnityEngine_Quaternion.op_Multiply(rotation,point_00);
											fStack_12c = fStack_12c - UVar87.x;
											fStack_130 = fStack_130 - UVar87.y;
											fStack_134 = fStack_134 - UVar87.z;
										}
										else {
											fVar56 = p.supportWobble;
											point_01.x = fVar81 * fVar56 + -0.02;
											point_01.y = fVar54 * fVar56 + 0.05;
											point_01.z = fVar56 * 0.0 + 0.21;
											UVar89.y = fVar57;
											UVar89.x = fVar58;
											UVar89.w = fVar61;
											UVar89.z = fVar60;
											UVar87 = UnityEngine_Quaternion.op_Multiply(UVar89,point_01);
											fStack_12c = fStack_12c + UVar87.x;
											fStack_130 = fStack_130 + UVar87.y;
											fStack_134 = fStack_134 + UVar87.z;
											UVar89 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3f9c61aa) << 0x40));
											fVar63 = UVar89.w;
											fVar77 = UVar89.z;
											fVar68 = UVar89.y;
											fVar56 = UVar89.x;
											fVar82 = fVar58 * fVar56;
											fVar73 = fVar60 * fVar68;
											fVar80 = fVar60 * fVar56;
											fVar69 = fVar57 * fVar68;
											fVar85 = fVar58 * fVar77;
											fVar62 = fVar60 * fVar77;
											fVar60 = (fVar58 * fVar68 + fVar61 * fVar77 + fVar60 * fVar63) - fVar57 * fVar56;
											fVar58 = (fVar57 * fVar77 + fVar61 * fVar56 + fVar58 * fVar63) - fVar73;
											fVar57 = (fVar80 + fVar61 * fVar68 + fVar57 * fVar63) - fVar85;
											fVar61 = ((fVar61 * fVar63 - fVar82) - fVar69) - fVar62;
										}
										UVar88 = UnityEngine_Quaternion.Inverse(UVar88);
										point_02.x = fStack_12c - fVar75;
										point_02.y = fStack_130 - fVar55;
										point_02.z = fStack_134 - fVar59;
										UVar87 = UnityEngine_Quaternion.op_Multiply(UVar88,point_02);
										fVar56 = UVar87.z;
										fVar55 = UVar87.y;
										fVar75 = UVar87.x;
										UVar88 = UnityEngine_Quaternion.Inverse(UVar90);
										fVar73 = UVar88.w;
										fVar63 = UVar88.z;
										fVar62 = UVar88.y;
										fVar59 = UVar88.x;
										fVar68 = (fVar60 * fVar62 + fVar58 * fVar73 + fVar61 * fVar59) - fVar57 * fVar63;
										fVar69 = (fVar58 * fVar63 + fVar57 * fVar73 + fVar61 * fVar62) - fVar60 * fVar59;
										fVar77 = (fVar57 * fVar59 + fVar60 * fVar73 + fVar61 * fVar63) - fVar58 * fVar62;
										fVar57 = ((fVar61 * fVar73 - fVar58 * fVar59) - fVar57 * fVar62) - fVar60 * fVar63;
									}
									else {
										if (bVar13) goto LAB_02b47edc;
		LAB_02b48058:
										pUVar40 = UnityEngine_Quaternion_TypeInfo.static_fields;
										fVar68 = (pUVar40.identityQuaternion).x;
										fVar69 = (pUVar40.identityQuaternion).y;
										fVar77 = (pUVar40.identityQuaternion).z;
										fVar57 = (pUVar40.identityQuaternion).w;
									}
									if (legacy) {
										if (lVar30 == 0) goto LAB_02b495a0;
		LAB_02b482c4:
										if (*(uint *)(lVar30 + 0x18) <= uVar46) goto LAB_02b4959c;
										lVar41 = lVar30 + uVar46 * 0xc;
										*(float *)(lVar41 + 0x20) = fVar75;
										*(float *)(lVar41 + 0x24) = fVar55;
										*(float *)(lVar41 + 0x28) = fVar56;
										if (*(uint *)(lVar31 + 0x18) <= uVar46) goto LAB_02b4959c;
										lVar41 = lVar31 + uVar46 * 0x10;
										*(float *)(lVar41 + 0x20) = fVar68;
										*(float *)(lVar41 + 0x24) = fVar69;
										*(float *)(lVar41 + 0x28) = fVar77;
										*(float *)(lVar41 + 0x2c) = fVar57;
									}
									else {
										if (lVar30 == 0) goto LAB_02b495a0;
										if ((*(uint *)(lVar30 + 0x18) <= uVar46) || (*(uint *)(lVar31 + 0x18) <= uVar46)) goto LAB_02b4959c;
										pos.y = fVar55;
										pos.x = fVar75;
										pos.z = fVar56;
										UVar88.y = fVar69;
										UVar88.x = fVar68;
										UVar88.z = fVar77;
										UVar88.w = fVar57;
										bVar17 = Wardraft_Network_NetDeadband.HoldChanged(bVar13,* (lVar30 + uVar46 * 0xc + 0x20), *(lVar31 + uVar46 * 0x10 + 0x20), bVar13,pos,UVar88);
										if (bVar17) goto LAB_02b482c4;
									}
									bVar17 = true;
									uVar46 = 1;
									bVar13 = false;
								} while (bVar14);
								if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar81 = (float)Wardraft_Dev_V68TrafficSelfTest.<Simulate>g__Gauss_20_0(&pSStack_b0);
								fVar81 = fVar81 * 0.002 + 0.55;
								if (fVar81 < 0.0) {
									fVar81 = 0.0;
								}
								fVar54 = (float)Wardraft_Dev_V68TrafficSelfTest.<Simulate>g__Gauss_20_0(&pSStack_b0);
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar75 = fVar81 * 0.8 * 255.0;
								dVar74 = (double)fVar75;
								dVar65 = (double)func_0x05699b50(dVar74,&dStack_a8);
								if (0.0 <= fVar75) {
									if (dVar65 == 0.5) {
										dVar65 = 1.0;
										goto LAB_02b483f0;
									}
									dVar66 = (double)(long)(dVar74 + 0.5);
								}
								else if (dVar65 == -0.5) {
									dVar65 = -1.0;
		LAB_02b483f0:
									dVar66 = dStack_a8;
									if (((long)dStack_a8 & 1U) != 0) {
										dVar66 = dStack_a8 + dVar65;
									}
								}
								else {
									dVar66 = (double)(long)(dVar74 + -0.5);
								}
								fVar54 = fVar54 * 0.002 + 0.12;
								fVar55 = fVar54 * 255.0;
								if (fVar54 < 0.0) {
									fVar55 = 0.0;
								}
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								dVar76 = (double)fVar55;
								dVar65 = (double)func_0x05699b50(dVar76,&dStack_a8);
								if (0.0 <= fVar55) {
									if (dVar65 == 0.5) {
										dVar65 = 1.0;
										goto LAB_02b484cc;
									}
									dVar83 = (double)(long)(dVar76 + 0.5);
								}
								else if (dVar65 == -0.5) {
									dVar65 = -1.0;
		LAB_02b484cc:
									dVar83 = dStack_a8;
									if (((long)dStack_a8 & 1U) != 0) {
										dVar83 = dStack_a8 + dVar65;
									}
								}
								else {
									dVar83 = (double)(long)(dVar76 + -0.5);
								}
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar81 = fVar81 * 255.0;
								dVar78 = (double)fVar81;
								dVar65 = (double)func_0x05699b50(dVar78,&dStack_a8);
								if (0.0 <= fVar81) {
									if (dVar65 == 0.5) {
										dVar65 = 1.0;
										goto LAB_02b48580;
									}
									dVar84 = (double)(long)(dVar78 + 0.5);
								}
								else if (dVar65 == -0.5) {
									dVar65 = -1.0;
		LAB_02b48580:
									dVar84 = dStack_a8;
									if (((long)dStack_a8 & 1U) != 0) {
										dVar84 = dStack_a8 + dVar65;
									}
								}
								else {
									dVar84 = (double)(long)(dVar78 + -0.5);
								}
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								dVar65 = (double)func_0x05699b50(dVar74,&dStack_a8);
								if (0.0 <= fVar75) {
									if (dVar65 == 0.5) {
										dVar65 = 1.0;
										goto LAB_02b48624;
									}
									dVar74 = (double)(long)(dVar74 + 0.5);
								}
								else if (dVar65 == -0.5) {
									dVar65 = -1.0;
		LAB_02b48624:
									dVar74 = dStack_a8;
									if (((long)dStack_a8 & 1U) != 0) {
										dVar74 = dStack_a8 + dVar65;
									}
								}
								else {
									dVar74 = (double)(long)(dVar74 + -0.5);
								}
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								dVar65 = (double)func_0x05699b50(dVar76,&dStack_a8);
								if (0.0 <= fVar55) {
									if (dVar65 == 0.5) {
										dVar65 = 1.0;
										goto LAB_02b486d0;
									}
									dVar76 = (double)(long)(dVar76 + 0.5);
								}
								else if (dVar65 == -0.5) {
									dVar65 = -1.0;
		LAB_02b486d0:
									dVar76 = dStack_a8;
									if (((long)dStack_a8 & 1U) != 0) {
										dVar76 = dStack_a8 + dVar65;
									}
								}
								else {
									dVar76 = (double)(long)(dVar76 + -0.5);
								}
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								dVar65 = (double)func_0x05699b50(dVar78,&dStack_a8);
								if (0.0 <= fVar81) {
									if (dVar65 == 0.5) {
										dVar65 = 1.0;
										goto LAB_02b4877c;
									}
									dVar78 = (double)(long)(dVar78 + 0.5);
								}
								else if (dVar65 == -0.5) {
									dVar65 = -1.0;
		LAB_02b4877c:
									dVar78 = dStack_a8;
									if (((long)dStack_a8 & 1U) != 0) {
										dVar78 = dStack_a8 + dVar65;
									}
								}
								else {
									dVar78 = (double)(long)(dVar78 + -0.5);
								}
								uVar46 = 0xffffffff80000000;
								if (dVar66 != INFINITY) {
									uVar46 = (long)(int)dVar66;
								}
								uVar7 = 0xffffff8000000000;
								if (dVar83 != INFINITY) {
									uVar7 = -(ulong)((uint)(int)dVar83 >> 0x1f) & 0xffffff0000000000 | (ulong)(uint)(int)dVar83 << 8;
								}
								uVar8 = 0xffff800000000000;
								if (dVar84 != INFINITY) {
									uVar8 = -(ulong)((uint)(int)dVar84 >> 0x1f) & 0xffff000000000000 | (ulong)(uint)(int)dVar84 << 0x10;
								}
								uVar9 = 0xff80000000000000;
								if (dVar74 != INFINITY) {
									uVar9 = -(ulong)((uint)(int)dVar74 >> 0x1f) & 0xff00000000000000 | (ulong)(uint)(int)dVar74 << 0x18;
								}
								uVar10 = 0x8000000000000000;
								if (dVar76 != INFINITY) {
									uVar10 = (ulong)(uint)(int)dVar76 << 0x20;
								}
								uVar52 = 0;
								if (dVar78 != INFINITY) {
									uVar52 = (ulong)(uint)(int)dVar78 << 0x28;
								}
								uVar52 = uVar7 | uVar46 | uVar8 | uVar9 | uVar10 | uVar52;
								if (((!bVar15) || (legacy)) || (bVar17 = Wardraft_Network_NetDeadband.FingersChanged(uStack_280,uVar52), bVar17)) {
									bVar15 = true;
									uStack_280 = uVar52;
								}
								if (fStack_288 <= fVar79 + 1e-06) {
									if (compact) {
										if (lVar26 == 0) goto LAB_02b495a0;
										uVar46 = 0;
										iVar44 = 0;
										pfVar45 = pfVar4;
										puVar51 = (undefined4 *)(lVar27 + 0x2c);
										pfVar50 = pfVar3;
										pfVar48 = (float *)(lVar26 + 0x28);
										do {
											if (*(uint *)(lVar26 + 0x18) <= uVar46) goto LAB_02b4959c;
											if (lVar23 == 0) goto LAB_02b495a0;
											if (*(uint *)(lVar23 + 0x18) <= uVar46) goto LAB_02b4959c;
											fVar81 = *pfVar48;
											fVar79 = *pfVar45;
											pWVar38 = Wardraft_Dev_V68TrafficSelfTest_TypeInfo;
											if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
												pWVar38 = func_0x02600b6c();
											}
											a.z = fVar81;
											a.x = pfVar48[-2];
											a.y = pfVar48[-1];
											b.z = fVar79;
											b.x = pfVar45[-2];
											b.y = pfVar45[-1];
											iVar18 = Wardraft_Dev_V68TrafficSelfTest.CDiff(a,b,pWVar38);
											if (lVar27 == 0) goto LAB_02b495a0;
											if (*(uint *)(lVar27 + 0x18) <= uVar46) goto LAB_02b4959c;
											q.z = puVar51[-1];
											q.w = *puVar51;
											q._0_8_ = *(undefined8 *)(puVar51 + -3);
											iVar19 = Wardraft_Network_PoseCodec.PackRotation(q);
											if (lVar24 == 0) goto LAB_02b495a0;
											if (*(uint *)(lVar24 + 0x18) <= uVar46) goto LAB_02b4959c;
											q_00.z = pfVar50[-1];
											q_00.w = *pfVar50;
											q_00.x = pfVar50[-3];
											q_00.y = pfVar50[-2];
											iVar20 = Wardraft_Network_PoseCodec.PackRotation(q_00);
											uVar46 = uVar46 + 1;
											pfVar48 = pfVar48 + 3;
											iVar44 = iVar18 + iVar44;
											pfVar50 = pfVar50 + 4;
											puVar51 = puVar51 + 4;
											if (iVar19 != iVar20) {
												iVar44 = iVar44 + 1;
											}
											pfVar45 = pfVar45 + 3;
										} while (uVar46 != 3);
										if (lVar32 == 0) goto LAB_02b495a0;
										uVar46 = 0;
										iVar18 = 0;
										bVar17 = true;
										do {
											bVar13 = bVar17;
											if ((*(uint *)(lVar32 + 0x18) <= uVar46) || (*(uint *)(lVar33 + 0x18) <= uVar46)) goto LAB_02b4959c;
											if (lVar30 == 0) goto LAB_02b495a0;
											if ((*(uint *)(lVar30 + 0x18) <= uVar46) || (*(uint *)(lVar31 + 0x18) <= uVar46)) goto LAB_02b4959c;
											UVar90 = *(lVar33 + uVar46 * 0x10 + 0x20);
											UVar86 = *(lVar32 + uVar46 * 0xc + 0x20);
											UVar87 = *(lVar30 + uVar46 * 0xc + 0x20);
											UVar88 = *(lVar31 + uVar46 * 0x10 + 0x20);
											pWVar38 = Wardraft_Dev_V68TrafficSelfTest_TypeInfo;
											if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
												pWVar38 = func_0x02600b6c();
											}
											iVar19 = Wardraft_Dev_V68TrafficSelfTest.HDiff(UVar86,UVar90,UVar87,UVar88,pWVar38);
											iVar18 = iVar19 + iVar18;
											uVar46 = 1;
											bVar17 = false;
										} while (bVar13);
									}
									else {
										if (lVar26 == 0) goto LAB_02b495a0;
										uVar46 = 0;
										iVar44 = 0;
										pfVar45 = pfVar4;
										puVar51 = (undefined4 *)(lVar27 + 0x2c);
										pfVar50 = pfVar3;
										pfVar48 = (float *)(lVar26 + 0x28);
										do {
											if (*(uint *)(lVar26 + 0x18) <= uVar46) goto LAB_02b4959c;
											if (lVar23 == 0) goto LAB_02b495a0;
											if (*(uint *)(lVar23 + 0x18) <= uVar46) goto LAB_02b4959c;
											fVar81 = *pfVar48;
											fVar79 = *pfVar45;
											pWVar38 = Wardraft_Dev_V68TrafficSelfTest_TypeInfo;
											if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
												pWVar38 = func_0x02600b6c();
											}
											a_00.z = fVar81;
											a_00.x = pfVar48[-2];
											a_00.y = pfVar48[-1];
											b_00.z = fVar79;
											b_00.x = pfVar45[-2];
											b_00.y = pfVar45[-1];
											uVar21 = Wardraft_Dev_V68TrafficSelfTest.Diff(a_00,b_00,pWVar38);
											if (lVar27 == 0) goto LAB_02b495a0;
											if (*(uint *)(lVar27 + 0x18) <= uVar46) goto LAB_02b4959c;
											if (lVar24 == 0) goto LAB_02b495a0;
											if (*(uint *)(lVar24 + 0x18) <= uVar46) goto LAB_02b4959c;
											a_02.z = puVar51[-1];
											a_02.w = *puVar51;
											b_02.z = pfVar50[-1];
											b_02.w = *pfVar50;
											a_02._0_8_ = *(undefined8 *)(puVar51 + -3);
											b_02.x = pfVar50[-3];
											b_02.y = pfVar50[-2];
											iVar18 = Wardraft_Dev_V68TrafficSelfTest.Diff(a_02,b_02,(ulong)uVar21);
											uVar46 = uVar46 + 1;
											pfVar48 = pfVar48 + 3;
											pfVar50 = pfVar50 + 4;
											puVar51 = puVar51 + 4;
											iVar44 = uVar21 + iVar44 + iVar18;
											pfVar45 = pfVar45 + 3;
										} while (uVar46 != 3);
										if (lVar32 == 0) goto LAB_02b495a0;
										uVar46 = 0;
										iVar18 = 0;
										puVar47 = (undefined4 *)(lVar33 + 0x2c);
										pfVar50 = (float *)(lVar32 + 0x28);
										puVar51 = (undefined4 *)(lVar31 + 0x2c);
										pfVar48 = (float *)(lVar30 + 0x28);
										do {
											if (*(uint *)(lVar32 + 0x18) <= uVar46) goto LAB_02b4959c;
											if (lVar30 == 0) goto LAB_02b495a0;
											if (*(uint *)(lVar30 + 0x18) <= uVar46) goto LAB_02b4959c;
											fVar81 = *pfVar50;
											fVar79 = *pfVar48;
											pWVar38 = Wardraft_Dev_V68TrafficSelfTest_TypeInfo;
											if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
												pWVar38 = func_0x02600b6c();
											}
											a_01.z = fVar81;
											a_01.x = pfVar50[-2];
											a_01.y = pfVar50[-1];
											b_01.z = fVar79;
											b_01.x = pfVar48[-2];
											b_01.y = pfVar48[-1];
											uVar21 = Wardraft_Dev_V68TrafficSelfTest.Diff(a_01,b_01,pWVar38);
											if ((*(uint *)(lVar33 + 0x18) <= uVar46) || (*(uint *)(lVar31 + 0x18) <= uVar46)) goto LAB_02b4959c;
											a_03.z = puVar47[-1];
											a_03.w = *puVar47;
											b_03.z = puVar51[-1];
											b_03.w = *puVar51;
											a_03._0_8_ = *(undefined8 *)(puVar47 + -3);
											b_03._0_8_ = *(undefined8 *)(puVar51 + -3);
											iVar19 = Wardraft_Dev_V68TrafficSelfTest.Diff(a_03,b_03,(ulong)uVar21);
											uVar46 = uVar46 + 1;
											pfVar48 = pfVar48 + 3;
											puVar51 = puVar51 + 4;
											pfVar50 = pfVar50 + 3;
											iVar18 = uVar21 + iVar18 + iVar19;
											puVar47 = puVar47 + 4;
										} while (uVar46 != 2);
									}
									bVar17 = (int)uStack_228 != (int)uStack_280;
									uVar21 = 2;
									if (!bVar17) {
										uVar21 = 1;
									}
									uVar6 = (uint)bVar17;
									if ((int)(uStack_228 >> 0x20) != (int)(uStack_280 >> 0x20)) {
										uVar6 = uVar21;
									}
									if ((iStack_284 < 3) || ((bool)(bVar16 ^ 1))) {
										if (lVar23 == 0) goto LAB_02b495a0;
									}
									else {
										if (lVar28 == 0) goto LAB_02b495a0;
										lVar41 = 0;
										uVar46 = 0;
										iStack_2dc = iStack_2dc + 6;
										pfVar45 = (float *)(lVar29 + 0x2c);
										pfVar48 = (float *)(lVar35 + 0x2c);
										puVar51 = (undefined4 *)(lVar37 + 0x2c);
										pfVar50 = pfVar3;
										do {
											if (*(uint *)(lVar28 + 0x18) <= uVar46) goto LAB_02b4959c;
											pfVar42 = (float *)(lVar28 + 0x28 + lVar41);
											pfVar49 = pfVar42 + -2;
											fVar79 = *pfVar49;
											fVar81 = pfVar42[-1];
											fVar54 = *pfVar42;
											if (compact) {
												pWVar38 = Wardraft_Dev_V68TrafficSelfTest_TypeInfo;
												if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
													pWVar38 = func_0x02600b6c();
												}
												v.z = fVar54;
												v.x = pfVar49[0];
												v.y = pfVar49[1];
												UVar87 = Wardraft_Dev_V68TrafficSelfTest.DecP(v,pWVar38);
												fVar54 = UVar87.z;
												fVar81 = UVar87.y;
												fVar79 = UVar87.x;
											}
											if (lVar23 == 0) goto LAB_02b495a0;
											if (*(uint *)(lVar23 + 0x18) <= uVar46) goto LAB_02b4959c;
											pUVar5 = (lVar23 + 0x20 + lVar41);
											fVar75 = pUVar5.x;
											fVar55 = pUVar5.y;
											fVar56 = pUVar5.z;
											UVar87 = *pUVar5;
											if (compact) {
												pWVar38 = Wardraft_Dev_V68TrafficSelfTest_TypeInfo;
												if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
													pWVar38 = func_0x02600b6c();
												}
												UVar87 = Wardraft_Dev_V68TrafficSelfTest.DecP(UVar87,pWVar38);
												fVar56 = UVar87.z;
												fVar55 = UVar87.y;
												fVar75 = UVar87.x;
											}
											if (lVar29 == 0) goto LAB_02b495a0;
											if (*(uint *)(lVar29 + 0x18) <= uVar46) goto LAB_02b4959c;
											pfVar49 = pfVar45 + -3;
											fVar68 = *pfVar49;
											fVar69 = pfVar45[-2];
											fVar77 = pfVar45[-1];
											fVar57 = *pfVar45;
											if (compact) {
												if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												q_01.w = fVar57;
												q_01.z = fVar77;
												q_01.x = pfVar49[0];
												q_01.y = pfVar49[1];
												iVar19 = Wardraft_Network_PoseCodec.PackRotation(q_01);
												UVar88 = Wardraft_Network_PoseCodec.UnpackRotation(iVar19);
												fVar57 = UVar88.w;
												fVar77 = UVar88.z;
												fVar69 = UVar88.y;
												fVar68 = UVar88.x;
											}
											if (lVar24 == 0) goto LAB_02b495a0;
											if (*(uint *)(lVar24 + 0x18) <= uVar46) goto LAB_02b4959c;
											pfVar49 = pfVar50 + -3;
											fVar58 = *pfVar49;
											fVar59 = pfVar50[-2];
											fVar60 = pfVar50[-1];
											fVar61 = *pfVar50;
											if (compact) {
												if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												q_02.w = fVar61;
												q_02.z = fVar60;
												q_02.x = pfVar49[0];
												q_02.y = pfVar49[1];
												iVar19 = Wardraft_Network_PoseCodec.PackRotation(q_02);
												UVar88 = Wardraft_Network_PoseCodec.UnpackRotation(iVar19);
												fVar61 = UVar88.w;
												fVar60 = UVar88.z;
												fVar59 = UVar88.y;
												fVar58 = UVar88.x;
											}
											a_04.y = fVar69;
											a_04.x = fVar68;
											a_04.w = fVar57;
											a_04.z = fVar77;
											b_04.y = fVar59;
											b_04.x = fVar58;
											b_04.w = fVar61;
											b_04.z = fVar60;
											UVar88 = UnityEngine_Quaternion.Slerp(a_04,b_04,0.5);
											if (lVar36 == 0) goto LAB_02b495a0;
											if ((*(uint *)(lVar36 + 0x18) <= uVar46) || (*(uint *)(lVar34 + 0x18) <= uVar46)) goto LAB_02b4959c;
											if (lVar37 == 0) goto LAB_02b495a0;
											if ((*(uint *)(lVar37 + 0x18) <= uVar46) || (*(uint *)(lVar35 + 0x18) <= uVar46)) goto LAB_02b4959c;
											pfVar49 = (float *)(lVar36 + 0x28 + lVar41);
											fVar68 = pfVar49[-2];
											a_05.z = puVar51[-1];
											a_05.w = *puVar51;
											fVar69 = pfVar49[-1];
											fVar77 = *pfVar49;
											pfVar49 = (float *)((long)pfVar2 + lVar41);
											fVar57 = pfVar49[-2];
											fVar62 = pfVar49[-1];
											fVar63 = *pfVar49;
											b_05.z = pfVar48[-1];
											b_05.w = *pfVar48;
											a_05._0_8_ = *(undefined8 *)(puVar51 + -3);
											b_05.x = pfVar48[-3];
											b_05.y = pfVar48[-2];
											UVar90 = UnityEngine_Quaternion.Slerp(a_05,b_05,0.5);
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar73 = Wardraft_Network_NetDeadband.AngleDeg(UVar88,UVar90);
											if (*(uint *)(lVar34 + 0x18) <= uVar46) goto LAB_02b4959c;
											fVar80 = pfVar49[-2];
											fVar85 = pfVar49[-1];
											fVar82 = *(float *)((long)pfVar2 + lVar41);
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											if (*(uint *)(lVar35 + 0x18) <= uVar46) goto LAB_02b4959c;
											b_06.z = pfVar48[-1];
											b_06.w = *pfVar48;
											a_06.y = fVar59;
											a_06.x = fVar58;
											a_06.w = fVar61;
											a_06.z = fVar60;
											b_06.x = pfVar48[-3];
											b_06.y = pfVar48[-2];
											fVar58 = Wardraft_Network_NetDeadband.AngleDeg(a_06,b_06);
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar79 = (fVar79 + (fVar75 - fVar79) * 0.5) - (fVar68 + (fVar57 - fVar68) * 0.5);
											fVar81 = (fVar81 + (fVar55 - fVar81) * 0.5) - (fVar69 + (fVar62 - fVar69) * 0.5);
											fVar82 = fVar56 - fVar82;
											fVar54 = (fVar54 + (fVar56 - fVar54) * 0.5) - (fVar77 + (fVar63 - fVar77) * 0.5);
											dVar74 = (double)SQRT((fVar75 - fVar80) * (fVar75 - fVar80) + (fVar55 - fVar85) * (fVar55 - fVar85) + fVar82 * fVar82) * 1000.0;
											dVar65 = (double)SQRT(fVar79 * fVar79 + fVar81 * fVar81 + fVar54 * fVar54) * 1000.0;
											dStack_1e0 = dStack_1e0 + dVar65 + dVar74;
											dStack_1e8 = dStack_1e8 + (double)fVar73 + (double)fVar58;
											dVar65 = System_Math.Max(dVar65,dVar74);
											dStack_1d0 = System_Math.Max(dStack_1d0,dVar65);
											dVar65 = System_Math.Max((double)fVar73,(double)fVar58);
											dStack_1d8 = System_Math.Max(dStack_1d8,dVar65);
											lVar41 = lVar41 + 0xc;
											uVar46 = uVar46 + 1;
											pfVar48 = pfVar48 + 4;
											puVar51 = puVar51 + 4;
											pfVar50 = pfVar50 + 4;
											pfVar45 = pfVar45 + 4;
										} while (lVar41 != 0x24);
									}
									lVar41 = 0;
									uVar46 = 0;
									fStack_288 = fStack_288 + 0.03125;
									do {
										if (*(uint *)(lVar23 + 0x18) <= uVar46) goto LAB_02b4959c;
										if (lVar28 == 0) goto LAB_02b495a0;
										if (*(uint *)(lVar28 + 0x18) <= uVar46) goto LAB_02b4959c;
										lVar43 = lVar23 + lVar41;
										uVar70 = *(undefined4 *)(lVar43 + 0x28);
										*(undefined8 *)(lVar28 + lVar41 + 0x20) = *(undefined8 *)(lVar43 + 0x20);
										*(undefined4 *)(lVar28 + lVar41 + 0x28) = uVar70;
										if (lVar24 == 0) goto LAB_02b495a0;
										if (*(uint *)(lVar24 + 0x18) <= uVar46) goto LAB_02b4959c;
										if (lVar29 == 0) goto LAB_02b495a0;
										if (*(uint *)(lVar29 + 0x18) <= uVar46) goto LAB_02b4959c;
										puVar11 = (undefined8 *)(lVar24 + 0x20 + uVar46 * 0x10);
										uVar64 = *puVar11;
										puVar12 = (undefined8 *)(lVar29 + 0x20 + uVar46 * 0x10);
										puVar12[1] = puVar11[1];
										*puVar12 = uVar64;
										if (*(uint *)(lVar23 + 0x18) <= uVar46) goto LAB_02b4959c;
										if (lVar26 == 0) goto LAB_02b495a0;
										if (*(uint *)(lVar26 + 0x18) <= uVar46) goto LAB_02b4959c;
										uVar70 = *(undefined4 *)(lVar43 + 0x28);
										*(undefined8 *)(lVar26 + lVar41 + 0x20) = *(undefined8 *)(lVar23 + lVar41 + 0x20);
										*(undefined4 *)(lVar26 + lVar41 + 0x28) = uVar70;
										if (*(uint *)(lVar24 + 0x18) <= uVar46) goto LAB_02b4959c;
										if (lVar27 == 0) goto LAB_02b495a0;
										if (*(uint *)(lVar27 + 0x18) <= uVar46) goto LAB_02b4959c;
										puVar11 = (undefined8 *)(lVar24 + 0x20 + uVar46 * 0x10);
										uVar64 = *puVar11;
										puVar12 = (undefined8 *)(lVar27 + 0x20 + uVar46 * 0x10);
										puVar12[1] = puVar11[1];
										*puVar12 = uVar64;
										if (*(uint *)(lVar34 + 0x18) <= uVar46) goto LAB_02b4959c;
										if (lVar36 == 0) goto LAB_02b495a0;
										if (*(uint *)(lVar36 + 0x18) <= uVar46) goto LAB_02b4959c;
										uVar70 = *(undefined4 *)(lVar34 + lVar41 + 0x28);
										*(undefined8 *)(lVar36 + lVar41 + 0x20) = *(undefined8 *)(lVar34 + lVar41 + 0x20);
										*(undefined4 *)(lVar36 + lVar41 + 0x28) = uVar70;
										if (*(uint *)(lVar35 + 0x18) <= uVar46) goto LAB_02b4959c;
										if (lVar37 == 0) goto LAB_02b495a0;
										if (*(uint *)(lVar37 + 0x18) <= uVar46) goto LAB_02b4959c;
										lVar41 = lVar41 + 0xc;
										puVar11 = (undefined8 *)(lVar35 + 0x20 + uVar46 * 0x10);
										uVar64 = *puVar11;
										puVar12 = (undefined8 *)(lVar37 + 0x20 + uVar46 * 0x10);
										puVar12[1] = puVar11[1];
										*puVar12 = uVar64;
										uVar46 = uVar46 + 1;
									} while (lVar41 != 0x24);
									if (lVar30 == 0) goto LAB_02b495a0;
									uVar46 = 0;
									bVar17 = true;
									do {
										bVar13 = bVar17;
										if (*(uint *)(lVar30 + 0x18) <= uVar46) goto LAB_02b4959c;
										if (lVar32 == 0) goto LAB_02b495a0;
										if (*(uint *)(lVar32 + 0x18) <= uVar46) goto LAB_02b4959c;
										lVar41 = lVar30 + uVar46 * 0xc;
										uVar70 = *(undefined4 *)(lVar41 + 0x28);
										lVar43 = lVar32 + uVar46 * 0xc;
										*(undefined8 *)(lVar43 + 0x20) = *(undefined8 *)(lVar41 + 0x20);
										*(undefined4 *)(lVar43 + 0x28) = uVar70;
										if ((*(uint *)(lVar31 + 0x18) <= uVar46) || (*(uint *)(lVar33 + 0x18) <= uVar46)) goto LAB_02b4959c;
										lVar41 = lVar31 + uVar46 * 0x10;
										uVar64 = *(undefined8 *)(lVar41 + 0x20);
										lVar43 = lVar33 + uVar46 * 0x10;
										*(undefined8 *)(lVar43 + 0x28) = *(undefined8 *)(lVar41 + 0x28);
										*(undefined8 *)(lVar43 + 0x20) = uVar64;
										uVar46 = 1;
										bVar17 = false;
									} while (bVar13);
									if (0 < iStack_284) {
										dStack_2c0 = dStack_2c0 + (double)iVar44;
										dStack_2c8 = dStack_2c8 + (double)iVar18;
										dStack_2d0 = dStack_2d0 + (double)uVar6;
										if (0 < (int)(iVar18 + uVar6 + iVar44)) {
											dStack_2d8 = dStack_2d8 + 1.0;
										}
									}
									iStack_284 = iStack_284 + 1;
									bVar16 = 1;
									uStack_228 = uStack_280;
								}
								iVar22 = iVar22 + 1;
								if (iVar22 == 0x1518) {
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									iVar22 = System_Math.Max(1,iStack_284 + -1);
									dVar65 = (double)iVar22;
									if (iStack_2dc < 1) {
										dStack_e0 = 0.0;
										dStack_1e8 = 0.0;
									}
									else {
										dStack_e0 = dStack_1e0 / (double)iStack_2dc;
										dStack_1e8 = dStack_1e8 / (double)iStack_2dc;
									}
									__return_storage_ptr__.objectsPerTick = dStack_2d8 / dVar65;
									__return_storage_ptr__.wordsPerTick = dStack_2c0 / dVar65;
									__return_storage_ptr__.maxPosMm = dStack_1d0;
									__return_storage_ptr__.meanPosMm = dStack_e0;
									__return_storage_ptr__.maxRotDeg = dStack_1d8;
									__return_storage_ptr__.meanRotDeg = dStack_1e8;
									__return_storage_ptr__.fingerWordsPerTick = dStack_2d0 / dVar65;
									__return_storage_ptr__.holdWordsPerTick = dStack_2c8 / dVar65;
									return;
								}
							} while( true );
						}
					}
				}
			}
		LAB_02b4959c:
			ThrowIndexOutOfRangeException();
		}
		LAB_02b495a0:
		ThrowNullReferenceException();
	}

	private static int Diff(float a, float b)
	{
		return (int)(a != b);
	}

	private static int CDiff(Vector3 a, Vector3 b)
	{
		uint uVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		int iVar5;
		int iVar6;
		int iVar7;
		uint uVar8;

		iVar2 = Wardraft_Network_PoseCodec.Q(a.x);
		iVar3 = Wardraft_Network_PoseCodec.Q(b.x);
		iVar4 = Wardraft_Network_PoseCodec.Q(a.y);
		iVar5 = Wardraft_Network_PoseCodec.Q(b.y);
		iVar6 = Wardraft_Network_PoseCodec.Q(a.z);
		iVar7 = Wardraft_Network_PoseCodec.Q(b.z);
		uVar8 = 2;
		if (iVar2 == iVar3) {
			uVar8 = 1;
		}
		uVar1 = (uint)(iVar2 != iVar3);
		if (iVar4 != iVar5) {
			uVar1 = uVar8;
		}
		if (iVar6 != iVar7) {
			uVar1 = uVar1 + 1;
		}
		return uVar1;
	}

	private static int HDiff(Vector3 ap, Quaternion aq, Vector3 bp, Quaternion bq)
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		int iVar5;
		int iVar6;
		longlong lVar7;
		longlong lVar8;
		uint uVar9;

		lVar7 = Wardraft_Network_PoseCodec.PackRotationFine(aq);
		lVar8 = Wardraft_Network_PoseCodec.PackRotationFine(bq);
		iVar3 = Wardraft_Network_PoseCodec.PackXY(ap);
		iVar4 = Wardraft_Network_PoseCodec.PackXY(bp);
		iVar5 = Wardraft_Network_PoseCodec.PackZAnchor(ap,1);
		iVar6 = Wardraft_Network_PoseCodec.PackZAnchor(bp,1);
		bVar2 = (int)lVar7 != (int)lVar8;
		uVar9 = 2;
		if (!bVar2) {
			uVar9 = 1;
		}
		uVar1 = (uint)bVar2;
		if (iVar3 != iVar4) {
			uVar1 = uVar9;
		}
		if ((int)((ulong)lVar7 >> 0x20) != (int)((ulong)lVar8 >> 0x20)) {
			uVar1 = uVar1 + 1;
		}
		if (iVar5 != iVar6) {
			uVar1 = uVar1 + 1;
		}
		return uVar1;
	}

	private static Vector3 DecP(Vector3 v)
	{
		int iVar1;
		float fVar2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;

		iVar1 = Wardraft_Network_PoseCodec.Q(v.x);
		UVar4.x = Wardraft_Network_PoseCodec.D(iVar1);
		iVar1 = Wardraft_Network_PoseCodec.Q(v.y);
		fVar2 = Wardraft_Network_PoseCodec.D(iVar1);
		iVar1 = Wardraft_Network_PoseCodec.Q(v.z);
		fVar3 = Wardraft_Network_PoseCodec.D(iVar1);
		UVar4.y = fVar2;
		UVar4.z = fVar3;
		return UVar4;
	}

	private static Quaternion DecQ(Quaternion q)
	{
		uint uVar1;
		System_IndexOutOfRangeException_o *this;
		System_String_o *message;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		undefined8 uVar2;
		UnityEngine_Quaternion_StaticFields *pUVar3;
		uint uVar4;
		uint uVar5;
		UnityEngine_Vector4_StaticFields *pUVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Quaternion_o UVar14;

		uVar1 = Wardraft_Network_PoseCodec.PackRotation(q);
		uVar2 = 0;
		pUVar6 = UnityEngine_Vector4_TypeInfo.static_fields;
		uVar4 = 0;
		fVar11 = (pUVar6.zeroVector).x;
		fVar7 = (pUVar6.zeroVector).y;
		fVar8 = (pUVar6.zeroVector).z;
		fVar9 = (pUVar6.zeroVector).w;
		fVar10 = 0.0;
		uVar5 = 2;
		do {
			if ((uVar1 & 3) != uVar4) {
				if (3 < uVar4) {
					func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
					this = func_0x02600c80();
					message = func_0x02600a20(&"Invalid Vector4 index!");
					System_IndexOutOfRangeException.ctor(this,message);
					uVar2 = func_0x02600a20(&Method_UnityEngine_Vector4_set_Item__);
					FUN_02600b5c(this,uVar2);
				}
				fVar12 = (float)NEON_fminnm((float)(uVar1 >> (ulong)(uVar5 & 0x1f) & 0x3ff),0x447f8000);
				fVar13 = (fVar12 / 1022.0 + fVar12 / 1022.0) * 0.70710677 + -0.70710677;
				fVar12 = fVar13;
				switch(uVar4) {
				case 1:
					fVar7 = fVar13;
					fVar12 = fVar11;
					break;
				case 2:
					fVar12 = fVar11;
					fVar8 = fVar13;
					break;
				case 3:
					fVar12 = fVar11;
					fVar9 = fVar13;
				}
				fVar10 = fVar10 + fVar13 * fVar13;
				uVar5 = uVar5 + 10;
				fVar11 = fVar12;
			}
			uVar4 = uVar4 + 1;
		} while (uVar4 != 4);
		fVar10 = 1.0 - fVar10;
		if (fVar10 <= 0.0) {
			fVar10 = 0.0;
		}
		fVar10 = SQRT(fVar10);
		fVar12 = fVar10;
		switch(uVar1 & 3) {
		case 1:
			fVar7 = fVar10;
			fVar12 = fVar11;
			break;
		case 2:
			fVar12 = fVar11;
			fVar8 = fVar10;
			break;
		case 3:
			fVar12 = fVar11;
			fVar9 = fVar10;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar2 = extraout_x1_01;
		}
		fVar11 = SQRT(fVar9 * fVar9 + fVar8 * fVar8 + fVar12 * fVar12 + fVar7 * fVar7);
		if (1e-06 <= fVar11) {
			fVar12 = fVar12 / fVar11;
			fVar7 = fVar7 / fVar11;
			fVar8 = fVar8 / fVar11;
			fVar9 = fVar9 / fVar11;
		}
		else {
			pUVar3 = UnityEngine_Quaternion_TypeInfo.static_fields;
			fVar12 = (pUVar3.identityQuaternion).x;
			fVar7 = (pUVar3.identityQuaternion).y;
			fVar8 = (pUVar3.identityQuaternion).z;
			fVar9 = (pUVar3.identityQuaternion).w;
		}
		UVar14.y = fVar7;
		UVar14.x = fVar12;
		UVar14.w = fVar9;
		UVar14.z = fVar8;
		return UVar14;
	}

	private static int Diff(Vector3 a, Vector3 b)
	{
		uint uVar1;
		bool bVar2;
		uint uVar3;

		if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = a.x != b.x;
		uVar3 = 2;
		if (!bVar2) {
			uVar3 = 1;
		}
		uVar1 = (uint)bVar2;
		if (a.y != b.y) {
			uVar1 = uVar3;
		}
		if (a.z != b.z) {
			uVar1 = uVar1 + 1;
		}
		return uVar1;
	}

	private static int Diff(Quaternion a, Quaternion b)
	{
		uint uVar1;
		bool bVar2;
		uint uVar3;

		if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = a.x != b.x;
		uVar3 = 2;
		if (!bVar2) {
			uVar3 = 1;
		}
		uVar1 = (uint)bVar2;
		if (a.y != b.y) {
			uVar1 = uVar3;
		}
		if (a.z != b.z) {
			uVar1 = uVar1 + 1;
		}
		if (a.w != b.w) {
			uVar1 = uVar1 + 1;
		}
		return uVar1;
	}

	[IteratorStateMachine(typeof(V68TrafficSelfTest.<Test>d__28))]
	private IEnumerator Test()
	{
		Wardraft_Dev_V68TrafficSelfTest__Test_d__28_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_V68TrafficSelfTest_<Test>d__28_TypeInfo,method);
		Wardraft_Dev_V68TrafficSelfTest_<Test>d__28.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private void PartA()
	{
		uint uVar1;
		long lVar2;
		double dVar3;
		double dVar4;
		double dVar5;
		double dVar6;
		double dVar7;
		double dVar8;
		double dVar9;
		double dVar10;
		double dVar11;
		double dVar12;
		double dVar13;
		double dVar14;
		double dVar15;
		double dVar16;
		System_String_o *pSVar17;
		System_Object_array *pSVar18;
		Il2CppObject *pIVar19;
		long lVar20;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		undefined8 uVar21;
		MethodInfo *in_x4;
		ulong uVar22;
		Wardraft_Dev_V68TrafficSelfTest_Profile_array *pWVar23;
		System_String_o *pSVar24;
		System_Text_StringBuilder_o *pSVar25;
		float *pfVar26;
		ulong uVar27;
		double dVar28;
		double dVar29;
		double dStack_248;
		double dStack_240;
		double dStack_238;
		double dStack_230;
		double dStack_228;
		double dStack_220;
		double dStack_218;
		double dStack_210;
		double dStack_208;
		double dStack_200;
		double dStack_1f8;
		double dStack_1f0;
		double dStack_1e8;
		double dStack_1e0;
		double dStack_1d8;
		double dStack_1d0;
		double dStack_1c8;
		Wardraft_Dev_V68TrafficSelfTest_Profile_o WStack_1c0;
		Wardraft_Dev_V68TrafficSelfTest_Profile_o WStack_188;
		Wardraft_Dev_V68TrafficSelfTest_SimResult_o aWStack_150 [2];
		float fStack_d0;
		float fStack_cc;
		float fStack_c8;
		float fStack_c4;
		float fStack_c0;
		int iStack_bc;
		float fStack_b8;
		undefined4 uStack_b4;
		long lStack_a8;

		lVar2 = tpidr_el0;
		lStack_a8 = *(long *)(lVar2 + 0x28);
		if (this.r != null) {
			System_Text_StringBuilder.AppendLine(this.r,"A. simulated play (60 s each, 90 fps, 32 ticks/s; words = changed 4-byte state words of ONE player object per tick)");
			if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar23 = Wardraft_Dev_V68TrafficSelfTest.Profiles;
			if (pWVar23 != null) {
				if (0 < (int)pWVar23.Length) {
					uVar27 = 0;
					uVar22 = pWVar23.Length & 0xffffffff;
					pfVar26 = &pWVar23[0].headPos;
					do {
						if (uVar22 <= uVar27) {
		LAB_02b56870:
							ThrowIndexOutOfRangeException();
						}
						_fStack_c8 = *(undefined8 *)(pfVar26 + 6);
						_fStack_d0 = *(undefined8 *)(pfVar26 + 4);
						_fStack_b8 = *(undefined8 *)(pfVar26 + 10);
						_fStack_c0 = *(undefined8 *)(pfVar26 + 8);
						aWStack_150[1].fingerWordsPerTick = *(double *)(pfVar26 + 2);
						aWStack_150[1].holdWordsPerTick = *(double *)pfVar26;
						pSVar24 = ((pfVar26 + -2)).name;
						aWStack_150[1].maxPosMm = *(double *)(pfVar26 + 6);
						aWStack_150[1].meanPosMm = *(double *)(pfVar26 + 4);
						aWStack_150[1].maxRotDeg = *(double *)(pfVar26 + 10);
						aWStack_150[1].meanRotDeg = *(double *)(pfVar26 + 8);
						aWStack_150[1].objectsPerTick = *(double *)(pfVar26 + 2);
						aWStack_150[1].wordsPerTick = *(double *)pfVar26;
						if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						WStack_188._32_8_ = aWStack_150[1].maxPosMm;
						WStack_188._24_8_ = aWStack_150[1].meanPosMm;
						WStack_188._48_8_ = aWStack_150[1].maxRotDeg;
						WStack_188._40_8_ = aWStack_150[1].meanRotDeg;
						WStack_188._16_8_ = aWStack_150[1].objectsPerTick;
						WStack_188._8_8_ = aWStack_150[1].wordsPerTick;
						WStack_188.name = pSVar24;
						Wardraft_Dev_V68TrafficSelfTest.Simulate(aWStack_150,&WStack_188,true,7,0.0009,0.09,false,in_x4);
						dVar29 = aWStack_150[0].fingerWordsPerTick;
						dVar15 = aWStack_150[0].holdWordsPerTick;
						dVar13 = aWStack_150[0].maxRotDeg;
						dVar11 = aWStack_150[0].meanRotDeg;
						dVar9 = aWStack_150[0].maxPosMm;
						dVar7 = aWStack_150[0].meanPosMm;
						dVar5 = aWStack_150[0].objectsPerTick;
						dVar3 = aWStack_150[0].wordsPerTick;
						WStack_1c0._16_8_ = aWStack_150[1].fingerWordsPerTick;
						WStack_1c0._8_8_ = aWStack_150[1].holdWordsPerTick;
						WStack_1c0.handRotDeg = fStack_c8;
						WStack_1c0.noisePos = fStack_c4;
						WStack_1c0.handPos = fStack_d0;
						WStack_1c0.handHz = fStack_cc;
						WStack_1c0.supportWobble = fStack_b8;
						WStack_1c0._52_4_ = uStack_b4;
						WStack_1c0.noiseRotDeg = fStack_c0;
						WStack_1c0.gunHands = iStack_bc;
						WStack_1c0.name = pSVar24;
						Wardraft_Dev_V68TrafficSelfTest.Simulate(aWStack_150,&WStack_1c0,false,7,0.0009,0.09,false,in_x4);
						dVar28 = aWStack_150[0].fingerWordsPerTick;
						dVar16 = aWStack_150[0].holdWordsPerTick;
						dVar14 = aWStack_150[0].maxRotDeg;
						dVar12 = aWStack_150[0].meanRotDeg;
						dVar10 = aWStack_150[0].maxPosMm;
						dVar8 = aWStack_150[0].meanPosMm;
						dVar6 = aWStack_150[0].objectsPerTick;
						dVar4 = aWStack_150[0].wordsPerTick;
						pSVar25 = this.r;
						pSVar17 = System_String.Concat("  ",pSVar24);
						if (pSVar25 == null) goto LAB_02b56880;
						System_Text_StringBuilder.AppendLine(pSVar25,pSVar17);
						pSVar25 = this.r;
						pSVar18 = func_0x02600adc(object___TypeInfo,8);
						aWStack_150[0].wordsPerTick = dVar3;
						pIVar19 = func_0x02600b74(double_TypeInfo,aWStack_150);
						if (pSVar18 == null) goto LAB_02b56880;
						if ((pIVar19 != null) && (lVar20 = func_0x02600b70(pIVar19,(((pSVar18.obj).klass)._1).element_class), lVar20 == 0)) {
		LAB_02b56874:
							uVar21 = func_0x02600cac();
							FUN_02600b5c(uVar21,0);
						}
						if ((int)pSVar18.Length == 0) goto LAB_02b56870;
						pSVar18[0] = pIVar19;
						func_0x026009b8(pSVar18.m_Items,pIVar19);
						dStack_1c8 = dVar15;
						pIVar19 = func_0x02600b74(double_TypeInfo,&dStack_1c8);
						if ((pIVar19 != null) && (lVar20 = func_0x02600b70(pIVar19,(((pSVar18.obj).klass)._1).element_class), lVar20 == 0)) goto LAB_02b56874;
						if ((uint)pSVar18.Length < 2) goto LAB_02b56870;
						pSVar18[1] = pIVar19;
						func_0x026009b8(pSVar18.m_Items + 1,pIVar19);
						dStack_1d0 = dVar29;
						pIVar19 = func_0x02600b74(double_TypeInfo,&dStack_1d0);
						if ((pIVar19 != null) && (lVar20 = func_0x02600b70(pIVar19,(((pSVar18.obj).klass)._1).element_class), lVar20 == 0)) goto LAB_02b56874;
						if ((uint)pSVar18.Length < 3) goto LAB_02b56870;
						pSVar18[2] = pIVar19;
						func_0x026009b8(pSVar18.m_Items + 2,pIVar19);
						dStack_1d8 = dVar5 * 100.0;
						pIVar19 = func_0x02600b74(double_TypeInfo,&dStack_1d8);
						if ((pIVar19 != null) && (lVar20 = func_0x02600b70(pIVar19,(((pSVar18.obj).klass)._1).element_class), lVar20 == 0)) goto LAB_02b56874;
						if ((uint)pSVar18.Length < 4) goto LAB_02b56870;
						pSVar18[3] = pIVar19;
						func_0x026009b8(pSVar18.m_Items + 3,pIVar19);
						dStack_1e0 = dVar7;
						pIVar19 = func_0x02600b74(double_TypeInfo,&dStack_1e0);
						if ((pIVar19 != null) && (lVar20 = func_0x02600b70(pIVar19,(((pSVar18.obj).klass)._1).element_class), lVar20 == 0)) goto LAB_02b56874;
						if ((uint)pSVar18.Length < 5) goto LAB_02b56870;
						pSVar18[4] = pIVar19;
						func_0x026009b8(pSVar18.m_Items + 4,pIVar19);
						dStack_1e8 = dVar11;
						pIVar19 = func_0x02600b74(double_TypeInfo,&dStack_1e8);
						if ((pIVar19 != null) && (lVar20 = func_0x02600b70(pIVar19,(((pSVar18.obj).klass)._1).element_class), lVar20 == 0)) goto LAB_02b56874;
						if ((uint)pSVar18.Length < 6) goto LAB_02b56870;
						pSVar18[5] = pIVar19;
						func_0x026009b8(pSVar18.m_Items + 5,pIVar19);
						dStack_1f0 = dVar9;
						pIVar19 = func_0x02600b74(double_TypeInfo,&dStack_1f0);
						if ((pIVar19 != null) && (lVar20 = func_0x02600b70(pIVar19,(((pSVar18.obj).klass)._1).element_class), lVar20 == 0)) goto LAB_02b56874;
						if ((uint)pSVar18.Length < 7) goto LAB_02b56870;
						pSVar18[6] = pIVar19;
						func_0x026009b8(pSVar18.m_Items + 6,pIVar19);
						dStack_1f8 = dVar13;
						pIVar19 = func_0x02600b74(double_TypeInfo,&dStack_1f8);
						if ((pIVar19 != null) && (lVar20 = func_0x02600b70(pIVar19,(((pSVar18.obj).klass)._1).element_class), lVar20 == 0)) goto LAB_02b56874;
						if ((uint)pSVar18.Length < 8) goto LAB_02b56870;
						pSVar18[7] = pIVar19;
						func_0x026009b8(pSVar18.m_Items + 7,pIVar19);
						pSVar17 = System_String.Format("    v67: pose {0:F2} + hold {1:F2} + fingers {2:F2} words/tick, object sent {3:F0} % of ticks; remote error mean {4:F3} mm / {5:F4} deg, max {6:F3} mm / {7:F4} deg",pSVar18);
						if (pSVar25 == null) goto LAB_02b56880;
						System_Text_StringBuilder.AppendLine(pSVar25,pSVar17);
						pSVar25 = this.r;
						pSVar18 = func_0x02600adc(object___TypeInfo,8);
						dStack_200 = dVar4;
						pIVar19 = func_0x02600b74(double_TypeInfo,&dStack_200);
						if (pSVar18 == null) goto LAB_02b56880;
						if ((pIVar19 != null) && (lVar20 = func_0x02600b70(pIVar19,(((pSVar18.obj).klass)._1).element_class), lVar20 == 0)) goto LAB_02b56874;
						if ((int)pSVar18.Length == 0) goto LAB_02b56870;
						pSVar18[0] = pIVar19;
						func_0x026009b8(pSVar18.m_Items,pIVar19);
						dStack_208 = dVar16;
						pIVar19 = func_0x02600b74(double_TypeInfo,&dStack_208);
						if ((pIVar19 != null) && (lVar20 = func_0x02600b70(pIVar19,(((pSVar18.obj).klass)._1).element_class), lVar20 == 0)) goto LAB_02b56874;
						if ((uint)pSVar18.Length < 2) goto LAB_02b56870;
						pSVar18[1] = pIVar19;
						func_0x026009b8(pSVar18.m_Items + 1,pIVar19);
						dStack_210 = dVar28;
						pIVar19 = func_0x02600b74(double_TypeInfo,&dStack_210);
						if ((pIVar19 != null) && (lVar20 = func_0x02600b70(pIVar19,(((pSVar18.obj).klass)._1).element_class), lVar20 == 0)) goto LAB_02b56874;
						if ((uint)pSVar18.Length < 3) goto LAB_02b56870;
						pSVar18[2] = pIVar19;
						func_0x026009b8(pSVar18.m_Items + 2,pIVar19);
						dStack_218 = dVar6 * 100.0;
						pIVar19 = func_0x02600b74(double_TypeInfo,&dStack_218);
						if ((pIVar19 != null) && (lVar20 = func_0x02600b70(pIVar19,(((pSVar18.obj).klass)._1).element_class), lVar20 == 0)) goto LAB_02b56874;
						if ((uint)pSVar18.Length < 4) goto LAB_02b56870;
						pSVar18[3] = pIVar19;
						func_0x026009b8(pSVar18.m_Items + 3,pIVar19);
						dStack_220 = dVar8;
						pIVar19 = func_0x02600b74(double_TypeInfo,&dStack_220);
						if ((pIVar19 != null) && (lVar20 = func_0x02600b70(pIVar19,(((pSVar18.obj).klass)._1).element_class), lVar20 == 0)) goto LAB_02b56874;
						if ((uint)pSVar18.Length < 5) goto LAB_02b56870;
						pSVar18[4] = pIVar19;
						func_0x026009b8(pSVar18.m_Items + 4,pIVar19);
						dStack_228 = dVar12;
						pIVar19 = func_0x02600b74(double_TypeInfo,&dStack_228);
						if ((pIVar19 != null) && (lVar20 = func_0x02600b70(pIVar19,(((pSVar18.obj).klass)._1).element_class), lVar20 == 0)) goto LAB_02b56874;
						if ((uint)pSVar18.Length < 6) goto LAB_02b56870;
						pSVar18[5] = pIVar19;
						func_0x026009b8(pSVar18.m_Items + 5,pIVar19);
						dStack_230 = dVar10;
						pIVar19 = func_0x02600b74(double_TypeInfo,&dStack_230);
						if ((pIVar19 != null) && (lVar20 = func_0x02600b70(pIVar19,(((pSVar18.obj).klass)._1).element_class), lVar20 == 0)) goto LAB_02b56874;
						if ((uint)pSVar18.Length < 7) goto LAB_02b56870;
						pSVar18[6] = pIVar19;
						func_0x026009b8(pSVar18.m_Items + 6,pIVar19);
						dStack_238 = dVar14;
						pIVar19 = func_0x02600b74(double_TypeInfo,&dStack_238);
						if ((pIVar19 != null) && (lVar20 = func_0x02600b70(pIVar19,(((pSVar18.obj).klass)._1).element_class), lVar20 == 0)) goto LAB_02b56874;
						if ((uint)pSVar18.Length < 8) goto LAB_02b56870;
						pSVar18[7] = pIVar19;
						func_0x026009b8(pSVar18.m_Items + 7,pIVar19);
						pSVar17 = System_String.Format("    v68: pose {0:F2} + hold {1:F2} + fingers {2:F2} words/tick, object sent {3:F0} % of ticks; remote error mean {4:F3} mm / {5:F4} deg, max {6:F3} mm / {7:F4} deg",pSVar18);
						if (pSVar25 == null) goto LAB_02b56880;
						System_Text_StringBuilder.AppendLine(pSVar25,pSVar17);
						pSVar25 = this.r;
						dVar29 = dVar3 + dVar15 + dVar29;
						dVar28 = dVar4 + dVar16 + dVar28;
						dStack_240 = dVar29;
						pIVar19 = func_0x02600b74(double_TypeInfo,&dStack_240);
						dStack_248 = dVar28;
						arg1 = func_0x02600b74(double_TypeInfo,&dStack_248);
						pSVar17 = "    words {0:F2} -> {1:F2} ({2:F0} % fewer)";
						aWStack_150[0].wordsPerTick = 0.0;
						if (0.0 < dVar29) {
							aWStack_150[0].wordsPerTick = (1.0 - dVar28 / dVar29) * 100.0;
						}
						arg2 = func_0x02600b74(double_TypeInfo,aWStack_150);
						in_x4 = 0x0;
						pSVar17 = System_String.Format(pSVar17,pIVar19,arg1,arg2);
						if (pSVar25 == null) goto LAB_02b56880;
						System_Text_StringBuilder.AppendLine(pSVar25,pSVar17);
						pSVar17 = System_String.Concat(pSVar24,": never more words");
						Wardraft_Dev_V68TrafficSelfTest.Check(this,dVar28 <= dVar29 + 1e-09,pSVar17,arg2);
						pSVar17 = System_String.Concat(pSVar24,": mean remote error within the deadband of v67");
						Wardraft_Dev_V68TrafficSelfTest.Check(this,dVar12 <= dVar11 + 0.09000000357627869 && dVar8 <= dVar7 + 0.8999999761581421,pSVar17,arg2);
						pSVar24 = System_String.Concat(pSVar24,": max remote error < v67 max + 1 mm / 0.1 deg");
						Wardraft_Dev_V68TrafficSelfTest.Check(this,dVar10 < dVar9 + 1.0 && dVar14 < dVar13 + 0.1,pSVar24,arg2);
						uVar27 = uVar27 + 1;
						pfVar26 = pfVar26 + 0xe;
						uVar1 = (uint)pWVar23.Length;
						uVar22 = (ulong)uVar1;
					} while ((long)uVar27 < (long)(int)uVar1);
				}
				if (*(long *)(lVar2 + 0x28) == lStack_a8) {
					return;
				}
				FUN_05699c00();
			}
		}
		LAB_02b56880:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(V68TrafficSelfTest.<PartB>d__30))]
	private IEnumerator PartB()
	{
		Wardraft_Dev_V68TrafficSelfTest__PartB_d__30_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_V68TrafficSelfTest_<PartB>d__30_TypeInfo,method);
		Wardraft_Dev_V68TrafficSelfTest_<PartB>d__30.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private void Finish()
	{
		int iVar1;
		Il2CppObject *arg0;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_Text_StringBuilder_o *pSVar3;
		int iStack_24;

		if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_NetworkedPlayer_TypeInfo,method);
			method = extraout_x1_00;
		}
		Wardraft_Network_NetworkedPlayer.LegacyPoseCopy = false;
		iVar1 = this.fails;
		if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_V68TrafficSelfTest_TypeInfo,method);
			method = extraout_x1_01;
		}
		if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_V68TrafficSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_V68TrafficSelfTest._Failures_k__BackingField = iVar1;
		pSVar3 = this.r;
		pSVar2 = "RESULT: PASS";
		if (this.fails != 0) {
			iStack_24 = this.fails;
			arg0 = func_0x02600b74(int_TypeInfo,&iStack_24);
			pSVar2 = System_String.Format("RESULT: FAIL ({0})",arg0);
		}
		if (pSVar3 != null) {
			System_Text_StringBuilder.AppendLine(pSVar3,pSVar2);
			pSVar3 = this.r;
			if (pSVar3 != null) {
				pSVar2 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_V68TrafficSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_V68TrafficSelfTest._LastReport_k__BackingField = pSVar2;
				func_0x026009b8(Wardraft_Dev_V68TrafficSelfTest_TypeInfo.static_fields,pSVar2);
				if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 = Wardraft_Dev_V68TrafficSelfTest._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar2);
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 = UnityEngine_Application.get_dataPath();
				if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 = System_IO_Path.GetDirectoryName(pSVar2);
				pSVar2 = System_IO_Path.Combine(pSVar2,"Logs/v68_traffic_selftest.txt");
				if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_IO_File.WriteAllText(pSVar2,Wardraft_Dev_V68TrafficSelfTest. _LastReport_k__BackingField);
				if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_V68TrafficSelfTest._Running_k__BackingField = false;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Dev_V68TrafficSelfTest_Profile_array *pWVar1;
		Wardraft_Dev_V68TrafficSelfTest_Profile_array **ppWVar2;
		System_String_o *pSStack_78;
		undefined8 uStack_70;
		undefined8 uStack_68;
		undefined8 uStack_60;
		undefined8 uStack_58;
		undefined8 uStack_50;
		undefined8 uStack_48;

		Wardraft_Dev_V68TrafficSelfTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_V68TrafficSelfTest_TypeInfo.static_fields,"");
		pWVar1 =  func_0x02600adc(Wardraft_Dev_V68TrafficSelfTest_Profile___TypeInfo,4);
		pSStack_78 = "dead still (AFK / resting)";
		uStack_68 = 0;
		uStack_70 = 0;
		uStack_58 = 0;
		uStack_60 = 0;
		uStack_48 = 0;
		uStack_50 = 0;
		func_0x026009b8(&pSStack_78);
		uStack_68 = 0x3e4ccccd00000000;
		uStack_70 = 0x3e4ccccd00000000;
		uStack_58 = 0x38fba88200000000;
		uStack_60 = 0x3e99999a00000000;
		uStack_50 = CONCAT44(uStack_50._4_4_,0x3c449ba6);
		if (pWVar1 != null) {
			if ((int)pWVar1.Length != 0) {
				*(undefined8 *)&pWVar1[0].supportWobble = uStack_48;
				pWVar1[0].handPos = 0.0;
				pWVar1[0].handHz = 0.3;
				pWVar1[0].headRotDeg = 0.0;
				pWVar1[0].headRotHz = 0.2;
				pWVar1[0].noiseRotDeg = 0.012;
				pWVar1[0].gunHands = uStack_50._4_4_;
				pWVar1[0].handRotDeg = 0.0;
				pWVar1[0].noisePos = 0.00012;
				pWVar1[0].headPos = 0.0;
				pWVar1[0].headHz = 0.2;
				pWVar1[0].name = pSStack_78;
				func_0x026009b8(pWVar1.m_Items,0);
				pSStack_78 = "plane lobby idle (standing, talking)";
				uStack_48 = 0;
				uStack_50 = 0;
				uStack_58 = 0;
				uStack_60 = 0;
				uStack_68 = 0;
				uStack_70 = 0;
				func_0x026009b8(&pSStack_78);
				uStack_68 = 0x3e19999a40c00000;
				uStack_70 = 0x3e8000003c03126f;
				uStack_58 = 0x391d49523fc00000;
				uStack_60 = 0x3e99999a3b83126f;
				uStack_50 = CONCAT44(uStack_50._4_4_,0x3c75c28f);
				if (1 < (uint)pWVar1.Length) {
					*(undefined8 *)&pWVar1[1].supportWobble = uStack_48;
					pWVar1[1].noiseRotDeg = 0.015;
					pWVar1[1].gunHands = uStack_50._4_4_;
					pWVar1[1].handRotDeg = 1.5;
					pWVar1[1].noisePos = 0.00015;
					pWVar1[1].handPos = 0.004;
					pWVar1[1].handHz = 0.3;
					pWVar1[1].headRotDeg = 6.0;
					pWVar1[1].headRotHz = 0.15;
					pWVar1[1].headPos = 0.008;
					pWVar1[1].headHz = 0.25;
					pWVar1[1].name = pSStack_78;
					func_0x026009b8(pWVar1.m_Items + 1,0);
					pSStack_78 = "match holding an angle (gun, 2 hands)";
					uStack_48 = 0;
					uStack_50 = 0;
					uStack_58 = 0;
					uStack_60 = 0;
					uStack_68 = 0;
					uStack_70 = 0;
					func_0x026009b8(&pSStack_78);
					uStack_68 = 0x3e4ccccd3fc00000;
					uStack_70 = 0x3e4ccccd3b83126f;
					uStack_58 = 0x391d49523f4ccccd;
					uStack_60 = 0x3e8000003b449ba6;
					uStack_50 = 0x23c75c28f;
					uStack_48 = CONCAT44(uStack_48._4_4_,0x3ac49ba6);
					if (2 < (uint)pWVar1.Length) {
						*(undefined8 *)&pWVar1[2].supportWobble = uStack_48;
						pWVar1[2].handPos = 0.003;
						pWVar1[2].handHz = 0.25;
						pWVar1[2].headRotDeg = 1.5;
						pWVar1[2].headRotHz = 0.2;
						pWVar1[2].noiseRotDeg = 0.015;
						pWVar1[2].gunHands = 2;
						pWVar1[2].handRotDeg = 0.8;
						pWVar1[2].noisePos = 0.00015;
						pWVar1[2].headPos = 0.004;
						pWVar1[2].headHz = 0.2;
						pWVar1[2].name = pSStack_78;
						func_0x026009b8(pWVar1.m_Items + 2,0);
						pSStack_78 = "match fighting (moving, gun in 1 hand)";
						uStack_48 = 0;
						uStack_50 = 0;
						uStack_58 = 0;
						uStack_60 = 0;
						uStack_68 = 0;
						uStack_70 = 0;
						func_0x026009b8(&pSStack_78);
						uStack_68 = 0x3e99999a420c0000;
						uStack_70 = 0x3f0000003e800000;
						uStack_58 = 0x3951b71741f00000;
						uStack_60 = 0x3f4ccccd3eb33333;
						uStack_50 = 0x13ca3d70a;
						if (3 < (uint)pWVar1.Length) {
							*(undefined8 *)&pWVar1[3].supportWobble = uStack_48;
							pWVar1[3].noiseRotDeg = 0.02;
							pWVar1[3].gunHands = 1;
							pWVar1[3].handRotDeg = 30.0;
							pWVar1[3].noisePos = 0.0002;
							pWVar1[3].handPos = 0.35;
							pWVar1[3].handHz = 0.8;
							pWVar1[3].headRotDeg = 35.0;
							pWVar1[3].headRotHz = 0.3;
							pWVar1[3].headPos = 0.25;
							pWVar1[3].headHz = 0.5;
							pWVar1[3].name = pSStack_78;
							func_0x026009b8(pWVar1.m_Items + 3,0);
							ppWVar2 = &Wardraft_Dev_V68TrafficSelfTest.Profiles;
							*ppWVar2 = pWVar1;
							func_0x026009b8(ppWVar2,pWVar1);
							return;
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static float <Simulate>g__Gauss|20_0(ref V68TrafficSelfTest.<>c__DisplayClass20_0 )
	{
		long *plVar1;
		double dVar2;
		double dVar3;

		plVar1 = (long *)*param_1;
		if (plVar1 != (long *)0x0) {
			dVar2 = (double)(**(code **)(*plVar1 + 0x1b8))(plVar1,*(undefined8 *)(*plVar1 + 0x1c0));
			param_1 = (long *)*param_1;
			if (param_1 != (long *)0x0) {
				dVar3 = (double)(**(code **)(*param_1 + 0x1b8))(param_1,*(undefined8 *)(*param_1 + 0x1c0));
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				dVar2 = (double)FUN_05699c50(1.0 - dVar2);
				dVar3 = (double)FUN_05699c60(dVar3 * 6.283185307179586);
				return (float)(SQRT(dVar2 * -2.0) * dVar3);
			}
		}
		ThrowNullReferenceException();
	}
}

