// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons.Attachments
public struct AttachmentMods // TypeDefIndex: 151
{
	// Fields
	public float damage; // 0x0
	public float pitch; // 0x4
	public float yaw; // 0x8
	public float kickBack; // 0xC
	public float recovery; // 0x10
	public float spread; // 0x14
	public float aimLag; // 0x18
	public float weight; // 0x1C
	public float flash; // 0x20
	public bool suppressed; // 0x24
	public float loud; // 0x28
	public string[] pros; // 0x30
	public string[] cons; // 0x38
	public string[] howTo; // 0x40

	// Properties
	public static AttachmentMods Neutral { get; }

	// Methods

	public static AttachmentMods get_Neutral()
	{
		undefined1 auVar1 [16];
		undefined8 uStack_70;
		undefined8 uStack_68;
		undefined8 uStack_60;
		undefined8 uStack_58;
		undefined8 uStack_50;
		undefined8 uStack_48;
		undefined8 uStack_40;
		undefined8 uStack_38;
		undefined8 auStack_30 [2];

		auVar1 = NEON_fmov(0x3f800000,4);
		uStack_60 = NEON_fmov(0x3f800000,4);
		uStack_58 = 0;
		uStack_40 = 0;
		auStack_30[0] = 0;
		uStack_38 = 0;
		uStack_68 = auVar1._8_8_;
		uStack_70 = auVar1._0_8_;
		uStack_50 = 0x3f800000;
		uStack_48 = 0x3f800000;
		uStack_40 = func_0x02600adc(string___TypeInfo,0);
		func_0x026009b8(&uStack_40);
		uStack_38 = func_0x02600adc(string___TypeInfo,0);
		func_0x026009b8(&uStack_38);
		auStack_30[0] = func_0x02600adc(string___TypeInfo,0);
		func_0x026009b8(auStack_30);
		func_0x05699ae0(__return_storage_ptr__,&uStack_70,0x48);
		return;
	}
}

