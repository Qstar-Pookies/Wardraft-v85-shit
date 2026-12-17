// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons.Attachments
public struct Loadout // TypeDefIndex: 168
{
	// Fields
	public ushort code; // 0x0
	public static readonly Loadout Bare; // 0x0
	public const int SlotCount = 5;
	private const AttachmentId X = 0;
	private static readonly AttachmentId[] OpticIds; // 0x8
	private static readonly AttachmentId[] MuzzleIds; // 0x10
	private static readonly AttachmentId[] GripIds; // 0x18
	private static readonly AttachmentId[] RailIds; // 0x20
	private static readonly AttachmentId[] FireIds; // 0x28

	// Properties
	public bool IsBare { get; }

	// Methods

	public void .ctor(ushort c)
	{
		ushort uVar1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;

		method_00 = (ulong)c;
		if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		uVar1 = Wardraft_Weapons_Attachments_Loadout.Sanitize((uint)c,method_00);
		this.code = uVar1;
		return;
	}

	public bool get_IsBare()
	{
		return this.code == 0;
	}

	private static int Shift(AttachmentSlot s)
	{
		if (s < 5) {
			return *(int *)(&UNK_0118fea0 /* constant table: int[] {0, 3, 6, 8} */ + (long)(char)s * 4);
		}
		return 8;
	}

	private static int Mask(AttachmentSlot s)
	{
		int iVar1;

		if (1 < s) {
			iVar1 = 3;
			if (s != 2) {
				iVar1 = 1;
			}
			return iVar1;
		}
		return 7;
	}

