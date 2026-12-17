// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Player
public static class LocomotionTeleport // TypeDefIndex: 226
{
	// Fields
	private const BindingFlags Flags = 36;
	private static readonly FieldInfo LastLeft; // 0x0
	private static readonly FieldInfo LastRight; // 0x8
	private static readonly FieldInfo LastHead; // 0x10
	private static readonly FieldInfo LastPos; // 0x18
	private static readonly FieldInfo History; // 0x20
	private static readonly FieldInfo Average; // 0x28
	private static readonly FieldInfo Current; // 0x30
	[CompilerGenerated]
	private static int <HeadTeleports>k__BackingField; // 0x38
	[CompilerGenerated]
	private static int <FreezeChanges>k__BackingField; // 0x3C
	private static Player deferredPlayer; // 0x40
	private static bool deferredUnfreeze; // 0x48

	// Properties
	public static int HeadTeleports { get; set; }
	public static int FreezeChanges { get; set; }
	public static bool UnfreezeDeferred { get; }

	// Methods

	[CompilerGenerated]
	public static int get_HeadTeleports()
	{
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Player_LocomotionTeleport._HeadTeleports_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_HeadTeleports(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_LocomotionTeleport_TypeInfo,method);
		}
		Wardraft_Player_LocomotionTeleport._HeadTeleports_k__BackingField = value;
		return;
	}

	public static void TeleportHead(Player player, Vector3 headPosition, float yaw)
	{
		int iVar1;
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Transform_o *this;
		UnityEngine_Object_o *x;
		Il2CppObject *pIVar4;
		undefined8 uVar5;
		System_Array_o *array;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		System_Reflection_FieldInfo_o *pSVar6;
		float fVar7;
		float angle;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o value_00;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(player,null);
		if (bVar2) {
			return;
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Player_LocomotionTeleport._HeadTeleports_k__BackingField;
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_LocomotionTeleport._HeadTeleports_k__BackingField = iVar1 + 1;
		if (player == null) {
		LAB_02b9eba4:
			ThrowNullReferenceException();
		}
		pUVar3 = UnityEngine_Component.get_transform(player);
		if ((player.headCollider == null) || (this = UnityEngine_Component.get_transform(player.headCollider), this == null)) goto LAB_02b9eba4;
		UVar8 = UnityEngine_Transform.get_eulerAngles(this);
		if (pUVar3 == null) goto LAB_02b9eba4;
		UnityEngine_Transform.get_position(pUVar3);
		UVar9 = UnityEngine_Transform.get_position(this);
		fVar7 = yaw - UVar8.y;
		fVar7 = fVar7 + (float)(int)(fVar7 / 360.0) * -360.0;
		if (fVar7 < 0.0) {
			fVar7 = 0.0;
		}
		angle = fVar7 + -360.0;
		if (fVar7 <= 180.0) {
			angle = fVar7;
		}
		UnityEngine_Transform.RotateAround(pUVar3,UVar9,UnityEngine_Vector3.upVector,angle);
		UVar8 = UnityEngine_Transform.get_position(pUVar3);
		UVar9 = UnityEngine_Transform.get_position(this);
		value.x = UVar8.x + (headPosition.x - UVar9.x);
		value.y = UVar8.y + (headPosition.y - UVar9.y);
		value.z = UVar8.z + (headPosition.z - UVar9.z);
		UnityEngine_Transform.set_position(pUVar3,value);
		UnityEngine_Transform.get_position(pUVar3);
		x =  UnityEngine_Component.GetComponent<object>(pUVar3, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_00 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			UVar8 = UnityEngine_Transform.get_position(pUVar3);
			if (x == null) goto LAB_02b9eba4;
			UnityEngine_Rigidbody.set_position(x,UVar8);
			value_00 = UnityEngine_Transform.get_rotation(pUVar3);
			UnityEngine_Rigidbody.set_rotation(x,value_00);
			bVar2 = UnityEngine_Rigidbody.get_isKinematic(x);
			if (!bVar2) {
				UnityEngine_Rigidbody.set_velocity(x, UnityEngine_Vector3.zeroVector);
				UnityEngine_Rigidbody.set_angularVelocity(x, UnityEngine_Vector3.zeroVector);
			}
		}
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Physics.SyncTransforms();
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UVar8 = Wardraft_Player_LocomotionTeleport.HandSphere(player,true,method_00);
		UVar9 = Wardraft_Player_LocomotionTeleport.HandSphere(player,false,method_00);
		pSVar6 = Wardraft_Player_LocomotionTeleport.LastLeft;
		if (pSVar6 != null) {
			pIVar4 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&stack0xffffffffffffff90);
			System_Reflection_FieldInfo.SetValue(pSVar6,player,pIVar4);
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Player_LocomotionTeleport.LastRight;
		if (pSVar6 != null) {
			pIVar4 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&stack0xffffffffffffff90);
			System_Reflection_FieldInfo.SetValue(pSVar6,player,pIVar4);
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Player_LocomotionTeleport.LastHead;
		if (pSVar6 != null) {
			if (((player == null) || (player.headCollider == null)) || (pUVar3 = UnityEngine_Component.get_transform(player.headCollider), pUVar3 == null)) goto LAB_02b9ef9c;
			UnityEngine_Transform.get_position(pUVar3);
			pIVar4 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&stack0xffffffffffffff90);
			System_Reflection_FieldInfo.SetValue(pSVar6,player,pIVar4);
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Player_LocomotionTeleport.LastPos;
		if (pSVar6 != null) {
			if ((player == null) || (pUVar3 = UnityEngine_Component.get_transform(player), pUVar3 == null)) goto LAB_02b9ef9c;
			UnityEngine_Transform.get_position(pUVar3);
			pIVar4 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&stack0xffffffffffffff90);
			System_Reflection_FieldInfo.SetValue(pSVar6,player,pIVar4);
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Player_LocomotionTeleport.History;
		uVar5 = 0;
		if (pSVar6 != null) {
			uVar5 = (*(pSVar6.klass.vtable)._25_unknown.methodPtr) (pSVar6,player,(pSVar6.klass.vtable)._25_unknown.method);
		}
		array = func_0x02600b70(uVar5,UnityEngine_Vector3___TypeInfo);
		if (array != null) {
			System_Array.Clear(array,0,*(int *)(array + 0x18));
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Player_LocomotionTeleport.Average;
		if (pSVar6 != null) {
			pIVar4 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&stack0xffffffffffffff90);
			System_Reflection_FieldInfo.SetValue(pSVar6,player,pIVar4);
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Player_LocomotionTeleport.Current;
		if (pSVar6 != null) {
			pIVar4 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&stack0xffffffffffffff90);
			System_Reflection_FieldInfo.SetValue(pSVar6,player,pIVar4);
		}
		if (player == null) {
		LAB_02b9ef9c:
			ThrowNullReferenceException();
		}
		pUVar3 = player.leftHandFollower;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar2) {
			if (player.leftHandFollower == null) goto LAB_02b9ef9c;
			UnityEngine_Transform.set_position(player.leftHandFollower,UVar8);
		}
		pUVar3 = player.rightHandFollower;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar2) {
			if (player.rightHandFollower == null) goto LAB_02b9ef9c;
			UnityEngine_Transform.set_position(player.rightHandFollower,UVar9);
		}
		player.wasLeftHandTouching = false;
		player.wasRightHandTouching = false;
		return;
	}

	public static void ResetState(Player player)
	{
		bool bVar1;
		Il2CppObject *pIVar2;
		UnityEngine_Transform_o *pUVar3;
		undefined8 uVar4;
		System_Array_o *array;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		UnityEngine_Vector3_StaticFields *pUVar5;
		System_Reflection_FieldInfo_o *pSVar6;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o UVar7;
		undefined8 uStack_70;
		float fStack_68;

		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_LocomotionTeleport_TypeInfo,method);
		}
		value = Wardraft_Player_LocomotionTeleport.HandSphere(player,true,in_x2);
		value_00 = Wardraft_Player_LocomotionTeleport.HandSphere(player,false,in_x2);
		pSVar6 = Wardraft_Player_LocomotionTeleport.LastLeft;
		if (pSVar6 != null) {
			uStack_70 = value._0_8_;
			fStack_68 = value.z;
			pIVar2 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_70);
			System_Reflection_FieldInfo.SetValue(pSVar6,player,pIVar2);
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Player_LocomotionTeleport.LastRight;
		if (pSVar6 != null) {
			uStack_70 = value_00._0_8_;
			fStack_68 = value_00.z;
			pIVar2 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_70);
			System_Reflection_FieldInfo.SetValue(pSVar6,player,pIVar2);
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Player_LocomotionTeleport.LastHead;
		if (pSVar6 != null) {
			if (((player == null) || (player.headCollider == null)) || (pUVar3 = UnityEngine_Component.get_transform(player.headCollider), pUVar3 == null)) goto LAB_02b9ef9c;
			UVar7 = UnityEngine_Transform.get_position(pUVar3);
			fStack_68 = UVar7.z;
			uStack_70 = UVar7._0_8_;
			pIVar2 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_70);
			System_Reflection_FieldInfo.SetValue(pSVar6,player,pIVar2);
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Player_LocomotionTeleport.LastPos;
		if (pSVar6 != null) {
			if ((player == null) || (pUVar3 = UnityEngine_Component.get_transform(player), pUVar3 == null)) goto LAB_02b9ef9c;
			UVar7 = UnityEngine_Transform.get_position(pUVar3);
			fStack_68 = UVar7.z;
			uStack_70 = UVar7._0_8_;
			pIVar2 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_70);
			System_Reflection_FieldInfo.SetValue(pSVar6,player,pIVar2);
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Player_LocomotionTeleport.History;
		uVar4 = 0;
		if (pSVar6 != null) {
			uVar4 = (*(pSVar6.klass.vtable)._25_unknown.methodPtr) (pSVar6,player,(pSVar6.klass.vtable)._25_unknown.method);
		}
		array = func_0x02600b70(uVar4,UnityEngine_Vector3___TypeInfo);
		if (array != null) {
			System_Array.Clear(array,0,*(int *)(array + 0x18));
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Player_LocomotionTeleport.Average;
		if (pSVar6 != null) {
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			uStack_70._0_4_ = (pUVar5.zeroVector).x;
			uStack_70._4_4_ = (pUVar5.zeroVector).y;
			fStack_68 = (pUVar5.zeroVector).z;
			pIVar2 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_70);
			System_Reflection_FieldInfo.SetValue(pSVar6,player,pIVar2);
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Player_LocomotionTeleport.Current;
		if (pSVar6 != null) {
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			uStack_70._0_4_ = (pUVar5.zeroVector).x;
			uStack_70._4_4_ = (pUVar5.zeroVector).y;
			fStack_68 = (pUVar5.zeroVector).z;
			pIVar2 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_70);
			System_Reflection_FieldInfo.SetValue(pSVar6,player,pIVar2);
		}
		if (player != null) {
			pUVar3 = player.leftHandFollower;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				if (player.leftHandFollower == null) goto LAB_02b9ef9c;
				UnityEngine_Transform.set_position(player.leftHandFollower,value);
			}
			pUVar3 = player.rightHandFollower;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				if (player.rightHandFollower == null) goto LAB_02b9ef9c;
				UnityEngine_Transform.set_position(player.rightHandFollower,value_00);
			}
			player.wasLeftHandTouching = false;
			player.wasRightHandTouching = false;
			return;
		}
		LAB_02b9ef9c:
		ThrowNullReferenceException();
	}

	public static void SetHandSpheres(Player player, Vector3 left, Vector3 right)
	{
		bool bVar1;
		Il2CppObject *pIVar2;
		MethodInfo *extraout_x1;
		System_Reflection_FieldInfo_o *pSVar3;
		UnityEngine_Transform_o *pUVar4;
		float fStack_70;
		float fStack_6c;
		float fStack_68;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(player,null);
		if (!bVar1) {
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = Wardraft_Player_LocomotionTeleport.LastLeft;
			if (pSVar3 != null) {
				fStack_70 = left.x;
				fStack_6c = left.y;
				fStack_68 = left.z;
				pIVar2 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_70);
				System_Reflection_FieldInfo.SetValue(pSVar3,player,pIVar2);
			}
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = Wardraft_Player_LocomotionTeleport.LastRight;
			if (pSVar3 != null) {
				fStack_70 = right.x;
				fStack_6c = right.y;
				fStack_68 = right.z;
				pIVar2 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_70);
				System_Reflection_FieldInfo.SetValue(pSVar3,player,pIVar2);
			}
			if (player == null) {
		LAB_02b9f248:
				ThrowNullReferenceException();
			}
			pUVar4 = player.leftHandFollower;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (bVar1) {
				if (player.leftHandFollower == null) goto LAB_02b9f248;
				UnityEngine_Transform.set_position(player.leftHandFollower,left);
			}
			pUVar4 = player.rightHandFollower;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (bVar1) {
				if (player.rightHandFollower == null) goto LAB_02b9f248;
				UnityEngine_Transform.set_position(player.rightHandFollower,right);
			}
		}
		return;
	}

	public static void ClearVelocity(Player player)
	{
		bool bVar1;
		System_Reflection_FieldInfo_o *pSVar2;
		undefined8 uVar3;
		System_Array_o *array;
		Il2CppObject *pIVar4;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar5;
		undefined8 uStack_40;
		float fStack_38;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(player,null);
		if (!bVar1) {
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = Wardraft_Player_LocomotionTeleport.History;
			uVar3 = 0;
			if (pSVar2 != null) {
				uVar3 = (*(pSVar2.klass.vtable)._25_unknown.methodPtr) (pSVar2,player,(pSVar2.klass.vtable)._25_unknown.method);
			}
			array = func_0x02600b70(uVar3,UnityEngine_Vector3___TypeInfo);
			if (array != null) {
				System_Array.Clear(array,0,*(int *)(array + 0x18));
			}
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = Wardraft_Player_LocomotionTeleport.Average;
			if (pSVar2 != null) {
				pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
				uStack_40._0_4_ = (pUVar5.zeroVector).x;
				uStack_40._4_4_ = (pUVar5.zeroVector).y;
				fStack_38 = (pUVar5.zeroVector).z;
				pIVar4 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_40);
				System_Reflection_FieldInfo.SetValue(pSVar2,player,pIVar4);
			}
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = Wardraft_Player_LocomotionTeleport.Current;
			if (pSVar2 != null) {
				pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
				uStack_40._0_4_ = (pUVar5.zeroVector).x;
				uStack_40._4_4_ = (pUVar5.zeroVector).y;
				fStack_38 = (pUVar5.zeroVector).z;
				pIVar4 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_40);
				System_Reflection_FieldInfo.SetValue(pSVar2,player,pIVar4);
			}
		}
		return;
	}

	private static Vector3 HandSphere(Player p, bool left)
	{
		long lVar1;
		long lVar2;
		long lVar3;
		UnityEngine_Transform_o *this;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Quaternion_o rotation;

		if (p != null) {
			lVar1 = 0x48;
			if (!left) {
				lVar1 = 0x40;
			}
			this = *(UnityEngine_Transform_o **)((long)&p.klass + lVar1);
			if (this != null) {
				UVar4 = UnityEngine_Transform.get_position(this);
				rotation = UnityEngine_Transform.get_rotation(this);
				lVar1 = 0xf0;
				if (!left) {
					lVar1 = 0xe4;
				}
				lVar2 = 0xec;
				if (!left) {
					lVar2 = 0xe0;
				}
				lVar3 = 0xe8;
				if (!left) {
					lVar3 = 0xdc;
				}
				UVar5.x = *(undefined4 *)((long)&p.klass + lVar3);
				UVar5.y = *(undefined4 *)((long)&p.klass + lVar2);
				UVar5.z = *(float *)((long)&p.klass + lVar1);
				UVar5 = UnityEngine_Quaternion.op_Multiply(rotation,UVar5);
				UVar6.x = UVar4.x + UVar5.x;
				UVar6.y = UVar4.y + UVar5.y;
				UVar6.z = UVar4.z + UVar5.z;
				return UVar6;
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_FreezeChanges()
	{
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Player_LocomotionTeleport._FreezeChanges_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_FreezeChanges(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_LocomotionTeleport_TypeInfo,method);
		}
		Wardraft_Player_LocomotionTeleport._FreezeChanges_k__BackingField = value;
		return;
	}

	public static bool get_UnfreezeDeferred()
	{
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Player_LocomotionTeleport.deferredUnfreeze;
	}

	public static void FreezeForLoad(Player player)
	{
		bool bVar1;
		GorillaLocomotion_Player_o **ppGVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(player,null);
		if (!bVar1) {
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_LocomotionTeleport.SetFrozenCore(player,true,method_00);
			ppGVar2 = &Wardraft_Player_LocomotionTeleport.deferredPlayer;
			*ppGVar2 = player;
			func_0x026009b8(ppGVar2,player);
			Wardraft_Player_LocomotionTeleport.deferredUnfreeze = true;
		}
		return;
	}

	public static bool ApplyDeferredUnfreeze()
	{
		bool bVar1;
		MethodInfo *method_00;
		Wardraft_Player_LocomotionTeleport_StaticFields *pWVar2;
		GorillaLocomotion_Player_o **ppGVar3;
		GorillaLocomotion_Player_o *player;
		Wardraft_Combat_LocalPlayerLife_o *pWVar4;

		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Player_LocomotionTeleport_TypeInfo.static_fields;
		if (pWVar2.deferredUnfreeze != false) {
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Player_LocomotionTeleport_TypeInfo.static_fields;
			}
			ppGVar3 = &pWVar2.deferredPlayer;
			player = *ppGVar3;
			pWVar2.deferredUnfreeze = false;
			*ppGVar3 = 0x0;
			func_0x026009b8(ppGVar3,0);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(player,null);
			if (!bVar1) {
				if (player == null) {
		LAB_02b9fac0:
					ThrowNullReferenceException();
				}
				bVar1 = UnityEngine_Behaviour.get_enabled(player);
				if (!bVar1) {
					if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar4 = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					method_00 = 0x0;
					bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
					if (bVar1) {
						if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar4 = Wardraft_Combat_LocalPlayerLife. _Instance_k__BackingField;
						if (pWVar4 == null) goto LAB_02b9fac0;
						bVar1 = Wardraft_Combat_LocalPlayerLife.get_IsDead(pWVar4);
						if (bVar1) {
							return false;
						}
					}
					if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Player_LocomotionTeleport.SetFrozenCore(player,false,method_00);
					return true;
				}
			}
		}
		return false;
	}

	public static void SuspendHands(Player player)
	{
		int iVar1;
		bool bVar2;
		UnityEngine_Object_o *pUVar3;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(player,null);
		if (bVar2) {
			return;
		}
		if (player != null) {
			pUVar3 =  UnityEngine_Component.GetComponent<object>(player, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar2) {
				if (pUVar3 == null) goto LAB_02b9fbdc;
				bVar2 = UnityEngine_Rigidbody.get_isKinematic(pUVar3);
				if (bVar2) {
					if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(player,null);
					if (bVar2) {
						return;
					}
					if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar1 = Wardraft_Player_LocomotionTeleport. _FreezeChanges_k__BackingField;
					if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Player_LocomotionTeleport._FreezeChanges_k__BackingField = iVar1 + 1;
					if (player == null) {
		LAB_02b9f8d8:
						ThrowNullReferenceException();
					}
					pUVar3 =  UnityEngine_Component.GetComponent<object>(player,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
					if (bVar2) {
						if (pUVar3 == null) goto LAB_02b9f8d8;
						bVar2 = UnityEngine_Rigidbody.get_isKinematic(pUVar3);
						if (!bVar2) {
							UnityEngine_Rigidbody.set_velocity(pUVar3, UnityEngine_Vector3.zeroVector);
							UnityEngine_Rigidbody.set_angularVelocity(pUVar3, UnityEngine_Vector3.zeroVector);
						}
						UnityEngine_Rigidbody.set_isKinematic(pUVar3,true);
					}
				}
			}
			if (pcRam0000000005e1ad28 == (code *)0x0) {
				pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
			}
			(*pcRam0000000005e1ad28)(player,0);
			return;
		}
		LAB_02b9fbdc:
		ThrowNullReferenceException();
	}

	public static void ResumeHands(Player player)
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(player,null);
		if (bVar1) {
			return;
		}
		if (player == null) goto LAB_02b9fdec;
		bVar1 = UnityEngine_Behaviour.get_enabled(player);
		if (bVar1) {
			return;
		}
		x =  UnityEngine_Component.GetComponent<object>(player, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (x == null) goto LAB_02b9fdec;
			bVar1 = UnityEngine_Rigidbody.get_isKinematic(x);
			if (bVar1) goto LAB_02b9fcc4;
			UnityEngine_Rigidbody.get_velocity(x);
		}
		else {
		LAB_02b9fcc4:
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		method_00 = extraout_x1_00;
		if (bVar1) {
			if (x == null) goto LAB_02b9fdec;
			UnityEngine_Rigidbody.set_isKinematic(x,false);
			method_00 = extraout_x1_01;
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_02;
		}
		Wardraft_Player_LocomotionTeleport.ResetState(player,method_00);
		UnityEngine_Behaviour.set_enabled(player,true);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return;
		}
		if (x != null) {
			if (pcRam0000000005e1c540 == (code *)0x0) {
				pcRam0000000005e1c540 = (code *)func_0x026009d0(&UNK_0115e48e /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */,0);
			}
			(*pcRam0000000005e1c540)(x,&stack0xffffffffffffffd0);
			return;
		}
		LAB_02b9fdec:
		ThrowNullReferenceException();
	}

	public static void SetFrozen(Player player, bool frozen)
	{
		int iVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		Wardraft_Player_LocomotionTeleport_StaticFields *pWVar3;
		GorillaLocomotion_Player_o **ppGVar4;
		MethodInfo *extraout_x1;
		undefined8 uVar5;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(player,null);
		if (bVar2) {
			return;
		}
		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Loading_PlayerReady.get_Frozen();
		if (bVar2) {
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (frozen) {
				pWVar3 = Wardraft_Player_LocomotionTeleport_TypeInfo.static_fields;
				ppGVar4 = &pWVar3.deferredPlayer;
				*ppGVar4 = 0x0;
				pWVar3.deferredUnfreeze = false;
				func_0x026009b8(ppGVar4,0);
				goto LAB_02b9fecc;
			}
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Player_LocomotionTeleport. _FreezeChanges_k__BackingField;
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Player_LocomotionTeleport_TypeInfo.static_fields;
			ppGVar4 = &pWVar3.deferredPlayer;
			*ppGVar4 = player;
			pWVar3._FreezeChanges_k__BackingField = iVar1 + 1;
			func_0x026009b8(ppGVar4,player);
			Wardraft_Player_LocomotionTeleport.deferredUnfreeze = true;
			if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Loading_PlayerReady.DeferredUnfreezes = Wardraft_Loading_PlayerReady.DeferredUnfreezes + 1;
			bVar2 = UnityEngine_Behaviour.get_enabled(player);
			if (!bVar2) {
				return;
			}
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			frozen = true;
		}
		else {
		LAB_02b9fecc:
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(player,null);
		if (bVar2) {
			return;
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Player_LocomotionTeleport._FreezeChanges_k__BackingField;
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_LocomotionTeleport._FreezeChanges_k__BackingField = iVar1 + 1;
		if (player != null) {
			x =  UnityEngine_Component.GetComponent<object>(player, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (frozen == false) {
				method_00 = extraout_x1;
				if (bVar2) {
					if (x == null) goto LAB_02b9f8d8;
					UnityEngine_Rigidbody.set_isKinematic(x,false);
					UnityEngine_Rigidbody.set_velocity(x, UnityEngine_Vector3.zeroVector);
					UnityEngine_Rigidbody.set_angularVelocity(x, UnityEngine_Vector3.zeroVector);
					method_00 = extraout_x1_00;
				}
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_01;
				}
				Wardraft_Player_LocomotionTeleport.ResetState(player,method_00);
				uVar5 = 1;
			}
			else {
				if (bVar2) {
					if (x == null) goto LAB_02b9f8d8;
					bVar2 = UnityEngine_Rigidbody.get_isKinematic(x);
					if (!bVar2) {
						UnityEngine_Rigidbody.set_velocity(x, UnityEngine_Vector3.zeroVector);
						UnityEngine_Rigidbody.set_angularVelocity(x, UnityEngine_Vector3.zeroVector);
					}
					UnityEngine_Rigidbody.set_isKinematic(x,true);
				}
				uVar5 = 0;
			}
			if (pcRam0000000005e1ad28 == (code *)0x0) {
				pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
			}
			(*pcRam0000000005e1ad28)(player,uVar5);
			return;
		}
		LAB_02b9f8d8:
		ThrowNullReferenceException();
	}

	private static void SetFrozenCore(Player player, bool frozen)
	{
		int iVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		undefined8 uVar3;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(player,null);
		if (bVar2) {
			return;
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Player_LocomotionTeleport._FreezeChanges_k__BackingField;
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_LocomotionTeleport._FreezeChanges_k__BackingField = iVar1 + 1;
		if (player != null) {
			x =  UnityEngine_Component.GetComponent<object>(player, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (frozen) {
				if (bVar2) {
					if (x == null) goto LAB_02b9f8d8;
					bVar2 = UnityEngine_Rigidbody.get_isKinematic(x);
					if (!bVar2) {
						UnityEngine_Rigidbody.set_velocity(x, UnityEngine_Vector3.zeroVector);
						UnityEngine_Rigidbody.set_angularVelocity(x, UnityEngine_Vector3.zeroVector);
					}
					UnityEngine_Rigidbody.set_isKinematic(x,true);
				}
				uVar3 = 0;
			}
			else {
				method_00 = extraout_x1;
				if (bVar2) {
					if (x == null) goto LAB_02b9f8d8;
					UnityEngine_Rigidbody.set_isKinematic(x,false);
					UnityEngine_Rigidbody.set_velocity(x, UnityEngine_Vector3.zeroVector);
					UnityEngine_Rigidbody.set_angularVelocity(x, UnityEngine_Vector3.zeroVector);
					method_00 = extraout_x1_00;
				}
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_01;
				}
				Wardraft_Player_LocomotionTeleport.ResetState(player,method_00);
				uVar3 = 1;
			}
			if (pcRam0000000005e1ad28 == (code *)0x0) {
				pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
			}
			(*pcRam0000000005e1ad28)(player,uVar3);
			return;
		}
		LAB_02b9f8d8:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Il2CppType *handle;
		System_Type_o *pSVar4;
		System_Reflection_FieldInfo_o *pSVar5;
		Wardraft_Player_LocomotionTeleport_StaticFields *pWVar6;

		handle = GorillaLocomotion_Player_var;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
		if (pSVar4 != null) {
			pSVar5 =  (*(pSVar4.klass.vtable)._87_unknown.methodPtr) (pSVar4,"lastLeftHandPosition",0x24,(pSVar4.klass.vtable)._87_unknown.method);
			Wardraft_Player_LocomotionTeleport.LastLeft = pSVar5;
			pWVar6 = Wardraft_Player_LocomotionTeleport_TypeInfo.static_fields;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)pWVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)pWVar6 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		ThrowNullReferenceException();
	}
}

