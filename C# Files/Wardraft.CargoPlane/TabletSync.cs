// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct TabletSync.Remote // TypeDefIndex: 365
{
	// Fields
	public TabletState state; // 0x0
	public Vector3 pos; // 0x4
	public Vector3 prevPos; // 0x10
	public Quaternion rot; // 0x1C
	public Quaternion prevRot; // 0x2C
	public float sampleTime; // 0x3C
	public byte fx; // 0x40
	public bool fresh; // 0x41
}

// Namespace: Wardraft.CargoPlane
public static class TabletSync // TypeDefIndex: 366
{
	// Fields
	public static TabletState LocalState; // 0x0
	public static Vector3 LocalPos; // 0x4
	public static Quaternion LocalRot; // 0x10
	public static byte LocalFx; // 0x20
	public static readonly Dictionary<int, TabletSync.Remote> Remotes; // 0x28
	[CompilerGenerated]
	private static int <Version>k__BackingField; // 0x30

	// Properties
	public static int Version { get; set; }

	// Methods

	[CompilerGenerated]
	public static int get_Version()
	{
		if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_TabletSync._Version_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Version(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSync_TypeInfo,method);
		}
		Wardraft_CargoPlane_TabletSync._Version_k__BackingField = value;
		return;
	}

	public static void SetRemote(int actor, TabletState state, Vector3 pos, Quaternion rot, byte fx)
	{
		int iVar1;
		MethodInfo *method_00;
		bool bVar2;
		System_Collections_Generic_Dictionary_int__TabletSync_Remote__o *pSVar3;
		byte bVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		undefined1 auStack_158 [72];
		Wardraft_CargoPlane_TabletSync_Remote_o WStack_110;
		Wardraft_CargoPlane_TabletSync_Remote_o WStack_c8;

		fVar11 = rot.w;
		fVar10 = rot.z;
		fVar9 = rot.y;
		fVar8 = rot.x;
		fVar7 = pos.z;
		WStack_110.fx = 0;
		WStack_110.fresh = false;
		WStack_110._66_2_ = 0;
		WStack_110.rot.w = 0.0;
		WStack_110.prevRot.x = 0.0;
		WStack_110.rot.y = 0.0;
		WStack_110.rot.z = 0.0;
		WStack_110.prevRot.w = 0.0;
		WStack_110.sampleTime = 0.0;
		WStack_110.prevRot.y = 0.0;
		WStack_110.prevRot.z = 0.0;
		WStack_110.pos.y = 0.0;
		WStack_110.pos.z = 0.0;
		WStack_110.state = 0;
		WStack_110._1_3_ = 0;
		WStack_110.pos.x = 0.0;
		WStack_110.prevPos.z = 0.0;
		WStack_110.rot.x = 0.0;
		WStack_110.prevPos.x = 0.0;
		WStack_110.prevPos.y = 0.0;
		if (actor < 1) {
			return;
		}
		if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = Wardraft_CargoPlane_TabletSync.Remotes;
		if (pSVar3 == null) goto LAB_027053c8;
		bVar2 = System_Collections_Generic_Dictionary<int,_TabletSync_Remote>.TryGetValue(pSVar3,actor,&WStack_110,  Method_System_Collections_Generic_Dictionary<int,_TabletSync_Remote>_TryGetValue__);
		if (((bVar2) && (WStack_110.state == state)) && ((WStack_110._64_4_ & 0xff) == (uint)fx)) {
			fVar5 = WStack_110.pos.x - pos.x;
			fVar6 = WStack_110.pos.y - pos.y;
			bVar4 = state;
			if ((WStack_110.pos.z - fVar7) * (WStack_110.pos.z - fVar7) + fVar5 * fVar5 + fVar6 * fVar6 < 9.9999994e-11) {
				if (0.999999 < fVar11 * WStack_110.rot.w + fVar10 * WStack_110.rot.z + fVar8 * WStack_110.rot.x + fVar9 * WStack_110.rot.y) {
					return;
				}
			}
		LAB_0270529c:
			if ((state != 3) || (bVar4 != 3)) goto LAB_027052f0;
			func_0x05699ae0(&WStack_c8,&WStack_110,0x44);
			WStack_110.prevPos.x = WStack_c8.pos.x;
			WStack_110.prevPos.y = WStack_c8.pos.y;
			WStack_110.prevPos.z = WStack_c8.pos.z;
			func_0x05699ae0(auStack_158,&WStack_110,0x44);
			WStack_110.prevRot.z = (float)auStack_158._36_8_;
			WStack_110.prevRot.w = SUB84(auStack_158._36_8_,4);
			WStack_110.prevRot.x = (float)auStack_158._28_8_;
			WStack_110.prevRot.y = SUB84(auStack_158._28_8_,4);
		LAB_02705304:
			fVar7 = WStack_110.prevPos.z;
			if ((WStack_110._64_4_ & 0xff) != (uint)fx) {
				WStack_110.fx = 0;
				WStack_110.fresh = true;
			}
		}
		else {
			if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_CargoPlane_TabletSync._Version_k__BackingField;
			if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_TabletSync._Version_k__BackingField = iVar1 + 1;
			if (bVar2) {
				bVar4 = WStack_110.state;
				goto LAB_0270529c;
			}
		LAB_027052f0:
			WStack_110.prevPos._0_8_ = pos._0_8_;
			WStack_110.rot.x = 0.0;
			WStack_110.prevPos.z = fVar7;
			WStack_110.prevRot.x = fVar8;
			WStack_110.prevRot.y = fVar9;
			WStack_110.prevRot.z = fVar10;
			WStack_110.prevRot.w = fVar11;
			if (bVar2) goto LAB_02705304;
		}
		WStack_110.prevPos.z = fVar7;
		WStack_110.state = state;
		WStack_110.pos.x = pos.x;
		WStack_110.pos._4_8_ = pos._4_8_;
		WStack_110.rot.x = fVar8;
		WStack_110.rot._4_8_ = rot._4_8_;
		WStack_110.fx = fx;
		WStack_110.rot.w = fVar11;
		WStack_110.sampleTime = UnityEngine_Time.get_time();
		if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = Wardraft_CargoPlane_TabletSync.Remotes;
		func_0x05699ae0(auStack_158,&WStack_110,0x44);
		method_00 = Method_System_Collections_Generic_Dictionary<int,_TabletSync_Remote>_set_Item__;
		if (pSVar3 != null) {
			func_0x05699ae0(&WStack_c8,auStack_158,0x44);
			System_Collections_Generic_Dictionary<int,_TabletSync_Remote>.set_Item(pSVar3,actor,&WStack_c8,method_00);
			return;
		}
		LAB_027053c8:
		ThrowNullReferenceException();
	}

	public static void RemoveRemote(int actor)
	{
		int iVar1;
		bool bVar2;
		System_Collections_Generic_Dictionary_int__TabletSync_Remote__o *this;
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSync_TypeInfo,method);
		}
		this = Wardraft_CargoPlane_TabletSync.Remotes;
		if (this != null) {
			bVar2 = System_Collections_Generic_Dictionary<int,_TabletSync_Remote>.Remove(this,actor,  Method_System_Collections_Generic_Dictionary<int,_TabletSync_Remote>_Remove__);
			if (bVar2) {
				if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = Wardraft_CargoPlane_TabletSync._Version_k__BackingField;
				if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_TabletSync._Version_k__BackingField = iVar1 + 1;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public static void ConsumeFx(int actor)
	{
		MethodInfo *method_00;
		bool bVar1;
		System_Collections_Generic_Dictionary_int__TabletSync_Remote__o *pSVar2;
		MethodInfo *extraout_x1;
		undefined1 auStack_108 [72];
		Wardraft_CargoPlane_TabletSync_Remote_o WStack_c0;
		Wardraft_CargoPlane_TabletSync_Remote_o WStack_78;

		WStack_c0.fx = 0;
		WStack_c0.fresh = false;
		WStack_c0._66_2_ = 0;
		WStack_c0.rot.w = 0.0;
		WStack_c0.prevRot.x = 0.0;
		WStack_c0.rot.y = 0.0;
		WStack_c0.rot.z = 0.0;
		WStack_c0.prevRot.w = 0.0;
		WStack_c0.sampleTime = 0.0;
		WStack_c0.prevRot.y = 0.0;
		WStack_c0.prevRot.z = 0.0;
		WStack_c0.pos.y = 0.0;
		WStack_c0.pos.z = 0.0;
		WStack_c0.state = 0;
		WStack_c0._1_3_ = 0;
		WStack_c0.pos.x = 0.0;
		WStack_c0.prevPos.z = 0.0;
		WStack_c0.rot.x = 0.0;
		WStack_c0.prevPos.x = 0.0;
		WStack_c0.prevPos.y = 0.0;
		if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSync_TypeInfo,method);
		}
		pSVar2 = Wardraft_CargoPlane_TabletSync.Remotes;
		if (pSVar2 != null) {
			bVar1 = System_Collections_Generic_Dictionary<int,_TabletSync_Remote>.TryGetValue(pSVar2,actor,&WStack_c0,  Method_System_Collections_Generic_Dictionary<int,_TabletSync_Remote>_TryGetValue__);
			if ((bVar1) && ((WStack_c0._64_4_ & 0x100) != 0)) {
				WStack_c0.fresh = false;
				if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 = Wardraft_CargoPlane_TabletSync.Remotes;
				func_0x05699ae0(auStack_108,&WStack_c0,0x44);
				method_00 = Method_System_Collections_Generic_Dictionary<int,_TabletSync_Remote>_set_Item__;
				if (pSVar2 == null) goto LAB_027055fc;
				func_0x05699ae0(&WStack_78,auStack_108,0x44);
				System_Collections_Generic_Dictionary<int,_TabletSync_Remote>.set_Item(pSVar2,actor,&WStack_78,method_00);
			}
			return;
		}
		LAB_027055fc:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		System_Collections_Generic_Dictionary_int__TabletSync_Remote__o *this;
		System_Collections_Generic_Dictionary_int__TabletSync_Remote__o **ppSVar7;
		Wardraft_CargoPlane_TabletSync_StaticFields *pWVar8;
		UnityEngine_Quaternion_StaticFields *pUVar9;

		pWVar8 = Wardraft_CargoPlane_TabletSync_TypeInfo.static_fields;
		pWVar8.LocalState = 0;
		if (cRam0000000005e09066 == '\0') {
			func_0x02600a0c(&UnityEngine_Quaternion_TypeInfo);
			cRam0000000005e09066 = '\x01';
			pWVar8 = Wardraft_CargoPlane_TabletSync_TypeInfo.static_fields;
		}
		pUVar9 = UnityEngine_Quaternion_TypeInfo.static_fields;
		fVar4 = (pUVar9.identityQuaternion).w;
		fVar5 = (pUVar9.identityQuaternion).x;
		fVar6 = (pUVar9.identityQuaternion).y;
		(pWVar8.LocalRot).z = (pUVar9.identityQuaternion).z;
		(pWVar8.LocalRot).w = fVar4;
		(pWVar8.LocalRot).x = fVar5;
		(pWVar8.LocalRot).y = fVar6;
		this =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_TabletSync_Remote>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_TabletSync_Remote>.ctor(this, Method_System_Collections_Generic_Dictionary<int,_TabletSync_Remote>__ctor__);
		ppSVar7 = &Wardraft_CargoPlane_TabletSync.Remotes;
		*ppSVar7 = this;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar7 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar7 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

