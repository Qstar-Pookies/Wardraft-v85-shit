// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum TabletKeyboard.Mode // TypeDefIndex: 358
{
	// Fields
	public int value__; // 0x0
	public const TabletKeyboard.Mode Code = 0;
	public const TabletKeyboard.Mode Name = 1;
}

// Namespace: Wardraft.CargoPlane
[DefaultMember("Item")]
public sealed class TabletKeyboard // TypeDefIndex: 359
{
	// Fields
	public static readonly string[] Rows; // 0x0
	public const int KeyCount = 36;
	public const int MaxLength = 12;
	public TabletKeyboard.Mode mode; // 0x10
	private readonly char[] buf; // 0x18
	[CompilerGenerated]
	private int <Length>k__BackingField; // 0x20
	[CompilerGenerated]
	private int <Version>k__BackingField; // 0x24

	// Properties
	public int Length { get; set; }
	public int Version { get; set; }
	public char Item { get; }
	public string Text { get; }

	// Methods

	[CompilerGenerated]
	public int get_Length()
	{
		return this._Length_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Length(int value)
	{
		this._Length_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Version()
	{
		return this._Version_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Version(int value)
	{
		this._Version_k__BackingField = value;
		return;
	}

	public void .ctor(TabletKeyboard.Mode m)
	{
		System_Char_array *pSVar1;

		pSVar1 = func_0x02600adc(char___TypeInfo,0xc);
		this.buf = pSVar1;
		func_0x026009b8();
		System_Object.ctor(this);
		this.mode = m;
		return;
	}

	public static char KeyChar(int index)
	{
		int iVar1;
		Wardraft_CargoPlane_TabletKeyboard_c *pWVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_String_array *pSVar3;
		System_String_o *pSVar4;
		uint uVar5;

		uVar5 = 0;
		pWVar2 = Wardraft_CargoPlane_TabletKeyboard_TypeInfo;
		do {
			if ((pWVar2._2).cctor_finished == 0) {
				func_0x02600b6c(pWVar2,method);
				pWVar2 = Wardraft_CargoPlane_TabletKeyboard_TypeInfo;
				method = extraout_x1_00;
			}
			pSVar3 = pWVar2.static_fields.Rows;
			if (pSVar3 == null) goto LAB_02701f94;
			if ((int)pSVar3.Length <= (int)uVar5) {
				return 0x20;
			}
			if ((pWVar2._2).cctor_finished == 0) {
				func_0x02600b6c(pWVar2,method);
				pSVar3 = Wardraft_CargoPlane_TabletKeyboard.Rows;
				pWVar2 = Wardraft_CargoPlane_TabletKeyboard_TypeInfo;
				method = extraout_x1_01;
				if (pSVar3 == null) goto LAB_02701f94;
			}
			if ((uint)pSVar3.Length <= uVar5) {
		LAB_02701f98:
				ThrowIndexOutOfRangeException();
			}
			if (pSVar3[(int)uVar5] == null) {
		LAB_02701f94:
				ThrowNullReferenceException();
			}
			iVar1 = pSVar3[(int)uVar5]._stringLength;
			if ((pWVar2._2).cctor_finished == 0) {
				func_0x02600b6c(pWVar2,method);
				pWVar2 = Wardraft_CargoPlane_TabletKeyboard_TypeInfo;
				method = extraout_x1_02;
			}
			pSVar3 = pWVar2.static_fields.Rows;
			if (pSVar3 == null) goto LAB_02701f94;
			if ((uint)pSVar3.Length <= uVar5) goto LAB_02701f98;
			pSVar4 = pSVar3[(int)uVar5];
			if (pSVar4 == null) goto LAB_02701f94;
			if (index < iVar1) {
				if ((long)pSVar4._stringLength <= (long)(ulong)(uint)index) {
					FUN_04b70cdc(0,(ulong)(uint)index,0);
				}
				return (&pSVar4._firstChar)[index];
			}
			uVar5 = uVar5 + 1;
			index = index - pSVar4._stringLength;
		} while( true );
	}

	public char get_Item(int i)
	{
		System_Char_array *pSVar1;

		pSVar1 = this.buf;
		if ((uint)i < (uint)pSVar1.Length) {
			return pSVar1[i];
		}
		ThrowIndexOutOfRangeException();
	}

	public bool Type(char c)
	{
		uint uVar1;
		bool bVar2;
		System_Char_array *pSVar3;

		uVar1 = this._Length_k__BackingField;
		if ((int)uVar1 < 0xc) {
			if (c == 0x20) {
				if (uVar1 == 0) {
					return false;
				}
				if (this.mode != 1) {
					return false;
				}
				pSVar3 = this.buf;
				if (pSVar3 == null) {
		LAB_0270207c:
					ThrowNullReferenceException();
				}
				if ((uint)pSVar3.Length <= uVar1 - 1) goto LAB_02702078;
				if (pSVar3[(int)(uVar1 - 1)] == 0x20) goto LAB_02702024;
				this._Length_k__BackingField = uVar1 + 1;
			}
			else {
				pSVar3 = this.buf;
				this._Length_k__BackingField = uVar1 + 1;
				if (pSVar3 == null) goto LAB_0270207c;
			}
			if ((uint)pSVar3.Length <= uVar1) {
		LAB_02702078:
				ThrowIndexOutOfRangeException();
			}
			pSVar3[(int)uVar1] = c;
			this._Version_k__BackingField = this._Version_k__BackingField + 1;
			bVar2 = true;
		}
		else {
		LAB_02702024:
			bVar2 = false;
		}
		return bVar2;
	}

	public void Backspace()
	{
		if (0 < this._Length_k__BackingField) {
			this._Length_k__BackingField = this._Length_k__BackingField + -1;
			this._Version_k__BackingField = this._Version_k__BackingField + 1;
		}
		return;
	}

	public void Clear()
	{
		this._Length_k__BackingField = 0;
		this._Version_k__BackingField = this._Version_k__BackingField + 1;
		return;
	}

	public void Set(string s)
	{
		uint uVar1;
		bool bVar2;
		ushort uVar3;
		System_Char_array *pSVar4;
		int index;

		this._Length_k__BackingField = 0;
		bVar2 = System_String.IsNullOrEmpty(s);
		if (!bVar2) {
			if (s == null) {
		LAB_0270214c:
				ThrowNullReferenceException();
			}
			if (0 < s._stringLength) {
				index = 0;
				do {
					uVar3 = System_String.get_Chars(s,index);
					uVar1 = this._Length_k__BackingField;
					if (0xb < (int)uVar1) break;
					pSVar4 = this.buf;
					this._Length_k__BackingField = uVar1 + 1;
					if (pSVar4 == null) goto LAB_0270214c;
					pSVar4[(int)uVar1] = uVar3;
					index = index + 1;
				} while (index < s._stringLength);
			}
		}
		this._Version_k__BackingField = this._Version_k__BackingField + 1;
		return;
	}

	public string get_Text()
	{
		ushort *puVar1;
		uint uVar2;
		long lVar3;
		System_String_o *pSVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		System_String_o **ppSVar7;
		undefined8 uVar8;
		System_Char_array *pSVar9;
		uint uVar10;
		uint uVar11;
		long lVar12;

		uVar2 = this._Length_k__BackingField;
		pSVar9 = this.buf;
		lVar12 = (long)(int)uVar2;
		uVar10 = uVar2 + 1;
		do {
			uVar11 = uVar2 & (int)uVar2 >> 0x1f;
			if (lVar12 < 1) break;
			lVar3 = lVar12 + -1;
			uVar11 = uVar10 - 1;
			lVar12 = lVar12 + -1;
			uVar10 = uVar11;
		} while (pSVar9[lVar3] == 0x20);
		if (pSVar9 == null) {
			func_0x02600a20(&System_ArgumentNullException_TypeInfo);
			uVar5 = func_0x02600c80();
			uVar6 = func_0x02600a20(&"value");
			FUN_04a9ebd0(uVar5,uVar6,0);
		}
		else {
			if ((int)uVar11 < 0) {
				func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
				uVar5 = func_0x02600c80();
				uVar6 = func_0x02600a20(&"length");
				ppSVar7 = &"Length cannot be less than zero.";
			}
			else {
				if (-1 < (int)((int)pSVar9.Length - uVar11)) {
					if (uVar11 == 0) {
						pSVar4 = string.Empty;
					}
					else {
						pSVar4 = func_0x026167fc(uVar11);
						puVar1 = (ushort *)0x0;
						if ((int)pSVar9.Length != 0) {
							puVar1 = pSVar9.m_Items;
						}
						FUN_04b7d82c(&pSVar4._firstChar,puVar1,uVar11 << 1,0);
					}
					return pSVar4;
				}
				func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
				uVar5 = func_0x02600c80();
				uVar6 = func_0x02600a20(&"startIndex");
				ppSVar7 = &"Index was out of range. Must be non-negative and less than the size of the collection.";
			}
			uVar8 = func_0x02600a20(ppSVar7);
			FUN_04aa2428(uVar5,uVar6,uVar8,0);
		}
		uVar6 = func_0x02600a20(&Method_System_String_Ctor__);
		FUN_02600b5c(uVar5,uVar6);
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		long lVar4;
		undefined8 *puVar5;

		lVar4 = func_0x02600adc(string___TypeInfo,4);
		if (lVar4 != 0) {
			if (*(int *)(lVar4 + 0x18) != 0) {
				puVar5 = (undefined8 *)(lVar4 + 0x20);
				*puVar5 = "1234567890";
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)puVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)puVar5 >> 0xc & 0x3f);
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

