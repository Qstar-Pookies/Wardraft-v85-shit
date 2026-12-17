// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons.Attachments
public sealed class GunSpec // TypeDefIndex: 153
{
	// Fields
	public string dataName; // 0x10
	public string display; // 0x18
	public GunClass kind; // 0x20
	public bool fullAuto; // 0x24
	public AttachmentId[] optics; // 0x28
	public AttachmentId[] muzzles; // 0x30
	public AttachmentId[] grips; // 0x38
	public bool laser; // 0x40
	public bool fireSwitch; // 0x41
	private static readonly AttachmentId[] LaserOnly; // 0x0
	private static readonly AttachmentId[] SwitchOnly; // 0x8
	private static readonly AttachmentId[] Nothing; // 0x10

	// Methods

	public AttachmentId[] Options(AttachmentSlot slot)
	{
		bool bVar1;
		Wardraft_Weapons_Attachments_GunSpec_StaticFields *pWVar2;

		switch(slot) {
		case 0:
			pWVar2 = (Wardraft_Weapons_Attachments_GunSpec_StaticFields *)&this.optics;
			break;
		case 1:
			pWVar2 = (Wardraft_Weapons_Attachments_GunSpec_StaticFields *)&this.muzzles;
			break;
		case 2:
			pWVar2 = (Wardraft_Weapons_Attachments_GunSpec_StaticFields *)&this.grips;
			break;
		default:
			bVar1 = this.laser;
			if ((Wardraft_Weapons_Attachments_GunSpec_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Weapons_Attachments_GunSpec_TypeInfo.static_fields;
			if (bVar1 != false) break;
			goto LAB_028d0e54;
		case 4:
			bVar1 = this.fireSwitch;
			if ((Wardraft_Weapons_Attachments_GunSpec_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Weapons_Attachments_GunSpec_TypeInfo.static_fields;
			if (bVar1 != false) {
				pWVar2 = (Wardraft_Weapons_Attachments_GunSpec_StaticFields *)&pWVar2.SwitchOnly;
				break;
			}
		LAB_028d0e54:
			pWVar2 = (Wardraft_Weapons_Attachments_GunSpec_StaticFields *)&pWVar2.Nothing;
		}
		return pWVar2.LaserOnly;
	}

	public bool Allows(AttachmentId id)
	{
		byte slot;
		bool bVar1;
		int iVar2;
		Wardraft_Weapons_Attachments_AttachmentId_array *array;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;

		method_00 = (ulong)id;
		if (id == 0) {
			bVar1 = true;
		}
		else {
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_00;
			}
			slot = Wardraft_Weapons_Attachments_Loadout.SlotOf(id,method_00);
			array = Wardraft_Weapons_Attachments_GunSpec.Options(this,slot,method);
			iVar2 = System_Array.IndexOf<ByteEnum>(array,id, Method_System_Array_IndexOf<AttachmentId>__);
			bVar1 = (bool)((byte)~(byte)((uint)iVar2 >> 0x18) >> 7);
		}
		return bVar1;
	}

	public bool SlotAvailable(AttachmentSlot slot)
	{
		Wardraft_Weapons_Attachments_AttachmentId_array *pWVar1;

		pWVar1 = Wardraft_Weapons_Attachments_GunSpec.Options(this,slot,method);
		if (pWVar1 != null) {
			return (int)pWVar1.Length != 0;
		}
		ThrowNullReferenceException();
	}

	public Loadout Clean(Loadout l)
	{
		byte id;
		bool bVar1;
		MethodInfo *in_x3;
		int iVar2;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_48 [4];
		Wardraft_Weapons_Attachments_Loadout_o aWStack_38 [4];

		aWStack_38[0].code = l.code;
		iVar2 = 0;
		aWStack_48[0].code = l.code;
		do {
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			id = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_38,(byte)iVar2,method);
			bVar1 = Wardraft_Weapons_Attachments_GunSpec.Allows(this,id,method);
			if (bVar1) {
				if ((Wardraft_Weapons_Attachments_AttachmentsUnlocked_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Weapons_Attachments_AttachmentsUnlocked.IsUnlocked(id);
				if (!bVar1) goto LAB_028d1038;
			}
			else {
		LAB_028d1038:
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method = 0x0;
				aWStack_48[0] = Wardraft_Weapons_Attachments_Loadout.With(aWStack_48,(byte)iVar2,0,in_x3);
				l = aWStack_48[0];
			}
			iVar2 = iVar2 + 1;
			if (iVar2 == 5) {
				return (Wardraft_Weapons_Attachments_Loadout_o)l.code;
			}
		} while( true );
	}

	public void .ctor()
	{
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWVar4;
		Wardraft_Weapons_Attachments_GunSpec_StaticFields *pWVar5;

		pWVar4 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,1);
		if (pWVar4 != null) {
			if ((int)pWVar4.Length != 0) {
				pWVar4[0] = 6;
				Wardraft_Weapons_Attachments_GunSpec.LaserOnly = pWVar4;
				pWVar5 = Wardraft_Weapons_Attachments_GunSpec_TypeInfo.static_fields;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)pWVar5 >> 0xc & 0x3f);
							cVar2 = ExclusiveMonitorsStatus();
						}
					} while (cVar2 != '\0');
				}
				return;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