	private static AttachmentId[] Ids(AttachmentSlot s)
	{
		MethodInfo *extraout_x1;
		long lVar1;

		switch(s) {
		case 0:
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo,method);
			}
			lVar1 = 8;
			break;
		case 1:
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo,method);
			}
			lVar1 = 0x10;
			break;
		case 2:
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo,method);
			}
			lVar1 = 0x18;
			break;
		default:
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo,method);
			}
			lVar1 = 0x20;
			break;
		case 4:
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo,method);
			}
			lVar1 = 0x28;
		}
		return *(Wardraft_Weapons_Attachments_AttachmentId_array **) ((long)&(Wardraft_Weapons_Attachments_Loadout.Bare).code + lVar1);
	}

	public static ushort Sanitize(int raw)
	{
		int iVar1;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		uint uVar3;
		uint uVar4;
		uint uVar5;
		uint uVar6;
		int iVar7;

		uVar4 = 0;
		uVar5 = 0;
		do {
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			uVar6 = 7;
			iVar7 = 3;
			iVar1 = 8;
			switch(uVar5 & 0xff) {
			case 0:
				iVar7 = 0;
				uVar6 = 7;
			case 1:
				goto code_r0x028d5434;
			case 2:
				iVar1 = 6;
				break;
			case 4:
				iVar1 = 0xb;
			}
			iVar7 = iVar1;
			uVar6 = 3;
			if ((uVar5 & 0xff) != 2) {
				uVar6 = 1;
			}
		code_r0x028d5434:
			pWVar2 = Wardraft_Weapons_Attachments_Loadout.Ids((byte)uVar5,method);
			uVar3 = (uint)pWVar2.Length;
			uVar6 = raw >> iVar7 & uVar6;
			method = extraout_x1_01;
			if ((int)uVar6 < (int)uVar3) {
				if (pWVar2[uVar6] != 0) {
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method = extraout_x1_02;
					}
					if ((uVar5 & 0xff) < 5) {
						uVar3 = *(uint *)(&UNK_0118fea0 /* constant table: int[] {0, 3, 6, 8} */ + (long)(char)(byte)uVar5 * 4);
					}
					else {
						uVar3 = 8;
					}
					uVar4 = uVar6 << (ulong)(uVar3 & 0x1f) | uVar4;
				}
			}
			uVar5 = uVar5 + 1;
			if (uVar5 == 5) {
				return (ushort)uVar4;
			}
		} while( true );
	}

	public AttachmentId Get(AttachmentSlot slot)
	{
		uint uVar1;
		ushort uVar2;
		byte bVar3;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		uint uVar5;
		ulong uVar6;
		long lVar7;
		long lVar8;

		method_00 = (ulong)slot;
		uVar2 = this.code;
		if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		lVar7 = 8;
		uVar5 = 7;
		lVar8 = 3;
		switch((ulong)slot) {
		case 0x0:
			uVar5 = 7;
			lVar8 = 0;
		case 0x1:
			goto code_r0x028d1130;
		case 0x2:
			lVar7 = 6;
			break;
		case 0x4:
			lVar7 = 0xb;
		}
		uVar5 = 3;
		lVar8 = lVar7;
		if (slot != 2) {
			uVar5 = 1;
		}
		code_r0x028d1130:
		pWVar4 = Wardraft_Weapons_Attachments_Loadout.Ids(slot,method_00);
		uVar1 = (uint)pWVar4.Length;
		uVar6 = (ulong)(uVar2 >> lVar8) & (ulong)uVar5;
		uVar5 = (uint)uVar6;
		if ((int)uVar5 < (int)uVar1) {
			bVar3 = pWVar4[uVar6];
		}
		else {
			bVar3 = 0;
		}
		return bVar3;
	}

	public bool Has(AttachmentId id)
	{
		bool bVar1;
		byte bVar2;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;

		method_00 = (ulong)id;
		if (id == 0) {
			bVar1 = false;
		}
		else {
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_00;
			}
			bVar2 = Wardraft_Weapons_Attachments_Loadout.SlotOf(id,method_00);
			bVar2 = Wardraft_Weapons_Attachments_Loadout.Get(this,bVar2,method);
			bVar1 = bVar2 == id;
		}
		return bVar1;
	}

	public Loadout With(AttachmentSlot slot, AttachmentId id)
	{
		uint uVar1;
		uint uVar2;
		Wardraft_Weapons_Attachments_AttachmentId_array *array;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		uint uVar3;
		uint uVar4;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_38 [4];

		method_01 = (ulong)id;
		method_00 = (ulong)slot;
		if (id == 0) {
		LAB_028d120c:
			uVar2 = 0;
		}
		else {
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_00;
			}
			array = Wardraft_Weapons_Attachments_Loadout.Ids(slot,method_00);
			method_01 = Method_System_Array_IndexOf<AttachmentId>__;
			uVar2 = System_Array.IndexOf<ByteEnum>(array,id, Method_System_Array_IndexOf<AttachmentId>__);
			if ((int)uVar2 < 0) goto LAB_028d120c;
		}
		if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar3 = 3;
		uVar4 = 7;
		uVar1 = 8;
		switch((ulong)slot) {
		case 0x0:
			uVar3 = 0;
			uVar4 = 7;
		case 0x1:
			goto code_r0x028d1278;
		case 0x2:
			uVar1 = 6;
			break;
		case 0x4:
			uVar1 = 0xb;
		}
		uVar3 = uVar1;
		uVar4 = 3;
		if (slot != 2) {
			uVar4 = 1;
		}
		code_r0x028d1278:
		aWStack_38[0].code = 0;
		Wardraft_Weapons_Attachments_Loadout.ctor(aWStack_38, this.code & ((ushort)(uVar4 << (ulong)uVar3) ^ 0xffff) | (ushort)((uVar4 & uVar2) << (ulong)uVar3),method_01);
		return (Wardraft_Weapons_Attachments_Loadout_o)aWStack_38[0].code;
	}

	public static AttachmentSlot SlotOf(AttachmentId id)
	{
		if (id - 1 < 2) {
		LAB_028d0f48:
			return 0;
		}
		switch((uint)id) {
		case 4:
		case 0xd:
		case 0xe:
			return 1;
		default:
			return 3;
		case 10:
		case 0xc:
			goto LAB_028d0f48;
		case 0x11:
			return 2;
		case 0x12:
			return 4;
		}
	}

	public static bool IsMagnified(AttachmentId id)
	{
		return id == 0xc;
	}

	public static float Magnification(AttachmentId id)
	{
		float fVar1;

		fVar1 = 1.5;
		if (id != 0xc) {
			fVar1 = 1.0;
		}
		return fVar1;
	}

	public override string ToString()
	{
		byte bVar1;
		int iVar2;
		System_Text_StringBuilder_o *__this_00;
		Il2CppObject *value;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		int iVar4;
		byte abStack_34 [4];

		if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo,method);
		}
		pSVar3 = "bare";
		if (this.code != 0) {
			__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(__this_00);
			iVar4 = 0;
			do {
				while( true ) {
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_Weapons_Attachments_Loadout.Get(this,(byte)iVar4,in_x2);
					if (bVar1 == 0) break;
					if (__this_00 == null) goto LAB_028d582c;
					iVar2 = System_Text_StringBuilder.get_Length(__this_00);
					if (0 < iVar2) {
						System_Text_StringBuilder.Append(__this_00,0x2b);
					}
					abStack_34[0] = bVar1;
					value =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentId_TypeInfo,abStack_34);
					in_x2 = 0x0;
					System_Text_StringBuilder.Append(__this_00,value);
					iVar4 = iVar4 + 1;
					if (iVar4 == 5) goto LAB_028d57f8;
				}
				iVar4 = iVar4 + 1;
			} while (iVar4 != 5);
			if (__this_00 == null) {
		LAB_028d582c:
				ThrowNullReferenceException();
			}
		LAB_028d57f8:
			pSVar3 =  (*(__this_00.klass.vtable)._3_ToString.methodPtr) (__this_00,(__this_00.klass.vtable)._3_ToString.method);
		}
		return pSVar3;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Weapons_Attachments_AttachmentId_array *array;
		Wardraft_Weapons_Attachments_AttachmentId_array **ppWVar4;

		(Wardraft_Weapons_Attachments_Loadout.Bare).code = 0;
		array =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,7);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_3BEF7AD930E8497661E706B101CBB7E881FB5E7DA615A167F254DF96C1E522D1);
		ppWVar4 = &Wardraft_Weapons_Attachments_Loadout.OpticIds;
		*ppWVar4 = array;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

