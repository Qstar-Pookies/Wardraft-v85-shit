// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[NetworkStructWeaved(4)]
public struct PlayerPoseSync.CompactPose : INetworkStruct // TypeDefIndex: 456
{
	// Fields
	public int x; // 0x0
	public int y; // 0x4
	public int z; // 0x8
	public int rot; // 0xC
}

// Namespace: Wardraft.Network
[NetworkBehaviourWeaved(13)]
public class PlayerPoseSync : NetworkBehaviour // TypeDefIndex: 457
{
	// Fields
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[DefaultForProperty("HeadPose", 0, 4)]
	[WeaverGenerated]
	private PlayerPoseSync.CompactPose _HeadPose; // 0x68
	[WeaverGenerated]
	[DefaultForProperty("LeftPose", 4, 4)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	private PlayerPoseSync.CompactPose _LeftPose; // 0x78
	[WeaverGenerated]
	[DefaultForProperty("RightPose", 8, 4)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	private PlayerPoseSync.CompactPose _RightPose; // 0x88
	[WeaverGenerated]
	[DefaultForProperty("TeleportKey", 12, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	private int _TeleportKey; // 0x98
	private Transform head; // 0xA0
	private Transform left; // 0xA8
	private Transform right; // 0xB0
	private NetworkBehaviour.PropertyReader<PlayerPoseSync.CompactPose> headReader; // 0xB8
	private NetworkBehaviour.PropertyReader<PlayerPoseSync.CompactPose> leftReader; // 0xBC
	private NetworkBehaviour.PropertyReader<PlayerPoseSync.CompactPose> rightReader; // 0xC0
	private NetworkBehaviour.PropertyReader<int> keyReader; // 0xC4
	private bool readersReady; // 0xC8

	// Properties
	[Networked]
	[NetworkedWeaved(0, 4)]
	private PlayerPoseSync.CompactPose HeadPose { get; set; }
	[NetworkedWeaved(4, 4)]
	[Networked]
	private PlayerPoseSync.CompactPose LeftPose { get; set; }
	[NetworkedWeaved(8, 4)]
	[Networked]
	private PlayerPoseSync.CompactPose RightPose { get; set; }
	[NetworkedWeaved(12, 1)]
	[Networked]
	private int TeleportKey { get; set; }
	private bool Valid { get; }
	public int Key { get; }

	// Methods

	private PlayerPoseSync.CompactPose get_HeadPose()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != null) {
			return *this.Ptr;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerPoseSync.HeadPose. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerPoseSync_get_HeadPose__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_HeadPose(PlayerPoseSync.CompactPose value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;
		int *piVar2;

		piVar2 = this.Ptr;
		if (piVar2 != (int *)0x0) {
			*(long *)piVar2 = value._0_8_;
			*(long *)(piVar2 + 2) = value._8_8_;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerPoseSync.HeadPose. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerPoseSync_set_HeadPose__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private PlayerPoseSync.CompactPose get_LeftPose()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			return *(this.Ptr + 4);
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerPoseSync.LeftPose. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerPoseSync_get_LeftPose__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_LeftPose(PlayerPoseSync.CompactPose value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;
		int *piVar2;

		piVar2 = this.Ptr;
		if (piVar2 != (int *)0x0) {
			*(long *)(piVar2 + 4) = value._0_8_;
			*(long *)(piVar2 + 6) = value._8_8_;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerPoseSync.LeftPose. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerPoseSync_set_LeftPose__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private PlayerPoseSync.CompactPose get_RightPose()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			return *(this.Ptr + 8);
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerPoseSync.RightPose. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerPoseSync_get_RightPose__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_RightPose(PlayerPoseSync.CompactPose value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;
		int *piVar2;

		piVar2 = this.Ptr;
		if (piVar2 != (int *)0x0) {
			*(long *)(piVar2 + 8) = value._0_8_;
			*(long *)(piVar2 + 10) = value._8_8_;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerPoseSync.RightPose. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerPoseSync_set_RightPose__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private int get_TeleportKey()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			return this.Ptr[0xc];
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerPoseSync.TeleportKey. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerPoseSync_get_TeleportKey__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_TeleportKey(int value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			this.Ptr[0xc] = value;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerPoseSync.TeleportKey. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerPoseSync_set_TeleportKey__);
		FUN_02600b5c(__this_00,uVar1);
	}

	public void Bind(Transform headT, Transform leftT, Transform rightT)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Transform_o **ppUVar4;

		ppUVar4 = &this.head;
		*ppUVar4 = headT;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppUVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppUVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public override void Spawned()
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Object_o *x;
		Fusion_NetworkObject_o *pFVar3;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *in_x4;
		MethodInfo *in_x7;
		UnityEngine_Transform_o *pUVar4;
		undefined1 auVar5 [16];
		Wardraft_Network_PlayerPoseSync_CompactPose_o a;
		Wardraft_Network_PlayerPoseSync_CompactPose_o a_00;
		Wardraft_Network_PlayerPoseSync_CompactPose_o WVar6;

		pUVar4 = this.head;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
		if (bVar1) {
			x =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<NetworkedPlayer>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				Wardraft_Network_PlayerPoseSync.Bind(this,x[4].monitor,x[5].klass,x[5].monitor,in_x4);
			}
		}
		iVar2 = FUN_0322cfa0(this,"HeadPose", Method_Fusion_NetworkBehaviour_GetPropertyReader<PlayerPoseSync_CompactPose>__);
		(this.headReader).Offset = iVar2;
		iVar2 = FUN_0322cfa0(this,"LeftPose", Method_Fusion_NetworkBehaviour_GetPropertyReader<PlayerPoseSync_CompactPose>__);
		(this.leftReader).Offset = iVar2;
		iVar2 = FUN_0322cfa0(this,"RightPose", Method_Fusion_NetworkBehaviour_GetPropertyReader<PlayerPoseSync_CompactPose>__);
		(this.rightReader).Offset = iVar2;
		iVar2 = FUN_0322ccdc(this,"TeleportKey", Method_Fusion_NetworkBehaviour_GetPropertyReader<int>__);
		pFVar3 = this._object;
		(this.keyReader).Offset = iVar2;
		this.readersReady = true;
		method_00 = extraout_x1_00;
		if ((pFVar3 != null) && (((byte)pFVar3.RuntimeFlags >> 1 & 1) == 0)) {
			auVar5 = func_0x02763d4c(pFVar3,0);
			method_00 = auVar5._8_8_;
			if ((auVar5._0_8_ & 1) != 0) {
				return;
			}
		}
		bVar1 = Wardraft_Network_PlayerPoseSync.get_Valid(this,method_00);
		if (!bVar1) {
			return;
		}
		a = Wardraft_Network_PlayerPoseSync.get_HeadPose(this,method_01);
		a_00 = Wardraft_Network_PlayerPoseSync.get_LeftPose(this,a._8_8_);
		WVar6 = Wardraft_Network_PlayerPoseSync.get_RightPose(this,a_00._8_8_);
		Wardraft_Network_PlayerPoseSync.Apply(this,this.head,a,a,1.0,true,in_x7);
		Wardraft_Network_PlayerPoseSync.Apply(this,this.left,a_00,a_00,1.0,true,in_x7);
		pUVar4 = this.right;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
		if ((WVar6._8_8_ >> 0x20 != 0) && (!bVar1)) {
			Wardraft_Network_PoseCodec.UnpackRotation(WVar6.rot,method_02);
			__this_00 = UnityEngine_Component.get_transform(this);
			if (__this_00 != null) {
				UnityEngine_Transform.TransformPoint(__this_00,(float)WVar6.x * 0.00048828125,(float)WVar6.y * 0.00048828125, (float)WVar6.z * 0.00048828125);
				UnityEngine_Transform.get_rotation(__this_00);
				if (pUVar4 != null) {
					if (pcRam0000000005e1b380 == (code *)0x0) {
						pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b380)(pUVar4,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
					return;
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private bool get_Valid()
	{
		bool bVar1;
		ulong uVar2;
		int iVar3;
		MethodInfo *extraout_x1;
		Fusion_Simulation_o *pFVar4;
		Fusion_NetworkObject_o *pFVar5;
		Fusion_NetworkRunner_o *exists;
		int *piVar6;
		System_Span_int__o SStack_40;
		long lStack_28;

		pFVar5 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar5,null);
		if (!bVar1) {
			return false;
		}
		pFVar5 = this._object;
		if (pFVar5 != null) {
			exists = pFVar5._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Implicit(exists);
			if (!bVar1) {
				return false;
			}
			if (pFVar5._runner != null) {
				lStack_28 = 0;
				bVar1 = false;
				if ((pFVar5 != null) && (pFVar4 = pFVar5._runner._simulation, pFVar4 != null)) {
					SStack_40._pointer._value = 0;
					SStack_40._length = 0;
					SStack_40._12_4_ = 0;
					piVar6 = pFVar5.Ptr;
					if (piVar6 == (int *)0x0) {
						SStack_40._8_8_ = 0;
					}
					else {
						if ((long)(short)piVar6[1] < 0) {
							System_ThrowHelper.ThrowArgumentOutOfRangeException();
						}
						SStack_40._8_8_ = (long)(short)piVar6[1] & 0xffffffff;
					}
					SStack_40._pointer._value = (longlong)piVar6;
					bVar1 = System_Span<int>.get_IsEmpty(&SStack_40,Method_System_Span<int>_get_IsEmpty__);
					if (bVar1) {
						iVar3 = 0;
					}
					else {
						iVar3 = *pFVar5.Ptr;
					}
					uVar2 = FUN_02db6430(pFVar4,iVar3,&lStack_28,0);
					if ((uVar2 & 1) == 0) {
						bVar1 = false;
					}
					else {
						bVar1 = pFVar5 == *(Fusion_NetworkObject_o **)(lStack_28 + 0xf0);
					}
				}
				return bVar1;
			}
		}
		ThrowNullReferenceException();
	}

	public void Publish()
	{
		bool bVar1;
		Fusion_NetworkObject_o *pFVar2;
		ulong uVar3;
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar5;
		MethodInfo *in_x3;
		UnityEngine_Transform_o *pUVar6;
		Wardraft_Network_PlayerPoseSync_CompactPose_o WVar7;
		Wardraft_Network_PlayerPoseSync_CompactPose_o WVar8;

		bVar1 = Wardraft_Network_PlayerPoseSync.get_Valid(this,method);
		if ((((bVar1) && (pFVar2 = this._object, pFVar2 != null)) && (((byte)pFVar2.RuntimeFlags >> 1 & 1) == 0)) && (uVar3 = func_0x02763d4c(pFVar2,0), (uVar3 & 1) != 0)) {
			pUVar6 = this.head;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar5 = 0x0;
			bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar1) {
				WVar7 = Wardraft_Network_PlayerPoseSync.get_HeadPose(this,method_00);
				WVar8 = Wardraft_Network_PlayerPoseSync.Encode(this,this.head,pMVar5);
				if (((WVar7.x != WVar8.x) || (WVar7.y != WVar8.y)) || ((WVar7.z != WVar8.z || (WVar7.rot != WVar8.rot)))) {
					Wardraft_Network_PlayerPoseSync.set_HeadPose(this,WVar8,in_x3);
				}
			}
			pUVar6 = this.left;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar5 = 0x0;
			bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar1) {
				WVar7 = Wardraft_Network_PlayerPoseSync.get_LeftPose(this,method_01);
				WVar8 = Wardraft_Network_PlayerPoseSync.Encode(this,this.left,pMVar5);
				if (((WVar7.x != WVar8.x) || (WVar7.y != WVar8.y)) || ((WVar7.z != WVar8.z || (WVar7.rot != WVar8.rot)))) {
					Wardraft_Network_PlayerPoseSync.set_LeftPose(this,WVar8,in_x3);
				}
			}
			pUVar6 = this.right;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar5 = 0x0;
			bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar1) {
				WVar7 = Wardraft_Network_PlayerPoseSync.get_RightPose(this,method_02);
				WVar8 = Wardraft_Network_PlayerPoseSync.Encode(this,this.right,pMVar5);
				if ((((WVar7.x != WVar8.x) || (WVar7.y != WVar8.y)) || (WVar7.z != WVar8.z)) || (WVar7.rot != WVar8.rot)) {
					if (this.Ptr != (int *)0x0) {
						*(this.Ptr + 8) = WVar8;
						return;
					}
					func_0x02600a20(&System_InvalidOperationException_TypeInfo);
					__this_00 = func_0x02600c80();
					message = func_0x02600a20(&"Error when accessing PlayerPoseSync.RightPose. Networked properties can only be accessed when Spawned() has been called.");
					System_InvalidOperationException.ctor(__this_00,message);
					uVar4 = func_0x02600a20(&Method_Wardraft_Network_PlayerPoseSync_set_RightPose__);
					FUN_02600b5c(__this_00,uVar4);
				}
			}
		}
		return;
	}

	public void Teleport()
	{
		bool bVar1;
		int iVar2;
		Fusion_NetworkObject_o *pFVar3;
		ulong uVar4;
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *in_x2;
		MethodInfo *pMVar6;
		MethodInfo *in_x3;
		UnityEngine_Transform_o *pUVar7;
		undefined1 auVar8 [16];
		Wardraft_Network_PlayerPoseSync_CompactPose_o WVar9;
		Wardraft_Network_PlayerPoseSync_CompactPose_o WVar10;

		bVar1 = Wardraft_Network_PlayerPoseSync.get_Valid(this,method);
		if ((((bVar1) && (pFVar3 = this._object, pFVar3 != null)) && (((byte)pFVar3.RuntimeFlags >> 1 & 1) == 0)) && (auVar8 = func_0x02763d4c(pFVar3,0), (auVar8._0_8_ & 1) != 0)) {
			iVar2 = Wardraft_Network_PlayerPoseSync.get_TeleportKey(this,auVar8._8_8_);
			Wardraft_Network_PlayerPoseSync.set_TeleportKey(this,iVar2 + 1,in_x2);
			pMVar6 = extraout_x1;
			bVar1 = Wardraft_Network_PlayerPoseSync.get_Valid(this,pMVar6);
			if (((bVar1) && (pFVar3 = this._object, pFVar3 != null)) && ((((byte)pFVar3.RuntimeFlags >> 1 & 1) == 0 && (uVar4 = func_0x02763d4c(pFVar3,0), (uVar4 & 1) != 0)))) {
				pUVar7 = this.head;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar6 = 0x0;
				bVar1 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (bVar1) {
					WVar9 = Wardraft_Network_PlayerPoseSync.get_HeadPose(this,method_00);
					WVar10 = Wardraft_Network_PlayerPoseSync.Encode(this,this.head,pMVar6);
					if (((WVar9.x != WVar10.x) || (WVar9.y != WVar10.y)) || ((WVar9.z != WVar10.z || (WVar9.rot != WVar10.rot)))) {
						Wardraft_Network_PlayerPoseSync.set_HeadPose(this,WVar10,in_x3);
					}
				}
				pUVar7 = this.left;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar6 = 0x0;
				bVar1 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (bVar1) {
					WVar9 = Wardraft_Network_PlayerPoseSync.get_LeftPose(this,method_01);
					WVar10 = Wardraft_Network_PlayerPoseSync.Encode(this,this.left,pMVar6);
					if ((((WVar9.x != WVar10.x) || (WVar9.y != WVar10.y)) || (WVar9.z != WVar10.z)) || (WVar9.rot != WVar10.rot)) {
						Wardraft_Network_PlayerPoseSync.set_LeftPose(this,WVar10,in_x3);
					}
				}
				pUVar7 = this.right;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar6 = 0x0;
				bVar1 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (bVar1) {
					WVar9 = Wardraft_Network_PlayerPoseSync.get_RightPose(this,method_02);
					WVar10 = Wardraft_Network_PlayerPoseSync.Encode(this,this.right,pMVar6);
					if (((WVar9.x != WVar10.x) || (WVar9.y != WVar10.y)) || ((WVar9.z != WVar10.z || (WVar9.rot != WVar10.rot)))) {
						if (this.Ptr != (int *)0x0) {
							*(this.Ptr + 8) = WVar10;
							return;
						}
						func_0x02600a20(&System_InvalidOperationException_TypeInfo);
						__this_00 = func_0x02600c80();
						message = func_0x02600a20(&"Error when accessing PlayerPoseSync.RightPose. Networked properties can only be accessed when Spawned() has been called.");
						System_InvalidOperationException.ctor(__this_00,message);
						uVar5 = func_0x02600a20(&Method_Wardraft_Network_PlayerPoseSync_set_RightPose__);
						FUN_02600b5c(__this_00,uVar5);
					}
				}
			}
			return;
		}
		return;
	}

	private static bool Differs(PlayerPoseSync.CompactPose a, PlayerPoseSync.CompactPose b)
	{
		bool bVar1;

		bVar1 = true;
		if ((a.x == b.x) && (a.y == b.y)) {
			if (a.z != b.z) {
				return true;
			}
			bVar1 = a.rot != b.rot;
		}
		return bVar1;
	}

	private PlayerPoseSync.CompactPose Encode(Transform t)
	{
		uint uVar1;
		uint uVar2;
		int iVar3;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		Wardraft_Network_PlayerPoseSync_CompactPose_o WVar13;
		UnityEngine_Quaternion_o UVar14;

		__this_00 = UnityEngine_Component.get_transform(this);
		if ((t != null) && (UVar12 = UnityEngine_Transform.get_position(t), __this_00 != null)) {
			UVar12 = UnityEngine_Transform.InverseTransformPoint(__this_00,UVar12);
			UVar14 = UnityEngine_Transform.get_rotation(__this_00);
			UVar14 = UnityEngine_Quaternion.Inverse(UVar14);
			fVar10 = UVar14.w;
			fVar8 = UVar14.z;
			fVar6 = UVar14.y;
			fVar4 = UVar14.x;
			UVar14 = UnityEngine_Transform.get_rotation(t);
			fVar11 = UVar14.w;
			fVar9 = UVar14.z;
			fVar7 = UVar14.y;
			fVar5 = UVar14.x;
			WVar13.x = Wardraft_Network_PoseCodec.Q(UVar12.x,method_00);
			uVar1 = Wardraft_Network_PoseCodec.Q(UVar12.y,(ulong)WVar13.x);
			uVar2 = Wardraft_Network_PoseCodec.Q(UVar12.z,(ulong)uVar1);
			UVar14.y = (fVar8 * fVar5 + fVar10 * fVar7 + fVar6 * fVar11) - fVar4 * fVar9;
			UVar14.x = (fVar6 * fVar9 + fVar10 * fVar5 + fVar4 * fVar11) - fVar8 * fVar7;
			UVar14.w = ((fVar10 * fVar11 - fVar4 * fVar5) - fVar6 * fVar7) - fVar8 * fVar9;
			UVar14.z = (fVar4 * fVar7 + fVar10 * fVar9 + fVar8 * fVar11) - fVar6 * fVar5;
			iVar3 = Wardraft_Network_PoseCodec.PackRotation(UVar14,(ulong)uVar2);
			WVar13.rot = iVar3;
			WVar13.z = uVar2;
			WVar13.y = uVar1;
			return WVar13;
		}
		ThrowNullReferenceException();
	}

	public override void Render()
	{
		Fusion_NetworkBehaviourBuffer_o first;
		Fusion_NetworkBehaviourBuffer_o first_00;
		Fusion_NetworkBehaviourBuffer_o first_01;
		Fusion_NetworkBehaviourBuffer_o first_02;
		Fusion_NetworkBehaviourBuffer_o first_03;
		Fusion_NetworkBehaviourBuffer_o first_04;
		Fusion_NetworkBehaviourBuffer_o first_05;
		Fusion_NetworkBehaviourBuffer_o first_06;
		bool bVar1;
		int iVar2;
		int iVar3;
		Fusion_NetworkObject_o *pFVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *in_x7;
		UnityEngine_Transform_o *pUVar5;
		undefined1 auVar6 [16];
		Wardraft_Network_PlayerPoseSync_CompactPose_o WVar7;
		Wardraft_Network_PlayerPoseSync_CompactPose_o WVar8;
		float fStack_64;
		Fusion_NetworkBehaviourBuffer_o FStack_60;
		Fusion_NetworkBehaviourBuffer_o FStack_50;

		FStack_50._ptr = (int *)0x0;
		FStack_50._length = 0;
		FStack_50._tick.Raw = 0;
		FStack_60._ptr = (int *)0x0;
		FStack_60._length = 0;
		FStack_60._tick.Raw = 0;
		fStack_64 = 0.0;
		bVar1 = Wardraft_Network_PlayerPoseSync.get_Valid(this,method);
		if ((bVar1) && (((pFVar4 = this._object, method_00 = extraout_x1_00, pFVar4 == 0x0 || (((byte)pFVar4.RuntimeFlags >> 1 & 1) != 0)) || (auVar6 = func_0x02763d4c(pFVar4,0), method_00 = auVar6._8_8_, (auVar6._0_8_ & 1) == 0)))) {
			if ((this.readersReady == false) || (bVar1 = Fusion_NetworkBehaviour.TryGetSnapshotsBuffers(this,&FStack_50,&FStack_60,&fStack_64), method_00 = extraout_x1_01, !bVar1)) {
				Wardraft_Network_PlayerPoseSync.ApplyLatest(this,method_00);
			}
			else {
				first_03._length = FStack_50._length;
				first_03._tick.Raw = FStack_50._tick.Raw;
				first_03._ptr = FStack_50._ptr;
				iVar2 = Fusion_NetworkBehaviour_PropertyReader<int>.Read(&this.keyReader,first_03,  Method_Fusion_NetworkBehaviour_PropertyReader<int>_Read__);
				first._length = FStack_60._length;
				first._tick.Raw = FStack_60._tick.Raw;
				first._ptr = FStack_60._ptr;
				iVar3 = Fusion_NetworkBehaviour_PropertyReader<int>.Read(&this.keyReader,first,  Method_Fusion_NetworkBehaviour_PropertyReader<int>_Read__);
				pUVar5 = this.head;
				first_04._length = FStack_50._length;
				first_04._tick.Raw = FStack_50._tick.Raw;
				first_04._ptr = FStack_50._ptr;
				bVar1 = iVar2 != iVar3;
				WVar7 = Fusion_NetworkBehaviour_PropertyReader<PlayerPoseSync_CompactPose>.Read(&this.headReader,first_04,  Method_Fusion_NetworkBehaviour_PropertyReader<PlayerPoseSync_CompactPose>_Read__);
				first_00._length = FStack_60._length;
				first_00._tick.Raw = FStack_60._tick.Raw;
				first_00._ptr = FStack_60._ptr;
				WVar8 = Fusion_NetworkBehaviour_PropertyReader<PlayerPoseSync_CompactPose>.Read(&this.headReader,first_00,  Method_Fusion_NetworkBehaviour_PropertyReader<PlayerPoseSync_CompactPose>_Read__);
				Wardraft_Network_PlayerPoseSync.Apply(this,pUVar5,WVar7,WVar8,fStack_64,bVar1,in_x7);
				first_05._length = FStack_50._length;
				first_05._tick.Raw = FStack_50._tick.Raw;
				first_05._ptr = FStack_50._ptr;
				pUVar5 = this.left;
				WVar7 = Fusion_NetworkBehaviour_PropertyReader<PlayerPoseSync_CompactPose>.Read(&this.leftReader,first_05,  Method_Fusion_NetworkBehaviour_PropertyReader<PlayerPoseSync_CompactPose>_Read__);
				first_01._length = FStack_60._length;
				first_01._tick.Raw = FStack_60._tick.Raw;
				first_01._ptr = FStack_60._ptr;
				WVar8 = Fusion_NetworkBehaviour_PropertyReader<PlayerPoseSync_CompactPose>.Read(&this.leftReader,first_01,  Method_Fusion_NetworkBehaviour_PropertyReader<PlayerPoseSync_CompactPose>_Read__);
				Wardraft_Network_PlayerPoseSync.Apply(this,pUVar5,WVar7,WVar8,fStack_64,bVar1,in_x7);
				first_06._length = FStack_50._length;
				first_06._tick.Raw = FStack_50._tick.Raw;
				first_06._ptr = FStack_50._ptr;
				pUVar5 = this.right;
				WVar7 = Fusion_NetworkBehaviour_PropertyReader<PlayerPoseSync_CompactPose>.Read(&this.rightReader,first_06,  Method_Fusion_NetworkBehaviour_PropertyReader<PlayerPoseSync_CompactPose>_Read__);
				first_02._length = FStack_60._length;
				first_02._tick.Raw = FStack_60._tick.Raw;
				first_02._ptr = FStack_60._ptr;
				WVar8 = Fusion_NetworkBehaviour_PropertyReader<PlayerPoseSync_CompactPose>.Read(&this.rightReader,first_02,  Method_Fusion_NetworkBehaviour_PropertyReader<PlayerPoseSync_CompactPose>_Read__);
				Wardraft_Network_PlayerPoseSync.Apply(this,pUVar5,WVar7,WVar8,fStack_64,bVar1,in_x7);
			}
		}
		return;
	}

	private void ApplyLatest()
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		UnityEngine_Transform_o *x;
		MethodInfo *method_01;
		MethodInfo *in_x7;
		Wardraft_Network_PlayerPoseSync_CompactPose_o a;
		Wardraft_Network_PlayerPoseSync_CompactPose_o a_00;
		Wardraft_Network_PlayerPoseSync_CompactPose_o WVar2;

		bVar1 = Wardraft_Network_PlayerPoseSync.get_Valid(this,method);
		if (!bVar1) {
			return;
		}
		a = Wardraft_Network_PlayerPoseSync.get_HeadPose(this,method_00);
		a_00 = Wardraft_Network_PlayerPoseSync.get_LeftPose(this,a._8_8_);
		WVar2 = Wardraft_Network_PlayerPoseSync.get_RightPose(this,a_00._8_8_);
		Wardraft_Network_PlayerPoseSync.Apply(this,this.head,a,a,1.0,true,in_x7);
		Wardraft_Network_PlayerPoseSync.Apply(this,this.left,a_00,a_00,1.0,true,in_x7);
		x = this.right;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if ((WVar2._8_8_ >> 0x20 != 0) && (!bVar1)) {
			Wardraft_Network_PoseCodec.UnpackRotation(WVar2.rot,method_01);
			__this_00 = UnityEngine_Component.get_transform(this);
			if (__this_00 != null) {
				UnityEngine_Transform.TransformPoint(__this_00,(float)WVar2.x * 0.00048828125,(float)WVar2.y * 0.00048828125, (float)WVar2.z * 0.00048828125);
				UnityEngine_Transform.get_rotation(__this_00);
				if (x != null) {
					if (pcRam0000000005e1b380 == (code *)0x0) {
						pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b380)(x,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
					return;
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private void Apply(Transform t, PlayerPoseSync.CompactPose a, PlayerPoseSync.CompactPose b, float alpha, bool snap)
	{
		float fVar1;
		bool bVar2;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		float fVar3;
		float fVar4;
		float fVar5;
		float y;
		float z;
		float x;
		UnityEngine_Quaternion_o b_00;
		UnityEngine_Quaternion_o a_00;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(t,null);
		if ((b._8_8_ >> 0x20 != 0) && (!bVar2)) {
			x = (float)b.x * 0.00048828125;
			y = (float)b.y * 0.00048828125;
			z = (float)b.z * 0.00048828125;
			b_00 = Wardraft_Network_PoseCodec.UnpackRotation(b.rot,method_00);
			if ((a._8_8_ >> 0x20 != 0) && (!snap)) {
				fVar3 = (float)a.x * 0.00048828125;
				fVar4 = (float)a.z * 0.00048828125;
				fVar5 = (float)a.y * 0.00048828125;
				fVar1 = alpha;
				if (alpha < 0.0) {
					fVar1 = 0.0;
				}
				x = fVar3 + fVar1 * (x - fVar3);
				y = fVar5 + fVar1 * (y - fVar5);
				z = fVar4 + fVar1 * (z - fVar4);
				a_00 = Wardraft_Network_PoseCodec.UnpackRotation(a.rot,method_01);
				UnityEngine_Quaternion.Slerp(a_00,b_00,alpha);
			}
			__this_00 = UnityEngine_Component.get_transform(this);
			if (__this_00 != null) {
				UnityEngine_Transform.TransformPoint(__this_00,x,y,z);
				UnityEngine_Transform.get_rotation(__this_00);
				if (t != null) {
					if (pcRam0000000005e1b380 == (code *)0x0) {
						pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b380)(t,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
					return;
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private static Vector3 Decode(PlayerPoseSync.CompactPose c)
	{
		UnityEngine_Vector3_o UVar1;

		UVar1.x = (float)c.x * 0.00048828125;
		UVar1.y = (float)c.y * 0.00048828125;
		UVar1.z = (float)c.z * 0.00048828125;
		return UVar1;
	}

	private static bool IsUnset(PlayerPoseSync.CompactPose c)
	{
		return c._8_8_ >> 0x20 == 0;
	}

	public int get_Key()
	{
		bool bVar1;
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar2;

		bVar1 = Wardraft_Network_PlayerPoseSync.get_Valid(this,method);
		if (!bVar1) {
			return 0;
		}
		if (this.Ptr != (int *)0x0) {
			return this.Ptr[0xc];
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerPoseSync.TeleportKey. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar2 = func_0x02600a20(&Method_Wardraft_Network_PlayerPoseSync_get_TeleportKey__);
		FUN_02600b5c(__this_00,uVar2);
	}

	public bool TryLatestHead(out Vector3 world)
	{
		float fVar1;
		bool bVar2;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Vector3_o *extraout_x1;
		UnityEngine_Vector3_o *method_00;
		MethodInfo *method_01;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;
		Wardraft_Network_PlayerPoseSync_CompactPose_o WVar6;

		method_00 = world;
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar1 = (pUVar3.zeroVector).y;
		fVar4 = (pUVar3.zeroVector).z;
		world.x = (pUVar3.zeroVector).x;
		world.y = fVar1;
		world.z = fVar4;
		bVar2 = Wardraft_Network_PlayerPoseSync.get_Valid(this,method_00);
		if ((bVar2) && (WVar6 = Wardraft_Network_PlayerPoseSync.get_HeadPose(this,method_01), WVar6._8_8_ >> 0x20 != 0)) {
			__this_00 = UnityEngine_Component.get_transform(this);
			UVar5 = UnityEngine_Transform.TransformPoint(__this_00,(float)WVar6.x * 0.00048828125,(float)WVar6.y * 0.00048828125, (float)WVar6.z * 0.00048828125);
			bVar2 = true;
			world.x = UVar5.x;
			world.y = UVar5.y;
			world.z = UVar5.z;
		}
		else {
			bVar2 = false;
		}
		return bVar2;
	}

	public void .ctor()
	{
		this.DefaultReplicated = true;
		this.Flags = 0x10;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	[WeaverGenerated]
	public override void CopyBackingFieldsToState(bool )
	{
		System_InvalidOperationException_o *this;
		System_String_o *message;
		undefined8 uVar1;

		Wardraft_Network_PlayerPoseSync.set_HeadPose(param_1,param_1._HeadPose,param_4);
		Wardraft_Network_PlayerPoseSync.set_LeftPose(param_1,param_1._LeftPose,param_4);
		Wardraft_Network_PlayerPoseSync.set_RightPose(param_1,param_1._RightPose,param_4);
		if (param_1.Ptr != (int *)0x0) {
			param_1.Ptr[0xc] = param_1._TeleportKey;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		this = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerPoseSync.TeleportKey. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(this,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerPoseSync_set_TeleportKey__);
		FUN_02600b5c(this,uVar1);
	}

	[WeaverGenerated]
	public override void CopyStateToBackingFields()
	{
		int iVar1;
		Wardraft_Network_PlayerPoseSync_CompactPose_o WVar2;

		WVar2 = Wardraft_Network_PlayerPoseSync.get_HeadPose(this,method);
		this._HeadPose = WVar2;
		WVar2 = Wardraft_Network_PlayerPoseSync.get_LeftPose(this,WVar2._8_8_);
		this._LeftPose = WVar2;
		WVar2 = Wardraft_Network_PlayerPoseSync.get_RightPose(this,WVar2._8_8_);
		this._RightPose = WVar2;
		iVar1 = Wardraft_Network_PlayerPoseSync.get_TeleportKey(this,WVar2._8_8_);
		this._TeleportKey = iVar1;
		return;
	}
}

