// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum ArsenalMirrorPanel.State // TypeDefIndex: 256
{
	// Fields
	public int value__; // 0x0
	public const ArsenalMirrorPanel.State Closed = 0;
	public const ArsenalMirrorPanel.State Opening = 1;
	public const ArsenalMirrorPanel.State Open = 2;
	public const ArsenalMirrorPanel.State Closing = 3;
}

// Namespace: 
public enum ArsenalMirrorPanel.View // TypeDefIndex: 257
{
	// Fields
	public int value__; // 0x0
	public const ArsenalMirrorPanel.View Locker = 0;
	public const ArsenalMirrorPanel.View Store = 1;
	public const ArsenalMirrorPanel.View Drafts = 2;
}

// Namespace: 
private sealed class ArsenalMirrorPanel.El // TypeDefIndex: 258
{
	// Fields
	public int id; // 0x10
	public int cell; // 0x14
	public bool button; // 0x18
	public bool on; // 0x19
	public bool selected; // 0x1A
	public Vector2 pos; // 0x1C
	public Vector2 size; // 0x24
	public Vector2 iconPos; // 0x2C
	public Vector2 iconSize; // 0x34
	public float fill; // 0x3C
	public float edge; // 0x40
	public float hover; // 0x44
	public float flashAt; // 0x48
	public Color tint; // 0x4C
	public bool tinted; // 0x5C
	public TextMeshPro label; // 0x60
	public TextMeshPro sub; // 0x68
	public TextMeshPro stamp; // 0x70
	public Vector4 thumb; // 0x78
	public int v; // 0x88
	public bool coinDrawn; // 0x8C
	public bool priceCoin; // 0x8D
	public Color32 last; // 0x90
	public bool kind2; // 0x94

	// Methods

	public void .ctor()
	{
		this.on = true;
		this.id = -1;
		this.cell = -1;
		this.flashAt = -10.0;
		this.v = -1;
		this.fill = 0.06;
		this.edge = 0.9;
		(this.last).rgba = 0x1000000;
		return;
	}
}

// Namespace: 
private sealed class ArsenalMirrorPanel.Batch // TypeDefIndex: 259
{
	// Fields
	public Mesh mesh; // 0x10
	public readonly List<ArsenalMirrorPanel.El> els; // 0x18
	public readonly List<Vector3> pos; // 0x20
	public readonly List<Vector2> uv; // 0x28
	public readonly List<Vector4> rect; // 0x30
	public readonly List<Vector4> cell; // 0x38
	public readonly List<Color32> col; // 0x40
	public readonly List<int> tris; // 0x48

	// Methods

	public void .ctor()
	{
		System_Collections_Generic_List_ArsenalMirrorPanel_El__o *__this_00;
		System_Collections_Generic_List_Vector3__o *__this_01;
		System_Collections_Generic_List_Vector2__o *__this_02;
		System_Collections_Generic_List_Vector4__o *pSVar1;
		System_Collections_Generic_List_Color32__o *__this_03;
		System_Collections_Generic_List_int__o *__this_04;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<ArsenalMirrorPanel_El>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>__ctor__);
		this.els = __this_00;
		func_0x026009b8(&this.els,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(__this_01,0x100, Method_System_Collections_Generic_List<Vector3>__ctor__);
		this.pos = __this_01;
		func_0x026009b8(&this.pos,__this_01);
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo);
		System_Collections_Generic_List<Vector2>.ctor(__this_02,0x100, Method_System_Collections_Generic_List<Vector2>__ctor__);
		this.uv = __this_02;
		func_0x026009b8(&this.uv,__this_02);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<Vector4>_TypeInfo);
		System_Collections_Generic_List<Vector4>.ctor(pSVar1,0x100, Method_System_Collections_Generic_List<Vector4>__ctor__);
		this.rect = pSVar1;
		func_0x026009b8(&this.rect,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<Vector4>_TypeInfo);
		System_Collections_Generic_List<Vector4>.ctor(pSVar1,0x100, Method_System_Collections_Generic_List<Vector4>__ctor__);
		this.cell = pSVar1;
		func_0x026009b8(&this.cell,pSVar1);
		__this_03 =  func_0x02600c80(System_Collections_Generic_List<Color32>_TypeInfo);
		System_Collections_Generic_List<Color32>.ctor(__this_03,0x100, Method_System_Collections_Generic_List<Color32>__ctor__);
		this.col = __this_03;
		func_0x026009b8(&this.col,__this_03);
		__this_04 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(__this_04,0x180, Method_System_Collections_Generic_List<int>__ctor__);
		this.tris = __this_04;
		func_0x026009b8(&this.tris,__this_04);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class ArsenalMirrorPanel.<>c // TypeDefIndex: 260
{
	// Fields
	public static readonly ArsenalMirrorPanel.<>c <>9; // 0x0
	public static Comparison<ArsenalItemDefinition> <>9__239_0; // 0x8
	public static Comparison<ArsenalItemDefinition> <>9__239_1; // 0x10

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_ArsenalMirrorPanel___c_o *this;
		Wardraft_CargoPlane_ArsenalMirrorPanel___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_CargoPlane_ArsenalMirrorPanel_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_CargoPlane_ArsenalMirrorPanel_<>c.__9 = this;
		pWVar4 = Wardraft_CargoPlane_ArsenalMirrorPanel_<>c_TypeInfo.static_fields;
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

	internal int <Fill>b__239_0(ArsenalItemDefinition a, ArsenalItemDefinition b)
	{
		long lVar1;
		int iVar2;
		System_String_o *pSVar3;
		uint uVar4;
		System_String_o *pSVar5;
		uint uVar7;
		System_String_o *pSVar8;
		ushort *puVar9;
		int iVar10;
		long lVar11;
		ushort *puVar6;

		if ((a == null) || (this =  System_String.Concat(a.gunKey,a.displayName), b == null)) {
			ThrowNullReferenceException(this);
		}
		pSVar3 = System_String.Concat(b.gunKey,b.displayName);
		if (this == pSVar3) {
			return 0;
		}
		if (this == null) {
			return -1;
		}
		if (pSVar3 == null) {
			return 1;
		}
		iVar2 = (uint)(this)._firstChar - (uint)pSVar3._firstChar;
		if (iVar2 != 0) {
			return iVar2;
		}
		iVar2 = (this)._stringLength;
		iVar10 = pSVar3._stringLength;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = System_Math.Min(iVar2,iVar10);
		puVar6 = (ushort *)&(this).field_0x16;
		puVar9 = (ushort *)&pSVar3.field_0x16;
		if (*puVar6 == *puVar9) {
			iVar10 = iVar2 + -2;
			pSVar5 = (this + 1);
			pSVar8 = pSVar3 + 1;
			if (0xb < iVar10) {
				lVar1 = 0;
				iVar2 = iVar2 + 10;
				do {
					iVar10 = iVar2;
					lVar11 = lVar1;
					if (*(long *)((long)&((this + 1)).klass + lVar11) != *(long *)((long)&pSVar3[1].klass + lVar11)) {
		LAB_049af280:
						uVar4 = *(uint *)&pSVar5.klass;
						uVar7 = *(uint *)&pSVar8.klass;
						if (uVar4 == uVar7) {
							pSVar5 = ((long)&pSVar5.klass + 4);
							uVar4 = (uint)*(ushort *)&pSVar5.klass;
							pSVar8 = ((long)&pSVar8.klass + 4);
							uVar7 = (uint)*(ushort *)&pSVar8.klass;
						}
						goto LAB_049af298;
					}
					if (*(long *)((long)&((this + 1)).monitor + lVar11) != *(long *)((long)&pSVar3[1].monitor + lVar11)) {
		LAB_049af278:
						pSVar5 = &pSVar5.monitor;
						pSVar8 = &pSVar8.monitor;
						goto LAB_049af280;
					}
					if (*(long *)((long)&((this + 1))._stringLength + lVar11) != *(long *)((long)&pSVar3[1]._stringLength + lVar11)) {
						pSVar5 = ((long)&((this + 1)).monitor + lVar11);
						pSVar8 = ((long)&pSVar3[1].monitor + lVar11);
						goto LAB_049af278;
					}
					iVar2 = iVar10 + -0xc;
					pSVar5 = ((long)&((this + 2)).klass + lVar11);
					pSVar8 = ((long)&pSVar3[2].klass + lVar11);
					lVar1 = lVar11 + 0x18;
				} while (0x17 < iVar2);
				pSVar5 = ((long)&((this + 2)).klass + lVar11);
				pSVar8 = ((long)&pSVar3[2].klass + lVar11);
				iVar10 = iVar10 + -0x18;
			}
			if (0 < iVar10) {
				iVar10 = iVar10 + 2;
				do {
					uVar4 = *(uint *)&pSVar5.klass;
					uVar7 = *(uint *)&pSVar8.klass;
					if (uVar4 != uVar7) goto LAB_049af298;
					iVar10 = iVar10 + -2;
					pSVar5 = ((long)&pSVar5.klass + 4);
					pSVar8 = ((long)&pSVar8.klass + 4);
				} while (2 < iVar10);
			}
			uVar4 = (this)._stringLength;
			uVar7 = pSVar3._stringLength;
			goto LAB_049af2b4;
		}
		LAB_049af2ac:
		uVar4 = (uint)*puVar6;
		uVar7 = (uint)*puVar9;
		LAB_049af2b4:
		return uVar4 - uVar7;
		LAB_049af298:
		iVar2 = (uVar4 & 0xffff) - (uVar7 & 0xffff);
		if (iVar2 != 0) {
			return iVar2;
		}
		puVar6 = (ushort *)((long)&pSVar5.klass + 2);
		puVar9 = (ushort *)((long)&pSVar8.klass + 2);
		goto LAB_049af2ac;
	}

	internal int <Fill>b__239_1(ArsenalItemDefinition a, ArsenalItemDefinition b)
	{
		long lVar1;
		int iVar2;
		System_String_o *pSVar3;
		uint uVar4;
		System_String_o *pSVar5;
		uint uVar7;
		System_String_o *pSVar8;
		ushort *puVar9;
		int iVar10;
		long lVar11;
		ushort *puVar6;

		if ((a == null) || (this =  System_String.Concat(a.gunKey,a.displayName), b == null)) {
			ThrowNullReferenceException(this);
		}
		pSVar3 = System_String.Concat(b.gunKey,b.displayName);
		if (this == pSVar3) {
			return 0;
		}
		if (this == null) {
			return -1;
		}
		if (pSVar3 == null) {
			return 1;
		}
		iVar2 = (uint)(this)._firstChar - (uint)pSVar3._firstChar;
		if (iVar2 != 0) {
			return iVar2;
		}
		iVar2 = (this)._stringLength;
		iVar10 = pSVar3._stringLength;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = System_Math.Min(iVar2,iVar10);
		puVar6 = (ushort *)&(this).field_0x16;
		puVar9 = (ushort *)&pSVar3.field_0x16;
		if (*puVar6 == *puVar9) {
			iVar10 = iVar2 + -2;
			pSVar5 = (this + 1);
			pSVar8 = pSVar3 + 1;
			if (0xb < iVar10) {
				lVar1 = 0;
				iVar2 = iVar2 + 10;
				do {
					iVar10 = iVar2;
					lVar11 = lVar1;
					if (*(long *)((long)&((this + 1)).klass + lVar11) != *(long *)((long)&pSVar3[1].klass + lVar11)) {
		LAB_049af280:
						uVar4 = *(uint *)&pSVar5.klass;
						uVar7 = *(uint *)&pSVar8.klass;
						if (uVar4 == uVar7) {
							pSVar5 = ((long)&pSVar5.klass + 4);
							uVar4 = (uint)*(ushort *)&pSVar5.klass;
							pSVar8 = ((long)&pSVar8.klass + 4);
							uVar7 = (uint)*(ushort *)&pSVar8.klass;
						}
						goto LAB_049af298;
					}
					if (*(long *)((long)&((this + 1)).monitor + lVar11) != *(long *)((long)&pSVar3[1].monitor + lVar11)) {
		LAB_049af278:
						pSVar5 = &pSVar5.monitor;
						pSVar8 = &pSVar8.monitor;
						goto LAB_049af280;
					}
					if (*(long *)((long)&((this + 1))._stringLength + lVar11) != *(long *)((long)&pSVar3[1]._stringLength + lVar11)) {
						pSVar5 = ((long)&((this + 1)).monitor + lVar11);
						pSVar8 = ((long)&pSVar3[1].monitor + lVar11);
						goto LAB_049af278;
					}
					iVar2 = iVar10 + -0xc;
					pSVar5 = ((long)&((this + 2)).klass + lVar11);
					pSVar8 = ((long)&pSVar3[2].klass + lVar11);
					lVar1 = lVar11 + 0x18;
				} while (0x17 < iVar2);
				pSVar5 = ((long)&((this + 2)).klass + lVar11);
				pSVar8 = ((long)&pSVar3[2].klass + lVar11);
				iVar10 = iVar10 + -0x18;
			}
			if (0 < iVar10) {
				iVar10 = iVar10 + 2;
				do {
					uVar4 = *(uint *)&pSVar5.klass;
					uVar7 = *(uint *)&pSVar8.klass;
					if (uVar4 != uVar7) goto LAB_049af298;
					iVar10 = iVar10 + -2;
					pSVar5 = ((long)&pSVar5.klass + 4);
					pSVar8 = ((long)&pSVar8.klass + 4);
				} while (2 < iVar10);
			}
			uVar4 = (this)._stringLength;
			uVar7 = pSVar3._stringLength;
			goto LAB_049af2b4;
		}
		LAB_049af2ac:
		uVar4 = (uint)*puVar6;
		uVar7 = (uint)*puVar9;
		LAB_049af2b4:
		return uVar4 - uVar7;
		LAB_049af298:
		iVar2 = (uVar4 & 0xffff) - (uVar7 & 0xffff);
		if (iVar2 != 0) {
			return iVar2;
		}
		puVar6 = (ushort *)((long)&pSVar5.klass + 2);
		puVar9 = (ushort *)((long)&pSVar8.klass + 2);
		goto LAB_049af2ac;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ArsenalMirrorPanel.<>c__DisplayClass269_0 // TypeDefIndex: 261
{
	// Fields
	public ArsenalItemDefinition it; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <ConfirmClaim>b__0(Achievements.Def d)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		System_String_o *pSVar9;
		long lVar10;

		pSVar4 = d.id;
		pSVar9 = this.it.id;
		if (pSVar4 == pSVar9) {
			return true;
		}
		if (pSVar4 == null) {
			return false;
		}
		if (pSVar9 != null) {
			if (pSVar4._stringLength != pSVar9._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &pSVar9._firstChar;
			lVar10 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar10,0);
				uVar6 = FUN_04b9ca60(lVar10,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar10 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar10,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar10) == *(long *)((long)puVar2 + lVar10);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}
}

// Namespace: Wardraft.CargoPlane
public sealed class ArsenalMirrorPanel : MonoBehaviour, ILaserPanel, ILaserPanelExtras, ILaserPanelScroll // TypeDefIndex: 262
{
	// Fields
	[Header("Built by PlaneBuilder.ArsenalMirror")]
	public Material uiMaterial; // 0x20
	[Header("Built by PlaneBuilder.ArsenalMirror")]
	public Material lineMaterial; // 0x28
	public TMP_FontAsset font; // 0x30
	[Tooltip("The clicker's centre in this transform's local frame (the open line starts there, the panel unfolds from its x).")]
	public Vector3 buttonLocal; // 0x38
	public AudioSource sfx; // 0x48
	public AudioClip openClip; // 0x50
	public AudioClip closeClip; // 0x58
	public Color textColor; // 0x60
	public Color dimTextColor; // 0x70
	[CompilerGenerated]
	private ArsenalMirrorPanel.State <Current>k__BackingField; // 0x80
	[CompilerGenerated]
	private static Action<bool> ShownChanged; // 0x0
	public const float PW = 0.86;
	public const float PH = 0.92;
	private const float TOpen = 0.25;
	private const float TClose = 0.25;
	private const float TFade = 0.18;
	public const int IconHelmet = 0;
	public const int IconMask = 1;
	public const int IconOutfit = 2;
	public const int IconGloves = 3;
	public const int IconRifle = 4;
	public const int IconCoin = 5;
	public const int IconArsenal = 6;
	public const int IconBack = 7;
	public const int IconCrate = 8;
	public const int IconBundle = 9;
	public const int IconHanger = 10;
	public const int IconEmpty = 11;
	public const int IconRing = 12;
	private const int Tabs = 3;
	private const int Subs = 6;
	private static readonly string[] StoreSubNames; // 0x8
	private static readonly ArsenalCategory[] StoreSubCats; // 0x10
	public const int StoreHelmetsSub = 0;
	public const int StoreBadgesSub = 5;
	private const int IdTab = 0;
	private const int IdBack = 20;
	private const int IdSub = 30;
	private const int IdAction = 40;
	private const int IdConfirm = 50;
	private const int IdPopBack = 51;
	private const int IdPopDrafts = 52;
	private const int IdClaim = 60;
	private const int IdTile = 1000;
	public const int QBack = 3001;
	public const int QTiles = 3002;
	public const int QThumbs = 3003;
	public const int QListCoins = 3004;
	public const int QPopThumb = 3006;
	public const int QCoins = 3007;
	public const int QText = 3010;
	private Material ownedUiMat; // 0x88
	private static readonly string[] TabNames; // 0x18
	private static readonly int[] TabIcons; // 0x20
	private static readonly string[] SubNames; // 0x28
	private static readonly int[] SubIcons; // 0x30
	private const float WinTop = 0.215;
	private const float WinBottom = -0.215;
	private const float RowH = 0.215;
	private const float ColW = 0.195;
	private const float Col0 = -0.304;
	private const float TileW = 0.188;
	private const float TileH = 0.205;
	private const float BarX = 0.4;
	private const float BarW = 0.01;
	private static readonly Color Green; // 0x38
	private static readonly Color Red; // 0x48
	private static readonly Color BarTint; // 0x58
	public const string TagOwned = "OWNED";
	public const string TagEquipped = "EQUIPPED";
	private static readonly Color TagGreen; // 0x68
	private static readonly Color TagGold; // 0x78
	private readonly ArsenalMirrorPanel.Batch main; // 0x90
	private readonly ArsenalMirrorPanel.Batch list; // 0x98
	private readonly ArsenalMirrorPanel.El[] tabs; // 0xA0
	private readonly ArsenalMirrorPanel.El[] subs; // 0xA8
	private readonly List<ArsenalMirrorPanel.El> tiles; // 0xB0
	private ArsenalMirrorPanel.El creditsEl; // 0xB8
	private ArsenalMirrorPanel.El actionEl; // 0xC0
	private ArsenalMirrorPanel.El headerLine; // 0xC8
	private ArsenalMirrorPanel.El backdrop; // 0xD0
	private ArsenalMirrorPanel.El barTrack; // 0xD8
	private ArsenalMirrorPanel.El barThumb; // 0xE0
	private ArsenalMirrorPanel.El popBox; // 0xE8
	private ArsenalMirrorPanel.El popConfirm; // 0xF0
	private ArsenalMirrorPanel.El popBack; // 0xF8
	private ArsenalMirrorPanel.El popDrafts; // 0x100
	private ArsenalMirrorPanel.El popIcon; // 0x108
	private Transform content; // 0x110
	private Transform line; // 0x118
	private Transform scrollRoot; // 0x120
	private MeshRenderer contentR; // 0x128
	private MeshRenderer lineR; // 0x130
	private MeshRenderer listR; // 0x138
	private TextMeshPro drafterHeader; // 0x140
	private TextMeshPro title; // 0x148
	private TextMeshPro footer; // 0x150
	private TextMeshPro creditsAmount; // 0x158
	private TextMeshPro message; // 0x160
	private TextMeshPro popName; // 0x168
	private TextMeshPro popKind; // 0x170
	private TextMeshPro popPrice; // 0x178
	private TextMeshPro popBalance; // 0x180
	private TextMeshPro popNote; // 0x188
	private TextMeshPro popConfirmL; // 0x190
	private TextMeshPro popBackL; // 0x198
	private TextMeshPro popDraftsL; // 0x1A0
	private Material textMat; // 0x1A8
	private Material listTextMat; // 0x1B0
	private Material listMat; // 0x1B8
	private Material thumbMat; // 0x1C0
	private Material popThumbMat; // 0x1C8
	private MaterialPropertyBlock mpb; // 0x1D0
	private Mesh thumbMesh; // 0x1D8
	private Mesh popThumbMesh; // 0x1E0
	private MeshRenderer thumbR; // 0x1E8
	private MeshRenderer popThumbR; // 0x1F0
	private Material coinMat; // 0x1F8
	private Material coinListMat; // 0x200
	private Mesh coinMesh; // 0x208
	private Mesh coinListMesh; // 0x210
	private MeshRenderer coinR; // 0x218
	private MeshRenderer coinListR; // 0x220
	private readonly List<Vector3> cPos; // 0x228
	private readonly List<Vector2> cUv; // 0x230
	private readonly List<int> cTris; // 0x238
	[CompilerGenerated]
	private int <CoinQuads>k__BackingField; // 0x240
	private int coinMainQuads; // 0x244
	private int coinListQuads; // 0x248
	private readonly List<Vector3> tPos; // 0x250
	private readonly List<Vector2> tUv; // 0x258
	private readonly List<Color> tCol; // 0x260
	private Color thumbColor; // 0x268
	private static readonly Color OwnedThumb; // 0x88
	private static readonly Color OwnedStamp; // 0x98
	private static readonly Color DimTag; // 0xA8
	private static readonly Color DimName; // 0xB8
	private readonly List<int> tTris; // 0x278
	private static readonly int ColorId; // 0xC8
	private static readonly int ClipOnId; // 0xCC
	private static readonly int ClipMatrixId; // 0xD0
	private static readonly int ClipYId; // 0xD4
	private float scroll; // 0x280
	private float velocity; // 0x284
	private float stickVel; // 0x288
	private readonly bool[] held; // 0x290
	private readonly bool[] dragging; // 0x298
	private readonly float[] dragY; // 0x2A0
	private readonly float[] dragScroll; // 0x2A8
	private readonly float[] lastY; // 0x2B0
	private readonly float[] moved; // 0x2B8
	private readonly int[] heldSince; // 0x2C0
	private readonly int[] lastScrollFrame; // 0x2C8
	private int pendingTile; // 0x2D0
	private int pendingHand; // 0x2D4
	private const float DragStart = 0.012;
	private float shownScroll; // 0x2D8
	private ArsenalMirrorPanel.View view; // 0x2DC
	private int sub; // 0x2E0
	private int hovered; // 0x2E4
	private int shownCredits; // 0x2E8
	private int shownVersion; // 0x2EC
	private int shownPrices; // 0x2F0
	private float stateAt; // 0x2F4
	private float switchAt; // 0x2F8
	private float statusUntil; // 0x2FC
	private string status; // 0x300
	private bool built; // 0x308
	private bool wantGetDrafts; // 0x309
	private readonly char[] amountBuf; // 0x310
	private int layer; // 0x318
	private readonly List<ArsenalItemDefinition> shown; // 0x320
	private ArsenalItemDefinition selected; // 0x328
	private ArsenalItemDefinition popItem; // 0x330
	private bool popOpen; // 0x338
	private bool popBusy; // 0x339
	private MirrorSkinPreview skinPreview; // 0x340
	private static readonly int AlphaId; // 0xD8
	private static readonly int FlashId; // 0xDC
	private static readonly int BaseId; // 0xE0
	private static readonly int FaceColorId; // 0xE4
	private ArsenalItemDefinition lastGunSkin; // 0x348
	private ArsenalItemDefinition lastKnifeSkin; // 0x350
	private static readonly ArsenalCategory[][] SubCats; // 0xE8
	private static readonly List<ArsenalItemDefinition> StoreOrder; // 0xF0
	private const int BadgeCount = 3;
	private readonly ArsenalMirrorPanel.El[] badgeCard; // 0x358
	private readonly ArsenalMirrorPanel.El[] badgeTrack; // 0x360
	private readonly ArsenalMirrorPanel.El[] badgeFill; // 0x368
	private readonly ArsenalMirrorPanel.El[] badgeClaim; // 0x370
	private readonly TextMeshPro[] badgeName; // 0x378
	private readonly TextMeshPro[] badgeLine; // 0x380
	private readonly TextMeshPro[] badgeNum; // 0x388
	private readonly TextMeshPro[] badgeClaimL; // 0x390
	private readonly TextMeshPro[] badgeTag; // 0x398
	private readonly float[] badgePopAt; // 0x3A0
	private bool popClaim; // 0x3A8
	private int shownAchVersion; // 0x3AC
	private const float CardW = 0.78;
	private const float CardH = 0.133;
	private const float BarL = -0.235;
	private const float BarW2 = 0.43;
	private const float BarH = 0.046;
	[CompilerGenerated]
	private int <ThumbCount>k__BackingField; // 0x3B0
	private float stickTarget; // 0x3B4
	public static int TryOnEnds; // 0xF8
	public const int ActionId = 40;
	public const int ConfirmId = 50;
	public const int PopupBackId = 51;
	public const int PopupDraftsId = 52;

	// Properties
	public ArsenalMirrorPanel.State Current { get; set; }
	public bool IsShown { get; }
	public int CoinQuads { get; set; }
	public ArsenalMirrorPanel.View CurrentView { get; }
	public int CurrentSub { get; }
	public string StatusText { get; }
	public bool PopupOpen { get; }
	public ArsenalItemDefinition PopupItem { get; }
	public ArsenalItemDefinition SelectedItem { get; }
	public MirrorSkinPreview SkinPreview { get; }
	public float Scroll { get; }
	public float MaxScroll { get; }
	public bool BadgeView { get; }
	public bool PopupIsClaim { get; }
	public int ThumbCount { get; set; }
	public bool LaserVisible { get; }
	public bool LaserSelfGated { get; }
	public int ShownCount { get; }
	public string MessageText { get; }
	public string ActionText { get; }
	public string PopupNoteText { get; }
	public bool PopupHasConfirm { get; }

	// Methods

	[CompilerGenerated]
	public ArsenalMirrorPanel.State get_Current()
	{
		return this._Current_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Current(ArsenalMirrorPanel.State value)
	{
		this._Current_k__BackingField = value;
		return;
	}

	public bool get_IsShown()
	{
		return this._Current_k__BackingField - 1U < 2;
	}

	[CompilerGenerated]
	public static void add_ShownChanged(Action<bool> value)
	{
		System_Action_bool__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_bool__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_bool__o *a;

		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo,method);
		}
		a = Wardraft_CargoPlane_ArsenalMirrorPanel.ShownChanged;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<bool>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<bool>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_ShownChanged(Action<bool> value)
	{
		System_Action_bool__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_bool__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_bool__o *source;

		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo,method);
		}
		source = Wardraft_CargoPlane_ArsenalMirrorPanel.ShownChanged;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<bool>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<bool>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields,lVar4, source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public int get_CoinQuads()
	{
		return this._CoinQuads_k__BackingField;
	}

	[CompilerGenerated]
	private void set_CoinQuads(int value)
	{
		this._CoinQuads_k__BackingField = value;
		return;
	}

	public ArsenalMirrorPanel.View get_CurrentView()
	{
		return this.view;
	}

	public int get_CurrentSub()
	{
		return this.sub;
	}

	public string get_StatusText()
	{
		return this.status;
	}

	public bool get_PopupOpen()
	{
		return this.popOpen;
	}

	public ArsenalItemDefinition get_PopupItem()
	{
		return this.popItem;
	}

	public ArsenalItemDefinition get_SelectedItem()
	{
		return this.selected;
	}

	public MirrorSkinPreview get_SkinPreview()
	{
		return this.skinPreview;
	}

	public float get_Scroll()
	{
		return this.scroll;
	}

	public float get_MaxScroll()
	{
		int iVar1;
		float fVar2;

		iVar1 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method);
		fVar2 = (float)iVar1 * 0.215 + -0.43;
		if (fVar2 <= 0.0) {
			fVar2 = 0.0;
		}
		return fVar2;
	}

	public void Open()
	{
		UnityEngine_AudioClip_o *c;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *in_x2;
		System_Action_bool__o *pSVar1;
		float fVar2;

		if ((this.built != false) && (1 < this._Current_k__BackingField - 1U)) {
			this._Current_k__BackingField = 1;
			fVar2 = UnityEngine_Time.get_unscaledTime();
			this.stateAt = fVar2;
			this.view = 0;
			this.sub = 0;
			this.hovered = -1;
			this.scroll = 0.0;
			this.velocity = 0.0;
			this.stickVel = 0.0;
			Wardraft_CargoPlane_ArsenalMirrorPanel.ResetDrags(this,method_00);
			this.status = 0x0;
			func_0x026009b8(&this.status,0);
			this.selected = 0x0;
			func_0x026009b8(&this.selected,0);
			this.popOpen = false;
			this.popItem = 0x0;
			func_0x026009b8(&this.popItem,0);
			Wardraft_CargoPlane_ArsenalMirrorPanel.Layout(this,method_01);
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetLive(this,true,in_x2);
			Wardraft_CargoPlane_ArsenalMirrorPanel.Apply(this,0.0,0.0,1.0,1.0,method_02);
			if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Arsenal_StorePrices.RequestRefresh();
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Arsenal_Economy.RefreshSoon();
			Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,this.openClip,0.8,in_x2);
			c = Wardraft_CargoPlane_HoloSfx.get_PowerUp();
			Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,c,0.35,in_x2);
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar1 = Wardraft_CargoPlane_ArsenalMirrorPanel.ShownChanged;
			if (pSVar1 != null) {
				(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,1,pSVar1.method);
			}
		}
		return;
	}

	public void Close()
	{
		UnityEngine_AudioClip_o *c;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		System_Action_bool__o *pSVar1;
		float fVar2;
		float fVar3;

		if ((this.built != false) && (this._Current_k__BackingField - 1U < 2)) {
			fVar2 = 1.0;
			if (this._Current_k__BackingField == 1) {
				fVar2 = UnityEngine_Time.get_unscaledTime();
				fVar3 = (fVar2 - this.stateAt) * 4.0;
				fVar2 = 0.0;
				if ((0.0 <= fVar3) && (fVar2 = fVar3, 1.0 < fVar3)) {
					fVar2 = 1.0;
				}
			}
			this._Current_k__BackingField = 3;
			fVar3 = UnityEngine_Time.get_unscaledTime();
			this.stateAt = fVar3 + (1.0 - fVar2) * -0.25;
			this.hovered = -1;
			Wardraft_CargoPlane_ArsenalMirrorPanel.ResetDrags(this,method_00);
			Wardraft_CargoPlane_ArsenalMirrorPanel.EndTryOn(this,false,in_x2);
			Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,this.closeClip,0.8,in_x2);
			c = Wardraft_CargoPlane_HoloSfx.get_PowerDown();
			Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,c,0.3,in_x2);
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar1 = Wardraft_CargoPlane_ArsenalMirrorPanel.ShownChanged;
			if (pSVar1 != null) {
				(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,0,pSVar1.method);
			}
		}
		return;
	}

	public void CloseImmediate()
	{
		int iVar1;
		MethodInfo *in_x2;
		System_Action_bool__o *pSVar2;

		Wardraft_CargoPlane_ArsenalMirrorPanel.EndTryOn(this,false,in_x2);
		if (this.built != false) {
			iVar1 = this._Current_k__BackingField;
			this._Current_k__BackingField = 0;
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetLive(this,false,in_x2);
			if (iVar1 - 1U < 2) {
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 = Wardraft_CargoPlane_ArsenalMirrorPanel.ShownChanged;
				if (pSVar2 != null) {
					(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,0,pSVar2.method);
				}
			}
		}
		return;
	}

	private void EndTryOn()
	{
		bool bVar1;
		MethodInfo *method_00;
		Wardraft_CargoPlane_MirrorSkinPreview_o *x;

		if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Cosmetics_CosmeticPreview.Clear();
		x = this.skinPreview;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
		LAB_02c991ec:
			this.selected = 0x0;
			func_0x026009b8(&this.selected,0);
			this.popOpen = false;
			this.popItem = 0x0;
			func_0x026009b8(&this.popItem,0);
			this.popBusy = false;
			return;
		}
		if (this.skinPreview != null) {
			Wardraft_CargoPlane_ArsenalMirrorPanel.Remember(this,this.skinPreview._Item_k__BackingField,method_00);
			if (this.skinPreview != null) {
				Wardraft_CargoPlane_MirrorSkinPreview.Hide(this.skinPreview);
				goto LAB_02c991ec;
			}
		}
		ThrowNullReferenceException();
	}

	private void EndTryOn(bool keepSkin)
	{
		bool bVar1;
		MethodInfo *method_00;
		Wardraft_CargoPlane_MirrorSkinPreview_o *x;

		if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Cosmetics_CosmeticPreview.Clear();
		x = this.skinPreview;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if ((bVar1) && (!keepSkin)) {
			if (this.skinPreview != null) {
				Wardraft_CargoPlane_ArsenalMirrorPanel.Remember(this,this.skinPreview._Item_k__BackingField,method_00);
				if (this.skinPreview != null) {
					Wardraft_CargoPlane_MirrorSkinPreview.Hide(this.skinPreview);
					goto LAB_02c991ec;
				}
			}
			ThrowNullReferenceException();
		}
		LAB_02c991ec:
		this.selected = 0x0;
		func_0x026009b8(&this.selected,0);
		this.popOpen = false;
		this.popItem = 0x0;
		func_0x026009b8(&this.popItem,0);
		this.popBusy = false;
		return;
	}

	private void Remember(ArsenalItemDefinition it)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Arsenal_ArsenalItemDefinition_o **ppWVar4;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(it,null);
		if (bVar3) {
			return;
		}
		if (it.category == 7) {
			ppWVar4 = &this.lastKnifeSkin;
			this.lastKnifeSkin = it;
		}
		else {
			if (it.category != 4) {
				return;
			}
			ppWVar4 = &this.lastGunSkin;
			this.lastGunSkin = it;
		}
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

	private ArsenalCategory TabCategory()
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		MethodInfo *extraout_x1;
		Wardraft_Arsenal_ArsenalCategory_array *pWVar5;
		Wardraft_Arsenal_ArsenalCategory_array_array *pWVar6;

		if (this.view == 0) {
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo,method);
			}
			pWVar6 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubCats;
			if (pWVar6 != null) {
				uVar2 = (uint)pWVar6.Length;
				uVar3 = this.sub;
				uVar4 = uVar2 - 1;
				if ((int)uVar3 <= (int)uVar4) {
					uVar4 = uVar3;
				}
				uVar1 = 0;
				if (-1 < (int)uVar3) {
					uVar1 = uVar4;
				}
				if (uVar1 < uVar2) {
					pWVar5 = pWVar6[(int)uVar1];
					if (pWVar5 == null) goto LAB_02c993e4;
					if ((int)pWVar5.Length != 0) goto LAB_02c993cc;
				}
		LAB_02c993e8:
				ThrowIndexOutOfRangeException();
			}
		}
		else {
			if (this.view != 1) {
				return 6;
			}
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo,method);
			}
			pWVar5 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubCats;
			if (pWVar5 != null) {
				uVar2 = (uint)pWVar5.Length;
				uVar3 = this.sub;
				uVar4 = uVar2 - 1;
				if ((int)uVar3 <= (int)uVar4) {
					uVar4 = uVar3;
				}
				uVar1 = 0;
				if (-1 < (int)uVar3) {
					uVar1 = uVar4;
				}
				if (uVar1 < uVar2) {
					pWVar5 = (pWVar5.m_Items + (long)(int)uVar1 + -8);
		LAB_02c993cc:
					return pWVar5[0];
				}
				goto LAB_02c993e8;
			}
		}
		LAB_02c993e4:
		ThrowNullReferenceException();
	}

	private bool ShowsSkins()
	{
		int iVar1;

		iVar1 = Wardraft_CargoPlane_ArsenalMirrorPanel.TabCategory(this,method);
		return iVar1 == 4 || iVar1 == 7;
	}

	private void SyncSkinPreviewToTab()
	{
		System_String_o **ppSVar1;
		bool bVar2;
		int iVar3;
		System_String_o *pSVar4;
		UnityEngine_Object_o *pUVar5;
		Il2CppObject *pIVar6;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar7;
		Wardraft_CargoPlane_MirrorSkinPreview_Copy_o *value;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Arsenal_ArsenalItemDefinition_o *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar8;
		Wardraft_Arsenal_ArsenalItemDefinition_o **ppWVar9;
		System_Collections_Generic_List_ArsenalItemDefinition__o *__this_00;
		Wardraft_CargoPlane_MirrorSkinPreview_o *pWVar10;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar11;
		UnityEngine_GameObject_o **ppUVar12;
		int iVar13;
		UnityEngine_Object_o *y;
		float fVar14;

		pWVar10 = this.skinPreview;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar10,null);
		if (bVar2) {
			return;
		}
		iVar3 = Wardraft_CargoPlane_ArsenalMirrorPanel.TabCategory(this,method_00);
		if (this.skinPreview == null) goto LAB_02c99818;
		bVar2 = Wardraft_CargoPlane_MirrorSkinPreview.get_Showing(this.skinPreview);
		if (bVar2) {
			if (this.skinPreview == null) goto LAB_02c99818;
			pWVar11 = this.skinPreview._Item_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar8 = 0x0;
			bVar2 = UnityEngine_Object.op_Equality(pWVar11,null);
			pWVar10 = this.skinPreview;
			if (bVar2) {
				if (pWVar10 == null) goto LAB_02c99818;
			}
			else {
				if ((pWVar10 == null) || (pWVar10._Item_k__BackingField == null)) goto LAB_02c99818;
				if (pWVar10._Item_k__BackingField.category == iVar3) goto LAB_02c99530;
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.Remember(this,pWVar10._Item_k__BackingField,pMVar8);
			if (this.skinPreview == null) goto LAB_02c99818;
			Wardraft_CargoPlane_MirrorSkinPreview.Hide(this.skinPreview);
		}
		LAB_02c99530:
		if (iVar3 == 4) {
			ppWVar9 = &this.lastGunSkin;
		LAB_02c9954c:
			pWVar11 = *ppWVar9;
		}
		else {
			if (iVar3 == 7) {
				ppWVar9 = &this.lastKnifeSkin;
				goto LAB_02c9954c;
			}
			pWVar11 = 0x0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar11,null);
		if (bVar2) {
			if (iVar3 == 4) {
				pSVar4 = 0x0;
			}
			else {
				if (iVar3 != 7) goto LAB_02c997a0;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar4 = Wardraft_Arsenal_ArsenalStore.EquippedId(7);
			}
			__this_00 = this.shown;
			if (__this_00 != null) {
				iVar13 = 0;
				do {
					if (__this_00._size <= iVar13) {
		LAB_02c996c0:
						iVar13 = 0;
						goto LAB_02c996c4;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar11,null);
					__this_00 = this.shown;
					if (!bVar2) {
						if (__this_00 != null) goto LAB_02c996c0;
						break;
					}
					if (__this_00 == null) break;
					pUVar5 =  System_Collections_Generic_List<object>.get_Item(__this_00,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
					if (bVar2) {
						if ((this.shown == null) || (pIVar6 = System_Collections_Generic_List<object>.get_Item(this.shown,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar6 == null)) break;
						if (*(int *)&pIVar6[2].monitor == iVar3) {
							if ((this.shown == null) || (pIVar6 = System_Collections_Generic_List<object>.get_Item(this.shown, iVar13, Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar6 == null)) break;
							bVar2 = System_String.op_Equality(pIVar6[1].monitor,pSVar4);
							if (bVar2) {
								if (this.shown == null) break;
								pWVar11 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar13, Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
							}
						}
					}
					__this_00 = this.shown;
					iVar13 = iVar13 + 1;
					if (__this_00 == null) break;
				} while( true );
			}
		}
		else {
		LAB_02c997a0:
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar11,null);
			if (!bVar2) {
				return;
			}
			if (this.skinPreview != null) {
				bVar2 = Wardraft_CargoPlane_MirrorSkinPreview.get_Showing(this.skinPreview);
				if (bVar2) {
					return;
				}
				pWVar10 = this.skinPreview;
				if (pWVar10 != null) {
					pMVar8 = 0x0;
					pWVar7 = pWVar11;
					bVar2 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(pWVar11,pWVar7);
					if (!bVar2) {
						return;
					}
					Wardraft_CargoPlane_MirrorSkinPreview.EnsureLights(pWVar10,method_01);
					Wardraft_CargoPlane_MirrorSkinPreview.SetLights(pWVar10,true,pMVar8);
					if (pWVar11 != null) {
						ppSVar1 = &"Knife";
						if (pWVar11.category != 7) {
							ppSVar1 = &pWVar11.gunKey;
						}
						if (pWVar10.copies != null) {
							pSVar4 = *ppSVar1;
							pMVar8 = Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_TryGetValue__;
							System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pWVar10.copies, pSVar4,(Il2CppObject **)&stack0xffffffffffffffc8,  Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_TryGetValue__);
							value = Wardraft_CargoPlane_MirrorSkinPreview.Make(pWVar10,pSVar4,pWVar11.category == 7,pMVar8);
							if (value == null) {
								return;
							}
							if (pWVar10.copies != null) {
								System_Collections_Generic_Dictionary<object,_object>.set_Item(pWVar10.copies, pSVar4,value,  Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_set_Item__);
								pWVar10.shownCopy = value;
								func_0x026009b8();
								ppUVar12 = &pWVar10.shown;
								pUVar5 = *ppUVar12;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
								if (bVar2) {
									if (value == null) goto LAB_02cb1a1c;
									pUVar5 = *ppUVar12;
									y = value.go;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(pUVar5,y);
									if (bVar2) {
										if (*ppUVar12 == null) goto LAB_02cb1a1c;
										UnityEngine_GameObject.SetActive(*ppUVar12,false);
									}
								}
								if (((value != null) && (value.skin != null)) && (Wardraft_Cosmetics_ItemSkin.SetSkin(value.skin,pWVar11.id), value != null)) {
									*ppUVar12 = value.go;
									func_0x026009b8(ppUVar12);
									if (*ppUVar12 != null) {
										bVar2 = UnityEngine_GameObject.get_activeSelf(*ppUVar12);
										if (!bVar2) {
											if (*ppUVar12 == null) goto LAB_02cb1a1c;
											UnityEngine_GameObject.SetActive(*ppUVar12,true);
											fVar14 = UnityEngine_Time.get_unscaledTime();
											pWVar10.shownAt = fVar14;
											pWVar10.angle = -35.0;
										}
										pWVar10._Item_k__BackingField = pWVar11;
										func_0x026009b8(&pWVar10._Item_k__BackingField,pWVar11);
										UnityEngine_Behaviour.set_enabled(pWVar10,true);
										Wardraft_CargoPlane_MirrorSkinPreview.Place(pWVar10,0.0,method_02);
										return;
									}
								}
							}
						}
					}
		LAB_02cb1a1c:
					ThrowNullReferenceException();
				}
			}
		}
		LAB_02c99818:
		ThrowNullReferenceException();
		while( true ) {
			pUVar5 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if (bVar2) {
				if ((this.shown == null) || (pIVar6 = System_Collections_Generic_List<object>.get_Item(this.shown,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar6 == null)) break;
				if (*(int *)&pIVar6[2].monitor == iVar3) {
					if (this.shown == null) break;
					pWVar7 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					bVar2 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(pWVar7);
					if (bVar2) {
						if (this.shown == null) break;
						pWVar11 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					}
				}
			}
			__this_00 = this.shown;
			iVar13 = iVar13 + 1;
			if (__this_00 == null) break;
		LAB_02c996c4:
			if (__this_00._size <= iVar13) goto LAB_02c997a0;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar11,null);
			if (!bVar2) goto LAB_02c997a0;
			if (this.shown == null) break;
		}
		goto LAB_02c99818;
	}

	private void ResetDrags()
	{
		bool bVar1;
		bool bVar2;
		ulonglong uVar3;
		System_Boolean_array *pSVar4;
		ulong uVar5;
		System_Boolean_array *pSVar6;
		System_Single_array *pSVar7;

		pSVar4 = this.held;
		if (pSVar4 != null) {
			uVar3 = pSVar4.Length;
			uVar5 = 0;
			bVar1 = true;
			do {
				if ((uint)uVar3 <= uVar5) {
		LAB_02c97c6c:
					ThrowIndexOutOfRangeException();
				}
				pSVar4[uVar5] = false;
				pSVar6 = this.dragging;
				if (pSVar6 == null) break;
				if ((uint)pSVar6.Length <= uVar5) goto LAB_02c97c6c;
				pSVar6[uVar5] = false;
				pSVar7 = this.moved;
				if (pSVar7 == null) break;
				if ((uint)pSVar7.Length <= uVar5) goto LAB_02c97c6c;
				pSVar7[uVar5] = 0.0;
				uVar5 = 1;
				bVar2 = !bVar1;
				bVar1 = false;
				if (bVar2) {
					this.pendingTile = -1;
					this.pendingHand = -1;
					return;
				}
			} while( true );
		}
		ThrowNullReferenceException();
	}

	private void Start()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo,method);
		UnityEngine_MaterialPropertyBlock.ctor(__this_00);
		this.mpb = __this_00;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)&this.mpb >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)&this.mpb >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void OnDestroy()
	{
		bool bVar1;
		System_Action_o *__this_00;
		long *plVar2;
		long lVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		ulong uVar5;
		UnityEngine_Object_o *x;
		Wardraft_Match_LaserPointer_o *x_00;
		UnityEngine_Material_o *pUVar6;
		UnityEngine_Mesh_o *pUVar7;
		ulong uVar8;

		__this_00 = func_0x02600c80(System_Action_TypeInfo,method);
		System_Action.ctor(__this_00,this, (longlong)Method_Wardraft_CargoPlane_ArsenalMirrorPanel_OnStoreChanged__);
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Arsenal_ArsenalStore.remove_Changed(__this_00);
		if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Cosmetics_CosmeticPreview.Clear();
		if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x_00 = Wardraft_Match_LaserPointer._Shared_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar1) {
			if ((x_00 == null) || (x_00.Panels == null)) goto LAB_02c9be48;
			System_Collections_Generic_List<object>.Remove(x_00.Panels,this, Method_System_Collections_Generic_List<ILaserPanel>_Remove__);
		}
		plVar2 = (long *)func_0x02600adc(UnityEngine_Object___TypeInfo,0xe);
		if (plVar2 == (long *)0x0) goto LAB_02c9be48;
		pUVar6 = this.ownedUiMat;
		if ((pUVar6 != null) && (lVar3 = func_0x02600b70(pUVar6,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) {
		LAB_02c9be3c:
			uVar4 = func_0x02600cac();
			FUN_02600b5c(uVar4,0);
		}
		if ((int)plVar2[3] != 0) {
			plVar2[4] = (long)pUVar6;
			func_0x026009b8(plVar2 + 4,pUVar6);
			pUVar6 = this.textMat;
			if ((pUVar6 != null) && (lVar3 = func_0x02600b70(pUVar6,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) goto LAB_02c9be3c;
			if (1 < *(uint *)(plVar2 + 3)) {
				plVar2[5] = (long)pUVar6;
				func_0x026009b8(plVar2 + 5,pUVar6);
				pUVar6 = this.listTextMat;
				if ((pUVar6 != null) && (lVar3 = func_0x02600b70(pUVar6,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) goto LAB_02c9be3c;
				if (2 < *(uint *)(plVar2 + 3)) {
					plVar2[6] = (long)pUVar6;
					func_0x026009b8(plVar2 + 6,pUVar6);
					pUVar6 = this.listMat;
					if ((pUVar6 != null) && (lVar3 = func_0x02600b70(pUVar6,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) goto LAB_02c9be3c;
					if (3 < *(uint *)(plVar2 + 3)) {
						plVar2[7] = (long)pUVar6;
						func_0x026009b8(plVar2 + 7,pUVar6);
						pUVar6 = this.thumbMat;
						if ((pUVar6 != null) && (lVar3 = func_0x02600b70(pUVar6,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) goto LAB_02c9be3c;
						if (4 < *(uint *)(plVar2 + 3)) {
							plVar2[8] = (long)pUVar6;
							func_0x026009b8(plVar2 + 8,pUVar6);
							pUVar6 = this.popThumbMat;
							if ((pUVar6 != null) && (lVar3 = func_0x02600b70(pUVar6,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) goto LAB_02c9be3c;
							if (5 < *(uint *)(plVar2 + 3)) {
								plVar2[9] = (long)pUVar6;
								func_0x026009b8(plVar2 + 9,pUVar6);
								if (this.main == null) {
		LAB_02c9be48:
									ThrowNullReferenceException();
								}
								pUVar7 = this.main.mesh;
								if ((pUVar7 != null) && (lVar3 = func_0x02600b70(pUVar7,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) goto LAB_02c9be3c;
								if (*(uint *)(plVar2 + 3) < 7) goto LAB_02c9be38;
								plVar2[10] = (long)pUVar7;
								func_0x026009b8(plVar2 + 10,pUVar7);
								if (this.list == null) goto LAB_02c9be48;
								pUVar7 = this.list.mesh;
								if ((pUVar7 != null) && (lVar3 = func_0x02600b70(pUVar7,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) goto LAB_02c9be3c;
								if (7 < *(uint *)(plVar2 + 3)) {
									plVar2[0xb] = (long)pUVar7;
									func_0x026009b8(plVar2 + 0xb,pUVar7);
									pUVar7 = this.thumbMesh;
									if ((pUVar7 != null) && (lVar3 = func_0x02600b70(pUVar7,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) goto LAB_02c9be3c;
									if (8 < *(uint *)(plVar2 + 3)) {
										plVar2[0xc] = (long)pUVar7;
										func_0x026009b8(plVar2 + 0xc,pUVar7);
										pUVar7 = this.popThumbMesh;
										if ((pUVar7 != null) && (lVar3 = func_0x02600b70(pUVar7,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) goto LAB_02c9be3c;
										if (9 < *(uint *)(plVar2 + 3)) {
											plVar2[0xd] = (long)pUVar7;
											func_0x026009b8(plVar2 + 0xd,pUVar7);
											pUVar6 = this.coinMat;
											if ((pUVar6 != null) && (lVar3 = func_0x02600b70(pUVar6,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) goto LAB_02c9be3c;
											if (10 < *(uint *)(plVar2 + 3)) {
												plVar2[0xe] = (long)pUVar6;
												func_0x026009b8(plVar2 + 0xe,pUVar6);
												pUVar6 = this.coinListMat;
												if ((pUVar6 != null) && (lVar3 = func_0x02600b70(pUVar6,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) goto LAB_02c9be3c;
												if (0xb < *(uint *)(plVar2 + 3)) {
													plVar2[0xf] = (long)pUVar6;
													func_0x026009b8(plVar2 + 0xf,pUVar6);
													pUVar7 = this.coinMesh;
													if ((pUVar7 != null) && (lVar3 = func_0x02600b70(pUVar7,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) goto LAB_02c9be3c;
													if (0xc < *(uint *)(plVar2 + 3)) {
														plVar2[0x10] = (long)pUVar7;
														func_0x026009b8(plVar2 + 0x10,pUVar7);
														pUVar7 = this.coinListMesh;
														if ((pUVar7 != null) && (lVar3 = func_0x02600b70(pUVar7,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) goto LAB_02c9be3c;
														if (0xd < *(uint *)(plVar2 + 3)) {
															plVar2[0x11] = (long)pUVar7;
															func_0x026009b8(plVar2 + 0x11,pUVar7);
															if (0 < (int)plVar2[3]) {
																uVar8 = 0;
																uVar5 = plVar2[3] & 0xffffffff;
																do {
																	if (uVar5 <= uVar8) goto LAB_02c9be38;
																	x = plVar2[uVar8 + 4];
																	if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	bVar1 = UnityEngine_Object.op_Inequality(x,null);
																	if (bVar1) {
																		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		UnityEngine_Object.Destroy(x);
																	}
																	uVar5 = (ulong)*(uint *)(plVar2 + 3);
																	uVar8 = uVar8 + 1;
																} while ((long)uVar8 < (long)(int)*(uint *)(plVar2 + 3));
															}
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
		LAB_02c9be38:
		ThrowIndexOutOfRangeException();
	}

	private void OnDisable()
	{
		int iVar1;
		MethodInfo *in_x2;
		System_Action_bool__o *pSVar2;

		Wardraft_CargoPlane_ArsenalMirrorPanel.EndTryOn(this,false,in_x2);
		if (this.built != false) {
			iVar1 = this._Current_k__BackingField;
			this._Current_k__BackingField = 0;
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetLive(this,false,in_x2);
			if (iVar1 - 1U < 2) {
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 = Wardraft_CargoPlane_ArsenalMirrorPanel.ShownChanged;
				if (pSVar2 != null) {
					(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,0,pSVar2.method);
				}
			}
		}
		return;
	}

	private void OnStoreChanged()
	{
		this.shownCredits = -0x80000000;
		return;
	}

	private void Build()
	{
		UnityEngine_Material_o **ppUVar1;
		long lVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		float fVar5;
		Wardraft_CargoPlane_ArsenalMirrorPanel_c *__this_00;
		bool bVar6;
		UnityEngine_Object_o *pUVar7;
		UnityEngine_Shader_o *value;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Mesh_o *pUVar9;
		UnityEngine_MeshRenderer_o *pUVar10;
		Wardraft_Arsenal_ArsenalCatalog_o *x;
		UnityEngine_Texture_o *value_00;
		Wardraft_CargoPlane_ArsenalMirrorPanel_o *pWVar11;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar12;
		TMPro_TextMeshPro_o *pTVar13;
		System_String_o *pSVar14;
		UnityEngine_Vector3_array *value_01;
		UnityEngine_Vector2_array *value_02;
		UnityEngine_GameObject_o *pUVar15;
		Wardraft_CargoPlane_MirrorSkinPreview_o *pWVar16;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		uint uVar17;
		MethodInfo *in_x3;
		MethodInfo *pMVar18;
		MethodInfo *in_x5;
		int iVar19;
		System_Int32_array *pSVar20;
		System_String_array *pSVar21;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar22;
		Wardraft_CargoPlane_ArsenalMirrorPanel_StaticFields *pWVar23;
		UnityEngine_Object_o *pUVar24;
		TMPro_TMP_FontAsset_o *x_00;
		UnityEngine_Material_o *pUVar25;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar26;
		UnityEngine_Mesh_o **ppUVar27;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o **ppWVar28;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o **ppWVar29;
		TMPro_TextMeshPro_o **ppTVar30;
		float fVar31;
		UnityEngine_Vector2_o UVar32;
		float fVar33;
		UnityEngine_Vector3_o value_03;
		UnityEngine_Vector3_o value_04;
		UnityEngine_Vector2_o pos;
		UnityEngine_Vector2_o pos_00;
		UnityEngine_Vector2_o pos_01;
		UnityEngine_Vector2_o pos_02;
		UnityEngine_Vector2_o pos_03;
		UnityEngine_Vector2_o pos_04;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		undefined8 uStack_58;

		uStack_58 = 0;
		pUVar24 = this.uiMaterial;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar6 = UnityEngine_Object.op_Equality(pUVar24,null);
		if (bVar6) {
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.LogWarning("[Arsenal] mirror hologram not wired (run the plane builder).");
			return;
		}
		x_00 = this.font;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar6 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar6) {
			if (this.font == null) goto LAB_02c9b8d8;
			pUVar25 = this.font.material;
			pUVar24 = func_0x02600c80(UnityEngine_Material_TypeInfo);
			UnityEngine_Material.ctor(pUVar24,pUVar25);
			if (pUVar24 == null) goto LAB_02c9b8d8;
			UnityEngine_Object.set_name(pUVar24,"ArsenalMirrorText");
			this.textMat = pUVar24;
			func_0x026009b8(&this.textMat,pUVar24);
			if (this.textMat == null) goto LAB_02c9b8d8;
			UnityEngine_Material.set_renderQueue(this.textMat,0xbc2);
			pUVar24 =  UnityEngine_Resources.Load<object>("UI/HoloTextClip", Method_UnityEngine_Resources_Load<Material>__);
			if (this.font == null) goto LAB_02c9b8d8;
			pUVar25 = this.font.material;
			pUVar7 = func_0x02600c80(UnityEngine_Material_TypeInfo);
			UnityEngine_Material.ctor(pUVar7,pUVar25);
			if (pUVar7 == null) goto LAB_02c9b8d8;
			UnityEngine_Object.set_name(pUVar7,"ArsenalMirrorListText");
			ppUVar1 = &this.listTextMat;
			this.listTextMat = pUVar7;
			func_0x026009b8(ppUVar1,pUVar7);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar24,null);
			if (bVar6) {
				if (pUVar24 == null) goto LAB_02c9b8d8;
				pUVar25 = *ppUVar1;
				value = UnityEngine_Material.get_shader(pUVar24);
				if (pUVar25 == null) goto LAB_02c9b8d8;
				UnityEngine_Material.set_shader(pUVar25,value);
				pUVar25 = *ppUVar1;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar25 == null) goto LAB_02c9b8d8;
				UnityEngine_Material.SetFloat(pUVar25,Wardraft_CargoPlane_ArsenalMirrorPanel.ClipOnId, 1.0);
			}
			else {
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.LogWarning("[Arsenal] Resources/UI/HoloTextClip missing: list texts are not clipped");
			}
			if (*ppUVar1 == null) goto LAB_02c9b8d8;
			UnityEngine_Material.set_renderQueue(*ppUVar1,0xbc2);
		}
		pUVar8 = UnityEngine_Component.get_transform(this);
		pUVar8 = Wardraft_CargoPlane_ArsenalMirrorPanel.Child(this,pUVar8,"Content",in_x3);
		this.content = pUVar8;
		func_0x026009b8(&this.content,pUVar8);
		pWVar26 = this.main;
		pUVar24 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
		UnityEngine_Mesh.ctor(pUVar24);
		if ((pUVar24 != null) && (UnityEngine_Object.set_name(pUVar24,"ArsenalMirrorUi"), pWVar26 != null)) {
			ppUVar27 = &pWVar26.mesh;
			*ppUVar27 = pUVar24;
			func_0x026009b8(ppUVar27,pUVar24);
			if ((this.main != null) && (pUVar9 = this.main.mesh, pUVar9 != null)) {
				UnityEngine_Mesh.MarkDynamic(pUVar9);
				pUVar25 = this.uiMaterial;
				pUVar24 = func_0x02600c80(UnityEngine_Material_TypeInfo);
				UnityEngine_Material.ctor(pUVar24,pUVar25);
				if (pUVar24 != null) {
					UnityEngine_Object.set_name(pUVar24,"ArsenalMirrorUi");
					UnityEngine_Material.set_renderQueue(pUVar24,0xbb9);
					if (this.main != null) {
						pUVar9 = this.main.mesh;
						pUVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Part(this,this.content,"Ui",pUVar9, pUVar24,in_x5);
						this.contentR = pUVar10;
						func_0x026009b8(&this.contentR);
						this.ownedUiMat = pUVar24;
						func_0x026009b8(&this.ownedUiMat,pUVar24);
						pUVar8 = Wardraft_CargoPlane_ArsenalMirrorPanel.Child(this,this.content,"List",pUVar9);
						this.scrollRoot = pUVar8;
						func_0x026009b8(&this.scrollRoot);
						pUVar25 = this.uiMaterial;
						pUVar24 = func_0x02600c80(UnityEngine_Material_TypeInfo);
						UnityEngine_Material.ctor(pUVar24,pUVar25);
						if (pUVar24 != null) {
							UnityEngine_Object.set_name(pUVar24,"ArsenalMirrorListUi");
							this.listMat = pUVar24;
							func_0x026009b8(&this.listMat,pUVar24);
							if (this.listMat != null) {
								UnityEngine_Material.set_renderQueue(this.listMat,0xbba);
								pUVar25 = this.listMat;
								if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (pUVar25 != null) {
									UnityEngine_Material.SetFloat(pUVar25,Wardraft_CargoPlane_ArsenalMirrorPanel. ClipOnId,1.0);
									pWVar26 = this.list;
									pUVar24 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
									UnityEngine_Mesh.ctor(pUVar24);
									if ((pUVar24 != null) && (UnityEngine_Object.set_name(pUVar24,"ArsenalMirrorList"), pWVar26 != null)) {
										ppUVar27 = &pWVar26.mesh;
										*ppUVar27 = pUVar24;
										func_0x026009b8(ppUVar27,pUVar24);
										if ((this.list != null) && (pUVar9 = this.list.mesh, pUVar9 != null)) {
											UnityEngine_Mesh.MarkDynamic(pUVar9);
											if (this.list != null) {
												pUVar25 = this.listMat;
												pUVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Part(this,this.scrollRoot,"Tiles", this.list.mesh,pUVar25,in_x5);
												this.listR = pUVar10;
												func_0x026009b8(&this.listR);
												x = Wardraft_Arsenal_ArsenalCatalog.Get();
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Object_TypeInfo);
												}
												bVar6 = UnityEngine_Object.op_Inequality(x,null);
												if (bVar6) {
													if (x == null) goto LAB_02c9b8d8;
													pUVar24 = x.thumbMaterial;
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar6 = UnityEngine_Object.op_Inequality(pUVar24,null);
													if (bVar6) {
														pUVar25 = x.thumbMaterial;
														pUVar24 =  func_0x02600c80(UnityEngine_Material_TypeInfo);
														UnityEngine_Material.ctor(pUVar24,pUVar25);
														if (pUVar24 == null) goto LAB_02c9b8d8;
														UnityEngine_Object.set_name(pUVar24,"ArsenalMirrorThumbs");
														ppUVar1 = &this.thumbMat;
														this.thumbMat = pUVar24;
														func_0x026009b8(ppUVar1,pUVar24);
														if (this.thumbMat == null) goto LAB_02c9b8d8;
														UnityEngine_Material.set_renderQueue(this.thumbMat,0xbbb);
														pUVar25 = *ppUVar1;
														if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														if (pUVar25 == null) goto LAB_02c9b8d8;
														UnityEngine_Material.SetFloat(pUVar25,Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo. static_fields.ClipOnId,1.0);
														if (*ppUVar1 == null) goto LAB_02c9b8d8;
														UnityEngine_Material.SetFloat(*ppUVar1,"_UseVColor",1.0);
														pUVar24 =  func_0x02600c80(UnityEngine_Mesh_TypeInfo);
														UnityEngine_Mesh.ctor(pUVar24);
														if (pUVar24 == null) goto LAB_02c9b8d8;
														UnityEngine_Object.set_name(pUVar24,"ArsenalMirrorThumbs");
														this.thumbMesh = pUVar24;
														func_0x026009b8(&this.thumbMesh,pUVar24);
														if (this.thumbMesh == null) goto LAB_02c9b8d8;
														UnityEngine_Mesh.MarkDynamic(this.thumbMesh);
														pUVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Part(this,this.scrollRoot,"Thumbs", this.thumbMesh,this.thumbMat,in_x5);
														this.thumbR = pUVar10;
														func_0x026009b8(&this.thumbR);
														pUVar25 = x.thumbMaterial;
														pUVar24 =  func_0x02600c80(UnityEngine_Material_TypeInfo);
														UnityEngine_Material.ctor(pUVar24,pUVar25);
														if (pUVar24 == null) goto LAB_02c9b8d8;
														UnityEngine_Object.set_name(pUVar24,"ArsenalMirrorPopThumb");
														this.popThumbMat = pUVar24;
														func_0x026009b8(&this.popThumbMat,pUVar24);
														if (this.popThumbMat == null) goto LAB_02c9b8d8;
														UnityEngine_Material.set_renderQueue(this.popThumbMat,0xbbe);
														pUVar25 = this.popThumbMat;
														if (pUVar25 == null) goto LAB_02c9b8d8;
														UnityEngine_Material.SetFloat(pUVar25,Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo. static_fields.ClipOnId,0.0);
														pUVar24 =  func_0x02600c80(UnityEngine_Mesh_TypeInfo);
														UnityEngine_Mesh.ctor(pUVar24);
														if (pUVar24 == null) goto LAB_02c9b8d8;
														UnityEngine_Object.set_name(pUVar24,"ArsenalMirrorPopThumb");
														this.popThumbMesh = pUVar24;
														func_0x026009b8(&this.popThumbMesh,pUVar24);
														pUVar25 = this.popThumbMat;
														pUVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Part(this,this.content,"PopThumb", this.popThumbMesh,pUVar25,in_x5);
														this.popThumbR = pUVar10;
														func_0x026009b8(&this.popThumbR);
														if (this.popThumbR == null) goto LAB_02c9b8d8;
														UnityEngine_Renderer.set_enabled(this.popThumbR,false);
													}
												}
												value_00 =  UnityEngine_Resources.Load<object>("UI/DraftsCoin",  Method_UnityEngine_Resources_Load<Texture2D>__);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Object_TypeInfo);
												}
												bVar6 = UnityEngine_Object.op_Inequality(value_00, 0x0);
												pWVar11 = (ulong)bVar6;
												if (bVar6) {
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar6 = UnityEngine_Object.op_Inequality(x,null);
													pWVar11 = (ulong)bVar6;
													if (bVar6) {
														if (x == null) goto LAB_02c9b8d8;
														pUVar24 = x.thumbMaterial;
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar6 = UnityEngine_Object.op_Inequality(pUVar24,null);
														pWVar11 = (ulong)bVar6;
														if (bVar6) {
															pUVar25 = x.thumbMaterial;
															pUVar24 =  func_0x02600c80(UnityEngine_Material_TypeInfo);
															UnityEngine_Material.ctor(pUVar24,pUVar25);
															if (pUVar24 == null) goto LAB_02c9b8d8;
															UnityEngine_Object.set_name(pUVar24,"ArsenalMirrorCoin");
															UnityEngine_Material.set_mainTexture(pUVar24,value_00);
															this.coinMat = pUVar24;
															func_0x026009b8(&this.coinMat,pUVar24);
															if (this.coinMat == null) goto LAB_02c9b8d8;
															UnityEngine_Material.set_renderQueue(this.coinMat,0xbbf);
															pUVar25 = this.coinMat;
															if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															if (pUVar25 == null) goto LAB_02c9b8d8;
															UnityEngine_Material.SetFloat(pUVar25,Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo. static_fields.ClipOnId,0.0);
															pUVar24 =  func_0x02600c80(UnityEngine_Mesh_TypeInfo);
															UnityEngine_Mesh.ctor(pUVar24);
															if (pUVar24 == null) goto LAB_02c9b8d8;
															UnityEngine_Object.set_name(pUVar24,"ArsenalMirrorCoins");
															this.coinMesh = pUVar24;
															func_0x026009b8(&this.coinMesh,pUVar24);
															if (this.coinMesh == null) goto LAB_02c9b8d8;
															UnityEngine_Mesh.MarkDynamic(this.coinMesh);
															pUVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Part(this,this.content,"Coins", this.coinMesh,this.coinMat,in_x5);
															this.coinR = pUVar10;
															func_0x026009b8(&this.coinR);
															pUVar25 = x.thumbMaterial;
															pUVar24 =  func_0x02600c80(UnityEngine_Material_TypeInfo);
															UnityEngine_Material.ctor(pUVar24,pUVar25);
															if (pUVar24 == null) goto LAB_02c9b8d8;
															UnityEngine_Object.set_name(pUVar24,"ArsenalMirrorListCoin");
															UnityEngine_Material.set_mainTexture(pUVar24,value_00);
															this.coinListMat = pUVar24;
															func_0x026009b8(&this.coinListMat,pUVar24);
															if (this.coinListMat == null) goto LAB_02c9b8d8;
															UnityEngine_Material.set_renderQueue(this.coinListMat,0xbbc);
															pUVar25 = this.coinListMat;
															if (pUVar25 == null) goto LAB_02c9b8d8;
															UnityEngine_Material.SetFloat(pUVar25,Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo. static_fields.ClipOnId,1.0);
															pUVar24 =  func_0x02600c80(UnityEngine_Mesh_TypeInfo);
															UnityEngine_Mesh.ctor(pUVar24);
															if (pUVar24 == null) goto LAB_02c9b8d8;
															UnityEngine_Object.set_name(pUVar24,"ArsenalMirrorListCoins");
															this.coinListMesh = pUVar24;
															func_0x026009b8(&this.coinListMesh,pUVar24);
															if (this.coinListMesh == null) goto LAB_02c9b8d8;
															UnityEngine_Mesh.MarkDynamic(this.coinListMesh);
															pUVar25 = this.coinListMat;
															pUVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Part(this,this.scrollRoot,"ListCoins", this.coinListMesh,pUVar25,in_x5);
															this.coinListR = pUVar10;
															pWVar11 =  func_0x026009b8(&this.coinListR);
														}
													}
												}
												pWVar26 = this.main;
												pWVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.NewEl(pWVar11,pWVar26,-1, UnityEngine_Vector2.zeroVector, (UnityEngine_Vector2_o)0x3f6b851f3f5c28f6,false, pUVar25);
												ppWVar28 = &this.backdrop;
												*ppWVar28 = pWVar12;
												pWVar11 =  func_0x026009b8(ppWVar28);
												pWVar12 = *ppWVar28;
												if (pWVar12 != null) {
													(pWVar12.last).r = 1;
													pWVar12.fill = 0.035;
													pWVar12.edge = 1.0;
													pWVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.NewEl(pWVar11,this.main,-1, (UnityEngine_Vector2_o)0x3ebe76c900000000, (UnityEngine_Vector2_o)0x3b449ba63f51eb85,false, pUVar25);
													ppWVar28 = &this.headerLine;
													*ppWVar28 = pWVar12;
													func_0x026009b8(ppWVar28,pWVar12);
													pWVar12 = *ppWVar28;
													if (pWVar12 != null) {
														pWVar12.fill = 0.4;
														pWVar12.edge = 0.6;
														pTVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,this.content,"DrafterHeader", (UnityEngine_Vector2_o)0x3ee1cac100000000, (UnityEngine_Vector2_o)0x3cc49ba63f4ccccd,0x202, this.dimTextColor,this.textMat,in_x5);
														this.drafterHeader = pTVar13;
														func_0x026009b8(&this.drafterHeader);
														if (this.drafterHeader != null) {
															TMPro_TMP_Text.SetText(this.drafterHeader, "CUSTOMIZE YOUR DRAFTER",true);
															pTVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,this.content,"Title", (UnityEngine_Vector2_o)0x3ece5604bd8f5c29, (UnityEngine_Vector2_o)0x3d23d70a3f2e147b,0x201, this.textColor,this.textMat,in_x5);
															this.title = pTVar13;
															func_0x026009b8(&this.title);
															pTVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,this.content,"Footer", (UnityEngine_Vector2_o)0xbedb22d100000000, (UnityEngine_Vector2_o)0x3cc49ba63f4ccccd,0x202, this.dimTextColor,this.textMat,in_x5);
															this.footer = pTVar13;
															func_0x026009b8(&this.footer);
															if (this.footer != null) {
																TMPro_TMP_Text.SetText(this.footer,"", true);
																pUVar25 = this.textMat;
																pTVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,this.content,"Message", (UnityEngine_Vector2_o)0x3ca3d70a00000000, (UnityEngine_Vector2_o)0x3d4ccccd3f3d70a4,0x202, this.textColor,pUVar25,in_x5);
																this.message = pTVar13;
																pWVar11 =  func_0x026009b8(&this.message);
																uStack_58 = uStack_58 & 0xffffffff;
																uVar17 = 0;
																do {
																	UVar32.x = (float)(int)uVar17 * 0.2775 + -0.2775;
																	UVar32.y = 0.318;
																	pWVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.NewEl(pWVar11,this.main,uVar17,UVar32, (UnityEngine_Vector2_o)0x3d9374bc3e8a3d71,true, pUVar25);
																	if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2). cctor_finished == 0) {
																		func_0x02600b6c(Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo);
																	}
																	pSVar20 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo. static_fields.TabIcons;
																	if (pSVar20 == null) goto LAB_02c9b8d8;
																	if ((uint)pSVar20.Length <= uStack_58._4_4_) goto LAB_02c9b8dc;
																	if (pWVar12 == null) goto LAB_02c9b8d8;
																	pWVar12.cell = pSVar20[(int)uStack_58._4_4_];
																	(pWVar12.iconSize).x = 0.036;
																	(pWVar12.iconSize).y = 0.036;
																	(pWVar12.iconPos).x = -0.105;
																	(pWVar12.iconPos).y = 0.0;
																	pUVar8 = this.content;
																	pSVar14 = System_Int32.ToString((int)&uStack_58 + 4);
																	pSVar14 = System_String.Concat("Tab",pSVar14);
																	pUVar25 = this.textMat;
																	pos.x = (pWVar12.pos).x + 0.022;
																	pos.y = (pWVar12.pos).y + 0.0;
																	pTVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,pUVar8,pSVar14,pos, (UnityEngine_Vector2_o)0x3cf5c28f3e428f5c,0x201,this.textColor,pUVar25,in_x5);
																	ppTVar30 = &pWVar12.label;
																	*ppTVar30 = pTVar13;
																	func_0x026009b8(ppTVar30);
																	pSVar21 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo. static_fields.TabNames;
																	if (pSVar21 == null) goto LAB_02c9b8d8;
																	if ((uint)pSVar21.Length <= uStack_58._4_4_) goto LAB_02c9b8dc;
																	if (*ppTVar30 == null) goto LAB_02c9b8d8;
																	TMPro_TMP_Text.SetText(*ppTVar30, pSVar21[(int)uStack_58._4_4_],true);
																	pWVar22 = this.tabs;
																	if (pWVar22 == null) goto LAB_02c9b8d8;
																	if ((uint)pWVar22.Length <= uStack_58._4_4_) goto LAB_02c9b8dc;
																	pWVar22[(int)uStack_58._4_4_] = pWVar12;
																	pWVar11 =  func_0x026009b8(pWVar22.m_Items + (int)uStack_58._4_4_, pWVar12);
																	uVar17 = uStack_58._4_4_ + 1;
																	uStack_58 = CONCAT44(uVar17,(uint)uStack_58);
																} while ((int)uVar17 < 3);
																uStack_58 = (ulong)uVar17 << 0x20;
																pWVar26 = this.main;
																iVar19 = 0;
																do {
																	pos_00.x = (float)iVar19 * 0.142 + -0.355;
																	pos_00.y = 0.248;
																	pWVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.NewEl(pWVar11,pWVar26,iVar19 + 0x1e,pos_00, (UnityEngine_Vector2_o)0x3d4ccccd3e0b4396,true, pUVar25);
																	pUVar8 = this.content;
																	pSVar14 = System_Int32.ToString((int)&uStack_58);
																	pSVar14 = System_String.Concat("Sub",pSVar14);
																	if (pWVar12 == null) goto LAB_02c9b8d8;
																	pUVar25 = this.textMat;
																	pTVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,pUVar8,pSVar14,pWVar12.pos, (UnityEngine_Vector2_o)0x3cb439583e000000,0x202,this.textColor,pUVar25,in_x5);
																	ppTVar30 = &pWVar12.label;
																	*ppTVar30 = pTVar13;
																	func_0x026009b8(ppTVar30);
																	pTVar13 = *ppTVar30;
																	if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2). cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	pSVar21 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo. static_fields.SubNames;
																	if (pSVar21 == null) goto LAB_02c9b8d8;
																	if ((uint)pSVar21.Length <= (uint)uStack_58) goto LAB_02c9b8dc;
																	if (pTVar13 == null) goto LAB_02c9b8d8;
																	TMPro_TMP_Text.SetText(pTVar13, pSVar21[(int)(uint)uStack_58],true);
																	pWVar22 = this.subs;
																	if (pWVar22 == null) goto LAB_02c9b8d8;
																	if ((uint)pWVar22.Length <= (uint)uStack_58) goto LAB_02c9b8dc;
																	pWVar22[(int)(uint)uStack_58] = pWVar12;
																	pWVar11 =  func_0x026009b8(pWVar22.m_Items + (int)(uint)uStack_58, pWVar12);
																	iVar19 = (uint)uStack_58 + 1;
																	uStack_58 = CONCAT44(uStack_58._4_4_,iVar19);
																	pWVar26 = this.main;
																} while (iVar19 < 6);
																pWVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.NewEl(pWVar11,pWVar26,-1, (UnityEngine_Vector2_o)0x3ecccccd, (UnityEngine_Vector2_o)0x3edc28f63ba3d70a,false, pUVar25);
																ppWVar28 = &this.barTrack;
																*ppWVar28 = pWVar12;
																func_0x026009b8(ppWVar28,pWVar12);
																pWVar12 = *ppWVar28;
																if (pWVar12 != null) {
																	pWVar12.fill = 0.05;
																	pWVar12.edge = 0.25;
																	if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2). cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	__this_00 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo;
																	pWVar23 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo. static_fields;
																	fVar31 = (pWVar23.BarTint).a;
																	fVar33 = (pWVar23.BarTint).r;
																	fVar5 = (pWVar23.BarTint).g;
																	(pWVar12.tint).b = (pWVar23.BarTint).b;
																	(pWVar12.tint).a = fVar31;
																	(pWVar12.tint).r = fVar33;
																	(pWVar12.tint).g = fVar5;
																	if (*ppWVar28 != null)
																	{
																		(*ppWVar28).tinted = true;
																		pWVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.NewEl( __this_00,this.main,-1, (UnityEngine_Vector2_o)0x3e28f5c33ecccccd, (UnityEngine_Vector2_o)0x3dcccccd3c23d70a, false,pUVar25);
																		ppWVar28 = &this.barThumb;
																		*ppWVar28 = pWVar12;
																		pWVar11 =  func_0x026009b8(ppWVar28,pWVar12);
																		pWVar12 = *ppWVar28;
																		if (pWVar12 != null)
																		{
																			pWVar12.fill = 0.55;
																			pWVar12.edge = 1.1;
																			pWVar23 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo. static_fields;
																			fVar31 = (pWVar23.BarTint).a;
																			fVar33 = (pWVar23.BarTint).r;
																			fVar5 = (pWVar23.BarTint).g;
																			(pWVar12.tint).b = (pWVar23.BarTint).b;
																			(pWVar12.tint).a = fVar31;
																			(pWVar12.tint).r = fVar33;
																			(pWVar12.tint).g = fVar5;
																			if (*ppWVar28 != null) {
																				(*ppWVar28).tinted = true;
																				pWVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.NewEl(pWVar11,this.main,-1, (UnityEngine_Vector2_o)0xbea147aebe59999a,(UnityEngine_Vector2_o) 0x3e051eb83ecf5c29,false, pUVar25);
																				ppWVar28 = &this.creditsEl;
																				*ppWVar28 = pWVar12;
																				func_0x026009b8(ppWVar28,pWVar12);
																				pWVar12 = *ppWVar28;
																				if (pWVar12 != null) {
																					pWVar12.cell = 5;
																					(pWVar12.iconPos).x = -0.15;
																					(pWVar12.iconPos).y = 0.0;
																					pWVar12 = *ppWVar28;
																					if (pWVar12 != null) {
																						(pWVar12.iconSize).x = 0.055;
																						(pWVar12.iconSize).y = 0.055;
																						pWVar12 = *ppWVar28;
																						if (pWVar12 != null) {
																							fVar31 = (pWVar12.pos).x;
																							fVar33 = (pWVar12.pos).y;
																							pWVar12.fill = 0.04;
																							pWVar12.edge = 0.5;
																							pos_01.y = fVar33 + 0.032;
																							pos_01.x = fVar31 + 0.035;
																							pTVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,this.content, "CreditsLabel",pos_01, (UnityEngine_Vector2_o) 0x3ce560423e8f5c29,0x201, this.dimTextColor, this.textMat,in_x5);
																							pWVar12.label = pTVar13;
																							func_0x026009b8(&pWVar12.label,pTVar13);
																							if ((this.creditsEl != null) && (pTVar13 = this.creditsEl.label, pTVar13 != null)) {
																								TMPro_TMP_Text.SetText(pTVar13, "DRAFTS",true);
																								pWVar12 = *ppWVar28;
																								if (pWVar12 != null) {
																									pUVar25 = this.textMat;
																									pos_02.x = (pWVar12.pos).x + 0.035;
																									pos_02.y = (pWVar12.pos).y + -0.018;
																									pTVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,this.content, "CreditsAmount",pos_02, (UnityEngine_Vector2_o) 0x3d6147ae3e8f5c29,0x201, this.textColor,pUVar25,in_x5);
																									this.creditsAmount = pTVar13;
																									pWVar11 = func_0x026009b8(&this.creditsAmount);
																									pWVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.NewEl(pWVar11,this.main,0x28, (UnityEngine_Vector2_o) 0xbea147ae3e59999a, (UnityEngine_Vector2_o) 0x3e051eb83ecf5c29,true, pUVar25);
																									ppWVar28 = &this.actionEl;
																									*ppWVar28 = pWVar12;
																									func_0x026009b8(ppWVar28,pWVar12);
																									pWVar12 = *ppWVar28;
																									if (pWVar12 !=  0x0) {
																										pWVar12.cell = 5;
																										(pWVar12.iconPos).x = -0.15;
																										(pWVar12.iconPos).y = 0.0;
																										pWVar12 = *ppWVar28;
																										if (pWVar12 != null) {
																											(pWVar12.iconSize).x = 0.06;
																											(pWVar12.iconSize).y = 0.06;
																											pWVar12 = *ppWVar28;
																											if (pWVar12 != null) {
																												fVar31 = (pWVar12.pos).x;
																												fVar33 = (pWVar12.pos).y;
																												pWVar12.fill = 0.05;
																												pWVar12.edge = 0.6;
																												pUVar25 = this.textMat;
																												pos_03.x = fVar31 + 0.035;
																												pos_03.y = fVar33 + 0.0;
																												pTVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,this.content, "ActionLabel",pos_03, (UnityEngine_Vector2_o) 0x3d1374bc3e8f5c29,0x201, this.textColor,pUVar25,in_x5);
																										pWVar12.label = pTVar13;
																										pWVar11 =  func_0x026009b8(&pWVar12.label,pTVar13);
																										pWVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.NewEl(pWVar11,this.main,-1, (UnityEngine_Vector2_o) 0xbdcccccd00000000, (UnityEngine_Vector2_o) 0x3f1eb8523f4ccccd,false, pUVar25);
																										ppWVar28 = &this.popBox;
																										*ppWVar28 = pWVar12;
																										pWVar11 =  func_0x026009b8(ppWVar28,pWVar12);
																										pWVar12 = *ppWVar28;
																										if (pWVar12 != null) {
																											(pWVar12.last).r = 1;
																											pWVar12.fill = 0.06;
																											pWVar12.edge = 1.2;
																											pWVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.NewEl(pWVar11,this.main,-1, (UnityEngine_Vector2_o) 0x3d99999abe70a3d7, (UnityEngine_Vector2_o) 0x3e570a3d3e570a3d,false, pUVar25);
																										this.popIcon = pWVar12;
																										pWVar11 =  func_0x026009b8(&this.popIcon,pWVar12);
																										pWVar12 = this.popIcon;
																										if (pWVar12 != null) {
																											pWVar12.fill = 0.03;
																											pWVar12.edge = 0.6;
																											if (cRam0000000005e092cf == '\0') {
																												pWVar11 =  func_0x02600a0c(&UnityEngine_Vector2_TypeInfo);
																										cRam0000000005e092cf = '\x01';
																										}
																										pWVar12.iconPos = UnityEngine_Vector2. zeroVector;
																										pWVar12 = this.popIcon;
																										if (pWVar12 != null) {
																											(pWVar12.iconSize).x = 0.11;
																											(pWVar12.iconSize).y = 0.11;
																											pWVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.NewEl(pWVar11,this.main,0x32, (UnityEngine_Vector2_o) 0xbe99999a3e3d70a4, (UnityEngine_Vector2_o) 0x3e0a3d713ebd70a4,true, pUVar25);
																										ppWVar28 = &this.popConfirm;
																										*ppWVar28 = pWVar12;
																										pWVar11 =  func_0x026009b8(ppWVar28,pWVar12);
																										pWVar23 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo. static_fields;
																										pWVar12 = *ppWVar28;
																										fVar31 = (pWVar23.Green).a;
																										fVar33 = (pWVar23.Green).r;
																										fVar5 = (pWVar23.Green).g;
																										if (pWVar12 != null) {
																											(pWVar12.tint).b = (pWVar23.Green).b;
																											(pWVar12.tint).a = fVar31;
																											(pWVar12.tint).r = fVar33;
																											(pWVar12.tint).g = fVar5;
																											pWVar12 = *ppWVar28;
																											if (pWVar12 != null) {
																												pWVar12.tinted = true;
																												pWVar12.fill = 0.3;
																												pWVar12.edge = 1.5;
																												pWVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.NewEl(pWVar11,this.main,0x34, (UnityEngine_Vector2_o) 0xbe99999a3e3d70a4, (UnityEngine_Vector2_o) 0x3e0a3d713ebd70a4,true, pUVar25);
																										ppWVar28 = &this.popDrafts;
																										this.popDrafts = pWVar12;
																										pWVar11 =  func_0x026009b8(ppWVar28,pWVar12);
																										pWVar12 = this.popDrafts;
																										if (pWVar12 != null) {
																											pWVar12.cell = 5;
																											pWVar12.fill = 0.22;
																											pWVar12.edge = 1.4;
																											(pWVar12.iconPos).x = -0.13;
																											(pWVar12.iconPos).y = 0.0;
																											pWVar12 = *ppWVar28;
																											if (pWVar12 != null) {
																												(pWVar12.iconSize).x = 0.05;
																												(pWVar12.iconSize).y = 0.05;
																												pWVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.NewEl(pWVar11,this.main,0x33, (UnityEngine_Vector2_o) 0xbe99999abe3d70a4, (UnityEngine_Vector2_o) 0x3e0a3d713ebd70a4,true, pUVar25);
																										ppWVar29 = &this.popBack;
																										*ppWVar29 = pWVar12;
																										func_0x026009b8(ppWVar29,pWVar12);
																										pWVar23 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo. static_fields;
																										pWVar12 = *ppWVar29;
																										fVar31 = (pWVar23.Red).a;
																										fVar33 = (pWVar23.Red).r;
																										fVar5 = (pWVar23.Red).g;
																										if (pWVar12 != null) {
																											(pWVar12.tint).b = (pWVar23.Red).b;
																											(pWVar12.tint).a = fVar31;
																											(pWVar12.tint).r = fVar33;
																											(pWVar12.tint).g = fVar5;
																											pWVar12 = *ppWVar29;
																											if (pWVar12 != null) {
																												pWVar12.tinted = true;
																												pWVar12.fill = 0.26;
																												pWVar12.edge = 1.5;
																												pTVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,this.content, "PopName", (UnityEngine_Vector2_o) 0x3e19999a3e000000, (UnityEngine_Vector2_o) 0x3d3851ec3ecccccd,0x201, this.textColor,this.textMat,in_x5);
																										this.popName = pTVar13;
																										func_0x026009b8(&this.popName);
																										pTVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,this.content, "PopKind", (UnityEngine_Vector2_o) 0x3dd70a3d3e000000, (UnityEngine_Vector2_o) 0x3cd4fdf43ecccccd,0x201, this.dimTextColor,this.textMat, in_x5);
																										this.popKind = pTVar13;
																										func_0x026009b8(&this.popKind);
																										pTVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,this.content, "PopPrice", (UnityEngine_Vector2_o) 0x3d3851ec3e000000, (UnityEngine_Vector2_o) 0x3d6147ae3ecccccd,0x201, this.textColor,this.textMat,in_x5);
																										this.popPrice = pTVar13;
																										func_0x026009b8(&this.popPrice);
																										pTVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,this.content, "PopBalance", (UnityEngine_Vector2_o) 0xbc23d70a3e000000, (UnityEngine_Vector2_o) 0x3ce560423ecccccd,0x201, this.dimTextColor,this.textMat, in_x5);
																										this.popBalance = pTVar13;
																										func_0x026009b8(&this.popBalance);
																										pTVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,this.content, "PopNote", (UnityEngine_Vector2_o) 0xbe0f5c2900000000, (UnityEngine_Vector2_o) 0x3d1374bc3f3d70a4,0x202, this.textColor,this.textMat,in_x5);
																										this.popNote = pTVar13;
																										func_0x026009b8(&this.popNote);
																										if (this.popConfirm != null) {
																											c.b = 0.84;
																											c.a = 1.0;
																											c.r = 0.8;
																											c.g = 1.0;
																											pTVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,this.content, "PopConfirm", this.popConfirm.pos, (UnityEngine_Vector2_o) 0x3d4ccccd3e99999a,0x202,c, this.textMat,in_x5);
																										this.popConfirmL = pTVar13;
																										func_0x026009b8(&this.popConfirmL);
																										if (this.popConfirmL != null) {
																											TMPro_TMP_Text.SetText( this.popConfirmL, "CONFIRM",true);
																											if (*ppWVar29 != null) {
																												c_00.b = 0.8;
																												c_00.a = 1.0;
																												c_00.r = 1.0;
																												c_00.g = 0.82;
																												pTVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,this.content, "PopBack",(*ppWVar29).pos, (UnityEngine_Vector2_o) 0x3d4ccccd3e99999a,0x202,c_00, this.textMat,in_x5);
																										this.popBackL = pTVar13;
																										func_0x026009b8(&this.popBackL);
																										if (this.popBackL != null) {
																											TMPro_TMP_Text.SetText(this.popBackL, "BACK",true);
																											pWVar12 = *ppWVar28;
																											if (pWVar12 != null) {
																												pos_04.y = (pWVar12.pos).y + 0.0;
																												pos_04.x = (pWVar12.pos).x + 0.03;
																												pTVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,this.content, "PopDrafts",pos_04, (UnityEngine_Vector2_o) 0x3d1374bc3e75c28f,0x202, this.textColor,this.textMat,in_x5);
																										this.popDraftsL = pTVar13;
																										func_0x026009b8(&this.popDraftsL);
																										if (this.popDraftsL != null) {
																											pMVar18 = 0x0;
																											TMPro_TMP_Text.SetText( this.popDraftsL, "GET DRAFTS",true);
																											pUVar24 =  func_0x02600c80(UnityEngine_Mesh_TypeInfo);
																										UnityEngine_Mesh.ctor(pUVar24);
																										if (pUVar24 != null) {
																											UnityEngine_Object.set_name(pUVar24,"ArsenalMirrorLine");
																											value_01 =  func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
																										if (value_01 != null)
																										{
																											uVar17 = (uint)value_01.Length;
																											if (uVar17 != 0) {
																												value_01[0].z = 0.0;
																												value_01[0].x = -0.003;
																												value_01[0].y = 0.0;
																												if (uVar17 != 1) {
																													value_01[1].z = 0.0;
																													value_01[1].x = 0.003;
																													value_01[1].y = 0.0;
																													if (2 < uVar17) {
																														value_01[2].z = 0.0;
																														value_01[2].x = 0.003;
																														value_01[2].y = 1.0;
																														if (uVar17 != 3) {
																															value_01[3].z = 0.0;
																															value_01[3].x = -0.003;
																															value_01[3].y = 1.0;
																															UnityEngine_Mesh.set_vertices(pUVar24,value_01);
																															value_02 =  func_0x02600adc(UnityEngine_Vector2___TypeInfo,4);
																										if (value_02 == null) goto LAB_02c9b8d8;
																										uVar17 = (uint)value_02.Length;
																										if (((uVar17 != 0) && (value_02[0].x = 0.0, value_02[0].y = 0.0, uVar17 != 1)) && (value_02[1].x = 1.0, value_02[1].y = 0.0, 2 < uVar17)) {
																											UVar32 = (UnityEngine_Vector2_o) NEON_fmov(0x3f800000,4);
																											value_02[2] = UVar32;
																											if (uVar17 != 3) {
																												value_02[3].x = 0.0;
																												value_02[3].y = 1.0;
																												UnityEngine_Mesh.set_uv(pUVar24, value_02);
																												pSVar20 =  func_0x02600adc(int___TypeInfo,6);

																										System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar20,

																										_Field_<PrivateImplementationDetails>_0C6A9A02BE5F7EB53FB20C6B5B3C610B857B50E630614FEC5F4BFCD7FC6F1567);
																										UnityEngine_Mesh.set_triangles(pUVar24,pSVar20);
																										UnityEngine_Mesh.RecalculateBounds(pUVar24);
																										pUVar8 = UnityEngine_Component.get_transform( this);
																										pUVar8 = Wardraft_CargoPlane_ArsenalMirrorPanel.Child(this,pUVar8,"OpenLine", pMVar18);
																										this.line = pUVar8;
																										func_0x026009b8(&this.line);
																										if (this.line != null) {
																											uVar3 = (this.buttonLocal).x;
																											uVar4 = (this.buttonLocal).y;
																											value_03.y = (float)uVar4;
																											value_03.x = (float)uVar3;
																											value_03.z = -0.004;
																											UnityEngine_Transform.set_localPosition(this.line,value_03);
																											pUVar8 = this.line;
																											pUVar7 =  this.lineMaterial;
																											if ((UnityEngine_Object_TypeInfo._2). cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											bVar6 = UnityEngine_Object.op_Inequality(pUVar7,null);
																											lVar2 = 0x28;
																											if (!bVar6) {
																												lVar2 = 0x20;
																											}
																											pUVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Part(this,pUVar8,"Strip", pUVar24, *(UnityEngine_Material_o **) ((long)&this.klass + lVar2),in_x5);
																										this.lineR = pUVar10;
																										func_0x026009b8(&this.lineR);
																										pUVar8 = UnityEngine_Component.get_transform( this);
																										pUVar8 = Wardraft_CargoPlane_ArsenalMirrorPanel.Child(this,pUVar8,"SkinPreview", pUVar24);
																										if ((pUVar8 != null) && (pUVar15 = UnityEngine_Component.get_gameObject(pUVar8), pUVar15 != null)) {
																											UnityEngine_GameObject.set_layer(pUVar15,0);
																											value_04.z = -0.3;
																											value_04.x = -0.95;
																											value_04.y = -0.12;
																											UnityEngine_Transform.set_localPosition(pUVar8,value_04);
																											if (cRam0000000005e09066 == '\0') {
																												func_0x02600a0c(& UnityEngine_Quaternion_TypeInfo);
																										cRam0000000005e09066 = '\x01';
																										}
																										UnityEngine_Transform.set_localRotation(pUVar8,UnityEngine_Quaternion_TypeInfo .static_fields. identityQuaternion);
																										pUVar15 = UnityEngine_Component.get_gameObject( pUVar8);
																										if (pUVar15 != null) {
																											pWVar16 =  UnityEngine_GameObject.AddComponent<object>(pUVar15,

																										Method_UnityEngine_GameObject_AddComponent<MirrorSkinPreview>__);
																										this.skinPreview = pWVar16;
																										func_0x026009b8(&this.skinPreview);
																										if (this.skinPreview != null) {
																											pMVar18 = 0x0;
																											UnityEngine_Behaviour.set_enabled( this.skinPreview,false);

																										Wardraft_CargoPlane_ArsenalMirrorPanel.BuildBadgeCards(this,method_00);
																										this.built = true;
																										Wardraft_CargoPlane_ArsenalMirrorPanel.Layout(this,method_01);
																										Wardraft_CargoPlane_ArsenalMirrorPanel.SetLive(this,false,pMVar18);
																										return;
																										}
																										}
																										}
																										}
																										goto LAB_02c9b8d8;
																										}
																										}
																										}
																										}
																										}
																										}
		LAB_02c9b8dc:
																										ThrowIndexOutOfRangeException();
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
		LAB_02c9b8d8:
		ThrowNullReferenceException();
	}

	private ArsenalMirrorPanel.El NewEl(ArsenalMirrorPanel.Batch b, int id, Vector2 pos, Vector2 size, bool button)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *__this_00;
		System_Collections_Generic_List_ArsenalMirrorPanel_El__o *__this_01;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar3;

		__this_00 =  func_0x02600c80(Wardraft_CargoPlane_ArsenalMirrorPanel_El_TypeInfo);
		Wardraft_CargoPlane_ArsenalMirrorPanel_El.ctor(__this_00);
		if (__this_00 != null) {
			__this_00.id = id;
			(__this_00.pos).x = pos.x;
			(__this_00.pos).y = pos.y;
			(__this_00.size).x = size.x;
			(__this_00.size).y = size.y;
			__this_00.button = button;
			pMVar2 = Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_Add__;
			if ((b != null) && (__this_01 = b.els, __this_01 != null)) {
				pWVar3 = __this_01._items;
				__this_01._version = __this_01._version + 1;
				if (pWVar3 != null) {
					uVar1 = __this_01._size;
					if (uVar1 < (uint)pWVar3.Length) {
						__this_01._size = uVar1 + 1;
						pWVar3[(int)uVar1] = __this_00;
						func_0x026009b8(pWVar3.m_Items + (int)uVar1,__this_00);
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(__this_01, __this_00, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					return __this_00;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private Transform Child(Transform parent, string name)
	{
		UnityEngine_GameObject_o *pUVar1;
		UnityEngine_Transform_o *__this_00;

		pUVar1 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar1,name);
		if (((pUVar1 != null) && (__this_00 = UnityEngine_GameObject.get_transform(pUVar1), __this_00 != null)) && (pUVar1 = UnityEngine_Component.get_gameObject(__this_00), pUVar1 != null)) {
			UnityEngine_GameObject.set_layer(pUVar1,this.layer);
			UnityEngine_Transform.SetParent(__this_00,parent,false);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private MeshRenderer Part(Transform parent, string name, Mesh m, Material mat)
	{
		UnityEngine_Transform_o *__this_00;
		UnityEngine_GameObject_o *pUVar1;
		UnityEngine_MeshFilter_o *__this_01;
		UnityEngine_Renderer_o *__this_02;
		UnityEngine_Mesh_o *method_00;

		method_00 = m;
		__this_00 = Wardraft_CargoPlane_ArsenalMirrorPanel.Child(this,parent,name,method_00);
		if (((__this_00 != null) && (pUVar1 = UnityEngine_Component.get_gameObject(__this_00), pUVar1 != null)) && (__this_01 =  UnityEngine_GameObject.AddComponent<object>(pUVar1, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__), __this_01 != null)) {
			UnityEngine_MeshFilter.set_sharedMesh(__this_01,m);
			pUVar1 = UnityEngine_Component.get_gameObject(__this_00);
			if ((pUVar1 != null) && (__this_02 =  UnityEngine_GameObject.AddComponent<object>(pUVar1, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__), __this_02 != null)) {
				UnityEngine_Renderer.set_sharedMaterial(__this_02,mat);
				UnityEngine_Renderer.set_shadowCastingMode(__this_02,0);
				UnityEngine_Renderer.set_receiveShadows(__this_02,false);
				UnityEngine_Renderer.set_lightProbeUsage(__this_02,0);
				UnityEngine_Renderer.set_reflectionProbeUsage(__this_02,0);
				UnityEngine_Renderer.set_allowOcclusionWhenDynamic(__this_02,false);
				return __this_02;
			}
		}
		ThrowNullReferenceException();
	}

	private TextMeshPro Text(Transform parent, string name, Vector2 pos, Vector2 size, TextAlignmentOptions align, Color c, Material mat)
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		TMPro_TextMeshPro_o *__this_01;
		UnityEngine_RectTransform_o *__this_02;
		UnityEngine_Renderer_o *__this_03;
		UnityEngine_Transform_o *pUVar2;
		TMPro_TMP_FontAsset_o *x;
		undefined4 in_register_00005084;
		undefined4 in_register_000050a4;
		undefined4 in_register_000050c4;
		undefined4 in_register_000050e4;
		UnityEngine_Vector3_o value;

		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,name);
		if (__this_00 != null) {
			UnityEngine_GameObject.set_layer(__this_00,this.layer);
			__this_01 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
			x = this.font;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (__this_01 == null) goto LAB_02c9c458;
				TMPro_TMP_Text.set_font(__this_01,this.font);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(mat,null);
			if (bVar1) {
				if (__this_01 == null) goto LAB_02c9c458;
				(*(__this_01.klass.vtable)._68_set_fontSharedMaterial.methodPtr) (__this_01,mat,(__this_01.klass.vtable)._68_set_fontSharedMaterial.method);
			}
			else if (__this_01 == null) goto LAB_02c9c458;
			(*(__this_01.klass.vtable)._23_set_color.methodPtr) (CONCAT44(in_register_00005084,c.r),CONCAT44(in_register_000050a4,c.g), CONCAT44(in_register_000050c4,c.b),CONCAT44(in_register_000050e4,c.a),__this_01, (__this_01.klass.vtable)._23_set_color.method);
			TMPro_TMP_Text.set_alignment(__this_01,align);
			TMPro_TMP_Text.set_enableWordWrapping(__this_01,false);
			TMPro_TMP_Text.set_enableAutoSizing(__this_01,true);
			TMPro_TMP_Text.set_fontSizeMin(__this_01,0.04);
			TMPro_TMP_Text.set_fontSizeMax(__this_01,size.y * 7.2);
			TMPro_TMP_Text.set_characterSpacing(__this_01,3.0);
			__this_02 = TMPro_TMP_Text.get_rectTransform(__this_01);
			if (__this_02 != null) {
				UnityEngine_RectTransform.set_sizeDelta(__this_02,size);
				__this_03 =  UnityEngine_Component.GetComponent<object>(__this_01,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
				if (__this_03 != null) {
					UnityEngine_Renderer.set_shadowCastingMode(__this_03,0);
					UnityEngine_Renderer.set_receiveShadows(__this_03,false);
					UnityEngine_Renderer.set_lightProbeUsage(__this_03,0);
					UnityEngine_Renderer.set_reflectionProbeUsage(__this_03,0);
					pUVar2 = UnityEngine_GameObject.get_transform(__this_00);
					if (pUVar2 != null) {
						UnityEngine_Transform.SetParent(pUVar2,parent,false);
						pUVar2 = UnityEngine_GameObject.get_transform(__this_00);
						if (pUVar2 != null) {
							value.z = -0.004;
							value._0_8_ = pos;
							UnityEngine_Transform.set_localPosition(pUVar2,value);
							return __this_01;
						}
					}
				}
			}
		}
		LAB_02c9c458:
		ThrowNullReferenceException();
	}

	private void SetLive(bool on)
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;

		pUVar3 = this.content;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if ((this.content == null) || (pUVar2 = UnityEngine_Component.get_gameObject(this.content), pUVar2 == null)) goto LAB_02c98704;
			bVar1 = UnityEngine_GameObject.get_activeSelf(pUVar2);
			if (bVar1 != on) {
				if ((this.content == null) || (pUVar2 = UnityEngine_Component.get_gameObject(this.content), pUVar2 == null)) goto LAB_02c98704;
				UnityEngine_GameObject.SetActive(pUVar2,on);
			}
		}
		pUVar3 = this.line;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (!bVar1) {
			return;
		}
		if ((this.line != null) && (pUVar2 = UnityEngine_Component.get_gameObject(this.line), pUVar2 != null)) {
			bVar1 = UnityEngine_GameObject.get_activeSelf(pUVar2);
			if (bVar1 == on) {
				return;
			}
			if ((this.line != null) && (pUVar2 = UnityEngine_Component.get_gameObject(this.line), pUVar2 != null)) {
				if (pcRam0000000005e1ae08 == (code *)0x0) {
					pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				(*pcRam0000000005e1ae08)(pUVar2,on);
				return;
			}
		}
		LAB_02c98704:
		ThrowNullReferenceException();
	}

	public static string GunName(string gunKey)
	{
		bool bVar1;
		Wardraft_Combat_DeathScreenSettings_o *this;
		System_Globalization_CultureInfo_o *pSVar2;
		long *plVar3;
		System_String_o **ppSVar4;
		System_String_o *pSVar5;

		bVar1 = System_String.op_Equality(gunKey,"PistolData");
		if (bVar1) {
			ppSVar4 = &"OG PISTOL";
		LAB_02c9d0b8:
			return *ppSVar4;
		}
		if ((gunKey == null) || (gunKey._stringLength == 0)) {
			ppSVar4 = &"";
			goto LAB_02c9d0b8;
		}
		this = Wardraft_Combat_DeathScreenSettings.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this,null);
		pSVar5 = 0x0;
		if (bVar1) {
			if (this == null) goto LAB_02c9d0c8;
			pSVar5 = Wardraft_Combat_DeathScreenSettings.GunDisplayName(this,gunKey);
		}
		bVar1 = System_String.IsNullOrEmpty(pSVar5);
		if (bVar1) {
			pSVar5 = System_String.Replace(gunKey,"Data","");
		}
		if (pSVar5 != null) {
			if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = System_Globalization_CultureInfo.get_InvariantCulture();
			if (pSVar2 != null) {
				plVar3 = (long *)(**(code **)(*(long *)pSVar2 + 0x1d8)) (pSVar2,*(undefined8 *)(*(long *)pSVar2 + 0x1e0));
				if (plVar3 != (long *)0x0) {
					pSVar5 =  (**(code **)(*plVar3 + 0x1e8))(plVar3,pSVar5,*(undefined8 *)(*plVar3 + 0x1f0));
					return pSVar5;
				}
			}
			ThrowNullReferenceException();
		}
		LAB_02c9d0c8:
		ThrowNullReferenceException();
	}

	public static string KindName(ArsenalItemDefinition it)
	{
		int iVar1;
		bool bVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		System_String_o **ppSVar5;
		System_String_o *pSVar6;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(it,null);
		if (bVar2) {
		LAB_02c9d1b4:
			ppSVar5 = &"";
		}
		else {
			switch(it.category) {
			case 0:
				if ((it.id == null) || (bVar2 = System_String.StartsWith(it.id,"hm_"), !bVar2)) {
					ppSVar5 = &"HAT";
				}
				else {
					ppSVar5 = &"HELMET";
				}
				break;
			case 1:
				ppSVar5 = &"MASK";
				break;
			case 2:
				ppSVar5 = &"JACKET";
				break;
			default:
				goto LAB_02c9d1b4;
			case 4:
				pSVar6 = it.gunKey;
				method_00 = extraout_x1_00;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_01;
				}
				pSVar3 = Wardraft_CargoPlane_ArsenalMirrorPanel.GunName(pSVar6,method_00);
				pSVar6 = " SKIN";
				if ((pSVar3 == null) || (pSVar3._stringLength == 0)) {
					bVar2 = true;
				}
				else {
					bVar2 = false;
				}
				if ((pSVar6 == null) || (pSVar6._stringLength == 0)) {
					pSVar6 = pSVar3;
					if (bVar2) {
						pSVar6 = string.Empty;
					}
				}
				else if (!bVar2) {
					iVar1 = pSVar3._stringLength;
					pSVar4 = func_0x026167fc(pSVar6._stringLength + iVar1);
					FUN_049b0c54(pSVar4,0,pSVar3);
					FUN_049b0c54(pSVar4,iVar1,pSVar6);
					pSVar6 = pSVar4;
				}
				return pSVar6;
			case 5:
				ppSVar5 = &"BUNDLE";
				break;
			case 6:
				ppSVar5 = &"DRAFTS PACK";
				break;
			case 7:
				ppSVar5 = &"KNIFE SKIN";
				break;
			case 8:
				ppSVar5 = &"BADGE";
			}
		}
		return *ppSVar5;
	}

	private void Fill()
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		Il2CppObject *pIVar5;
		bool bVar6;
		int iVar7;
		Wardraft_Arsenal_ArsenalCatalog_o *x;
		System_Collections_Generic_List_ArsenalItemDefinition__o *collection;
		System_Comparison_ArsenalItemDefinition__o **ppSVar8;
		System_Collections_Generic_List_ArsenalItemDefinition__o *pSVar9;
		Wardraft_Arsenal_ArsenalCategory_array_array *pWVar10;
		Wardraft_Arsenal_ArsenalItemDefinition_array *pWVar11;
		Wardraft_Arsenal_ArsenalCategory_array *pWVar12;
		System_Comparison_ArsenalItemDefinition__o *pSVar13;
		System_String_o *pSVar14;
		Wardraft_CargoPlane_ArsenalMirrorPanel___c_o *pWVar15;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		pSVar9 = this.shown;
		if (pSVar9 != null) {
			iVar7 = pSVar9._size;
			pSVar9._size = 0;
			pSVar9._version = pSVar9._version + 1;
			if (0 < iVar7) {
				System_Array.Clear(pSVar9._items,0,iVar7);
			}
			x = Wardraft_Arsenal_ArsenalCatalog.Get();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar6 = UnityEngine_Object.op_Equality(x,null);
			if (bVar6) {
				return;
			}
			if (this.view == 1) {
				uVar2 = this.sub;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubCats;
				if (pWVar12 != null) {
					uVar3 = (int)pWVar12.Length - 1;
					if ((int)uVar2 <= (int)uVar3) {
						uVar3 = uVar2;
					}
					uVar1 = 0;
					if (-1 < (int)uVar2) {
						uVar1 = uVar3;
					}
					if ((x != null) && (x.items != null)) {
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,x.items,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_GetEnumerator__);
						SStack_80._index = SStack_98._index;
						SStack_80._version = SStack_98._version;
						SStack_80._list = SStack_98._list;
						SStack_80._current = SStack_98._current;
						while (bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<ArsenalItemDefinition>_MoveNext__), pIVar5 = SStack_80._current, bVar6) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar6 = UnityEngine_Object.op_Inequality(pIVar5,null);
							if (bVar6) {
								if ((*(bool *)((long)pIVar5 + 0x44) != false) && (0 < *(int *)((long)pIVar5 + 0x2c)))
								{
									iVar7 = *(int *)((long)pIVar5 + 0x28);
									if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pMVar4 = Method_System_Collections_Generic_List<ArsenalItemDefinition>_Add__;
									pWVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel. StoreSubCats;
									if (iVar7 == pWVar12[(int)uVar1]) {
										pSVar9 = this.shown;
										pWVar11 = pSVar9._items;
										pSVar9._version = pSVar9._version + 1;
										uVar2 = pSVar9._size;
										if (uVar2 < (uint)pWVar11.Length) {
											pSVar9._size = uVar2 + 1;
											pWVar11[(int)uVar2] = pIVar5;
											func_0x026009b8(pWVar11.m_Items + (int)uVar2,pIVar5);
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(pSVar9,pIVar5, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
										}
									}
								}
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<ArsenalItemDefinition>_Dispose__);
						if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubCats;
						if (pWVar12 != null) {
							if ((uint)pWVar12.Length <= uVar1) goto LAB_02c9dc30;
							if (pWVar12[(int)uVar1] == 4) {
								pSVar9 = this.shown;
								if ((Wardraft_CargoPlane_ArsenalMirrorPanel_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel_<>c. __9__239_1;
								if (pSVar13 == null) {
									if ((Wardraft_CargoPlane_ArsenalMirrorPanel_<>c_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar15 = Wardraft_CargoPlane_ArsenalMirrorPanel_<>c.__9;
									pSVar13 =  func_0x02600c80(System_Comparison<ArsenalItemDefinition>_TypeInfo);
									System_Comparison<object>.ctor(pSVar13,pWVar15, (longlong) Method_Wardraft_CargoPlane_ArsenalMirrorPanel_<>c_<Fill>b__239_1__, 0x0);
									ppSVar8 = &Wardraft_CargoPlane_ArsenalMirrorPanel_<>c. __9__239_1;
									*ppSVar8 = pSVar13;
									func_0x026009b8(ppSVar8,pSVar13);
								}
								if (pSVar9 == null) goto LAB_02c9dbf4;
								System_Collections_Generic_List<object>.Sort(pSVar9, pSVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_Sort__);
							}
							if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar9 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreOrder;
							if (pSVar9 != null) {
								iVar7 = pSVar9._size;
								pSVar9._size = 0;
								pSVar9._version = pSVar9._version + 1;
								if (0 < iVar7) {
									System_Array.Clear(pSVar9._items,0,iVar7);
								}
								if (this.shown != null)
								{
									System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,this.shown,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_GetEnumerator__);
									SStack_80._index = SStack_98._index;
									SStack_80._version = SStack_98._version;
									SStack_80._list = SStack_98._list;
									SStack_80._current = SStack_98._current;
									while (bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<ArsenalItemDefinition>_MoveNext__), pIVar5 = SStack_80._current, bVar6) {
										pSVar14 = *(System_String_o **)((long)SStack_80._current + 0x18);
										if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar6 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar14);
										if (!bVar6) {
											if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pMVar4 = Method_System_Collections_Generic_List<ArsenalItemDefinition>_Add__;
											pSVar9 = Wardraft_CargoPlane_ArsenalMirrorPanel. StoreOrder;
											pWVar11 = pSVar9._items;
											pSVar9._version = pSVar9._version + 1;
											uVar2 = pSVar9._size;
											if (uVar2 < (uint)pWVar11.Length) {
												pSVar9._size = uVar2 + 1;
												pWVar11[(int)uVar2] = pIVar5;
												func_0x026009b8(pWVar11.m_Items + (int)uVar2,pIVar5);
											}
											else {
												System_Collections_Generic_List<object>.AddWithResize(pSVar9,pIVar5, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
											}
										}
									}
									System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<ArsenalItemDefinition>_Dispose__);
									if (this.shown != null) {
										System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,this.shown,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_GetEnumerator__);
										SStack_80._index = SStack_98._index;
										SStack_80._version = SStack_98._version;
										SStack_80._list = SStack_98._list;
										SStack_80._current = SStack_98._current;
										while (bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<ArsenalItemDefinition>_MoveNext__), pIVar5 = SStack_80._current, bVar6) {
											pSVar14 = *(System_String_o **)((long)SStack_80._current + 0x18);
											if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar6 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar14);
											if (bVar6) {
												if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0)
												{
													func_0x02600b6c();
												}
												pMVar4 = Method_System_Collections_Generic_List<ArsenalItemDefinition>_Add__;
												pSVar9 = Wardraft_CargoPlane_ArsenalMirrorPanel. StoreOrder;
												if (pSVar9 == null)
												{
													ThrowNullReferenceException();
												}
												pWVar11 = pSVar9._items;
												pSVar9._version = pSVar9._version + 1;
												uVar2 = pSVar9._size;
												if (uVar2 < (uint)pWVar11.Length) {
													pSVar9._size = uVar2 + 1;
													pWVar11[(int)uVar2] = pIVar5;
													func_0x026009b8(pWVar11.m_Items + (int)uVar2,pIVar5);
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(pSVar9,pIVar5, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
												}
											}
										}
										System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<ArsenalItemDefinition>_Dispose__);
										pSVar9 = this.shown;
										if (pSVar9 != null) {
											iVar7 = pSVar9._size;
											pSVar9._size = 0;
											pSVar9._version = pSVar9._version + 1;
											if (0 < iVar7) {
												System_Array.Clear(pSVar9._items,0,iVar7);
												pSVar9 = this.shown;
											}
											if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											if (pSVar9 != null) {
												collection = Wardraft_CargoPlane_ArsenalMirrorPanel. StoreOrder;
												goto LAB_02c9dac0;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			else if (this.view == 0) {
				if ((x != null) && (x.items != null)) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,x.items,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_GetEnumerator__);
					SStack_80._index = SStack_98._index;
					SStack_80._version = SStack_98._version;
					SStack_80._list = SStack_98._list;
					SStack_80._current = SStack_98._current;
					while (bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<ArsenalItemDefinition>_MoveNext__), pIVar5 = SStack_80._current, bVar6) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar6 = UnityEngine_Object.op_Inequality(pIVar5,null);
						if (bVar6) {
							if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubCats;
							iVar7 = System_Array.IndexOf<Int32Enum>(pWVar10[this.sub], *(int *)((long)pIVar5 + 0x28), Method_System_Array_IndexOf<ArsenalCategory>__);
							if (-1 < iVar7) {
								pSVar14 = *(System_String_o **)((long)pIVar5 + 0x18);
								if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar6 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar14);
								pMVar4 = Method_System_Collections_Generic_List<ArsenalItemDefinition>_Add__;
								if (bVar6) {
									pSVar9 = this.shown;
									pWVar11 = pSVar9._items;
									pSVar9._version = pSVar9._version + 1;
									uVar2 = pSVar9._size;
									if (uVar2 < (uint)pWVar11.Length) {
										pSVar9._size = uVar2 + 1;
										pWVar11[(int)uVar2] = pIVar5;
										func_0x026009b8(pWVar11.m_Items + (int)uVar2,pIVar5);
									}
									else {
										System_Collections_Generic_List<object>.AddWithResize(pSVar9,pIVar5, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
									}
								}
							}
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<ArsenalItemDefinition>_Dispose__);
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubCats;
					if (pWVar10 != null) {
						if ((uint)pWVar10.Length <= (uint)this.sub) {
		LAB_02c9dc30:
							ThrowIndexOutOfRangeException();
						}
						pWVar12 = pWVar10[this.sub];
						if (pWVar12 != null) {
							if ((int)pWVar12.Length == 0) goto LAB_02c9dc30;
							if (pWVar12[0] != 4) {
								return;
							}
							pSVar9 = this.shown;
							if ((Wardraft_CargoPlane_ArsenalMirrorPanel_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel_<>c.__9__239_0;
							if (pSVar13 == null) {
								if ((Wardraft_CargoPlane_ArsenalMirrorPanel_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar15 = Wardraft_CargoPlane_ArsenalMirrorPanel_<>c.__9;
								pSVar13 =  func_0x02600c80(System_Comparison<ArsenalItemDefinition>_TypeInfo);
								System_Comparison<object>.ctor(pSVar13,pWVar15, (longlong) Method_Wardraft_CargoPlane_ArsenalMirrorPanel_<>c_<Fill>b__239_0__, 0x0);
								ppSVar8 = &Wardraft_CargoPlane_ArsenalMirrorPanel_<>c. __9__239_0;
								*ppSVar8 = pSVar13;
								func_0x026009b8(ppSVar8,pSVar13);
							}
							if (pSVar9 != null) {
								System_Collections_Generic_List<object>.Sort(pSVar9, pSVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_Sort__);
								return;
							}
						}
					}
				}
			}
			else {
				pSVar9 = this.shown;
				collection = Wardraft_Arsenal_DraftsStore.Packs();
				if (pSVar9 != null) {
		LAB_02c9dac0:
					System_Collections_Generic_List<object>.AddRange(pSVar9, collection,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_AddRange__);
					return;
				}
			}
		}
		LAB_02c9dbf4:
		ThrowNullReferenceException();
	}

	private void Layout()
	{
		uint uVar1;
		uint uVar2;
		float fVar3;
		undefined1 auVar4 [12];
		undefined1 auVar5 [12];
		ulonglong uVar6;
		Wardraft_CargoPlane_ArsenalMirrorPanel_c *pWVar7;
		bool bVar8;
		bool bVar9;
		int iVar10;
		undefined4 uVar11;
		System_String_o *pSVar12;
		UnityEngine_Transform_o *pUVar13;
		UnityEngine_RectTransform_o *__this_00;
		System_Collections_Generic_List_Vector3__o *pSVar14;
		System_Collections_Generic_List_Vector4__o *pSVar15;
		System_Collections_Generic_List_Vector2__o *__this_01;
		UnityEngine_Mesh_o *pUVar16;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *pMVar17;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_05;
		MethodInfo *in_x2;
		System_String_o *method_06;
		MethodInfo *method_07;
		ulong uVar18;
		System_String_array *pSVar19;
		System_String_o **ppSVar20;
		Wardraft_CargoPlane_ArsenalMirrorPanel_StaticFields *pWVar21;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar22;
		System_String_o **ppSVar23;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar24;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar25;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar26;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar27;
		TMPro_TextMeshPro_o *pTVar28;
		uint uVar29;
		long lVar30;
		uint uVar31;
		float fVar32;
		float fVar33;
		undefined4 uVar34;
		float fVar35;
		float fVar36;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector4_o value_03;
		UnityEngine_Vector2_o value_04;
		UnityEngine_Vector2_o value_05;

		pWVar25 = this.tabs;
		if (pWVar25 == null) goto LAB_02c985bc;
		uVar6 = pWVar25.Length;
		uVar18 = 0;
		do {
			if ((uint)uVar6 <= uVar18) goto LAB_02c985c0;
			pWVar26 = pWVar25[uVar18];
			if (pWVar26 == null) goto LAB_02c985bc;
			uVar29 = this.view;
			bVar8 = uVar18 == uVar29;
			fVar35 = *(float *)(&UNK_01156600 /* constant table: float[] {0.05, 0.16, 0.05, 0.25} or int[] {1028443341, 1042536202, 1028443341, 1048576000} */ + (ulong)bVar8 * 4);
			uVar18 = uVar18 + 1;
			fVar32 = 1.25;
			if (!bVar8) {
				fVar32 = 0.6;
			}
			pWVar26.selected = bVar8;
			pWVar26.fill = fVar35;
			pWVar26.edge = fVar32;
		} while (uVar18 != 3);
		lVar30 = 4;
		do {
			uVar31 = (int)lVar30 - 4;
			bVar8 = uVar29 == 0;
			if (uVar29 == 1) {
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar19 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
				if (pSVar19 == null) goto LAB_02c985bc;
				bVar8 = (int)uVar31 < (int)pSVar19.Length;
			}
			pWVar25 = this.subs;
			if (pWVar25 == null) goto LAB_02c985bc;
			if ((uint)pWVar25.Length <= uVar31) goto LAB_02c985c0;
			pWVar26 = pWVar25[lVar30 + -4];
			if (pWVar26 == null) goto LAB_02c985bc;
			pWVar26.on = bVar8;
			if (bVar8 == false) {
				bVar9 = false;
			}
			else {
				bVar9 = uVar31 == this.sub;
			}
			fVar35 = *(float *)(&UNK_011579b0 /* constant table: float[] {0.18, 0.04, 0.22, 1.4} or int[] {1043878380, 1025758986, 1046562734, 1068708659} */ + (ulong)!bVar9 * 4);
			fVar32 = 0.5;
			if (bVar9) {
				fVar32 = 1.2;
			}
			pWVar26.selected = bVar9;
			pTVar28 = pWVar26.label;
			pWVar26.fill = fVar35;
			pWVar26.edge = fVar32;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar28,bVar8,in_x2);
			if (bVar8 != false) {
				pWVar25 = this.subs;
				if (pWVar25 == null) goto LAB_02c985bc;
				if ((uint)pWVar25.Length <= uVar31) goto LAB_02c985c0;
				if (pWVar25[lVar30 + -4] == null) goto LAB_02c985bc;
				pTVar28 = pWVar25[lVar30 + -4].label;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (uVar29 == 1) {
					pSVar19 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
				}
				else {
					pSVar19 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
				}
				if (pSVar19 == null) goto LAB_02c985bc;
				if ((uint)pSVar19.Length <= uVar31) goto LAB_02c985c0;
				if (pTVar28 == null) goto LAB_02c985bc;
				in_x2 = 0x1;
				TMPro_TMP_Text.SetText(pTVar28,pSVar19[lVar30 + -4],true);
			}
			lVar30 = lVar30 + 1;
		} while ((int)lVar30 != 10);
		if (this.view == 1) {
			pTVar28 = this.title;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar19 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
			if (pSVar19 == null) goto LAB_02c985bc;
			uVar31 = (uint)pSVar19.Length;
			uVar2 = this.sub;
			uVar29 = uVar31 - 1;
			if ((int)uVar2 <= (int)uVar29) {
				uVar29 = uVar2;
			}
			uVar1 = 0;
			if (-1 < (int)uVar2) {
				uVar1 = uVar29;
			}
			if (uVar31 <= uVar1) {
		LAB_02c985c0:
				ThrowIndexOutOfRangeException();
			}
			ppSVar20 = pSVar19.m_Items + (long)(int)uVar1 + -4;
			ppSVar23 = &"STORE  -  ";
		LAB_02c97fe8:
			pSVar12 = System_String.Concat(*ppSVar23,ppSVar20[4]);
		}
		else {
			if (this.view == 0) {
				pTVar28 = this.title;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar19 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
				if (pSVar19 == null) goto LAB_02c985bc;
				if ((uint)pSVar19.Length <= (uint)this.sub) goto LAB_02c985c0;
				ppSVar20 = pSVar19.m_Items + (long)this.sub + -4;
				ppSVar23 = &"LOCKER  -  ";
				goto LAB_02c97fe8;
			}
			pTVar28 = this.title;
			pSVar12 = "DRAFTS";
		}
		if (pTVar28 == null) goto LAB_02c985bc;
		method_06 = 0x1;
		TMPro_TMP_Text.SetText(pTVar28,pSVar12,true);
		Wardraft_CargoPlane_ArsenalMirrorPanel.Fill(this,method_00);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutTiles(this,method_01);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutBadges(this,method_02);
		fVar35 = this.scroll;
		iVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_03);
		fVar32 = (float)iVar10 * 0.215 + -0.43;
		if (fVar32 <= 0.0) {
			fVar32 = 0.0;
		}
		if (fVar35 <= fVar32) {
			fVar32 = fVar35;
		}
		if (fVar35 < 0.0) {
			fVar32 = 0.0;
		}
		this.scroll = fVar32;
		if ((this.status == null) || (fVar32 = UnityEngine_Time.get_unscaledTime(), this.statusUntil <= fVar32)) {
			if (this.shown == null) goto LAB_02c985bc;
			if (this.shown._size == 0) {
				if (this.view == 0) {
					ppSVar20 = &"NOTHING HERE YET";
				}
				else if (this.view == 1) {
					if (this.sub == 5) goto LAB_02c980bc;
					ppSVar20 = &"COMING SOON";
				}
				else {
					ppSVar20 = &"OPENING SOON";
				}
				goto LAB_02c98100;
			}
		LAB_02c980bc:
			pTVar28 = this.message;
		LAB_02c98194:
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar28,false,method_06);
		}
		else {
			ppSVar20 = &this.status;
		LAB_02c98100:
			pSVar12 = *ppSVar20;
			pTVar28 = this.message;
			if (pSVar12 == null) goto LAB_02c98194;
			bVar8 = this.popOpen;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar28,bVar8 != true,method_06);
			if (this.message == null) goto LAB_02c985bc;
			method_06 = 0x1;
			TMPro_TMP_Text.SetText(this.message,pSVar12,true);
			if (this.message == null) goto LAB_02c985bc;
			pUVar13 = TMPro_TextMeshPro.get_transform(this.message);
			if (this.shown == null) goto LAB_02c985bc;
			bVar8 = this.view != 1;
			if (this.shown._size == 0) {
				if (bVar8) {
					uVar34 = 0x3ca3d70a;
				}
				else {
					uVar34 = *(undefined4 *)(&UNK_01156ec8 /* constant table: float[] {0.02, -0.229, -0.18, 0.18} or int[] {1017370378, -1100316934, -1103605268, 1043878380} */ + (ulong)(this.sub == 5) * 4);
				}
			}
			else if ((bVar8) || (this.sub != 5)) {
				uVar34 = 0xbe71a9fc;
			}
			else {
				uVar34 = 0xbe6a7efa;
			}
			if (pUVar13 == null) goto LAB_02c985bc;
			auVar5._4_4_ = 0xbb83126f;
			auVar5._0_4_ = uVar34;
			auVar5._8_4_ = 0;
			UnityEngine_Transform.set_localPosition(pUVar13,(UnityEngine_Vector3_o)(auVar5 << 0x20));
			if (this.shown == null) goto LAB_02c985bc;
			if (this.shown._size == 0) {
				if (this.view == 1) {
					bVar8 = this.sub == 5;
				}
				else {
					bVar8 = false;
				}
				bVar8 = (bool)(bVar8 ^ 1);
			}
			else {
				bVar8 = false;
			}
			if (this.message == null) goto LAB_02c985bc;
			__this_00 = TMPro_TMP_Text.get_rectTransform(this.message);
			if (__this_00 == null) goto LAB_02c985bc;
			fVar32 = *(float *)(&UNK_01156aa8 /* constant table: float[] {0.05, 0.03, -0.6, 0.56} or int[] {1028443341, 1022739087, -1088841318, 1057971241} */ + (ulong)!bVar8 * 4);
			value_04.y = fVar32;
			value_04.x = 0.78;
			UnityEngine_RectTransform.set_sizeDelta(__this_00,value_04);
			if (this.message == null) goto LAB_02c985bc;
			TMPro_TMP_Text.set_fontSizeMax(this.message,fVar32 * 7.2);
		}
		pSVar12 = "GET DRAFTS";
		if (this.wantGetDrafts == false) {
			if (this.view == 1) {
				pWVar27 = this.selected;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_06 = 0x0;
				bVar8 = UnityEngine_Object.op_Inequality(pWVar27,null);
				if ((bVar8) && ((this.view != 1 || (this.sub != 5)))) {
					if (this.selected == null) goto LAB_02c985bc;
					pSVar12 = this.selected.id;
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar12);
					pWVar27 = this.selected;
					if (bVar8) {
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar8 = Wardraft_Arsenal_ArsenalStore.IsEquipped(pWVar27);
						ppSVar20 = &"EQUIPPED";
						if (!bVar8) {
							ppSVar20 = &"EQUIP";
						}
						pSVar12 = *ppSVar20;
						goto LAB_02c982a0;
					}
					if (pWVar27 == null) goto LAB_02c985bc;
					pSVar12 = Wardraft_Arsenal_Wallet.Format((long)pWVar27.price);
					method_06 = " DRAFTS";
					pSVar12 = System_String.Concat("BUY  ",pSVar12," DRAFTS");
					bVar8 = true;
					goto LAB_02c982a4;
				}
			}
			pWVar26 = this.actionEl;
			bVar8 = false;
		LAB_02c9834c:
			if (pWVar26 == null) goto LAB_02c985bc;
			pWVar26.on = false;
		}
		else {
		LAB_02c982a0:
			bVar8 = false;
		LAB_02c982a4:
			pWVar26 = this.actionEl;
			if (pSVar12 == null) goto LAB_02c9834c;
			if (((pWVar26 == null) || (pWVar26.on = (bool)(this.popOpen ^ 1), pWVar26 == null)) || (pWVar26.label == null)) goto LAB_02c985bc;
			method_06 = 0x1;
			TMPro_TMP_Text.SetText(pWVar26.label,pSVar12,true);
			pWVar26 = this.actionEl;
			if (pWVar26 == null) goto LAB_02c985bc;
		}
		pTVar28 = pWVar26.label;
		bVar9 = pWVar26.on;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar28,bVar9 != false,method_06);
		pWVar26 = this.actionEl;
		if (pWVar26 == null) {
		LAB_02c985bc:
			ThrowNullReferenceException();
		}
		bVar9 = this.wantGetDrafts;
		pWVar26.tinted = bVar8;
		iVar10 = 10;
		if (bVar9 != false || bVar8) {
			iVar10 = 5;
		}
		pWVar26.cell = iVar10;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo;
		pWVar21 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields;
		fVar32 = (pWVar21.Green).a;
		fVar35 = (pWVar21.Green).r;
		fVar36 = (pWVar21.Green).g;
		(pWVar26.tint).b = (pWVar21.Green).b;
		(pWVar26.tint).a = fVar32;
		(pWVar26.tint).r = fVar35;
		(pWVar26.tint).g = fVar36;
		pWVar26 = this.actionEl;
		if (bVar8) {
			if ((pWVar26 == null) || (pWVar26.fill = 0.26, pWVar26 == null)) goto LAB_02c985bc;
			fVar32 = 1.3;
		}
		else {
			if (pWVar26 == null) goto LAB_02c985bc;
			uVar18 = (ulong)(this.wantGetDrafts == false);
			fVar32 = *(float *)(&UNK_01156c60 /* constant table: float[] {1.3, 0.6, 0.4, 0.55} or int[] {1067869798, 1058642330, 1053609165, 1057803469} */ + uVar18 * 4);
			pWVar26.fill = *(float *)(&UNK_01157b78 /* constant table: float[] {0.18, 0.08, 0.3, 1.5} or int[] {1043878380, 1034147594, 1050253722, 1069547520} */ + uVar18 * 4);
		}
		pWVar26.edge = fVar32;
		pWVar26 = this.creditsEl;
		if (pWVar26 == null) goto LAB_02c985bc;
		bVar8 = this.popOpen;
		pTVar28 = pWVar26.label;
		pWVar26.on = (bool)(bVar8 ^ 1);
		if ((pWVar7._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar28,bVar8 == false,method_06);
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(this.creditsAmount,this.popOpen == false, method_06);
		ppSVar20 = &"";
		if ((this.view == 2) && (ppSVar20 = &"PURCHASES GO THROUGH THE META STORE", this.popOpen != false)) {
			ppSVar20 = &"";
		}
		if (this.footer == null) goto LAB_02c985bc;
		method_07 = 0x1;
		TMPro_TMP_Text.SetText(this.footer,*ppSVar20,true);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutPopup(this,method_04);
		uVar29 = this.hovered;
		pMVar17 = (ulong)uVar29;
		if ((-1 < (int)uVar29) && (pWVar26 = Wardraft_CargoPlane_ArsenalMirrorPanel.Find(this,uVar29,method_07), pMVar17 = extraout_x1, pWVar26 == null)) {
			this.hovered = -1;
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,pMVar17);
		this.shownScroll = this.scroll;
		pUVar13 = this.scrollRoot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Inequality(pUVar13,null);
		pMVar17 = extraout_x1_00;
		if (bVar8) {
			if (this.scrollRoot == null) goto LAB_02ca0bcc;
			auVar4._4_8_ = 0;
			auVar4._0_4_ = this.scroll;
			UnityEngine_Transform.set_localPosition(this.scrollRoot,(UnityEngine_Vector3_o)(auVar4 << 0x20));
			pMVar17 = extraout_x1_01;
		}
		iVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,pMVar17);
		fVar32 = (float)iVar10 * 0.215 + -0.43;
		if (fVar32 <= 0.0) {
			fVar32 = 0.0;
		}
		if (fVar32 <= 0.001) {
			bVar8 = false;
		}
		else {
			bVar8 = this.popOpen == false;
		}
		pWVar26 = this.barTrack;
		if (pWVar26 == null) goto LAB_02ca0bcc;
		pWVar24 = this.barThumb;
		if (pWVar26.on == bVar8) {
			if (pWVar24 == null) goto LAB_02ca0bcc;
			if (pWVar24.on != bVar8) goto LAB_02ca093c;
		}
		else {
			if (pWVar24 == null) goto LAB_02ca0bcc;
		LAB_02ca093c:
			pWVar24.on = bVar8;
			pWVar26.on = bVar8;
			Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,method_05);
		}
		if (bVar8 == false) {
			return;
		}
		if (this.barThumb != null) {
			iVar10 = this.barThumb.v;
			if (iVar10 < 0) {
				return;
			}
			if ((this.main != null) && (pSVar14 = this.main.pos, pSVar14 != null))
			{
				fVar35 = (0.43 / (fVar32 + 0.43)) * 0.43;
				if (fVar35 <= 0.04) {
					fVar35 = 0.04;
				}
				fVar36 = fVar35 * 0.5;
				fVar32 = (0.215 - fVar36) - (0.43 - fVar35) * (this.scroll / fVar32);
				value.y = fVar32 - fVar36;
				value.x = 0.395;
				value.z = -0.0015;
				System_Collections_Generic_List<Vector3>.set_Item(pSVar14,iVar10,value, Method_System_Collections_Generic_List<Vector3>_set_Item__);
				if ((this.main != null) && (pSVar14 = this.main.pos, pSVar14 != null)) {
					value_00.y = fVar32 - fVar36;
					value_00.x = 0.405;
					value_00.z = -0.0015;
					System_Collections_Generic_List<Vector3>.set_Item(pSVar14,iVar10 + 1,value_00, Method_System_Collections_Generic_List<Vector3>_set_Item__);
					if ((this.main != null) && (pSVar14 = this.main.pos, pSVar14 != null)) {
						value_01.y = fVar36 + fVar32;
						value_01.x = 0.405;
						value_01.z = -0.0015;
						System_Collections_Generic_List<Vector3>.set_Item(pSVar14,iVar10 + 2,value_01,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
						if ((this.main != null) && (pSVar14 = this.main.pos, pSVar14 != null)) {
							value_02.y = fVar36 + fVar32;
							value_02.x = 0.395;
							value_02.z = -0.0015;
							System_Collections_Generic_List<Vector3>.set_Item(pSVar14,iVar10 + 3,value_02,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
							if (this.barThumb != null) {
								fVar36 = this.barThumb.edge;
								uVar29 = 0;
								do {
									if ((this.main == null) || (pSVar15 = this.main.rect, pSVar15 == null)) goto LAB_02ca0bcc;
									value_03.y = fVar35;
									value_03.x = 0.01;
									lVar30 = (ulong)(uint)fVar36 << 0x20;
									value_03.z = (float)(int)lVar30;
									value_03.w = (float)(int)((ulong)lVar30 >> 0x20);
									System_Collections_Generic_List<Vector4>.set_Item(pSVar15,iVar10 + uVar29,value_03,  Method_System_Collections_Generic_List<Vector4>_set_Item__);
									if ((this.main == null) || (__this_01 = this.main.uv, __this_01 == null)) goto LAB_02ca0bcc;
									fVar3 = fVar35;
									if (uVar29 < 2) {
										fVar3 = 0.0;
									}
									fVar33 = 0.01;
									if (1 < uVar29 - 1) {
										fVar33 = 0.0;
									}
									value_05.y = fVar3;
									value_05.x = fVar33;
									System_Collections_Generic_List<Vector2>.set_Item(__this_01,iVar10 + uVar29,value_05,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
									uVar29 = uVar29 + 1;
								} while (uVar29 != 4);
								pWVar26 = this.barThumb;
								if (pWVar26 != null) {
									(pWVar26.pos).x = 0.4;
									(pWVar26.pos).y = fVar32;
									pWVar26 = this.barThumb;
									if (pWVar26 != null) {
										(pWVar26.size).x = 0.01;
										(pWVar26.size).y = fVar35;
										pWVar22 = this.main;
										if ((pWVar22 != null) && (pWVar22.mesh != null)) {
											UnityEngine_Mesh.SetVertices(pWVar22.mesh,pWVar22.pos);
											pWVar22 = this.main;
											if ((pWVar22 != null) && (pWVar22.mesh != null)) {
												UnityEngine_Mesh.SetUVs(pWVar22.mesh,0,pWVar22.uv);
												pWVar22 = this.main;
												if ((pWVar22 != null) && (pUVar16 = pWVar22.mesh, pUVar16 != null)) {
													pSVar15 = pWVar22.rect;
													uVar34 = FUN_0323519c(pSVar15, Method_UnityEngine_NoAllocHelpers_SafeLength<Vector4>__);
													pMVar17 = Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__;
													if (*(long *)(Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__ + 0x38) == 0) {
														func_0x02600a0c(&UnityEngine_Debug_TypeInfo,1,4,pSVar15,0,uVar34,0);
														func_0x02600a0c(&"The uv index is invalid. Must be in the range 0 to 7.");
														if (*(long *)(pMVar17 + 0x38) == 0) {
															func_0x025e3510(pMVar17);
														}
													}
													uVar11 = FUN_05448fc0(1,0);
													FUN_03224c80(pUVar16,uVar11,0,4,pSVar15,0,uVar34,0, *(undefined8 *)(*(long *)(pMVar17 + 0x38) + 8));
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
		LAB_02ca0bcc:
		ThrowNullReferenceException();
	}

	private void LayoutTiles()
	{
		long lVar1;
		Il2CppObject *pIVar2;
		UnityEngine_Vector4_o UVar3;
		undefined4 *puVar4;
		undefined1 auVar5 [12];
		bool bVar6;
		Wardraft_CargoPlane_ArsenalMirrorPanel_c *pWVar7;
		bool bVar8;
		char cVar9;
		bool bVar10;
		bool bVar11;
		bool bVar12;
		int iVar13;
		int iVar14;
		Wardraft_CargoPlane_ArsenalMirrorPanel_o *__this_00;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *item;
		System_String_o *pSVar15;
		TMPro_TextMeshPro_o *pTVar16;
		System_Collections_Generic_List_ArsenalMirrorPanel_El__o *pSVar17;
		Il2CppObject *pIVar18;
		Wardraft_Arsenal_ArsenalItemDefinition_o *it;
		System_String_o *pSVar19;
		long *plVar20;
		System_Collections_Generic_List_ArsenalItemDefinition__o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *pMVar21;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *in_x2;
		UnityEngine_Material_o *in_x4;
		MethodInfo *in_x5;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar22;
		UnityEngine_Color_o *pUVar23;
		System_Collections_Generic_List_Vector3__o *pSVar24;
		System_Collections_Generic_List_Vector2__o *pSVar25;
		System_Collections_Generic_List_Color__o *pSVar26;
		System_Collections_Generic_List_int__o *pSVar27;
		float *pfVar28;
		float *pfVar29;
		Wardraft_CargoPlane_ArsenalMirrorPanel_StaticFields *pWVar30;
		float *pfVar31;
		void *pvVar32;
		uint uVar33;
		UnityEngine_Mesh_o *__this_02;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *b;
		UnityEngine_Transform_o *pUVar34;
		TMPro_TextMeshPro_o **ppTVar35;
		Il2CppClass *pIVar36;
		UnityEngine_Object_o *pUVar37;
		Wardraft_Arsenal_ArsenalItemDefinition_o *x;
		Il2CppObject *pIVar38;
		undefined4 uVar39;
		undefined4 uVar40;
		ulong uVar41;
		undefined4 uVar44;
		undefined1 auVar42 [16];
		UnityEngine_Color_o UVar43;
		undefined4 uVar45;
		undefined4 uVar46;
		float fVar47;
		float fVar48;
		UnityEngine_Quaternion_o value;
		UnityEngine_Vector2_o size;
		UnityEngine_Vector2_o size_00;
		UnityEngine_Vector2_o size_01;
		UnityEngine_Vector2_o UVar49;
		UnityEngine_Vector2_o size_02;
		UnityEngine_Vector2_o size_03;
		UnityEngine_Vector2_o pos;
		UnityEngine_Vector2_o pos_00;
		UnityEngine_Vector2_o pos_01;
		UnityEngine_Vector2_o c;
		undefined4 uStack_168;
		undefined4 uStack_164;
		uint uStack_160;
		float fStack_15c;
		float fStack_158;
		undefined4 uStack_154;
		undefined8 uStack_150;
		undefined8 uStack_148;
		float fStack_138;
		float fStack_134;
		float *pfStack_130;
		float *pfStack_128;
		float *pfStack_120;
		UnityEngine_Color_o *pUStack_118;
		ulong uStack_110;
		undefined8 uStack_108;
		ulong uStack_100;
		undefined8 uStack_f8;
		Il2CppObject *pIStack_f0;
		float fStack_e4;
		float fStack_e0;
		float fStack_dc;
		float fStack_d8;
		float fStack_d4;
		float fStack_d0;
		undefined4 uStack_cc;
		undefined8 uStack_c8;
		UnityEngine_Bounds_o UStack_c0;
		int iStack_a4;

		iStack_a4 = 0;
		__this_00 = this.tiles;
		if (__this_00 != null) {
			pUStack_118 = &this.textColor;
			pfStack_120 = &(this.textColor).b;
			pfStack_128 = &(this.textColor).g;
			pfStack_130 = &(this.textColor).a;
			fStack_d0 = 0.176;
			fStack_d4 = 0.026;
			fStack_d8 = 0.16999999;
			fStack_dc = 0.02;
			fStack_e0 = 0.168;
			fStack_e4 = 0.036;
			do {
				if (this.shown == null) break;
				iVar13 = *(int *)&__this_00.m_CancellationTokenSource;
				if (this.shown._size <= iVar13) {
					if (iVar13 < 1) goto LAB_02c9ec60;
					fStack_134 = 0.195;
					fStack_138 = -0.304;
					uStack_148 = 0x3dae147b3dae147b;
					uStack_150 = 0x3cf5c28f00000000;
					uStack_154 = 0x3f99999a;
					fStack_15c = 0.03;
					pIVar38 = 0x0;
					uVar33 = 0;
					uStack_160 = 0x3e7a35dd;
					pIStack_f0 = 0x0;
					fStack_158 = 1.4;
					uStack_164 = 0x3d4ccccd;
					uStack_168 = 0x3c449ba6;
					uVar41 = NEON_fmov(0x3f800000,4);
					goto LAB_02c9e570;
				}
				b = this.list;
				iStack_a4 = iVar13;
				item = Wardraft_CargoPlane_ArsenalMirrorPanel.NewEl(__this_00,b,iVar13 + 1000, UnityEngine_Vector2.zeroVector, (UnityEngine_Vector2_o)0x3e51eb853e408312,true,in_x4);
				pUVar34 = this.scrollRoot;
				pSVar15 = System_Int32.ToString((int)&iStack_a4);
				pSVar15 = System_String.Concat("Tile",pSVar15);
				UVar43 = this.textColor;
				pUVar37 = this.listTextMat;
				UVar49 = UnityEngine_Vector2.zeroVector;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = UnityEngine_Object.op_Inequality(pUVar37,null);
				lVar1 = 0x1b0;
				if (!bVar10) {
					lVar1 = 0x1a8;
				}
				size.y = fStack_d4;
				size.x = fStack_d0;
				pTVar16 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,pUVar34,pSVar15,UVar49,size,0x202,UVar43, *(UnityEngine_Material_o **)((long)&this.klass + lVar1),in_x5);
				if (item == null) break;
				item.label = pTVar16;
				func_0x026009b8();
				pUVar34 = this.scrollRoot;
				pSVar15 = System_Int32.ToString((int)&iStack_a4);
				pSVar15 = System_String.Concat("TileSub",pSVar15);
				UVar43 = this.dimTextColor;
				pUVar37 = this.listTextMat;
				UVar49 = UnityEngine_Vector2.zeroVector;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = UnityEngine_Object.op_Inequality(pUVar37,null);
				lVar1 = 0x1b0;
				if (!bVar10) {
					lVar1 = 0x1a8;
				}
				size_00.y = fStack_dc;
				size_00.x = fStack_d8;
				pTVar16 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,pUVar34,pSVar15,UVar49,size_00,0x202,UVar43, *(UnityEngine_Material_o **)((long)&this.klass + lVar1),in_x5);
				item.sub = pTVar16;
				func_0x026009b8();
				pUVar34 = this.scrollRoot;
				pSVar15 = System_Int32.ToString((int)&iStack_a4);
				pSVar15 = System_String.Concat("TileStamp",pSVar15);
				UVar49 = UnityEngine_Vector2.zeroVector;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar37 = this.listTextMat;
				UVar43 = Wardraft_CargoPlane_ArsenalMirrorPanel.OwnedStamp;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = UnityEngine_Object.op_Inequality(pUVar37,null);
				lVar1 = 0x1b0;
				if (!bVar10) {
					lVar1 = 0x1a8;
				}
				in_x4 = *(UnityEngine_Material_o **)((long)&this.klass + lVar1);
				size_01.y = fStack_e4;
				size_01.x = fStack_e0;
				pTVar16 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,pUVar34,pSVar15,UVar49,size_01,0x202,UVar43,in_x4,in_x5);
				ppTVar35 = &item.stamp;
				*ppTVar35 = pTVar16;
				func_0x026009b8(ppTVar35);
				if (*ppTVar35 == null) break;
				TMPro_TMP_Text.set_fontStyle(*ppTVar35,1);
				if (*ppTVar35 == null) break;
				in_x2 = 0x1;
				TMPro_TMP_Text.SetText(*ppTVar35,"OWNED",true);
				pMVar21 = Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_Add__;
				pSVar17 = this.tiles;
				if (pSVar17 == null) break;
				pWVar22 = pSVar17._items;
				pSVar17._version = pSVar17._version + 1;
				if (pWVar22 == null) break;
				uVar33 = pSVar17._size;
				if (uVar33 < (uint)pWVar22.Length) {
					pSVar17._size = uVar33 + 1;
					pWVar22[(int)uVar33] = item;
					func_0x026009b8(pWVar22.m_Items + (int)uVar33,item);
				}
				else {
					in_x2 = *(MethodInfo **)(*(long *)(*(long *)(pMVar21 + 0x20) + 0xc0) + 0x70);
					System_Collections_Generic_List<object>.AddWithResize(pSVar17,item, in_x2);
				}
				__this_00 = this.tiles;
			} while (__this_00 != null);
		}
		goto LAB_02c9efa0;
		while( true ) {
			__this_00 = this.tiles;
			if (__this_00 == null) goto LAB_02c9efa0;
			uVar33 = uVar33 + 1;
			if (*(int *)&__this_00.m_CancellationTokenSource <= (int)uVar33) break;
		LAB_02c9e570:
			in_x2 = Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__;
			pIVar18 = System_Collections_Generic_List<object>.get_Item(__this_00,uVar33,  Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__);
			if ((this.shown == null) || (pIVar18 == null)) goto LAB_02c9efa0;
			iVar13 = this.shown._size;
			pIVar36 = pIVar18[6].klass;
			*(bool *)((long)&pIVar18[1].monitor + 1) = (int)uVar33 < iVar13;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pIVar36,(int)uVar33 < iVar13,in_x2);
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pIVar18[6].monitor,(int)uVar33 < iVar13,in_x2);
			if ((int)uVar33 < iVar13) {
				if (this.shown == null) goto LAB_02c9efa0;
				it =  System_Collections_Generic_List<object>.get_Item(this.shown,uVar33,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
				*(float *)((long)&pIVar18[1].monitor + 4) = (float)(uVar33 & 3) * fStack_134 + fStack_138;
				*(float *)&pIVar18[2].klass = (float)(uVar33 >> 2) * -0.215 + 0.1075;
				*(undefined8 *)((long)&pIVar18[2].klass + 4) = 0x3e51eb853e408312;
				pMVar21 = extraout_x1;
				UVar3 = UnityEngine_Vector4.zeroVector;
				pIVar18[8].klass = UVar3._8_8_;
				pIVar18[7].monitor = UVar3._0_8_;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_01;
				}
				iVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel.IconFor(it,pMVar21);
				*(int *)((long)&pIVar18[1].klass + 4) = iVar13;
				*(undefined8 *)((long)&pIVar18[3].klass + 4) = uStack_148;
				*(undefined8 *)((long)&pIVar18[2].monitor + 4) = uStack_150;
				pUVar37 = this.thumbMesh;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = UnityEngine_Object.op_Inequality(pUVar37,null);
				if (bVar10) {
					if (it == null) goto LAB_02c9efa0;
					if (0.0 < (it.thumbRect).z) {
						pvVar32 = *(void **)&it.thumbRect;
						pIVar18[8].klass = *(Il2CppClass **)&(it.thumbRect).z;
						pIVar18[7].monitor = pvVar32;
						*(undefined4 *)((long)&pIVar18[1].klass + 4) = 0xffffffff;
					}
				}
				pIVar36 = pIVar18[6].klass;
				fVar48 = *(float *)((long)&pIVar18[1].monitor + 4);
				fVar47 = *(float *)&pIVar18[2].klass;
				pMVar21 = extraout_x1_02;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_03;
				}
				pos.x = fVar48 + 0.0;
				pos.y = fVar47 + -0.05;
				UVar49.y = fStack_d4;
				UVar49.x = fStack_d0;
				Wardraft_CargoPlane_ArsenalMirrorPanel.Place(pIVar36,pos,UVar49,pMVar21);
				pos_00.x = *(float *)((long)&pIVar18[1].monitor + 4) + 0.0;
				pos_00.y = *(float *)&pIVar18[2].klass + -0.08;
				size_02.y = fStack_dc;
				size_02.x = fStack_d8;
				Wardraft_CargoPlane_ArsenalMirrorPanel.Place(pIVar18[6].monitor,pos_00,size_02,method_00);
				if (it == null) goto LAB_02c9efa0;
				pSVar15 = "";
				if (it.category == 4) {
					pSVar15 = it.gunKey;
					pMVar21 = extraout_x1_04;
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar21 = extraout_x1_05;
					}
					pSVar15 = Wardraft_CargoPlane_ArsenalMirrorPanel.GunName(pSVar15,pMVar21);
				}
				pIVar36 = pIVar18[6].klass;
				bVar10 = System_String.op_Inequality(pSVar15,"");
				if (bVar10) {
					if (it.displayName == null) goto LAB_02c9efa0;
					iVar13 = System_String.IndexOf(it.displayName,pSVar15,5);
					if (-1 < iVar13) goto LAB_02c9e7bc;
					pSVar15 = System_String.Concat(it.displayName," ",pSVar15);
				}
				else {
		LAB_02c9e7bc:
					pSVar15 = it.displayName;
				}
				if (pIVar36 == null) goto LAB_02c9efa0;
				TMPro_TMP_Text.SetText(pIVar36,pSVar15,true);
				*(undefined1 *)((long)&pIVar18[8].monitor + 5) = 0;
				pSVar15 = it.id;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar15);
				if (bVar10) {
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = Wardraft_Arsenal_ArsenalStore.IsEquipped(it);
				}
				else {
					bVar11 = false;
				}
				pSVar19 = "OWNED";
				pSVar15 = "EQUIPPED";
				bVar8 = this.view == 1;
				if ((this.view == 2) || (it.category == 6)) {
					pSVar15 = Wardraft_Arsenal_DraftsStore.PriceText(it);
					uStack_100._0_4_ = pUStack_118.r;
					uStack_100._4_4_ = pUStack_118.g;
					uStack_110 = *(ulong *)pfStack_120;
					uStack_108 = 0;
					uStack_f8 = 0;
					pSVar19 = Wardraft_Arsenal_DraftsStore.PackLabel(it.realMoneySku);
					if (pSVar19 == null) goto LAB_02c9efa0;
					if (0 < pSVar19._stringLength) {
						pSVar15 = System_String.Concat(pSVar15,"  <color=#53FFA5>",pSVar19,"</color>");
					}
		LAB_02c9e8cc:
					bVar6 = false;
					pSVar19 = pSVar15;
				}
				else {
					if (bVar10 && bVar8) {
						if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar30 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields;
						if (bVar11 != false) {
							uVar40 = (pWVar30.TagGreen).r;
							uVar44 = (pWVar30.TagGreen).g;
							uVar45 = (pWVar30.TagGreen).b;
							uVar46 = (pWVar30.TagGreen).a;
							bVar6 = true;
							uStack_100 = CONCAT44((float)uVar44 * 0.8,(float)uVar40 * 0.8);
							uStack_110 = CONCAT44((float)uVar46 * 0.8,(float)uVar45 * 0.8);
							uStack_108 = 0;
							uStack_f8 = 0;
							pSVar19 = pSVar15;
							goto LAB_02c9e8d0;
						}
						uStack_100._0_4_ = (pWVar30.DimTag).r;
						uStack_100._4_4_ = (pWVar30.DimTag).g;
						uStack_110._0_4_ = (pWVar30.DimTag).b;
						uStack_110._4_4_ = (pWVar30.DimTag).a;
						bVar6 = true;
					}
					else {
						if (bVar11 != false) {
							if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar30 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields;
							uStack_100._0_4_ = (pWVar30.TagGreen).r;
							uStack_100._4_4_ = (pWVar30.TagGreen).g;
							uStack_110._0_4_ = (pWVar30.TagGreen).b;
							uStack_110._4_4_ = (pWVar30.TagGreen).a;
							uStack_108 = 0;
							uStack_f8 = 0;
							goto LAB_02c9e8cc;
						}
						if (bVar10) {
							bVar6 = false;
							uStack_100 = uVar41;
							uStack_110 = uVar41;
						}
						else {
							pSVar19 = Wardraft_Arsenal_Wallet.Format((long)it.price);
							if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo);
							}
							pWVar30 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields;
							bVar6 = false;
							uStack_100._0_4_ = (pWVar30.TagGold).r;
							uStack_100._4_4_ = (pWVar30.TagGold).g;
							uStack_110._0_4_ = (pWVar30.TagGold).b;
							uStack_110._4_4_ = (pWVar30.TagGold).a;
							*(undefined1 *)((long)&pIVar18[8].monitor + 5) = 1;
						}
					}
					uStack_108 = 0;
					uStack_f8 = 0;
				}
		LAB_02c9e8d0:
				if (this.view == 1) {
					x = this.selected;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar12 = UnityEngine_Object.op_Equality(x,it);
				}
				else {
					bVar12 = (bool)(bVar11 & this.view == 0);
				}
				if (pIVar18[6].monitor == null) goto LAB_02c9efa0;
				in_x2 = 0x1;
				TMPro_TMP_Text.SetText(pIVar18[6].monitor,pSVar19,true);
				plVar20 = pIVar18[6].monitor;
				if (plVar20 == (long *)0x0) goto LAB_02c9efa0;
				auVar42._8_8_ = uStack_f8;
				auVar42._0_8_ = uStack_100;
				(**(code **)(*plVar20 + 0x2a8)) (auVar42,uStack_100 >> 0x20,uStack_110,uStack_110 >> 0x20,plVar20, *(undefined8 *)(*plVar20 + 0x2b0));
				pIVar36 = pIVar18[6].klass;
				pUVar23 = pUStack_118;
				pfVar28 = pfStack_128;
				pfVar29 = pfStack_120;
				pfVar31 = pfStack_130;
				if (bVar6) {
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar30 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields;
					pUVar23 = &pWVar30.DimName;
					pfVar28 = &(pWVar30.DimName).g;
					pfVar29 = &(pWVar30.DimName).b;
					pfVar31 = &(pWVar30.DimName).a;
				}
				if (pIVar36 == null) goto LAB_02c9efa0;
				pvVar32 = (pIVar36._1).image;
				(**(code **)((long)pvVar32 + 0x2a8)) (pUVar23.r,*pfVar28,*pfVar29,*pfVar31,pIVar36, *(undefined8 *)((long)pvVar32 + 0x2b0));
				pIVar2 = pIVar18;
				if (bVar12 == false) {
					pIVar2 = pIVar38;
				}
				*(bool *)((long)&pIVar18[1].monitor + 2) = bVar12;
				if (bVar12 == false) {
					if (pIVar18 == null) goto LAB_02c9efa0;
					puVar4 = &uStack_168;
					if (!bVar6) {
						puVar4 = &uStack_164;
					}
					*(undefined4 *)((long)&pIVar18[3].monitor + 4) = *puVar4;
					uVar39 = 0x3ea3d70a;
					pIStack_f0 = pIVar18;
					if (!bVar6) {
						uVar39 = 0x3f333333;
					}
				}
				else {
					if (pIVar2 == null) goto LAB_02c9efa0;
					*(undefined4 *)((long)&pIVar2[3].monitor + 4) = 0x3e0f5c29;
					uVar39 = uStack_154;
				}
				*(undefined4 *)&pIVar18[4].klass = uVar39;
				if (bVar11 == false) {
					cVar9 = false;
				}
				else {
					cVar9 = this.view == 0;
				}
				*(char *)((long)&pIVar18[5].monitor + 4) = cVar9;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					cVar9 = *(char *)((long)&pIVar18[5].monitor + 4);
				}
				pWVar7 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo;
				UVar43 = Wardraft_CargoPlane_ArsenalMirrorPanel.TagGreen;
				*(long *)((long)&pIVar18[5].klass + 4) = UVar43._8_8_;
				*(long *)((long)&pIVar18[4].monitor + 4) = UVar43._0_8_;
				if (cVar9 != '\0') {
					fVar47 = *(float *)&pIVar18[4].klass;
					*(undefined4 *)((long)&pIVar18[3].monitor + 4) = 0x3ca3d70a;
					if (fVar47 <= fStack_158) {
						fVar47 = fStack_158;
					}
					*(float *)&pIVar18[4].klass = fVar47;
				}
				pIVar36 = pIVar18[7].klass;
				if ((pWVar7._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pIVar36,bVar10 && bVar8,in_x2);
				pIVar38 = pIVar2;
				if (bVar10 && bVar8) {
					pIVar36 = pIVar18[7].klass;
					fVar48 = *(float *)((long)&pIVar18[1].monitor + 4);
					fVar47 = *(float *)&pIVar18[2].klass;
					pMVar21 = extraout_x1_06;
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar21 = extraout_x1_07;
					}
					pos_01.x = fVar48 + 0.0;
					pos_01.y = fVar47 + fStack_15c;
					size_03.y = fStack_e4;
					size_03.x = fStack_e0;
					Wardraft_CargoPlane_ArsenalMirrorPanel.Place(pIVar36,pos_01,size_03,pMVar21);
					if (pIVar18[7].klass == null) goto LAB_02c9efa0;
					pUVar34 = TMPro_TextMeshPro.get_transform(pIVar18[7].klass);
					auVar5._4_8_ = 0;
					auVar5._0_4_ = uStack_160;
					value = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar5 << 0x40));
					if (pUVar34 == null) goto LAB_02c9efa0;
					UnityEngine_Transform.set_localRotation(pUVar34,value);
				}
			}
			else {
				pIVar36 = pIVar18[7].klass;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pIVar36,false,in_x2);
			}
		}
		LAB_02c9ec60:
		Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildBatch(this,this.list,in_x2);
		pUVar37 = this.thumbMesh;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar10 = UnityEngine_Object.op_Inequality(pUVar37,null);
		if (!bVar10) {
			return;
		}
		pSVar24 = this.tPos;
		if (pSVar24 != null) {
			pSVar24._size = 0;
			pSVar24._version = pSVar24._version + 1;
			pSVar25 = this.tUv;
			if (pSVar25 != null) {
				pSVar25._size = 0;
				pSVar25._version = pSVar25._version + 1;
				pSVar26 = this.tCol;
				if (pSVar26 != null) {
					pUVar23 = &this.thumbColor;
					auVar42 = NEON_fmov(0x3f800000,4);
					uStack_c8 = auVar42._8_8_;
					fStack_d0 = auVar42._0_4_;
					uStack_cc = auVar42._4_4_;
					pSVar26._size = 0;
					pSVar26._version = pSVar26._version + 1;
					(this.thumbColor).b = (float)(int)uStack_c8;
					(this.thumbColor).a = (float)(int)((ulong)uStack_c8 >> 0x20);
					pUVar23.r = (float)(int)auVar42._0_8_;
					pUVar23.g = (float)(int)((ulong)auVar42._0_8_ >> 0x20);
					pSVar27 = this.tTris;
					if (pSVar27 != null) {
						pSVar27._size = 0;
						pSVar27._version = pSVar27._version + 1;
						pSVar17 = this.tiles;
						if (pSVar17 != null) {
							iVar13 = 0;
							do {
								if (pSVar17._size <= iVar13) {
									if (this.thumbMesh != null) {
										UnityEngine_Mesh.Clear(this.thumbMesh);
										if (this.thumbMesh != null) {
											UnityEngine_Mesh.SetVertices(this.thumbMesh,this.tPos);
											if (this.thumbMesh != null) {
												UnityEngine_Mesh.SetUVs(this.thumbMesh,0,this.tUv);
												if (this.thumbMesh != null) {
													UnityEngine_Mesh.SetColors(this.thumbMesh,this.tCol);
													if (this.thumbMesh != null) {
														UnityEngine_Mesh.SetTriangles(this.thumbMesh,this.tTris,0);
														__this_02 = this.thumbMesh;
														iVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_01);
														iVar14 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_02);
														if (__this_02 != null) {
															UStack_c0.m_Center.z = 0.0;
															UStack_c0.m_Extents.x = 0.48000002;
															UStack_c0.m_Center.y = (float)-iVar13 * 0.215 * 0.5;
															UStack_c0.m_Extents.y = ((float)iVar14 * 0.215 + 0.92) * 0.5;
															UStack_c0.m_Center.x = 0.0;
															UStack_c0.m_Extents.z = 0.025;
															UnityEngine_Mesh.set_bounds(__this_02,&UStack_c0);
															if ((this.tPos != null) && (this.thumbR != null)) {
																UnityEngine_Renderer.set_enabled(this.thumbR, 0 < this.tPos._size);
																if (this.tPos != null)
																{
																	iVar14 = this.tPos._size;
																	iVar13 = iVar14 + 3;
																	if (-1 < iVar14) {
																		iVar13 = iVar14;
																	}
																	this._ThumbCount_k__BackingField = iVar13 >> 2;
																	return;
																}
															}
														}
													}
												}
											}
										}
									}
									break;
								}
								pIVar38 = System_Collections_Generic_List<object>.get_Item(pSVar17,iVar13,  Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__);
								if (pIVar38 == null) break;
								if ((*(char *)((long)&pIVar38[1].monitor + 1) != '\0') && (0.0 < *(float *)&pIVar38[8].klass)) {
									UVar43.g = (float)uStack_cc;
									UVar43.r = fStack_d0;
									UVar43.b = (float)(undefined4)uStack_c8;
									UVar43.a = (float)uStack_c8._4_4_;
									pMVar21 = extraout_x1_08;
									if (this.view == 1) {
										__this_01 = this.shown;
										if (__this_01 == null) break;
										UVar43.b = (float)(undefined4)uStack_c8;
										UVar43.a = (float)uStack_c8._4_4_;
										if (iVar13 < __this_01._size) {
											pIVar18 = System_Collections_Generic_List<object>.get_Item(__this_01, iVar13, Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
											if (pIVar18 == null) break;
											pSVar15 = pIVar18[1].monitor;
											if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo);
											}
											bVar10 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar15);
											UVar43.g = (float)uStack_cc;
											UVar43.r = fStack_d0;
											UVar43.b = (float)(undefined4)uStack_c8;
											UVar43.a = (float)uStack_c8._4_4_;
											pMVar21 = extraout_x1_09;
											if (bVar10) {
												if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0)
												{
													func_0x02600b6c();
													pMVar21 = extraout_x1_10;
												}
												UVar43 = Wardraft_CargoPlane_ArsenalMirrorPanel. OwnedThumb;
											}
										}
										if (this == null) break;
									}
									(this.thumbColor).b = (float)(int)UVar43._8_8_;
									(this.thumbColor).a = (float)(int)((ulong)UVar43._8_8_ >> 0x20);
									(this.thumbColor).r = (float)(int)UVar43._0_8_;
									(this.thumbColor).g = (float)(int)((ulong)UVar43._0_8_ >> 0x20);
									c.x = *(float *)((long)&pIVar38[1].monitor + 4) + 0.0;
									c.y = *(float *)&pIVar38[2].klass + 0.032;
									Wardraft_CargoPlane_ArsenalMirrorPanel.AddThumbQuad(this,c,0.066,*&pIVar38[7].monitor,-0.0028, pMVar21);
									(this.thumbColor).b = (float)(undefined4)uStack_c8;
									(this.thumbColor).a = (float)uStack_c8._4_4_;
									pUVar23.r = fStack_d0;
									pUVar23.g = (float)uStack_cc;
								}
								pSVar17 = this.tiles;
								iVar13 = iVar13 + 1;
							} while (pSVar17 != null);
						}
					}
				}
			}
		}
		LAB_02c9efa0:
		ThrowNullReferenceException();
	}

	private void AddThumbQuad(Vector2 c, float h, Vector4 r, float z)
	{
		uint uVar1;
		uint uVar2;
		UnityEngine_Color_o item;
		MethodInfo *pMVar3;
		System_Collections_Generic_List_Vector3__o *pSVar4;
		System_Collections_Generic_List_Vector2__o *pSVar5;
		System_Collections_Generic_List_Color__o *__this_00;
		System_Collections_Generic_List_int__o *__this_01;
		UnityEngine_Vector3_array *pUVar6;
		UnityEngine_Vector2_array *pUVar7;
		System_Int32_array *pSVar8;
		UnityEngine_Color_array *pUVar9;
		int iVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o item_00;
		UnityEngine_Vector3_o item_01;
		UnityEngine_Vector3_o item_02;
		UnityEngine_Vector3_o item_03;
		UnityEngine_Vector2_o item_04;
		UnityEngine_Vector2_o item_05;
		UnityEngine_Vector2_o item_06;

		fVar13 = r.y;
		fVar11 = r.x;
		pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
		pSVar4 = this.tPos;
		if (pSVar4 != null) {
			uVar1 = pSVar4._size;
			pUVar6 = pSVar4._items;
			pSVar4._version = pSVar4._version + 1;
			if (pUVar6 != null) {
				fVar15 = c.x - h;
				fVar14 = c.y - h;
				if (uVar1 < (uint)pUVar6.Length) {
					pSVar4._size = uVar1 + 1;
					pUVar6[(int)uVar1].x = fVar15;
					pUVar6[(int)uVar1].y = fVar14;
					pUVar6[(int)uVar1].z = z;
				}
				else {
					item_00.y = fVar14;
					item_00.x = fVar15;
					item_00.z = z;
					System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,item_00, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
				pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
				pSVar4 = this.tPos;
				if (pSVar4 != null) {
					pUVar6 = pSVar4._items;
					pSVar4._version = pSVar4._version + 1;
					if (pUVar6 != null) {
						uVar2 = pSVar4._size;
						fVar12 = c.x + h;
						if (uVar2 < (uint)pUVar6.Length) {
							pSVar4._size = uVar2 + 1;
							pUVar6[(int)uVar2].x = fVar12;
							pUVar6[(int)uVar2].y = fVar14;
							pUVar6[(int)uVar2].z = z;
						}
						else {
							item_01.y = fVar14;
							item_01.x = fVar12;
							item_01.z = z;
							System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,item_01, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						}
						pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
						pSVar4 = this.tPos;
						if (pSVar4 != null) {
							pUVar6 = pSVar4._items;
							pSVar4._version = pSVar4._version + 1;
							if (pUVar6 != null) {
								uVar2 = pSVar4._size;
								fVar14 = c.y + h;
								if (uVar2 < (uint)pUVar6.Length) {
									pSVar4._size = uVar2 + 1;
									pUVar6[(int)uVar2].x = fVar12;
									pUVar6[(int)uVar2].y = fVar14;
									pUVar6[(int)uVar2].z = z;
								}
								else {
									item_02.y = fVar14;
									item_02.x = fVar12;
									item_02.z = z;
									System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,item_02, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
								}
								pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
								pSVar4 = this.tPos;
								if (pSVar4 != null) {
									pUVar6 = pSVar4._items;
									pSVar4._version = pSVar4._version + 1;
									if (pUVar6 != null) {
										uVar2 = pSVar4._size;
										if (uVar2 < (uint)pUVar6.Length) {
											pSVar4._size = uVar2 + 1;
											pUVar6[(int)uVar2].x = fVar15;
											pUVar6[(int)uVar2].y = fVar14;
											pUVar6[(int)uVar2].z = z;
										}
										else {
											item_03.y = fVar14;
											item_03.x = fVar15;
											item_03.z = z;
											System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,item_03, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
										}
										pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
										pSVar5 = this.tUv;
										if (pSVar5 != null) {
											pUVar7 = pSVar5._items;
											pSVar5._version = pSVar5._version + 1;
											if (pUVar7 != null) {
												uVar2 = pSVar5._size;
												if (uVar2 < (uint)pUVar7.Length) {
													pSVar5._size = uVar2 + 1;
													pUVar7[(int)uVar2].x = fVar11;
													pUVar7[(int)uVar2].y = fVar13;
												}
												else {
													System_Collections_Generic_List<Vector2>.AddWithResize(pSVar5,r._0_8_, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
												}
												pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
												pSVar5 = this.tUv;
												if (pSVar5 != null) {
													pUVar7 = pSVar5._items;
													pSVar5._version = pSVar5._version + 1;
													if (pUVar7 != null) {
														uVar2 = pSVar5._size;
														fVar14 = fVar11 + r.z;
														if (uVar2 < (uint)pUVar7.Length) {
															pSVar5._size = uVar2 + 1;
															pUVar7[(int)uVar2].x = fVar14;
															pUVar7[(int)uVar2].y = fVar13;
														}
														else {
															item_04.y = fVar13;
															item_04.x = fVar14;
															System_Collections_Generic_List<Vector2>.AddWithResize(pSVar5,item_04, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
														}
														pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
														pSVar5 = this.tUv;
														if (pSVar5 != null) {
															pUVar7 = pSVar5._items;
															pSVar5._version = pSVar5._version + 1;
															if (pUVar7 != null) {
																uVar2 = pSVar5._size;
																fVar13 = fVar13 + r.w;
																if (uVar2 < (uint)pUVar7.Length) {
																	pSVar5._size = uVar2 + 1;
																	pUVar7[(int)uVar2].x = fVar14;
																	pUVar7[(int)uVar2].y = fVar13;
																}
																else {
																	item_05.y = fVar13;
																	item_05.x = fVar14;
																	System_Collections_Generic_List<Vector2>.AddWithResize(pSVar5,item_05, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																}
																pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
																pSVar5 = this.tUv;
																if (pSVar5 != null) {
																	pUVar7 = pSVar5._items;
																	pSVar5._version = pSVar5._version + 1;
																	if (pUVar7 != null) {
																		uVar2 = pSVar5._size;
																		if (uVar2 < (uint)pUVar7.Length) {
																			pSVar5._size = uVar2 + 1;
																			pUVar7[(int)uVar2].x = fVar11;
																			pUVar7[(int)uVar2].y = fVar13;
																		}
																		else {
																			item_06.y = fVar13;
																			item_06.x = fVar11;
																			System_Collections_Generic_List<Vector2>.AddWithResize(pSVar5,item_06, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																		}
																		iVar10 = 4;
																		do {
																			pMVar3 = Method_System_Collections_Generic_List<Color>_Add__;
																			__this_00 = this.tCol;
																			if (__this_00 == null) goto LAB_02ca2718;
																			fVar11 = (this.thumbColor).r;
																			fVar13 = (this.thumbColor).g;
																			fVar14 = (this.thumbColor).b;
																			fVar15 = (this.thumbColor).a;
																			item = this.thumbColor;
																			pUVar9 = __this_00._items;
																			__this_00._version = __this_00._version + 1;
																			if (pUVar9 == null) goto LAB_02ca2718;
																			uVar2 = __this_00._size;
																			if (uVar2 < (uint)pUVar9.Length) {
																				__this_00._size = uVar2 + 1;
																				pUVar9[(int)uVar2].r = fVar11;
																				pUVar9[(int)uVar2].g = fVar13;
																				pUVar9[(int)uVar2].b = fVar14;
																				pUVar9[(int)uVar2].a = fVar15;
																			}
																			else {
																				System_Collections_Generic_List<Color>.AddWithResize(__this_00,item, *(MethodInfo_34C4EC4 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																			}
																			pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																			iVar10 = iVar10 + -1;
																		} while (iVar10 != 0);
																		__this_01 = this.tTris;
																		if (__this_01 != null) {
																			pSVar8 = __this_01._items;
																			__this_01._version = __this_01._version + 1;
																			if (pSVar8 != null) {
																				uVar2 = __this_01._size;
																				if (uVar2 < (uint)pSVar8.Length) {
																					__this_01._size = uVar2 + 1;
																					pSVar8[(int)uVar2] = uVar1;
																				}
																				else {
																					System_Collections_Generic_List<int>.AddWithResize(__this_01,uVar1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																					__this_01 = this.tTris;
																					if (__this_01 == null) goto LAB_02ca2718;
																				}
																				pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																				pSVar8 = __this_01._items;
																				__this_01._version = __this_01._version + 1;
																				if (pSVar8 != null) {
																					uVar2 = __this_01._size;
																					iVar10 = uVar1 + 2;
																					if (uVar2 < (uint)pSVar8.Length) {
																						__this_01._size = uVar2 + 1;
																						pSVar8[(int)uVar2] = iVar10;
																					}
																					else {
																						System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar10, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																						__this_01 = this.tTris;
																						if (__this_01 == null) goto LAB_02ca2718;
																					}
																					pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																					pSVar8 = __this_01._items;
																					__this_01._version = __this_01._version + 1;
																					if (pSVar8 != null) {
																						uVar2 = __this_01._size;
																						if (uVar2 < (uint)pSVar8.Length) {
																							__this_01._size = uVar2 + 1;
																							pSVar8[(int)uVar2] = uVar1 + 1;
																						}
																						else {
																							System_Collections_Generic_List<int>.AddWithResize(__this_01,uVar1 + 1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																							__this_01 = this.tTris;
																							if (__this_01 == null) goto LAB_02ca2718;
																						}
																						pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																						pSVar8 = __this_01._items;
																						__this_01._version = __this_01._version + 1;
																						if (pSVar8 != null) {
																							uVar2 = __this_01._size;
																							if (uVar2 < (uint)pSVar8.Length) {
																								__this_01._size = uVar2 + 1;
																								pSVar8[(int)uVar2] = uVar1;
																							}
																							else {
																								System_Collections_Generic_List<int>.AddWithResize(__this_01,uVar1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																								__this_01 = this.tTris;
																								if (__this_01 == null) goto LAB_02ca2718;
																							}
																							pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																							pSVar8 = __this_01._items;
																							__this_01._version = __this_01._version + 1;
																							if (pSVar8 != null) {
																								uVar2 = __this_01._size;
																								if (uVar2 < (uint)pSVar8.Length) {
																									__this_01._size = uVar2 + 1;
																									pSVar8[(int)uVar2] = uVar1 + 3;
																								}
																								else {
																									System_Collections_Generic_List<int>.AddWithResize(__this_01,uVar1 + 3, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																									__this_01 = this.tTris;
																									if (__this_01 == null) goto LAB_02ca2718;
																								}
																								pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																								pSVar8 = __this_01._items;
																								__this_01._version = __this_01._version + 1;
																								if (pSVar8 != null) {
																									uVar1 = __this_01._size;
																									if (uVar1 < (uint)pSVar8.Length) {
																										__this_01._size = uVar1 + 1;
																										pSVar8[(int)uVar1] = iVar10;
																										return;
																									}
																									uVar1 = __this_01._size;
																									FUN_035f38b4(__this_01,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
																									pSVar8 = __this_01._items;
																									__this_01._size = uVar1 + 1;
																									if (pSVar8 != null) {
																										if (uVar1 < (uint)pSVar8.Length) {
																											pSVar8[(int)uVar1] = iVar10;
																											return;
																										}
																										ThrowIndexOutOfRangeException();
																									}
																									ThrowNullReferenceException();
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
		}
		LAB_02ca2718:
		ThrowNullReferenceException();
	}

	private void LayoutPopup()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		UnityEngine_GameObject_o *pUVar6;
		long *plVar7;
		long lVar8;
		System_String_o *pSVar9;
		undefined8 uVar10;
		UnityEngine_MeshRenderer_o *pUVar11;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar12;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar13;
		ulong uVar14;
		Wardraft_CargoPlane_ArsenalMirrorPanel_StaticFields *pWVar15;
		System_String_o **ppSVar16;
		System_Collections_Generic_List_Vector3__o *pSVar17;
		System_Collections_Generic_List_Vector2__o *pSVar18;
		System_Collections_Generic_List_Color__o *pSVar19;
		System_Collections_Generic_List_int__o *pSVar20;
		UnityEngine_Vector3_StaticFields *pUVar21;
		code *pcVar22;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar23;
		UnityEngine_Mesh_o *pUVar24;
		UnityEngine_Transform_o *x;
		UnityEngine_Object_o *pUVar25;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar26;
		TMPro_TextMeshPro_o *pTVar27;
		UnityEngine_Component_o *c;
		ulong uVar28;
		undefined8 unaff_x25;
		undefined8 unaff_x26;
		float fVar29;
		undefined1 auVar30 [16];
		float fVar31;
		float fVar32;
		float fVar33;
		UnityEngine_Bounds_o UStack_68;
		UnityEngine_Bounds_o UStack_48;

		UStack_48.m_Center.z = (float)unaff_x26;
		UStack_48.m_Extents.x = (float)((ulong)unaff_x26 >> 0x20);
		UStack_48.m_Extents.y = (float)unaff_x25;
		UStack_48.m_Extents.z = (float)((ulong)unaff_x25 >> 0x20);
		if (this.popOpen == false) {
			bVar2 = false;
		}
		else {
			pWVar23 = this.popItem;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar23,null);
		}
		x = this.scrollRoot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar13 = 0x0;
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			if ((this.scrollRoot == null) || (pUVar6 = UnityEngine_Component.get_gameObject(this.scrollRoot), pUVar6 == null)) goto LAB_02ca0580;
			bVar3 = UnityEngine_GameObject.get_activeSelf(pUVar6);
			if (bVar2 == bVar3) {
				if ((this.scrollRoot == null) || (pUVar6 = UnityEngine_Component.get_gameObject(this.scrollRoot), pUVar6 == null)) goto LAB_02ca0580;
				pMVar13 = 0x0;
				UnityEngine_GameObject.SetActive(pUVar6,bVar2 == false);
			}
		}
		if (this.popBox == null) goto LAB_02ca0580;
		this.popBox.on = bVar2;
		if (this.popIcon == null) goto LAB_02ca0580;
		this.popIcon.on = bVar2;
		if (this.popBack == null) goto LAB_02ca0580;
		this.popBack.on = bVar2;
		plVar7 = (long *)func_0x02600adc(TMPro_TextMeshPro___TypeInfo,6);
		if (plVar7 == (long *)0x0) goto LAB_02ca0580;
		pTVar27 = this.popName;
		if ((pTVar27 != null) && (lVar8 = func_0x02600b70(pTVar27,*(undefined8 *)(*plVar7 + 0x40)), lVar8 == 0)) {
		LAB_02ca0584:
			uVar10 = func_0x02600cac();
			FUN_02600b5c(uVar10,0);
		}
		if ((int)plVar7[3] == 0) {
		LAB_02ca057c:
			ThrowIndexOutOfRangeException();
		}
		plVar7[4] = (long)pTVar27;
		func_0x026009b8(plVar7 + 4,pTVar27);
		pTVar27 = this.popKind;
		if ((pTVar27 != null) && (lVar8 = func_0x02600b70(pTVar27,*(undefined8 *)(*plVar7 + 0x40)), lVar8 == 0)) goto LAB_02ca0584;
		if (*(uint *)(plVar7 + 3) < 2) goto LAB_02ca057c;
		plVar7[5] = (long)pTVar27;
		func_0x026009b8(plVar7 + 5,pTVar27);
		pTVar27 = this.popPrice;
		if ((pTVar27 != null) && (lVar8 = func_0x02600b70(pTVar27,*(undefined8 *)(*plVar7 + 0x40)), lVar8 == 0)) goto LAB_02ca0584;
		if (*(uint *)(plVar7 + 3) < 3) goto LAB_02ca057c;
		plVar7[6] = (long)pTVar27;
		func_0x026009b8(plVar7 + 6,pTVar27);
		pTVar27 = this.popBalance;
		if ((pTVar27 != null) && (lVar8 = func_0x02600b70(pTVar27,*(undefined8 *)(*plVar7 + 0x40)), lVar8 == 0)) goto LAB_02ca0584;
		if (*(uint *)(plVar7 + 3) < 4) goto LAB_02ca057c;
		plVar7[7] = (long)pTVar27;
		func_0x026009b8(plVar7 + 7,pTVar27);
		pTVar27 = this.popNote;
		if ((pTVar27 != null) && (lVar8 = func_0x02600b70(pTVar27,*(undefined8 *)(*plVar7 + 0x40)), lVar8 == 0)) goto LAB_02ca0584;
		if (*(uint *)(plVar7 + 3) < 5) goto LAB_02ca057c;
		plVar7[8] = (long)pTVar27;
		func_0x026009b8(plVar7 + 8,pTVar27);
		pTVar27 = this.popBackL;
		if ((pTVar27 != null) && (lVar8 = func_0x02600b70(pTVar27,*(undefined8 *)(*plVar7 + 0x40)), lVar8 == 0)) goto LAB_02ca0584;
		if (*(uint *)(plVar7 + 3) < 6) goto LAB_02ca057c;
		plVar7[9] = (long)pTVar27;
		func_0x026009b8(plVar7 + 9,pTVar27);
		if (0 < (int)plVar7[3]) {
			uVar28 = 0;
			uVar14 = plVar7[3] & 0xffffffff;
			do {
				if (uVar14 <= uVar28) goto LAB_02ca057c;
				c = plVar7[uVar28 + 4];
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(c,bVar2,pMVar13);
				uVar14 = (ulong)*(uint *)(plVar7 + 3);
				uVar28 = uVar28 + 1;
			} while ((long)uVar28 < (long)(int)*(uint *)(plVar7 + 3));
		}
		if (bVar2 == false) {
			if (this.popDrafts == null) goto LAB_02ca0580;
			pWVar26 = this.popConfirm;
			this.popDrafts.on = false;
			if (pWVar26 == null) goto LAB_02ca0580;
			pWVar26.on = false;
			pTVar27 = this.popConfirmL;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar27,false,pMVar13);
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(this.popDraftsL,false,pMVar13);
		}
		else {
			if (this.popBackL == null) goto LAB_02ca0580;
			pWVar23 = this.popItem;
			ppSVar16 = &"BACK";
			if (this.popClaim != false) {
				ppSVar16 = &"CANCEL";
			}
			TMPro_TMP_Text.SetText(this.popBackL,*ppSVar16,true);
			if (this.popClaim != false) {
				if (pWVar23 == null) goto LAB_02ca0580;
				pTVar27 = this.popName;
				pSVar9 = System_String.Concat("CLAIM THE ",pWVar23.displayName," BADGE?");
				if (pTVar27 == null) goto LAB_02ca0580;
				TMPro_TMP_Text.SetText(pTVar27,pSVar9,true);
				if (this.popKind == null) goto LAB_02ca0580;
				TMPro_TMP_Text.SetText(this.popKind,"BADGE",true);
				if (this.popPrice == null) goto LAB_02ca0580;
				TMPro_TMP_Text.SetText(this.popPrice,"FREE",true);
				pTVar27 = this.popPrice;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pTVar27 == null) goto LAB_02ca0580;
				pWVar15 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields;
				(*(pTVar27.klass.vtable)._23_set_color.methodPtr) ((pWVar15.TagGreen).r,(pWVar15.TagGreen).g,(pWVar15.TagGreen).b, (pWVar15.TagGreen).a,pTVar27,(pTVar27.klass.vtable)._23_set_color.method);
				if (this.popBalance == null) goto LAB_02ca0580;
				TMPro_TMP_Text.SetText(this.popBalance,"",true);
				if (this.popNote == null) goto LAB_02ca0580;
				pMVar13 = 0x1;
				TMPro_TMP_Text.SetText(this.popNote,"IT GOES TO YOUR LOCKER  -  YOURS FOREVER",true);
				pTVar27 = this.popNote;
				if (pTVar27 == null) goto LAB_02ca0580;
				(*(pTVar27.klass.vtable)._23_set_color.methodPtr) ((this.dimTextColor).r,(this.dimTextColor).g,(this.dimTextColor).b, (this.dimTextColor).a,pTVar27,(pTVar27.klass.vtable)._23_set_color.method);
				if (this.popConfirm == null) goto LAB_02ca0580;
				this.popConfirm.on = true;
				Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(this.popConfirmL,true,pMVar13);
				if (this.popDrafts == null) goto LAB_02ca0580;
				this.popDrafts.on = false;
				Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(this.popDraftsL,false,pMVar13);
				if (this.popIcon == null) goto LAB_02ca29d0;
				this.popIcon.cell = -1;
				pUVar25 = this.popThumbMesh;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar25,null);
				if (bVar2) {
					if (pWVar23 == null) goto LAB_02ca29d0;
					if (0.0 < (pWVar23.thumbRect).z) {
						pSVar17 = this.tPos;
						if (pSVar17 != null) {
							pSVar17._size = 0;
							pSVar17._version = pSVar17._version + 1;
							pSVar18 = this.tUv;
							if (pSVar18 != null) {
								pSVar18._size = 0;
								pSVar18._version = pSVar18._version + 1;
								pSVar19 = this.tCol;
								if (pSVar19 != null) {
									auVar30 = NEON_fmov(0x3f800000,4);
									pSVar19._size = 0;
									pSVar19._version = pSVar19._version + 1;
									(this.thumbColor).b = (float)(int)auVar30._8_8_;
									(this.thumbColor).a = (float)(int)((ulong)auVar30._8_8_ >> 0x20);
									(this.thumbColor).r = (float)(int)auVar30._0_8_;
									(this.thumbColor).g = (float)(int)((ulong)auVar30._0_8_ >> 0x20);
									pSVar20 = this.tTris;
									if (pSVar20 != null) {
										pSVar20._size = 0;
										pSVar20._version = pSVar20._version + 1;
										if (this.popIcon != null) {
											Wardraft_CargoPlane_ArsenalMirrorPanel.AddThumbQuad(this,this.popIcon.pos,0.098,pWVar23.thumbRect,-0.0035, method_01);
											if (this.popThumbMesh != null) {
												UnityEngine_Mesh.Clear(this.popThumbMesh);
												if (this.popThumbMesh != null) {
													UnityEngine_Mesh.SetVertices(this.popThumbMesh,this.tPos);
													if (this.popThumbMesh != null) {
														UnityEngine_Mesh.SetUVs(this.popThumbMesh,0,this.tUv);
														if (this.popThumbMesh != null) {
															UnityEngine_Mesh.SetTriangles(this.popThumbMesh,this.tTris,0);
															pUVar24 = this.popThumbMesh;
															if (pUVar24 != null) {
																pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
																UStack_48.m_Center.x = (pUVar21.zeroVector).x;
																UStack_48.m_Center.y = (pUVar21.zeroVector).y;
																UStack_48.m_Center.z = (pUVar21.zeroVector).z;
																UStack_48.m_Extents.x = 0.48000002;
																UStack_48.m_Extents.y = 0.51;
																UStack_48.m_Extents.z = 0.025;
																UnityEngine_Mesh.set_bounds(pUVar24,&UStack_48);
																if (this.popThumbR != null) {
																	UnityEngine_Renderer.set_enabled(this.popThumbR,true);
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
						goto LAB_02ca29d0;
					}
				}
				pWVar26 = this.popIcon;
				pMVar13 = method_01;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar13 = extraout_x1_06;
				}
				iVar5 = Wardraft_CargoPlane_ArsenalMirrorPanel.IconFor(pWVar23,pMVar13);
				if (pWVar26 == null) {
		LAB_02ca29d0:
					ThrowNullReferenceException();
				}
				pWVar26.cell = iVar5;
				pUVar25 = this.popThumbR;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar25,null);
				if (!bVar2) {
					return;
				}
				pUVar11 = this.popThumbR;
				if (pUVar11 == null) goto LAB_02ca29d0;
				goto code_r0x054440c8;
			}
			pTVar27 = this.popPrice;
			if ((pTVar27 == null) || ((*(pTVar27.klass.vtable)._23_set_color.methodPtr) ((this.textColor).r,(this.textColor).g,(this.textColor).b, (this.textColor).a,pTVar27,(pTVar27.klass.vtable)._23_set_color.method), pWVar23 == null)) goto LAB_02ca0580;
			uVar1 = pWVar23.category - 5;
			if (uVar1 < 2) {
				bVar2 = true;
			}
			else {
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar5 = Wardraft_Arsenal_ArsenalStore.get_Credits();
				bVar2 = pWVar23.price <= iVar5;
			}
			if (this.popName == null) goto LAB_02ca0580;
			TMPro_TMP_Text.SetText(this.popName,pWVar23.displayName,true);
			pTVar27 = this.popKind;
			if (pWVar23.category == 4) {
				pSVar9 = pWVar23.gunKey;
				pMVar13 = extraout_x1_00;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar13 = extraout_x1_01;
				}
				pSVar9 = Wardraft_CargoPlane_ArsenalMirrorPanel.GunName(pSVar9,pMVar13);
				pSVar9 = System_String.Concat("THIS SKIN IS ONLY FOR THE ",pSVar9,".");
			}
			else {
				pMVar13 = extraout_x1_00;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar13 = extraout_x1_02;
				}
				pSVar9 = Wardraft_CargoPlane_ArsenalMirrorPanel.KindName(pWVar23,pMVar13);
			}
			if (pTVar27 == null) goto LAB_02ca0580;
			TMPro_TMP_Text.SetText(pTVar27,pSVar9,true);
			pTVar27 = this.popPrice;
			if (uVar1 < 2) {
				pSVar9 = Wardraft_Arsenal_DraftsStore.PriceText(pWVar23);
			}
			else {
				pSVar9 = Wardraft_Arsenal_Wallet.Format((long)pWVar23.price);
				pSVar9 = System_String.Concat(pSVar9," DRAFTS");
			}
			if (pTVar27 == null) goto LAB_02ca0580;
			TMPro_TMP_Text.SetText(pTVar27,pSVar9,true);
			pTVar27 = this.popBalance;
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar5 = Wardraft_Arsenal_ArsenalStore.get_Credits();
			pSVar9 = Wardraft_Arsenal_Wallet.Format((long)iVar5);
			pSVar9 = System_String.Concat("YOU HAVE ",pSVar9," DRAFTS");
			if (pTVar27 == null) goto LAB_02ca0580;
			TMPro_TMP_Text.SetText(pTVar27,pSVar9,true);
			pTVar27 = this.popNote;
			if (uVar1 < 2) {
				if (pTVar27 == null) goto LAB_02ca0580;
				ppSVar16 = &"PAYMENT OPENS IN THE META STORE";
		LAB_02ca0228:
				pMVar13 = 0x1;
				TMPro_TMP_Text.SetText(pTVar27,*ppSVar16,true);
				pTVar27 = this.popNote;
				if (pTVar27 == null) goto LAB_02ca0580;
				fVar32 = (this.dimTextColor).b;
				fVar33 = (this.dimTextColor).a;
				fVar29 = (this.dimTextColor).r;
				fVar31 = (this.dimTextColor).g;
				pcVar22 = (pTVar27.klass.vtable)._23_set_color.methodPtr;
				pMVar12 = (pTVar27.klass.vtable)._23_set_color.method;
			}
			else {
				if (bVar2) {
					pMVar13 = extraout_x1_03;
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar13 = extraout_x1_04;
					}
					pSVar9 = Wardraft_CargoPlane_ArsenalMirrorPanel.KindName(pWVar23,pMVar13);
					bVar3 = System_String.op_Equality(pSVar9,"");
					if (pTVar27 == null) goto LAB_02ca0580;
					ppSVar16 = &"";
					if (!bVar3) {
						ppSVar16 = &"IT GOES TO YOUR LOCKER AND IS PUT ON";
					}
					goto LAB_02ca0228;
				}
				iVar5 = pWVar23.price;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar4 = Wardraft_Arsenal_ArsenalStore.get_Credits();
				pSVar9 = Wardraft_Arsenal_Wallet.Format((long)(iVar5 - iVar4));
				pSVar9 = System_String.Concat("NOT ENOUGH DRAFTS  -  NEED ",pSVar9," MORE");
				if (pTVar27 == null) goto LAB_02ca0580;
				pMVar13 = 0x1;
				TMPro_TMP_Text.SetText(pTVar27,pSVar9,true);
				pTVar27 = this.popNote;
				if (pTVar27 == null) goto LAB_02ca0580;
				fVar29 = 1.0;
				fVar32 = 0.5;
				fVar33 = 1.0;
				pcVar22 = (pTVar27.klass.vtable)._23_set_color.methodPtr;
				pMVar12 = (pTVar27.klass.vtable)._23_set_color.method;
				fVar31 = 0.55;
			}
			(*pcVar22)(fVar29,fVar31,fVar32,fVar33,pTVar27,pMVar12);
			if (this.popConfirm == null) goto LAB_02ca0580;
			this.popConfirm.on = bVar2;
			pTVar27 = this.popConfirmL;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar27,bVar2,pMVar13);
			if (this.popDrafts == null) goto LAB_02ca0580;
			this.popDrafts.on = (bool)(bVar2 ^ 1);
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(this.popDraftsL,!bVar2,pMVar13);
			if (this.popIcon == null) goto LAB_02ca0580;
			this.popIcon.cell = -1;
			pUVar25 = this.popThumbMesh;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar25,null);
			if ((bVar2) && (0.0 < (pWVar23.thumbRect).z)) {
				pSVar17 = this.tPos;
				if (pSVar17 != null) {
					pSVar17._size = 0;
					pSVar17._version = pSVar17._version + 1;
					pSVar18 = this.tUv;
					if (pSVar18 != null) {
						pSVar18._size = 0;
						pSVar18._version = pSVar18._version + 1;
						pSVar19 = this.tCol;
						if (pSVar19 != null) {
							auVar30 = NEON_fmov(0x3f800000,4);
							pSVar19._size = 0;
							pSVar19._version = pSVar19._version + 1;
							(this.thumbColor).b = (float)(int)auVar30._8_8_;
							(this.thumbColor).a = (float)(int)((ulong)auVar30._8_8_ >> 0x20);
							(this.thumbColor).r = (float)(int)auVar30._0_8_;
							(this.thumbColor).g = (float)(int)((ulong)auVar30._0_8_ >> 0x20);
							pSVar20 = this.tTris;
							if (pSVar20 != null) {
								pSVar20._size = 0;
								pSVar20._version = pSVar20._version + 1;
								if (this.popIcon != null) {
									Wardraft_CargoPlane_ArsenalMirrorPanel.AddThumbQuad(this,this.popIcon.pos,0.098,pWVar23.thumbRect,-0.0035,method_00);
									if (this.popThumbMesh != null) {
										UnityEngine_Mesh.Clear(this.popThumbMesh);
										if (this.popThumbMesh != null) {
											UnityEngine_Mesh.SetVertices(this.popThumbMesh,this.tPos);
											if (this.popThumbMesh != null) {
												UnityEngine_Mesh.SetUVs(this.popThumbMesh,0,this.tUv);
												if (this.popThumbMesh != null) {
													UnityEngine_Mesh.SetTriangles(this.popThumbMesh,this.tTris,0);
													pUVar24 = this.popThumbMesh;
													if (pUVar24 != null) {
														pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
														UStack_68.m_Center.x = (pUVar21.zeroVector).x;
														UStack_68.m_Center.y = (pUVar21.zeroVector).y;
														UStack_68.m_Center.z = (pUVar21.zeroVector).z;
														UStack_68.m_Extents.x = 0.48000002;
														UStack_68.m_Extents.y = 0.51;
														UStack_68.m_Extents.z = 0.025;
														UnityEngine_Mesh.set_bounds(pUVar24,&UStack_68);
														if (this.popThumbR != null) {
															UnityEngine_Renderer.set_enabled(this.popThumbR,true);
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
				goto LAB_02ca0580;
			}
			pWVar26 = this.popIcon;
			pMVar13 = method_00;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar13 = extraout_x1_05;
			}
			iVar5 = Wardraft_CargoPlane_ArsenalMirrorPanel.IconFor(pWVar23,pMVar13);
			if (pWVar26 == null) goto LAB_02ca0580;
			pWVar26.cell = iVar5;
		}
		pUVar25 = this.popThumbR;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar25,null);
		if (!bVar2) {
			return;
		}
		pUVar11 = this.popThumbR;
		if (pUVar11 != null) {
		code_r0x054440c8:
			if (pcRam0000000005e1a1e8 == (code *)0x0) {
				pcRam0000000005e1a1e8 = (code *)func_0x026009d0(&UNK_0117476c /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
			}
			(*pcRam0000000005e1a1e8)(pUVar11,0);
			return;
		}
		LAB_02ca0580:
		ThrowNullReferenceException();
	}

	public bool get_BadgeView()
	{
		if (this.view == 1) {
			return this.sub == 5;
		}
		return false;
	}

	private static float CardY(int i)
	{
		return (float)i * -0.143 + 0.144;
	}

	private void BuildBadgeCards()
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		uint uVar5;
		bool bVar6;
		Wardraft_CargoPlane_ArsenalMirrorPanel_o *pWVar7;
		Wardraft_CargoPlane_ArsenalMirrorPanel_o *__this_00;
		Wardraft_CargoPlane_ArsenalMirrorPanel_o *__this_01;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar8;
		System_String_o *pSVar9;
		TMPro_TextMeshPro_o *pTVar10;
		long lVar11;
		long *plVar12;
		undefined8 uVar13;
		MethodInfo *extraout_x1;
		UnityEngine_Material_o *in_x4;
		MethodInfo *in_x5;
		int iVar14;
		Wardraft_CargoPlane_ArsenalMirrorPanel_StaticFields *pWVar15;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar16;
		ulong uVar17;
		long lVar18;
		UnityEngine_Object_o *x;
		UnityEngine_Material_o *mat;
		UnityEngine_Component_o *c;
		ulong uVar19;
		UnityEngine_Transform_o *pUVar20;
		TMPro_TextMeshPro_array *pTVar21;
		long lVar22;
		undefined8 uVar23;
		float fVar24;
		float fVar25;
		UnityEngine_Vector2_o pos;
		UnityEngine_Vector2_o pos_00;
		UnityEngine_Vector2_o pos_01;
		UnityEngine_Vector2_o pos_02;
		UnityEngine_Vector2_o pos_03;
		UnityEngine_Vector2_o pos_04;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		uint uStack_a4;

		x = this.listTextMat;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar6 = UnityEngine_Object.op_Inequality(x,null);
		lVar22 = 0x1b0;
		if (!bVar6) {
			lVar22 = 0x1a8;
		}
		mat = *(UnityEngine_Material_o **)((long)&this.klass + lVar22);
		uStack_a4 = 0;
		while( true ) {
			uVar5 = uStack_a4;
			pWVar7 =  Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				pWVar7 = func_0x02600b6c();
			}
			fVar25 = (float)(int)uVar5 * -0.143 + 0.144;
			pWVar7 =  Wardraft_CargoPlane_ArsenalMirrorPanel.NewEl(pWVar7,this.list,-1,(UnityEngine_Vector2_o)((ulong)(uint)fVar25 << 0x20), (UnityEngine_Vector2_o)0x3e0831273f47ae14,false,in_x4);
			if (pWVar7 == null) break;
			(pWVar7.buttonLocal).y = 0.05;
			(pWVar7.buttonLocal).z = 0.8;
			fVar24 = fVar25 + -0.036;
			pos.y = fVar24;
			pos.x = -0.019999996;
			__this_00 =  Wardraft_CargoPlane_ArsenalMirrorPanel.NewEl(pWVar7,this.list,-1,pos,(UnityEngine_Vector2_o)0x3d3c6a7f3edc28f6, false,in_x4);
			if (__this_00 == null) break;
			(__this_00.buttonLocal).y = 0.05;
			(__this_00.buttonLocal).z = 0.6;
			uVar23 = *(undefined8 *) &(Wardraft_CargoPlane_ArsenalMirrorPanel.BarTint).b;
			uVar13 = *(undefined8 *)&Wardraft_CargoPlane_ArsenalMirrorPanel.BarTint;
			*(undefined1 *)((long)&__this_00.closeClip + 4) = 1;
			*(undefined8 *)((long)&__this_00.openClip + 4) = uVar23;
			*(undefined8 *)((long)&__this_00.sfx + 4) = uVar13;
			pos_00.y = fVar24;
			pos_00.x = -0.235;
			__this_01 =  Wardraft_CargoPlane_ArsenalMirrorPanel.NewEl(__this_00,this.list,-1,pos_00, (UnityEngine_Vector2_o)0x3d3c6a7f3a83126f,false,in_x4);
			if (__this_01 == null) break;
			(__this_01.buttonLocal).y = 0.4;
			(__this_01.buttonLocal).z = 0.0;
			uVar23 = *(undefined8 *) &(Wardraft_CargoPlane_ArsenalMirrorPanel.BarTint).b;
			uVar13 = *(undefined8 *)&Wardraft_CargoPlane_ArsenalMirrorPanel.BarTint;
			*(undefined1 *)((long)&__this_01.closeClip + 4) = 1;
			*(undefined8 *)((long)&__this_01.openClip + 4) = uVar23;
			*(undefined8 *)((long)&__this_01.sfx + 4) = uVar13;
			pos_01.y = fVar25;
			pos_01.x = 0.3;
			pWVar8 = Wardraft_CargoPlane_ArsenalMirrorPanel.NewEl(__this_01,this.list,uStack_a4 + 0x3c,pos_01, (UnityEngine_Vector2_o)0x3dc28f5c3e19999a,true,in_x4);
			if (pWVar8 == null) break;
			pWVar8.fill = 0.3;
			pWVar8.edge = 1.5;
			pWVar15 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields;
			fVar1 = (pWVar15.Green).b;
			fVar2 = (pWVar15.Green).a;
			fVar3 = (pWVar15.Green).r;
			fVar4 = (pWVar15.Green).g;
			pWVar8.tinted = true;
			(pWVar8.tint).b = fVar1;
			(pWVar8.tint).a = fVar2;
			(pWVar8.tint).r = fVar3;
			(pWVar8.tint).g = fVar4;
			pWVar16 = this.badgeCard;
			if (pWVar16 == null) break;
			if ((uint)pWVar16.Length <= uStack_a4) goto LAB_02c9cf64;
			pWVar16[(int)uStack_a4] = pWVar7;
			func_0x026009b8(pWVar16.m_Items + (int)uStack_a4,pWVar7);
			pWVar16 = this.badgeTrack;
			if (pWVar16 == null) break;
			if ((uint)pWVar16.Length <= uStack_a4) goto LAB_02c9cf64;
			pWVar16[(int)uStack_a4] = __this_00;
			func_0x026009b8(pWVar16.m_Items + (int)uStack_a4,__this_00);
			pWVar16 = this.badgeFill;
			if (pWVar16 == null) break;
			if ((uint)pWVar16.Length <= uStack_a4) goto LAB_02c9cf64;
			pWVar16[(int)uStack_a4] = __this_01;
			func_0x026009b8(pWVar16.m_Items + (int)uStack_a4,__this_01);
			pWVar16 = this.badgeClaim;
			if (pWVar16 == null) break;
			if ((uint)pWVar16.Length <= uStack_a4) goto LAB_02c9cf64;
			pWVar16[(int)uStack_a4] = pWVar8;
			func_0x026009b8(pWVar16.m_Items + (int)uStack_a4,pWVar8);
			uVar5 = uStack_a4;
			pTVar21 = this.badgeName;
			lVar22 = (long)(int)uStack_a4;
			pUVar20 = this.scrollRoot;
			pSVar9 = System_Int32.ToString((int)&uStack_a4);
			pSVar9 = System_String.Concat("BadgeName",pSVar9);
			pos_02.y = fVar25 + 0.04;
			pos_02.x = -0.08499999;
			pTVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,pUVar20,pSVar9,pos_02,(UnityEngine_Vector2_o)0x3d0b43963e99999a, 0x201,this.textColor,mat,in_x5);
			if (pTVar21 == null) break;
			if ((pTVar10 != null) && (lVar11 = func_0x02600b70(pTVar10,(((pTVar21.obj).klass)._1).element_class), lVar11 == 0))
			{
		LAB_02c9cf6c:
				uVar13 = func_0x02600cac();
				FUN_02600b5c(uVar13,0);
			}
			if ((uint)pTVar21.Length <= uVar5) goto LAB_02c9cf64;
			pTVar21[lVar22] = pTVar10;
			func_0x026009b8(pTVar21.m_Items + lVar22,pTVar10);
			uVar5 = uStack_a4;
			pTVar21 = this.badgeLine;
			lVar22 = (long)(int)uStack_a4;
			pUVar20 = this.scrollRoot;
			pSVar9 = System_Int32.ToString((int)&uStack_a4);
			pSVar9 = System_String.Concat("BadgeLine",pSVar9);
			pos_03.y = fVar25 + 0.004;
			pos_03.x = -0.034999996;
			pTVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,pUVar20,pSVar9,pos_03,(UnityEngine_Vector2_o)0x3cb439583ecccccd, 0x201,this.dimTextColor,mat,in_x5);
			if (pTVar21 == null) break;
			if ((pTVar10 != null) && (lVar11 = func_0x02600b70(pTVar10,(((pTVar21.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02c9cf6c;
			if ((uint)pTVar21.Length <= uVar5) goto LAB_02c9cf64;
			pTVar21[lVar22] = pTVar10;
			func_0x026009b8(pTVar21.m_Items + lVar22,pTVar10);
			uVar5 = uStack_a4;
			pTVar21 = this.badgeNum;
			lVar22 = (long)(int)uStack_a4;
			pUVar20 = this.scrollRoot;
			pSVar9 = System_Int32.ToString((int)&uStack_a4);
			pSVar9 = System_String.Concat("BadgeNum",pSVar9);
			pos_04.y = fVar24;
			pos_04.x = -0.019999996;
			c_00.b = 1.0;
			c_00.a = 1.0;
			c_00.r = 1.0;
			c_00.g = 1.0;
			pTVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,pUVar20,pSVar9,pos_04,(UnityEngine_Vector2_o)0x3d03126f3e99999a, 0x202,c_00,mat,in_x5);
			if (pTVar21 == null) break;
			if ((pTVar10 != null) && (lVar11 = func_0x02600b70(pTVar10,(((pTVar21.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02c9cf6c;
			if ((uint)pTVar21.Length <= uVar5) goto LAB_02c9cf64;
			pTVar21[lVar22] = pTVar10;
			func_0x026009b8(pTVar21.m_Items + lVar22,pTVar10);
			pTVar21 = this.badgeNum;
			if (pTVar21 == null) break;
			if ((uint)pTVar21.Length <= uStack_a4) goto LAB_02c9cf64;
			if (pTVar21[(int)uStack_a4] == null) break;
			TMPro_TMP_Text.set_outlineWidth(pTVar21[(int)uStack_a4],0.22);
			pTVar21 = this.badgeNum;
			if (pTVar21 == null) break;
			if ((uint)pTVar21.Length <= uStack_a4) goto LAB_02c9cf64;
			if (pTVar21[(int)uStack_a4] == null) break;
			TMPro_TMP_Text.set_outlineColor(pTVar21[(int)uStack_a4], (UnityEngine_Color32_o)0xff140e04);
			uVar5 = uStack_a4;
			pTVar21 = this.badgeClaimL;
			lVar22 = (long)(int)uStack_a4;
			pUVar20 = this.scrollRoot;
			pSVar9 = System_Int32.ToString((int)&uStack_a4);
			pSVar9 = System_String.Concat("BadgeClaim",pSVar9);
			c_01.b = 0.88;
			c_01.a = 1.0;
			c_01.r = 0.85;
			c_01.g = 1.0;
			pTVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,pUVar20,pSVar9,pWVar8.pos,(UnityEngine_Vector2_o)0x3d0b43963df5c28f,0x202,c_01,mat,in_x5);
			if (pTVar21 == null) break;
			if ((pTVar10 != null) && (lVar11 = func_0x02600b70(pTVar10,(((pTVar21.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02c9cf6c;
			if ((uint)pTVar21.Length <= uVar5) goto LAB_02c9cf64;
			pTVar21[lVar22] = pTVar10;
			func_0x026009b8(pTVar21.m_Items + lVar22,pTVar10);
			pTVar21 = this.badgeClaimL;
			if (pTVar21 == null) break;
			if ((uint)pTVar21.Length <= uStack_a4) goto LAB_02c9cf64;
			if (pTVar21[(int)uStack_a4] == null) break;
			TMPro_TMP_Text.SetText(pTVar21[(int)uStack_a4],"CLAIM",true);
			uVar5 = uStack_a4;
			pTVar21 = this.badgeTag;
			lVar22 = (long)(int)uStack_a4;
			pUVar20 = this.scrollRoot;
			pSVar9 = System_Int32.ToString((int)&uStack_a4);
			pSVar9 = System_String.Concat("BadgeTag",pSVar9);
			in_x4 = mat;
			pTVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Text(this,pUVar20,pSVar9,pWVar8.pos,(UnityEngine_Vector2_o)0x3cd4fdf43e19999a,0x202,Wardraft_CargoPlane_ArsenalMirrorPanel. TagGreen,mat,in_x5);
			if (pTVar21 == null) break;
			if ((pTVar10 != null) && (lVar11 = func_0x02600b70(pTVar10,(((pTVar21.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02c9cf6c;
			if ((uint)pTVar21.Length <= uVar5) goto LAB_02c9cf64;
			pTVar21[lVar22] = pTVar10;
			func_0x026009b8(pTVar21.m_Items + lVar22,pTVar10);
			lVar22 = func_0x02600adc(Wardraft_CargoPlane_ArsenalMirrorPanel_El___TypeInfo,4);
			if (lVar22 == 0) break;
			if (*(int *)(lVar22 + 0x18) == 0) {
		LAB_02c9cf64:
				ThrowIndexOutOfRangeException();
			}
			*(undefined8 *)(lVar22 + 0x20) = pWVar7;
			func_0x026009b8((undefined8 *)(lVar22 + 0x20),pWVar7);
			if (*(uint *)(lVar22 + 0x18) < 2) goto LAB_02c9cf64;
			*(undefined8 *)(lVar22 + 0x28) = __this_00;
			func_0x026009b8((undefined8 *)(lVar22 + 0x28),__this_00);
			if (*(uint *)(lVar22 + 0x18) < 3) goto LAB_02c9cf64;
			*(undefined8 *)(lVar22 + 0x30) = __this_01;
			func_0x026009b8((undefined8 *)(lVar22 + 0x30),__this_01);
			if (*(uint *)(lVar22 + 0x18) < 4) goto LAB_02c9cf64;
			*(undefined8 *)(lVar22 + 0x38) = pWVar8;
			func_0x026009b8((undefined8 *)(lVar22 + 0x38),pWVar8);
			iVar14 = (int)*(undefined8 *)(lVar22 + 0x18);
			if (0 < iVar14) {
				lVar11 = 0;
				do {
					if (iVar14 == (int)lVar11) goto LAB_02c9cf64;
					lVar18 = *(long *)(lVar22 + 0x20 + lVar11 * 8);
					if (lVar18 == 0) goto LAB_02c9cf68;
					lVar11 = lVar11 + 1;
					*(undefined1 *)(lVar18 + 0x19) = 0;
				} while ((int)lVar11 < iVar14);
			}
			plVar12 = (long *)func_0x02600adc(TMPro_TextMeshPro___TypeInfo,5);
			pTVar21 = this.badgeName;
			if (pTVar21 == null) break;
			if ((uint)pTVar21.Length <= uStack_a4) goto LAB_02c9cf64;
			if (plVar12 == (long *)0x0) break;
			pTVar10 = pTVar21[(int)uStack_a4];
			if ((pTVar10 != null) && (lVar22 = func_0x02600b70(pTVar10,*(undefined8 *)(*plVar12 + 0x40)), lVar22 == 0)) goto LAB_02c9cf6c;
			if ((int)plVar12[3] == 0) goto LAB_02c9cf64;
			plVar12[4] = (long)pTVar10;
			func_0x026009b8(plVar12 + 4,pTVar10);
			pTVar21 = this.badgeLine;
			if (pTVar21 == null) break;
			if ((uint)pTVar21.Length <= uStack_a4) goto LAB_02c9cf64;
			pTVar10 = pTVar21[(int)uStack_a4];
			if ((pTVar10 != null) && (lVar22 = func_0x02600b70(pTVar10,*(undefined8 *)(*plVar12 + 0x40)), lVar22 == 0)) goto LAB_02c9cf6c;
			if (*(uint *)(plVar12 + 3) < 2) goto LAB_02c9cf64;
			plVar12[5] = (long)pTVar10;
			func_0x026009b8(plVar12 + 5,pTVar10);
			pTVar21 = this.badgeNum;
			if (pTVar21 == null) break;
			if ((uint)pTVar21.Length <= uStack_a4) goto LAB_02c9cf64;
			pTVar10 = pTVar21[(int)uStack_a4];
			if ((pTVar10 != null) && (lVar22 = func_0x02600b70(pTVar10,*(undefined8 *)(*plVar12 + 0x40)), lVar22 == 0)) goto LAB_02c9cf6c;
			if (*(uint *)(plVar12 + 3) < 3) goto LAB_02c9cf64;
			plVar12[6] = (long)pTVar10;
			func_0x026009b8(plVar12 + 6,pTVar10);
			pTVar21 = this.badgeClaimL;
			if (pTVar21 == null) break;
			if ((uint)pTVar21.Length <= uStack_a4) goto LAB_02c9cf64;
			pTVar10 = pTVar21[(int)uStack_a4];
			if ((pTVar10 != null) && (lVar22 = func_0x02600b70(pTVar10,*(undefined8 *)(*plVar12 + 0x40)), lVar22 == 0)) goto LAB_02c9cf6c;
			if (*(uint *)(plVar12 + 3) < 4) goto LAB_02c9cf64;
			plVar12[7] = (long)pTVar10;
			func_0x026009b8(plVar12 + 7,pTVar10);
			pTVar21 = this.badgeTag;
			if (pTVar21 == null) break;
			if ((uint)pTVar21.Length <= uStack_a4) goto LAB_02c9cf64;
			pTVar10 = pTVar21[(int)uStack_a4];
			if ((pTVar10 != null) && (lVar22 = func_0x02600b70(pTVar10,*(undefined8 *)(*plVar12 + 0x40)), lVar22 == 0)) goto LAB_02c9cf6c;
			if (*(uint *)(plVar12 + 3) < 5) goto LAB_02c9cf64;
			plVar12[8] = (long)pTVar10;
			func_0x026009b8(plVar12 + 8,pTVar10);
			if (0 < (int)plVar12[3]) {
				uVar19 = 0;
				uVar17 = plVar12[3] & 0xffffffff;
				do {
					if (uVar17 <= uVar19) goto LAB_02c9cf64;
					c = plVar12[uVar19 + 4];
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(c,false,pSVar9);
					uVar17 = (ulong)*(uint *)(plVar12 + 3);
					uVar19 = uVar19 + 1;
				} while ((long)uVar19 < (long)(int)*(uint *)(plVar12 + 3));
			}
			uStack_a4 = uStack_a4 + 1;
			if (2 < (int)uStack_a4) {
				return;
			}
		}
		LAB_02c9cf68:
		ThrowNullReferenceException();
	}

	private void LayoutBadges()
	{
		long lVar1;
		System_String_o **ppSVar2;
		bool on;
		undefined8 *puVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		int iVar6;
		bool bVar7;
		bool bVar8;
		bool bVar9;
		int iVar10;
		Wardraft_Arsenal_ArsenalCatalog_o *__this_00;
		Wardraft_CargoPlane_ArsenalMirrorPanel_c *pWVar11;
		System_String_o *pSVar12;
		System_String_o *str2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar13;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar14;
		Wardraft_Arsenal_Achievements_Def_array *pWVar15;
		Wardraft_CargoPlane_ArsenalMirrorPanel_StaticFields *pWVar16;
		TMPro_TextMeshPro_array *pTVar17;
		UnityEngine_Vector3_StaticFields *pUVar18;
		UnityEngine_Mesh_o *__this_01;
		long lVar19;
		UnityEngine_Object_o *x;
		ulong uVar20;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar21;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar22;
		TMPro_TextMeshPro_o *pTVar23;
		uint uVar24;
		long lVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		UnityEngine_Vector2_o c;
		UnityEngine_Vector4_o r;
		UnityEngine_Bounds_o UStack_108;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		int iStack_d4;
		System_String_o *pSStack_d0;
		System_String_o *pSStack_c8;
		System_String_o *pSStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;

		uStack_b0 = 0;
		pSStack_c8 = 0x0;
		pSStack_d0 = 0x0;
		uStack_b8 = 0;
		pSStack_c0 = 0x0;
		iStack_d4 = 0;
		pWVar14 = this.badgeCard;
		if (pWVar14 == null) goto LAB_02c9f9e0;
		if ((int)pWVar14.Length == 0) {
		LAB_02c9f9e4:
			ThrowIndexOutOfRangeException();
		}
		if (pWVar14[0] != null) {
			if ((this.view == 1) && (this.sub == 5)) {
				bVar7 = this.popOpen == false;
			}
			else {
				bVar7 = false;
			}
			__this_00 = Wardraft_Arsenal_ArsenalCatalog.Get();
			lVar19 = 4;
			lVar25 = 0x20;
			do {
				if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar15 = Wardraft_Arsenal_Achievements.All;
				if (pWVar15 == null) goto LAB_02c9f9e0;
				uVar24 = (int)lVar19 - 4;
				if (*(uint *)(pWVar15 + 0x18) <= uVar24) goto LAB_02c9f9e4;
				pWVar15 = pWVar15 + lVar25;
				uStack_b0 = *(undefined8 *)(pWVar15 + 0x20);
				pSStack_c8 = *(System_String_o **)(pWVar15 + 8);
				pSStack_d0 = *(System_String_o **)pWVar15;
				uStack_b8 = *(undefined8 *)(pWVar15 + 0x18);
				pSStack_c0 = *(System_String_o **)(pWVar15 + 0x10);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar13 = 0x0;
				bVar8 = UnityEngine_Object.op_Inequality(__this_00,null);
				pWVar21 = 0x0;
				if (bVar8) {
					if (__this_00 == null) goto LAB_02c9f9e0;
					pMVar13 = 0x0;
					pWVar21 = Wardraft_Arsenal_ArsenalCatalog.Find(__this_00,pSStack_d0);
				}
				pSVar12 = pSStack_d0;
				if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar10 = Wardraft_Arsenal_Achievements.Progress(pSVar12);
				iVar6 = (int)uStack_b8;
				bVar8 = Wardraft_Arsenal_Achievements.IsClaimed(pSStack_d0);
				if (bVar8) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar13 = 0x0;
					bVar9 = UnityEngine_Object.op_Inequality(pWVar21,null);
					if (!bVar9) goto LAB_02c9f244;
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar9 = Wardraft_Arsenal_ArsenalStore.IsEquipped(pWVar21);
				}
				else {
		LAB_02c9f244:
					bVar9 = false;
				}
				pWVar14 = this.badgeCard;
				fVar26 = (float)iVar10 / (float)(int)uStack_b8;
				if ((float)iVar10 / (float)(int)uStack_b8 < 0.0) {
					fVar26 = 0.0;
				}
				if (pWVar14 == null) goto LAB_02c9f9e0;
				if ((uint)pWVar14.Length <= uVar24) goto LAB_02c9f9e4;
				if (pWVar14[lVar19 + -4] == null) goto LAB_02c9f9e0;
				pWVar14[lVar19 + -4].on = bVar7;
				pWVar14 = this.badgeTrack;
				if (pWVar14 == null) goto LAB_02c9f9e0;
				if ((uint)pWVar14.Length <= uVar24) goto LAB_02c9f9e4;
				if (pWVar14[lVar19 + -4] == null) goto LAB_02c9f9e0;
				pWVar14[lVar19 + -4].on = bVar7;
				pWVar14 = this.badgeFill;
				if (pWVar14 == null) goto LAB_02c9f9e0;
				if ((uint)pWVar14.Length <= uVar24) goto LAB_02c9f9e4;
				pWVar22 = pWVar14[lVar19 + -4];
				if (pWVar22 == null) goto LAB_02c9f9e0;
				pWVar22.on = (bool)(bVar7 & 0.001 < fVar26);
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar27 = fVar26 * 0.43;
				if (fVar26 * 0.43 <= 0.004) {
					fVar27 = 0.004;
				}
				(pWVar22.pos).x = fVar27 * 0.5 + -0.235;
				(pWVar22.pos).y = (float)(int)uVar24 * -0.143 + 0.144 + -0.036;
				pWVar14 = this.badgeFill;
				if (pWVar14 == null) goto LAB_02c9f9e0;
				if ((uint)pWVar14.Length <= uVar24) goto LAB_02c9f9e4;
				pWVar22 = pWVar14[lVar19 + -4];
				if (pWVar22 == null) goto LAB_02c9f9e0;
				(pWVar22.size).x = fVar27;
				(pWVar22.size).y = 0.046;
				pWVar14 = this.badgeFill;
				if (pWVar14 == null) goto LAB_02c9f9e0;
				if ((uint)pWVar14.Length <= uVar24) goto LAB_02c9f9e4;
				pWVar22 = pWVar14[lVar19 + -4];
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar11 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo;
				lVar1 = 0x38;
				if (iVar10 < iVar6) {
					lVar1 = 0x58;
				}
				puVar3 = (undefined8 *) ((long)&Wardraft_CargoPlane_ArsenalMirrorPanel.ShownChanged + lVar1);
				uStack_e8 = puVar3[1];
				uStack_f0 = *puVar3;
				if (pWVar22 == null) goto LAB_02c9f9e0;
				(pWVar22.tint).b = (float)(int)uStack_e8;
				(pWVar22.tint).a = (float)(int)((ulong)uStack_e8 >> 0x20);
				(pWVar22.tint).r = (float)(int)uStack_f0;
				(pWVar22.tint).g = (float)(int)((ulong)uStack_f0 >> 0x20);
				pWVar14 = this.badgeFill;
				if (pWVar14 == null) goto LAB_02c9f9e0;
				if ((uint)pWVar14.Length <= uVar24) goto LAB_02c9f9e4;
				pWVar22 = pWVar14[lVar19 + -4];
				if (pWVar22 == null) goto LAB_02c9f9e0;
				fVar26 = *(float *)(&UNK_01156c68 /* constant table: float[] {0.4, 0.55, 0.7, 0.4} or int[] {1053609165, 1057803469, 1060320051, 1053609165} */ + (ulong)(iVar6 <= iVar10) * 4);
				pWVar22.edge = 0.0;
				pWVar22.fill = fVar26;
				pWVar14 = this.badgeCard;
				if (pWVar14 == null) goto LAB_02c9f9e0;
				if ((uint)pWVar14.Length <= uVar24) goto LAB_02c9f9e4;
				pWVar22 = pWVar14[lVar19 + -4];
				if (pWVar22 == null) goto LAB_02c9f9e0;
				pWVar22.tinted = bVar9;
				if ((pWVar11._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar11 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo;
				}
				pWVar16 = pWVar11.static_fields;
				fVar26 = (pWVar16.TagGreen).a;
				fVar27 = (pWVar16.TagGreen).r;
				fVar28 = (pWVar16.TagGreen).g;
				(pWVar22.tint).b = (pWVar16.TagGreen).b;
				(pWVar22.tint).a = fVar26;
				(pWVar22.tint).r = fVar27;
				(pWVar22.tint).g = fVar28;
				pWVar14 = this.badgeCard;
				if (pWVar14 == null) goto LAB_02c9f9e0;
				if ((uint)pWVar14.Length <= uVar24) goto LAB_02c9f9e4;
				if (pWVar14[lVar19 + -4] == null) goto LAB_02c9f9e0;
				fVar26 = 0.8;
				if (!bVar8) {
					fVar26 = 1.2;
				}
				if (iVar10 < iVar6) {
					fVar26 = 0.8;
				}
				if (bVar9 != false) {
					fVar26 = 1.4;
				}
				pWVar14[lVar19 + -4].edge = fVar26;
				pWVar14 = this.badgeClaim;
				if (pWVar14 == null) goto LAB_02c9f9e0;
				if ((uint)pWVar14.Length <= uVar24) goto LAB_02c9f9e4;
				if (pWVar14[lVar19 + -4] == null) goto LAB_02c9f9e0;
				on = (bool)(bVar7 & iVar6 <= iVar10 & !bVar8);
				pWVar14[lVar19 + -4].on = on;
				pTVar17 = this.badgeName;
				if (pTVar17 == null) goto LAB_02c9f9e0;
				if ((uint)pTVar17.Length <= uVar24) goto LAB_02c9f9e4;
				pTVar23 = pTVar17[lVar19 + -4];
				if ((pWVar11._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar23,bVar7,pMVar13);
				pTVar17 = this.badgeLine;
				if (pTVar17 == null) goto LAB_02c9f9e0;
				if ((uint)pTVar17.Length <= uVar24) goto LAB_02c9f9e4;
				Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar17[lVar19 + -4],bVar7,pMVar13);
				pTVar17 = this.badgeNum;
				if (pTVar17 == null) goto LAB_02c9f9e0;
				if ((uint)pTVar17.Length <= uVar24) goto LAB_02c9f9e4;
				Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar17[lVar19 + -4],bVar7,pMVar13);
				pTVar17 = this.badgeClaimL;
				if (pTVar17 == null) goto LAB_02c9f9e0;
				if ((uint)pTVar17.Length <= uVar24) goto LAB_02c9f9e4;
				Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar17[lVar19 + -4],on,pMVar13);
				pTVar17 = this.badgeTag;
				if (pTVar17 == null) goto LAB_02c9f9e0;
				if ((uint)pTVar17.Length <= uVar24) goto LAB_02c9f9e4;
				Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar17[lVar19 + -4],(bool)(bVar7 & bVar8), pMVar13);
				if (bVar7) {
					pTVar17 = this.badgeName;
					if (pTVar17 == null) goto LAB_02c9f9e0;
					if ((uint)pTVar17.Length <= uVar24) goto LAB_02c9f9e4;
					if (pTVar17[lVar19 + -4] == null) goto LAB_02c9f9e0;
					TMPro_TMP_Text.SetText(pTVar17[lVar19 + -4],pSStack_c8,true);
					pTVar17 = this.badgeLine;
					if (pTVar17 == null) goto LAB_02c9f9e0;
					if ((uint)pTVar17.Length <= uVar24) goto LAB_02c9f9e4;
					if (pTVar17[lVar19 + -4] == null) goto LAB_02c9f9e0;
					TMPro_TMP_Text.SetText(pTVar17[lVar19 + -4],pSStack_c0,true);
					pTVar17 = this.badgeNum;
					if (pTVar17 == null) goto LAB_02c9f9e0;
					if ((uint)pTVar17.Length <= uVar24) goto LAB_02c9f9e4;
					pTVar23 = pTVar17[lVar19 + -4];
					iStack_d4 = iVar10;
					if ((int)uStack_b8 <= iVar10) {
						iStack_d4 = (int)uStack_b8;
					}
					pSVar12 = System_Int32.ToString((int)&iStack_d4);
					str2 = System_Int32.ToString((int)&uStack_b8);
					pSVar12 = System_String.Concat(pSVar12," / ",str2);
					if (pTVar23 == null) goto LAB_02c9f9e0;
					pMVar13 = 0x1;
					TMPro_TMP_Text.SetText(pTVar23,pSVar12,true);
					if (bVar8) {
						pTVar17 = this.badgeTag;
						if (pTVar17 == null) goto LAB_02c9f9e0;
						if ((uint)pTVar17.Length <= uVar24) goto LAB_02c9f9e4;
						if (pTVar17[lVar19 + -4] == null) goto LAB_02c9f9e0;
						pMVar13 = 0x1;
						ppSVar2 = &"CLAIMED";
						if (bVar9 != false) {
							ppSVar2 = &"EQUIPPED";
						}
						TMPro_TMP_Text.SetText(pTVar17[lVar19 + -4],*ppSVar2,true);
						pTVar17 = this.badgeTag;
						if (pTVar17 == null) goto LAB_02c9f9e0;
						if ((uint)pTVar17.Length <= uVar24) goto LAB_02c9f9e4;
						pTVar23 = pTVar17[lVar19 + -4];
						if (bVar9 == false) {
							fVar26 = 1.0;
							fVar29 = 1.0;
							fVar28 = 1.0;
							fVar27 = 1.0;
						}
						else {
							if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar16 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields;
							fVar27 = (pWVar16.TagGreen).r;
							fVar28 = (pWVar16.TagGreen).g;
							fVar29 = (pWVar16.TagGreen).b;
							fVar26 = (pWVar16.TagGreen).a;
						}
						if (pTVar23 == null) goto LAB_02c9f9e0;
						(*(pTVar23.klass.vtable)._23_set_color.methodPtr) (fVar27,fVar28,fVar29,fVar26,pTVar23, (pTVar23.klass.vtable)._23_set_color.method);
					}
				}
				lVar19 = lVar19 + 1;
				lVar25 = lVar25 + 0x28;
			} while ((int)lVar19 != 7);
			Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildBatch(this,this.list,pMVar13);
			x = this.thumbMesh;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(x,null);
			if ((bVar7) && (bVar8)) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Inequality(__this_00,null);
				if (bVar7) {
					uVar20 = 0;
					lVar19 = 0x20;
					do {
						if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar15 = Wardraft_Arsenal_Achievements.All;
						if (pWVar15 == null) goto LAB_02c9f9e0;
						if (*(uint *)(pWVar15 + 0x18) <= uVar20) goto LAB_02c9f9e4;
						if (__this_00 == null) goto LAB_02c9f9e0;
						pWVar21 = Wardraft_Arsenal_ArsenalCatalog.Find(__this_00,*(System_String_o **)(pWVar15 + lVar19));
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar7 = UnityEngine_Object.op_Equality(pWVar21,null);
						if (!bVar7) {
							if (pWVar21 == null) goto LAB_02c9f9e0;
							fVar26 = (pWVar21.thumbRect).z;
							if (0.0 < fVar26) {
								pMVar13 = extraout_x1;
								if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									fVar26 = (pWVar21.thumbRect).z;
									pMVar13 = extraout_x1_00;
								}
								uVar4 = (pWVar21.thumbRect).x;
								uVar5 = (pWVar21.thumbRect).y;
								r.y = (float)uVar5;
								r.x = (float)uVar4;
								r.w = (pWVar21.thumbRect).w;
								c.y = (float)(int)uVar20 * -0.143 + 0.144;
								c.x = -0.325;
								r.z = fVar26;
								Wardraft_CargoPlane_ArsenalMirrorPanel.AddThumbQuad(this,c,0.056,r,-0.0028,pMVar13);
							}
						}
						uVar20 = uVar20 + 1;
						lVar19 = lVar19 + 0x28;
					} while (uVar20 != 3);
					if (this.thumbMesh == null) {
		LAB_02c9f9e0:
						ThrowNullReferenceException();
					}
					UnityEngine_Mesh.Clear(this.thumbMesh);
					if (this.thumbMesh == null) goto LAB_02c9f9e0;
					UnityEngine_Mesh.SetVertices(this.thumbMesh,this.tPos);
					if (this.thumbMesh == null) goto LAB_02c9f9e0;
					UnityEngine_Mesh.SetUVs(this.thumbMesh,0,this.tUv);
					if (this.thumbMesh == null) goto LAB_02c9f9e0;
					UnityEngine_Mesh.SetColors(this.thumbMesh,this.tCol);
					if (this.thumbMesh == null) goto LAB_02c9f9e0;
					UnityEngine_Mesh.SetTriangles(this.thumbMesh,this.tTris,0);
					__this_01 = this.thumbMesh;
					if (__this_01 == null) goto LAB_02c9f9e0;
					pUVar18 = UnityEngine_Vector3_TypeInfo.static_fields;
					UStack_108.m_Center.x = (pUVar18.zeroVector).x;
					UStack_108.m_Center.y = (pUVar18.zeroVector).y;
					UStack_108.m_Center.z = (pUVar18.zeroVector).z;
					UStack_108.m_Extents.x = 0.48000002;
					UStack_108.m_Extents.y = 0.51;
					UStack_108.m_Extents.z = 0.025;
					UnityEngine_Mesh.set_bounds(__this_01,&UStack_108);
					if ((this.tPos == null) || (this.thumbR == null)) goto LAB_02c9f9e0;
					UnityEngine_Renderer.set_enabled(this.thumbR,0 < this.tPos._size);
				}
			}
			if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this.shownAchVersion = Wardraft_Arsenal_Achievements._Version_k__BackingField;
		}
		return;
	}

	private void AnimateBadges(float now)
	{
		UnityEngine_Vector2_o *pUVar1;
		uint uVar2;
		uint uVar3;
		undefined1 auVar4 [12];
		undefined1 auVar5 [12];
		UnityEngine_Vector4_o rect;
		UnityEngine_Vector4_o rect_00;
		UnityEngine_Vector4_o cell;
		UnityEngine_Vector4_o cell_00;
		UnityEngine_Color_o *pUVar6;
		UnityEngine_Color_o *pUVar7;
		ulonglong uVar8;
		Wardraft_CargoPlane_ArsenalMirrorPanel_c *pWVar9;
		bool bVar10;
		bool bVar11;
		int iVar12;
		int iVar13;
		undefined4 uVar14;
		UnityEngine_Transform_o *pUVar15;
		UnityEngine_RectTransform_o *__this_00;
		System_Collections_Generic_List_ArsenalMirrorPanel_El__o *__this_01;
		Wardraft_CargoPlane_ArsenalMirrorPanel_o *__this_02;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *method_09;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar16;
		System_String_o *method_10;
		MethodInfo *method_11;
		MethodInfo *pMVar17;
		MethodInfo *in_x2;
		System_String_array *pSVar18;
		System_String_o **ppSVar19;
		Wardraft_CargoPlane_ArsenalMirrorPanel_StaticFields *pWVar20;
		System_Collections_Generic_List_Vector3__o *pSVar21;
		System_Collections_Generic_List_Vector2__o *pSVar22;
		System_Collections_Generic_List_Vector4__o *pSVar23;
		System_Collections_Generic_List_Color32__o *pSVar24;
		System_Collections_Generic_List_int__o *pSVar25;
		UnityEngine_Vector4_StaticFields *pUVar26;
		UnityEngine_Vector3_array *pUVar27;
		UnityEngine_Vector2_array *pUVar28;
		System_Int32_array *pSVar29;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar30;
		UnityEngine_Vector3_StaticFields *pUVar31;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar32;
		Wardraft_Arsenal_Achievements_Def_array *pWVar33;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar34;
		System_Single_array *pSVar35;
		System_String_o **ppSVar36;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar37;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar38;
		Wardraft_Arsenal_Achievements_c *pWVar39;
		System_String_o *pSVar40;
		UnityEngine_Mesh_o *pUVar41;
		UnityEngine_Renderer_o *__this_03;
		uint uVar42;
		long lVar43;
		ulong uVar44;
		UnityEngine_Object_o *pUVar45;
		TMPro_TextMeshPro_o *pTVar46;
		uint uVar47;
		undefined4 uVar48;
		float fVar49;
		float fVar50;
		UnityEngine_Vector2_o UVar51;
		float fVar52;
		float fVar53;
		UnityEngine_Vector2_o UVar54;
		float fVar55;
		float fVar56;
		float fVar57;
		UnityEngine_Vector2_o UVar58;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o item;
		UnityEngine_Vector3_o item_00;
		UnityEngine_Vector3_o item_01;
		UnityEngine_Vector3_o item_02;
		UnityEngine_Vector3_o item_03;
		UnityEngine_Vector3_o item_04;
		UnityEngine_Vector3_o item_05;
		UnityEngine_Vector3_o item_06;
		UnityEngine_Vector4_o value_03;
		UnityEngine_Vector2_o UVar59;
		UnityEngine_Vector2_o c;
		UnityEngine_Bounds_o UStack_d0;
		UnityEngine_Bounds_o UStack_b8;
		undefined4 uStack_90;
		float fStack_8c;
		float fStack_88;
		float fStack_84;

		if (this.view != 1) {
			return;
		}
		if (this.sub != 5) {
			return;
		}
		pWVar32 = this.badgeCard;
		if (pWVar32 == null) {
		LAB_02ca2dd0:
			ThrowNullReferenceException();
		}
		if ((int)pWVar32.Length == 0) {
		LAB_02ca2dd4:
			ThrowIndexOutOfRangeException();
		}
		if (pWVar32[0] == null) {
			return;
		}
		iVar12 = this.shownAchVersion;
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Achievements_TypeInfo,method);
			method = extraout_x1_03;
		}
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Achievements_TypeInfo,method);
		}
		pWVar39 = Wardraft_Arsenal_Achievements_TypeInfo;
		if (iVar12 == Wardraft_Arsenal_Achievements._Version_k__BackingField) {
			fVar49 = (float)func_0x05699af0(now * 4.2);
			_fStack_88 = CONCAT44(fStack_84,fVar49 * 0.22 + 0.5);
			fVar49 = (float)func_0x05699af0(now * 4.2 + 1.0);
			lVar43 = 0;
			uVar44 = 0;
			bVar10 = false;
			_fStack_88 = CONCAT44(0x40490fdb,fStack_88);
			_uStack_90 = CONCAT44(fVar49 * 0.14 + 0.26,uStack_90);
			do {
				if ((pWVar39._2).cctor_finished == 0) {
					func_0x02600b6c(pWVar39);
					pWVar39 = Wardraft_Arsenal_Achievements_TypeInfo;
				}
				pWVar33 = pWVar39.static_fields.All;
				if (pWVar33 == null) goto LAB_02ca2dd0;
				if (*(uint *)(pWVar33 + 0x18) <= uVar44) goto LAB_02ca2dd4;
				pSVar40 = *(System_String_o **)(pWVar33 + lVar43 + 0x20);
				iVar12 = *(int *)(pWVar33 + lVar43 + 0x38);
				iVar13 = Wardraft_Arsenal_Achievements.Progress(pSVar40);
				if (iVar12 <= iVar13) {
					pWVar32 = this.badgeFill;
					if (pWVar32 == null) goto LAB_02ca2dd0;
					if ((uint)pWVar32.Length <= uVar44) goto LAB_02ca2dd4;
					pWVar34 = pWVar32[uVar44];
					if (pWVar34 == null) goto LAB_02ca2dd0;
					if (pWVar34.on != false) {
						pWVar34.fill = fStack_88;
						if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar11 = Wardraft_Arsenal_Achievements.IsClaimed(pSVar40);
						if (!bVar11) {
							pWVar32 = this.badgeClaim;
							if (pWVar32 == null) goto LAB_02ca2dd0;
							if ((uint)pWVar32.Length <= uVar44) goto LAB_02ca2dd4;
							if (pWVar32[uVar44] == null) goto LAB_02ca2dd0;
							pWVar32[uVar44].fill = fStack_8c;
						}
					}
				}
				pSVar35 = this.badgePopAt;
				if (pSVar35 == null) goto LAB_02ca2dd0;
				if ((uint)pSVar35.Length <= uVar44) goto LAB_02ca2dd4;
				fVar49 = now - pSVar35[uVar44];
				if ((fVar49 < 0.0) || (0.45 <= fVar49)) {
					pWVar32 = this.badgeCard;
					if (pWVar32 == null) goto LAB_02ca2dd0;
					if ((uint)pWVar32.Length <= uVar44) goto LAB_02ca2dd4;
					pWVar34 = pWVar32[uVar44];
					if (pWVar34 == null) goto LAB_02ca2dd0;
					if ((pWVar34.size).x != 0.78) {
						(pWVar34.size).x = 0.78;
						(pWVar34.size).y = 0.133;
						goto LAB_02ca2d2c;
					}
				}
				else {
					fVar49 = fVar49 / 0.45;
					fVar50 = fVar49;
					if (1.0 < fVar49) {
						fVar50 = 1.0;
					}
					fVar50 = fVar50 * fStack_84;
					if (fVar49 < 0.0) {
						fVar50 = 0.0;
					}
					fVar50 = (float)func_0x05699af0(fVar50);
					pWVar32 = this.badgeCard;
					if (pWVar32 == null) goto LAB_02ca2dd0;
					if ((uint)pWVar32.Length <= uVar44) goto LAB_02ca2dd4;
					if (pWVar32[uVar44] == null) goto LAB_02ca2dd0;
					fVar49 = (1.0 - fVar49) * fVar50 * 0.06 * 1.6 + 1.0;
					UVar51.x = fVar49 * 0.78;
					UVar51.y = fVar49 * 0.133;
					pWVar32[uVar44].size = UVar51;
					pWVar32 = this.badgeCard;
					if (pWVar32 == null) goto LAB_02ca2dd0;
					if ((uint)pWVar32.Length <= uVar44) goto LAB_02ca2dd4;
					pSVar35 = this.badgePopAt;
					if (pSVar35 == null) goto LAB_02ca2dd0;
					if ((uint)pSVar35.Length <= uVar44) goto LAB_02ca2dd4;
					if (pWVar32[uVar44] == null) goto LAB_02ca2dd0;
					pWVar32[uVar44].flashAt = pSVar35[uVar44];
		LAB_02ca2d2c:
					bVar10 = true;
				}
				if (uVar44 == 2) goto LAB_02ca2d74;
				uVar44 = uVar44 + 1;
				lVar43 = lVar43 + 0x28;
				pWVar39 = Wardraft_Arsenal_Achievements_TypeInfo;
			} while( true );
		}
		pWVar32 = this.tabs;
		if (pWVar32 == null) goto LAB_02c985bc;
		uVar8 = pWVar32.Length;
		uVar44 = 0;
		do {
			if ((uint)uVar8 <= uVar44) goto LAB_02c985c0;
			pWVar34 = pWVar32[uVar44];
			if (pWVar34 == null) goto LAB_02c985bc;
			uVar42 = this.view;
			bVar10 = uVar44 == uVar42;
			fVar50 = *(float *)(&UNK_01156600 /* constant table: float[] {0.05, 0.16, 0.05, 0.25} or int[] {1028443341, 1042536202, 1028443341, 1048576000} */ + (ulong)bVar10 * 4);
			uVar44 = uVar44 + 1;
			fVar49 = 1.25;
			if (!bVar10) {
				fVar49 = 0.6;
			}
			pWVar34.selected = bVar10;
			pWVar34.fill = fVar50;
			pWVar34.edge = fVar49;
		} while (uVar44 != 3);
		lVar43 = 4;
		do {
			uVar47 = (int)lVar43 - 4;
			bVar10 = uVar42 == 0;
			if (uVar42 == 1) {
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar18 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
				if (pSVar18 == null) goto LAB_02c985bc;
				bVar10 = (int)uVar47 < (int)pSVar18.Length;
			}
			pWVar32 = this.subs;
			if (pWVar32 == null) goto LAB_02c985bc;
			if ((uint)pWVar32.Length <= uVar47) goto LAB_02c985c0;
			pWVar34 = pWVar32[lVar43 + -4];
			if (pWVar34 == null) goto LAB_02c985bc;
			pWVar34.on = bVar10;
			if (bVar10 == false) {
				bVar11 = false;
			}
			else {
				bVar11 = uVar47 == this.sub;
			}
			fVar50 = *(float *)(&UNK_011579b0 /* constant table: float[] {0.18, 0.04, 0.22, 1.4} or int[] {1043878380, 1025758986, 1046562734, 1068708659} */ + (ulong)!bVar11 * 4);
			fVar49 = 0.5;
			if (bVar11) {
				fVar49 = 1.2;
			}
			pWVar34.selected = bVar11;
			pTVar46 = pWVar34.label;
			pWVar34.fill = fVar50;
			pWVar34.edge = fVar49;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar46,bVar10,in_x2);
			if (bVar10 != false) {
				pWVar32 = this.subs;
				if (pWVar32 == null) goto LAB_02c985bc;
				if ((uint)pWVar32.Length <= uVar47) goto LAB_02c985c0;
				if (pWVar32[lVar43 + -4] == null) goto LAB_02c985bc;
				pTVar46 = pWVar32[lVar43 + -4].label;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (uVar42 == 1) {
					pSVar18 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
				}
				else {
					pSVar18 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
				}
				if (pSVar18 == null) goto LAB_02c985bc;
				if ((uint)pSVar18.Length <= uVar47) goto LAB_02c985c0;
				if (pTVar46 == null) goto LAB_02c985bc;
				in_x2 = 0x1;
				TMPro_TMP_Text.SetText(pTVar46,pSVar18[lVar43 + -4],true);
			}
			lVar43 = lVar43 + 1;
		} while ((int)lVar43 != 10);
		if (this.view == 1) {
			pTVar46 = this.title;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar18 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
			if (pSVar18 == null) goto LAB_02c985bc;
			uVar47 = (uint)pSVar18.Length;
			uVar3 = this.sub;
			uVar42 = uVar47 - 1;
			if ((int)uVar3 <= (int)uVar42) {
				uVar42 = uVar3;
			}
			uVar2 = 0;
			if (-1 < (int)uVar3) {
				uVar2 = uVar42;
			}
			if (uVar47 <= uVar2) {
		LAB_02c985c0:
				ThrowIndexOutOfRangeException();
			}
			ppSVar19 = pSVar18.m_Items + (long)(int)uVar2 + -4;
			ppSVar36 = &"STORE  -  ";
		LAB_02c97fe8:
			pSVar40 = System_String.Concat(*ppSVar36,ppSVar19[4]);
		}
		else {
			if (this.view == 0) {
				pTVar46 = this.title;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar18 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
				if (pSVar18 == null) goto LAB_02c985bc;
				if ((uint)pSVar18.Length <= (uint)this.sub) goto LAB_02c985c0;
				ppSVar19 = pSVar18.m_Items + (long)this.sub + -4;
				ppSVar36 = &"LOCKER  -  ";
				goto LAB_02c97fe8;
			}
			pTVar46 = this.title;
			pSVar40 = "DRAFTS";
		}
		if (pTVar46 == null) goto LAB_02c985bc;
		method_10 = 0x1;
		TMPro_TMP_Text.SetText(pTVar46,pSVar40,true);
		Wardraft_CargoPlane_ArsenalMirrorPanel.Fill(this,method_00);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutTiles(this,method_01);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutBadges(this,method_02);
		fVar50 = this.scroll;
		iVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_03);
		fVar49 = (float)iVar12 * 0.215 + -0.43;
		if (fVar49 <= 0.0) {
			fVar49 = 0.0;
		}
		if (fVar50 <= fVar49) {
			fVar49 = fVar50;
		}
		if (fVar50 < 0.0) {
			fVar49 = 0.0;
		}
		this.scroll = fVar49;
		if ((this.status == null) || (fVar49 = UnityEngine_Time.get_unscaledTime(), this.statusUntil <= fVar49)) {
			if (this.shown == null) goto LAB_02c985bc;
			if (this.shown._size == 0) {
				if (this.view == 0) {
					ppSVar19 = &"NOTHING HERE YET";
				}
				else if (this.view == 1) {
					if (this.sub == 5) goto LAB_02c980bc;
					ppSVar19 = &"COMING SOON";
				}
				else {
					ppSVar19 = &"OPENING SOON";
				}
				goto LAB_02c98100;
			}
		LAB_02c980bc:
			pTVar46 = this.message;
		LAB_02c98194:
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar46,false,method_10);
		}
		else {
			ppSVar19 = &this.status;
		LAB_02c98100:
			pSVar40 = *ppSVar19;
			pTVar46 = this.message;
			if (pSVar40 == null) goto LAB_02c98194;
			bVar10 = this.popOpen;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar46,bVar10 != true,method_10);
			if (this.message == null) goto LAB_02c985bc;
			method_10 = 0x1;
			TMPro_TMP_Text.SetText(this.message,pSVar40,true);
			if (this.message == null) goto LAB_02c985bc;
			pUVar15 = TMPro_TextMeshPro.get_transform(this.message);
			if (this.shown == null) goto LAB_02c985bc;
			bVar10 = this.view != 1;
			if (this.shown._size == 0) {
				if (bVar10) {
					uVar48 = 0x3ca3d70a;
				}
				else {
					uVar48 = *(undefined4 *)(&UNK_01156ec8 /* constant table: float[] {0.02, -0.229, -0.18, 0.18} or int[] {1017370378, -1100316934, -1103605268, 1043878380} */ + (ulong)(this.sub == 5) * 4);
				}
			}
			else if ((bVar10) || (this.sub != 5)) {
				uVar48 = 0xbe71a9fc;
			}
			else {
				uVar48 = 0xbe6a7efa;
			}
			if (pUVar15 == null) goto LAB_02c985bc;
			auVar5._4_4_ = 0xbb83126f;
			auVar5._0_4_ = uVar48;
			auVar5._8_4_ = 0;
			UnityEngine_Transform.set_localPosition(pUVar15,(UnityEngine_Vector3_o)(auVar5 << 0x20));
			if (this.shown == null) goto LAB_02c985bc;
			if (this.shown._size == 0) {
				if (this.view == 1) {
					bVar10 = this.sub == 5;
				}
				else {
					bVar10 = false;
				}
				bVar10 = (bool)(bVar10 ^ 1);
			}
			else {
				bVar10 = false;
			}
			if (this.message == null) goto LAB_02c985bc;
			__this_00 = TMPro_TMP_Text.get_rectTransform(this.message);
			if (__this_00 == null) goto LAB_02c985bc;
			fVar49 = *(float *)(&UNK_01156aa8 /* constant table: float[] {0.05, 0.03, -0.6, 0.56} or int[] {1028443341, 1022739087, -1088841318, 1057971241} */ + (ulong)!bVar10 * 4);
			UVar59.y = fVar49;
			UVar59.x = 0.78;
			UnityEngine_RectTransform.set_sizeDelta(__this_00,UVar59);
			if (this.message == null) goto LAB_02c985bc;
			TMPro_TMP_Text.set_fontSizeMax(this.message,fVar49 * 7.2);
		}
		pSVar40 = "GET DRAFTS";
		if (this.wantGetDrafts == false) {
			if (this.view == 1) {
				pWVar38 = this.selected;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_10 = 0x0;
				bVar10 = UnityEngine_Object.op_Inequality(pWVar38,null);
				if ((bVar10) && ((this.view != 1 || (this.sub != 5)))) {
					if (this.selected == null) goto LAB_02c985bc;
					pSVar40 = this.selected.id;
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar40);
					pWVar38 = this.selected;
					if (bVar10) {
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar10 = Wardraft_Arsenal_ArsenalStore.IsEquipped(pWVar38);
						ppSVar19 = &"EQUIPPED";
						if (!bVar10) {
							ppSVar19 = &"EQUIP";
						}
						pSVar40 = *ppSVar19;
						goto LAB_02c982a0;
					}
					if (pWVar38 == null) goto LAB_02c985bc;
					pSVar40 = Wardraft_Arsenal_Wallet.Format((long)pWVar38.price);
					method_10 = " DRAFTS";
					pSVar40 = System_String.Concat("BUY  ",pSVar40," DRAFTS");
					bVar10 = true;
					goto LAB_02c982a4;
				}
			}
			pWVar34 = this.actionEl;
			bVar10 = false;
		LAB_02c9834c:
			if (pWVar34 == null) goto LAB_02c985bc;
			pWVar34.on = false;
		}
		else {
		LAB_02c982a0:
			bVar10 = false;
		LAB_02c982a4:
			pWVar34 = this.actionEl;
			if (pSVar40 == null) goto LAB_02c9834c;
			if (((pWVar34 == null) || (pWVar34.on = (bool)(this.popOpen ^ 1), pWVar34 == null)) || (pWVar34.label == null)) goto LAB_02c985bc;
			method_10 = 0x1;
			TMPro_TMP_Text.SetText(pWVar34.label,pSVar40,true);
			pWVar34 = this.actionEl;
			if (pWVar34 == null) goto LAB_02c985bc;
		}
		pTVar46 = pWVar34.label;
		bVar11 = pWVar34.on;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar46,bVar11 != false,method_10);
		pWVar34 = this.actionEl;
		if (pWVar34 == null) {
		LAB_02c985bc:
			ThrowNullReferenceException();
		}
		bVar11 = this.wantGetDrafts;
		pWVar34.tinted = bVar10;
		iVar12 = 10;
		if (bVar11 != false || bVar10) {
			iVar12 = 5;
		}
		pWVar34.cell = iVar12;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar9 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo;
		pWVar20 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields;
		fVar49 = (pWVar20.Green).a;
		fVar50 = (pWVar20.Green).r;
		fVar52 = (pWVar20.Green).g;
		(pWVar34.tint).b = (pWVar20.Green).b;
		(pWVar34.tint).a = fVar49;
		(pWVar34.tint).r = fVar50;
		(pWVar34.tint).g = fVar52;
		pWVar34 = this.actionEl;
		if (bVar10) {
			if ((pWVar34 == null) || (pWVar34.fill = 0.26, pWVar34 == null)) goto LAB_02c985bc;
			fVar49 = 1.3;
		}
		else {
			if (pWVar34 == null) goto LAB_02c985bc;
			uVar44 = (ulong)(this.wantGetDrafts == false);
			fVar49 = *(float *)(&UNK_01156c60 /* constant table: float[] {1.3, 0.6, 0.4, 0.55} or int[] {1067869798, 1058642330, 1053609165, 1057803469} */ + uVar44 * 4);
			pWVar34.fill = *(float *)(&UNK_01157b78 /* constant table: float[] {0.18, 0.08, 0.3, 1.5} or int[] {1043878380, 1034147594, 1050253722, 1069547520} */ + uVar44 * 4);
		}
		pWVar34.edge = fVar49;
		pWVar34 = this.creditsEl;
		if (pWVar34 == null) goto LAB_02c985bc;
		bVar10 = this.popOpen;
		pTVar46 = pWVar34.label;
		pWVar34.on = (bool)(bVar10 ^ 1);
		if ((pWVar9._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar46,bVar10 == false,method_10);
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(this.creditsAmount,this.popOpen == false, method_10);
		ppSVar19 = &"";
		if ((this.view == 2) && (ppSVar19 = &"PURCHASES GO THROUGH THE META STORE", this.popOpen != false)) {
			ppSVar19 = &"";
		}
		if (this.footer == null) goto LAB_02c985bc;
		method_11 = 0x1;
		TMPro_TMP_Text.SetText(this.footer,*ppSVar19,true);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutPopup(this,method_04);
		uVar42 = this.hovered;
		pMVar17 = (ulong)uVar42;
		if ((-1 < (int)uVar42) && (pWVar34 = Wardraft_CargoPlane_ArsenalMirrorPanel.Find(this,uVar42,method_11), pMVar17 = extraout_x1, pWVar34 == null)) {
			this.hovered = -1;
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,pMVar17);
		this.shownScroll = this.scroll;
		pUVar15 = this.scrollRoot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar10 = UnityEngine_Object.op_Inequality(pUVar15,null);
		pMVar17 = extraout_x1_00;
		if (bVar10) {
			if (this.scrollRoot == null) goto LAB_02ca0bcc;
			auVar4._4_8_ = 0;
			auVar4._0_4_ = this.scroll;
			UnityEngine_Transform.set_localPosition(this.scrollRoot,(UnityEngine_Vector3_o)(auVar4 << 0x20));
			pMVar17 = extraout_x1_01;
		}
		iVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,pMVar17);
		fVar49 = (float)iVar12 * 0.215 + -0.43;
		if (fVar49 <= 0.0) {
			fVar49 = 0.0;
		}
		if (fVar49 <= 0.001) {
			bVar10 = false;
		}
		else {
			bVar10 = this.popOpen == false;
		}
		pWVar34 = this.barTrack;
		if (pWVar34 == null) goto LAB_02ca0bcc;
		pWVar37 = this.barThumb;
		if (pWVar34.on == bVar10) {
			if (pWVar37 == null) goto LAB_02ca0bcc;
			if (pWVar37.on != bVar10) goto LAB_02ca093c;
		}
		else {
			if (pWVar37 == null) goto LAB_02ca0bcc;
		LAB_02ca093c:
			pWVar37.on = bVar10;
			pWVar34.on = bVar10;
			Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,method_05);
		}
		if (bVar10 == false) {
			return;
		}
		if (this.barThumb != null) {
			iVar12 = this.barThumb.v;
			if (iVar12 < 0) {
				return;
			}
			if ((this.main != null) && (pSVar21 = this.main.pos, pSVar21 != null))
			{
				fVar50 = (0.43 / (fVar49 + 0.43)) * 0.43;
				if (fVar50 <= 0.04) {
					fVar50 = 0.04;
				}
				fVar52 = fVar50 * 0.5;
				fVar49 = (0.215 - fVar52) - (0.43 - fVar50) * (this.scroll / fVar49);
				value.y = fVar49 - fVar52;
				value.x = 0.395;
				value.z = -0.0015;
				System_Collections_Generic_List<Vector3>.set_Item(pSVar21,iVar12,value, Method_System_Collections_Generic_List<Vector3>_set_Item__);
				if ((this.main != null) && (pSVar21 = this.main.pos, pSVar21 != null)) {
					value_00.y = fVar49 - fVar52;
					value_00.x = 0.405;
					value_00.z = -0.0015;
					System_Collections_Generic_List<Vector3>.set_Item(pSVar21,iVar12 + 1,value_00, Method_System_Collections_Generic_List<Vector3>_set_Item__);
					if ((this.main != null) && (pSVar21 = this.main.pos, pSVar21 != null)) {
						value_01.y = fVar52 + fVar49;
						value_01.x = 0.405;
						value_01.z = -0.0015;
						System_Collections_Generic_List<Vector3>.set_Item(pSVar21,iVar12 + 2,value_01,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
						if ((this.main != null) && (pSVar21 = this.main.pos, pSVar21 != null)) {
							value_02.y = fVar52 + fVar49;
							value_02.x = 0.395;
							value_02.z = -0.0015;
							System_Collections_Generic_List<Vector3>.set_Item(pSVar21,iVar12 + 3,value_02,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
							if (this.barThumb != null) {
								fVar52 = this.barThumb.edge;
								uVar42 = 0;
								do {
									if ((this.main == null) || (pSVar23 = this.main.rect, pSVar23 == null)) goto LAB_02ca0bcc;
									value_03.y = fVar50;
									value_03.x = 0.01;
									lVar43 = (ulong)(uint)fVar52 << 0x20;
									value_03.z = (float)(int)lVar43;
									value_03.w = (float)(int)((ulong)lVar43 >> 0x20);
									System_Collections_Generic_List<Vector4>.set_Item(pSVar23,iVar12 + uVar42,value_03,  Method_System_Collections_Generic_List<Vector4>_set_Item__);
									if ((this.main == null) || (pSVar22 = this.main.uv, pSVar22 == null)) goto LAB_02ca0bcc;
									fVar53 = fVar50;
									if (uVar42 < 2) {
										fVar53 = 0.0;
									}
									fVar55 = 0.01;
									if (1 < uVar42 - 1) {
										fVar55 = 0.0;
									}
									UVar54.y = fVar53;
									UVar54.x = fVar55;
									System_Collections_Generic_List<Vector2>.set_Item(pSVar22,iVar12 + uVar42,UVar54,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
									uVar42 = uVar42 + 1;
								} while (uVar42 != 4);
								pWVar34 = this.barThumb;
								if (pWVar34 != null) {
									(pWVar34.pos).x = 0.4;
									(pWVar34.pos).y = fVar49;
									pWVar34 = this.barThumb;
									if (pWVar34 != null) {
										(pWVar34.size).x = 0.01;
										(pWVar34.size).y = fVar50;
										pWVar16 = this.main;
										if ((pWVar16 != null) && (pWVar16.mesh != null)) {
											UnityEngine_Mesh.SetVertices(pWVar16.mesh,pWVar16.pos);
											pWVar16 = this.main;
											if ((pWVar16 != null) && (pWVar16.mesh != null)) {
												UnityEngine_Mesh.SetUVs(pWVar16.mesh,0,pWVar16.uv);
												pWVar16 = this.main;
												if ((pWVar16 != null) && (pUVar41 = pWVar16.mesh, pUVar41 != null)) {
													pSVar23 = pWVar16.rect;
													uVar48 = FUN_0323519c(pSVar23, Method_UnityEngine_NoAllocHelpers_SafeLength<Vector4>__);
													pMVar17 = Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__;
													if (*(long *)(Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__ + 0x38) == 0) {
														func_0x02600a0c(&UnityEngine_Debug_TypeInfo,1,4,pSVar23,0,uVar48,0);
														func_0x02600a0c(&"The uv index is invalid. Must be in the range 0 to 7.");
														if (*(long *)(pMVar17 + 0x38) == 0) {
															func_0x025e3510(pMVar17);
														}
													}
													uVar14 = FUN_05448fc0(1,0);
													FUN_03224c80(pUVar41,uVar14,0,4,pSVar23,0,uVar48,0);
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
		LAB_02ca0bcc:
		ThrowNullReferenceException();
		LAB_02ca2d74:
		if (!bVar10) {
			return;
		}
		pWVar16 = this.list;
		if ((pWVar16 != null) && (pSVar21 = pWVar16.pos, pSVar21 != null)) {
			pSVar21._size = 0;
			pSVar21._version = pSVar21._version + 1;
			pSVar22 = pWVar16.uv;
			if (pSVar22 != null) {
				pSVar22._size = 0;
				pSVar22._version = pSVar22._version + 1;
				pSVar23 = pWVar16.rect;
				if (pSVar23 != null) {
					pSVar23._size = 0;
					pSVar23._version = pSVar23._version + 1;
					pSVar23 = pWVar16.cell;
					if (pSVar23 != null) {
						pSVar23._size = 0;
						pSVar23._version = pSVar23._version + 1;
						pSVar24 = pWVar16.col;
						if (pSVar24 != null) {
							pSVar24._size = 0;
							pSVar24._version = pSVar24._version + 1;
							pSVar25 = pWVar16.tris;
							if (pSVar25 != null) {
								pSVar25._size = 0;
								pSVar25._version = pSVar25._version + 1;
								pSVar21 = this.cPos;
								if (pSVar21 != null) {
									pSVar21._size = 0;
									pSVar21._version = pSVar21._version + 1;
									pSVar22 = this.cUv;
									if (pSVar22 != null) {
										pSVar22._size = 0;
										pSVar22._version = pSVar22._version + 1;
										pSVar25 = this.cTris;
										if (pSVar25 != null) {
											pSVar25._size = 0;
											pSVar25._version = pSVar25._version + 1;
											__this_01 = pWVar16.els;
											if (__this_01 != null) {
												UVar51 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
												iVar12 = 0;
												do {
													if (__this_01._size <= iVar12) {
														if (pWVar16.mesh == null) break;
														UnityEngine_Mesh.Clear(pWVar16.mesh);
														if (pWVar16.mesh == null) break;
														UnityEngine_Mesh.SetVertices(pWVar16.mesh,pWVar16.pos);
														if (pWVar16.mesh == null) break;
														UnityEngine_Mesh.SetUVs(pWVar16.mesh,0,pWVar16.uv);
														if (pWVar16.mesh == null) break;
														UnityEngine_Mesh.SetUVs(pWVar16.mesh,1,pWVar16.rect);
														if (pWVar16.mesh == null) break;
														pMVar17 = 0x0;
														UnityEngine_Mesh.SetUVs(pWVar16.mesh,2,pWVar16.cell);
														Wardraft_CargoPlane_ArsenalMirrorPanel.UpdateColours(__this_02,pWVar16,true,pMVar17);
														if (pWVar16.mesh == null) break;
														UnityEngine_Mesh.SetTriangles(pWVar16.mesh,pWVar16.tris,0);
														pWVar30 = this.list;
														if (pWVar16 == pWVar30) {
															pUVar41 = pWVar16.mesh;
															iVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_06);
															iVar13 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_07);
															if (pUVar41 == null) break;
															UStack_b8.m_Center.z = 0.0;
															UStack_b8.m_Extents.x = 0.48000002;
															UStack_b8.m_Center.y = (float)-iVar12 * 0.215 * 0.5;
															UStack_b8.m_Extents.y = ((float)iVar13 * 0.215 + 0.92) * 0.5;
															UStack_b8.m_Center.x = 0.0;
															UStack_b8.m_Extents.z = 0.025;
															UnityEngine_Mesh.set_bounds(pUVar41,&UStack_b8);
															pWVar30 = this.list;
														}
														lVar43 = 0x210;
														if (pWVar16 != pWVar30) {
															lVar43 = 0x208;
														}
														pUVar45 = *(UnityEngine_Object_o **)((long)&this.klass + lVar43);
														lVar43 = 0x220;
														if (pWVar16 != pWVar30) {
															lVar43 = 0x218;
														}
														__this_03 = *(UnityEngine_Renderer_o **)((long)&this.klass + lVar43);
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar10 = UnityEngine_Object.op_Inequality(pUVar45,null);
														if (bVar10) {
															if (pUVar45 == null) break;
															UnityEngine_Mesh.Clear(pUVar45);
															UnityEngine_Mesh.SetVertices(pUVar45,this.cPos);
															UnityEngine_Mesh.SetUVs(pUVar45,0,this.cUv);
															UnityEngine_Mesh.SetTriangles(pUVar45,this.cTris,0);
															if (pWVar16 == this.list) {
																iVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_08);
																fVar49 = (float)-iVar12 * 0.215 * 0.5;
																iVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_09);
																UStack_d0.m_Center.z = 0.0;
																UStack_d0.m_Extents.y = ((float)iVar12 * 0.215 + 0.92) * 0.5;
																UStack_d0.m_Center.x = 0.0;
															}
															else {
																UStack_d0.m_Extents.y = 0.51;
																pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
																UStack_d0.m_Center.x = (pUVar31.zeroVector).x;
																fVar49 = (pUVar31.zeroVector).y;
																UStack_d0.m_Center.z = (pUVar31.zeroVector).z;
															}
															UStack_d0.m_Extents.x = 0.48000002;
															UStack_d0.m_Extents.z = 0.025;
															UStack_d0.m_Center.y = fVar49;
															UnityEngine_Mesh.set_bounds(pUVar45,&UStack_d0);
															if ((this.cPos == null) || (__this_03 == null)) break;
															UnityEngine_Renderer.set_enabled(__this_03,0 < this.cPos._size);
															if (this.cPos == null) break;
															iVar13 = this.cPos._size;
															iVar12 = iVar13 + 3;
															if (-1 < iVar13) {
																iVar12 = iVar13;
															}
															iVar12 = iVar12 >> 2;
															if (pWVar16 == this.list) {
																iVar13 = this.coinMainQuads;
																this.coinListQuads = iVar12;
															}
															else {
																this.coinMainQuads = iVar12;
																iVar13 = iVar12;
																iVar12 = this.coinListQuads;
															}
															this._CoinQuads_k__BackingField = iVar12 + iVar13;
														}
														return;
													}
													pMVar17 = Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__;
													pWVar34 =  System_Collections_Generic_List<object>.get_Item(__this_01, iVar12,

																										Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__);
													if (pWVar34 == null) break;
													pWVar34.v = -1;
													if (pWVar34.on != false) {
														if (pWVar16.pos == null) break;
														iVar13 = pWVar16.pos._size;
														pWVar34.coinDrawn = false;
														pWVar34.v = iVar13;
														if (pWVar34 == this.backdrop) {
															fVar49 = 0.0;
														}
														else if (pWVar34 == this.popBox) {
															fVar49 = -0.005;
														}
														else if ((pWVar34.button == false) || (2 < pWVar34.id - 0x32U)) {
															fVar49 = *(float *)(&UNK_01157cb0 /* constant table: float[] {-0.0015, -0.0055} or int[] {-1161520218, -1145816744, 100, 2} */ + (ulong)(pWVar34 == this.popIcon) * 4);
														}
														else {
															fVar49 = -0.006;
														}
														UVar59 = pWVar34.pos;
														pUVar1 = &pWVar34.size;
														UVar54 = *pUVar1;
														fVar50 = pWVar34.edge;
														uVar48 = 0;
														if ((pWVar34.last).r != 0) {
															uVar48 = 0x40000000;
														}
														if (pWVar34.tinted == false) {
															pUVar26 = UnityEngine_Vector4_TypeInfo.static_fields;
															fVar52 = (pUVar26.zeroVector).w;
															pUVar6 = &pUVar26.zeroVector;
															pUVar7 = &pUVar26.zeroVector;
														}
														else {
															pUVar26 = (UnityEngine_Vector4_StaticFields *)&pWVar34.tint;
															pUVar6 = &pWVar34.tint;
															pUVar7 = &pWVar34.tint;
															fVar52 = 1.0;
														}
														fVar53 = (pUVar26.zeroVector).x;
														fVar55 = pUVar6.g;
														fVar56 = pUVar7.b;
														if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														rect.z = (float)uVar48;
														rect.x = pUVar1.x;
														rect.y = pUVar1.y;
														rect.w = fVar50;
														cell.y = fVar55;
														cell.x = fVar53;
														cell.z = fVar56;
														cell.w = fVar52;
														Wardraft_CargoPlane_ArsenalMirrorPanel.Quad(pWVar16,UVar59,UVar54,fVar49,rect,cell,true,pMVar17);
														uVar42 = pWVar34.cell;
														if (uVar42 == 5) {
															pUVar45 = this.coinMesh;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															pMVar17 = 0x0;
															bVar10 = UnityEngine_Object.op_Inequality(pUVar45,null);
															if (!bVar10) {
																uVar42 = pWVar34.cell;
																goto LAB_02ca1188;
															}
															fVar50 = (pWVar34.iconSize).x;
															fVar52 = (pWVar34.iconSize).y;
															pWVar34.coinDrawn = true;
															pMVar17 = Method_System_Collections_Generic_List<Vector3>_Add__;
															pSVar21 = this.cPos;
															if (fVar52 <= fVar50) {
																fVar50 = fVar52;
															}
															if (pSVar21 == null) break;
															uVar42 = pSVar21._size;
															fVar52 = (pWVar34.pos).x;
															fVar53 = (pWVar34.pos).y;
															fVar55 = (pWVar34.iconPos).x;
															fVar56 = (pWVar34.iconPos).y;
															pUVar27 = pSVar21._items;
															pSVar21._version = pSVar21._version + 1;
															if (pUVar27 == null) break;
															fVar52 = fVar52 + fVar55;
															fVar53 = fVar53 + fVar56;
															fVar50 = fVar50 * 0.56;
															fVar56 = fVar52 - fVar50;
															fVar57 = fVar53 - fVar50;
															fVar55 = fVar49 + -0.0012;
															if (uVar42 < (uint)pUVar27.Length) {
																pSVar21._size = uVar42 + 1;
																pUVar27[(int)uVar42].x = fVar56;
																pUVar27[(int)uVar42].y = fVar57;
																pUVar27[(int)uVar42].z = fVar55;
															}
															else {
																item.y = fVar57;
																item.x = fVar56;
																item.z = fVar55;
																System_Collections_Generic_List<Vector3>.AddWithResize(pSVar21,item, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
															}
															pMVar17 = Method_System_Collections_Generic_List<Vector3>_Add__;
															pSVar21 = this.cPos;
															if (pSVar21 == null) break;
															pUVar27 = pSVar21._items;
															pSVar21._version = pSVar21._version + 1;
															if (pUVar27 == null) break;
															uVar47 = pSVar21._size;
															fVar52 = fVar52 + fVar50;
															if (uVar47 < (uint)pUVar27.Length) {
																pSVar21._size = uVar47 + 1;
																pUVar27[(int)uVar47].x = fVar52;
																pUVar27[(int)uVar47].y = fVar57;
																pUVar27[(int)uVar47].z = fVar55;
															}
															else {
																item_00.y = fVar57;
																item_00.x = fVar52;
																item_00.z = fVar55;
																System_Collections_Generic_List<Vector3>.AddWithResize(pSVar21,item_00, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
															}
															pMVar17 = Method_System_Collections_Generic_List<Vector3>_Add__;
															pSVar21 = this.cPos;
															if (pSVar21 == null) break;
															pUVar27 = pSVar21._items;
															pSVar21._version = pSVar21._version + 1;
															if (pUVar27 == null) break;
															uVar47 = pSVar21._size;
															fVar53 = fVar53 + fVar50;
															if (uVar47 < (uint)pUVar27.Length) {
																pSVar21._size = uVar47 + 1;
																pUVar27[(int)uVar47].x = fVar52;
																pUVar27[(int)uVar47].y = fVar53;
																pUVar27[(int)uVar47].z = fVar55;
															}
															else {
																item_01.y = fVar53;
																item_01.x = fVar52;
																item_01.z = fVar55;
																System_Collections_Generic_List<Vector3>.AddWithResize(pSVar21,item_01, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
															}
															pMVar17 = Method_System_Collections_Generic_List<Vector3>_Add__;
															pSVar21 = this.cPos;
															if (pSVar21 == null) break;
															pUVar27 = pSVar21._items;
															pSVar21._version = pSVar21._version + 1;
															if (pUVar27 == null) break;
															uVar47 = pSVar21._size;
															if (uVar47 < (uint)pUVar27.Length) {
																pSVar21._size = uVar47 + 1;
																pUVar27[(int)uVar47].x = fVar56;
																pUVar27[(int)uVar47].y = fVar53;
																pUVar27[(int)uVar47].z = fVar55;
															}
															else {
																item_02.y = fVar53;
																item_02.x = fVar56;
																item_02.z = fVar55;
																System_Collections_Generic_List<Vector3>.AddWithResize(pSVar21,item_02, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
															}
															pMVar17 = Method_System_Collections_Generic_List<Vector2>_Add__;
															pSVar22 = this.cUv;
															if (pSVar22 == null) break;
															pUVar28 = pSVar22._items;
															pSVar22._version = pSVar22._version + 1;
															if (pUVar28 == null) break;
															uVar47 = pSVar22._size;
															if (uVar47 < (uint)pUVar28.Length) {
																pSVar22._size = uVar47 + 1;
																pUVar28[(int)uVar47].x = 0.0;
																pUVar28[(int)uVar47].y = 0.0;
															}
															else {
																System_Collections_Generic_List<Vector2>.AddWithResize(pSVar22,(UnityEngine_Vector2_o)0x0, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
															}
															pMVar17 = Method_System_Collections_Generic_List<Vector2>_Add__;
															pSVar22 = this.cUv;
															if (pSVar22 == null) break;
															pUVar28 = pSVar22._items;
															pSVar22._version = pSVar22._version + 1;
															if (pUVar28 == null) break;
															uVar47 = pSVar22._size;
															if (uVar47 < (uint)pUVar28.Length) {
																pSVar22._size = uVar47 + 1;
																pUVar28[(int)uVar47].x = 1.0;
																pUVar28[(int)uVar47].y = 0.0;
															}
															else {
																System_Collections_Generic_List<Vector2>.AddWithResize(pSVar22,(UnityEngine_Vector2_o)0x3f800000, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
															}
															pMVar17 = Method_System_Collections_Generic_List<Vector2>_Add__;
															pSVar22 = this.cUv;
															if (pSVar22 == null) break;
															pUVar28 = pSVar22._items;
															pSVar22._version = pSVar22._version + 1;
															if (pUVar28 == null) break;
															uVar47 = pSVar22._size;
															if (uVar47 < (uint)pUVar28.Length) {
																pSVar22._size = uVar47 + 1;
																pUVar28[(int)uVar47] = UVar51;
															}
															else {
																System_Collections_Generic_List<Vector2>.AddWithResize(pSVar22,(UnityEngine_Vector2_o)0x3f8000003f800000, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
															}
															pMVar17 = Method_System_Collections_Generic_List<Vector2>_Add__;
															pSVar22 = this.cUv;
															if (pSVar22 == null) break;
															pUVar28 = pSVar22._items;
															pSVar22._version = pSVar22._version + 1;
															if (pUVar28 == null) break;
															uVar47 = pSVar22._size;
															if (uVar47 < (uint)pUVar28.Length) {
																pSVar22._size = uVar47 + 1;
																pUVar28[(int)uVar47].x = 0.0;
																pUVar28[(int)uVar47].y = 1.0;
															}
															else {
																System_Collections_Generic_List<Vector2>.AddWithResize(pSVar22,(UnityEngine_Vector2_o)0x3f80000000000000, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
															}
															pMVar17 = Method_System_Collections_Generic_List<int>_Add__;
															pSVar25 = this.cTris;
															if (pSVar25 == null) break;
															pSVar29 = pSVar25._items;
															pSVar25._version = pSVar25._version + 1;
															if (pSVar29 == null) break;
															uVar47 = pSVar25._size;
															if (uVar47 < (uint)pSVar29.Length) {
																pSVar25._size = uVar47 + 1;
																pSVar29[(int)uVar47] = uVar42;
															}
															else {
																System_Collections_Generic_List<int>.AddWithResize(pSVar25,uVar42, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
																pSVar25 = this.cTris;
																if (pSVar25 == null) break;
															}
															pMVar17 = Method_System_Collections_Generic_List<int>_Add__;
															pSVar29 = pSVar25._items;
															pSVar25._version = pSVar25._version + 1;
															if (pSVar29 == null) break;
															uVar47 = pSVar25._size;
															iVar13 = uVar42 + 2;
															if (uVar47 < (uint)pSVar29.Length) {
																pSVar25._size = uVar47 + 1;
																pSVar29[(int)uVar47] = iVar13;
															}
															else {
																System_Collections_Generic_List<int>.AddWithResize(pSVar25,iVar13, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
																pSVar25 = this.cTris;
																if (pSVar25 == null) break;
															}
															pMVar17 = Method_System_Collections_Generic_List<int>_Add__;
															pSVar29 = pSVar25._items;
															pSVar25._version = pSVar25._version + 1;
															if (pSVar29 == null) break;
															uVar47 = pSVar25._size;
															if (uVar47 < (uint)pSVar29.Length) {
																pSVar25._size = uVar47 + 1;
																pSVar29[(int)uVar47] = uVar42 + 1;
															}
															else {
																System_Collections_Generic_List<int>.AddWithResize(pSVar25,uVar42 + 1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
																pSVar25 = this.cTris;
																if (pSVar25 == null) break;
															}
															pMVar17 = Method_System_Collections_Generic_List<int>_Add__;
															pSVar29 = pSVar25._items;
															pSVar25._version = pSVar25._version + 1;
															if (pSVar29 == null) break;
															uVar47 = pSVar25._size;
															if (uVar47 < (uint)pSVar29.Length) {
																pSVar25._size = uVar47 + 1;
																pSVar29[(int)uVar47] = uVar42;
															}
															else {
																System_Collections_Generic_List<int>.AddWithResize(pSVar25,uVar42, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
																pSVar25 = this.cTris;
																if (pSVar25 == null) break;
															}
															pMVar17 = Method_System_Collections_Generic_List<int>_Add__;
															pSVar29 = pSVar25._items;
															pSVar25._version = pSVar25._version + 1;
															if (pSVar29 == null) break;
															uVar47 = pSVar25._size;
															if (uVar47 < (uint)pSVar29.Length) {
																pSVar25._size = uVar47 + 1;
																pSVar29[(int)uVar47] = uVar42 + 3;
															}
															else {
																System_Collections_Generic_List<int>.AddWithResize(pSVar25,uVar42 + 3, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
																pSVar25 = this.cTris;
																if (pSVar25 == null) break;
															}
															pMVar17 = Method_System_Collections_Generic_List<int>_Add__;
															pSVar29 = pSVar25._items;
															pSVar25._version = pSVar25._version + 1;
															if (pSVar29 == null) break;
															uVar42 = pSVar25._size;
															if (uVar42 < (uint)pSVar29.Length) {
																pSVar25._size = uVar42 + 1;
																pSVar29[(int)uVar42] = iVar13;
															}
															else {
																System_Collections_Generic_List<int>.AddWithResize(pSVar25,iVar13, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
															}
														}
														else {
		LAB_02ca1188:
															if (-1 < (int)uVar42) {
																UVar54 = pWVar34.pos;
																UVar58 = pWVar34.iconPos;
																pUVar1 = &pWVar34.iconSize;
																UVar59 = *pUVar1;
																if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2). cctor_finished == 0) {
																	func_0x02600b6c();
																}
																c.x = UVar54.x + UVar58.x;
																rect_00.z = 1.0;
																rect_00.x = pUVar1.x;
																rect_00.y = pUVar1.y;
																rect_00.w = 0.0;
																cell_00.y = 1.0 - (float)((uVar42 >> 2) + 1) * 0.25;
																cell_00.x = (float)(uVar42 & 3) * 0.25;
																cell_00.z = 0.25;
																cell_00.w = 0.25;
																c.y = UVar54.y + UVar58.y;
																Wardraft_CargoPlane_ArsenalMirrorPanel.Quad(pWVar16,c,UVar59,fVar49 + -0.001,rect_00,cell_00,false, pMVar17);
															}
														}
														if (pWVar34.priceCoin != false) {
															pUVar45 = this.coinMesh;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar10 = UnityEngine_Object.op_Inequality(pUVar45,null);
															if (bVar10) {
																pTVar46 = pWVar34.sub;
																if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																bVar10 = UnityEngine_Object.op_Inequality(pTVar46, 0x0);
																if (bVar10) {
																	pTVar46 = pWVar34.sub;
																	if (pTVar46 == null) break;
																	(*(pTVar46.klass.vtable)._106_ForceMeshUpdate.methodPtr) (pTVar46,0,0, (pTVar46.klass.vtable)._106_ForceMeshUpdate.method);
																	pTVar46 = pWVar34.sub;
																	if (pTVar46 == null) break;
																	uVar48 = (*(pTVar46.klass.vtable)._84_get_preferredWidth.methodPtr)(pTVar46,(pTVar46.klass.vtable)._84_get_preferredWidth. method);
																	pMVar17 = Method_System_Collections_Generic_List<Vector3>_Add__;
																	pSVar21 = this.cPos;
																	if (pSVar21 == null) break;
																	uVar42 = pSVar21._size;
																	fVar50 = (pWVar34.pos).x;
																	fVar52 = (pWVar34.pos).y;
																	pUVar27 = pSVar21._items;
																	pSVar21._version = pSVar21._version + 1;
																	if (pUVar27 == null) break;
																	fVar53 = (float)NEON_fminnm(uVar48,0x3e1a0275);
																	fVar52 = fVar52 + -0.08;
																	fVar50 = fVar50 + fVar53 * -0.5 + -0.011;
																	fVar49 = fVar49 + -0.0022;
																	fVar53 = fVar50 + -0.0085;
																	fVar55 = fVar52 + -0.0085;
																	if (uVar42 < (uint)pUVar27.Length) {
																		pSVar21._size = uVar42 + 1;
																		pUVar27[(int)uVar42].x = fVar53;
																		pUVar27[(int)uVar42].y = fVar55;
																		pUVar27[(int)uVar42].z = fVar49;
																	}
																	else {
																		item_03.y = fVar55;
																		item_03.x = fVar53;
																		item_03.z = fVar49;
																		System_Collections_Generic_List<Vector3>.AddWithResize(pSVar21,item_03, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
																	}
																	pMVar17 = Method_System_Collections_Generic_List<Vector3>_Add__;
																	pSVar21 = this.cPos;
																	if (pSVar21 == null) break;
																	pUVar27 = pSVar21._items;
																	pSVar21._version = pSVar21._version + 1;
																	if (pUVar27 == null) break;
																	uVar47 = pSVar21._size;
																	fVar50 = fVar50 + 0.0085;
																	if (uVar47 < (uint)pUVar27.Length) {
																		pSVar21._size = uVar47 + 1;
																		pUVar27[(int)uVar47].x = fVar50;
																		pUVar27[(int)uVar47].y = fVar55;
																		pUVar27[(int)uVar47].z = fVar49;
																	}
																	else {
																		item_04.y = fVar55;
																		item_04.x = fVar50;
																		item_04.z = fVar49;
																		System_Collections_Generic_List<Vector3>.AddWithResize(pSVar21,item_04, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
																	}
																	pMVar17 = Method_System_Collections_Generic_List<Vector3>_Add__;
																	pSVar21 = this.cPos;
																	if (pSVar21 == null) break;
																	pUVar27 = pSVar21._items;
																	pSVar21._version = pSVar21._version + 1;
																	if (pUVar27 == null) break;
																	uVar47 = pSVar21._size;
																	fVar52 = fVar52 + 0.0085;
																	if (uVar47 < (uint)pUVar27.Length) {
																		pSVar21._size = uVar47 + 1;
																		pUVar27[(int)uVar47].x = fVar50;
																		pUVar27[(int)uVar47].y = fVar52;
																		pUVar27[(int)uVar47].z = fVar49;
																	}
																	else {
																		item_05.y = fVar52;
																		item_05.x = fVar50;
																		item_05.z = fVar49;
																		System_Collections_Generic_List<Vector3>.AddWithResize(pSVar21,item_05, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
																	}
																	pMVar17 = Method_System_Collections_Generic_List<Vector3>_Add__;
																	pSVar21 = this.cPos;
																	if (pSVar21 == null) break;
																	pUVar27 = pSVar21._items;
																	pSVar21._version = pSVar21._version + 1;
																	if (pUVar27 == null) break;
																	uVar47 = pSVar21._size;
																	if (uVar47 < (uint)pUVar27.Length) {
																		pSVar21._size = uVar47 + 1;
																		pUVar27[(int)uVar47].x = fVar53;
																		pUVar27[(int)uVar47].y = fVar52;
																		pUVar27[(int)uVar47].z = fVar49;
																	}
																	else {
																		item_06.y = fVar52;
																		item_06.x = fVar53;
																		item_06.z = fVar49;
																		System_Collections_Generic_List<Vector3>.AddWithResize(pSVar21,item_06, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
																	}
																	pMVar17 = Method_System_Collections_Generic_List<Vector2>_Add__;
																	pSVar22 = this.cUv;
																	if (pSVar22 == null) break;
																	pUVar28 = pSVar22._items;
																	pSVar22._version = pSVar22._version + 1;
																	if (pUVar28 == null) break;
																	uVar47 = pSVar22._size;
																	if (uVar47 < (uint)pUVar28.Length) {
																		pSVar22._size = uVar47 + 1;
																		pUVar28[(int)uVar47].x = 0.0;
																		pUVar28[(int)uVar47].y = 0.0;
																	}
																	else {
																		System_Collections_Generic_List<Vector2>.AddWithResize(pSVar22,(UnityEngine_Vector2_o)0x0, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
																	}
																	pMVar17 = Method_System_Collections_Generic_List<Vector2>_Add__;
																	pSVar22 = this.cUv;
																	if (pSVar22 == null) break;
																	pUVar28 = pSVar22._items;
																	pSVar22._version = pSVar22._version + 1;
																	if (pUVar28 == null) break;
																	uVar47 = pSVar22._size;
																	if (uVar47 < (uint)pUVar28.Length) {
																		pSVar22._size = uVar47 + 1;
																		pUVar28[(int)uVar47].x = 1.0;
																		pUVar28[(int)uVar47].y = 0.0;
																	}
																	else {
																		System_Collections_Generic_List<Vector2>.AddWithResize(pSVar22,(UnityEngine_Vector2_o)0x3f800000, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
																	}
																	pMVar17 = Method_System_Collections_Generic_List<Vector2>_Add__;
																	pSVar22 = this.cUv;
																	if (pSVar22 == null) break;
																	pUVar28 = pSVar22._items;
																	pSVar22._version = pSVar22._version + 1;
																	if (pUVar28 == null) break;
																	uVar47 = pSVar22._size;
																	if (uVar47 < (uint)pUVar28.Length) {
																		pSVar22._size = uVar47 + 1;
																		pUVar28[(int)uVar47] = UVar51;
																	}
																	else {
																		System_Collections_Generic_List<Vector2>.AddWithResize(pSVar22,(UnityEngine_Vector2_o)0x3f8000003f800000, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
																	}
																	pMVar17 = Method_System_Collections_Generic_List<Vector2>_Add__;
																	pSVar22 = this.cUv;
																	if (pSVar22 == null) break;
																	pUVar28 = pSVar22._items;
																	pSVar22._version = pSVar22._version + 1;
																	if (pUVar28 == null) break;
																	uVar47 = pSVar22._size;
																	if (uVar47 < (uint)pUVar28.Length) {
																		pSVar22._size = uVar47 + 1;
																		pUVar28[(int)uVar47].x = 0.0;
																		pUVar28[(int)uVar47].y = 1.0;
																	}
																	else {
																		System_Collections_Generic_List<Vector2>.AddWithResize(pSVar22,(UnityEngine_Vector2_o)0x3f80000000000000, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
																	}
																	pMVar17 = Method_System_Collections_Generic_List<int>_Add__;
																	pSVar25 = this.cTris;
																	if (pSVar25 == null) break;
																	pSVar29 = pSVar25._items;
																	pSVar25._version = pSVar25._version + 1;
																	if (pSVar29 == null) break;
																	uVar47 = pSVar25._size;
																	if (uVar47 < (uint)pSVar29.Length) {
																		pSVar25._size = uVar47 + 1;
																		pSVar29[(int)uVar47] = uVar42;
																	}
																	else {
																		System_Collections_Generic_List<int>.AddWithResize(pSVar25,uVar42, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
																		pSVar25 = this.cTris;
																		if (pSVar25 == null) break;
																	}
																	pMVar17 = Method_System_Collections_Generic_List<int>_Add__;
																	pSVar29 = pSVar25._items;
																	pSVar25._version = pSVar25._version + 1;
																	if (pSVar29 == null) break;
																	uVar47 = pSVar25._size;
																	iVar13 = uVar42 + 2;
																	if (uVar47 < (uint)pSVar29.Length) {
																		pSVar25._size = uVar47 + 1;
																		pSVar29[(int)uVar47] = iVar13;
																	}
																	else {
																		System_Collections_Generic_List<int>.AddWithResize(pSVar25,iVar13, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
																		pSVar25 = this.cTris;
																		if (pSVar25 == null) break;
																	}
																	pMVar17 = Method_System_Collections_Generic_List<int>_Add__;
																	pSVar29 = pSVar25._items;
																	pSVar25._version = pSVar25._version + 1;
																	if (pSVar29 == null) break;
																	uVar47 = pSVar25._size;
																	if (uVar47 < (uint)pSVar29.Length) {
																		pSVar25._size = uVar47 + 1;
																		pSVar29[(int)uVar47] = uVar42 + 1;
																	}
																	else {
																		System_Collections_Generic_List<int>.AddWithResize(pSVar25,uVar42 + 1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
																		pSVar25 = this.cTris;
																		if (pSVar25 == null) break;
																	}
																	pMVar17 = Method_System_Collections_Generic_List<int>_Add__;
																	pSVar29 = pSVar25._items;
																	pSVar25._version = pSVar25._version + 1;
																	if (pSVar29 == null) break;
																	uVar47 = pSVar25._size;
																	if (uVar47 < (uint)pSVar29.Length) {
																		pSVar25._size = uVar47 + 1;
																		pSVar29[(int)uVar47] = uVar42;
																	}
																	else {
																		System_Collections_Generic_List<int>.AddWithResize(pSVar25,uVar42, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
																		pSVar25 = this.cTris;
																		if (pSVar25 == null) break;
																	}
																	pMVar17 = Method_System_Collections_Generic_List<int>_Add__;
																	pSVar29 = pSVar25._items;
																	pSVar25._version = pSVar25._version + 1;
																	if (pSVar29 == null) break;
																	uVar47 = pSVar25._size;
																	if (uVar47 < (uint)pSVar29.Length) {
																		pSVar25._size = uVar47 + 1;
																		pSVar29[(int)uVar47] = uVar42 + 3;
																	}
																	else {
																		System_Collections_Generic_List<int>.AddWithResize(pSVar25,uVar42 + 3, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
																		pSVar25 = this.cTris;
																		if (pSVar25 == null) break;
																	}
																	pMVar17 = Method_System_Collections_Generic_List<int>_Add__;
																	pSVar29 = pSVar25._items;
																	pSVar25._version = pSVar25._version + 1;
																	if (pSVar29 == null) break;
																	uVar42 = pSVar25._size;
																	if (uVar42 < (uint)pSVar29.Length) {
																		pSVar25._size = uVar42 + 1;
																		pSVar29[(int)uVar42] = iVar13;
																	}
																	else {
																		System_Collections_Generic_List<int>.AddWithResize(pSVar25,iVar13, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
																	}
																}
															}
														}
														(pWVar34.last).rgba = 0;
													}
													__this_01 = pWVar16.els;
													iVar12 = iVar12 + 1;
												} while (__this_01 != null);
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
		ThrowNullReferenceException();
	}

	private void OpenClaim(string id)
	{
		uint uVar1;
		uint uVar2;
		float fVar3;
		undefined1 auVar4 [12];
		undefined1 auVar5 [12];
		ulonglong uVar6;
		Wardraft_CargoPlane_ArsenalMirrorPanel_c *pWVar7;
		bool bVar8;
		bool bVar9;
		int iVar10;
		undefined4 uVar11;
		System_String_o *pSVar12;
		UnityEngine_Transform_o *pUVar13;
		UnityEngine_RectTransform_o *__this_00;
		System_Collections_Generic_List_Vector3__o *pSVar14;
		System_Collections_Generic_List_Vector4__o *pSVar15;
		System_Collections_Generic_List_Vector2__o *__this_01;
		UnityEngine_Mesh_o *pUVar16;
		Wardraft_Arsenal_ArsenalCatalog_o *__this_02;
		UnityEngine_AudioClip_o *c;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_05;
		MethodInfo *method_06;
		System_String_o *method_07;
		MethodInfo *method_08;
		MethodInfo *pMVar17;
		ulong uVar18;
		System_String_array *pSVar19;
		System_String_o **ppSVar20;
		Wardraft_CargoPlane_ArsenalMirrorPanel_StaticFields *pWVar21;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar22;
		System_String_o **ppSVar23;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar24;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar25;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar26;
		TMPro_TextMeshPro_o *pTVar27;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar28;
		uint uVar29;
		long lVar30;
		uint uVar31;
		float fVar32;
		float fVar33;
		undefined4 uVar34;
		float fVar35;
		float fVar36;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector4_o value_03;
		UnityEngine_Vector2_o value_04;
		UnityEngine_Vector2_o value_05;

		__this_02 = Wardraft_Arsenal_ArsenalCatalog.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar9 = UnityEngine_Object.op_Inequality(__this_02,null);
		pWVar28 = 0x0;
		if (bVar9) {
			pWVar28 = Wardraft_Arsenal_ArsenalCatalog.Find(__this_02,id);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar17 = 0x0;
		bVar9 = UnityEngine_Object.op_Equality(pWVar28,null);
		if (bVar9) {
			return;
		}
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar9 = Wardraft_Arsenal_Achievements.Complete(id);
		if (!bVar9) {
			return;
		}
		if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar9 = Wardraft_Arsenal_Achievements.IsClaimed(id);
		if (bVar9) {
			return;
		}
		this.popItem = pWVar28;
		func_0x026009b8(&this.popItem,pWVar28);
		this.popOpen = true;
		this.popBusy = false;
		this.popClaim = true;
		Wardraft_CargoPlane_ArsenalMirrorPanel.ResetDrags(this,method_06);
		this.velocity = 0.0;
		c = Wardraft_CargoPlane_HoloSfx.get_Tick();
		Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,c,0.45,pMVar17);
		pWVar25 = this.tabs;
		if (pWVar25 == null) goto LAB_02c985bc;
		uVar6 = pWVar25.Length;
		uVar18 = 0;
		do {
			if ((uint)uVar6 <= uVar18) goto LAB_02c985c0;
			pWVar26 = pWVar25[uVar18];
			if (pWVar26 == null) goto LAB_02c985bc;
			uVar29 = this.view;
			bVar9 = uVar18 == uVar29;
			fVar35 = *(float *)(&UNK_01156600 /* constant table: float[] {0.05, 0.16, 0.05, 0.25} or int[] {1028443341, 1042536202, 1028443341, 1048576000} */ + (ulong)bVar9 * 4);
			uVar18 = uVar18 + 1;
			fVar32 = 1.25;
			if (!bVar9) {
				fVar32 = 0.6;
			}
			pWVar26.selected = bVar9;
			pWVar26.fill = fVar35;
			pWVar26.edge = fVar32;
		} while (uVar18 != 3);
		lVar30 = 4;
		do {
			uVar31 = (int)lVar30 - 4;
			bVar9 = uVar29 == 0;
			if (uVar29 == 1) {
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar19 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
				if (pSVar19 == null) goto LAB_02c985bc;
				bVar9 = (int)uVar31 < (int)pSVar19.Length;
			}
			pWVar25 = this.subs;
			if (pWVar25 == null) goto LAB_02c985bc;
			if ((uint)pWVar25.Length <= uVar31) goto LAB_02c985c0;
			pWVar26 = pWVar25[lVar30 + -4];
			if (pWVar26 == null) goto LAB_02c985bc;
			pWVar26.on = bVar9;
			if (bVar9 == false) {
				bVar8 = false;
			}
			else {
				bVar8 = uVar31 == this.sub;
			}
			fVar35 = *(float *)(&UNK_011579b0 /* constant table: float[] {0.18, 0.04, 0.22, 1.4} or int[] {1043878380, 1025758986, 1046562734, 1068708659} */ + (ulong)!bVar8 * 4);
			fVar32 = 0.5;
			if (bVar8) {
				fVar32 = 1.2;
			}
			pWVar26.selected = bVar8;
			pTVar27 = pWVar26.label;
			pWVar26.fill = fVar35;
			pWVar26.edge = fVar32;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar27,bVar9,pMVar17);
			if (bVar9 != false) {
				pWVar25 = this.subs;
				if (pWVar25 == null) goto LAB_02c985bc;
				if ((uint)pWVar25.Length <= uVar31) goto LAB_02c985c0;
				if (pWVar25[lVar30 + -4] == null) goto LAB_02c985bc;
				pTVar27 = pWVar25[lVar30 + -4].label;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (uVar29 == 1) {
					pSVar19 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
				}
				else {
					pSVar19 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
				}
				if (pSVar19 == null) goto LAB_02c985bc;
				if ((uint)pSVar19.Length <= uVar31) goto LAB_02c985c0;
				if (pTVar27 == null) goto LAB_02c985bc;
				pMVar17 = 0x1;
				TMPro_TMP_Text.SetText(pTVar27,pSVar19[lVar30 + -4],true);
			}
			lVar30 = lVar30 + 1;
		} while ((int)lVar30 != 10);
		if (this.view == 1) {
			pTVar27 = this.title;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar19 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
			if (pSVar19 == null) goto LAB_02c985bc;
			uVar31 = (uint)pSVar19.Length;
			uVar2 = this.sub;
			uVar29 = uVar31 - 1;
			if ((int)uVar2 <= (int)uVar29) {
				uVar29 = uVar2;
			}
			uVar1 = 0;
			if (-1 < (int)uVar2) {
				uVar1 = uVar29;
			}
			if (uVar31 <= uVar1) {
		LAB_02c985c0:
				ThrowIndexOutOfRangeException();
			}
			ppSVar20 = pSVar19.m_Items + (long)(int)uVar1 + -4;
			ppSVar23 = &"STORE  -  ";
		LAB_02c97fe8:
			pSVar12 = System_String.Concat(*ppSVar23,ppSVar20[4]);
		}
		else {
			if (this.view == 0) {
				pTVar27 = this.title;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar19 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
				if (pSVar19 == null) goto LAB_02c985bc;
				if ((uint)pSVar19.Length <= (uint)this.sub) goto LAB_02c985c0;
				ppSVar20 = pSVar19.m_Items + (long)this.sub + -4;
				ppSVar23 = &"LOCKER  -  ";
				goto LAB_02c97fe8;
			}
			pTVar27 = this.title;
			pSVar12 = "DRAFTS";
		}
		if (pTVar27 == null) goto LAB_02c985bc;
		method_07 = 0x1;
		TMPro_TMP_Text.SetText(pTVar27,pSVar12,true);
		Wardraft_CargoPlane_ArsenalMirrorPanel.Fill(this,method_00);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutTiles(this,method_01);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutBadges(this,method_02);
		fVar35 = this.scroll;
		iVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_03);
		fVar32 = (float)iVar10 * 0.215 + -0.43;
		if (fVar32 <= 0.0) {
			fVar32 = 0.0;
		}
		if (fVar35 <= fVar32) {
			fVar32 = fVar35;
		}
		if (fVar35 < 0.0) {
			fVar32 = 0.0;
		}
		this.scroll = fVar32;
		if ((this.status == null) || (fVar32 = UnityEngine_Time.get_unscaledTime(), this.statusUntil <= fVar32)) {
			if (this.shown == null) goto LAB_02c985bc;
			if (this.shown._size == 0) {
				if (this.view == 0) {
					ppSVar20 = &"NOTHING HERE YET";
				}
				else if (this.view == 1) {
					if (this.sub == 5) goto LAB_02c980bc;
					ppSVar20 = &"COMING SOON";
				}
				else {
					ppSVar20 = &"OPENING SOON";
				}
				goto LAB_02c98100;
			}
		LAB_02c980bc:
			pTVar27 = this.message;
		LAB_02c98194:
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar27,false,method_07);
		}
		else {
			ppSVar20 = &this.status;
		LAB_02c98100:
			pSVar12 = *ppSVar20;
			pTVar27 = this.message;
			if (pSVar12 == null) goto LAB_02c98194;
			bVar9 = this.popOpen;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar27,bVar9 != true,method_07);
			if (this.message == null) goto LAB_02c985bc;
			method_07 = 0x1;
			TMPro_TMP_Text.SetText(this.message,pSVar12,true);
			if (this.message == null) goto LAB_02c985bc;
			pUVar13 = TMPro_TextMeshPro.get_transform(this.message);
			if (this.shown == null) goto LAB_02c985bc;
			bVar9 = this.view != 1;
			if (this.shown._size == 0) {
				if (bVar9) {
					uVar34 = 0x3ca3d70a;
				}
				else {
					uVar34 = *(undefined4 *)(&UNK_01156ec8 /* constant table: float[] {0.02, -0.229, -0.18, 0.18} or int[] {1017370378, -1100316934, -1103605268, 1043878380} */ + (ulong)(this.sub == 5) * 4);
				}
			}
			else if ((bVar9) || (this.sub != 5)) {
				uVar34 = 0xbe71a9fc;
			}
			else {
				uVar34 = 0xbe6a7efa;
			}
			if (pUVar13 == null) goto LAB_02c985bc;
			auVar5._4_4_ = 0xbb83126f;
			auVar5._0_4_ = uVar34;
			auVar5._8_4_ = 0;
			UnityEngine_Transform.set_localPosition(pUVar13,(UnityEngine_Vector3_o)(auVar5 << 0x20));
			if (this.shown == null) goto LAB_02c985bc;
			if (this.shown._size == 0) {
				if (this.view == 1) {
					bVar9 = this.sub == 5;
				}
				else {
					bVar9 = false;
				}
				bVar9 = (bool)(bVar9 ^ 1);
			}
			else {
				bVar9 = false;
			}
			if (this.message == null) goto LAB_02c985bc;
			__this_00 = TMPro_TMP_Text.get_rectTransform(this.message);
			if (__this_00 == null) goto LAB_02c985bc;
			fVar32 = *(float *)(&UNK_01156aa8 /* constant table: float[] {0.05, 0.03, -0.6, 0.56} or int[] {1028443341, 1022739087, -1088841318, 1057971241} */ + (ulong)!bVar9 * 4);
			value_04.y = fVar32;
			value_04.x = 0.78;
			UnityEngine_RectTransform.set_sizeDelta(__this_00,value_04);
			if (this.message == null) goto LAB_02c985bc;
			TMPro_TMP_Text.set_fontSizeMax(this.message,fVar32 * 7.2);
		}
		pSVar12 = "GET DRAFTS";
		if (this.wantGetDrafts == false) {
			if (this.view == 1) {
				pWVar28 = this.selected;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_07 = 0x0;
				bVar9 = UnityEngine_Object.op_Inequality(pWVar28,null);
				if ((bVar9) && ((this.view != 1 || (this.sub != 5)))) {
					if (this.selected == null) goto LAB_02c985bc;
					pSVar12 = this.selected.id;
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar9 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar12);
					pWVar28 = this.selected;
					if (bVar9) {
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar9 = Wardraft_Arsenal_ArsenalStore.IsEquipped(pWVar28);
						ppSVar20 = &"EQUIPPED";
						if (!bVar9) {
							ppSVar20 = &"EQUIP";
						}
						pSVar12 = *ppSVar20;
						goto LAB_02c982a0;
					}
					if (pWVar28 == null) goto LAB_02c985bc;
					pSVar12 = Wardraft_Arsenal_Wallet.Format((long)pWVar28.price);
					method_07 = " DRAFTS";
					pSVar12 = System_String.Concat("BUY  ",pSVar12," DRAFTS");
					bVar9 = true;
					goto LAB_02c982a4;
				}
			}
			pWVar26 = this.actionEl;
			bVar9 = false;
		LAB_02c9834c:
			if (pWVar26 == null) goto LAB_02c985bc;
			pWVar26.on = false;
		}
		else {
		LAB_02c982a0:
			bVar9 = false;
		LAB_02c982a4:
			pWVar26 = this.actionEl;
			if (pSVar12 == null) goto LAB_02c9834c;
			if (((pWVar26 == null) || (pWVar26.on = (bool)(this.popOpen ^ 1), pWVar26 == null)) || (pWVar26.label == null)) goto LAB_02c985bc;
			method_07 = 0x1;
			TMPro_TMP_Text.SetText(pWVar26.label,pSVar12,true);
			pWVar26 = this.actionEl;
			if (pWVar26 == null) goto LAB_02c985bc;
		}
		pTVar27 = pWVar26.label;
		bVar8 = pWVar26.on;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar27,bVar8 != false,method_07);
		pWVar26 = this.actionEl;
		if (pWVar26 == null) {
		LAB_02c985bc:
			ThrowNullReferenceException();
		}
		bVar8 = this.wantGetDrafts;
		pWVar26.tinted = bVar9;
		iVar10 = 10;
		if (bVar8 != false || bVar9) {
			iVar10 = 5;
		}
		pWVar26.cell = iVar10;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo;
		pWVar21 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields;
		fVar32 = (pWVar21.Green).a;
		fVar35 = (pWVar21.Green).r;
		fVar36 = (pWVar21.Green).g;
		(pWVar26.tint).b = (pWVar21.Green).b;
		(pWVar26.tint).a = fVar32;
		(pWVar26.tint).r = fVar35;
		(pWVar26.tint).g = fVar36;
		pWVar26 = this.actionEl;
		if (bVar9) {
			if ((pWVar26 == null) || (pWVar26.fill = 0.26, pWVar26 == null)) goto LAB_02c985bc;
			fVar32 = 1.3;
		}
		else {
			if (pWVar26 == null) goto LAB_02c985bc;
			uVar18 = (ulong)(this.wantGetDrafts == false);
			fVar32 = *(float *)(&UNK_01156c60 /* constant table: float[] {1.3, 0.6, 0.4, 0.55} or int[] {1067869798, 1058642330, 1053609165, 1057803469} */ + uVar18 * 4);
			pWVar26.fill = *(float *)(&UNK_01157b78 /* constant table: float[] {0.18, 0.08, 0.3, 1.5} or int[] {1043878380, 1034147594, 1050253722, 1069547520} */ + uVar18 * 4);
		}
		pWVar26.edge = fVar32;
		pWVar26 = this.creditsEl;
		if (pWVar26 == null) goto LAB_02c985bc;
		bVar9 = this.popOpen;
		pTVar27 = pWVar26.label;
		pWVar26.on = (bool)(bVar9 ^ 1);
		if ((pWVar7._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar27,bVar9 == false,method_07);
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(this.creditsAmount,this.popOpen == false, method_07);
		ppSVar20 = &"";
		if ((this.view == 2) && (ppSVar20 = &"PURCHASES GO THROUGH THE META STORE", this.popOpen != false)) {
			ppSVar20 = &"";
		}
		if (this.footer == null) goto LAB_02c985bc;
		method_08 = 0x1;
		TMPro_TMP_Text.SetText(this.footer,*ppSVar20,true);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutPopup(this,method_04);
		uVar29 = this.hovered;
		pMVar17 = (ulong)uVar29;
		if ((-1 < (int)uVar29) && (pWVar26 = Wardraft_CargoPlane_ArsenalMirrorPanel.Find(this,uVar29,method_08), pMVar17 = extraout_x1, pWVar26 == null)) {
			this.hovered = -1;
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,pMVar17);
		this.shownScroll = this.scroll;
		pUVar13 = this.scrollRoot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar9 = UnityEngine_Object.op_Inequality(pUVar13,null);
		pMVar17 = extraout_x1_00;
		if (bVar9) {
			if (this.scrollRoot == null) goto LAB_02ca0bcc;
			auVar4._4_8_ = 0;
			auVar4._0_4_ = this.scroll;
			UnityEngine_Transform.set_localPosition(this.scrollRoot,(UnityEngine_Vector3_o)(auVar4 << 0x20));
			pMVar17 = extraout_x1_01;
		}
		iVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,pMVar17);
		fVar32 = (float)iVar10 * 0.215 + -0.43;
		if (fVar32 <= 0.0) {
			fVar32 = 0.0;
		}
		if (fVar32 <= 0.001) {
			bVar9 = false;
		}
		else {
			bVar9 = this.popOpen == false;
		}
		pWVar26 = this.barTrack;
		if (pWVar26 == null) goto LAB_02ca0bcc;
		pWVar24 = this.barThumb;
		if (pWVar26.on == bVar9) {
			if (pWVar24 == null) goto LAB_02ca0bcc;
			if (pWVar24.on != bVar9) goto LAB_02ca093c;
		}
		else {
			if (pWVar24 == null) goto LAB_02ca0bcc;
		LAB_02ca093c:
			pWVar24.on = bVar9;
			pWVar26.on = bVar9;
			Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,method_05);
		}
		if (bVar9 == false) {
			return;
		}
		if (this.barThumb != null) {
			iVar10 = this.barThumb.v;
			if (iVar10 < 0) {
				return;
			}
			if ((this.main != null) && (pSVar14 = this.main.pos, pSVar14 != null))
			{
				fVar35 = (0.43 / (fVar32 + 0.43)) * 0.43;
				if (fVar35 <= 0.04) {
					fVar35 = 0.04;
				}
				fVar36 = fVar35 * 0.5;
				fVar32 = (0.215 - fVar36) - (0.43 - fVar35) * (this.scroll / fVar32);
				value.y = fVar32 - fVar36;
				value.x = 0.395;
				value.z = -0.0015;
				System_Collections_Generic_List<Vector3>.set_Item(pSVar14,iVar10,value, Method_System_Collections_Generic_List<Vector3>_set_Item__);
				if ((this.main != null) && (pSVar14 = this.main.pos, pSVar14 != null)) {
					value_00.y = fVar32 - fVar36;
					value_00.x = 0.405;
					value_00.z = -0.0015;
					System_Collections_Generic_List<Vector3>.set_Item(pSVar14,iVar10 + 1,value_00, Method_System_Collections_Generic_List<Vector3>_set_Item__);
					if ((this.main != null) && (pSVar14 = this.main.pos, pSVar14 != null)) {
						value_01.y = fVar36 + fVar32;
						value_01.x = 0.405;
						value_01.z = -0.0015;
						System_Collections_Generic_List<Vector3>.set_Item(pSVar14,iVar10 + 2,value_01,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
						if ((this.main != null) && (pSVar14 = this.main.pos, pSVar14 != null)) {
							value_02.y = fVar36 + fVar32;
							value_02.x = 0.395;
							value_02.z = -0.0015;
							System_Collections_Generic_List<Vector3>.set_Item(pSVar14,iVar10 + 3,value_02,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
							if (this.barThumb != null) {
								fVar36 = this.barThumb.edge;
								uVar29 = 0;
								do {
									if ((this.main == null) || (pSVar15 = this.main.rect, pSVar15 == null)) goto LAB_02ca0bcc;
									value_03.y = fVar35;
									value_03.x = 0.01;
									lVar30 = (ulong)(uint)fVar36 << 0x20;
									value_03.z = (float)(int)lVar30;
									value_03.w = (float)(int)((ulong)lVar30 >> 0x20);
									System_Collections_Generic_List<Vector4>.set_Item(pSVar15,iVar10 + uVar29,value_03,  Method_System_Collections_Generic_List<Vector4>_set_Item__);
									if ((this.main == null) || (__this_01 = this.main.uv, __this_01 == null)) goto LAB_02ca0bcc;
									fVar3 = fVar35;
									if (uVar29 < 2) {
										fVar3 = 0.0;
									}
									fVar33 = 0.01;
									if (1 < uVar29 - 1) {
										fVar33 = 0.0;
									}
									value_05.y = fVar3;
									value_05.x = fVar33;
									System_Collections_Generic_List<Vector2>.set_Item(__this_01,iVar10 + uVar29,value_05,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
									uVar29 = uVar29 + 1;
								} while (uVar29 != 4);
								pWVar26 = this.barThumb;
								if (pWVar26 != null) {
									(pWVar26.pos).x = 0.4;
									(pWVar26.pos).y = fVar32;
									pWVar26 = this.barThumb;
									if (pWVar26 != null) {
										(pWVar26.size).x = 0.01;
										(pWVar26.size).y = fVar35;
										pWVar22 = this.main;
										if ((pWVar22 != null) && (pWVar22.mesh != null)) {
											UnityEngine_Mesh.SetVertices(pWVar22.mesh,pWVar22.pos);
											pWVar22 = this.main;
											if ((pWVar22 != null) && (pWVar22.mesh != null)) {
												UnityEngine_Mesh.SetUVs(pWVar22.mesh,0,pWVar22.uv);
												pWVar22 = this.main;
												if ((pWVar22 != null) && (pUVar16 = pWVar22.mesh, pUVar16 != null)) {
													pSVar15 = pWVar22.rect;
													uVar34 = FUN_0323519c(pSVar15, Method_UnityEngine_NoAllocHelpers_SafeLength<Vector4>__);
													pMVar17 = Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__;
													if (*(long *)(Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__ + 0x38) == 0) {
														func_0x02600a0c(&UnityEngine_Debug_TypeInfo,1,4,pSVar15,0,uVar34,0);
														func_0x02600a0c(&"The uv index is invalid. Must be in the range 0 to 7.");
														if (*(long *)(pMVar17 + 0x38) == 0) {
															func_0x025e3510(pMVar17);
														}
													}
													uVar11 = FUN_05448fc0(1,0);
													FUN_03224c80(pUVar16,uVar11,0,4,pSVar15,0,uVar34,0, *(undefined8 *)(*(long *)(pMVar17 + 0x38) + 8));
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
		LAB_02ca0bcc:
		ThrowNullReferenceException();
	}

	private void ConfirmClaim()
	{
		uint uVar1;
		uint uVar2;
		float fVar3;
		undefined1 auVar4 [12];
		undefined1 auVar5 [12];
		ulonglong uVar6;
		Wardraft_CargoPlane_ArsenalMirrorPanel_c *pWVar7;
		bool bVar8;
		bool bVar9;
		int iVar10;
		uint uVar11;
		undefined4 uVar12;
		UnityEngine_Transform_o *pUVar13;
		UnityEngine_RectTransform_o *__this_00;
		System_Collections_Generic_List_Vector3__o *pSVar14;
		System_Collections_Generic_List_Vector4__o *pSVar15;
		System_Collections_Generic_List_Vector2__o *__this_01;
		UnityEngine_Mesh_o *pUVar16;
		Wardraft_CargoPlane_ArsenalMirrorPanel___c__DisplayClass269_0_o *__this_02;
		System_Predicate_Achievements_Def__o *__this_03;
		UnityEngine_AudioClip_o *pUVar17;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_05;
		MethodInfo *extraout_x1_02;
		System_String_o *method_06;
		MethodInfo *method_07;
		MethodInfo *pMVar18;
		ulong uVar19;
		System_String_array *pSVar20;
		System_String_o **ppSVar21;
		Wardraft_CargoPlane_ArsenalMirrorPanel_StaticFields *pWVar22;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar23;
		System_String_o **ppSVar24;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar25;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar26;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar27;
		Wardraft_Arsenal_ArsenalItemDefinition_o **ppWVar28;
		TMPro_TextMeshPro_o *pTVar29;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar30;
		System_String_o *pSVar31;
		Wardraft_Arsenal_Achievements_Def_array *array;
		System_Single_array *pSVar32;
		long lVar33;
		uint uVar34;
		float fVar35;
		float fVar36;
		undefined4 uVar37;
		float fVar38;
		float fVar39;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector4_o value_03;
		UnityEngine_Vector2_o value_04;
		UnityEngine_Vector2_o value_05;

		__this_02 =  func_0x02600c80(Wardraft_CargoPlane_ArsenalMirrorPanel_<>c__DisplayClass269_0_TypeInfo,method);
		Wardraft_CargoPlane_ArsenalMirrorPanel_<>c__DisplayClass269_0.ctor(__this_02);
		if (__this_02 == null) {
		LAB_02ca3194:
			ThrowNullReferenceException();
		}
		ppWVar28 = &__this_02.it;
		*ppWVar28 = this.popItem;
		func_0x026009b8(ppWVar28);
		this.popOpen = false;
		this.popItem = 0x0;
		func_0x026009b8(&this.popItem,0);
		this.popClaim = false;
		pWVar30 = *ppWVar28;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar18 = 0x0;
		bVar9 = UnityEngine_Object.op_Inequality(pWVar30,null);
		if (bVar9) {
			if (*ppWVar28 == null) goto LAB_02ca3194;
			pSVar31 = (*ppWVar28).id;
			if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar9 = Wardraft_Arsenal_Achievements.Claim(pSVar31);
			if (!bVar9) goto LAB_02ca3164;
			if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			array = Wardraft_Arsenal_Achievements.All;
			__this_03 =  func_0x02600c80(System_Predicate<Achievements_Def>_TypeInfo);
			System_Predicate<Achievements_Def>.ctor(__this_03,__this_02, (longlong) Method_Wardraft_CargoPlane_ArsenalMirrorPanel_<>c__DisplayClass269_0_<ConfirmClaim>b__0__,null);
			pMVar18 = Method_System_Array_FindIndex<Achievements_Def>__;
			uVar11 = System_Array.FindIndex<Achievements_Def>(array,__this_03, Method_System_Array_FindIndex<Achievements_Def>__);
			if (-1 < (int)uVar11) {
				pSVar32 = this.badgePopAt;
				fVar36 = UnityEngine_Time.get_unscaledTime();
				if (pSVar32 == null) goto LAB_02ca3194;
				pSVar32[uVar11] = fVar36;
			}
			pUVar17 = Wardraft_CargoPlane_HoloSfx.get_Reward();
			Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar17,0.7,pMVar18);
			if (*ppWVar28 == null) goto LAB_02ca3194;
			pMVar18 = 0x0;
			pSVar31 = System_String.Concat((*ppWVar28).displayName," BADGE IS IN YOUR LOCKER");
			this.status = pSVar31;
			func_0x026009b8(&this.status);
			fVar36 = UnityEngine_Time.get_unscaledTime();
			this.statusUntil = fVar36 + 3.0;
		}
		else {
		LAB_02ca3164:
			pUVar17 = Wardraft_CargoPlane_HoloSfx.get_Deny();
			Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar17,0.4,pMVar18);
		}
		pWVar26 = this.tabs;
		if (pWVar26 == null) goto LAB_02c985bc;
		uVar6 = pWVar26.Length;
		uVar19 = 0;
		do {
			if ((uint)uVar6 <= uVar19) goto LAB_02c985c0;
			pWVar27 = pWVar26[uVar19];
			if (pWVar27 == null) goto LAB_02c985bc;
			uVar11 = this.view;
			bVar9 = uVar19 == uVar11;
			fVar38 = *(float *)(&UNK_01156600 /* constant table: float[] {0.05, 0.16, 0.05, 0.25} or int[] {1028443341, 1042536202, 1028443341, 1048576000} */ + (ulong)bVar9 * 4);
			uVar19 = uVar19 + 1;
			fVar36 = 1.25;
			if (!bVar9) {
				fVar36 = 0.6;
			}
			pWVar27.selected = bVar9;
			pWVar27.fill = fVar38;
			pWVar27.edge = fVar36;
		} while (uVar19 != 3);
		lVar33 = 4;
		do {
			uVar34 = (int)lVar33 - 4;
			bVar9 = uVar11 == 0;
			if (uVar11 == 1) {
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar20 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
				if (pSVar20 == null) goto LAB_02c985bc;
				bVar9 = (int)uVar34 < (int)pSVar20.Length;
			}
			pWVar26 = this.subs;
			if (pWVar26 == null) goto LAB_02c985bc;
			if ((uint)pWVar26.Length <= uVar34) goto LAB_02c985c0;
			pWVar27 = pWVar26[lVar33 + -4];
			if (pWVar27 == null) goto LAB_02c985bc;
			pWVar27.on = bVar9;
			if (bVar9 == false) {
				bVar8 = false;
			}
			else {
				bVar8 = uVar34 == this.sub;
			}
			fVar38 = *(float *)(&UNK_011579b0 /* constant table: float[] {0.18, 0.04, 0.22, 1.4} or int[] {1043878380, 1025758986, 1046562734, 1068708659} */ + (ulong)!bVar8 * 4);
			fVar36 = 0.5;
			if (bVar8) {
				fVar36 = 1.2;
			}
			pWVar27.selected = bVar8;
			pTVar29 = pWVar27.label;
			pWVar27.fill = fVar38;
			pWVar27.edge = fVar36;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar29,bVar9,pMVar18);
			if (bVar9 != false) {
				pWVar26 = this.subs;
				if (pWVar26 == null) goto LAB_02c985bc;
				if ((uint)pWVar26.Length <= uVar34) goto LAB_02c985c0;
				if (pWVar26[lVar33 + -4] == null) goto LAB_02c985bc;
				pTVar29 = pWVar26[lVar33 + -4].label;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (uVar11 == 1) {
					pSVar20 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
				}
				else {
					pSVar20 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
				}
				if (pSVar20 == null) goto LAB_02c985bc;
				if ((uint)pSVar20.Length <= uVar34) goto LAB_02c985c0;
				if (pTVar29 == null) goto LAB_02c985bc;
				pMVar18 = 0x1;
				TMPro_TMP_Text.SetText(pTVar29,pSVar20[lVar33 + -4],true);
			}
			lVar33 = lVar33 + 1;
		} while ((int)lVar33 != 10);
		if (this.view == 1) {
			pTVar29 = this.title;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar20 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
			if (pSVar20 == null) goto LAB_02c985bc;
			uVar34 = (uint)pSVar20.Length;
			uVar2 = this.sub;
			uVar11 = uVar34 - 1;
			if ((int)uVar2 <= (int)uVar11) {
				uVar11 = uVar2;
			}
			uVar1 = 0;
			if (-1 < (int)uVar2) {
				uVar1 = uVar11;
			}
			if (uVar34 <= uVar1) {
		LAB_02c985c0:
				ThrowIndexOutOfRangeException();
			}
			ppSVar21 = pSVar20.m_Items + (long)(int)uVar1 + -4;
			ppSVar24 = &"STORE  -  ";
		LAB_02c97fe8:
			pSVar31 = System_String.Concat(*ppSVar24,ppSVar21[4]);
		}
		else {
			if (this.view == 0) {
				pTVar29 = this.title;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar20 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
				if (pSVar20 == null) goto LAB_02c985bc;
				if ((uint)pSVar20.Length <= (uint)this.sub) goto LAB_02c985c0;
				ppSVar21 = pSVar20.m_Items + (long)this.sub + -4;
				ppSVar24 = &"LOCKER  -  ";
				goto LAB_02c97fe8;
			}
			pTVar29 = this.title;
			pSVar31 = "DRAFTS";
		}
		if (pTVar29 == null) goto LAB_02c985bc;
		method_06 = 0x1;
		TMPro_TMP_Text.SetText(pTVar29,pSVar31,true);
		Wardraft_CargoPlane_ArsenalMirrorPanel.Fill(this,method_00);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutTiles(this,method_01);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutBadges(this,method_02);
		fVar38 = this.scroll;
		iVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_03);
		fVar36 = (float)iVar10 * 0.215 + -0.43;
		if (fVar36 <= 0.0) {
			fVar36 = 0.0;
		}
		if (fVar38 <= fVar36) {
			fVar36 = fVar38;
		}
		if (fVar38 < 0.0) {
			fVar36 = 0.0;
		}
		this.scroll = fVar36;
		if ((this.status == null) || (fVar36 = UnityEngine_Time.get_unscaledTime(), this.statusUntil <= fVar36)) {
			if (this.shown == null) goto LAB_02c985bc;
			if (this.shown._size == 0) {
				if (this.view == 0) {
					ppSVar21 = &"NOTHING HERE YET";
				}
				else if (this.view == 1) {
					if (this.sub == 5) goto LAB_02c980bc;
					ppSVar21 = &"COMING SOON";
				}
				else {
					ppSVar21 = &"OPENING SOON";
				}
				goto LAB_02c98100;
			}
		LAB_02c980bc:
			pTVar29 = this.message;
		LAB_02c98194:
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar29,false,method_06);
		}
		else {
			ppSVar21 = &this.status;
		LAB_02c98100:
			pSVar31 = *ppSVar21;
			pTVar29 = this.message;
			if (pSVar31 == null) goto LAB_02c98194;
			bVar9 = this.popOpen;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar29,bVar9 != true,method_06);
			if (this.message == null) goto LAB_02c985bc;
			method_06 = 0x1;
			TMPro_TMP_Text.SetText(this.message,pSVar31,true);
			if (this.message == null) goto LAB_02c985bc;
			pUVar13 = TMPro_TextMeshPro.get_transform(this.message);
			if (this.shown == null) goto LAB_02c985bc;
			bVar9 = this.view != 1;
			if (this.shown._size == 0) {
				if (bVar9) {
					uVar37 = 0x3ca3d70a;
				}
				else {
					uVar37 = *(undefined4 *)(&UNK_01156ec8 /* constant table: float[] {0.02, -0.229, -0.18, 0.18} or int[] {1017370378, -1100316934, -1103605268, 1043878380} */ + (ulong)(this.sub == 5) * 4);
				}
			}
			else if ((bVar9) || (this.sub != 5)) {
				uVar37 = 0xbe71a9fc;
			}
			else {
				uVar37 = 0xbe6a7efa;
			}
			if (pUVar13 == null) goto LAB_02c985bc;
			auVar5._4_4_ = 0xbb83126f;
			auVar5._0_4_ = uVar37;
			auVar5._8_4_ = 0;
			UnityEngine_Transform.set_localPosition(pUVar13,(UnityEngine_Vector3_o)(auVar5 << 0x20));
			if (this.shown == null) goto LAB_02c985bc;
			if (this.shown._size == 0) {
				if (this.view == 1) {
					bVar9 = this.sub == 5;
				}
				else {
					bVar9 = false;
				}
				bVar9 = (bool)(bVar9 ^ 1);
			}
			else {
				bVar9 = false;
			}
			if (this.message == null) goto LAB_02c985bc;
			__this_00 = TMPro_TMP_Text.get_rectTransform(this.message);
			if (__this_00 == null) goto LAB_02c985bc;
			fVar36 = *(float *)(&UNK_01156aa8 /* constant table: float[] {0.05, 0.03, -0.6, 0.56} or int[] {1028443341, 1022739087, -1088841318, 1057971241} */ + (ulong)!bVar9 * 4);
			value_04.y = fVar36;
			value_04.x = 0.78;
			UnityEngine_RectTransform.set_sizeDelta(__this_00,value_04);
			if (this.message == null) goto LAB_02c985bc;
			TMPro_TMP_Text.set_fontSizeMax(this.message,fVar36 * 7.2);
		}
		pSVar31 = "GET DRAFTS";
		if (this.wantGetDrafts == false) {
			if (this.view == 1) {
				pWVar30 = this.selected;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_06 = 0x0;
				bVar9 = UnityEngine_Object.op_Inequality(pWVar30,null);
				if ((bVar9) && ((this.view != 1 || (this.sub != 5)))) {
					if (this.selected == null) goto LAB_02c985bc;
					pSVar31 = this.selected.id;
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar9 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar31);
					pWVar30 = this.selected;
					if (bVar9) {
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar9 = Wardraft_Arsenal_ArsenalStore.IsEquipped(pWVar30);
						ppSVar21 = &"EQUIPPED";
						if (!bVar9) {
							ppSVar21 = &"EQUIP";
						}
						pSVar31 = *ppSVar21;
						goto LAB_02c982a0;
					}
					if (pWVar30 == null) goto LAB_02c985bc;
					pSVar31 = Wardraft_Arsenal_Wallet.Format((long)pWVar30.price);
					method_06 = " DRAFTS";
					pSVar31 = System_String.Concat("BUY  ",pSVar31," DRAFTS");
					bVar9 = true;
					goto LAB_02c982a4;
				}
			}
			pWVar27 = this.actionEl;
			bVar9 = false;
		LAB_02c9834c:
			if (pWVar27 == null) goto LAB_02c985bc;
			pWVar27.on = false;
		}
		else {
		LAB_02c982a0:
			bVar9 = false;
		LAB_02c982a4:
			pWVar27 = this.actionEl;
			if (pSVar31 == null) goto LAB_02c9834c;
			if (((pWVar27 == null) || (pWVar27.on = (bool)(this.popOpen ^ 1), pWVar27 == null)) || (pWVar27.label == null)) goto LAB_02c985bc;
			method_06 = 0x1;
			TMPro_TMP_Text.SetText(pWVar27.label,pSVar31,true);
			pWVar27 = this.actionEl;
			if (pWVar27 == null) goto LAB_02c985bc;
		}
		pTVar29 = pWVar27.label;
		bVar8 = pWVar27.on;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar29,bVar8 != false,method_06);
		pWVar27 = this.actionEl;
		if (pWVar27 == null) {
		LAB_02c985bc:
			ThrowNullReferenceException();
		}
		bVar8 = this.wantGetDrafts;
		pWVar27.tinted = bVar9;
		iVar10 = 10;
		if (bVar8 != false || bVar9) {
			iVar10 = 5;
		}
		pWVar27.cell = iVar10;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo;
		pWVar22 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields;
		fVar36 = (pWVar22.Green).a;
		fVar38 = (pWVar22.Green).r;
		fVar39 = (pWVar22.Green).g;
		(pWVar27.tint).b = (pWVar22.Green).b;
		(pWVar27.tint).a = fVar36;
		(pWVar27.tint).r = fVar38;
		(pWVar27.tint).g = fVar39;
		pWVar27 = this.actionEl;
		if (bVar9) {
			if ((pWVar27 == null) || (pWVar27.fill = 0.26, pWVar27 == null)) goto LAB_02c985bc;
			fVar36 = 1.3;
		}
		else {
			if (pWVar27 == null) goto LAB_02c985bc;
			uVar19 = (ulong)(this.wantGetDrafts == false);
			fVar36 = *(float *)(&UNK_01156c60 /* constant table: float[] {1.3, 0.6, 0.4, 0.55} or int[] {1067869798, 1058642330, 1053609165, 1057803469} */ + uVar19 * 4);
			pWVar27.fill = *(float *)(&UNK_01157b78 /* constant table: float[] {0.18, 0.08, 0.3, 1.5} or int[] {1043878380, 1034147594, 1050253722, 1069547520} */ + uVar19 * 4);
		}
		pWVar27.edge = fVar36;
		pWVar27 = this.creditsEl;
		if (pWVar27 == null) goto LAB_02c985bc;
		bVar9 = this.popOpen;
		pTVar29 = pWVar27.label;
		pWVar27.on = (bool)(bVar9 ^ 1);
		if ((pWVar7._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar29,bVar9 == false,method_06);
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(this.creditsAmount,this.popOpen == false, method_06);
		ppSVar21 = &"";
		if ((this.view == 2) && (ppSVar21 = &"PURCHASES GO THROUGH THE META STORE", this.popOpen != false)) {
			ppSVar21 = &"";
		}
		if (this.footer == null) goto LAB_02c985bc;
		method_07 = 0x1;
		TMPro_TMP_Text.SetText(this.footer,*ppSVar21,true);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutPopup(this,method_04);
		uVar11 = this.hovered;
		pMVar18 = (ulong)uVar11;
		if ((-1 < (int)uVar11) && (pWVar27 = Wardraft_CargoPlane_ArsenalMirrorPanel.Find(this,uVar11,method_07), pMVar18 = extraout_x1, pWVar27 == null)) {
			this.hovered = -1;
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,pMVar18);
		this.shownScroll = this.scroll;
		pUVar13 = this.scrollRoot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar9 = UnityEngine_Object.op_Inequality(pUVar13,null);
		pMVar18 = extraout_x1_00;
		if (bVar9) {
			if (this.scrollRoot == null) goto LAB_02ca0bcc;
			auVar4._4_8_ = 0;
			auVar4._0_4_ = this.scroll;
			UnityEngine_Transform.set_localPosition(this.scrollRoot,(UnityEngine_Vector3_o)(auVar4 << 0x20));
			pMVar18 = extraout_x1_01;
		}
		iVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,pMVar18);
		fVar36 = (float)iVar10 * 0.215 + -0.43;
		if (fVar36 <= 0.0) {
			fVar36 = 0.0;
		}
		if (fVar36 <= 0.001) {
			bVar9 = false;
		}
		else {
			bVar9 = this.popOpen == false;
		}
		pWVar27 = this.barTrack;
		if (pWVar27 == null) goto LAB_02ca0bcc;
		pWVar25 = this.barThumb;
		if (pWVar27.on == bVar9) {
			if (pWVar25 == null) goto LAB_02ca0bcc;
			if (pWVar25.on != bVar9) goto LAB_02ca093c;
		}
		else {
			if (pWVar25 == null) goto LAB_02ca0bcc;
		LAB_02ca093c:
			pWVar25.on = bVar9;
			pWVar27.on = bVar9;
			Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,method_05);
		}
		if (bVar9 == false) {
			return;
		}
		if (this.barThumb != null) {
			iVar10 = this.barThumb.v;
			if (iVar10 < 0) {
				return;
			}
			if ((this.main != null) && (pSVar14 = this.main.pos, pSVar14 != null))
			{
				fVar38 = (0.43 / (fVar36 + 0.43)) * 0.43;
				if (fVar38 <= 0.04) {
					fVar38 = 0.04;
				}
				fVar39 = fVar38 * 0.5;
				fVar36 = (0.215 - fVar39) - (0.43 - fVar38) * (this.scroll / fVar36);
				value.y = fVar36 - fVar39;
				value.x = 0.395;
				value.z = -0.0015;
				System_Collections_Generic_List<Vector3>.set_Item(pSVar14,iVar10,value, Method_System_Collections_Generic_List<Vector3>_set_Item__);
				if ((this.main != null) && (pSVar14 = this.main.pos, pSVar14 != null)) {
					value_00.y = fVar36 - fVar39;
					value_00.x = 0.405;
					value_00.z = -0.0015;
					System_Collections_Generic_List<Vector3>.set_Item(pSVar14,iVar10 + 1,value_00, Method_System_Collections_Generic_List<Vector3>_set_Item__);
					if ((this.main != null) && (pSVar14 = this.main.pos, pSVar14 != null)) {
						value_01.y = fVar39 + fVar36;
						value_01.x = 0.405;
						value_01.z = -0.0015;
						System_Collections_Generic_List<Vector3>.set_Item(pSVar14,iVar10 + 2,value_01,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
						if ((this.main != null) && (pSVar14 = this.main.pos, pSVar14 != null)) {
							value_02.y = fVar39 + fVar36;
							value_02.x = 0.395;
							value_02.z = -0.0015;
							System_Collections_Generic_List<Vector3>.set_Item(pSVar14,iVar10 + 3,value_02,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
							if (this.barThumb != null) {
								fVar39 = this.barThumb.edge;
								uVar11 = 0;
								do {
									if ((this.main == null) || (pSVar15 = this.main.rect, pSVar15 == null)) goto LAB_02ca0bcc;
									value_03.y = fVar38;
									value_03.x = 0.01;
									lVar33 = (ulong)(uint)fVar39 << 0x20;
									value_03.z = (float)(int)lVar33;
									value_03.w = (float)(int)((ulong)lVar33 >> 0x20);
									System_Collections_Generic_List<Vector4>.set_Item(pSVar15,iVar10 + uVar11,value_03,  Method_System_Collections_Generic_List<Vector4>_set_Item__);
									if ((this.main == null) || (__this_01 = this.main.uv, __this_01 == null)) goto LAB_02ca0bcc;
									fVar3 = fVar38;
									if (uVar11 < 2) {
										fVar3 = 0.0;
									}
									fVar35 = 0.01;
									if (1 < uVar11 - 1) {
										fVar35 = 0.0;
									}
									value_05.y = fVar3;
									value_05.x = fVar35;
									System_Collections_Generic_List<Vector2>.set_Item(__this_01,iVar10 + uVar11,value_05,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
									uVar11 = uVar11 + 1;
								} while (uVar11 != 4);
								pWVar27 = this.barThumb;
								if (pWVar27 != null) {
									(pWVar27.pos).x = 0.4;
									(pWVar27.pos).y = fVar36;
									pWVar27 = this.barThumb;
									if (pWVar27 != null) {
										(pWVar27.size).x = 0.01;
										(pWVar27.size).y = fVar38;
										pWVar23 = this.main;
										if ((pWVar23 != null) && (pWVar23.mesh != null)) {
											UnityEngine_Mesh.SetVertices(pWVar23.mesh,pWVar23.pos);
											pWVar23 = this.main;
											if ((pWVar23 != null) && (pWVar23.mesh != null)) {
												UnityEngine_Mesh.SetUVs(pWVar23.mesh,0,pWVar23.uv);
												pWVar23 = this.main;
												if ((pWVar23 != null) && (pUVar16 = pWVar23.mesh, pUVar16 != null)) {
													pSVar15 = pWVar23.rect;
													uVar37 = FUN_0323519c(pSVar15, Method_UnityEngine_NoAllocHelpers_SafeLength<Vector4>__);
													pMVar18 = Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__;
													if (*(long *)(Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__ + 0x38) == 0) {
														func_0x02600a0c(&UnityEngine_Debug_TypeInfo,1,4,pSVar15,0,uVar37,0);
														func_0x02600a0c(&"The uv index is invalid. Must be in the range 0 to 7.");
														if (*(long *)(pMVar18 + 0x38) == 0) {
															func_0x025e3510(pMVar18);
														}
													}
													uVar12 = FUN_05448fc0(1,0);
													FUN_03224c80(pUVar16,uVar12,0,4,pSVar15,0,uVar37,0, *(undefined8 *)(*(long *)(pMVar18 + 0x38) + 8));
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
		LAB_02ca0bcc:
		ThrowNullReferenceException();
	}

	private void ShowPopThumb(ArsenalItemDefinition it)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_MeshRenderer_o *pUVar3;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		System_Collections_Generic_List_Vector3__o *pSVar4;
		System_Collections_Generic_List_Vector2__o *pSVar5;
		System_Collections_Generic_List_Color__o *pSVar6;
		System_Collections_Generic_List_int__o *pSVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		UnityEngine_Mesh_o *__this_00;
		UnityEngine_Object_o *pUVar9;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar10;
		undefined1 auVar11 [16];
		UnityEngine_Bounds_o UStack_48;

		if (this.popIcon == null) goto LAB_02ca29d0;
		this.popIcon.cell = -1;
		pUVar9 = this.popThumbMesh;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar9,null);
		if (bVar1) {
			if (it == null) goto LAB_02ca29d0;
			if (0.0 < (it.thumbRect).z) {
				pSVar4 = this.tPos;
				if (pSVar4 != null) {
					pSVar4._size = 0;
					pSVar4._version = pSVar4._version + 1;
					pSVar5 = this.tUv;
					if (pSVar5 != null) {
						pSVar5._size = 0;
						pSVar5._version = pSVar5._version + 1;
						pSVar6 = this.tCol;
						if (pSVar6 != null) {
							auVar11 = NEON_fmov(0x3f800000,4);
							pSVar6._size = 0;
							pSVar6._version = pSVar6._version + 1;
							(this.thumbColor).b = (float)(int)auVar11._8_8_;
							(this.thumbColor).a = (float)(int)((ulong)auVar11._8_8_ >> 0x20);
							(this.thumbColor).r = (float)(int)auVar11._0_8_;
							(this.thumbColor).g = (float)(int)((ulong)auVar11._0_8_ >> 0x20);
							pSVar7 = this.tTris;
							if (pSVar7 != null) {
								pSVar7._size = 0;
								pSVar7._version = pSVar7._version + 1;
								if (this.popIcon != null) {
									Wardraft_CargoPlane_ArsenalMirrorPanel.AddThumbQuad(this,this.popIcon.pos,0.098,it.thumbRect,-0.0035,method_00);
									if (this.popThumbMesh != null) {
										UnityEngine_Mesh.Clear(this.popThumbMesh);
										if (this.popThumbMesh != null) {
											UnityEngine_Mesh.SetVertices(this.popThumbMesh,this.tPos);
											if (this.popThumbMesh != null) {
												UnityEngine_Mesh.SetUVs(this.popThumbMesh,0,this.tUv);
												if (this.popThumbMesh != null) {
													UnityEngine_Mesh.SetTriangles(this.popThumbMesh,this.tTris,0);
													__this_00 = this.popThumbMesh;
													if (__this_00 != null) {
														pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
														UStack_48.m_Center.x = (pUVar8.zeroVector).x;
														UStack_48.m_Center.y = (pUVar8.zeroVector).y;
														UStack_48.m_Center.z = (pUVar8.zeroVector).z;
														UStack_48.m_Extents.x = 0.48000002;
														UStack_48.m_Extents.y = 0.51;
														UStack_48.m_Extents.z = 0.025;
														UnityEngine_Mesh.set_bounds(__this_00,&UStack_48);
														if (this.popThumbR != null) {
															UnityEngine_Renderer.set_enabled(this.popThumbR,true);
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
				goto LAB_02ca29d0;
			}
		}
		pWVar10 = this.popIcon;
		method_01 = method_00;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_01 = extraout_x1;
		}
		iVar2 = Wardraft_CargoPlane_ArsenalMirrorPanel.IconFor(it,method_01);
		if (pWVar10 != null) {
			pWVar10.cell = iVar2;
			pUVar9 = this.popThumbR;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar9,null);
			if (!bVar1) {
				return;
			}
			pUVar3 = this.popThumbR;
			if (pUVar3 != null) {
				if (pcRam0000000005e1a1e8 == (code *)0x0) {
					pcRam0000000005e1a1e8 = (code *)func_0x026009d0(&UNK_0117476c /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
				}
				(*pcRam0000000005e1a1e8)(pUVar3,0);
				return;
			}
		}
		LAB_02ca29d0:
		ThrowNullReferenceException();
	}

	public void TestOpenBadges()
	{
		System_String_o **ppSVar1;
		bool bVar2;
		int iVar3;
		System_String_o *pSVar4;
		UnityEngine_Object_o *pUVar5;
		Il2CppObject *pIVar6;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar7;
		UnityEngine_AudioClip_o *c;
		Wardraft_CargoPlane_MirrorSkinPreview_Copy_o *value;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Arsenal_ArsenalItemDefinition_o *extraout_x1;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *pMVar8;
		Wardraft_Arsenal_ArsenalItemDefinition_o **ppWVar9;
		System_Collections_Generic_List_ArsenalItemDefinition__o *__this_00;
		Wardraft_CargoPlane_MirrorSkinPreview_o *pWVar10;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar11;
		UnityEngine_GameObject_o **ppUVar12;
		int iVar13;
		UnityEngine_Object_o *y;
		float fVar14;

		if (1 < this._Current_k__BackingField - 1U) {
			Wardraft_CargoPlane_ArsenalMirrorPanel.Open(this,method);
		}
		pMVar8 = 0x5;
		if ((this.view == 1) && (this.sub == 5)) {
			return;
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.EndTryOn(this,true,pMVar8);
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.TryOnEnds = Wardraft_CargoPlane_ArsenalMirrorPanel.TryOnEnds + 1;
		this.view = 1;
		this.sub = 5;
		this.scroll = 0.0;
		this.velocity = 0.0;
		fVar14 = UnityEngine_Time.get_unscaledTime();
		this.switchAt = fVar14;
		this.selected = 0x0;
		func_0x026009b8(&this.selected,0);
		c = Wardraft_CargoPlane_HoloSfx.get_Tick();
		Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,c,0.35,pMVar8);
		Wardraft_CargoPlane_ArsenalMirrorPanel.Layout(this,method_01);
		pWVar10 = this.skinPreview;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar10,null);
		if (bVar2) {
			return;
		}
		iVar3 = Wardraft_CargoPlane_ArsenalMirrorPanel.TabCategory(this,method_00);
		if (this.skinPreview == null) goto LAB_02c99818;
		bVar2 = Wardraft_CargoPlane_MirrorSkinPreview.get_Showing(this.skinPreview);
		if (bVar2) {
			if (this.skinPreview == null) goto LAB_02c99818;
			pWVar11 = this.skinPreview._Item_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar8 = 0x0;
			bVar2 = UnityEngine_Object.op_Equality(pWVar11,null);
			pWVar10 = this.skinPreview;
			if (bVar2) {
				if (pWVar10 == null) goto LAB_02c99818;
			}
			else {
				if ((pWVar10 == null) || (pWVar10._Item_k__BackingField == null)) goto LAB_02c99818;
				if (pWVar10._Item_k__BackingField.category == iVar3) goto LAB_02c99530;
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.Remember(this,pWVar10._Item_k__BackingField,pMVar8);
			if (this.skinPreview == null) goto LAB_02c99818;
			Wardraft_CargoPlane_MirrorSkinPreview.Hide(this.skinPreview);
		}
		LAB_02c99530:
		if (iVar3 == 4) {
			ppWVar9 = &this.lastGunSkin;
		LAB_02c9954c:
			pWVar11 = *ppWVar9;
		}
		else {
			if (iVar3 == 7) {
				ppWVar9 = &this.lastKnifeSkin;
				goto LAB_02c9954c;
			}
			pWVar11 = 0x0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar11,null);
		if (bVar2) {
			if (iVar3 == 4) {
				pSVar4 = 0x0;
			}
			else {
				if (iVar3 != 7) goto LAB_02c997a0;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar4 = Wardraft_Arsenal_ArsenalStore.EquippedId(7);
			}
			__this_00 = this.shown;
			if (__this_00 != null) {
				iVar13 = 0;
				do {
					if (__this_00._size <= iVar13) {
		LAB_02c996c0:
						iVar13 = 0;
						goto LAB_02c996c4;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar11,null);
					__this_00 = this.shown;
					if (!bVar2) {
						if (__this_00 != null) goto LAB_02c996c0;
						break;
					}
					if (__this_00 == null) break;
					pUVar5 =  System_Collections_Generic_List<object>.get_Item(__this_00,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
					if (bVar2) {
						if ((this.shown == null) || (pIVar6 = System_Collections_Generic_List<object>.get_Item(this.shown,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar6 == null)) break;
						if (*(int *)&pIVar6[2].monitor == iVar3) {
							if ((this.shown == null) || (pIVar6 = System_Collections_Generic_List<object>.get_Item(this.shown, iVar13, Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar6 == null)) break;
							bVar2 = System_String.op_Equality(pIVar6[1].monitor,pSVar4);
							if (bVar2) {
								if (this.shown == null) break;
								pWVar11 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar13, Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
							}
						}
					}
					__this_00 = this.shown;
					iVar13 = iVar13 + 1;
					if (__this_00 == null) break;
				} while( true );
			}
		}
		else {
		LAB_02c997a0:
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar11,null);
			if (!bVar2) {
				return;
			}
			if (this.skinPreview != null) {
				bVar2 = Wardraft_CargoPlane_MirrorSkinPreview.get_Showing(this.skinPreview);
				if (bVar2) {
					return;
				}
				pWVar10 = this.skinPreview;
				if (pWVar10 != null) {
					pMVar8 = 0x0;
					pWVar7 = pWVar11;
					bVar2 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(pWVar11,pWVar7);
					if (!bVar2) {
						return;
					}
					Wardraft_CargoPlane_MirrorSkinPreview.EnsureLights(pWVar10,method_02);
					Wardraft_CargoPlane_MirrorSkinPreview.SetLights(pWVar10,true,pMVar8);
					if (pWVar11 != null) {
						ppSVar1 = &"Knife";
						if (pWVar11.category != 7) {
							ppSVar1 = &pWVar11.gunKey;
						}
						if (pWVar10.copies != null) {
							pSVar4 = *ppSVar1;
							pMVar8 = Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_TryGetValue__;
							System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pWVar10.copies, pSVar4,(Il2CppObject **)&stack0xffffffffffffffc8,  Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_TryGetValue__);
							value = Wardraft_CargoPlane_MirrorSkinPreview.Make(pWVar10,pSVar4,pWVar11.category == 7,pMVar8);
							if (value == null) {
								return;
							}
							if (pWVar10.copies != null) {
								System_Collections_Generic_Dictionary<object,_object>.set_Item(pWVar10.copies, pSVar4,value,  Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_set_Item__);
								pWVar10.shownCopy = value;
								func_0x026009b8();
								ppUVar12 = &pWVar10.shown;
								pUVar5 = *ppUVar12;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
								if (bVar2) {
									if (value == null) goto LAB_02cb1a1c;
									pUVar5 = *ppUVar12;
									y = value.go;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(pUVar5,y);
									if (bVar2) {
										if (*ppUVar12 == null) goto LAB_02cb1a1c;
										UnityEngine_GameObject.SetActive(*ppUVar12,false);
									}
								}
								if (((value != null) && (value.skin != null)) && (Wardraft_Cosmetics_ItemSkin.SetSkin(value.skin,pWVar11.id), value != null)) {
									*ppUVar12 = value.go;
									func_0x026009b8(ppUVar12);
									if (*ppUVar12 != null) {
										bVar2 = UnityEngine_GameObject.get_activeSelf(*ppUVar12);
										if (!bVar2) {
											if (*ppUVar12 == null) goto LAB_02cb1a1c;
											UnityEngine_GameObject.SetActive(*ppUVar12,true);
											fVar14 = UnityEngine_Time.get_unscaledTime();
											pWVar10.shownAt = fVar14;
											pWVar10.angle = -35.0;
										}
										pWVar10._Item_k__BackingField = pWVar11;
										func_0x026009b8(&pWVar10._Item_k__BackingField,pWVar11);
										UnityEngine_Behaviour.set_enabled(pWVar10,true);
										Wardraft_CargoPlane_MirrorSkinPreview.Place(pWVar10,0.0,method_03);
										return;
									}
								}
							}
						}
					}
		LAB_02cb1a1c:
					ThrowNullReferenceException();
				}
			}
		}
		LAB_02c99818:
		ThrowNullReferenceException();
		while( true ) {
			pUVar5 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if (bVar2) {
				if ((this.shown == null) || (pIVar6 = System_Collections_Generic_List<object>.get_Item(this.shown,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar6 == null)) break;
				if (*(int *)&pIVar6[2].monitor == iVar3) {
					if (this.shown == null) break;
					pWVar7 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					bVar2 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(pWVar7);
					if (bVar2) {
						if (this.shown == null) break;
						pWVar11 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					}
				}
			}
			__this_00 = this.shown;
			iVar13 = iVar13 + 1;
			if (__this_00 == null) break;
		LAB_02c996c4:
			if (__this_00._size <= iVar13) goto LAB_02c997a0;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar11,null);
			if (!bVar2) goto LAB_02c997a0;
			if (this.shown == null) break;
		}
		goto LAB_02c99818;
	}

	public static int ClaimId(int i)
	{
		return i + 0x3c;
	}

	public string BadgeNumberText(int i)
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		System_String_o *pSVar2;
		TMPro_TextMeshPro_array *pTVar3;
		TMPro_TextMeshPro_o *pTVar4;

		if (2 < (uint)i) {
			return "";
		}
		pTVar3 = this.badgeNum;
		if (pTVar3 != null) {
			if ((uint)pTVar3.Length <= (uint)i) {
		LAB_02ca3440:
				ThrowIndexOutOfRangeException();
			}
			pTVar4 = pTVar3[(uint)i];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pTVar4,null);
			if (!bVar1) {
				return "";
			}
			pTVar3 = this.badgeNum;
			if (pTVar3 != null) {
				if ((uint)pTVar3.Length <= (uint)i) goto LAB_02ca3440;
				if ((pTVar3[(uint)i] != null) && (__this_00 = UnityEngine_Component.get_gameObject(pTVar3[(uint)i]), __this_00 != null))
				{
					bVar1 = UnityEngine_GameObject.get_activeSelf(__this_00);
					if (!bVar1) {
						return "";
					}
					pTVar3 = this.badgeNum;
					if (pTVar3 != null) {
						if ((uint)pTVar3.Length <= (uint)i) goto LAB_02ca3440;
						pTVar4 = pTVar3[(uint)i];
						if (pTVar4 != null) {
							pSVar2 =  (*(pTVar4.klass.vtable)._65_get_text.methodPtr) (pTVar4,(pTVar4.klass.vtable)._65_get_text.method);
							return pSVar2;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public string BadgeTagText(int i)
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		System_String_o *pSVar2;
		TMPro_TextMeshPro_array *pTVar3;
		TMPro_TextMeshPro_o *pTVar4;

		if (2 < (uint)i) {
			return "";
		}
		pTVar3 = this.badgeTag;
		if (pTVar3 != null) {
			if ((uint)pTVar3.Length <= (uint)i) {
		LAB_02ca356c:
				ThrowIndexOutOfRangeException();
			}
			pTVar4 = pTVar3[(uint)i];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pTVar4,null);
			if (!bVar1) {
				return "";
			}
			pTVar3 = this.badgeTag;
			if (pTVar3 != null) {
				if ((uint)pTVar3.Length <= (uint)i) goto LAB_02ca356c;
				if ((pTVar3[(uint)i] != null) && (__this_00 = UnityEngine_Component.get_gameObject(pTVar3[(uint)i]), __this_00 != null))
				{
					bVar1 = UnityEngine_GameObject.get_activeSelf(__this_00);
					if (!bVar1) {
						return "";
					}
					pTVar3 = this.badgeTag;
					if (pTVar3 != null) {
						if ((uint)pTVar3.Length <= (uint)i) goto LAB_02ca356c;
						pTVar4 = pTVar3[(uint)i];
						if (pTVar4 != null) {
							pSVar2 =  (*(pTVar4.klass.vtable)._65_get_text.methodPtr) (pTVar4,(pTVar4.klass.vtable)._65_get_text.method);
							return pSVar2;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public bool BadgeClaimShown(int i)
	{
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar1;

		if ((uint)i < 3) {
			pWVar1 = this.badgeClaim;
			if (pWVar1[(uint)i] != null) {
				return pWVar1[(uint)i].on != false;
			}
		}
		return false;
	}

	public bool get_PopupIsClaim()
	{
		if (this.popOpen != false) {
			return this.popClaim != false;
		}
		return false;
	}

	private static int IconFor(ArsenalItemDefinition it)
	{
		int iVar1;

		if (it != null) {
			if ((uint)it.category < 10) {
				iVar1 = *(int *)(&UNK_011911f8 /* constant table: int[] {0, 1, 2, 8} */ + (long)it.category * 4);
			}
			else {
				iVar1 = 8;
			}
			return iVar1;
		}
		ThrowNullReferenceException();
	}

	private int Rows()
	{
		int iVar1;
		int iVar2;
		undefined1 auVar3 [16];

		auVar3._8_8_ = method;
		auVar3._0_8_ = this;
		if (this.shown != null) {
			iVar2 = this.shown._size;
			if (iVar2 < 2) {
				iVar2 = 1;
			}
			iVar1 = iVar2 + 6;
			if (-1 < iVar2 + 3) {
				iVar1 = iVar2 + 3;
			}
			return iVar1 >> 2;
		}
		ThrowNullReferenceException(auVar3._0_8_,auVar3._8_8_);
	}

	private static void Place(TextMeshPro t, Vector2 pos, Vector2 size)
	{
		bool bVar1;
		UnityEngine_Transform_o *this;
		UnityEngine_RectTransform_o *__this_00;
		MethodInfo *extraout_x1;
		TMPro_TextMeshPro_c *pTVar2;
		float fVar3;
		UnityEngine_Vector3_o value;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(t,null);
		if (bVar1) {
			return;
		}
		if ((t != null) && (this = TMPro_TextMeshPro.get_transform(t), this != null)) {
			value.z = -0.004;
			value._0_8_ = pos;
			UnityEngine_Transform.set_localPosition(this,value);
			__this_00 = TMPro_TMP_Text.get_rectTransform(t);
			if (__this_00 != null) {
				UnityEngine_RectTransform.set_sizeDelta(__this_00,size);
				fVar3 = size.y * 7.2;
				if (*(float *)&(t.m_FontWeightStack).field_0x1c == fVar3) {
					return;
				}
				pTVar2 = t.klass;
				*(float *)&(t.m_FontWeightStack).field_0x1c = fVar3;
				(*(pTVar2.vtable)._28_SetVerticesDirty.methodPtr) (t,(pTVar2.vtable)._28_SetVerticesDirty.method);
				(*(t.klass.vtable)._27_SetLayoutDirty.methodPtr) (t,(t.klass.vtable)._27_SetLayoutDirty.method);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static void SetActive(Component c, bool on)
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(c,null);
		if (!bVar1) {
			return;
		}
		if ((c != null) && (pUVar2 = UnityEngine_Component.get_gameObject(c), pUVar2 != null)) {
			bVar1 = UnityEngine_GameObject.get_activeSelf(pUVar2);
			if (bVar1 == on) {
				return;
			}
			pUVar2 = UnityEngine_Component.get_gameObject(c);
			if (pUVar2 != null) {
				if (pcRam0000000005e1ae08 == (code *)0x0) {
					pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				(*pcRam0000000005e1ae08)(pUVar2,on);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void RebuildMain()
	{
		MethodInfo *in_x2;
		UnityEngine_Vector3_StaticFields *pUVar1;
		UnityEngine_Mesh_o *__this_00;
		UnityEngine_Bounds_o UStack_38;

		Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildBatch(this,this.main,in_x2);
		if (this.main != null) {
			__this_00 = this.main.mesh;
			if (__this_00 != null) {
				pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
				UStack_38.m_Center.x = (pUVar1.zeroVector).x;
				UStack_38.m_Center.y = (pUVar1.zeroVector).y;
				UStack_38.m_Center.z = (pUVar1.zeroVector).z;
				UStack_38.m_Extents.x = 0.48000002;
				UStack_38.m_Extents.y = 0.51;
				UStack_38.m_Extents.z = 0.025;
				UnityEngine_Mesh.set_bounds(__this_00,&UStack_38);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void RebuildBatch(ArsenalMirrorPanel.Batch b)
	{
		UnityEngine_Vector2_o *pUVar1;
		long lVar2;
		uint uVar3;
		UnityEngine_Vector2_o UVar4;
		UnityEngine_Vector4_o rect;
		UnityEngine_Vector4_o rect_00;
		UnityEngine_Vector4_o cell;
		UnityEngine_Vector4_o cell_00;
		UnityEngine_Color_o *pUVar5;
		UnityEngine_Color_o *pUVar6;
		bool bVar7;
		int iVar8;
		int iVar9;
		System_Collections_Generic_List_ArsenalMirrorPanel_El__o *__this_00;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar10;
		Wardraft_CargoPlane_ArsenalMirrorPanel_o *__this_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *pMVar11;
		System_Collections_Generic_List_Vector3__o *pSVar12;
		System_Collections_Generic_List_Vector2__o *pSVar13;
		System_Collections_Generic_List_Vector4__o *pSVar14;
		System_Collections_Generic_List_Color32__o *pSVar15;
		System_Collections_Generic_List_int__o *pSVar16;
		UnityEngine_Vector4_StaticFields *pUVar17;
		UnityEngine_Vector3_array *pUVar18;
		UnityEngine_Vector2_array *pUVar19;
		System_Int32_array *pSVar20;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar21;
		UnityEngine_Vector3_StaticFields *pUVar22;
		UnityEngine_Mesh_o *__this_02;
		UnityEngine_Renderer_o *__this_03;
		uint uVar23;
		UnityEngine_Object_o *pUVar24;
		TMPro_TextMeshPro_o *pTVar25;
		undefined4 uVar26;
		UnityEngine_Vector2_o UVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		UnityEngine_Vector2_o UVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		UnityEngine_Vector2_o UVar35;
		float fVar36;
		UnityEngine_Vector3_o item;
		UnityEngine_Vector3_o item_00;
		UnityEngine_Vector3_o item_01;
		UnityEngine_Vector3_o item_02;
		UnityEngine_Vector3_o item_03;
		UnityEngine_Vector3_o item_04;
		UnityEngine_Vector3_o item_05;
		UnityEngine_Vector3_o item_06;
		UnityEngine_Vector2_o c;
		UnityEngine_Bounds_o UStack_d0;
		UnityEngine_Bounds_o UStack_b8;

		if ((b != null) && (pSVar12 = b.pos, pSVar12 != null)) {
			pSVar12._size = 0;
			pSVar12._version = pSVar12._version + 1;
			pSVar13 = b.uv;
			if (pSVar13 != null) {
				pSVar13._size = 0;
				pSVar13._version = pSVar13._version + 1;
				pSVar14 = b.rect;
				if (pSVar14 != null) {
					pSVar14._size = 0;
					pSVar14._version = pSVar14._version + 1;
					pSVar14 = b.cell;
					if (pSVar14 != null) {
						pSVar14._size = 0;
						pSVar14._version = pSVar14._version + 1;
						pSVar15 = b.col;
						if (pSVar15 != null) {
							pSVar15._size = 0;
							pSVar15._version = pSVar15._version + 1;
							pSVar16 = b.tris;
							if (pSVar16 != null) {
								pSVar16._size = 0;
								pSVar16._version = pSVar16._version + 1;
								pSVar12 = this.cPos;
								if (pSVar12 != null) {
									pSVar12._size = 0;
									pSVar12._version = pSVar12._version + 1;
									pSVar13 = this.cUv;
									if (pSVar13 != null) {
										pSVar13._size = 0;
										pSVar13._version = pSVar13._version + 1;
										pSVar16 = this.cTris;
										if (pSVar16 != null) {
											pSVar16._size = 0;
											pSVar16._version = pSVar16._version + 1;
											__this_00 = b.els;
											if (__this_00 != null) {
												UVar27 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
												iVar8 = 0;
												do {
													if (__this_00._size <= iVar8) {
														if (b.mesh == null) break;
														UnityEngine_Mesh.Clear(b.mesh);
														if (b.mesh == null) break;
														UnityEngine_Mesh.SetVertices(b.mesh,b.pos);
														if (b.mesh == null) break;
														UnityEngine_Mesh.SetUVs(b.mesh,0,b.uv);
														if (b.mesh == null) break;
														UnityEngine_Mesh.SetUVs(b.mesh,1,b.rect);
														if (b.mesh == null) break;
														pMVar11 = 0x0;
														UnityEngine_Mesh.SetUVs(b.mesh,2,b.cell);
														Wardraft_CargoPlane_ArsenalMirrorPanel.UpdateColours(__this_01,b,true,pMVar11);
														if (b.mesh == null) break;
														UnityEngine_Mesh.SetTriangles(b.mesh,b.tris,0);
														pWVar21 = this.list;
														if (b == pWVar21) {
															__this_02 = b.mesh;
															iVar8 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_00);
															iVar9 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_01);
															if (__this_02 == null) break;
															UStack_b8.m_Center.z = 0.0;
															UStack_b8.m_Extents.x = 0.48000002;
															UStack_b8.m_Center.y = (float)-iVar8 * 0.215 * 0.5;
															UStack_b8.m_Extents.y = ((float)iVar9 * 0.215 + 0.92) * 0.5;
															UStack_b8.m_Center.x = 0.0;
															UStack_b8.m_Extents.z = 0.025;
															UnityEngine_Mesh.set_bounds(__this_02,&UStack_b8);
															pWVar21 = this.list;
														}
														lVar2 = 0x210;
														if (b != pWVar21) {
															lVar2 = 0x208;
														}
														pUVar24 = *(UnityEngine_Object_o **)((long)&this.klass + lVar2);
														lVar2 = 0x220;
														if (b != pWVar21) {
															lVar2 = 0x218;
														}
														__this_03 = *(UnityEngine_Renderer_o **)((long)&this.klass + lVar2);
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar7 = UnityEngine_Object.op_Inequality(pUVar24,null);
														if (bVar7) {
															if (pUVar24 == null) break;
															UnityEngine_Mesh.Clear(pUVar24);
															UnityEngine_Mesh.SetVertices(pUVar24,this.cPos);
															UnityEngine_Mesh.SetUVs(pUVar24,0,this.cUv);
															UnityEngine_Mesh.SetTriangles(pUVar24,this.cTris,0);
															if (b == this.list) {
																iVar8 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_02);
																fVar30 = (float)-iVar8 * 0.215 * 0.5;
																iVar8 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_03);
																UStack_d0.m_Center.z = 0.0;
																UStack_d0.m_Extents.y = ((float)iVar8 * 0.215 + 0.92) * 0.5;
																UStack_d0.m_Center.x = 0.0;
															}
															else {
																UStack_d0.m_Extents.y = 0.51;
																pUVar22 = UnityEngine_Vector3_TypeInfo.static_fields;
																UStack_d0.m_Center.x = (pUVar22.zeroVector).x;
																fVar30 = (pUVar22.zeroVector).y;
																UStack_d0.m_Center.z = (pUVar22.zeroVector).z;
															}
															UStack_d0.m_Extents.x = 0.48000002;
															UStack_d0.m_Extents.z = 0.025;
															UStack_d0.m_Center.y = fVar30;
															UnityEngine_Mesh.set_bounds(pUVar24,&UStack_d0);
															if ((this.cPos == null) || (__this_03 == null)) break;
															UnityEngine_Renderer.set_enabled(__this_03,0 < this.cPos._size);
															if (this.cPos == null) break;
															iVar9 = this.cPos._size;
															iVar8 = iVar9 + 3;
															if (-1 < iVar9) {
																iVar8 = iVar9;
															}
															iVar8 = iVar8 >> 2;
															if (b == this.list) {
																iVar9 = this.coinMainQuads;
																this.coinListQuads = iVar8;
															}
															else {
																this.coinMainQuads = iVar8;
																iVar9 = iVar8;
																iVar8 = this.coinListQuads;
															}
															this._CoinQuads_k__BackingField = iVar8 + iVar9;
														}
														return;
													}
													pMVar11 = Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__;
													pWVar10 =  System_Collections_Generic_List<object>.get_Item(__this_00, iVar8,

																										Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__);
													if (pWVar10 == null) break;
													pWVar10.v = -1;
													if (pWVar10.on != false) {
														if (b.pos == null) break;
														iVar9 = b.pos._size;
														pWVar10.coinDrawn = false;
														pWVar10.v = iVar9;
														if (pWVar10 == this.backdrop) {
															fVar30 = 0.0;
														}
														else if (pWVar10 == this.popBox) {
															fVar30 = -0.005;
														}
														else if ((pWVar10.button == false) || (2 < pWVar10.id - 0x32U)) {
															fVar30 = *(float *)(&UNK_01157cb0 /* constant table: float[] {-0.0015, -0.0055} or int[] {-1161520218, -1145816744, 100, 2} */ + (ulong)(pWVar10 == this.popIcon) * 4);
														}
														else {
															fVar30 = -0.006;
														}
														UVar4 = pWVar10.pos;
														pUVar1 = &pWVar10.size;
														UVar31 = *pUVar1;
														fVar36 = pWVar10.edge;
														uVar26 = 0;
														if ((pWVar10.last).r != 0) {
															uVar26 = 0x40000000;
														}
														if (pWVar10.tinted == false) {
															pUVar17 = UnityEngine_Vector4_TypeInfo.static_fields;
															fVar28 = (pUVar17.zeroVector).w;
															pUVar5 = &pUVar17.zeroVector;
															pUVar6 = &pUVar17.zeroVector;
														}
														else {
															pUVar17 = (UnityEngine_Vector4_StaticFields *)&pWVar10.tint;
															pUVar5 = &pWVar10.tint;
															pUVar6 = &pWVar10.tint;
															fVar28 = 1.0;
														}
														fVar29 = (pUVar17.zeroVector).x;
														fVar32 = pUVar5.g;
														fVar33 = pUVar6.b;
														if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														rect.z = (float)uVar26;
														rect.x = pUVar1.x;
														rect.y = pUVar1.y;
														rect.w = fVar36;
														cell.y = fVar32;
														cell.x = fVar29;
														cell.z = fVar33;
														cell.w = fVar28;
														Wardraft_CargoPlane_ArsenalMirrorPanel.Quad(b,UVar4,UVar31,fVar30,rect,cell,true,pMVar11);
														uVar23 = pWVar10.cell;
														if (uVar23 == 5) {
															pUVar24 = this.coinMesh;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															pMVar11 = 0x0;
															bVar7 = UnityEngine_Object.op_Inequality(pUVar24,null);
															if (!bVar7) {
																uVar23 = pWVar10.cell;
																goto LAB_02ca1188;
															}
															fVar36 = (pWVar10.iconSize).x;
															fVar28 = (pWVar10.iconSize).y;
															pWVar10.coinDrawn = true;
															pMVar11 = Method_System_Collections_Generic_List<Vector3>_Add__;
															pSVar12 = this.cPos;
															if (fVar28 <= fVar36) {
																fVar36 = fVar28;
															}
															if (pSVar12 == null) break;
															uVar23 = pSVar12._size;
															fVar28 = (pWVar10.pos).x;
															fVar29 = (pWVar10.pos).y;
															fVar32 = (pWVar10.iconPos).x;
															fVar33 = (pWVar10.iconPos).y;
															pUVar18 = pSVar12._items;
															pSVar12._version = pSVar12._version + 1;
															if (pUVar18 == null) break;
															fVar28 = fVar28 + fVar32;
															fVar29 = fVar29 + fVar33;
															fVar36 = fVar36 * 0.56;
															fVar33 = fVar28 - fVar36;
															fVar34 = fVar29 - fVar36;
															fVar32 = fVar30 + -0.0012;
															if (uVar23 < (uint)pUVar18.Length) {
																pSVar12._size = uVar23 + 1;
																pUVar18[(int)uVar23].x = fVar33;
																pUVar18[(int)uVar23].y = fVar34;
																pUVar18[(int)uVar23].z = fVar32;
															}
															else {
																item.y = fVar34;
																item.x = fVar33;
																item.z = fVar32;
																System_Collections_Generic_List<Vector3>.AddWithResize(pSVar12,item, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
															}
															pMVar11 = Method_System_Collections_Generic_List<Vector3>_Add__;
															pSVar12 = this.cPos;
															if (pSVar12 == null) break;
															pUVar18 = pSVar12._items;
															pSVar12._version = pSVar12._version + 1;
															if (pUVar18 == null) break;
															uVar3 = pSVar12._size;
															fVar28 = fVar28 + fVar36;
															if (uVar3 < (uint)pUVar18.Length) {
																pSVar12._size = uVar3 + 1;
																pUVar18[(int)uVar3].x = fVar28;
																pUVar18[(int)uVar3].y = fVar34;
																pUVar18[(int)uVar3].z = fVar32;
															}
															else {
																item_00.y = fVar34;
																item_00.x = fVar28;
																item_00.z = fVar32;
																System_Collections_Generic_List<Vector3>.AddWithResize(pSVar12,item_00, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
															}
															pMVar11 = Method_System_Collections_Generic_List<Vector3>_Add__;
															pSVar12 = this.cPos;
															if (pSVar12 == null) break;
															pUVar18 = pSVar12._items;
															pSVar12._version = pSVar12._version + 1;
															if (pUVar18 == null) break;
															uVar3 = pSVar12._size;
															fVar29 = fVar29 + fVar36;
															if (uVar3 < (uint)pUVar18.Length) {
																pSVar12._size = uVar3 + 1;
																pUVar18[(int)uVar3].x = fVar28;
																pUVar18[(int)uVar3].y = fVar29;
																pUVar18[(int)uVar3].z = fVar32;
															}
															else {
																item_01.y = fVar29;
																item_01.x = fVar28;
																item_01.z = fVar32;
																System_Collections_Generic_List<Vector3>.AddWithResize(pSVar12,item_01, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
															}
															pMVar11 = Method_System_Collections_Generic_List<Vector3>_Add__;
															pSVar12 = this.cPos;
															if (pSVar12 == null) break;
															pUVar18 = pSVar12._items;
															pSVar12._version = pSVar12._version + 1;
															if (pUVar18 == null) break;
															uVar3 = pSVar12._size;
															if (uVar3 < (uint)pUVar18.Length) {
																pSVar12._size = uVar3 + 1;
																pUVar18[(int)uVar3].x = fVar33;
																pUVar18[(int)uVar3].y = fVar29;
																pUVar18[(int)uVar3].z = fVar32;
															}
															else {
																item_02.y = fVar29;
																item_02.x = fVar33;
																item_02.z = fVar32;
																System_Collections_Generic_List<Vector3>.AddWithResize(pSVar12,item_02, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
															}
															pMVar11 = Method_System_Collections_Generic_List<Vector2>_Add__;
															pSVar13 = this.cUv;
															if (pSVar13 == null) break;
															pUVar19 = pSVar13._items;
															pSVar13._version = pSVar13._version + 1;
															if (pUVar19 == null) break;
															uVar3 = pSVar13._size;
															if (uVar3 < (uint)pUVar19.Length) {
																pSVar13._size = uVar3 + 1;
																pUVar19[(int)uVar3].x = 0.0;
																pUVar19[(int)uVar3].y = 0.0;
															}
															else {
																System_Collections_Generic_List<Vector2>.AddWithResize(pSVar13,(UnityEngine_Vector2_o)0x0, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
															}
															pMVar11 = Method_System_Collections_Generic_List<Vector2>_Add__;
															pSVar13 = this.cUv;
															if (pSVar13 == null) break;
															pUVar19 = pSVar13._items;
															pSVar13._version = pSVar13._version + 1;
															if (pUVar19 == null) break;
															uVar3 = pSVar13._size;
															if (uVar3 < (uint)pUVar19.Length) {
																pSVar13._size = uVar3 + 1;
																pUVar19[(int)uVar3].x = 1.0;
																pUVar19[(int)uVar3].y = 0.0;
															}
															else {
																System_Collections_Generic_List<Vector2>.AddWithResize(pSVar13,(UnityEngine_Vector2_o)0x3f800000, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
															}
															pMVar11 = Method_System_Collections_Generic_List<Vector2>_Add__;
															pSVar13 = this.cUv;
															if (pSVar13 == null) break;
															pUVar19 = pSVar13._items;
															pSVar13._version = pSVar13._version + 1;
															if (pUVar19 == null) break;
															uVar3 = pSVar13._size;
															if (uVar3 < (uint)pUVar19.Length) {
																pSVar13._size = uVar3 + 1;
																pUVar19[(int)uVar3] = UVar27;
															}
															else {
																System_Collections_Generic_List<Vector2>.AddWithResize(pSVar13,(UnityEngine_Vector2_o)0x3f8000003f800000, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
															}
															pMVar11 = Method_System_Collections_Generic_List<Vector2>_Add__;
															pSVar13 = this.cUv;
															if (pSVar13 == null) break;
															pUVar19 = pSVar13._items;
															pSVar13._version = pSVar13._version + 1;
															if (pUVar19 == null) break;
															uVar3 = pSVar13._size;
															if (uVar3 < (uint)pUVar19.Length) {
																pSVar13._size = uVar3 + 1;
																pUVar19[(int)uVar3].x = 0.0;
																pUVar19[(int)uVar3].y = 1.0;
															}
															else {
																System_Collections_Generic_List<Vector2>.AddWithResize(pSVar13,(UnityEngine_Vector2_o)0x3f80000000000000, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
															}
															pMVar11 = Method_System_Collections_Generic_List<int>_Add__;
															pSVar16 = this.cTris;
															if (pSVar16 == null) break;
															pSVar20 = pSVar16._items;
															pSVar16._version = pSVar16._version + 1;
															if (pSVar20 == null) break;
															uVar3 = pSVar16._size;
															if (uVar3 < (uint)pSVar20.Length) {
																pSVar16._size = uVar3 + 1;
																pSVar20[(int)uVar3] = uVar23;
															}
															else {
																System_Collections_Generic_List<int>.AddWithResize(pSVar16,uVar23, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
																pSVar16 = this.cTris;
																if (pSVar16 == null) break;
															}
															pMVar11 = Method_System_Collections_Generic_List<int>_Add__;
															pSVar20 = pSVar16._items;
															pSVar16._version = pSVar16._version + 1;
															if (pSVar20 == null) break;
															uVar3 = pSVar16._size;
															iVar9 = uVar23 + 2;
															if (uVar3 < (uint)pSVar20.Length) {
																pSVar16._size = uVar3 + 1;
																pSVar20[(int)uVar3] = iVar9;
															}
															else {
																System_Collections_Generic_List<int>.AddWithResize(pSVar16,iVar9, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
																pSVar16 = this.cTris;
																if (pSVar16 == null) break;
															}
															pMVar11 = Method_System_Collections_Generic_List<int>_Add__;
															pSVar20 = pSVar16._items;
															pSVar16._version = pSVar16._version + 1;
															if (pSVar20 == null) break;
															uVar3 = pSVar16._size;
															if (uVar3 < (uint)pSVar20.Length) {
																pSVar16._size = uVar3 + 1;
																pSVar20[(int)uVar3] = uVar23 + 1;
															}
															else {
																System_Collections_Generic_List<int>.AddWithResize(pSVar16,uVar23 + 1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
																pSVar16 = this.cTris;
																if (pSVar16 == null) break;
															}
															pMVar11 = Method_System_Collections_Generic_List<int>_Add__;
															pSVar20 = pSVar16._items;
															pSVar16._version = pSVar16._version + 1;
															if (pSVar20 == null) break;
															uVar3 = pSVar16._size;
															if (uVar3 < (uint)pSVar20.Length) {
																pSVar16._size = uVar3 + 1;
																pSVar20[(int)uVar3] = uVar23;
															}
															else {
																System_Collections_Generic_List<int>.AddWithResize(pSVar16,uVar23, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
																pSVar16 = this.cTris;
																if (pSVar16 == null) break;
															}
															pMVar11 = Method_System_Collections_Generic_List<int>_Add__;
															pSVar20 = pSVar16._items;
															pSVar16._version = pSVar16._version + 1;
															if (pSVar20 == null) break;
															uVar3 = pSVar16._size;
															if (uVar3 < (uint)pSVar20.Length) {
																pSVar16._size = uVar3 + 1;
																pSVar20[(int)uVar3] = uVar23 + 3;
															}
															else {
																System_Collections_Generic_List<int>.AddWithResize(pSVar16,uVar23 + 3, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
																pSVar16 = this.cTris;
																if (pSVar16 == null) break;
															}
															pMVar11 = Method_System_Collections_Generic_List<int>_Add__;
															pSVar20 = pSVar16._items;
															pSVar16._version = pSVar16._version + 1;
															if (pSVar20 == null) break;
															uVar23 = pSVar16._size;
															if (uVar23 < (uint)pSVar20.Length) {
																pSVar16._size = uVar23 + 1;
																pSVar20[(int)uVar23] = iVar9;
															}
															else {
																System_Collections_Generic_List<int>.AddWithResize(pSVar16,iVar9, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
															}
														}
														else {
		LAB_02ca1188:
															if (-1 < (int)uVar23) {
																UVar31 = pWVar10.pos;
																UVar35 = pWVar10.iconPos;
																pUVar1 = &pWVar10.iconSize;
																UVar4 = *pUVar1;
																if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2). cctor_finished == 0) {
																	func_0x02600b6c();
																}
																c.x = UVar31.x + UVar35.x;
																rect_00.z = 1.0;
																rect_00.x = pUVar1.x;
																rect_00.y = pUVar1.y;
																rect_00.w = 0.0;
																cell_00.y = 1.0 - (float)((uVar23 >> 2) + 1) * 0.25;
																cell_00.x = (float)(uVar23 & 3) * 0.25;
																cell_00.z = 0.25;
																cell_00.w = 0.25;
																c.y = UVar31.y + UVar35.y;
																Wardraft_CargoPlane_ArsenalMirrorPanel.Quad(b,c,UVar4,fVar30 + -0.001,rect_00,cell_00,false,pMVar11);
															}
														}
														if (pWVar10.priceCoin != false) {
															pUVar24 = this.coinMesh;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar7 = UnityEngine_Object.op_Inequality(pUVar24,null);
															if (bVar7) {
																pTVar25 = pWVar10.sub;
																if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																bVar7 = UnityEngine_Object.op_Inequality(pTVar25, 0x0);
																if (bVar7) {
																	pTVar25 = pWVar10.sub;
																	if (pTVar25 == null) break;
																	(*(pTVar25.klass.vtable)._106_ForceMeshUpdate.methodPtr) (pTVar25,0,0, (pTVar25.klass.vtable)._106_ForceMeshUpdate.method);
																	pTVar25 = pWVar10.sub;
																	if (pTVar25 == null) break;
																	uVar26 = (*(pTVar25.klass.vtable)._84_get_preferredWidth.methodPtr)(pTVar25,(pTVar25.klass.vtable)._84_get_preferredWidth. method);
																	pMVar11 = Method_System_Collections_Generic_List<Vector3>_Add__;
																	pSVar12 = this.cPos;
																	if (pSVar12 == null) break;
																	uVar23 = pSVar12._size;
																	fVar36 = (pWVar10.pos).x;
																	fVar28 = (pWVar10.pos).y;
																	pUVar18 = pSVar12._items;
																	pSVar12._version = pSVar12._version + 1;
																	if (pUVar18 == null) break;
																	fVar29 = (float)NEON_fminnm(uVar26,0x3e1a0275);
																	fVar28 = fVar28 + -0.08;
																	fVar36 = fVar36 + fVar29 * -0.5 + -0.011;
																	fVar30 = fVar30 + -0.0022;
																	fVar29 = fVar36 + -0.0085;
																	fVar32 = fVar28 + -0.0085;
																	if (uVar23 < (uint)pUVar18.Length) {
																		pSVar12._size = uVar23 + 1;
																		pUVar18[(int)uVar23].x = fVar29;
																		pUVar18[(int)uVar23].y = fVar32;
																		pUVar18[(int)uVar23].z = fVar30;
																	}
																	else {
																		item_03.y = fVar32;
																		item_03.x = fVar29;
																		item_03.z = fVar30;
																		System_Collections_Generic_List<Vector3>.AddWithResize(pSVar12,item_03, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
																	}
																	pMVar11 = Method_System_Collections_Generic_List<Vector3>_Add__;
																	pSVar12 = this.cPos;
																	if (pSVar12 == null) break;
																	pUVar18 = pSVar12._items;
																	pSVar12._version = pSVar12._version + 1;
																	if (pUVar18 == null) break;
																	uVar3 = pSVar12._size;
																	fVar36 = fVar36 + 0.0085;
																	if (uVar3 < (uint)pUVar18.Length) {
																		pSVar12._size = uVar3 + 1;
																		pUVar18[(int)uVar3].x = fVar36;
																		pUVar18[(int)uVar3].y = fVar32;
																		pUVar18[(int)uVar3].z = fVar30;
																	}
																	else {
																		item_04.y = fVar32;
																		item_04.x = fVar36;
																		item_04.z = fVar30;
																		System_Collections_Generic_List<Vector3>.AddWithResize(pSVar12,item_04, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
																	}
																	pMVar11 = Method_System_Collections_Generic_List<Vector3>_Add__;
																	pSVar12 = this.cPos;
																	if (pSVar12 == null) break;
																	pUVar18 = pSVar12._items;
																	pSVar12._version = pSVar12._version + 1;
																	if (pUVar18 == null) break;
																	uVar3 = pSVar12._size;
																	fVar28 = fVar28 + 0.0085;
																	if (uVar3 < (uint)pUVar18.Length) {
																		pSVar12._size = uVar3 + 1;
																		pUVar18[(int)uVar3].x = fVar36;
																		pUVar18[(int)uVar3].y = fVar28;
																		pUVar18[(int)uVar3].z = fVar30;
																	}
																	else {
																		item_05.y = fVar28;
																		item_05.x = fVar36;
																		item_05.z = fVar30;
																		System_Collections_Generic_List<Vector3>.AddWithResize(pSVar12,item_05, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
																	}
																	pMVar11 = Method_System_Collections_Generic_List<Vector3>_Add__;
																	pSVar12 = this.cPos;
																	if (pSVar12 == null) break;
																	pUVar18 = pSVar12._items;
																	pSVar12._version = pSVar12._version + 1;
																	if (pUVar18 == null) break;
																	uVar3 = pSVar12._size;
																	if (uVar3 < (uint)pUVar18.Length) {
																		pSVar12._size = uVar3 + 1;
																		pUVar18[(int)uVar3].x = fVar29;
																		pUVar18[(int)uVar3].y = fVar28;
																		pUVar18[(int)uVar3].z = fVar30;
																	}
																	else {
																		item_06.y = fVar28;
																		item_06.x = fVar29;
																		item_06.z = fVar30;
																		System_Collections_Generic_List<Vector3>.AddWithResize(pSVar12,item_06, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
																	}
																	pMVar11 = Method_System_Collections_Generic_List<Vector2>_Add__;
																	pSVar13 = this.cUv;
																	if (pSVar13 == null) break;
																	pUVar19 = pSVar13._items;
																	pSVar13._version = pSVar13._version + 1;
																	if (pUVar19 == null) break;
																	uVar3 = pSVar13._size;
																	if (uVar3 < (uint)pUVar19.Length) {
																		pSVar13._size = uVar3 + 1;
																		pUVar19[(int)uVar3].x = 0.0;
																		pUVar19[(int)uVar3].y = 0.0;
																	}
																	else {
																		System_Collections_Generic_List<Vector2>.AddWithResize(pSVar13,(UnityEngine_Vector2_o)0x0, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
																	}
																	pMVar11 = Method_System_Collections_Generic_List<Vector2>_Add__;
																	pSVar13 = this.cUv;
																	if (pSVar13 == null) break;
																	pUVar19 = pSVar13._items;
																	pSVar13._version = pSVar13._version + 1;
																	if (pUVar19 == null) break;
																	uVar3 = pSVar13._size;
																	if (uVar3 < (uint)pUVar19.Length) {
																		pSVar13._size = uVar3 + 1;
																		pUVar19[(int)uVar3].x = 1.0;
																		pUVar19[(int)uVar3].y = 0.0;
																	}
																	else {
																		System_Collections_Generic_List<Vector2>.AddWithResize(pSVar13,(UnityEngine_Vector2_o)0x3f800000, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
																	}
																	pMVar11 = Method_System_Collections_Generic_List<Vector2>_Add__;
																	pSVar13 = this.cUv;
																	if (pSVar13 == null) break;
																	pUVar19 = pSVar13._items;
																	pSVar13._version = pSVar13._version + 1;
																	if (pUVar19 == null) break;
																	uVar3 = pSVar13._size;
																	if (uVar3 < (uint)pUVar19.Length) {
																		pSVar13._size = uVar3 + 1;
																		pUVar19[(int)uVar3] = UVar27;
																	}
																	else {
																		System_Collections_Generic_List<Vector2>.AddWithResize(pSVar13,(UnityEngine_Vector2_o)0x3f8000003f800000, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
																	}
																	pMVar11 = Method_System_Collections_Generic_List<Vector2>_Add__;
																	pSVar13 = this.cUv;
																	if (pSVar13 == null) break;
																	pUVar19 = pSVar13._items;
																	pSVar13._version = pSVar13._version + 1;
																	if (pUVar19 == null) break;
																	uVar3 = pSVar13._size;
																	if (uVar3 < (uint)pUVar19.Length) {
																		pSVar13._size = uVar3 + 1;
																		pUVar19[(int)uVar3].x = 0.0;
																		pUVar19[(int)uVar3].y = 1.0;
																	}
																	else {
																		System_Collections_Generic_List<Vector2>.AddWithResize(pSVar13,(UnityEngine_Vector2_o)0x3f80000000000000, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
																	}
																	pMVar11 = Method_System_Collections_Generic_List<int>_Add__;
																	pSVar16 = this.cTris;
																	if (pSVar16 == null) break;
																	pSVar20 = pSVar16._items;
																	pSVar16._version = pSVar16._version + 1;
																	if (pSVar20 == null) break;
																	uVar3 = pSVar16._size;
																	if (uVar3 < (uint)pSVar20.Length) {
																		pSVar16._size = uVar3 + 1;
																		pSVar20[(int)uVar3] = uVar23;
																	}
																	else {
																		System_Collections_Generic_List<int>.AddWithResize(pSVar16,uVar23, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
																		pSVar16 = this.cTris;
																		if (pSVar16 == null) break;
																	}
																	pMVar11 = Method_System_Collections_Generic_List<int>_Add__;
																	pSVar20 = pSVar16._items;
																	pSVar16._version = pSVar16._version + 1;
																	if (pSVar20 == null) break;
																	uVar3 = pSVar16._size;
																	iVar9 = uVar23 + 2;
																	if (uVar3 < (uint)pSVar20.Length) {
																		pSVar16._size = uVar3 + 1;
																		pSVar20[(int)uVar3] = iVar9;
																	}
																	else {
																		System_Collections_Generic_List<int>.AddWithResize(pSVar16,iVar9, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
																		pSVar16 = this.cTris;
																		if (pSVar16 == null) break;
																	}
																	pMVar11 = Method_System_Collections_Generic_List<int>_Add__;
																	pSVar20 = pSVar16._items;
																	pSVar16._version = pSVar16._version + 1;
																	if (pSVar20 == null) break;
																	uVar3 = pSVar16._size;
																	if (uVar3 < (uint)pSVar20.Length) {
																		pSVar16._size = uVar3 + 1;
																		pSVar20[(int)uVar3] = uVar23 + 1;
																	}
																	else {
																		System_Collections_Generic_List<int>.AddWithResize(pSVar16,uVar23 + 1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
																		pSVar16 = this.cTris;
																		if (pSVar16 == null) break;
																	}
																	pMVar11 = Method_System_Collections_Generic_List<int>_Add__;
																	pSVar20 = pSVar16._items;
																	pSVar16._version = pSVar16._version + 1;
																	if (pSVar20 == null) break;
																	uVar3 = pSVar16._size;
																	if (uVar3 < (uint)pSVar20.Length) {
																		pSVar16._size = uVar3 + 1;
																		pSVar20[(int)uVar3] = uVar23;
																	}
																	else {
																		System_Collections_Generic_List<int>.AddWithResize(pSVar16,uVar23, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
																		pSVar16 = this.cTris;
																		if (pSVar16 == null) break;
																	}
																	pMVar11 = Method_System_Collections_Generic_List<int>_Add__;
																	pSVar20 = pSVar16._items;
																	pSVar16._version = pSVar16._version + 1;
																	if (pSVar20 == null) break;
																	uVar3 = pSVar16._size;
																	if (uVar3 < (uint)pSVar20.Length) {
																		pSVar16._size = uVar3 + 1;
																		pSVar20[(int)uVar3] = uVar23 + 3;
																	}
																	else {
																		System_Collections_Generic_List<int>.AddWithResize(pSVar16,uVar23 + 3, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
																		pSVar16 = this.cTris;
																		if (pSVar16 == null) break;
																	}
																	pMVar11 = Method_System_Collections_Generic_List<int>_Add__;
																	pSVar20 = pSVar16._items;
																	pSVar16._version = pSVar16._version + 1;
																	if (pSVar20 == null) break;
																	uVar23 = pSVar16._size;
																	if (uVar23 < (uint)pSVar20.Length) {
																		pSVar16._size = uVar23 + 1;
																		pSVar20[(int)uVar23] = iVar9;
																	}
																	else {
																		System_Collections_Generic_List<int>.AddWithResize(pSVar16,iVar9, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
																	}
																}
															}
														}
														(pWVar10.last).rgba = 0;
													}
													__this_00 = b.els;
													iVar8 = iVar8 + 1;
												} while (__this_00 != null);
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
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public int get_ThumbCount()
	{
		return this._ThumbCount_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ThumbCount(int value)
	{
		this._ThumbCount_k__BackingField = value;
		return;
	}

	private static void Quad(ArsenalMirrorPanel.Batch b, Vector2 c, Vector2 s, float z, Vector4 rect, Vector4 cell, bool metres)
	{
		uint uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		System_Collections_Generic_List_Vector3__o *pSVar4;
		System_Collections_Generic_List_Vector2__o *pSVar5;
		System_Collections_Generic_List_Vector4__o *pSVar6;
		System_Collections_Generic_List_Color32__o *this;
		System_Collections_Generic_List_int__o *__this_00;
		UnityEngine_Vector3_array *pUVar7;
		UnityEngine_Vector2_array *pUVar8;
		UnityEngine_Vector4_array *pUVar9;
		UnityEngine_Color32_array *pUVar10;
		System_Int32_array *pSVar11;
		int iVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o item;
		UnityEngine_Vector3_o item_00;
		UnityEngine_Vector3_o item_01;
		UnityEngine_Vector3_o item_02;
		UnityEngine_Vector2_o item_03;
		UnityEngine_Vector2_o item_04;

		fVar13 = s.y;
		pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
		if ((b != null) && (pSVar4 = b.pos, pSVar4 != null)) {
			uVar1 = pSVar4._size;
			pUVar7 = pSVar4._items;
			pSVar4._version = pSVar4._version + 1;
			if (pUVar7 != null) {
				fVar15 = s.x * 0.5;
				fVar14 = c.x - fVar15;
				item.y = c.y - fVar13 * 0.5;
				if (uVar1 < (uint)pUVar7.Length) {
					pSVar4._size = uVar1 + 1;
					pUVar7[(int)uVar1].x = fVar14;
					pUVar7[(int)uVar1].y = item.y;
					pUVar7[(int)uVar1].z = z;
				}
				else {
					item.x = fVar14;
					item.z = z;
					System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,item, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
				pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
				pSVar4 = b.pos;
				if (pSVar4 != null) {
					pUVar7 = pSVar4._items;
					pSVar4._version = pSVar4._version + 1;
					if (pUVar7 != null) {
						uVar2 = pSVar4._size;
						fVar15 = c.x + fVar15;
						if (uVar2 < (uint)pUVar7.Length) {
							pSVar4._size = uVar2 + 1;
							pUVar7[(int)uVar2].x = fVar15;
							pUVar7[(int)uVar2].y = item.y;
							pUVar7[(int)uVar2].z = z;
						}
						else {
							item_00.y = item.y;
							item_00.x = fVar15;
							item_00.z = z;
							System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,item_00, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						}
						pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
						pSVar4 = b.pos;
						if (pSVar4 != null) {
							pUVar7 = pSVar4._items;
							pSVar4._version = pSVar4._version + 1;
							if (pUVar7 != null) {
								uVar2 = pSVar4._size;
								item_01.y = c.y + fVar13 * 0.5;
								if (uVar2 < (uint)pUVar7.Length) {
									pSVar4._size = uVar2 + 1;
									pUVar7[(int)uVar2].x = fVar15;
									pUVar7[(int)uVar2].y = item_01.y;
									pUVar7[(int)uVar2].z = z;
								}
								else {
									item_01.x = fVar15;
									item_01.z = z;
									System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,item_01, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
								}
								pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
								pSVar4 = b.pos;
								if (pSVar4 != null) {
									pUVar7 = pSVar4._items;
									pSVar4._version = pSVar4._version + 1;
									if (pUVar7 != null) {
										uVar2 = pSVar4._size;
										if (uVar2 < (uint)pUVar7.Length) {
											pSVar4._size = uVar2 + 1;
											pUVar7[(int)uVar2].x = fVar14;
											pUVar7[(int)uVar2].y = item_01.y;
											pUVar7[(int)uVar2].z = z;
										}
										else {
											item_02.y = item_01.y;
											item_02.x = fVar14;
											item_02.z = z;
											System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,item_02, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
										}
										pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
										pSVar5 = b.uv;
										fVar15 = s.x;
										if (!metres) {
											fVar13 = 1.0;
											fVar15 = 1.0;
										}
										if (pSVar5 != null) {
											pUVar8 = pSVar5._items;
											pSVar5._version = pSVar5._version + 1;
											if (pUVar8 != null) {
												uVar2 = pSVar5._size;
												if (uVar2 < (uint)pUVar8.Length) {
													pSVar5._size = uVar2 + 1;
													pUVar8[(int)uVar2].x = 0.0;
													pUVar8[(int)uVar2].y = 0.0;
												}
												else {
													System_Collections_Generic_List<Vector2>.AddWithResize(pSVar5,(UnityEngine_Vector2_o)0x0, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
												}
												pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
												pSVar5 = b.uv;
												if (pSVar5 != null) {
													pUVar8 = pSVar5._items;
													pSVar5._version = pSVar5._version + 1;
													if (pUVar8 != null) {
														uVar2 = pSVar5._size;
														if (uVar2 < (uint)pUVar8.Length) {
															pSVar5._size = uVar2 + 1;
															pUVar8[(int)uVar2].x = fVar15;
															pUVar8[(int)uVar2].y = 0.0;
														}
														else {
															item_03.y = 0.0;
															item_03.x = fVar15;
															System_Collections_Generic_List<Vector2>.AddWithResize(pSVar5,item_03, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
														}
														pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
														pSVar5 = b.uv;
														if (pSVar5 != null) {
															pUVar8 = pSVar5._items;
															pSVar5._version = pSVar5._version + 1;
															if (pUVar8 != null) {
																uVar2 = pSVar5._size;
																if (uVar2 < (uint)pUVar8.Length) {
																	pSVar5._size = uVar2 + 1;
																	pUVar8[(int)uVar2].x = fVar15;
																	pUVar8[(int)uVar2].y = fVar13;
																}
																else {
																	item_04.y = fVar13;
																	item_04.x = fVar15;
																	System_Collections_Generic_List<Vector2>.AddWithResize(pSVar5,item_04, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																}
																pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
																pSVar5 = b.uv;
																if (pSVar5 != null) {
																	pUVar8 = pSVar5._items;
																	pSVar5._version = pSVar5._version + 1;
																	if (pUVar8 != null) {
																		uVar2 = pSVar5._size;
																		if (uVar2 < (uint)pUVar8.Length) {
																			pSVar5._size = uVar2 + 1;
																			pUVar8[(int)uVar2].x = 0.0;
																			pUVar8[(int)uVar2].y = fVar13;
																		}
																		else {
																			System_Collections_Generic_List<Vector2>.AddWithResize(pSVar5,(UnityEngine_Vector2_o) ((ulong)(uint)fVar13 << 0x20), *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																		}
																		iVar12 = 4;
																		do {
																			pMVar3 = Method_System_Collections_Generic_List<Vector4>_Add__;
																			pSVar6 = b.rect;
																			if (pSVar6 == null) goto LAB_02ca3de4;
																			pUVar9 = pSVar6._items;
																			pSVar6._version = pSVar6._version + 1;
																			if (pUVar9 == null) goto LAB_02ca3de4;
																			uVar2 = pSVar6._size;
																			if (uVar2 < (uint)pUVar9.Length) {
																				pSVar6._size = uVar2 + 1;
																				pUVar9[(int)uVar2].x = rect.x;
																				pUVar9[(int)uVar2].y = rect.y;
																				pUVar9[(int)uVar2].z = rect.z;
																				pUVar9[(int)uVar2].w = rect.w;
																			}
																			else {
																				System_Collections_Generic_List<Vector4>.AddWithResize(pSVar6,rect, *(MethodInfo_35CF4DC **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																			}
																			pMVar3 = Method_System_Collections_Generic_List<Vector4>_Add__;
																			pSVar6 = b.cell;
																			if (pSVar6 == null) goto LAB_02ca3de4;
																			pUVar9 = pSVar6._items;
																			pSVar6._version = pSVar6._version + 1;
																			if (pUVar9 == null) goto LAB_02ca3de4;
																			uVar2 = pSVar6._size;
																			if (uVar2 < (uint)pUVar9.Length) {
																				pSVar6._size = uVar2 + 1;
																				pUVar9[(int)uVar2].x = cell.x;
																				pUVar9[(int)uVar2].y = cell.y;
																				pUVar9[(int)uVar2].z = cell.z;
																				pUVar9[(int)uVar2].w = cell.w;
																			}
																			else {
																				System_Collections_Generic_List<Vector4>.AddWithResize(pSVar6,cell, *(MethodInfo_35CF4DC **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																			}
																			pMVar3 = Method_System_Collections_Generic_List<Color32>_Add__;
																			this = b.col;
																			if (this == null) goto LAB_02ca3de4;
																			pUVar10 = this._items;
																			this._version = this._version + 1;
																			if (pUVar10 == null) goto LAB_02ca3de4;
																			uVar2 = this._size;
																			if (uVar2 < (uint)pUVar10.Length) {
																				this._size = uVar2 + 1;
																				(&pUVar10[0].rgba)[(int)uVar2] = -0x1000000;
																			}
																			else {
																				System_Collections_Generic_List<Color32>.AddWithResize(this,(UnityEngine_Color32_o)0xff000000, *(MethodInfo_34C77EC **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																			}
																			pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																			iVar12 = iVar12 + -1;
																		} while (iVar12 != 0);
																		__this_00 = b.tris;
																		if (__this_00 != null) {
																			pSVar11 = __this_00._items;
																			__this_00._version = __this_00._version + 1;
																			if (pSVar11 != null) {
																				uVar2 = __this_00._size;
																				if (uVar2 < (uint)pSVar11.Length) {
																					__this_00._size = uVar2 + 1;
																					pSVar11[(int)uVar2] = uVar1;
																				}
																				else {
																					System_Collections_Generic_List<int>.AddWithResize(__this_00,uVar1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																					__this_00 = b.tris;
																					if (__this_00 == null) goto LAB_02ca3de4;
																				}
																				pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																				pSVar11 = __this_00._items;
																				__this_00._version = __this_00._version + 1;
																				if (pSVar11 != null) {
																					uVar2 = __this_00._size;
																					iVar12 = uVar1 + 2;
																					if (uVar2 < (uint)pSVar11.Length) {
																						__this_00._size = uVar2 + 1;
																						pSVar11[(int)uVar2] = iVar12;
																					}
																					else {
																						System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar12, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																						__this_00 = b.tris;
																						if (__this_00 == null) goto LAB_02ca3de4;
																					}
																					pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																					pSVar11 = __this_00._items;
																					__this_00._version = __this_00._version + 1;
																					if (pSVar11 != null) {
																						uVar2 = __this_00._size;
																						if (uVar2 < (uint)pSVar11.Length) {
																							__this_00._size = uVar2 + 1;
																							pSVar11[(int)uVar2] = uVar1 + 1;
																						}
																						else {
																							System_Collections_Generic_List<int>.AddWithResize(__this_00,uVar1 + 1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																							__this_00 = b.tris;
																							if (__this_00 == null) goto LAB_02ca3de4;
																						}
																						pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																						pSVar11 = __this_00._items;
																						__this_00._version = __this_00._version + 1;
																						if (pSVar11 != null) {
																							uVar2 = __this_00._size;
																							if (uVar2 < (uint)pSVar11.Length) {
																								__this_00._size = uVar2 + 1;
																								pSVar11[(int)uVar2] = uVar1;
																							}
																							else {
																								System_Collections_Generic_List<int>.AddWithResize(__this_00,uVar1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																								__this_00 = b.tris;
																								if (__this_00 == null) goto LAB_02ca3de4;
																							}
																							pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																							pSVar11 = __this_00._items;
																							__this_00._version = __this_00._version + 1;
																							if (pSVar11 != null) {
																								uVar2 = __this_00._size;
																								if (uVar2 < (uint)pSVar11.Length) {
																									__this_00._size = uVar2 + 1;
																									pSVar11[(int)uVar2] = uVar1 + 3;
																								}
																								else {
																									System_Collections_Generic_List<int>.AddWithResize(__this_00,uVar1 + 3, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																									__this_00 = b.tris;
																									if (__this_00 == null) goto LAB_02ca3de4;
																								}
																								pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																								pSVar11 = __this_00._items;
																								__this_00._version = __this_00._version + 1;
																								if (pSVar11 != null) {
																									uVar1 = __this_00._size;
																									if (uVar1 < (uint)pSVar11.Length) {
																										__this_00._size = uVar1 + 1;
																										pSVar11[(int)uVar1] = iVar12;
																										return;
																									}
																									uVar1 = __this_00._size;
																									FUN_035f38b4(__this_00,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
																									pSVar11 = __this_00._items;
																									__this_00._size = uVar1 + 1;
																									pSVar11[(int)uVar1] = iVar12;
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
		}
		LAB_02ca3de4:
		ThrowNullReferenceException();
	}

	private void UpdateColours(ArsenalMirrorPanel.Batch b, bool force)
	{
		int index;
		uint uVar1;
		undefined4 uVar2;
		System_Collections_Generic_List_ArsenalMirrorPanel_El__o *__this_00;
		Il2CppObject *pIVar3;
		System_Collections_Generic_List_Color32__o *pSVar4;
		UnityEngine_Mesh_o *pUVar5;
		int iVar6;
		int index_00;
		bool bVar7;
		UnityEngine_Color32_o value;
		int iVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;

		fVar9 = UnityEngine_Time.get_unscaledTime();
		if ((b != null) && (__this_00 = b.els, __this_00 != null)) {
			index_00 = 0;
			bVar7 = force;
			while (index_00 < __this_00._size) {
				pIVar3 = System_Collections_Generic_List<object>.get_Item(__this_00,index_00,  Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__);
				if (pIVar3 == null) goto LAB_02ca4080;
				if (-1 < *(int *)&pIVar3[8].monitor) {
					fVar11 = *(float *)((long)&pIVar3[4].klass + 4);
					fVar12 = *(float *)((long)&pIVar3[3].monitor + 4);
					fVar13 = fVar11;
					if (1.0 < fVar11) {
						fVar13 = 1.0;
					}
					fVar13 = fVar13 * 255.0;
					fVar14 = fVar12;
					if (1.0 < fVar12) {
						fVar14 = 1.0;
					}
					fVar10 = (fVar9 - *(float *)&pIVar3[4].monitor) * -4.0 + 1.0;
					if (fVar11 < 0.0) {
						fVar13 = 0.0;
					}
					fVar14 = fVar14 * 255.0;
					fVar11 = fVar10;
					if (1.0 < fVar10) {
						fVar11 = 1.0;
					}
					fVar11 = fVar11 * 255.0;
					if (fVar10 < 0.0) {
						fVar11 = 0.0;
					}
					if (fVar12 < 0.0) {
						fVar14 = 0.0;
					}
					if ((((force) || (((int)fVar13 & 0xffU) != (uint)*(byte *)&pIVar3[9].klass)) || (((int)fVar11 & 0xffU) != (uint)*(byte *)((long)&pIVar3[9].klass + 1))) || (((int)fVar14 & 0xffU) != (uint)*(byte *)((long)&pIVar3[9].klass + 2))) {
						iVar6 = *(int *)((long)&pIVar3[1].klass + 4);
						uVar1 = ((int)fVar14 & 0xffU) << 0x10 | (int)fVar13 & 0xffU | ((int)fVar11 & 0xffU) << 8 | 0xff000000;
						*(uint *)&pIVar3[9].klass = uVar1;
						if (iVar6 < 0) {
							iVar6 = 4;
						}
						else {
							iVar6 = 8;
							if (*(char *)((long)&pIVar3[8].monitor + 4) != '\0') {
								iVar6 = 4;
							}
						}
						iVar8 = 0;
						value.r = 0;
						value.g = 0;
						value.b = 0;
						value.a = 0;
						value.rgba = uVar1;
						do {
							pSVar4 = b.col;
							if (pSVar4 == null) goto LAB_02ca4080;
							index = iVar8 + *(int *)&pIVar3[8].monitor;
							if (pSVar4._size <= index) break;
							System_Collections_Generic_List<Color32>.set_Item(pSVar4,index,value,  Method_System_Collections_Generic_List<Color32>_set_Item__);
							iVar8 = iVar8 + 1;
						} while (iVar6 != iVar8);
						bVar7 = true;
					}
				}
				__this_00 = b.els;
				index_00 = index_00 + 1;
				if (__this_00 == null) goto LAB_02ca4080;
			}
			if (bVar7 == false) {
				return;
			}
			pUVar5 = b.mesh;
			if (pUVar5 != null) {
				pSVar4 = b.col;
				uVar2 = FUN_032350cc(pSVar4,Method_UnityEngine_NoAllocHelpers_SafeLength<Color32>__);
				FUN_03224a1c(pUVar5,3,2,4,pSVar4,0,uVar2,0, Method_UnityEngine_Mesh_SetListForChannel<Color32>__);
				return;
			}
		}
		LAB_02ca4080:
		ThrowNullReferenceException();
	}

	private static Vector4 CellOf(int cell)
	{
		int iVar1;
		UnityEngine_Vector4_o UVar2;

		iVar1 = cell + 3;
		if (-1 < cell) {
			iVar1 = cell;
		}
		UVar2.x = (float)(cell % 4) * 0.25;
		UVar2.y = 1.0 - (float)((iVar1 >> 2) + 1) * 0.25;
		UVar2.w = 0.25;
		UVar2.z = 0.25;
		return UVar2;
	}

	private void ApplyScroll(bool force)
	{
		long lVar1;
		float fVar2;
		undefined1 auVar3 [12];
		bool bVar4;
		int iVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		System_Collections_Generic_List_Vector3__o *pSVar8;
		System_Collections_Generic_List_Vector4__o *pSVar9;
		System_Collections_Generic_List_Vector2__o *__this_00;
		UnityEngine_Mesh_o *pUVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar11;
		MethodInfo *method_00;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar12;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar13;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar14;
		UnityEngine_Transform_o *x;
		uint uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector4_o value_03;
		UnityEngine_Vector2_o value_04;

		if ((!force) && (this.scroll == this.shownScroll)) {
			return;
		}
		this.shownScroll = this.scroll;
		x = this.scrollRoot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(x,null);
		pMVar11 = extraout_x1;
		if (bVar4) {
			if (this.scrollRoot == null) goto LAB_02ca0bcc;
			auVar3._4_8_ = 0;
			auVar3._0_4_ = this.scroll;
			UnityEngine_Transform.set_localPosition(this.scrollRoot,(UnityEngine_Vector3_o)(auVar3 << 0x20));
			pMVar11 = extraout_x1_00;
		}
		iVar5 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,pMVar11);
		fVar16 = (float)iVar5 * 0.215 + -0.43;
		if (fVar16 <= 0.0) {
			fVar16 = 0.0;
		}
		if (fVar16 <= 0.001) {
			bVar4 = false;
		}
		else {
			bVar4 = this.popOpen == false;
		}
		pWVar12 = this.barTrack;
		if (pWVar12 == null) goto LAB_02ca0bcc;
		pWVar14 = this.barThumb;
		if (pWVar12.on == bVar4) {
			if (pWVar14 == null) goto LAB_02ca0bcc;
			if (pWVar14.on != bVar4) goto LAB_02ca093c;
		}
		else {
			if (pWVar14 == null) goto LAB_02ca0bcc;
		LAB_02ca093c:
			pWVar14.on = bVar4;
			pWVar12.on = bVar4;
			Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,method_00);
		}
		if (bVar4 == false) {
			return;
		}
		if (this.barThumb != null) {
			iVar5 = this.barThumb.v;
			if (iVar5 < 0) {
				return;
			}
			if ((this.main != null) && (pSVar8 = this.main.pos, pSVar8 != null)) {
				fVar18 = (0.43 / (fVar16 + 0.43)) * 0.43;
				if (fVar18 <= 0.04) {
					fVar18 = 0.04;
				}
				fVar19 = fVar18 * 0.5;
				fVar16 = (0.215 - fVar19) - (0.43 - fVar18) * (this.scroll / fVar16);
				value.y = fVar16 - fVar19;
				value.x = 0.395;
				value.z = -0.0015;
				System_Collections_Generic_List<Vector3>.set_Item(pSVar8,iVar5,value, Method_System_Collections_Generic_List<Vector3>_set_Item__);
				if ((this.main != null) && (pSVar8 = this.main.pos, pSVar8 != null))
				{
					value_00.y = fVar16 - fVar19;
					value_00.x = 0.405;
					value_00.z = -0.0015;
					System_Collections_Generic_List<Vector3>.set_Item(pSVar8,iVar5 + 1,value_00, Method_System_Collections_Generic_List<Vector3>_set_Item__);
					if ((this.main != null) && (pSVar8 = this.main.pos, pSVar8 != null)) {
						value_01.y = fVar19 + fVar16;
						value_01.x = 0.405;
						value_01.z = -0.0015;
						System_Collections_Generic_List<Vector3>.set_Item(pSVar8,iVar5 + 2,value_01,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
						if ((this.main != null) && (pSVar8 = this.main.pos, pSVar8 != null)) {
							value_02.y = fVar19 + fVar16;
							value_02.x = 0.395;
							value_02.z = -0.0015;
							System_Collections_Generic_List<Vector3>.set_Item(pSVar8,iVar5 + 3,value_02,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
							if (this.barThumb != null) {
								fVar19 = this.barThumb.edge;
								uVar15 = 0;
								do {
									if ((this.main == null) || (pSVar9 = this.main.rect, pSVar9 == null)) goto LAB_02ca0bcc;
									value_03.y = fVar18;
									value_03.x = 0.01;
									lVar1 = (ulong)(uint)fVar19 << 0x20;
									value_03.z = (float)(int)lVar1;
									value_03.w = (float)(int)((ulong)lVar1 >> 0x20);
									System_Collections_Generic_List<Vector4>.set_Item(pSVar9,iVar5 + uVar15,value_03,  Method_System_Collections_Generic_List<Vector4>_set_Item__);
									if ((this.main == null) || (__this_00 = this.main.uv, __this_00 == null)) goto LAB_02ca0bcc;
									fVar2 = fVar18;
									if (uVar15 < 2) {
										fVar2 = 0.0;
									}
									fVar17 = 0.01;
									if (1 < uVar15 - 1) {
										fVar17 = 0.0;
									}
									value_04.y = fVar2;
									value_04.x = fVar17;
									System_Collections_Generic_List<Vector2>.set_Item(__this_00,iVar5 + uVar15,value_04,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
									uVar15 = uVar15 + 1;
								} while (uVar15 != 4);
								pWVar12 = this.barThumb;
								if (pWVar12 != null) {
									(pWVar12.pos).x = 0.4;
									(pWVar12.pos).y = fVar16;
									pWVar12 = this.barThumb;
									if (pWVar12 != null) {
										(pWVar12.size).x = 0.01;
										(pWVar12.size).y = fVar18;
										pWVar13 = this.main;
										if ((pWVar13 != null) && (pWVar13.mesh != null)) {
											UnityEngine_Mesh.SetVertices(pWVar13.mesh,pWVar13.pos);
											pWVar13 = this.main;
											if ((pWVar13 != null) && (pWVar13.mesh != null)) {
												UnityEngine_Mesh.SetUVs(pWVar13.mesh,0,pWVar13.uv);
												pWVar13 = this.main;
												if ((pWVar13 != null) && (pUVar10 = pWVar13.mesh, pUVar10 != null)) {
													pSVar9 = pWVar13.rect;
													uVar7 = FUN_0323519c(pSVar9, Method_UnityEngine_NoAllocHelpers_SafeLength<Vector4>__);
													pMVar11 = Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__;
													if (*(long *)(Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__ + 0x38) == 0) {
														func_0x02600a0c(&UnityEngine_Debug_TypeInfo,1,4,pSVar9,0,uVar7,0);
														func_0x02600a0c(&"The uv index is invalid. Must be in the range 0 to 7.");
														if (*(long *)(pMVar11 + 0x38) == 0) {
															func_0x025e3510(pMVar11);
														}
													}
													uVar6 = FUN_05448fc0(1,0);
													FUN_03224c80(pUVar10,uVar6,0,4,pSVar9,0,uVar7,0, *(undefined8 *)(*(long *)(pMVar11 + 0x38) + 8));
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
		LAB_02ca0bcc:
		ThrowNullReferenceException();
	}

	private static float EaseOut(float x)
	{
		float fVar1;

		fVar1 = x;
		if (1.0 < x) {
			fVar1 = 1.0;
		}
		fVar1 = 1.0 - fVar1;
		if (x < 0.0) {
			fVar1 = 1.0;
		}
		return 1.0 - fVar1 * fVar1 * fVar1;
	}

	private void Update()
	{
		uint uVar1;
		uint uVar2;
		undefined1 auVar3 [12];
		undefined1 auVar4 [12];
		ulonglong uVar5;
		Wardraft_CargoPlane_ArsenalMirrorPanel_c *pWVar6;
		bool bVar7;
		bool bVar8;
		int iVar9;
		int iVar10;
		undefined4 uVar11;
		System_String_o *pSVar12;
		UnityEngine_Transform_o *pUVar13;
		UnityEngine_RectTransform_o *__this_00;
		UnityEngine_GameObject_o *pUVar14;
		System_Collections_Generic_List_Vector3__o *pSVar15;
		System_Collections_Generic_List_Vector4__o *pSVar16;
		System_Collections_Generic_List_Vector2__o *__this_01;
		UnityEngine_Mesh_o *pUVar17;
		Wardraft_CargoPlane_ArsenalMirrorPanel_o *__this_02;
		Wardraft_CargoPlane_ArsenalMirrorPanel_o *__this_03;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_05;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *method_08;
		System_String_o *method_09;
		MethodInfo *method_10;
		MethodInfo *in_x2;
		MethodInfo *pMVar18;
		MethodInfo *in_x3;
		char cVar19;
		System_String_array *pSVar20;
		System_String_o **ppSVar21;
		Wardraft_CargoPlane_ArsenalMirrorPanel_StaticFields *pWVar22;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar23;
		System_String_o **ppSVar24;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar25;
		System_Int32_array *pSVar26;
		System_Boolean_array *pSVar27;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar28;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar29;
		undefined8 unaff_x19;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar30;
		undefined8 unaff_x20;
		TMPro_TextMeshPro_o *pTVar31;
		undefined8 unaff_x21;
		uint uVar32;
		undefined8 unaff_x22;
		undefined8 unaff_x23;
		undefined8 unaff_x24;
		long lVar33;
		undefined8 unaff_x25;
		undefined8 unaff_x26;
		uint uVar34;
		undefined8 unaff_x30;
		float fVar35;
		float fVar36;
		ulong uVar37;
		float fVar38;
		undefined4 uVar39;
		float fVar40;
		ulong uVar41;
		float fVar42;
		undefined8 uVar43;
		undefined8 unaff_d9;
		float fVar44;
		undefined8 unaff_d11;
		float fVar45;
		UnityEngine_Vector4_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o value_03;
		UnityEngine_Vector2_o value_04;
		UnityEngine_Vector2_o value_05;

		if ((this.built == false) || (this._Current_k__BackingField == 0)) {
			return;
		}
		fVar35 = UnityEngine_Time.get_unscaledTime();
		fVar44 = (this.buttonLocal).y;
		iVar9 = this._Current_k__BackingField;
		fVar36 = (fVar35 - this.stateAt) * 4.0;
		fVar45 = fVar36;
		if (1.0 < fVar36) {
			fVar45 = 1.0;
		}
		if (fVar36 < 0.0) {
			fVar45 = 0.0;
		}
		pMVar18 = extraout_x1_02;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar18 = extraout_x1_03;
		}
		uVar37 = NEON_fmov(0x3f800000,4);
		fVar36 = (float)uVar37;
		fVar38 = (float)(uVar37 >> 0x20);
		if (iVar9 == 3) {
			fVar40 = 1.0;
			if (fVar45 < 0.4) {
				fVar42 = fVar45 / 0.15;
				fVar40 = 0.0;
				if ((0.0 <= fVar42) && (fVar40 = fVar42, 1.0 < fVar42)) {
					fVar40 = 1.0;
				}
			}
			if (1.0 <= fVar45) {
				this._Current_k__BackingField = 0;
				pUVar13 = this.content;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Inequality(pUVar13,null);
				if (bVar7) {
					if ((this.content == null) || (pUVar14 = UnityEngine_Component.get_gameObject(this.content), pUVar14 == null)) goto LAB_02c98704;
					bVar7 = UnityEngine_GameObject.get_activeSelf(pUVar14);
					if (bVar7) {
						if ((this.content == null) || (pUVar14 = UnityEngine_Component.get_gameObject(this.content), pUVar14 == null)) goto LAB_02c98704;
						UnityEngine_GameObject.SetActive(pUVar14,false);
					}
				}
				pUVar13 = this.line;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Inequality(pUVar13,null);
				if (!bVar7) {
					return;
				}
				if ((this.line != null) && (pUVar14 = UnityEngine_Component.get_gameObject(this.line), pUVar14 != null)) {
					bVar7 = UnityEngine_GameObject.get_activeSelf(pUVar14);
					if (!bVar7) {
						return;
					}
					if ((this.line != null) && (pUVar14 = UnityEngine_Component.get_gameObject(this.line), pUVar14 != null)) {
						if (pcRam0000000005e1ae08 == (code *)0x0) {
							pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
						}
						(*pcRam0000000005e1ae08)(pUVar14,0);
						return;
					}
				}
		LAB_02c98704:
				ThrowNullReferenceException();
			}
			fVar42 = (fVar45 + -0.4) / 0.6;
			uVar43 = NEON_fmin(CONCAT44(fVar42,fVar45 / 0.6),uVar37,4);
			uVar41 = CONCAT44(fVar38 - (float)((ulong)uVar43 >> 0x20),fVar36 - (float)uVar43);
			uVar41 = uVar41 ^ (uVar41 ^ uVar37) & CONCAT44(-(uint)(fVar42 < 0.0),-(uint)(fVar45 / 0.6 < 0.0));
			fVar45 = (float)uVar41;
			fVar42 = (float)(uVar41 >> 0x20);
			fVar36 = fVar36 - fVar45 * fVar45 * fVar45;
			fVar38 = fVar38 - fVar42 * fVar42 * fVar42;
		}
		else {
			fVar40 = (fVar45 + -0.3) / 0.7;
			uVar43 = NEON_fmin(CONCAT44(fVar45 / 0.4,fVar40),uVar37,4);
			uVar37 = uVar37 ^ (uVar37 ^ CONCAT44(fVar38 - (float)((ulong)uVar43 >> 0x20), fVar36 - (float)uVar43)) & ~CONCAT44(-(uint)(fVar45 / 0.4 < 0.0),-(uint)(fVar40 < 0.0));
			fVar38 = (fVar45 + -0.75) * 4.0;
			fVar36 = fVar38;
			if (1.0 < fVar38) {
				fVar36 = 1.0;
			}
			fVar40 = 1.0 - fVar36;
			if (fVar38 < 0.0) {
				fVar40 = 1.0;
			}
			fVar36 = (float)uVar37;
			fVar38 = (float)(uVar37 >> 0x20);
			fVar36 = fVar36 * fVar36 * fVar36;
			fVar38 = fVar38 * fVar38 * fVar38;
			if ((1.0 <= fVar45) && (this._Current_k__BackingField == 1)) {
				this._Current_k__BackingField = 2;
			}
		}
		fVar45 = this.switchAt;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar18 = extraout_x1_04;
		}
		fVar44 = (0.46 - fVar44) * (1.0 - fVar38);
		fVar45 = (fVar35 - fVar45) / 0.18;
		bVar7 = fVar45 < 0.0;
		if (1.0 < fVar45) {
			fVar45 = 1.0;
		}
		fVar45 = 1.0 - fVar45;
		if (bVar7) {
			fVar45 = 1.0;
		}
		if (fVar40 <= 0.001) {
			fVar44 = 0.0;
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.Apply(this,1.0 - fVar36,fVar44,fVar40,1.0 - fVar45 * fVar45 * fVar45,pMVar18);
		fVar45 = UnityEngine_Time.get_unscaledDeltaTime();
		fVar45 = (float)NEON_fminnm(fVar45,0x3d4ccccd);
		Wardraft_CargoPlane_ArsenalMirrorPanel.Momentum(this,fVar45,method_06);
		Wardraft_CargoPlane_ArsenalMirrorPanel.HoverStep(this,this.main,fVar45,in_x2);
		Wardraft_CargoPlane_ArsenalMirrorPanel.HoverStep(this,this.list,fVar45,in_x2);
		Wardraft_CargoPlane_ArsenalMirrorPanel.AnimateBadges(this,fVar35,method_07);
		Wardraft_CargoPlane_ArsenalMirrorPanel.UpdateColours(__this_02,this.main,false,in_x3);
		pMVar18 = 0x0;
		Wardraft_CargoPlane_ArsenalMirrorPanel.UpdateColours(__this_03,this.list,false,in_x3);
		Wardraft_CargoPlane_ArsenalMirrorPanel.UpdateCredits(this,method_08);
		uVar32 = this.pendingHand;
		if (-1 < (int)uVar32) {
			pSVar26 = this.lastScrollFrame;
			if (pSVar26 == null) {
		LAB_02ca4690:
				ThrowNullReferenceException();
			}
			if ((uint)pSVar26.Length <= uVar32) {
		LAB_02ca4694:
				ThrowIndexOutOfRangeException();
			}
			iVar9 = pSVar26[uVar32];
			iVar10 = UnityEngine_Time.get_frameCount();
			if (iVar9 < iVar10 + -2) {
				this.pendingTile = -1;
				this.pendingHand = -1;
			}
		}
		uVar37 = 0;
		bVar7 = true;
		do {
			bVar8 = bVar7;
			pSVar27 = this.held;
			if (pSVar27 == null) goto LAB_02ca4690;
			if ((uint)pSVar27.Length <= uVar37) goto LAB_02ca4694;
			if (pSVar27[uVar37] != false) {
				pSVar26 = this.lastScrollFrame;
				if (pSVar26 == null) goto LAB_02ca4690;
				if ((uint)pSVar26.Length <= uVar37) goto LAB_02ca4694;
				iVar9 = pSVar26[uVar37];
				iVar10 = UnityEngine_Time.get_frameCount();
				if (iVar9 < iVar10 + -2) {
					pSVar27 = this.held;
					if (pSVar27 == null) goto LAB_02ca4690;
					if ((uint)pSVar27.Length <= uVar37) goto LAB_02ca4694;
					pSVar27[uVar37] = false;
					pSVar27 = this.dragging;
					if (pSVar27 == null) goto LAB_02ca4690;
					if ((uint)pSVar27.Length <= uVar37) goto LAB_02ca4694;
					pSVar27[uVar37] = false;
				}
			}
			uVar37 = 1;
			bVar7 = false;
		} while (bVar8);
		fVar45 = this.statusUntil;
		if ((0.0 < fVar45) && (fVar45 <= fVar35)) {
			this.statusUntil = -1.0;
			this.status = 0x0;
			func_0x026009b8(&this.status,0);
		}
		iVar9 = this.shownVersion;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar7 = 0.0 < fVar45 && fVar45 <= fVar35;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (iVar9 != Wardraft_Arsenal_ArsenalStore._Version_k__BackingField) {
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = true;
			this.shownVersion = Wardraft_Arsenal_ArsenalStore._Version_k__BackingField;
		}
		iVar9 = this.shownPrices;
		if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (iVar9 == Wardraft_Arsenal_StorePrices._Version_k__BackingField) {
			if (!bVar7) {
				return;
			}
		}
		else {
			if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this.shownPrices = Wardraft_Arsenal_StorePrices._Version_k__BackingField;
			if (this.view == 2) {
				cVar19 = '\x01';
			}
			else {
				cVar19 = this.popOpen;
			}
			if (cVar19 == '\0' && !bVar7) {
				return;
			}
		}
		pWVar28 = this.tabs;
		if (pWVar28 == null) goto LAB_02c985bc;
		uVar5 = pWVar28.Length;
		uVar37 = 0;
		do {
			if ((uint)uVar5 <= uVar37) goto LAB_02c985c0;
			pWVar29 = pWVar28[uVar37];
			if (pWVar29 == null) goto LAB_02c985bc;
			uVar32 = this.view;
			bVar7 = uVar37 == uVar32;
			fVar35 = *(float *)(&UNK_01156600 /* constant table: float[] {0.05, 0.16, 0.05, 0.25} or int[] {1028443341, 1042536202, 1028443341, 1048576000} */ + (ulong)bVar7 * 4);
			uVar37 = uVar37 + 1;
			fVar45 = 1.25;
			if (!bVar7) {
				fVar45 = 0.6;
			}
			pWVar29.selected = bVar7;
			pWVar29.fill = fVar35;
			pWVar29.edge = fVar45;
		} while (uVar37 != 3);
		lVar33 = 4;
		do {
			uVar34 = (int)lVar33 - 4;
			bVar7 = uVar32 == 0;
			if (uVar32 == 1) {
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar20 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
				if (pSVar20 == null) goto LAB_02c985bc;
				bVar7 = (int)uVar34 < (int)pSVar20.Length;
			}
			pWVar28 = this.subs;
			if (pWVar28 == null) goto LAB_02c985bc;
			if ((uint)pWVar28.Length <= uVar34) goto LAB_02c985c0;
			pWVar29 = pWVar28[lVar33 + -4];
			if (pWVar29 == null) goto LAB_02c985bc;
			pWVar29.on = bVar7;
			if (bVar7 == false) {
				bVar8 = false;
			}
			else {
				bVar8 = uVar34 == this.sub;
			}
			fVar35 = *(float *)(&UNK_011579b0 /* constant table: float[] {0.18, 0.04, 0.22, 1.4} or int[] {1043878380, 1025758986, 1046562734, 1068708659} */ + (ulong)!bVar8 * 4);
			fVar45 = 0.5;
			if (bVar8) {
				fVar45 = 1.2;
			}
			pWVar29.selected = bVar8;
			pTVar31 = pWVar29.label;
			pWVar29.fill = fVar35;
			pWVar29.edge = fVar45;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar31,bVar7,pMVar18);
			if (bVar7 != false) {
				pWVar28 = this.subs;
				if (pWVar28 == null) goto LAB_02c985bc;
				if ((uint)pWVar28.Length <= uVar34) goto LAB_02c985c0;
				if (pWVar28[lVar33 + -4] == null) goto LAB_02c985bc;
				pTVar31 = pWVar28[lVar33 + -4].label;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (uVar32 == 1) {
					pSVar20 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
				}
				else {
					pSVar20 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
				}
				if (pSVar20 == null) goto LAB_02c985bc;
				if ((uint)pSVar20.Length <= uVar34) goto LAB_02c985c0;
				if (pTVar31 == null) goto LAB_02c985bc;
				pMVar18 = 0x1;
				TMPro_TMP_Text.SetText(pTVar31,pSVar20[lVar33 + -4],true);
			}
			lVar33 = lVar33 + 1;
		} while ((int)lVar33 != 10);
		if (this.view == 1) {
			pTVar31 = this.title;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar20 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
			if (pSVar20 == null) goto LAB_02c985bc;
			uVar34 = (uint)pSVar20.Length;
			uVar2 = this.sub;
			uVar32 = uVar34 - 1;
			if ((int)uVar2 <= (int)uVar32) {
				uVar32 = uVar2;
			}
			uVar1 = 0;
			if (-1 < (int)uVar2) {
				uVar1 = uVar32;
			}
			if (uVar34 <= uVar1) {
		LAB_02c985c0:
				ThrowIndexOutOfRangeException();
			}
			ppSVar21 = pSVar20.m_Items + (long)(int)uVar1 + -4;
			ppSVar24 = &"STORE  -  ";
		LAB_02c97fe8:
			pSVar12 = System_String.Concat(*ppSVar24,ppSVar21[4]);
		}
		else {
			if (this.view == 0) {
				pTVar31 = this.title;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar20 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
				if (pSVar20 == null) goto LAB_02c985bc;
				if ((uint)pSVar20.Length <= (uint)this.sub) goto LAB_02c985c0;
				ppSVar21 = pSVar20.m_Items + (long)this.sub + -4;
				ppSVar24 = &"LOCKER  -  ";
				goto LAB_02c97fe8;
			}
			pTVar31 = this.title;
			pSVar12 = "DRAFTS";
		}
		if (pTVar31 == null) goto LAB_02c985bc;
		method_09 = 0x1;
		TMPro_TMP_Text.SetText(pTVar31,pSVar12,true);
		Wardraft_CargoPlane_ArsenalMirrorPanel.Fill(this,method_00);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutTiles(this,method_01);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutBadges(this,method_02);
		fVar35 = this.scroll;
		iVar9 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_03);
		fVar45 = (float)iVar9 * 0.215 + -0.43;
		if (fVar45 <= 0.0) {
			fVar45 = 0.0;
		}
		if (fVar35 <= fVar45) {
			fVar45 = fVar35;
		}
		if (fVar35 < 0.0) {
			fVar45 = 0.0;
		}
		this.scroll = fVar45;
		if ((this.status == null) || (fVar45 = UnityEngine_Time.get_unscaledTime(), this.statusUntil <= fVar45)) {
			if (this.shown == null) goto LAB_02c985bc;
			if (this.shown._size == 0) {
				if (this.view == 0) {
					ppSVar21 = &"NOTHING HERE YET";
				}
				else if (this.view == 1) {
					if (this.sub == 5) goto LAB_02c980bc;
					ppSVar21 = &"COMING SOON";
				}
				else {
					ppSVar21 = &"OPENING SOON";
				}
				goto LAB_02c98100;
			}
		LAB_02c980bc:
			pTVar31 = this.message;
		LAB_02c98194:
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar31,false,method_09);
		}
		else {
			ppSVar21 = &this.status;
		LAB_02c98100:
			pSVar12 = *ppSVar21;
			pTVar31 = this.message;
			if (pSVar12 == null) goto LAB_02c98194;
			bVar7 = this.popOpen;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar31,bVar7 != true,method_09);
			if (this.message == null) goto LAB_02c985bc;
			method_09 = 0x1;
			TMPro_TMP_Text.SetText(this.message,pSVar12,true);
			if (this.message == null) goto LAB_02c985bc;
			pUVar13 = TMPro_TextMeshPro.get_transform(this.message);
			if (this.shown == null) goto LAB_02c985bc;
			bVar7 = this.view != 1;
			if (this.shown._size == 0) {
				if (bVar7) {
					uVar39 = 0x3ca3d70a;
				}
				else {
					uVar39 = *(undefined4 *)(&UNK_01156ec8 /* constant table: float[] {0.02, -0.229, -0.18, 0.18} or int[] {1017370378, -1100316934, -1103605268, 1043878380} */ + (ulong)(this.sub == 5) * 4);
				}
			}
			else if ((bVar7) || (this.sub != 5)) {
				uVar39 = 0xbe71a9fc;
			}
			else {
				uVar39 = 0xbe6a7efa;
			}
			if (pUVar13 == null) goto LAB_02c985bc;
			auVar4._4_4_ = 0xbb83126f;
			auVar4._0_4_ = uVar39;
			auVar4._8_4_ = 0;
			UnityEngine_Transform.set_localPosition(pUVar13,(UnityEngine_Vector3_o)(auVar4 << 0x20));
			if (this.shown == null) goto LAB_02c985bc;
			if (this.shown._size == 0) {
				if (this.view == 1) {
					bVar7 = this.sub == 5;
				}
				else {
					bVar7 = false;
				}
				bVar7 = (bool)(bVar7 ^ 1);
			}
			else {
				bVar7 = false;
			}
			if (this.message == null) goto LAB_02c985bc;
			__this_00 = TMPro_TMP_Text.get_rectTransform(this.message);
			if (__this_00 == null) goto LAB_02c985bc;
			fVar45 = *(float *)(&UNK_01156aa8 /* constant table: float[] {0.05, 0.03, -0.6, 0.56} or int[] {1028443341, 1022739087, -1088841318, 1057971241} */ + (ulong)!bVar7 * 4);
			value_04.y = fVar45;
			value_04.x = 0.78;
			UnityEngine_RectTransform.set_sizeDelta(__this_00,value_04);
			if (this.message == null) goto LAB_02c985bc;
			TMPro_TMP_Text.set_fontSizeMax(this.message,fVar45 * 7.2);
		}
		pSVar12 = "GET DRAFTS";
		if (this.wantGetDrafts == false) {
			if (this.view == 1) {
				pWVar30 = this.selected;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_09 = 0x0;
				bVar7 = UnityEngine_Object.op_Inequality(pWVar30,null);
				if ((bVar7) && ((this.view != 1 || (this.sub != 5)))) {
					if (this.selected == null) goto LAB_02c985bc;
					pSVar12 = this.selected.id;
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar12);
					pWVar30 = this.selected;
					if (bVar7) {
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar7 = Wardraft_Arsenal_ArsenalStore.IsEquipped(pWVar30);
						ppSVar21 = &"EQUIPPED";
						if (!bVar7) {
							ppSVar21 = &"EQUIP";
						}
						pSVar12 = *ppSVar21;
						goto LAB_02c982a0;
					}
					if (pWVar30 == null) goto LAB_02c985bc;
					pSVar12 = Wardraft_Arsenal_Wallet.Format((long)pWVar30.price);
					method_09 = " DRAFTS";
					pSVar12 = System_String.Concat("BUY  ",pSVar12," DRAFTS");
					bVar7 = true;
					goto LAB_02c982a4;
				}
			}
			pWVar29 = this.actionEl;
			bVar7 = false;
		LAB_02c9834c:
			if (pWVar29 == null) goto LAB_02c985bc;
			pWVar29.on = false;
		}
		else {
		LAB_02c982a0:
			bVar7 = false;
		LAB_02c982a4:
			pWVar29 = this.actionEl;
			if (pSVar12 == null) goto LAB_02c9834c;
			if (((pWVar29 == null) || (pWVar29.on = (bool)(this.popOpen ^ 1), pWVar29 == null)) || (pWVar29.label == null)) goto LAB_02c985bc;
			method_09 = 0x1;
			TMPro_TMP_Text.SetText(pWVar29.label,pSVar12,true);
			pWVar29 = this.actionEl;
			if (pWVar29 == null) goto LAB_02c985bc;
		}
		pTVar31 = pWVar29.label;
		bVar8 = pWVar29.on;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar31,bVar8 != false,method_09);
		pWVar29 = this.actionEl;
		if (pWVar29 == null) {
		LAB_02c985bc:
			ThrowNullReferenceException();
		}
		bVar8 = this.wantGetDrafts;
		pWVar29.tinted = bVar7;
		iVar9 = 10;
		if (bVar8 != false || bVar7) {
			iVar9 = 5;
		}
		pWVar29.cell = iVar9;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo;
		pWVar22 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields;
		fVar45 = (pWVar22.Green).a;
		fVar35 = (pWVar22.Green).r;
		fVar36 = (pWVar22.Green).g;
		(pWVar29.tint).b = (pWVar22.Green).b;
		(pWVar29.tint).a = fVar45;
		(pWVar29.tint).r = fVar35;
		(pWVar29.tint).g = fVar36;
		pWVar29 = this.actionEl;
		if (bVar7) {
			if ((pWVar29 == null) || (pWVar29.fill = 0.26, pWVar29 == null)) goto LAB_02c985bc;
			fVar45 = 1.3;
		}
		else {
			if (pWVar29 == null) goto LAB_02c985bc;
			uVar37 = (ulong)(this.wantGetDrafts == false);
			fVar45 = *(float *)(&UNK_01156c60 /* constant table: float[] {1.3, 0.6, 0.4, 0.55} or int[] {1067869798, 1058642330, 1053609165, 1057803469} */ + uVar37 * 4);
			pWVar29.fill = *(float *)(&UNK_01157b78 /* constant table: float[] {0.18, 0.08, 0.3, 1.5} or int[] {1043878380, 1034147594, 1050253722, 1069547520} */ + uVar37 * 4);
		}
		pWVar29.edge = fVar45;
		pWVar29 = this.creditsEl;
		if (pWVar29 == null) goto LAB_02c985bc;
		bVar7 = this.popOpen;
		pTVar31 = pWVar29.label;
		pWVar29.on = (bool)(bVar7 ^ 1);
		if ((pWVar6._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar31,bVar7 == false,method_09);
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(this.creditsAmount,this.popOpen == false, method_09);
		ppSVar21 = &"";
		if ((this.view == 2) && (ppSVar21 = &"PURCHASES GO THROUGH THE META STORE", this.popOpen != false)) {
			ppSVar21 = &"";
		}
		if (this.footer == null) goto LAB_02c985bc;
		method_10 = 0x1;
		TMPro_TMP_Text.SetText(this.footer,*ppSVar21,true);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutPopup(this,method_04);
		uVar32 = this.hovered;
		pMVar18 = (ulong)uVar32;
		if ((-1 < (int)uVar32) && (pWVar29 = Wardraft_CargoPlane_ArsenalMirrorPanel.Find(this,uVar32,method_10), pMVar18 = extraout_x1, pWVar29 == null)) {
			this.hovered = -1;
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,pMVar18);
		this.shownScroll = this.scroll;
		pUVar13 = this.scrollRoot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar7 = UnityEngine_Object.op_Inequality(pUVar13,null);
		pMVar18 = extraout_x1_00;
		if (bVar7) {
			if (this.scrollRoot == null) goto LAB_02ca0bcc;
			auVar3._4_8_ = 0;
			auVar3._0_4_ = this.scroll;
			UnityEngine_Transform.set_localPosition(this.scrollRoot,(UnityEngine_Vector3_o)(auVar3 << 0x20));
			pMVar18 = extraout_x1_01;
		}
		iVar9 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,pMVar18);
		fVar45 = (float)iVar9 * 0.215 + -0.43;
		if (fVar45 <= 0.0) {
			fVar45 = 0.0;
		}
		if (fVar45 <= 0.001) {
			bVar7 = false;
		}
		else {
			bVar7 = this.popOpen == false;
		}
		pWVar29 = this.barTrack;
		if (pWVar29 == null) goto LAB_02ca0bcc;
		pWVar25 = this.barThumb;
		if (pWVar29.on == bVar7) {
			if (pWVar25 == null) goto LAB_02ca0bcc;
			if (pWVar25.on != bVar7) goto LAB_02ca093c;
		}
		else {
			if (pWVar25 == null) goto LAB_02ca0bcc;
		LAB_02ca093c:
			pWVar25.on = bVar7;
			pWVar29.on = bVar7;
			Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,method_05);
		}
		if (bVar7 == false) {
			return;
		}
		if (this.barThumb != null) {
			iVar9 = this.barThumb.v;
			if (iVar9 < 0) {
				return;
			}
			if ((this.main != null) && (pSVar15 = this.main.pos, pSVar15 != null))
			{
				fVar35 = (0.43 / (fVar45 + 0.43)) * 0.43;
				if (fVar35 <= 0.04) {
					fVar35 = 0.04;
				}
				fVar36 = fVar35 * 0.5;
				fVar45 = (0.215 - fVar36) - (0.43 - fVar35) * (this.scroll / fVar45);
				value_00.y = fVar45 - fVar36;
				value_00.x = 0.395;
				value_00.z = -0.0015;
				System_Collections_Generic_List<Vector3>.set_Item(pSVar15,iVar9,value_00, Method_System_Collections_Generic_List<Vector3>_set_Item__);
				if ((this.main != null) && (pSVar15 = this.main.pos, pSVar15 != null)) {
					value_01.y = fVar45 - fVar36;
					value_01.x = 0.405;
					value_01.z = -0.0015;
					System_Collections_Generic_List<Vector3>.set_Item(pSVar15,iVar9 + 1,value_01, Method_System_Collections_Generic_List<Vector3>_set_Item__);
					if ((this.main != null) && (pSVar15 = this.main.pos, pSVar15 != null)) {
						value_02.y = fVar36 + fVar45;
						value_02.x = 0.405;
						value_02.z = -0.0015;
						System_Collections_Generic_List<Vector3>.set_Item(pSVar15,iVar9 + 2,value_02,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
						if ((this.main != null) && (pSVar15 = this.main.pos, pSVar15 != null)) {
							value_03.y = fVar36 + fVar45;
							value_03.x = 0.395;
							value_03.z = -0.0015;
							System_Collections_Generic_List<Vector3>.set_Item(pSVar15,iVar9 + 3,value_03,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
							if (this.barThumb != null) {
								fVar36 = this.barThumb.edge;
								uVar32 = 0;
								do {
									if ((this.main == null) || (pSVar16 = this.main.rect, pSVar16 == null)) goto LAB_02ca0bcc;
									value.y = fVar35;
									value.x = 0.01;
									lVar33 = (ulong)(uint)fVar36 << 0x20;
									value.z = (float)(int)lVar33;
									value.w = (float)(int)((ulong)lVar33 >> 0x20);
									System_Collections_Generic_List<Vector4>.set_Item(pSVar16,iVar9 + uVar32,value,  Method_System_Collections_Generic_List<Vector4>_set_Item__);
									if ((this.main == null) || (__this_01 = this.main.uv, __this_01 == null)) goto LAB_02ca0bcc;
									fVar44 = fVar35;
									if (uVar32 < 2) {
										fVar44 = 0.0;
									}
									fVar38 = 0.01;
									if (1 < uVar32 - 1) {
										fVar38 = 0.0;
									}
									value_05.y = fVar44;
									value_05.x = fVar38;
									System_Collections_Generic_List<Vector2>.set_Item(__this_01,iVar9 + uVar32,value_05,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
									uVar32 = uVar32 + 1;
								} while (uVar32 != 4);
								pWVar29 = this.barThumb;
								if (pWVar29 != null) {
									(pWVar29.pos).x = 0.4;
									(pWVar29.pos).y = fVar45;
									pWVar29 = this.barThumb;
									if (pWVar29 != null) {
										(pWVar29.size).x = 0.01;
										(pWVar29.size).y = fVar35;
										pWVar23 = this.main;
										if ((pWVar23 != null) && (pWVar23.mesh != null)) {
											UnityEngine_Mesh.SetVertices(pWVar23.mesh,pWVar23.pos);
											pWVar23 = this.main;
											if ((pWVar23 != null) && (pWVar23.mesh != null)) {
												UnityEngine_Mesh.SetUVs(pWVar23.mesh,0,pWVar23.uv);
												pWVar23 = this.main;
												if ((pWVar23 != null) && (pUVar17 = pWVar23.mesh, pUVar17 != null)) {
													pSVar16 = pWVar23.rect;
													uVar39 = FUN_0323519c(pSVar16, Method_UnityEngine_NoAllocHelpers_SafeLength<Vector4>__);
													pMVar18 = Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__;
													if (*(long *)(Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__ + 0x38) == 0) {
														func_0x02600a0c(&UnityEngine_Debug_TypeInfo,1,4,pSVar16,0,uVar39,0);
														func_0x02600a0c(&"The uv index is invalid. Must be in the range 0 to 7.");
														if (*(long *)(pMVar18 + 0x38) == 0) {
															func_0x025e3510(pMVar18);
														}
													}
													uVar11 = FUN_05448fc0(1,0);
													FUN_03224c80(pUVar17,uVar11,0,4,pSVar16,0,uVar39,0, *(undefined8 *)(*(long *)(pMVar18 + 0x38) + 8),unaff_d11, unaff_x30,unaff_d9,unaff_x26,unaff_x25,unaff_x24,unaff_x23, unaff_x22,unaff_x21,unaff_x20,unaff_x19);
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
		LAB_02ca0bcc:
		ThrowNullReferenceException();
	}

	private void HoverStep(ArsenalMirrorPanel.Batch b, float dt)
	{
		System_Collections_Generic_List_ArsenalMirrorPanel_El__o *__this_00;
		Il2CppObject *pIVar1;
		int index;
		float fVar2;
		float fVar3;
		float fVar4;

		if ((b != null) && (__this_00 = b.els, __this_00 != null)) {
			index = 0;
			do {
				if (__this_00._size <= index) {
					return;
				}
				pIVar1 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__);
				if (pIVar1 == null) break;
				if (*(char *)&pIVar1[1].monitor != '\0') {
					if (*(char *)((long)&pIVar1[1].monitor + 1) == '\0') {
						fVar2 = 0.0;
					}
					else {
						fVar2 = 1.0;
						if (*(int *)&pIVar1[1].klass != this.hovered) {
							fVar2 = 0.0;
						}
					}
					fVar4 = *(float *)((long)&pIVar1[4].klass + 4);
					if (fVar4 != fVar2) {
						fVar3 = dt * 9.0;
						if (fVar2 - fVar4 < 0.0) {
							fVar3 = -(dt * 9.0);
						}
						fVar3 = fVar4 + fVar3;
						if (ABS(fVar2 - fVar4) <= dt * 9.0) {
							fVar3 = fVar2;
						}
						*(float *)((long)&pIVar1[4].klass + 4) = fVar3;
					}
				}
				__this_00 = b.els;
				index = index + 1;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	private void Momentum(float dt)
	{
		long lVar1;
		float fVar2;
		undefined1 auVar3 [12];
		bool bVar4;
		int iVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		System_Collections_Generic_List_Vector3__o *pSVar8;
		System_Collections_Generic_List_Vector4__o *pSVar9;
		System_Collections_Generic_List_Vector2__o *__this_00;
		UnityEngine_Mesh_o *pUVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar11;
		MethodInfo *method_00;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar12;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar13;
		System_Boolean_array *pSVar14;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar15;
		UnityEngine_Transform_o *x;
		uint uVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector4_o value_03;
		UnityEngine_Vector2_o value_04;

		pSVar14 = this.dragging;
		uVar16 = (uint)pSVar14.Length;
		if (uVar16 == 0) {
		LAB_02ca47dc:
			ThrowIndexOutOfRangeException();
		}
		if (pSVar14[0] == false) {
			if (uVar16 < 2) goto LAB_02ca47dc;
			if (pSVar14[1] == false) {
				fVar19 = this.velocity;
				fVar18 = fVar19 + this.stickVel;
				if (0.0005 < ABS(fVar18)) {
					fVar20 = fVar18 * dt + this.scroll;
					iVar5 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method);
					fVar18 = (float)iVar5 * 0.215 + -0.43;
					if (fVar18 <= 0.0) {
						fVar18 = 0.0;
					}
					fVar19 = 0.0;
					if ((0.0 < fVar20) && (fVar19 = 0.0, fVar20 < fVar18)) {
						fVar19 = this.velocity;
					}
					if (fVar20 <= fVar18) {
						fVar18 = fVar20;
					}
					if (fVar20 < 0.0) {
						fVar18 = 0.0;
					}
					this.scroll = fVar18;
				}
				fVar18 = (float)func_0x05699b80(dt * -3.2);
				this.velocity = fVar18 * fVar19;
				if (ABS(fVar18 * fVar19) < 0.003) {
					this.velocity = 0.0;
				}
			}
		}
		fVar19 = this.stickVel;
		fVar20 = this.stickTarget;
		fVar18 = dt * 4.0;
		if (fVar20 - fVar19 < 0.0) {
			fVar18 = -(dt * 4.0);
		}
		fVar18 = fVar19 + fVar18;
		if (ABS(fVar20 - fVar19) <= dt * 4.0) {
			fVar18 = fVar20;
		}
		this.stickVel = fVar18;
		this.stickTarget = 0.0;
		if (this.scroll == this.shownScroll) {
			return;
		}
		this.shownScroll = this.scroll;
		x = this.scrollRoot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(x,null);
		pMVar11 = extraout_x1;
		if (bVar4) {
			if (this.scrollRoot == null) goto LAB_02ca0bcc;
			auVar3._4_8_ = 0;
			auVar3._0_4_ = this.scroll;
			UnityEngine_Transform.set_localPosition(this.scrollRoot,(UnityEngine_Vector3_o)(auVar3 << 0x20));
			pMVar11 = extraout_x1_00;
		}
		iVar5 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,pMVar11);
		fVar18 = (float)iVar5 * 0.215 + -0.43;
		if (fVar18 <= 0.0) {
			fVar18 = 0.0;
		}
		if (fVar18 <= 0.001) {
			bVar4 = false;
		}
		else {
			bVar4 = this.popOpen == false;
		}
		pWVar12 = this.barTrack;
		if (pWVar12 == null) goto LAB_02ca0bcc;
		pWVar15 = this.barThumb;
		if (pWVar12.on == bVar4) {
			if (pWVar15 == null) goto LAB_02ca0bcc;
			if (pWVar15.on != bVar4) goto LAB_02ca093c;
		}
		else {
			if (pWVar15 == null) goto LAB_02ca0bcc;
		LAB_02ca093c:
			pWVar15.on = bVar4;
			pWVar12.on = bVar4;
			Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,method_00);
		}
		if (bVar4 == false) {
			return;
		}
		if (this.barThumb != null) {
			iVar5 = this.barThumb.v;
			if (iVar5 < 0) {
				return;
			}
			if ((this.main != null) && (pSVar8 = this.main.pos, pSVar8 != null)) {
				fVar19 = (0.43 / (fVar18 + 0.43)) * 0.43;
				if (fVar19 <= 0.04) {
					fVar19 = 0.04;
				}
				fVar20 = fVar19 * 0.5;
				fVar18 = (0.215 - fVar20) - (0.43 - fVar19) * (this.scroll / fVar18);
				value.y = fVar18 - fVar20;
				value.x = 0.395;
				value.z = -0.0015;
				System_Collections_Generic_List<Vector3>.set_Item(pSVar8,iVar5,value, Method_System_Collections_Generic_List<Vector3>_set_Item__);
				if ((this.main != null) && (pSVar8 = this.main.pos, pSVar8 != null))
				{
					value_00.y = fVar18 - fVar20;
					value_00.x = 0.405;
					value_00.z = -0.0015;
					System_Collections_Generic_List<Vector3>.set_Item(pSVar8,iVar5 + 1,value_00, Method_System_Collections_Generic_List<Vector3>_set_Item__);
					if ((this.main != null) && (pSVar8 = this.main.pos, pSVar8 != null)) {
						value_01.y = fVar20 + fVar18;
						value_01.x = 0.405;
						value_01.z = -0.0015;
						System_Collections_Generic_List<Vector3>.set_Item(pSVar8,iVar5 + 2,value_01,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
						if ((this.main != null) && (pSVar8 = this.main.pos, pSVar8 != null)) {
							value_02.y = fVar20 + fVar18;
							value_02.x = 0.395;
							value_02.z = -0.0015;
							System_Collections_Generic_List<Vector3>.set_Item(pSVar8,iVar5 + 3,value_02,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
							if (this.barThumb != null) {
								fVar20 = this.barThumb.edge;
								uVar16 = 0;
								do {
									if ((this.main == null) || (pSVar9 = this.main.rect, pSVar9 == null)) goto LAB_02ca0bcc;
									value_03.y = fVar19;
									value_03.x = 0.01;
									lVar1 = (ulong)(uint)fVar20 << 0x20;
									value_03.z = (float)(int)lVar1;
									value_03.w = (float)(int)((ulong)lVar1 >> 0x20);
									System_Collections_Generic_List<Vector4>.set_Item(pSVar9,iVar5 + uVar16,value_03,  Method_System_Collections_Generic_List<Vector4>_set_Item__);
									if ((this.main == null) || (__this_00 = this.main.uv, __this_00 == null)) goto LAB_02ca0bcc;
									fVar2 = fVar19;
									if (uVar16 < 2) {
										fVar2 = 0.0;
									}
									fVar17 = 0.01;
									if (1 < uVar16 - 1) {
										fVar17 = 0.0;
									}
									value_04.y = fVar2;
									value_04.x = fVar17;
									System_Collections_Generic_List<Vector2>.set_Item(__this_00,iVar5 + uVar16,value_04,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
									uVar16 = uVar16 + 1;
								} while (uVar16 != 4);
								pWVar12 = this.barThumb;
								if (pWVar12 != null) {
									(pWVar12.pos).x = 0.4;
									(pWVar12.pos).y = fVar18;
									pWVar12 = this.barThumb;
									if (pWVar12 != null) {
										(pWVar12.size).x = 0.01;
										(pWVar12.size).y = fVar19;
										pWVar13 = this.main;
										if ((pWVar13 != null) && (pWVar13.mesh != null)) {
											UnityEngine_Mesh.SetVertices(pWVar13.mesh,pWVar13.pos);
											pWVar13 = this.main;
											if ((pWVar13 != null) && (pWVar13.mesh != null)) {
												UnityEngine_Mesh.SetUVs(pWVar13.mesh,0,pWVar13.uv);
												pWVar13 = this.main;
												if ((pWVar13 != null) && (pUVar10 = pWVar13.mesh, pUVar10 != null)) {
													pSVar9 = pWVar13.rect;
													uVar7 = FUN_0323519c(pSVar9, Method_UnityEngine_NoAllocHelpers_SafeLength<Vector4>__);
													pMVar11 = Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__;
													if (*(long *)(Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__ + 0x38) == 0) {
														func_0x02600a0c(&UnityEngine_Debug_TypeInfo,1,4,pSVar9,0,uVar7,0);
														func_0x02600a0c(&"The uv index is invalid. Must be in the range 0 to 7.");
														if (*(long *)(pMVar11 + 0x38) == 0) {
															func_0x025e3510(pMVar11);
														}
													}
													uVar6 = FUN_05448fc0(1,0);
													FUN_03224c80(pUVar10,uVar6,0,4,pSVar9,0,uVar7,0, *(undefined8 *)(*(long *)(pMVar11 + 0x38) + 8));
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
		LAB_02ca0bcc:
		ThrowNullReferenceException();
	}

	private void Apply(float unfold, float lineLen, float lineA = 1, float fade = 1)
	{
		int nameID;
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Object_o *pUVar3;
		UnityEngine_Material_o *pUVar4;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Color_o value_01;
		UnityEngine_Color_o value_02;
		UnityEngine_Color_o value_03;
		UnityEngine_Color_o value_04;
		UnityEngine_Color_o value_05;
		UnityEngine_Color_o value_06;
		UnityEngine_Matrix4x4_o UStack_e0;
		UnityEngine_Matrix4x4_o UStack_a0;

		pUVar2 = this.content;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			if (this.content == null) goto LAB_02c98d34;
			fVar5 = unfold;
			if (unfold <= 0.002) {
				fVar5 = 0.002;
			}
			UVar7 = UnityEngine_Transform.get_localScale(this.content);
			if (UVar7.x != fVar5) {
				if (this.content == null) goto LAB_02c98d34;
				UVar7.y = 1.0;
				UVar7.x = fVar5;
				UVar7.z = 1.0;
				UnityEngine_Transform.set_localScale(this.content,UVar7);
				if (this.content == null) goto LAB_02c98d34;
				value.x = (1.0 - fVar5) * (this.buttonLocal).x;
				value.y = 0.0;
				value.z = 0.0;
				UnityEngine_Transform.set_localPosition(this.content,value);
			}
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (this.content == null) goto LAB_02c98d34;
			nameID = Wardraft_CargoPlane_ArsenalMirrorPanel.ClipMatrixId;
			UnityEngine_Transform.get_worldToLocalMatrix(&UStack_a0,this.content);
			UStack_e0.m20 = UStack_a0.m20;
			UStack_e0.m30 = UStack_a0.m30;
			UStack_e0.m00 = UStack_a0.m00;
			UStack_e0.m10 = UStack_a0.m10;
			UStack_e0.m21 = UStack_a0.m21;
			UStack_e0.m31 = UStack_a0.m31;
			UStack_e0.m01 = UStack_a0.m01;
			UStack_e0.m11 = UStack_a0.m11;
			UStack_e0.m22 = UStack_a0.m22;
			UStack_e0.m32 = UStack_a0.m32;
			UStack_e0.m02 = UStack_a0.m02;
			UStack_e0.m12 = UStack_a0.m12;
			UStack_e0.m23 = UStack_a0.m23;
			UStack_e0.m33 = UStack_a0.m33;
			UStack_e0.m03 = UStack_a0.m03;
			UStack_e0.m13 = UStack_a0.m13;
			UnityEngine_Shader.SetGlobalMatrix(nameID,&UStack_e0);
			UnityEngine_Shader.SetGlobalVector(Wardraft_CargoPlane_ArsenalMirrorPanel.ClipYId, (UnityEngine_Color_o)ZEXT816(0x3e5c28f6be5c28f6));
			fVar5 = fade;
			if (1.0 < fade) {
				fVar5 = 1.0;
			}
			fVar6 = unfold * 1.4;
			if (unfold * 1.4 < 0.0) {
				fVar6 = 0.0;
			}
			fVar5 = fVar5 * 0.45 + 0.55;
			if (fade < 0.0) {
				fVar5 = 0.55;
			}
			if (this.mpb == null) goto LAB_02c98d34;
			UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
			if (this.mpb == null) goto LAB_02c98d34;
			UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb,Wardraft_CargoPlane_ArsenalMirrorPanel.AlphaId, fVar6 * fVar5);
			pUVar3 = this.contentR;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				if (this.contentR == null) goto LAB_02c98d34;
				UnityEngine_Renderer.SetPropertyBlock(this.contentR,this.mpb);
			}
			pUVar3 = this.listR;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				if (this.listR == null) goto LAB_02c98d34;
				UnityEngine_Renderer.SetPropertyBlock(this.listR,this.mpb);
			}
			pUVar3 = this.textMat;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar6 = fVar6 * fade;
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				pUVar4 = this.textMat;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar4 == null) goto LAB_02c98d34;
				value_01.a = fVar6;
				value_01.b = 1.0;
				value_01.r = 1.0;
				value_01.g = 1.0;
				UnityEngine_Material.SetColor(pUVar4,Wardraft_CargoPlane_ArsenalMirrorPanel.FaceColorId, value_01);
			}
			pUVar3 = this.listTextMat;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				pUVar4 = this.listTextMat;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar4 == null) goto LAB_02c98d34;
				value_02.a = fVar6;
				value_02.b = 1.0;
				value_02.r = 1.0;
				value_02.g = 1.0;
				UnityEngine_Material.SetColor(pUVar4,Wardraft_CargoPlane_ArsenalMirrorPanel.FaceColorId, value_02);
			}
			pUVar3 = this.thumbMat;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				pUVar4 = this.thumbMat;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar4 == null) goto LAB_02c98d34;
				value_03.a = fVar6;
				value_03.b = 1.0;
				value_03.r = 1.0;
				value_03.g = 1.0;
				UnityEngine_Material.SetColor(pUVar4,Wardraft_CargoPlane_ArsenalMirrorPanel.ColorId, value_03);
			}
			pUVar3 = this.popThumbMat;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				pUVar4 = this.popThumbMat;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar4 == null) goto LAB_02c98d34;
				value_04.a = fVar6;
				value_04.b = 1.0;
				value_04.r = 1.0;
				value_04.g = 1.0;
				UnityEngine_Material.SetColor(pUVar4,Wardraft_CargoPlane_ArsenalMirrorPanel.ColorId, value_04);
			}
			pUVar3 = this.coinMat;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				pUVar4 = this.coinMat;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar4 == null) goto LAB_02c98d34;
				value_05.a = fVar6;
				value_05.b = 1.0;
				value_05.r = 1.0;
				value_05.g = 1.0;
				UnityEngine_Material.SetColor(pUVar4,Wardraft_CargoPlane_ArsenalMirrorPanel.ColorId, value_05);
			}
			pUVar3 = this.coinListMat;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				pUVar4 = this.coinListMat;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar4 == null) goto LAB_02c98d34;
				value_06.a = fVar6;
				value_06.b = 1.0;
				value_06.r = 1.0;
				value_06.g = 1.0;
				UnityEngine_Material.SetColor(pUVar4,Wardraft_CargoPlane_ArsenalMirrorPanel.ColorId, value_06);
			}
		}
		pUVar2 = this.line;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (!bVar1) {
			return;
		}
		if (this.lineR != null) {
			bVar1 = UnityEngine_Renderer.get_enabled(this.lineR);
			if (0.001 < lineLen != bVar1) {
				if (this.lineR == null) goto LAB_02c98d34;
				UnityEngine_Renderer.set_enabled(this.lineR,0.001 < lineLen);
			}
			if (lineLen <= 0.001) {
				return;
			}
			if (this.line != null) {
				value_00.y = lineLen;
				value_00.x = 1.0;
				value_00.z = 1.0;
				UnityEngine_Transform.set_localScale(this.line,value_00);
				if (this.mpb != null) {
					UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
					__this_00 = this.mpb;
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (__this_00 != null) {
						UnityEngine_MaterialPropertyBlock.SetFloat(__this_00, Wardraft_CargoPlane_ArsenalMirrorPanel.AlphaId,lineA);
						if (this.mpb != null) {
							UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb, Wardraft_CargoPlane_ArsenalMirrorPanel.FlashId,0.6);
							if (this.mpb != null) {
								UnityEngine_MaterialPropertyBlock.SetFloat(this.mpb, Wardraft_CargoPlane_ArsenalMirrorPanel.BaseId,1.0);
								if (this.lineR != null) {
									UnityEngine_Renderer.SetPropertyBlock(this.lineR,this.mpb);
									return;
								}
							}
						}
					}
				}
			}
		}
		LAB_02c98d34:
		ThrowNullReferenceException();
	}

	public bool get_LaserVisible()
	{
		return this._Current_k__BackingField == 2;
	}

	public bool get_LaserSelfGated()
	{
		return true;
	}

	public void LaserHover(int button)
	{
		UnityEngine_AudioClip_o *c;

		if ((-1 < button) && (this.hovered != button)) {
			c = Wardraft_CargoPlane_HoloSfx.get_Tick();
			Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,c,0.12,method);
		}
		this.hovered = button;
		return;
	}

	public bool LaserIsBack(int button)
	{
		return button == 0x14 || button == 0x33;
	}

	public bool LaserButtonPoint(int button, out Vector3 world)
	{
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar1;
		UnityEngine_Transform_o *__this_00;
		float fVar2;
		float y;
		UnityEngine_Vector3_o UVar3;

		world.z = 0.0;
		world.x = 0.0;
		world.y = 0.0;
		pWVar1 = Wardraft_CargoPlane_ArsenalMirrorPanel.Find(this,button,world);
		if (pWVar1 != null) {
			y = (pWVar1.pos).y;
			if (999 < button) {
				fVar2 = y + this.scroll;
				y = -0.19500001;
				if ((-0.19500001 <= fVar2) && (y = fVar2, 0.19500001 < fVar2)) {
					y = 0.19500001;
				}
			}
			fVar2 = (pWVar1.pos).x;
			__this_00 = UnityEngine_Component.get_transform(this);
			UVar3 = UnityEngine_Transform.TransformPoint(__this_00,fVar2,y,-0.003);
			world.x = UVar3.x;
			world.y = UVar3.y;
			world.z = UVar3.z;
		}
		return pWVar1 != 0x0;
	}

	public bool LaserRaycast(Ray ray, out Vector3 point, out int button)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar3;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar4;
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
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o UVar16;

		point.z = 0.0;
		point.x = 0.0;
		point.y = 0.0;
		*button = -1;
		if (this._Current_k__BackingField != 2) {
			return false;
		}
		pUVar2 = UnityEngine_Component.get_transform(this);
		if (pUVar2 != null) {
			UVar15 = UnityEngine_Transform.get_forward(pUVar2);
			fVar10 = UVar15.z;
			fVar11 = UVar15.y;
			fVar13 = UVar15.x;
			pUVar2 = UnityEngine_Component.get_transform(this);
			if (pUVar2 != null) {
				UVar15 = UnityEngine_Transform.get_position(pUVar2);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar5 = SQRT(fVar10 * fVar10 + fVar13 * fVar13 + fVar11 * fVar11);
				if (fVar5 <= 1e-05) {
					pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar13 = (pUVar4.zeroVector).x;
					fVar11 = (pUVar4.zeroVector).y;
					fVar10 = (pUVar4.zeroVector).z;
				}
				else {
					fVar13 = fVar13 / fVar5;
					fVar11 = fVar11 / fVar5;
					fVar10 = fVar10 / fVar5;
				}
				fVar12 = (ray.m_Origin).z;
				fVar14 = (ray.m_Origin).x;
				fVar9 = (ray.m_Origin).y;
				fVar5 = fVar10 * (ray.m_Direction).z + fVar13 * (ray.m_Direction).x + fVar11 * (ray.m_Direction).y;
				fVar7 = ABS(fVar5);
				if (fVar7 <= 0.0) {
					fVar7 = 0.0;
				}
				fVar8 = UnityEngine_Mathf.Epsilon * 8.0;
				fVar6 = fVar7 * 1e-06;
				if (fVar7 * 1e-06 <= fVar8) {
					fVar6 = fVar8;
				}
				if ((ABS(0.0 - fVar5) < fVar6) || (fVar5 = ((UVar15.z * fVar10 + UVar15.x * fVar13 + UVar15.y * fVar11) - (fVar10 * fVar12 + fVar13 * fVar14 + fVar11 * fVar9)) / fVar5, fVar5 <= 0.0)) {
					bVar1 = false;
				}
				else {
					UVar15 = UnityEngine_Ray.GetPoint(ray,fVar5);
					pUVar2 = UnityEngine_Component.get_transform(this);
					if (pUVar2 == null) goto LAB_02ca4ea8;
					UVar16 = UnityEngine_Transform.InverseTransformPoint(pUVar2,UVar15);
					bVar1 = false;
					if ((ABS(UVar16.x) <= 0.44) && (ABS(UVar16.y) <= 0.47)) {
						point.x = UVar15.x;
						point.y = UVar15.y;
						point.z = UVar15.z;
						pWVar3 = Wardraft_CargoPlane_ArsenalMirrorPanel.Hit(this,UVar16.x,UVar16.y,method_00);
						if (pWVar3 != null) {
							*button = pWVar3.id;
						}
						bVar1 = true;
					}
				}
				return bVar1;
			}
		}
		LAB_02ca4ea8:
		ThrowNullReferenceException();
	}

	public void LaserPress(int button)
	{
		uint uVar1;
		uint uVar2;
		int iVar3;
		ushort uVar4;
		float fVar5;
		undefined1 auVar6 [12];
		undefined1 auVar7 [12];
		ulonglong uVar8;
		Wardraft_CargoPlane_ArsenalMirrorPanel_c *pWVar9;
		bool bVar10;
		bool bVar11;
		int iVar12;
		uint uVar13;
		int iVar14;
		undefined4 uVar15;
		Il2CppObject *pIVar16;
		undefined8 uVar17;
		Wardraft_Arsenal_PurchaseErrors_c *method_00;
		Wardraft_Arsenal_Economy_c *pWVar18;
		Wardraft_Arsenal_IConsumableStore_o *pWVar19;
		System_Action_T1__T2__T3__T4__o *__this_00;
		VirtualInvokeData *pVVar20;
		UnityEngine_Transform_o *pUVar21;
		UnityEngine_RectTransform_o *__this_01;
		UnityEngine_Object_o *pUVar22;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar23;
		System_Collections_Generic_List_Vector3__o *pSVar24;
		System_Collections_Generic_List_Vector4__o *pSVar25;
		System_Collections_Generic_List_Vector2__o *__this_02;
		UnityEngine_Mesh_o *pUVar26;
		Wardraft_Arsenal_ArsenalCatalog_o *__this_03;
		Wardraft_CargoPlane_ArsenalMirrorPanel___c__DisplayClass269_0_o *__this_04;
		System_Predicate_Achievements_Def__o *__this_05;
		UnityEngine_AudioClip_o *pUVar27;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar28;
		System_Action_T1__T2__o *__this_06;
		Wardraft_CargoPlane_MirrorSkinPreview_Copy_o *value;
		undefined8 uVar29;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *pMVar30;
		MethodInfo *extraout_x1;
		MethodInfo *method_06;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *method_09;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_10;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_11;
		Wardraft_Arsenal_ArsenalItemDefinition_o *extraout_x1_06;
		MethodInfo *method_12;
		MethodInfo *method_13;
		System_String_o *method_14;
		MethodInfo *pMVar31;
		undefined8 uVar32;
		code *UNRECOVERED_JUMPTABLE;
		MethodInfo *in_x5;
		void *pvVar33;
		Wardraft_Arsenal_DraftsStore_StaticFields *pWVar34;
		Wardraft_Arsenal_IConsumableStore_c *pWVar35;
		System_String_array *pSVar36;
		System_String_o **ppSVar37;
		Wardraft_CargoPlane_ArsenalMirrorPanel_StaticFields *pWVar38;
		Wardraft_Arsenal_ArsenalItemDefinition_o **ppWVar39;
		System_Collections_Generic_List_ArsenalItemDefinition__o *__this_07;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar40;
		System_Int32_array *pSVar41;
		System_String_o **ppSVar42;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar43;
		System_Boolean_array *pSVar44;
		int *piVar45;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar46;
		Il2CppObject *pIVar47;
		Wardraft_CargoPlane_MirrorSkinPreview_o *pWVar48;
		Il2CppClass *pIVar49;
		void **ppvVar50;
		TMPro_TextMeshPro_o *pTVar51;
		UnityEngine_GameObject_o **ppUVar52;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar53;
		System_String_o *pSVar54;
		Wardraft_Arsenal_Achievements_Def_array *pWVar55;
		System_Single_array *pSVar56;
		ulong uVar57;
		int iVar58;
		UnityEngine_Object_o *y;
		long lVar59;
		uint uVar60;
		float fVar61;
		float fVar62;
		undefined4 uVar63;
		float fVar64;
		float fVar65;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o value_03;
		UnityEngine_Vector4_o value_04;
		UnityEngine_Vector2_o value_05;
		UnityEngine_Vector2_o value_06;

		pWVar28 = Wardraft_CargoPlane_ArsenalMirrorPanel.Find(this,button,method);
		if (pWVar28 == null) {
			return;
		}
		fVar62 = UnityEngine_Time.get_unscaledTime();
		pWVar28.flashAt = fVar62;
		if (999 < button) {
			uVar57 = 0;
			iVar12 = -1;
			bVar11 = true;
			do {
				bVar10 = bVar11;
				pSVar44 = this.held;
				if (pSVar44 == null) {
		LAB_02ca5264:
					ThrowNullReferenceException();
				}
				if ((uint)pSVar44.Length <= uVar57) {
		LAB_02ca5268:
					ThrowIndexOutOfRangeException();
				}
				iVar58 = iVar12;
				if (pSVar44[uVar57] != false) {
					pSVar41 = this.heldSince;
					if (pSVar41 == null) goto LAB_02ca5264;
					if ((uint)pSVar41.Length <= uVar57) goto LAB_02ca5268;
					iVar3 = pSVar41[uVar57];
					iVar14 = UnityEngine_Time.get_frameCount();
					iVar58 = (int)uVar57;
					if (iVar3 != iVar14) {
						iVar58 = iVar12;
					}
				}
				uVar57 = 1;
				iVar12 = iVar58;
				bVar11 = false;
			} while (bVar10);
			if (-1 < iVar58) {
				this.pendingTile = button;
				this.pendingHand = iVar58;
				return;
			}
		}
		if (this.popOpen == false) {
			if ((uint)button < 3) goto LAB_02ca5434;
			if (0x3b < button) {
				if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar55 = Wardraft_Arsenal_Achievements.All;
				if (pWVar55 == null) {
		LAB_02ca5770:
					ThrowNullReferenceException();
				}
				if (button < *(int *)(pWVar55 + 0x18) + 0x3c) {
					if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar55 = Wardraft_Arsenal_Achievements.All;
						if (pWVar55 == null) goto LAB_02ca5770;
					}
					pSVar54 = *(System_String_o **)(pWVar55 + (ulong)(button - 0x3cU) * 0x28 + 0x20);
					__this_03 = Wardraft_Arsenal_ArsenalCatalog.Get();
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar11 = UnityEngine_Object.op_Inequality(__this_03,null);
					pWVar53 = 0x0;
					if (bVar11) {
						pWVar53 = Wardraft_Arsenal_ArsenalCatalog.Find(__this_03,pSVar54);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method = 0x0;
					bVar11 = UnityEngine_Object.op_Equality(pWVar53,null);
					if (bVar11) {
						return;
					}
					if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = Wardraft_Arsenal_Achievements.Complete(pSVar54);
					if (!bVar11) {
						return;
					}
					if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = Wardraft_Arsenal_Achievements.IsClaimed(pSVar54);
					if (bVar11) {
						return;
					}
					this.popItem = pWVar53;
					func_0x026009b8(&this.popItem,pWVar53);
					this.popOpen = true;
					this.popBusy = false;
					this.popClaim = true;
					Wardraft_CargoPlane_ArsenalMirrorPanel.ResetDrags(this,method_08);
					this.velocity = 0.0;
					pUVar27 = Wardraft_CargoPlane_HoloSfx.get_Tick();
					Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar27,0.45,method);
				}
				else {
					if (button < 1000) {
						return;
					}
					if (this.tiles == null) goto LAB_02ca5770;
					if (this.tiles._size + 1000 <= button) {
						return;
					}
					pWVar53 = Wardraft_CargoPlane_ArsenalMirrorPanel.TileItem(this,button + -1000,method);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					method = 0x0;
					bVar11 = UnityEngine_Object.op_Equality(pWVar53,null);
					if (bVar11) {
						return;
					}
					if (this.view == 1) {
						this.selected = pWVar53;
						func_0x026009b8(&this.selected,pWVar53);
						this.wantGetDrafts = false;
						if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar11 = Wardraft_Cosmetics_CosmeticPreview.TryOn(pWVar53);
						if ((!bVar11) && (bVar11 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(pWVar53), bVar11)) {
							pWVar48 = this.skinPreview;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							method = 0x0;
							bVar11 = UnityEngine_Object.op_Inequality(pWVar48,null);
							if (bVar11) {
								if (this.skinPreview == null) goto LAB_02ca5770;
								method = 0x0;
								Wardraft_CargoPlane_MirrorSkinPreview.Show(this.skinPreview,pWVar53);
							}
						}
						pUVar27 = Wardraft_CargoPlane_HoloSfx.get_Tick();
						goto LAB_02ca5678;
					}
					if (this.view != 0) {
						if (0 < Wardraft_Arsenal_DraftsStore._Busy_k__BackingField) {
							return;
						}
						goto LAB_02ca56c0;
					}
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar12 = Wardraft_Arsenal_ArsenalStore.Toggle(pWVar53);
					if (iVar12 == 0) {
						pUVar27 = Wardraft_CargoPlane_HoloSfx.get_Confirm();
					}
					else {
						pUVar27 = Wardraft_CargoPlane_HoloSfx.get_Deny();
					}
					Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar27,0.4,method);
					if (pWVar53 == null) goto LAB_02ca5770;
					iVar12 = pWVar53.category;
					if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Cosmetics_CosmeticPreview.Forget(iVar12);
					bVar11 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(pWVar53);
					if (bVar11) {
						pWVar48 = this.skinPreview;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method = 0x0;
						bVar11 = UnityEngine_Object.op_Inequality(pWVar48,null);
						if (bVar11) {
							if (this.skinPreview == null) goto LAB_02ca5770;
							method = 0x0;
							Wardraft_CargoPlane_MirrorSkinPreview.Show(this.skinPreview,pWVar53);
						}
					}
				}
		code_r0x02c97c74:
				pWVar46 = this.tabs;
				if (pWVar46 == null) goto LAB_02c985bc;
				uVar8 = pWVar46.Length;
				uVar57 = 0;
				do {
					if ((uint)uVar8 <= uVar57) goto LAB_02c985c0;
					pWVar28 = pWVar46[uVar57];
					if (pWVar28 == null) goto LAB_02c985bc;
					uVar13 = this.view;
					bVar11 = uVar57 == uVar13;
					fVar64 = *(float *)(&UNK_01156600 /* constant table: float[] {0.05, 0.16, 0.05, 0.25} or int[] {1028443341, 1042536202, 1028443341, 1048576000} */ + (ulong)bVar11 * 4);
					uVar57 = uVar57 + 1;
					fVar62 = 1.25;
					if (!bVar11) {
						fVar62 = 0.6;
					}
					pWVar28.selected = bVar11;
					pWVar28.fill = fVar64;
					pWVar28.edge = fVar62;
				} while (uVar57 != 3);
				lVar59 = 4;
				do {
					uVar60 = (int)lVar59 - 4;
					bVar11 = uVar13 == 0;
					if (uVar13 == 1) {
						if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar36 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
						if (pSVar36 == null) goto LAB_02c985bc;
						bVar11 = (int)uVar60 < (int)pSVar36.Length;
					}
					pWVar46 = this.subs;
					if (pWVar46 == null) goto LAB_02c985bc;
					if ((uint)pWVar46.Length <= uVar60) goto LAB_02c985c0;
					pWVar28 = pWVar46[lVar59 + -4];
					if (pWVar28 == null) goto LAB_02c985bc;
					pWVar28.on = bVar11;
					if (bVar11 == false) {
						bVar10 = false;
					}
					else {
						bVar10 = uVar60 == this.sub;
					}
					fVar64 = *(float *)(&UNK_011579b0 /* constant table: float[] {0.18, 0.04, 0.22, 1.4} or int[] {1043878380, 1025758986, 1046562734, 1068708659} */ + (ulong)!bVar10 * 4);
					fVar62 = 0.5;
					if (bVar10) {
						fVar62 = 1.2;
					}
					pWVar28.selected = bVar10;
					pTVar51 = pWVar28.label;
					pWVar28.fill = fVar64;
					pWVar28.edge = fVar62;
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar51,bVar11,method);
					if (bVar11 != false) {
						pWVar46 = this.subs;
						if (pWVar46 == null) goto LAB_02c985bc;
						if ((uint)pWVar46.Length <= uVar60) goto LAB_02c985c0;
						if (pWVar46[lVar59 + -4] == null) goto LAB_02c985bc;
						pTVar51 = pWVar46[lVar59 + -4].label;
						if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (uVar13 == 1) {
							pSVar36 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
						}
						else {
							pSVar36 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
						}
						if (pSVar36 == null) goto LAB_02c985bc;
						if ((uint)pSVar36.Length <= uVar60) goto LAB_02c985c0;
						if (pTVar51 == null) goto LAB_02c985bc;
						method = 0x1;
						TMPro_TMP_Text.SetText(pTVar51,pSVar36[lVar59 + -4],true);
					}
					lVar59 = lVar59 + 1;
				} while ((int)lVar59 != 10);
				if (this.view == 1) {
					pTVar51 = this.title;
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar36 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
					if (pSVar36 == null) goto LAB_02c985bc;
					uVar60 = (uint)pSVar36.Length;
					uVar2 = this.sub;
					uVar13 = uVar60 - 1;
					if ((int)uVar2 <= (int)uVar13) {
						uVar13 = uVar2;
					}
					uVar1 = 0;
					if (-1 < (int)uVar2) {
						uVar1 = uVar13;
					}
					if (uVar60 <= uVar1) {
		LAB_02c985c0:
						ThrowIndexOutOfRangeException();
					}
					ppSVar37 = pSVar36.m_Items + (long)(int)uVar1 + -4;
					ppSVar42 = &"STORE  -  ";
		LAB_02c97fe8:
					pSVar54 = System_String.Concat(*ppSVar42,ppSVar37[4]);
				}
				else {
					if (this.view == 0) {
						pTVar51 = this.title;
						if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar36 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
						if (pSVar36 == null) goto LAB_02c985bc;
						if ((uint)pSVar36.Length <= (uint)this.sub) goto LAB_02c985c0;
						ppSVar37 = pSVar36.m_Items + (long)this.sub + -4;
						ppSVar42 = &"LOCKER  -  ";
						goto LAB_02c97fe8;
					}
					pTVar51 = this.title;
					pSVar54 = "DRAFTS";
				}
				if (pTVar51 == null) goto LAB_02c985bc;
				method_14 = 0x1;
				TMPro_TMP_Text.SetText(pTVar51,pSVar54,true);
				Wardraft_CargoPlane_ArsenalMirrorPanel.Fill(this,method_01);
				Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutTiles(this,method_02);
				Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutBadges(this,method_03);
				fVar64 = this.scroll;
				iVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_04);
				fVar62 = (float)iVar12 * 0.215 + -0.43;
				if (fVar62 <= 0.0) {
					fVar62 = 0.0;
				}
				if (fVar64 <= fVar62) {
					fVar62 = fVar64;
				}
				if (fVar64 < 0.0) {
					fVar62 = 0.0;
				}
				this.scroll = fVar62;
				if ((this.status == null) || (fVar62 = UnityEngine_Time.get_unscaledTime(), this.statusUntil <= fVar62)) {
					if (this.shown == null) goto LAB_02c985bc;
					if (this.shown._size == 0) {
						if (this.view == 0) {
							ppSVar37 = &"NOTHING HERE YET";
						}
						else if (this.view == 1) {
							if (this.sub == 5) goto LAB_02c980bc;
							ppSVar37 = &"COMING SOON";
						}
						else {
							ppSVar37 = &"OPENING SOON";
						}
						goto LAB_02c98100;
					}
		LAB_02c980bc:
					pTVar51 = this.message;
		LAB_02c98194:
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar51,false,method_14);
				}
				else {
					ppSVar37 = &this.status;
		LAB_02c98100:
					pSVar54 = *ppSVar37;
					pTVar51 = this.message;
					if (pSVar54 == null) goto LAB_02c98194;
					bVar11 = this.popOpen;
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar51,bVar11 != true,method_14);
					if (this.message == null) goto LAB_02c985bc;
					method_14 = 0x1;
					TMPro_TMP_Text.SetText(this.message,pSVar54,true);
					if (this.message == null) goto LAB_02c985bc;
					pUVar21 = TMPro_TextMeshPro.get_transform(this.message);
					if (this.shown == null) goto LAB_02c985bc;
					bVar11 = this.view != 1;
					if (this.shown._size == 0) {
						if (bVar11) {
							uVar63 = 0x3ca3d70a;
						}
						else {
							uVar63 = *(undefined4 *)(&UNK_01156ec8 /* constant table: float[] {0.02, -0.229, -0.18, 0.18} or int[] {1017370378, -1100316934, -1103605268, 1043878380} */ + (ulong)(this.sub == 5) * 4);
						}
					}
					else if ((bVar11) || (this.sub != 5)) {
						uVar63 = 0xbe71a9fc;
					}
					else {
						uVar63 = 0xbe6a7efa;
					}
					if (pUVar21 == null) goto LAB_02c985bc;
					auVar7._4_4_ = 0xbb83126f;
					auVar7._0_4_ = uVar63;
					auVar7._8_4_ = 0;
					UnityEngine_Transform.set_localPosition(pUVar21,(UnityEngine_Vector3_o)(auVar7 << 0x20));
					if (this.shown == null) goto LAB_02c985bc;
					if (this.shown._size == 0) {
						if (this.view == 1) {
							bVar11 = this.sub == 5;
						}
						else {
							bVar11 = false;
						}
						bVar11 = (bool)(bVar11 ^ 1);
					}
					else {
						bVar11 = false;
					}
					if (this.message == null) goto LAB_02c985bc;
					__this_01 = TMPro_TMP_Text.get_rectTransform(this.message);
					if (__this_01 == null) goto LAB_02c985bc;
					fVar62 = *(float *)(&UNK_01156aa8 /* constant table: float[] {0.05, 0.03, -0.6, 0.56} or int[] {1028443341, 1022739087, -1088841318, 1057971241} */ + (ulong)!bVar11 * 4);
					value_05.y = fVar62;
					value_05.x = 0.78;
					UnityEngine_RectTransform.set_sizeDelta(__this_01,value_05);
					if (this.message == null) goto LAB_02c985bc;
					TMPro_TMP_Text.set_fontSizeMax(this.message,fVar62 * 7.2);
				}
				pSVar54 = "GET DRAFTS";
				if (this.wantGetDrafts == false) {
					if (this.view == 1) {
						pWVar53 = this.selected;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_14 = 0x0;
						bVar11 = UnityEngine_Object.op_Inequality(pWVar53,null);
						if ((bVar11) && ((this.view != 1 || (this.sub != 5)))) {
							if (this.selected == null) goto LAB_02c985bc;
							pSVar54 = this.selected.id;
							if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar11 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar54);
							pWVar53 = this.selected;
							if (bVar11) {
								if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar11 = Wardraft_Arsenal_ArsenalStore.IsEquipped(pWVar53);
								ppSVar37 = &"EQUIPPED";
								if (!bVar11) {
									ppSVar37 = &"EQUIP";
								}
								pSVar54 = *ppSVar37;
								goto LAB_02c982a0;
							}
							if (pWVar53 == null) goto LAB_02c985bc;
							pSVar54 = Wardraft_Arsenal_Wallet.Format((long)pWVar53.price);
							method_14 = " DRAFTS";
							pSVar54 = System_String.Concat("BUY  ",pSVar54," DRAFTS");
							bVar11 = true;
							goto LAB_02c982a4;
						}
					}
					pWVar28 = this.actionEl;
					bVar11 = false;
		LAB_02c9834c:
					if (pWVar28 == null) goto LAB_02c985bc;
					pWVar28.on = false;
				}
				else {
		LAB_02c982a0:
					bVar11 = false;
		LAB_02c982a4:
					pWVar28 = this.actionEl;
					if (pSVar54 == null) goto LAB_02c9834c;
					if (((pWVar28 == null) || (pWVar28.on = (bool)(this.popOpen ^ 1), pWVar28 == null)) || (pWVar28.label == null)) goto LAB_02c985bc;
					method_14 = 0x1;
					TMPro_TMP_Text.SetText(pWVar28.label,pSVar54,true);
					pWVar28 = this.actionEl;
					if (pWVar28 == null) goto LAB_02c985bc;
				}
				pTVar51 = pWVar28.label;
				bVar10 = pWVar28.on;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar51,bVar10 != false,method_14);
				pWVar28 = this.actionEl;
				if (pWVar28 == null) {
		LAB_02c985bc:
					ThrowNullReferenceException();
				}
				bVar10 = this.wantGetDrafts;
				pWVar28.tinted = bVar11;
				iVar12 = 10;
				if (bVar10 != false || bVar11) {
					iVar12 = 5;
				}
				pWVar28.cell = iVar12;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar9 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo;
				pWVar38 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields;
				fVar62 = (pWVar38.Green).a;
				fVar64 = (pWVar38.Green).r;
				fVar65 = (pWVar38.Green).g;
				(pWVar28.tint).b = (pWVar38.Green).b;
				(pWVar28.tint).a = fVar62;
				(pWVar28.tint).r = fVar64;
				(pWVar28.tint).g = fVar65;
				pWVar28 = this.actionEl;
				if (bVar11) {
					if ((pWVar28 == null) || (pWVar28.fill = 0.26, pWVar28 == null)) goto LAB_02c985bc;
					fVar62 = 1.3;
				}
				else {
					if (pWVar28 == null) goto LAB_02c985bc;
					uVar57 = (ulong)(this.wantGetDrafts == false);
					fVar62 = *(float *)(&UNK_01156c60 /* constant table: float[] {1.3, 0.6, 0.4, 0.55} or int[] {1067869798, 1058642330, 1053609165, 1057803469} */ + uVar57 * 4);
					pWVar28.fill = *(float *)(&UNK_01157b78 /* constant table: float[] {0.18, 0.08, 0.3, 1.5} or int[] {1043878380, 1034147594, 1050253722, 1069547520} */ + uVar57 * 4);
				}
				pWVar28.edge = fVar62;
				pWVar28 = this.creditsEl;
				if (pWVar28 == null) goto LAB_02c985bc;
				bVar11 = this.popOpen;
				pTVar51 = pWVar28.label;
				pWVar28.on = (bool)(bVar11 ^ 1);
				if ((pWVar9._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar51,bVar11 == false,method_14);
				Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(this.creditsAmount,this.popOpen == false, method_14);
				ppSVar37 = &"";
				if ((this.view == 2) && (ppSVar37 = &"PURCHASES GO THROUGH THE META STORE", this.popOpen != false)) {
					ppSVar37 = &"";
				}
				if (this.footer == null) goto LAB_02c985bc;
				pMVar31 = 0x1;
				TMPro_TMP_Text.SetText(this.footer,*ppSVar37,true);
				Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutPopup(this,method_05);
				uVar13 = this.hovered;
				pMVar30 = (ulong)uVar13;
				if ((-1 < (int)uVar13) && (pWVar28 = Wardraft_CargoPlane_ArsenalMirrorPanel.Find(this,uVar13,pMVar31), pMVar30 = extraout_x1, pWVar28 == null)) {
					this.hovered = -1;
				}
				Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,pMVar30);
				this.shownScroll = this.scroll;
				pUVar21 = this.scrollRoot;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar11 = UnityEngine_Object.op_Inequality(pUVar21,null);
				pMVar30 = extraout_x1_00;
				if (bVar11) {
					if (this.scrollRoot == null) goto LAB_02ca0bcc;
					auVar6._4_8_ = 0;
					auVar6._0_4_ = this.scroll;
					UnityEngine_Transform.set_localPosition(this.scrollRoot,(UnityEngine_Vector3_o)(auVar6 << 0x20));
					pMVar30 = extraout_x1_01;
				}
				iVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,pMVar30);
				fVar62 = (float)iVar12 * 0.215 + -0.43;
				if (fVar62 <= 0.0) {
					fVar62 = 0.0;
				}
				if (fVar62 <= 0.001) {
					bVar11 = false;
				}
				else {
					bVar11 = this.popOpen == false;
				}
				pWVar28 = this.barTrack;
				if (pWVar28 == null) goto LAB_02ca0bcc;
				pWVar43 = this.barThumb;
				if (pWVar28.on == bVar11) {
					if (pWVar43 == null) goto LAB_02ca0bcc;
					if (pWVar43.on != bVar11) goto LAB_02ca093c;
				}
				else {
					if (pWVar43 == null) goto LAB_02ca0bcc;
		LAB_02ca093c:
					pWVar43.on = bVar11;
					pWVar28.on = bVar11;
					Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,method_07);
				}
				if (bVar11 == false) {
					return;
				}
				if (this.barThumb != null) {
					iVar12 = this.barThumb.v;
					if (iVar12 < 0) {
						return;
					}
					if ((this.main != null) && (pSVar24 = this.main.pos, pSVar24 != null)) {
						fVar64 = (0.43 / (fVar62 + 0.43)) * 0.43;
						if (fVar64 <= 0.04) {
							fVar64 = 0.04;
						}
						fVar65 = fVar64 * 0.5;
						fVar62 = (0.215 - fVar65) - (0.43 - fVar64) * (this.scroll / fVar62);
						value_00.y = fVar62 - fVar65;
						value_00.x = 0.395;
						value_00.z = -0.0015;
						System_Collections_Generic_List<Vector3>.set_Item(pSVar24,iVar12,value_00,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
						if ((this.main != null) && (pSVar24 = this.main.pos, pSVar24 != null)) {
							value_01.y = fVar62 - fVar65;
							value_01.x = 0.405;
							value_01.z = -0.0015;
							System_Collections_Generic_List<Vector3>.set_Item(pSVar24,iVar12 + 1,value_01,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
							if ((this.main != null) && (pSVar24 = this.main.pos, pSVar24 != null)) {
								value_02.y = fVar65 + fVar62;
								value_02.x = 0.405;
								value_02.z = -0.0015;
								System_Collections_Generic_List<Vector3>.set_Item(pSVar24,iVar12 + 2,value_02,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
								if ((this.main != null) && (pSVar24 = this.main.pos, pSVar24 != null)) {
									value_03.y = fVar65 + fVar62;
									value_03.x = 0.395;
									value_03.z = -0.0015;
									System_Collections_Generic_List<Vector3>.set_Item(pSVar24,iVar12 + 3,value_03,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
									if (this.barThumb != null) {
										fVar65 = this.barThumb.edge;
										uVar13 = 0;
										do {
											if ((this.main == null) || (pSVar25 = this.main.rect, pSVar25 == null)) goto LAB_02ca0bcc;
											value_04.y = fVar64;
											value_04.x = 0.01;
											lVar59 = (ulong)(uint)fVar65 << 0x20;
											value_04.z = (float)(int)lVar59;
											value_04.w = (float)(int)((ulong)lVar59 >> 0x20);
											System_Collections_Generic_List<Vector4>.set_Item(pSVar25,iVar12 + uVar13,value_04,  Method_System_Collections_Generic_List<Vector4>_set_Item__);
											if ((this.main == null) || (__this_02 = this.main.uv, __this_02 == null)) goto LAB_02ca0bcc;
											fVar5 = fVar64;
											if (uVar13 < 2) {
												fVar5 = 0.0;
											}
											fVar61 = 0.01;
											if (1 < uVar13 - 1) {
												fVar61 = 0.0;
											}
											value_06.y = fVar5;
											value_06.x = fVar61;
											System_Collections_Generic_List<Vector2>.set_Item(__this_02,iVar12 + uVar13,value_06,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
											uVar13 = uVar13 + 1;
										} while (uVar13 != 4);
										pWVar28 = this.barThumb;
										if (pWVar28 != null) {
											(pWVar28.pos).x = 0.4;
											(pWVar28.pos).y = fVar62;
											pWVar28 = this.barThumb;
											if (pWVar28 != null) {
												(pWVar28.size).x = 0.01;
												(pWVar28.size).y = fVar64;
												pWVar40 = this.main;
												if ((pWVar40 != null) && (pWVar40.mesh != null)) {
													UnityEngine_Mesh.SetVertices(pWVar40.mesh,pWVar40.pos);
													pWVar40 = this.main;
													if ((pWVar40 != null) && (pWVar40.mesh != null)) {
														UnityEngine_Mesh.SetUVs(pWVar40.mesh,0,pWVar40.uv);
														pWVar40 = this.main;
														if ((pWVar40 != null) && (pUVar26 = pWVar40.mesh, pUVar26 != null)) {
															pSVar25 = pWVar40.rect;
															uVar63 = FUN_0323519c(pSVar25, Method_UnityEngine_NoAllocHelpers_SafeLength<Vector4>__);
															pMVar30 = Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__;
															if (*(long *)(Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__ + 0x38) == 0) {
																func_0x02600a0c(&UnityEngine_Debug_TypeInfo,1,4,pSVar25,0,uVar63,0);
																func_0x02600a0c(&"The uv index is invalid. Must be in the range 0 to 7.");
																if (*(long *)(pMVar30 + 0x38) == 0) {
																	func_0x025e3510(pMVar30);
																}
															}
															uVar15 = FUN_05448fc0(1,0);
															FUN_03224c80(pUVar26,uVar15,0,4,pSVar25,0,uVar63,0, *(undefined8 *)(*(long *)(pMVar30 + 0x38) + 8));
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
		LAB_02ca0bcc:
				ThrowNullReferenceException();
			}
			pMVar30 = (ulong)(button - 0x1eU);
			if (5 < button - 0x1eU) {
				if (button != 0x28) {
					return;
				}
				if (this.wantGetDrafts != false) goto LAB_02ca5428;
				if (this.view != 1) {
					return;
				}
				pWVar53 = this.selected;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method = 0x0;
				bVar11 = UnityEngine_Object.op_Inequality(pWVar53,null);
				if (!bVar11) {
					return;
				}
				if (this.selected == null) goto LAB_02ca5770;
				pSVar54 = this.selected.id;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar11 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar54);
				pWVar53 = this.selected;
				if (bVar11) {
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = Wardraft_Arsenal_ArsenalStore.IsEquipped(pWVar53);
					if (bVar11) {
						return;
					}
					pWVar53 = this.selected;
					pMVar30 = extraout_x1_02;
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar30 = extraout_x1_03;
					}
					Wardraft_CargoPlane_ArsenalMirrorPanel.EquipBought(pWVar53,pMVar30);
					pUVar27 = Wardraft_CargoPlane_HoloSfx.get_Confirm();
		LAB_02ca5678:
					fVar62 = 0.4;
					goto LAB_02ca5470;
				}
		LAB_02ca56c0:
				this.popItem = pWVar53;
				func_0x026009b8(&this.popItem);
				this.popOpen = true;
				this.popBusy = false;
				this.popClaim = false;
				Wardraft_CargoPlane_ArsenalMirrorPanel.ResetDrags(this,method_11);
				this.velocity = 0.0;
				pUVar27 = Wardraft_CargoPlane_HoloSfx.get_Tick();
				Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar27,0.45,method);
				goto code_r0x02c97c74;
			}
			button = (int)(this.view == 1);
		}
		else {
			if (button != 0x34) {
				if (button == 0x33) {
					this.popOpen = false;
					this.popItem = 0x0;
					func_0x026009b8(&this.popItem,0);
					this.popClaim = false;
					pUVar27 = Wardraft_CargoPlane_HoloSfx.get_Tick();
					fVar62 = 0.35;
		LAB_02ca5470:
					Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar27,fVar62,method);
				}
				else {
					if (button != 0x32) {
						return;
					}
					if (this.popClaim == false) {
						pIVar49 = this.popItem;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method = 0x0;
						bVar11 = UnityEngine_Object.op_Equality(pIVar49,null);
						if ((bVar11) || (this.popBusy != false)) {
							return;
						}
						this.popOpen = false;
						this.popBusy = true;
						this.popItem = 0x0;
						func_0x026009b8(&this.popItem,0);
						if ((pIVar49._1).byval_arg.bits == 6) {
							this.status = "OPENING THE STORE...";
							func_0x026009b8(&this.status);
							fVar62 = UnityEngine_Time.get_unscaledTime();
							this.statusUntil = fVar62 + 30.0;
							Wardraft_CargoPlane_ArsenalMirrorPanel.Layout(this,method_10);
							__this_06 =  func_0x02600c80(System_Action<DraftsStore_Outcome,_long>_TypeInfo);
							System_Action<Int32Enum,_long>.ctor(__this_06,this, (longlong) Method_Wardraft_CargoPlane_ArsenalMirrorPanel_<ConfirmPurchase>b__343_0__, 0x0);
							pIVar16 =  func_0x02600c80(Wardraft_Arsenal_DraftsStore_<>c__DisplayClass14_0_TypeInfo);
							System_Object.ctor(pIVar16);
							if (pIVar16 == null) {
		LAB_02c8d1dc:
								ThrowNullReferenceException();
							}
							pIVar47 = pIVar16 + 1;
							pIVar47.klass = pIVar49;
							func_0x026009b8(pIVar47,pIVar49);
							ppvVar50 = &pIVar16[1].monitor;
							*ppvVar50 = __this_06;
							func_0x026009b8(ppvVar50,__this_06);
							pIVar49 = pIVar47.klass;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar11 = UnityEngine_Object.op_Equality(pIVar49,null);
							if (!bVar11) {
								if (pIVar47.klass == null) goto LAB_02c8d1dc;
								bVar11 = System_String.IsNullOrEmpty(*(System_String_o **)&(pIVar47.klass._1).this_arg.bits);
								if (!bVar11) {
									method_00 = Wardraft_Arsenal_PurchaseErrors_TypeInfo;
									if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
										method_00 = func_0x02600b6c();
									}
									Wardraft_Arsenal_PurchaseErrors.Clear(method_00);
									pWVar18 = Wardraft_Arsenal_Economy_TypeInfo;
									if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
										pWVar18 = func_0x02600b6c();
									}
									bVar11 = Wardraft_Arsenal_Economy.get_Active(pWVar18);
									if (!bVar11) {
										pWVar18 = Wardraft_Arsenal_Economy_TypeInfo;
										if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
											pWVar18 = func_0x02600b6c();
										}
										bVar10 = Wardraft_Arsenal_Economy.get_ServerBacked(pWVar18);
										bVar11 = false;
										if (bVar10) {
											if (pIVar47.klass == null) goto LAB_02c8d1dc;
											pSVar54 = *(System_String_o **)&(pIVar47.klass._1).this_arg.bits;
											if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Arsenal_PurchaseErrors.Set("checkout",pSVar54,0,0,"the DRAFTS server is unreachable, try again in a minute",in_x5);
											pvVar33 = *ppvVar50;
											if (pvVar33 == (void *)0x0) {
												return;
											}
											UNRECOVERED_JUMPTABLE = *(code **)((long)pvVar33 + 0x18);
											uVar17 = *(undefined8 *)((long)pvVar33 + 0x40);
											uVar32 = *(undefined8 *)((long)pvVar33 + 0x28);
											uVar29 = 2;
											goto LAB_02c8cfec;
										}
									}
									pMVar30 = (ulong)bVar11;
									pWVar34 = Wardraft_Arsenal_DraftsStore_TypeInfo.static_fields;
									iVar12 = pWVar34._Busy_k__BackingField;
									if (cRam0000000005e0b631 == '\0') {
										pMVar30 = func_0x02600a0c(&Wardraft_Arsenal_DraftsStore_TypeInfo);
										cRam0000000005e0b631 = '\x01';
										pWVar34 = Wardraft_Arsenal_DraftsStore_TypeInfo.static_fields;
									}
									pWVar34._Busy_k__BackingField = iVar12 + 1;
									pWVar19 = Wardraft_Arsenal_DraftsStore.get_Current(pMVar30);
									if (pIVar47.klass != null) {
										uVar17 = *(undefined8 *)&(pIVar47.klass._1).this_arg.bits;
										__this_00 =  func_0x02600c80(System_Action<bool,_string,_bool,_string>_TypeInfo);
										System_Action<bool,_object,_bool,_object>.ctor(__this_00,pIVar16, (longlong) Method_Wardraft_Arsenal_DraftsStore_<>c__DisplayClass14_0_<Buy>b__0__, 0x0);
										if (pWVar19 != null) {
											pWVar35 = pWVar19.klass;
											uVar4._0_1_ = (pWVar35._2).rank;
											uVar4._1_1_ = (pWVar35._2).minimumAlignment;
											uVar57 = (ulong)uVar4;
											if (uVar57 != 0) {
												piVar45 = &((pWVar35._1).interfaceOffsets).offset;
												do {
													if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar45 + -2)).interfaceType == Wardraft_Arsenal_IConsumableStore_TypeInfo) {
														pVVar20 = pWVar35.vtable + *piVar45;
														goto LAB_02c8d1bc;
													}
													uVar57 = uVar57 - 1;
													piVar45 = piVar45 + 4;
												} while (uVar57 != 0);
											}
											pVVar20 = (VirtualInvokeData *) func_0x025e35b8(pWVar19,Wardraft_Arsenal_IConsumableStore_TypeInfo,0);
		LAB_02c8d1bc:
											(*pVVar20.methodPtr)(pWVar19,uVar17,__this_00,pVVar20.method);
											return;
										}
									}
									goto LAB_02c8d1dc;
								}
							}
							pvVar33 = *ppvVar50;
							if (pvVar33 == (void *)0x0) {
								return;
							}
							UNRECOVERED_JUMPTABLE = *(code **)((long)pvVar33 + 0x18);
							uVar17 = *(undefined8 *)((long)pvVar33 + 0x40);
							uVar32 = *(undefined8 *)((long)pvVar33 + 0x28);
							uVar29 = 3;
		LAB_02c8cfec:
							(*UNRECOVERED_JUMPTABLE)(uVar17,uVar29,0,uVar32);
							return;
						}
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar12 = Wardraft_Arsenal_ArsenalStore.Purchase(pIVar49);
						this.popBusy = false;
						if (iVar12 == 3) {
							pUVar27 = Wardraft_CargoPlane_HoloSfx.get_Tick();
							Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar27,0.3,method);
							this.status = "ALREADY IN YOUR LOCKER";
							func_0x026009b8(&this.status);
							fVar62 = UnityEngine_Time.get_unscaledTime();
							fVar64 = 2.6;
						}
						else if (iVar12 == 0) {
							if ((pIVar49._1).byval_arg.bits != 5) {
								pMVar30 = extraout_x1_04;
								if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar30 = extraout_x1_05;
								}
								Wardraft_CargoPlane_ArsenalMirrorPanel.EquipBought(pIVar49,pMVar30);
							}
							pUVar27 = Wardraft_CargoPlane_HoloSfx.get_Confirm();
							Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar27,0.5,method);
							method = 0x0;
							pSVar54 = System_String.Concat((pIVar49._1).byval_arg.data," IS IN YOUR LOCKER");
							this.status = pSVar54;
							func_0x026009b8(&this.status);
							fVar62 = UnityEngine_Time.get_unscaledTime();
							fVar64 = 3.0;
						}
						else {
							pUVar27 = Wardraft_CargoPlane_HoloSfx.get_Deny();
							Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar27,0.4,method);
							ppSVar37 = &"CONNECT TO THE INTERNET TO BUY";
							if (iVar12 != 7) {
								ppSVar37 = &"NOT AVAILABLE";
							}
							ppSVar42 = &"NOT ENOUGH DRAFTS";
							if (iVar12 != 4) {
								ppSVar42 = ppSVar37;
							}
							this.status = *ppSVar42;
							func_0x026009b8(&this.status);
							fVar62 = UnityEngine_Time.get_unscaledTime();
							fVar64 = 2.6;
							this.wantGetDrafts = iVar12 == 4;
						}
						this.statusUntil = fVar62 + fVar64;
					}
					else {
						__this_04 =  func_0x02600c80(Wardraft_CargoPlane_ArsenalMirrorPanel_<>c__DisplayClass269_0_TypeInfo);
						Wardraft_CargoPlane_ArsenalMirrorPanel_<>c__DisplayClass269_0.ctor(__this_04);
						if (__this_04 == null) {
		LAB_02ca3194:
							ThrowNullReferenceException();
						}
						ppWVar39 = &__this_04.it;
						*ppWVar39 = this.popItem;
						func_0x026009b8(ppWVar39);
						this.popOpen = false;
						this.popItem = 0x0;
						func_0x026009b8(&this.popItem,0);
						this.popClaim = false;
						pWVar53 = *ppWVar39;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method = 0x0;
						bVar11 = UnityEngine_Object.op_Inequality(pWVar53,null);
						if (bVar11) {
							if (*ppWVar39 == null) goto LAB_02ca3194;
							pSVar54 = (*ppWVar39).id;
							if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar11 = Wardraft_Arsenal_Achievements.Claim(pSVar54);
							if (bVar11) {
								if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar55 = Wardraft_Arsenal_Achievements.All;
								__this_05 =  func_0x02600c80(System_Predicate<Achievements_Def>_TypeInfo);
								System_Predicate<Achievements_Def>.ctor(__this_05,__this_04, (longlong) Method_Wardraft_CargoPlane_ArsenalMirrorPanel_<>c__DisplayClass269_0_<ConfirmClaim>b__0__,null);
								pMVar30 = Method_System_Array_FindIndex<Achievements_Def>__;
								uVar13 = System_Array.FindIndex<Achievements_Def>(pWVar55,__this_05,  Method_System_Array_FindIndex<Achievements_Def>__);
								if (-1 < (int)uVar13) {
									pSVar56 = this.badgePopAt;
									fVar62 = UnityEngine_Time.get_unscaledTime();
									if (pSVar56 == null) goto LAB_02ca3194;
									pSVar56[uVar13] = fVar62;
								}
								pUVar27 = Wardraft_CargoPlane_HoloSfx.get_Reward();
								Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar27,0.7,pMVar30);
								if (*ppWVar39 == null) goto LAB_02ca3194;
								method = 0x0;
								pSVar54 = System_String.Concat((*ppWVar39).displayName," BADGE IS IN YOUR LOCKER");
								this.status = pSVar54;
								func_0x026009b8(&this.status);
								fVar62 = UnityEngine_Time.get_unscaledTime();
								this.statusUntil = fVar62 + 3.0;
								goto code_r0x02c97c74;
							}
						}
						pUVar27 = Wardraft_CargoPlane_HoloSfx.get_Deny();
						Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar27,0.4,method);
					}
				}
				goto code_r0x02c97c74;
			}
			this.popOpen = false;
			this.popItem = 0x0;
			func_0x026009b8(&this.popItem,0);
		LAB_02ca5428:
			button = 2;
			this.wantGetDrafts = false;
		LAB_02ca5434:
			pMVar30 = 0x0;
		}
		pMVar31 = pMVar30;
		if ((this.view == button) && (this.sub == (int)pMVar30)) {
			return;
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.EndTryOn(this,true,pMVar31);
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.TryOnEnds = Wardraft_CargoPlane_ArsenalMirrorPanel.TryOnEnds + 1;
		this.view = button;
		this.sub = (int)pMVar30;
		this.scroll = 0.0;
		this.velocity = 0.0;
		fVar62 = UnityEngine_Time.get_unscaledTime();
		this.switchAt = fVar62;
		this.selected = 0x0;
		func_0x026009b8(&this.selected,0);
		if (button != 1) {
			this.wantGetDrafts = false;
		}
		pUVar27 = Wardraft_CargoPlane_HoloSfx.get_Tick();
		Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar27,0.35,pMVar31);
		Wardraft_CargoPlane_ArsenalMirrorPanel.Layout(this,method_09);
		pWVar48 = this.skinPreview;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar11 = UnityEngine_Object.op_Equality(pWVar48,null);
		if (bVar11) {
			return;
		}
		iVar12 = Wardraft_CargoPlane_ArsenalMirrorPanel.TabCategory(this,method_06);
		if (this.skinPreview == null) goto LAB_02c99818;
		bVar11 = Wardraft_CargoPlane_MirrorSkinPreview.get_Showing(this.skinPreview);
		if (bVar11) {
			if (this.skinPreview == null) goto LAB_02c99818;
			pWVar53 = this.skinPreview._Item_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar30 = 0x0;
			bVar11 = UnityEngine_Object.op_Equality(pWVar53,null);
			pWVar48 = this.skinPreview;
			if (bVar11) {
				if (pWVar48 == null) goto LAB_02c99818;
			}
			else {
				if ((pWVar48 == null) || (pWVar48._Item_k__BackingField == null)) goto LAB_02c99818;
				if (pWVar48._Item_k__BackingField.category == iVar12) goto LAB_02c99530;
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.Remember(this,pWVar48._Item_k__BackingField,pMVar30);
			if (this.skinPreview == null) goto LAB_02c99818;
			Wardraft_CargoPlane_MirrorSkinPreview.Hide(this.skinPreview);
		}
		LAB_02c99530:
		if (iVar12 == 4) {
			ppWVar39 = &this.lastGunSkin;
		LAB_02c9954c:
			pWVar53 = *ppWVar39;
		}
		else {
			if (iVar12 == 7) {
				ppWVar39 = &this.lastKnifeSkin;
				goto LAB_02c9954c;
			}
			pWVar53 = 0x0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar11 = UnityEngine_Object.op_Equality(pWVar53,null);
		if (bVar11) {
			if (iVar12 == 4) {
				pSVar54 = 0x0;
			}
			else {
				if (iVar12 != 7) goto LAB_02c997a0;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar54 = Wardraft_Arsenal_ArsenalStore.EquippedId(7);
			}
			__this_07 = this.shown;
			if (__this_07 != null) {
				iVar58 = 0;
				do {
					if (__this_07._size <= iVar58) {
		LAB_02c996c0:
						iVar58 = 0;
						goto LAB_02c996c4;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = UnityEngine_Object.op_Equality(pWVar53,null);
					__this_07 = this.shown;
					if (!bVar11) {
						if (__this_07 != null) goto LAB_02c996c0;
						break;
					}
					if (__this_07 == null) break;
					pUVar22 =  System_Collections_Generic_List<object>.get_Item(__this_07,iVar58,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar11 = UnityEngine_Object.op_Inequality(pUVar22,null);
					if (bVar11) {
						if ((this.shown == null) || (pIVar16 = System_Collections_Generic_List<object>.get_Item(this.shown,iVar58, Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar16 == null)) break;
						if (*(int *)&pIVar16[2].monitor == iVar12) {
							if ((this.shown == null) || (pIVar16 = System_Collections_Generic_List<object>.get_Item(this.shown, iVar58, Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar16 == null)) break;
							bVar11 = System_String.op_Equality(pIVar16[1].monitor,pSVar54);
							if (bVar11) {
								if (this.shown == null) break;
								pWVar53 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar58, Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
							}
						}
					}
					__this_07 = this.shown;
					iVar58 = iVar58 + 1;
					if (__this_07 == null) break;
				} while( true );
			}
		}
		else {
		LAB_02c997a0:
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar53,null);
			if (!bVar11) {
				return;
			}
			if (this.skinPreview != null) {
				bVar11 = Wardraft_CargoPlane_MirrorSkinPreview.get_Showing(this.skinPreview);
				if (bVar11) {
					return;
				}
				pWVar48 = this.skinPreview;
				if (pWVar48 != null) {
					pMVar30 = 0x0;
					pWVar23 = pWVar53;
					bVar11 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(pWVar53,pWVar23);
					if (!bVar11) {
						return;
					}
					Wardraft_CargoPlane_MirrorSkinPreview.EnsureLights(pWVar48,method_12);
					Wardraft_CargoPlane_MirrorSkinPreview.SetLights(pWVar48,true,pMVar30);
					if (pWVar53 != null) {
						ppSVar37 = &"Knife";
						if (pWVar53.category != 7) {
							ppSVar37 = &pWVar53.gunKey;
						}
						if (pWVar48.copies != null) {
							pSVar54 = *ppSVar37;
							pMVar30 = Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_TryGetValue__;
							System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pWVar48.copies, pSVar54,(Il2CppObject **)&stack0xffffffffffffffc8,  Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_TryGetValue__);
							value = Wardraft_CargoPlane_MirrorSkinPreview.Make(pWVar48,pSVar54,pWVar53.category == 7,pMVar30);
							if (value == null) {
								return;
							}
							if (pWVar48.copies != null) {
								System_Collections_Generic_Dictionary<object,_object>.set_Item(pWVar48.copies, pSVar54,value,  Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_set_Item__);
								pWVar48.shownCopy = value;
								func_0x026009b8();
								ppUVar52 = &pWVar48.shown;
								pUVar22 = *ppUVar52;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar11 = UnityEngine_Object.op_Inequality(pUVar22,null);
								if (bVar11) {
									if (value == null) goto LAB_02cb1a1c;
									pUVar22 = *ppUVar52;
									y = value.go;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar11 = UnityEngine_Object.op_Inequality(pUVar22,y);
									if (bVar11) {
										if (*ppUVar52 == null) goto LAB_02cb1a1c;
										UnityEngine_GameObject.SetActive(*ppUVar52,false);
									}
								}
								if (((value != null) && (value.skin != null)) && (Wardraft_Cosmetics_ItemSkin.SetSkin(value.skin,pWVar53.id), value != null)) {
									*ppUVar52 = value.go;
									func_0x026009b8(ppUVar52);
									if (*ppUVar52 != null) {
										bVar11 = UnityEngine_GameObject.get_activeSelf(*ppUVar52);
										if (!bVar11) {
											if (*ppUVar52 == null) goto LAB_02cb1a1c;
											UnityEngine_GameObject.SetActive(*ppUVar52,true);
											fVar62 = UnityEngine_Time.get_unscaledTime();
											pWVar48.shownAt = fVar62;
											pWVar48.angle = -35.0;
										}
										pWVar48._Item_k__BackingField = pWVar53;
										func_0x026009b8(&pWVar48._Item_k__BackingField,pWVar53);
										UnityEngine_Behaviour.set_enabled(pWVar48,true);
										Wardraft_CargoPlane_MirrorSkinPreview.Place(pWVar48,0.0,method_13);
										return;
									}
								}
							}
						}
					}
		LAB_02cb1a1c:
					ThrowNullReferenceException();
				}
			}
		}
		LAB_02c99818:
		ThrowNullReferenceException();
		while( true ) {
			pUVar22 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar58,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar11 = UnityEngine_Object.op_Inequality(pUVar22,null);
			if (bVar11) {
				if ((this.shown == null) || (pIVar16 = System_Collections_Generic_List<object>.get_Item(this.shown,iVar58,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar16 == null)) break;
				if (*(int *)&pIVar16[2].monitor == iVar12) {
					if (this.shown == null) break;
					pWVar23 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar58,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					bVar11 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(pWVar23);
					if (bVar11) {
						if (this.shown == null) break;
						pWVar53 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar58,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					}
				}
			}
			__this_07 = this.shown;
			iVar58 = iVar58 + 1;
			if (__this_07 == null) break;
		LAB_02c996c4:
			if (__this_07._size <= iVar58) goto LAB_02c997a0;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Equality(pWVar53,null);
			if (!bVar11) goto LAB_02c997a0;
			if (this.shown == null) break;
		}
		goto LAB_02c99818;
	}

	public void LaserScroll(int hand, Vector3 point, bool triggerHeld, float stickY, float dt)
	{
		uint button;
		int iVar1;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar2;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
		System_Boolean_array *pSVar3;
		bool *pbVar4;
		System_Single_array *pSVar5;
		System_Single_array *pSVar6;
		System_Int32_array *pSVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;

		method_01 = (ulong)triggerHeld;
		if (((uint)hand < 2) && (this._Current_k__BackingField == 2)) {
			pSVar7 = this.lastScrollFrame;
			iVar1 = UnityEngine_Time.get_frameCount();
			if (pSVar7 == null) goto LAB_02ca5c6c;
			if ((uint)pSVar7.Length <= (uint)hand) goto LAB_02ca5c70;
			pSVar7[(uint)hand] = iVar1;
			if (this.popOpen != false) {
				pSVar3 = this.held;
				if (pSVar3 != null) {
					if ((uint)hand < (uint)pSVar3.Length) {
						pSVar3[(uint)hand] = triggerHeld;
						pSVar3 = this.dragging;
						if (pSVar3 == null) goto LAB_02ca5c6c;
						if ((uint)hand < (uint)pSVar3.Length) {
							pSVar3[(uint)hand] = false;
							return;
						}
					}
					goto LAB_02ca5c70;
				}
		LAB_02ca5c6c:
				ThrowNullReferenceException();
			}
			__this_00 = UnityEngine_Component.get_transform(this);
			if (__this_00 == null) goto LAB_02ca5c6c;
			UVar12 = UnityEngine_Transform.InverseTransformPoint(__this_00,point);
			fVar9 = UVar12.y;
			pSVar3 = this.held;
			if (pSVar3 == null) goto LAB_02ca5c6c;
			if ((uint)pSVar3.Length <= (uint)hand) goto LAB_02ca5c70;
			pbVar4 = pSVar3.m_Items + (uint)hand;
			pMVar2 = method_00;
			if (triggerHeld) {
				if (*pbVar4 == false) {
					*pbVar4 = true;
					pSVar7 = this.heldSince;
					iVar1 = UnityEngine_Time.get_frameCount();
					if (pSVar7 == null) goto LAB_02ca5c6c;
					if ((uint)pSVar7.Length <= (uint)hand) goto LAB_02ca5c70;
					pSVar7[(uint)hand] = iVar1;
					pSVar5 = this.dragY;
					if (pSVar5 == null) goto LAB_02ca5c6c;
					if ((uint)pSVar5.Length <= (uint)hand) goto LAB_02ca5c70;
					pSVar5[(uint)hand] = fVar9;
					pSVar5 = this.dragScroll;
					if (pSVar5 == null) goto LAB_02ca5c6c;
					if ((uint)pSVar5.Length <= (uint)hand) goto LAB_02ca5c70;
					pSVar5[(uint)hand] = this.scroll;
					pSVar5 = this.lastY;
					if (pSVar5 == null) goto LAB_02ca5c6c;
					if ((uint)pSVar5.Length <= (uint)hand) goto LAB_02ca5c70;
					pSVar5[(uint)hand] = fVar9;
					pSVar5 = this.moved;
					if (pSVar5 == null) goto LAB_02ca5c6c;
					if ((uint)pSVar5.Length <= (uint)hand) goto LAB_02ca5c70;
					pSVar5[(uint)hand] = 0.0;
					this.velocity = 0.0;
					pMVar2 = extraout_x1_00;
				}
				else {
					pSVar5 = this.moved;
					if (pSVar5 == null) goto LAB_02ca5c6c;
					if ((uint)pSVar5.Length <= (uint)hand) goto LAB_02ca5c70;
					fVar8 = pSVar5[(uint)hand];
					pSVar6 = this.dragY;
					if (pSVar6 == null) goto LAB_02ca5c6c;
					if ((uint)pSVar6.Length <= (uint)hand) goto LAB_02ca5c70;
					fVar10 = ABS(fVar9 - pSVar6[(uint)hand]);
					if (fVar8 <= fVar10) {
						fVar8 = fVar10;
					}
					pSVar5[(uint)hand] = fVar8;
					pSVar3 = this.dragging;
					if (pSVar3 == null) goto LAB_02ca5c6c;
					if ((uint)pSVar3.Length <= (uint)hand) goto LAB_02ca5c70;
					if ((0.012 < fVar8) && (pSVar3[(uint)hand] == false)) {
						iVar1 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_00);
						pSVar3 = this.dragging;
						fVar8 = (float)iVar1 * 0.215 + -0.43;
						if (fVar8 <= 0.0) {
							fVar8 = 0.0;
						}
						pMVar2 = extraout_x1;
						if (fVar8 <= 0.0) {
							if (pSVar3 == null) goto LAB_02ca5c6c;
						}
						else {
							if (pSVar3 == null) goto LAB_02ca5c6c;
							if ((uint)pSVar3.Length <= (uint)hand) goto LAB_02ca5c70;
							pSVar3[(uint)hand] = true;
							pSVar5 = this.dragY;
							if (pSVar5 == null) goto LAB_02ca5c6c;
							if ((uint)pSVar5.Length <= (uint)hand) goto LAB_02ca5c70;
							pSVar5[(uint)hand] = fVar9;
							pSVar5 = this.dragScroll;
							if (pSVar5 == null) goto LAB_02ca5c6c;
							if ((uint)pSVar5.Length <= (uint)hand) goto LAB_02ca5c70;
							pSVar5[(uint)hand] = this.scroll;
							if (this.pendingHand == hand) {
								this.pendingTile = -1;
								this.pendingHand = -1;
							}
						}
					}
					if ((uint)pSVar3.Length <= (uint)hand) goto LAB_02ca5c70;
					if (pSVar3[(uint)hand] != false) {
						pSVar5 = this.dragScroll;
						if (pSVar5 == null) goto LAB_02ca5c6c;
						if ((uint)pSVar5.Length <= (uint)hand) goto LAB_02ca5c70;
						pSVar6 = this.dragY;
						if (pSVar6 == null) goto LAB_02ca5c6c;
						if ((uint)pSVar6.Length <= (uint)hand) goto LAB_02ca5c70;
						fVar10 = pSVar5[(uint)hand];
						fVar11 = pSVar6[(uint)hand];
						iVar1 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,pMVar2);
						fVar8 = (float)iVar1 * 0.215 + -0.43;
						fVar10 = fVar10 + (fVar9 - fVar11);
						if (fVar8 <= 0.0) {
							fVar8 = 0.0;
						}
						if (fVar10 <= fVar8) {
							fVar8 = fVar10;
						}
						if (fVar10 < 0.0) {
							fVar8 = 0.0;
						}
						this.scroll = fVar8;
						pMVar2 = extraout_x1_02;
						if (0.0001 < dt) {
							pSVar5 = this.lastY;
							if (pSVar5 == null) goto LAB_02ca5c6c;
							if ((uint)pSVar5.Length <= (uint)hand) goto LAB_02ca5c70;
							this.velocity = this.velocity + ((fVar9 - pSVar5[(uint)hand]) / dt - this.velocity) * 0.35;
						}
					}
				}
				pSVar5 = this.lastY;
				if (pSVar5 == null) goto LAB_02ca5c6c;
				if ((uint)pSVar5.Length <= (uint)hand) {
		LAB_02ca5c70:
					ThrowIndexOutOfRangeException();
				}
				pSVar5[(uint)hand] = fVar9;
			}
			else if (*pbVar4 != false) {
				*pbVar4 = false;
				pSVar3 = this.dragging;
				if (pSVar3 == null) goto LAB_02ca5c6c;
				if ((uint)pSVar3.Length <= (uint)hand) goto LAB_02ca5c70;
				if (pSVar3[(uint)hand] == false) {
					if (this.pendingHand == hand) {
						button = this.pendingTile;
						pMVar2 = (ulong)button;
						if (-1 < (int)button) {
							this.pendingTile = -1;
							this.pendingHand = -1;
							Wardraft_CargoPlane_ArsenalMirrorPanel.Press(this,button,method_01);
							pMVar2 = extraout_x1_01;
						}
					}
				}
				else {
					pSVar3[(uint)hand] = false;
					fVar9 = this.velocity;
					if (fVar9 < -2.5) {
						fVar9 = -2.5;
					}
					this.velocity = fVar9;
				}
			}
			if (0.2 < ABS(stickY)) {
				iVar1 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,pMVar2);
				fVar9 = (float)iVar1 * 0.215 + -0.43;
				if (fVar9 <= 0.0) {
					fVar9 = 0.0;
				}
				if (0.0 < fVar9) {
					fVar9 = 1.0;
					if (stickY < 0.0) {
						fVar9 = -1.0;
					}
					fVar8 = (ABS(stickY) + -0.2) / 0.8;
					this.stickTarget = fVar8 * fVar8 * fVar9 * -0.9;
					this.velocity = 0.0;
				}
			}
		}
		return;
	}

	private ArsenalMirrorPanel.El Hit(float x, float y)
	{
		uint uVar1;
		bool bVar2;
		System_Collections_Generic_List_ArsenalMirrorPanel_El__o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar4;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar5;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar6;
		int iVar7;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar8;
		ulong uVar9;
		float fVar10;

		if (this.popOpen != false) {
			pWVar8 = this.popConfirm;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			bVar2 = Wardraft_CargoPlane_ArsenalMirrorPanel.Inside(pWVar8,x,y,method);
			if (bVar2) {
				pWVar8 = this.popConfirm;
			}
			else {
				pWVar8 = this.popDrafts;
				pMVar4 = extraout_x1_01;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar4 = extraout_x1_04;
				}
				bVar2 = Wardraft_CargoPlane_ArsenalMirrorPanel.Inside(pWVar8,x,y,pMVar4);
				if (bVar2) {
					pWVar8 = this.popDrafts;
				}
				else {
					pWVar8 = this.popBack;
					pMVar4 = extraout_x1_05;
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar4 = extraout_x1_06;
					}
					bVar2 = Wardraft_CargoPlane_ArsenalMirrorPanel.Inside(pWVar8,x,y,pMVar4);
					if (bVar2) {
						pWVar8 = this.popBack;
					}
					else {
		LAB_02ca514c:
						pWVar8 = 0x0;
					}
				}
			}
			return pWVar8;
		}
		if ((this.view == 1) && (this.sub == 5)) {
			pWVar5 = this.badgeClaim;
			if (pWVar5 != null) {
				uVar9 = 0;
				do {
					uVar1 = (uint)pWVar5.Length;
					if ((long)(int)uVar1 <= (long)uVar9) goto LAB_02ca4fc0;
					if (uVar1 <= uVar9) {
		LAB_02ca5184:
						ThrowIndexOutOfRangeException();
					}
					pWVar8 = pWVar5[uVar9];
					if (pWVar8 != null) {
						fVar10 = this.scroll;
						if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							method = extraout_x1_02;
						}
						bVar2 = Wardraft_CargoPlane_ArsenalMirrorPanel.Inside(pWVar8,x,y - fVar10,method);
						pWVar5 = this.badgeClaim;
						method = extraout_x1_03;
						if (bVar2) {
							if (pWVar5 != null) {
								if ((uint)uVar9 < (uint)pWVar5.Length) {
									return pWVar5[uVar9];
								}
								goto LAB_02ca5184;
							}
							break;
						}
					}
					uVar9 = uVar9 + 1;
				} while (pWVar5 != null);
			}
		}
		else {
		LAB_02ca4fc0:
			pWVar6 = this.main;
			if (pWVar6 != null) {
				iVar7 = 0;
				do {
					pSVar3 = pWVar6.els;
					if (pSVar3 == null) break;
					if (pSVar3._size <= iVar7) {
						if (y < -0.215) {
							return 0x0;
						}
						if (0.215 < y) {
							return 0x0;
						}
						pSVar3 = this.tiles;
						if (pSVar3 != null) {
							fVar10 = this.scroll;
							iVar7 = 0;
							goto LAB_02ca50b8;
						}
						break;
					}
					pWVar8 =  System_Collections_Generic_List<object>.get_Item(pSVar3,iVar7,  Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__);
					if (pWVar8 == null) break;
					if (((pWVar8.button != false) && (pWVar8.on != false)) && ((ABS(x - (pWVar8.pos).x) <= (pWVar8.size).x * 0.5 && (ABS(y - (pWVar8.pos).y) <= (pWVar8.size).y * 0.5)))) {
						return pWVar8;
					}
					pWVar6 = this.main;
					iVar7 = iVar7 + 1;
				} while (pWVar6 != null);
			}
		}
		goto LAB_02ca5118;
		while( true ) {
			if (((pWVar8.on != false) && (ABS(x - (pWVar8.pos).x) <= (pWVar8.size).x * 0.5)) && (ABS((y - fVar10) - (pWVar8.pos).y) <= (pWVar8.size).y * 0.5)) {
				return pWVar8;
			}
			pSVar3 = this.tiles;
			iVar7 = iVar7 + 1;
			if (pSVar3 == null) break;
		LAB_02ca50b8:
			if (pSVar3._size <= iVar7) goto LAB_02ca514c;
			pWVar8 =  System_Collections_Generic_List<object>.get_Item(pSVar3,iVar7,  Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__);
			if (pWVar8 == null) break;
		}
		LAB_02ca5118:
		ThrowNullReferenceException();
	}

	private static bool Inside(ArsenalMirrorPanel.El e, float x, float y)
	{
		bool bVar1;

		if (e != null) {
			if ((e.on == false) || ((e.size).x * 0.5 < ABS(x - (e.pos).x))) {
				bVar1 = false;
			}
			else {
				bVar1 = ABS(y - (e.pos).y) <= (e.size).y * 0.5;
			}
			return bVar1;
		}
		ThrowNullReferenceException();
	}

	private ArsenalMirrorPanel.El Find(int id)
	{
		System_Collections_Generic_List_ArsenalMirrorPanel_El__o *pSVar1;
		Il2CppObject *pIVar2;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar3;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar4;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar5;
		uint uVar6;

		uVar6 = id - 1000;
		if (id < 1000) {
			if (0x3b < id) {
				pWVar5 = this.badgeClaim;
				if (pWVar5 == null) goto LAB_02ca0700;
				uVar6 = (uint)pWVar5.Length;
				if (id < (int)(uVar6 + 0x3c)) {
					pWVar3 = pWVar5[id - 0x3cU];
					if (pWVar3 == null) {
						return 0x0;
					}
					if (pWVar3.on != false) {
						return pWVar3;
					}
					return 0x0;
				}
			}
			pWVar4 = this.main;
			if (pWVar4 != null) {
				uVar6 = 0;
				do {
					pSVar1 = pWVar4.els;
					if (pSVar1 == null) break;
					if (pSVar1._size <= (int)uVar6) {
						return 0x0;
					}
					pIVar2 = System_Collections_Generic_List<object>.get_Item(pSVar1,uVar6,  Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__);
					if (pIVar2 == null) break;
					if (*(char *)&pIVar2[1].monitor != '\0') {
						if (((this.main == null) || (pSVar1 = this.main.els, pSVar1 == null)) || (pIVar2 = System_Collections_Generic_List<object>.get_Item(pSVar1,uVar6,  Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__), pIVar2 == null)) break;
						if (*(char *)((long)&pIVar2[1].monitor + 1) != '\0') {
							if (((this.main == null) || (pSVar1 = this.main.els, pSVar1 == null)) || (pIVar2 = System_Collections_Generic_List<object>.get_Item(pSVar1,uVar6,  Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__), pIVar2 == null)) break;
							if (*(int *)&pIVar2[1].klass == id) {
								if (this.main != null) {
									pSVar1 = this.main.els;
									goto joined_r0x02ca0654;
								}
								break;
							}
						}
					}
					pWVar4 = this.main;
					uVar6 = uVar6 + 1;
				} while (pWVar4 != null);
			}
		}
		else {
			pSVar1 = this.tiles;
			if (pSVar1 != null) {
				if (pSVar1._size <= (int)uVar6) {
					return 0x0;
				}
				pIVar2 = System_Collections_Generic_List<object>.get_Item(pSVar1,uVar6,  Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__);
				if (pIVar2 != null) {
					if (*(char *)((long)&pIVar2[1].monitor + 1) == '\0') {
						return 0x0;
					}
					pSVar1 = this.tiles;
		joined_r0x02ca0654:
					if (pSVar1 != null) {
						if ((uint)pSVar1._size <= uVar6) {
							FUN_04b71db8(0,uVar6, Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__);
						}
						pWVar5 = pSVar1._items;
						if (pWVar5 != null) {
							if (uVar6 < (uint)pWVar5.Length) {
								return pWVar5[(int)uVar6];
							}
							ThrowIndexOutOfRangeException();
						}
						ThrowNullReferenceException();
					}
				}
			}
		}
		LAB_02ca0700:
		ThrowNullReferenceException();
	}

	private void Switch(ArsenalMirrorPanel.View v, int newSub)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		int iVar3;
		System_String_o *pSVar4;
		UnityEngine_Object_o *pUVar5;
		Il2CppObject *pIVar6;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar7;
		UnityEngine_AudioClip_o *c;
		Wardraft_CargoPlane_MirrorSkinPreview_Copy_o *value;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Arsenal_ArsenalItemDefinition_o *extraout_x1;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *pMVar8;
		Wardraft_Arsenal_ArsenalItemDefinition_o **ppWVar9;
		System_Collections_Generic_List_ArsenalItemDefinition__o *__this_00;
		Wardraft_CargoPlane_MirrorSkinPreview_o *pWVar10;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar11;
		UnityEngine_GameObject_o **ppUVar12;
		int iVar13;
		UnityEngine_Object_o *y;
		float fVar14;

		pMVar8 = (ulong)(uint)newSub;
		if ((this.view == storeView) && (this.sub == newSub)) {
			return;
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.EndTryOn(this,true,pMVar8);
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.TryOnEnds = Wardraft_CargoPlane_ArsenalMirrorPanel.TryOnEnds + 1;
		this.view = storeView;
		this.sub = newSub;
		this.scroll = 0.0;
		this.velocity = 0.0;
		fVar14 = UnityEngine_Time.get_unscaledTime();
		this.switchAt = fVar14;
		this.selected = 0x0;
		func_0x026009b8(&this.selected,0);
		if (storeView != 1) {
			this.wantGetDrafts = false;
		}
		c = Wardraft_CargoPlane_HoloSfx.get_Tick();
		Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,c,0.35,pMVar8);
		Wardraft_CargoPlane_ArsenalMirrorPanel.Layout(this,method_01);
		pWVar10 = this.skinPreview;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar10,null);
		if (bVar2) {
			return;
		}
		iVar3 = Wardraft_CargoPlane_ArsenalMirrorPanel.TabCategory(this,method_00);
		if (this.skinPreview == null) goto LAB_02c99818;
		bVar2 = Wardraft_CargoPlane_MirrorSkinPreview.get_Showing(this.skinPreview);
		if (bVar2) {
			if (this.skinPreview == null) goto LAB_02c99818;
			pWVar11 = this.skinPreview._Item_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar8 = 0x0;
			bVar2 = UnityEngine_Object.op_Equality(pWVar11,null);
			pWVar10 = this.skinPreview;
			if (bVar2) {
				if (pWVar10 == null) goto LAB_02c99818;
			}
			else {
				if ((pWVar10 == null) || (pWVar10._Item_k__BackingField == null)) goto LAB_02c99818;
				if (pWVar10._Item_k__BackingField.category == iVar3) goto LAB_02c99530;
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.Remember(this,pWVar10._Item_k__BackingField,pMVar8);
			if (this.skinPreview == null) goto LAB_02c99818;
			Wardraft_CargoPlane_MirrorSkinPreview.Hide(this.skinPreview);
		}
		LAB_02c99530:
		if (iVar3 == 4) {
			ppWVar9 = &this.lastGunSkin;
		LAB_02c9954c:
			pWVar11 = *ppWVar9;
		}
		else {
			if (iVar3 == 7) {
				ppWVar9 = &this.lastKnifeSkin;
				goto LAB_02c9954c;
			}
			pWVar11 = 0x0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar11,null);
		if (bVar2) {
			if (iVar3 == 4) {
				pSVar4 = 0x0;
			}
			else {
				if (iVar3 != 7) goto LAB_02c997a0;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar4 = Wardraft_Arsenal_ArsenalStore.EquippedId(7);
			}
			__this_00 = this.shown;
			if (__this_00 != null) {
				iVar13 = 0;
				do {
					if (__this_00._size <= iVar13) {
		LAB_02c996c0:
						iVar13 = 0;
						goto LAB_02c996c4;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar11,null);
					__this_00 = this.shown;
					if (!bVar2) {
						if (__this_00 != null) goto LAB_02c996c0;
						break;
					}
					if (__this_00 == null) break;
					pUVar5 =  System_Collections_Generic_List<object>.get_Item(__this_00,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
					if (bVar2) {
						if ((this.shown == null) || (pIVar6 = System_Collections_Generic_List<object>.get_Item(this.shown,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar6 == null)) break;
						if (*(int *)&pIVar6[2].monitor == iVar3) {
							if ((this.shown == null) || (pIVar6 = System_Collections_Generic_List<object>.get_Item(this.shown, iVar13, Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar6 == null)) break;
							bVar2 = System_String.op_Equality(pIVar6[1].monitor,pSVar4);
							if (bVar2) {
								if (this.shown == null) break;
								pWVar11 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar13, Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
							}
						}
					}
					__this_00 = this.shown;
					iVar13 = iVar13 + 1;
					if (__this_00 == null) break;
				} while( true );
			}
		}
		else {
		LAB_02c997a0:
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar11,null);
			if (!bVar2) {
				return;
			}
			if (this.skinPreview != null) {
				bVar2 = Wardraft_CargoPlane_MirrorSkinPreview.get_Showing(this.skinPreview);
				if (bVar2) {
					return;
				}
				pWVar10 = this.skinPreview;
				if (pWVar10 != null) {
					pMVar8 = 0x0;
					pWVar7 = pWVar11;
					bVar2 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(pWVar11,pWVar7);
					if (!bVar2) {
						return;
					}
					Wardraft_CargoPlane_MirrorSkinPreview.EnsureLights(pWVar10,method_02);
					Wardraft_CargoPlane_MirrorSkinPreview.SetLights(pWVar10,true,pMVar8);
					if (pWVar11 != null) {
						ppSVar1 = &"Knife";
						if (pWVar11.category != 7) {
							ppSVar1 = &pWVar11.gunKey;
						}
						if (pWVar10.copies != null) {
							pSVar4 = *ppSVar1;
							pMVar8 = Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_TryGetValue__;
							System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pWVar10.copies, pSVar4,(Il2CppObject **)&stack0xffffffffffffffc8,  Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_TryGetValue__);
							value = Wardraft_CargoPlane_MirrorSkinPreview.Make(pWVar10,pSVar4,pWVar11.category == 7,pMVar8);
							if (value == null) {
								return;
							}
							if (pWVar10.copies != null) {
								System_Collections_Generic_Dictionary<object,_object>.set_Item(pWVar10.copies, pSVar4,value,  Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_set_Item__);
								pWVar10.shownCopy = value;
								func_0x026009b8();
								ppUVar12 = &pWVar10.shown;
								pUVar5 = *ppUVar12;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
								if (bVar2) {
									if (value == null) goto LAB_02cb1a1c;
									pUVar5 = *ppUVar12;
									y = value.go;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(pUVar5,y);
									if (bVar2) {
										if (*ppUVar12 == null) goto LAB_02cb1a1c;
										UnityEngine_GameObject.SetActive(*ppUVar12,false);
									}
								}
								if (((value != null) && (value.skin != null)) && (Wardraft_Cosmetics_ItemSkin.SetSkin(value.skin,pWVar11.id), value != null)) {
									*ppUVar12 = value.go;
									func_0x026009b8(ppUVar12);
									if (*ppUVar12 != null) {
										bVar2 = UnityEngine_GameObject.get_activeSelf(*ppUVar12);
										if (!bVar2) {
											if (*ppUVar12 == null) goto LAB_02cb1a1c;
											UnityEngine_GameObject.SetActive(*ppUVar12,true);
											fVar14 = UnityEngine_Time.get_unscaledTime();
											pWVar10.shownAt = fVar14;
											pWVar10.angle = -35.0;
										}
										pWVar10._Item_k__BackingField = pWVar11;
										func_0x026009b8(&pWVar10._Item_k__BackingField,pWVar11);
										UnityEngine_Behaviour.set_enabled(pWVar10,true);
										Wardraft_CargoPlane_MirrorSkinPreview.Place(pWVar10,0.0,method_03);
										return;
									}
								}
							}
						}
					}
		LAB_02cb1a1c:
					ThrowNullReferenceException();
				}
			}
		}
		LAB_02c99818:
		ThrowNullReferenceException();
		while( true ) {
			pUVar5 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if (bVar2) {
				if ((this.shown == null) || (pIVar6 = System_Collections_Generic_List<object>.get_Item(this.shown,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar6 == null)) break;
				if (*(int *)&pIVar6[2].monitor == iVar3) {
					if (this.shown == null) break;
					pWVar7 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					bVar2 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(pWVar7);
					if (bVar2) {
						if (this.shown == null) break;
						pWVar11 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					}
				}
			}
			__this_00 = this.shown;
			iVar13 = iVar13 + 1;
			if (__this_00 == null) break;
		LAB_02c996c4:
			if (__this_00._size <= iVar13) goto LAB_02c997a0;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar11,null);
			if (!bVar2) goto LAB_02c997a0;
			if (this.shown == null) break;
		}
		goto LAB_02c99818;
	}

	public void TestSwitch(int storeView, int newSub)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		int iVar3;
		System_String_o *pSVar4;
		UnityEngine_Object_o *pUVar5;
		Il2CppObject *pIVar6;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar7;
		UnityEngine_AudioClip_o *c;
		Wardraft_CargoPlane_MirrorSkinPreview_Copy_o *value;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Arsenal_ArsenalItemDefinition_o *extraout_x1;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *pMVar8;
		Wardraft_Arsenal_ArsenalItemDefinition_o **ppWVar9;
		System_Collections_Generic_List_ArsenalItemDefinition__o *__this_00;
		Wardraft_CargoPlane_MirrorSkinPreview_o *pWVar10;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar11;
		UnityEngine_GameObject_o **ppUVar12;
		int iVar13;
		UnityEngine_Object_o *y;
		float fVar14;

		pMVar8 = (ulong)(uint)newSub;
		if ((this.view == storeView) && (this.sub == newSub)) {
			return;
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.EndTryOn(this,true,pMVar8);
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.TryOnEnds = Wardraft_CargoPlane_ArsenalMirrorPanel.TryOnEnds + 1;
		this.view = storeView;
		this.sub = newSub;
		this.scroll = 0.0;
		this.velocity = 0.0;
		fVar14 = UnityEngine_Time.get_unscaledTime();
		this.switchAt = fVar14;
		this.selected = 0x0;
		func_0x026009b8(&this.selected,0);
		if (storeView != 1) {
			this.wantGetDrafts = false;
		}
		c = Wardraft_CargoPlane_HoloSfx.get_Tick();
		Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,c,0.35,pMVar8);
		Wardraft_CargoPlane_ArsenalMirrorPanel.Layout(this,method_01);
		pWVar10 = this.skinPreview;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar10,null);
		if (bVar2) {
			return;
		}
		iVar3 = Wardraft_CargoPlane_ArsenalMirrorPanel.TabCategory(this,method_00);
		if (this.skinPreview == null) goto LAB_02c99818;
		bVar2 = Wardraft_CargoPlane_MirrorSkinPreview.get_Showing(this.skinPreview);
		if (bVar2) {
			if (this.skinPreview == null) goto LAB_02c99818;
			pWVar11 = this.skinPreview._Item_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar8 = 0x0;
			bVar2 = UnityEngine_Object.op_Equality(pWVar11,null);
			pWVar10 = this.skinPreview;
			if (bVar2) {
				if (pWVar10 == null) goto LAB_02c99818;
			}
			else {
				if ((pWVar10 == null) || (pWVar10._Item_k__BackingField == null)) goto LAB_02c99818;
				if (pWVar10._Item_k__BackingField.category == iVar3) goto LAB_02c99530;
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.Remember(this,pWVar10._Item_k__BackingField,pMVar8);
			if (this.skinPreview == null) goto LAB_02c99818;
			Wardraft_CargoPlane_MirrorSkinPreview.Hide(this.skinPreview);
		}
		LAB_02c99530:
		if (iVar3 == 4) {
			ppWVar9 = &this.lastGunSkin;
		LAB_02c9954c:
			pWVar11 = *ppWVar9;
		}
		else {
			if (iVar3 == 7) {
				ppWVar9 = &this.lastKnifeSkin;
				goto LAB_02c9954c;
			}
			pWVar11 = 0x0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar11,null);
		if (bVar2) {
			if (iVar3 == 4) {
				pSVar4 = 0x0;
			}
			else {
				if (iVar3 != 7) goto LAB_02c997a0;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar4 = Wardraft_Arsenal_ArsenalStore.EquippedId(7);
			}
			__this_00 = this.shown;
			if (__this_00 != null) {
				iVar13 = 0;
				do {
					if (__this_00._size <= iVar13) {
		LAB_02c996c0:
						iVar13 = 0;
						goto LAB_02c996c4;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar11,null);
					__this_00 = this.shown;
					if (!bVar2) {
						if (__this_00 != null) goto LAB_02c996c0;
						break;
					}
					if (__this_00 == null) break;
					pUVar5 =  System_Collections_Generic_List<object>.get_Item(__this_00,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
					if (bVar2) {
						if ((this.shown == null) || (pIVar6 = System_Collections_Generic_List<object>.get_Item(this.shown,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar6 == null)) break;
						if (*(int *)&pIVar6[2].monitor == iVar3) {
							if ((this.shown == null) || (pIVar6 = System_Collections_Generic_List<object>.get_Item(this.shown, iVar13, Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar6 == null)) break;
							bVar2 = System_String.op_Equality(pIVar6[1].monitor,pSVar4);
							if (bVar2) {
								if (this.shown == null) break;
								pWVar11 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar13, Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
							}
						}
					}
					__this_00 = this.shown;
					iVar13 = iVar13 + 1;
					if (__this_00 == null) break;
				} while( true );
			}
		}
		else {
		LAB_02c997a0:
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar11,null);
			if (!bVar2) {
				return;
			}
			if (this.skinPreview != null) {
				bVar2 = Wardraft_CargoPlane_MirrorSkinPreview.get_Showing(this.skinPreview);
				if (bVar2) {
					return;
				}
				pWVar10 = this.skinPreview;
				if (pWVar10 != null) {
					pMVar8 = 0x0;
					pWVar7 = pWVar11;
					bVar2 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(pWVar11,pWVar7);
					if (!bVar2) {
						return;
					}
					Wardraft_CargoPlane_MirrorSkinPreview.EnsureLights(pWVar10,method_02);
					Wardraft_CargoPlane_MirrorSkinPreview.SetLights(pWVar10,true,pMVar8);
					if (pWVar11 != null) {
						ppSVar1 = &"Knife";
						if (pWVar11.category != 7) {
							ppSVar1 = &pWVar11.gunKey;
						}
						if (pWVar10.copies != null) {
							pSVar4 = *ppSVar1;
							pMVar8 = Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_TryGetValue__;
							System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pWVar10.copies, pSVar4,(Il2CppObject **)&stack0xffffffffffffffc8,  Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_TryGetValue__);
							value = Wardraft_CargoPlane_MirrorSkinPreview.Make(pWVar10,pSVar4,pWVar11.category == 7,pMVar8);
							if (value == null) {
								return;
							}
							if (pWVar10.copies != null) {
								System_Collections_Generic_Dictionary<object,_object>.set_Item(pWVar10.copies, pSVar4,value,  Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_set_Item__);
								pWVar10.shownCopy = value;
								func_0x026009b8();
								ppUVar12 = &pWVar10.shown;
								pUVar5 = *ppUVar12;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
								if (bVar2) {
									if (value == null) goto LAB_02cb1a1c;
									pUVar5 = *ppUVar12;
									y = value.go;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(pUVar5,y);
									if (bVar2) {
										if (*ppUVar12 == null) goto LAB_02cb1a1c;
										UnityEngine_GameObject.SetActive(*ppUVar12,false);
									}
								}
								if (((value != null) && (value.skin != null)) && (Wardraft_Cosmetics_ItemSkin.SetSkin(value.skin,pWVar11.id), value != null)) {
									*ppUVar12 = value.go;
									func_0x026009b8(ppUVar12);
									if (*ppUVar12 != null) {
										bVar2 = UnityEngine_GameObject.get_activeSelf(*ppUVar12);
										if (!bVar2) {
											if (*ppUVar12 == null) goto LAB_02cb1a1c;
											UnityEngine_GameObject.SetActive(*ppUVar12,true);
											fVar14 = UnityEngine_Time.get_unscaledTime();
											pWVar10.shownAt = fVar14;
											pWVar10.angle = -35.0;
										}
										pWVar10._Item_k__BackingField = pWVar11;
										func_0x026009b8(&pWVar10._Item_k__BackingField,pWVar11);
										UnityEngine_Behaviour.set_enabled(pWVar10,true);
										Wardraft_CargoPlane_MirrorSkinPreview.Place(pWVar10,0.0,method_03);
										return;
									}
								}
							}
						}
					}
		LAB_02cb1a1c:
					ThrowNullReferenceException();
				}
			}
		}
		LAB_02c99818:
		ThrowNullReferenceException();
		while( true ) {
			pUVar5 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if (bVar2) {
				if ((this.shown == null) || (pIVar6 = System_Collections_Generic_List<object>.get_Item(this.shown,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar6 == null)) break;
				if (*(int *)&pIVar6[2].monitor == iVar3) {
					if (this.shown == null) break;
					pWVar7 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					bVar2 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(pWVar7);
					if (bVar2) {
						if (this.shown == null) break;
						pWVar11 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar13,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					}
				}
			}
			__this_00 = this.shown;
			iVar13 = iVar13 + 1;
			if (__this_00 == null) break;
		LAB_02c996c4:
			if (__this_00._size <= iVar13) goto LAB_02c997a0;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar11,null);
			if (!bVar2) goto LAB_02c997a0;
			if (this.shown == null) break;
		}
		goto LAB_02c99818;
	}

	private void Say(string s, float seconds = 2.6)
	{
		float fVar1;

		this.status = s;
		func_0x026009b8(&this.status);
		fVar1 = UnityEngine_Time.get_unscaledTime();
		this.statusUntil = fVar1 + seconds;
		return;
	}

	public void TestPress(int id)
	{
		uint uVar1;
		uint uVar2;
		ushort uVar3;
		float fVar4;
		undefined1 auVar5 [12];
		undefined1 auVar6 [12];
		ulonglong uVar7;
		Wardraft_CargoPlane_ArsenalMirrorPanel_c *pWVar8;
		bool bVar9;
		bool bVar10;
		int iVar11;
		uint uVar12;
		undefined4 uVar13;
		Il2CppObject *pIVar14;
		undefined8 uVar15;
		Wardraft_Arsenal_PurchaseErrors_c *method_00;
		Wardraft_Arsenal_Economy_c *pWVar16;
		Wardraft_Arsenal_IConsumableStore_o *pWVar17;
		System_Action_T1__T2__T3__T4__o *__this_00;
		VirtualInvokeData *pVVar18;
		UnityEngine_Transform_o *pUVar19;
		UnityEngine_RectTransform_o *__this_01;
		UnityEngine_Object_o *pUVar20;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar21;
		System_Collections_Generic_List_Vector3__o *pSVar22;
		System_Collections_Generic_List_Vector4__o *pSVar23;
		System_Collections_Generic_List_Vector2__o *__this_02;
		UnityEngine_Mesh_o *pUVar24;
		Wardraft_Arsenal_ArsenalCatalog_o *__this_03;
		Wardraft_CargoPlane_ArsenalMirrorPanel___c__DisplayClass269_0_o *__this_04;
		System_Predicate_Achievements_Def__o *__this_05;
		UnityEngine_AudioClip_o *pUVar25;
		System_Action_T1__T2__o *__this_06;
		Wardraft_CargoPlane_MirrorSkinPreview_Copy_o *value;
		undefined8 uVar26;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *pMVar27;
		MethodInfo *extraout_x1;
		MethodInfo *method_06;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *method_09;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_10;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_11;
		Wardraft_Arsenal_ArsenalItemDefinition_o *extraout_x1_06;
		MethodInfo *method_12;
		MethodInfo *method_13;
		System_String_o *method_14;
		MethodInfo *pMVar28;
		undefined8 uVar29;
		code *UNRECOVERED_JUMPTABLE;
		MethodInfo *in_x5;
		void *pvVar30;
		Wardraft_Arsenal_DraftsStore_StaticFields *pWVar31;
		Wardraft_Arsenal_IConsumableStore_c *pWVar32;
		ulong uVar33;
		System_String_array *pSVar34;
		System_String_o **ppSVar35;
		Wardraft_CargoPlane_ArsenalMirrorPanel_StaticFields *pWVar36;
		Wardraft_Arsenal_ArsenalItemDefinition_o **ppWVar37;
		System_Collections_Generic_List_ArsenalItemDefinition__o *__this_07;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar38;
		System_String_o **ppSVar39;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar40;
		int *piVar41;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar42;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar43;
		Il2CppObject *pIVar44;
		Wardraft_CargoPlane_MirrorSkinPreview_o *pWVar45;
		Il2CppClass *pIVar46;
		void **ppvVar47;
		TMPro_TextMeshPro_o *pTVar48;
		UnityEngine_GameObject_o **ppUVar49;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar50;
		System_String_o *pSVar51;
		Wardraft_Arsenal_Achievements_Def_array *pWVar52;
		System_Single_array *pSVar53;
		int iVar54;
		UnityEngine_Object_o *y;
		long lVar55;
		uint uVar56;
		float fVar57;
		float fVar58;
		undefined4 uVar59;
		float fVar60;
		float fVar61;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o value_03;
		UnityEngine_Vector4_o value_04;
		UnityEngine_Vector2_o value_05;
		UnityEngine_Vector2_o value_06;

		if (this.popOpen == false) {
			if ((uint)button < 3) goto LAB_02ca5434;
			if (0x3b < button) {
				if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar52 = Wardraft_Arsenal_Achievements.All;
				if (pWVar52 == null) {
		LAB_02ca5770:
					ThrowNullReferenceException();
				}
				if (button < *(int *)(pWVar52 + 0x18) + 0x3c) {
					if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar52 = Wardraft_Arsenal_Achievements.All;
						if (pWVar52 == null) goto LAB_02ca5770;
					}
					pSVar51 = *(System_String_o **)(pWVar52 + (ulong)(button - 0x3cU) * 0x28 + 0x20);
					__this_03 = Wardraft_Arsenal_ArsenalCatalog.Get();
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar10 = UnityEngine_Object.op_Inequality(__this_03,null);
					pWVar50 = 0x0;
					if (bVar10) {
						pWVar50 = Wardraft_Arsenal_ArsenalCatalog.Find(__this_03,pSVar51);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method = 0x0;
					bVar10 = UnityEngine_Object.op_Equality(pWVar50,null);
					if (bVar10) {
						return;
					}
					if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = Wardraft_Arsenal_Achievements.Complete(pSVar51);
					if (!bVar10) {
						return;
					}
					if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = Wardraft_Arsenal_Achievements.IsClaimed(pSVar51);
					if (bVar10) {
						return;
					}
					this.popItem = pWVar50;
					func_0x026009b8(&this.popItem,pWVar50);
					this.popOpen = true;
					this.popBusy = false;
					this.popClaim = true;
					Wardraft_CargoPlane_ArsenalMirrorPanel.ResetDrags(this,method_08);
					this.velocity = 0.0;
					pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Tick();
					Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar25,0.45,method);
				}
				else {
					if (button < 1000) {
						return;
					}
					if (this.tiles == null) goto LAB_02ca5770;
					if (this.tiles._size + 1000 <= button) {
						return;
					}
					pWVar50 = Wardraft_CargoPlane_ArsenalMirrorPanel.TileItem(this,button + -1000,method);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					method = 0x0;
					bVar10 = UnityEngine_Object.op_Equality(pWVar50,null);
					if (bVar10) {
						return;
					}
					if (this.view == 1) {
						this.selected = pWVar50;
						func_0x026009b8(&this.selected,pWVar50);
						this.wantGetDrafts = false;
						if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar10 = Wardraft_Cosmetics_CosmeticPreview.TryOn(pWVar50);
						if ((!bVar10) && (bVar10 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(pWVar50), bVar10)) {
							pWVar45 = this.skinPreview;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							method = 0x0;
							bVar10 = UnityEngine_Object.op_Inequality(pWVar45,null);
							if (bVar10) {
								if (this.skinPreview == null) goto LAB_02ca5770;
								method = 0x0;
								Wardraft_CargoPlane_MirrorSkinPreview.Show(this.skinPreview,pWVar50);
							}
						}
						pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Tick();
						goto LAB_02ca5678;
					}
					if (this.view != 0) {
						if (0 < Wardraft_Arsenal_DraftsStore._Busy_k__BackingField) {
							return;
						}
						goto LAB_02ca56c0;
					}
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar11 = Wardraft_Arsenal_ArsenalStore.Toggle(pWVar50);
					if (iVar11 == 0) {
						pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Confirm();
					}
					else {
						pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Deny();
					}
					Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar25,0.4,method);
					if (pWVar50 == null) goto LAB_02ca5770;
					iVar11 = pWVar50.category;
					if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Cosmetics_CosmeticPreview.Forget(iVar11);
					bVar10 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(pWVar50);
					if (bVar10) {
						pWVar45 = this.skinPreview;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method = 0x0;
						bVar10 = UnityEngine_Object.op_Inequality(pWVar45,null);
						if (bVar10) {
							if (this.skinPreview == null) goto LAB_02ca5770;
							method = 0x0;
							Wardraft_CargoPlane_MirrorSkinPreview.Show(this.skinPreview,pWVar50);
						}
					}
				}
		code_r0x02c97c74:
				pWVar42 = this.tabs;
				if (pWVar42 == null) goto LAB_02c985bc;
				uVar7 = pWVar42.Length;
				uVar33 = 0;
				do {
					if ((uint)uVar7 <= uVar33) goto LAB_02c985c0;
					pWVar43 = pWVar42[uVar33];
					if (pWVar43 == null) goto LAB_02c985bc;
					uVar12 = this.view;
					bVar10 = uVar33 == uVar12;
					fVar60 = *(float *)(&UNK_01156600 /* constant table: float[] {0.05, 0.16, 0.05, 0.25} or int[] {1028443341, 1042536202, 1028443341, 1048576000} */ + (ulong)bVar10 * 4);
					uVar33 = uVar33 + 1;
					fVar58 = 1.25;
					if (!bVar10) {
						fVar58 = 0.6;
					}
					pWVar43.selected = bVar10;
					pWVar43.fill = fVar60;
					pWVar43.edge = fVar58;
				} while (uVar33 != 3);
				lVar55 = 4;
				do {
					uVar56 = (int)lVar55 - 4;
					bVar10 = uVar12 == 0;
					if (uVar12 == 1) {
						if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar34 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
						if (pSVar34 == null) goto LAB_02c985bc;
						bVar10 = (int)uVar56 < (int)pSVar34.Length;
					}
					pWVar42 = this.subs;
					if (pWVar42 == null) goto LAB_02c985bc;
					if ((uint)pWVar42.Length <= uVar56) goto LAB_02c985c0;
					pWVar43 = pWVar42[lVar55 + -4];
					if (pWVar43 == null) goto LAB_02c985bc;
					pWVar43.on = bVar10;
					if (bVar10 == false) {
						bVar9 = false;
					}
					else {
						bVar9 = uVar56 == this.sub;
					}
					fVar60 = *(float *)(&UNK_011579b0 /* constant table: float[] {0.18, 0.04, 0.22, 1.4} or int[] {1043878380, 1025758986, 1046562734, 1068708659} */ + (ulong)!bVar9 * 4);
					fVar58 = 0.5;
					if (bVar9) {
						fVar58 = 1.2;
					}
					pWVar43.selected = bVar9;
					pTVar48 = pWVar43.label;
					pWVar43.fill = fVar60;
					pWVar43.edge = fVar58;
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar48,bVar10,method);
					if (bVar10 != false) {
						pWVar42 = this.subs;
						if (pWVar42 == null) goto LAB_02c985bc;
						if ((uint)pWVar42.Length <= uVar56) goto LAB_02c985c0;
						if (pWVar42[lVar55 + -4] == null) goto LAB_02c985bc;
						pTVar48 = pWVar42[lVar55 + -4].label;
						if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (uVar12 == 1) {
							pSVar34 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
						}
						else {
							pSVar34 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
						}
						if (pSVar34 == null) goto LAB_02c985bc;
						if ((uint)pSVar34.Length <= uVar56) goto LAB_02c985c0;
						if (pTVar48 == null) goto LAB_02c985bc;
						method = 0x1;
						TMPro_TMP_Text.SetText(pTVar48,pSVar34[lVar55 + -4],true);
					}
					lVar55 = lVar55 + 1;
				} while ((int)lVar55 != 10);
				if (this.view == 1) {
					pTVar48 = this.title;
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar34 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
					if (pSVar34 == null) goto LAB_02c985bc;
					uVar56 = (uint)pSVar34.Length;
					uVar2 = this.sub;
					uVar12 = uVar56 - 1;
					if ((int)uVar2 <= (int)uVar12) {
						uVar12 = uVar2;
					}
					uVar1 = 0;
					if (-1 < (int)uVar2) {
						uVar1 = uVar12;
					}
					if (uVar56 <= uVar1) {
		LAB_02c985c0:
						ThrowIndexOutOfRangeException();
					}
					ppSVar35 = pSVar34.m_Items + (long)(int)uVar1 + -4;
					ppSVar39 = &"STORE  -  ";
		LAB_02c97fe8:
					pSVar51 = System_String.Concat(*ppSVar39,ppSVar35[4]);
				}
				else {
					if (this.view == 0) {
						pTVar48 = this.title;
						if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar34 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
						if (pSVar34 == null) goto LAB_02c985bc;
						if ((uint)pSVar34.Length <= (uint)this.sub) goto LAB_02c985c0;
						ppSVar35 = pSVar34.m_Items + (long)this.sub + -4;
						ppSVar39 = &"LOCKER  -  ";
						goto LAB_02c97fe8;
					}
					pTVar48 = this.title;
					pSVar51 = "DRAFTS";
				}
				if (pTVar48 == null) goto LAB_02c985bc;
				method_14 = 0x1;
				TMPro_TMP_Text.SetText(pTVar48,pSVar51,true);
				Wardraft_CargoPlane_ArsenalMirrorPanel.Fill(this,method_01);
				Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutTiles(this,method_02);
				Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutBadges(this,method_03);
				fVar60 = this.scroll;
				iVar11 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_04);
				fVar58 = (float)iVar11 * 0.215 + -0.43;
				if (fVar58 <= 0.0) {
					fVar58 = 0.0;
				}
				if (fVar60 <= fVar58) {
					fVar58 = fVar60;
				}
				if (fVar60 < 0.0) {
					fVar58 = 0.0;
				}
				this.scroll = fVar58;
				if ((this.status == null) || (fVar58 = UnityEngine_Time.get_unscaledTime(), this.statusUntil <= fVar58)) {
					if (this.shown == null) goto LAB_02c985bc;
					if (this.shown._size == 0) {
						if (this.view == 0) {
							ppSVar35 = &"NOTHING HERE YET";
						}
						else if (this.view == 1) {
							if (this.sub == 5) goto LAB_02c980bc;
							ppSVar35 = &"COMING SOON";
						}
						else {
							ppSVar35 = &"OPENING SOON";
						}
						goto LAB_02c98100;
					}
		LAB_02c980bc:
					pTVar48 = this.message;
		LAB_02c98194:
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar48,false,method_14);
				}
				else {
					ppSVar35 = &this.status;
		LAB_02c98100:
					pSVar51 = *ppSVar35;
					pTVar48 = this.message;
					if (pSVar51 == null) goto LAB_02c98194;
					bVar10 = this.popOpen;
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar48,bVar10 != true,method_14);
					if (this.message == null) goto LAB_02c985bc;
					method_14 = 0x1;
					TMPro_TMP_Text.SetText(this.message,pSVar51,true);
					if (this.message == null) goto LAB_02c985bc;
					pUVar19 = TMPro_TextMeshPro.get_transform(this.message);
					if (this.shown == null) goto LAB_02c985bc;
					bVar10 = this.view != 1;
					if (this.shown._size == 0) {
						if (bVar10) {
							uVar59 = 0x3ca3d70a;
						}
						else {
							uVar59 = *(undefined4 *)(&UNK_01156ec8 /* constant table: float[] {0.02, -0.229, -0.18, 0.18} or int[] {1017370378, -1100316934, -1103605268, 1043878380} */ + (ulong)(this.sub == 5) * 4);
						}
					}
					else if ((bVar10) || (this.sub != 5)) {
						uVar59 = 0xbe71a9fc;
					}
					else {
						uVar59 = 0xbe6a7efa;
					}
					if (pUVar19 == null) goto LAB_02c985bc;
					auVar6._4_4_ = 0xbb83126f;
					auVar6._0_4_ = uVar59;
					auVar6._8_4_ = 0;
					UnityEngine_Transform.set_localPosition(pUVar19,(UnityEngine_Vector3_o)(auVar6 << 0x20));
					if (this.shown == null) goto LAB_02c985bc;
					if (this.shown._size == 0) {
						if (this.view == 1) {
							bVar10 = this.sub == 5;
						}
						else {
							bVar10 = false;
						}
						bVar10 = (bool)(bVar10 ^ 1);
					}
					else {
						bVar10 = false;
					}
					if (this.message == null) goto LAB_02c985bc;
					__this_01 = TMPro_TMP_Text.get_rectTransform(this.message);
					if (__this_01 == null) goto LAB_02c985bc;
					fVar58 = *(float *)(&UNK_01156aa8 /* constant table: float[] {0.05, 0.03, -0.6, 0.56} or int[] {1028443341, 1022739087, -1088841318, 1057971241} */ + (ulong)!bVar10 * 4);
					value_05.y = fVar58;
					value_05.x = 0.78;
					UnityEngine_RectTransform.set_sizeDelta(__this_01,value_05);
					if (this.message == null) goto LAB_02c985bc;
					TMPro_TMP_Text.set_fontSizeMax(this.message,fVar58 * 7.2);
				}
				pSVar51 = "GET DRAFTS";
				if (this.wantGetDrafts == false) {
					if (this.view == 1) {
						pWVar50 = this.selected;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_14 = 0x0;
						bVar10 = UnityEngine_Object.op_Inequality(pWVar50,null);
						if ((bVar10) && ((this.view != 1 || (this.sub != 5)))) {
							if (this.selected == null) goto LAB_02c985bc;
							pSVar51 = this.selected.id;
							if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar10 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar51);
							pWVar50 = this.selected;
							if (bVar10) {
								if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar10 = Wardraft_Arsenal_ArsenalStore.IsEquipped(pWVar50);
								ppSVar35 = &"EQUIPPED";
								if (!bVar10) {
									ppSVar35 = &"EQUIP";
								}
								pSVar51 = *ppSVar35;
								goto LAB_02c982a0;
							}
							if (pWVar50 == null) goto LAB_02c985bc;
							pSVar51 = Wardraft_Arsenal_Wallet.Format((long)pWVar50.price);
							method_14 = " DRAFTS";
							pSVar51 = System_String.Concat("BUY  ",pSVar51," DRAFTS");
							bVar10 = true;
							goto LAB_02c982a4;
						}
					}
					pWVar43 = this.actionEl;
					bVar10 = false;
		LAB_02c9834c:
					if (pWVar43 == null) goto LAB_02c985bc;
					pWVar43.on = false;
				}
				else {
		LAB_02c982a0:
					bVar10 = false;
		LAB_02c982a4:
					pWVar43 = this.actionEl;
					if (pSVar51 == null) goto LAB_02c9834c;
					if (((pWVar43 == null) || (pWVar43.on = (bool)(this.popOpen ^ 1), pWVar43 == null)) || (pWVar43.label == null)) goto LAB_02c985bc;
					method_14 = 0x1;
					TMPro_TMP_Text.SetText(pWVar43.label,pSVar51,true);
					pWVar43 = this.actionEl;
					if (pWVar43 == null) goto LAB_02c985bc;
				}
				pTVar48 = pWVar43.label;
				bVar9 = pWVar43.on;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar48,bVar9 != false,method_14);
				pWVar43 = this.actionEl;
				if (pWVar43 == null) {
		LAB_02c985bc:
					ThrowNullReferenceException();
				}
				bVar9 = this.wantGetDrafts;
				pWVar43.tinted = bVar10;
				iVar11 = 10;
				if (bVar9 != false || bVar10) {
					iVar11 = 5;
				}
				pWVar43.cell = iVar11;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar8 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo;
				pWVar36 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields;
				fVar58 = (pWVar36.Green).a;
				fVar60 = (pWVar36.Green).r;
				fVar61 = (pWVar36.Green).g;
				(pWVar43.tint).b = (pWVar36.Green).b;
				(pWVar43.tint).a = fVar58;
				(pWVar43.tint).r = fVar60;
				(pWVar43.tint).g = fVar61;
				pWVar43 = this.actionEl;
				if (bVar10) {
					if ((pWVar43 == null) || (pWVar43.fill = 0.26, pWVar43 == null)) goto LAB_02c985bc;
					fVar58 = 1.3;
				}
				else {
					if (pWVar43 == null) goto LAB_02c985bc;
					uVar33 = (ulong)(this.wantGetDrafts == false);
					fVar58 = *(float *)(&UNK_01156c60 /* constant table: float[] {1.3, 0.6, 0.4, 0.55} or int[] {1067869798, 1058642330, 1053609165, 1057803469} */ + uVar33 * 4);
					pWVar43.fill = *(float *)(&UNK_01157b78 /* constant table: float[] {0.18, 0.08, 0.3, 1.5} or int[] {1043878380, 1034147594, 1050253722, 1069547520} */ + uVar33 * 4);
				}
				pWVar43.edge = fVar58;
				pWVar43 = this.creditsEl;
				if (pWVar43 == null) goto LAB_02c985bc;
				bVar10 = this.popOpen;
				pTVar48 = pWVar43.label;
				pWVar43.on = (bool)(bVar10 ^ 1);
				if ((pWVar8._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar48,bVar10 == false,method_14);
				Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(this.creditsAmount,this.popOpen == false, method_14);
				ppSVar35 = &"";
				if ((this.view == 2) && (ppSVar35 = &"PURCHASES GO THROUGH THE META STORE", this.popOpen != false)) {
					ppSVar35 = &"";
				}
				if (this.footer == null) goto LAB_02c985bc;
				pMVar28 = 0x1;
				TMPro_TMP_Text.SetText(this.footer,*ppSVar35,true);
				Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutPopup(this,method_05);
				uVar12 = this.hovered;
				pMVar27 = (ulong)uVar12;
				if ((-1 < (int)uVar12) && (pWVar43 = Wardraft_CargoPlane_ArsenalMirrorPanel.Find(this,uVar12,pMVar28), pMVar27 = extraout_x1, pWVar43 == null)) {
					this.hovered = -1;
				}
				Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,pMVar27);
				this.shownScroll = this.scroll;
				pUVar19 = this.scrollRoot;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = UnityEngine_Object.op_Inequality(pUVar19,null);
				pMVar27 = extraout_x1_00;
				if (bVar10) {
					if (this.scrollRoot == null) goto LAB_02ca0bcc;
					auVar5._4_8_ = 0;
					auVar5._0_4_ = this.scroll;
					UnityEngine_Transform.set_localPosition(this.scrollRoot,(UnityEngine_Vector3_o)(auVar5 << 0x20));
					pMVar27 = extraout_x1_01;
				}
				iVar11 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,pMVar27);
				fVar58 = (float)iVar11 * 0.215 + -0.43;
				if (fVar58 <= 0.0) {
					fVar58 = 0.0;
				}
				if (fVar58 <= 0.001) {
					bVar10 = false;
				}
				else {
					bVar10 = this.popOpen == false;
				}
				pWVar43 = this.barTrack;
				if (pWVar43 == null) goto LAB_02ca0bcc;
				pWVar40 = this.barThumb;
				if (pWVar43.on == bVar10) {
					if (pWVar40 == null) goto LAB_02ca0bcc;
					if (pWVar40.on != bVar10) goto LAB_02ca093c;
				}
				else {
					if (pWVar40 == null) goto LAB_02ca0bcc;
		LAB_02ca093c:
					pWVar40.on = bVar10;
					pWVar43.on = bVar10;
					Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,method_07);
				}
				if (bVar10 == false) {
					return;
				}
				if (this.barThumb != null) {
					iVar11 = this.barThumb.v;
					if (iVar11 < 0) {
						return;
					}
					if ((this.main != null) && (pSVar22 = this.main.pos, pSVar22 != null)) {
						fVar60 = (0.43 / (fVar58 + 0.43)) * 0.43;
						if (fVar60 <= 0.04) {
							fVar60 = 0.04;
						}
						fVar61 = fVar60 * 0.5;
						fVar58 = (0.215 - fVar61) - (0.43 - fVar60) * (this.scroll / fVar58);
						value_00.y = fVar58 - fVar61;
						value_00.x = 0.395;
						value_00.z = -0.0015;
						System_Collections_Generic_List<Vector3>.set_Item(pSVar22,iVar11,value_00,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
						if ((this.main != null) && (pSVar22 = this.main.pos, pSVar22 != null)) {
							value_01.y = fVar58 - fVar61;
							value_01.x = 0.405;
							value_01.z = -0.0015;
							System_Collections_Generic_List<Vector3>.set_Item(pSVar22,iVar11 + 1,value_01,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
							if ((this.main != null) && (pSVar22 = this.main.pos, pSVar22 != null)) {
								value_02.y = fVar61 + fVar58;
								value_02.x = 0.405;
								value_02.z = -0.0015;
								System_Collections_Generic_List<Vector3>.set_Item(pSVar22,iVar11 + 2,value_02,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
								if ((this.main != null) && (pSVar22 = this.main.pos, pSVar22 != null)) {
									value_03.y = fVar61 + fVar58;
									value_03.x = 0.395;
									value_03.z = -0.0015;
									System_Collections_Generic_List<Vector3>.set_Item(pSVar22,iVar11 + 3,value_03,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
									if (this.barThumb != null) {
										fVar61 = this.barThumb.edge;
										uVar12 = 0;
										do {
											if ((this.main == null) || (pSVar23 = this.main.rect, pSVar23 == null)) goto LAB_02ca0bcc;
											value_04.y = fVar60;
											value_04.x = 0.01;
											lVar55 = (ulong)(uint)fVar61 << 0x20;
											value_04.z = (float)(int)lVar55;
											value_04.w = (float)(int)((ulong)lVar55 >> 0x20);
											System_Collections_Generic_List<Vector4>.set_Item(pSVar23,iVar11 + uVar12,value_04,  Method_System_Collections_Generic_List<Vector4>_set_Item__);
											if ((this.main == null) || (__this_02 = this.main.uv, __this_02 == null)) goto LAB_02ca0bcc;
											fVar4 = fVar60;
											if (uVar12 < 2) {
												fVar4 = 0.0;
											}
											fVar57 = 0.01;
											if (1 < uVar12 - 1) {
												fVar57 = 0.0;
											}
											value_06.y = fVar4;
											value_06.x = fVar57;
											System_Collections_Generic_List<Vector2>.set_Item(__this_02,iVar11 + uVar12,value_06,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
											uVar12 = uVar12 + 1;
										} while (uVar12 != 4);
										pWVar43 = this.barThumb;
										if (pWVar43 != null) {
											(pWVar43.pos).x = 0.4;
											(pWVar43.pos).y = fVar58;
											pWVar43 = this.barThumb;
											if (pWVar43 != null) {
												(pWVar43.size).x = 0.01;
												(pWVar43.size).y = fVar60;
												pWVar38 = this.main;
												if ((pWVar38 != null) && (pWVar38.mesh != null)) {
													UnityEngine_Mesh.SetVertices(pWVar38.mesh,pWVar38.pos);
													pWVar38 = this.main;
													if ((pWVar38 != null) && (pWVar38.mesh != null)) {
														UnityEngine_Mesh.SetUVs(pWVar38.mesh,0,pWVar38.uv);
														pWVar38 = this.main;
														if ((pWVar38 != null) && (pUVar24 = pWVar38.mesh, pUVar24 != null)) {
															pSVar23 = pWVar38.rect;
															uVar59 = FUN_0323519c(pSVar23, Method_UnityEngine_NoAllocHelpers_SafeLength<Vector4>__);
															pMVar27 = Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__;
															if (*(long *)(Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__ + 0x38) == 0) {
																func_0x02600a0c(&UnityEngine_Debug_TypeInfo,1,4,pSVar23,0,uVar59,0);
																func_0x02600a0c(&"The uv index is invalid. Must be in the range 0 to 7.");
																if (*(long *)(pMVar27 + 0x38) == 0) {
																	func_0x025e3510(pMVar27);
																}
															}
															uVar13 = FUN_05448fc0(1,0);
															FUN_03224c80(pUVar24,uVar13,0,4,pSVar23,0,uVar59,0, *(undefined8 *)(*(long *)(pMVar27 + 0x38) + 8));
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
		LAB_02ca0bcc:
				ThrowNullReferenceException();
			}
			pMVar27 = (ulong)(button - 0x1eU);
			if (5 < button - 0x1eU) {
				if (button != 0x28) {
					return;
				}
				if (this.wantGetDrafts != false) goto LAB_02ca5428;
				if (this.view != 1) {
					return;
				}
				pWVar50 = this.selected;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method = 0x0;
				bVar10 = UnityEngine_Object.op_Inequality(pWVar50,null);
				if (!bVar10) {
					return;
				}
				if (this.selected == null) goto LAB_02ca5770;
				pSVar51 = this.selected.id;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar51);
				pWVar50 = this.selected;
				if (bVar10) {
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = Wardraft_Arsenal_ArsenalStore.IsEquipped(pWVar50);
					if (bVar10) {
						return;
					}
					pWVar50 = this.selected;
					pMVar27 = extraout_x1_02;
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar27 = extraout_x1_03;
					}
					Wardraft_CargoPlane_ArsenalMirrorPanel.EquipBought(pWVar50,pMVar27);
					pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Confirm();
		LAB_02ca5678:
					fVar58 = 0.4;
					goto LAB_02ca5470;
				}
		LAB_02ca56c0:
				this.popItem = pWVar50;
				func_0x026009b8(&this.popItem);
				this.popOpen = true;
				this.popBusy = false;
				this.popClaim = false;
				Wardraft_CargoPlane_ArsenalMirrorPanel.ResetDrags(this,method_11);
				this.velocity = 0.0;
				pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Tick();
				Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar25,0.45,method);
				goto code_r0x02c97c74;
			}
			button = (int)(this.view == 1);
		}
		else {
			if (button != 0x34) {
				if (button == 0x33) {
					this.popOpen = false;
					this.popItem = 0x0;
					func_0x026009b8(&this.popItem,0);
					this.popClaim = false;
					pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Tick();
					fVar58 = 0.35;
		LAB_02ca5470:
					Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar25,fVar58,method);
				}
				else {
					if (button != 0x32) {
						return;
					}
					if (this.popClaim == false) {
						pIVar46 = this.popItem;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method = 0x0;
						bVar10 = UnityEngine_Object.op_Equality(pIVar46,null);
						if ((bVar10) || (this.popBusy != false)) {
							return;
						}
						this.popOpen = false;
						this.popBusy = true;
						this.popItem = 0x0;
						func_0x026009b8(&this.popItem,0);
						if ((pIVar46._1).byval_arg.bits == 6) {
							this.status = "OPENING THE STORE...";
							func_0x026009b8(&this.status);
							fVar58 = UnityEngine_Time.get_unscaledTime();
							this.statusUntil = fVar58 + 30.0;
							Wardraft_CargoPlane_ArsenalMirrorPanel.Layout(this,method_10);
							__this_06 =  func_0x02600c80(System_Action<DraftsStore_Outcome,_long>_TypeInfo);
							System_Action<Int32Enum,_long>.ctor(__this_06,this, (longlong) Method_Wardraft_CargoPlane_ArsenalMirrorPanel_<ConfirmPurchase>b__343_0__, 0x0);
							pIVar14 =  func_0x02600c80(Wardraft_Arsenal_DraftsStore_<>c__DisplayClass14_0_TypeInfo);
							System_Object.ctor(pIVar14);
							if (pIVar14 == null) {
		LAB_02c8d1dc:
								ThrowNullReferenceException();
							}
							pIVar44 = pIVar14 + 1;
							pIVar44.klass = pIVar46;
							func_0x026009b8(pIVar44,pIVar46);
							ppvVar47 = &pIVar14[1].monitor;
							*ppvVar47 = __this_06;
							func_0x026009b8(ppvVar47,__this_06);
							pIVar46 = pIVar44.klass;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar10 = UnityEngine_Object.op_Equality(pIVar46,null);
							if (!bVar10) {
								if (pIVar44.klass == null) goto LAB_02c8d1dc;
								bVar10 = System_String.IsNullOrEmpty(*(System_String_o **)&(pIVar44.klass._1).this_arg.bits);
								if (!bVar10) {
									method_00 = Wardraft_Arsenal_PurchaseErrors_TypeInfo;
									if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
										method_00 = func_0x02600b6c();
									}
									Wardraft_Arsenal_PurchaseErrors.Clear(method_00);
									pWVar16 = Wardraft_Arsenal_Economy_TypeInfo;
									if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
										pWVar16 = func_0x02600b6c();
									}
									bVar10 = Wardraft_Arsenal_Economy.get_Active(pWVar16);
									if (!bVar10) {
										pWVar16 = Wardraft_Arsenal_Economy_TypeInfo;
										if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
											pWVar16 = func_0x02600b6c();
										}
										bVar9 = Wardraft_Arsenal_Economy.get_ServerBacked(pWVar16);
										bVar10 = false;
										if (bVar9) {
											if (pIVar44.klass == null) goto LAB_02c8d1dc;
											pSVar51 = *(System_String_o **)&(pIVar44.klass._1).this_arg.bits;
											if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Arsenal_PurchaseErrors.Set("checkout",pSVar51,0,0,"the DRAFTS server is unreachable, try again in a minute",in_x5);
											pvVar30 = *ppvVar47;
											if (pvVar30 == (void *)0x0) {
												return;
											}
											UNRECOVERED_JUMPTABLE = *(code **)((long)pvVar30 + 0x18);
											uVar15 = *(undefined8 *)((long)pvVar30 + 0x40);
											uVar29 = *(undefined8 *)((long)pvVar30 + 0x28);
											uVar26 = 2;
											goto LAB_02c8cfec;
										}
									}
									pMVar27 = (ulong)bVar10;
									pWVar31 = Wardraft_Arsenal_DraftsStore_TypeInfo.static_fields;
									iVar11 = pWVar31._Busy_k__BackingField;
									if (cRam0000000005e0b631 == '\0') {
										pMVar27 = func_0x02600a0c(&Wardraft_Arsenal_DraftsStore_TypeInfo);
										cRam0000000005e0b631 = '\x01';
										pWVar31 = Wardraft_Arsenal_DraftsStore_TypeInfo.static_fields;
									}
									pWVar31._Busy_k__BackingField = iVar11 + 1;
									pWVar17 = Wardraft_Arsenal_DraftsStore.get_Current(pMVar27);
									if (pIVar44.klass != null) {
										uVar15 = *(undefined8 *)&(pIVar44.klass._1).this_arg.bits;
										__this_00 =  func_0x02600c80(System_Action<bool,_string,_bool,_string>_TypeInfo);
										System_Action<bool,_object,_bool,_object>.ctor(__this_00,pIVar14, (longlong) Method_Wardraft_Arsenal_DraftsStore_<>c__DisplayClass14_0_<Buy>b__0__, 0x0);
										if (pWVar17 != null) {
											pWVar32 = pWVar17.klass;
											uVar3._0_1_ = (pWVar32._2).rank;
											uVar3._1_1_ = (pWVar32._2).minimumAlignment;
											uVar33 = (ulong)uVar3;
											if (uVar33 != 0) {
												piVar41 = &((pWVar32._1).interfaceOffsets).offset;
												do {
													if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar41 + -2)).interfaceType == Wardraft_Arsenal_IConsumableStore_TypeInfo) {
														pVVar18 = pWVar32.vtable + *piVar41;
														goto LAB_02c8d1bc;
													}
													uVar33 = uVar33 - 1;
													piVar41 = piVar41 + 4;
												} while (uVar33 != 0);
											}
											pVVar18 = (VirtualInvokeData *) func_0x025e35b8(pWVar17,Wardraft_Arsenal_IConsumableStore_TypeInfo,0);
		LAB_02c8d1bc:
											(*pVVar18.methodPtr)(pWVar17,uVar15,__this_00,pVVar18.method);
											return;
										}
									}
									goto LAB_02c8d1dc;
								}
							}
							pvVar30 = *ppvVar47;
							if (pvVar30 == (void *)0x0) {
								return;
							}
							UNRECOVERED_JUMPTABLE = *(code **)((long)pvVar30 + 0x18);
							uVar15 = *(undefined8 *)((long)pvVar30 + 0x40);
							uVar29 = *(undefined8 *)((long)pvVar30 + 0x28);
							uVar26 = 3;
		LAB_02c8cfec:
							(*UNRECOVERED_JUMPTABLE)(uVar15,uVar26,0,uVar29);
							return;
						}
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar11 = Wardraft_Arsenal_ArsenalStore.Purchase(pIVar46);
						this.popBusy = false;
						if (iVar11 == 3) {
							pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Tick();
							Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar25,0.3,method);
							this.status = "ALREADY IN YOUR LOCKER";
							func_0x026009b8(&this.status);
							fVar58 = UnityEngine_Time.get_unscaledTime();
							fVar60 = 2.6;
						}
						else if (iVar11 == 0) {
							if ((pIVar46._1).byval_arg.bits != 5) {
								pMVar27 = extraout_x1_04;
								if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar27 = extraout_x1_05;
								}
								Wardraft_CargoPlane_ArsenalMirrorPanel.EquipBought(pIVar46,pMVar27);
							}
							pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Confirm();
							Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar25,0.5,method);
							method = 0x0;
							pSVar51 = System_String.Concat((pIVar46._1).byval_arg.data," IS IN YOUR LOCKER");
							this.status = pSVar51;
							func_0x026009b8(&this.status);
							fVar58 = UnityEngine_Time.get_unscaledTime();
							fVar60 = 3.0;
						}
						else {
							pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Deny();
							Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar25,0.4,method);
							ppSVar35 = &"CONNECT TO THE INTERNET TO BUY";
							if (iVar11 != 7) {
								ppSVar35 = &"NOT AVAILABLE";
							}
							ppSVar39 = &"NOT ENOUGH DRAFTS";
							if (iVar11 != 4) {
								ppSVar39 = ppSVar35;
							}
							this.status = *ppSVar39;
							func_0x026009b8(&this.status);
							fVar58 = UnityEngine_Time.get_unscaledTime();
							fVar60 = 2.6;
							this.wantGetDrafts = iVar11 == 4;
						}
						this.statusUntil = fVar58 + fVar60;
					}
					else {
						__this_04 =  func_0x02600c80(Wardraft_CargoPlane_ArsenalMirrorPanel_<>c__DisplayClass269_0_TypeInfo);
						Wardraft_CargoPlane_ArsenalMirrorPanel_<>c__DisplayClass269_0.ctor(__this_04);
						if (__this_04 == null) {
		LAB_02ca3194:
							ThrowNullReferenceException();
						}
						ppWVar37 = &__this_04.it;
						*ppWVar37 = this.popItem;
						func_0x026009b8(ppWVar37);
						this.popOpen = false;
						this.popItem = 0x0;
						func_0x026009b8(&this.popItem,0);
						this.popClaim = false;
						pWVar50 = *ppWVar37;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method = 0x0;
						bVar10 = UnityEngine_Object.op_Inequality(pWVar50,null);
						if (bVar10) {
							if (*ppWVar37 == null) goto LAB_02ca3194;
							pSVar51 = (*ppWVar37).id;
							if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar10 = Wardraft_Arsenal_Achievements.Claim(pSVar51);
							if (bVar10) {
								if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar52 = Wardraft_Arsenal_Achievements.All;
								__this_05 =  func_0x02600c80(System_Predicate<Achievements_Def>_TypeInfo);
								System_Predicate<Achievements_Def>.ctor(__this_05,__this_04, (longlong) Method_Wardraft_CargoPlane_ArsenalMirrorPanel_<>c__DisplayClass269_0_<ConfirmClaim>b__0__,null);
								pMVar27 = Method_System_Array_FindIndex<Achievements_Def>__;
								uVar12 = System_Array.FindIndex<Achievements_Def>(pWVar52,__this_05,  Method_System_Array_FindIndex<Achievements_Def>__);
								if (-1 < (int)uVar12) {
									pSVar53 = this.badgePopAt;
									fVar58 = UnityEngine_Time.get_unscaledTime();
									if (pSVar53 == null) goto LAB_02ca3194;
									pSVar53[uVar12] = fVar58;
								}
								pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Reward();
								Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar25,0.7,pMVar27);
								if (*ppWVar37 == null) goto LAB_02ca3194;
								method = 0x0;
								pSVar51 = System_String.Concat((*ppWVar37).displayName," BADGE IS IN YOUR LOCKER");
								this.status = pSVar51;
								func_0x026009b8(&this.status);
								fVar58 = UnityEngine_Time.get_unscaledTime();
								this.statusUntil = fVar58 + 3.0;
								goto code_r0x02c97c74;
							}
						}
						pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Deny();
						Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar25,0.4,method);
					}
				}
				goto code_r0x02c97c74;
			}
			this.popOpen = false;
			this.popItem = 0x0;
			func_0x026009b8(&this.popItem,0);
		LAB_02ca5428:
			button = 2;
			this.wantGetDrafts = false;
		LAB_02ca5434:
			pMVar27 = 0x0;
		}
		pMVar28 = pMVar27;
		if ((this.view == button) && (this.sub == (int)pMVar27)) {
			return;
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.EndTryOn(this,true,pMVar28);
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.TryOnEnds = Wardraft_CargoPlane_ArsenalMirrorPanel.TryOnEnds + 1;
		this.view = button;
		this.sub = (int)pMVar27;
		this.scroll = 0.0;
		this.velocity = 0.0;
		fVar58 = UnityEngine_Time.get_unscaledTime();
		this.switchAt = fVar58;
		this.selected = 0x0;
		func_0x026009b8(&this.selected,0);
		if (button != 1) {
			this.wantGetDrafts = false;
		}
		pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Tick();
		Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar25,0.35,pMVar28);
		Wardraft_CargoPlane_ArsenalMirrorPanel.Layout(this,method_09);
		pWVar45 = this.skinPreview;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar10 = UnityEngine_Object.op_Equality(pWVar45,null);
		if (bVar10) {
			return;
		}
		iVar11 = Wardraft_CargoPlane_ArsenalMirrorPanel.TabCategory(this,method_06);
		if (this.skinPreview == null) goto LAB_02c99818;
		bVar10 = Wardraft_CargoPlane_MirrorSkinPreview.get_Showing(this.skinPreview);
		if (bVar10) {
			if (this.skinPreview == null) goto LAB_02c99818;
			pWVar50 = this.skinPreview._Item_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar27 = 0x0;
			bVar10 = UnityEngine_Object.op_Equality(pWVar50,null);
			pWVar45 = this.skinPreview;
			if (bVar10) {
				if (pWVar45 == null) goto LAB_02c99818;
			}
			else {
				if ((pWVar45 == null) || (pWVar45._Item_k__BackingField == null)) goto LAB_02c99818;
				if (pWVar45._Item_k__BackingField.category == iVar11) goto LAB_02c99530;
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.Remember(this,pWVar45._Item_k__BackingField,pMVar27);
			if (this.skinPreview == null) goto LAB_02c99818;
			Wardraft_CargoPlane_MirrorSkinPreview.Hide(this.skinPreview);
		}
		LAB_02c99530:
		if (iVar11 == 4) {
			ppWVar37 = &this.lastGunSkin;
		LAB_02c9954c:
			pWVar50 = *ppWVar37;
		}
		else {
			if (iVar11 == 7) {
				ppWVar37 = &this.lastKnifeSkin;
				goto LAB_02c9954c;
			}
			pWVar50 = 0x0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar10 = UnityEngine_Object.op_Equality(pWVar50,null);
		if (bVar10) {
			if (iVar11 == 4) {
				pSVar51 = 0x0;
			}
			else {
				if (iVar11 != 7) goto LAB_02c997a0;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar51 = Wardraft_Arsenal_ArsenalStore.EquippedId(7);
			}
			__this_07 = this.shown;
			if (__this_07 != null) {
				iVar54 = 0;
				do {
					if (__this_07._size <= iVar54) {
		LAB_02c996c0:
						iVar54 = 0;
						goto LAB_02c996c4;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = UnityEngine_Object.op_Equality(pWVar50,null);
					__this_07 = this.shown;
					if (!bVar10) {
						if (__this_07 != null) goto LAB_02c996c0;
						break;
					}
					if (__this_07 == null) break;
					pUVar20 =  System_Collections_Generic_List<object>.get_Item(__this_07,iVar54,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar10 = UnityEngine_Object.op_Inequality(pUVar20,null);
					if (bVar10) {
						if ((this.shown == null) || (pIVar14 = System_Collections_Generic_List<object>.get_Item(this.shown,iVar54, Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar14 == null)) break;
						if (*(int *)&pIVar14[2].monitor == iVar11) {
							if ((this.shown == null) || (pIVar14 = System_Collections_Generic_List<object>.get_Item(this.shown, iVar54, Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar14 == null)) break;
							bVar10 = System_String.op_Equality(pIVar14[1].monitor,pSVar51);
							if (bVar10) {
								if (this.shown == null) break;
								pWVar50 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar54, Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
							}
						}
					}
					__this_07 = this.shown;
					iVar54 = iVar54 + 1;
					if (__this_07 == null) break;
				} while( true );
			}
		}
		else {
		LAB_02c997a0:
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Inequality(pWVar50,null);
			if (!bVar10) {
				return;
			}
			if (this.skinPreview != null) {
				bVar10 = Wardraft_CargoPlane_MirrorSkinPreview.get_Showing(this.skinPreview);
				if (bVar10) {
					return;
				}
				pWVar45 = this.skinPreview;
				if (pWVar45 != null) {
					pMVar27 = 0x0;
					pWVar21 = pWVar50;
					bVar10 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(pWVar50,pWVar21);
					if (!bVar10) {
						return;
					}
					Wardraft_CargoPlane_MirrorSkinPreview.EnsureLights(pWVar45,method_12);
					Wardraft_CargoPlane_MirrorSkinPreview.SetLights(pWVar45,true,pMVar27);
					if (pWVar50 != null) {
						ppSVar35 = &"Knife";
						if (pWVar50.category != 7) {
							ppSVar35 = &pWVar50.gunKey;
						}
						if (pWVar45.copies != null) {
							pSVar51 = *ppSVar35;
							pMVar27 = Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_TryGetValue__;
							System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pWVar45.copies, pSVar51,(Il2CppObject **)&stack0xffffffffffffffc8,  Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_TryGetValue__);
							value = Wardraft_CargoPlane_MirrorSkinPreview.Make(pWVar45,pSVar51,pWVar50.category == 7,pMVar27);
							if (value == null) {
								return;
							}
							if (pWVar45.copies != null) {
								System_Collections_Generic_Dictionary<object,_object>.set_Item(pWVar45.copies, pSVar51,value,  Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_set_Item__);
								pWVar45.shownCopy = value;
								func_0x026009b8();
								ppUVar49 = &pWVar45.shown;
								pUVar20 = *ppUVar49;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar10 = UnityEngine_Object.op_Inequality(pUVar20,null);
								if (bVar10) {
									if (value == null) goto LAB_02cb1a1c;
									pUVar20 = *ppUVar49;
									y = value.go;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar10 = UnityEngine_Object.op_Inequality(pUVar20,y);
									if (bVar10) {
										if (*ppUVar49 == null) goto LAB_02cb1a1c;
										UnityEngine_GameObject.SetActive(*ppUVar49,false);
									}
								}
								if (((value != null) && (value.skin != null)) && (Wardraft_Cosmetics_ItemSkin.SetSkin(value.skin,pWVar50.id), value != null)) {
									*ppUVar49 = value.go;
									func_0x026009b8(ppUVar49);
									if (*ppUVar49 != null) {
										bVar10 = UnityEngine_GameObject.get_activeSelf(*ppUVar49);
										if (!bVar10) {
											if (*ppUVar49 == null) goto LAB_02cb1a1c;
											UnityEngine_GameObject.SetActive(*ppUVar49,true);
											fVar58 = UnityEngine_Time.get_unscaledTime();
											pWVar45.shownAt = fVar58;
											pWVar45.angle = -35.0;
										}
										pWVar45._Item_k__BackingField = pWVar50;
										func_0x026009b8(&pWVar45._Item_k__BackingField,pWVar50);
										UnityEngine_Behaviour.set_enabled(pWVar45,true);
										Wardraft_CargoPlane_MirrorSkinPreview.Place(pWVar45,0.0,method_13);
										return;
									}
								}
							}
						}
					}
		LAB_02cb1a1c:
					ThrowNullReferenceException();
				}
			}
		}
		LAB_02c99818:
		ThrowNullReferenceException();
		while( true ) {
			pUVar20 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar54,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar10 = UnityEngine_Object.op_Inequality(pUVar20,null);
			if (bVar10) {
				if ((this.shown == null) || (pIVar14 = System_Collections_Generic_List<object>.get_Item(this.shown,iVar54,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar14 == null)) break;
				if (*(int *)&pIVar14[2].monitor == iVar11) {
					if (this.shown == null) break;
					pWVar21 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar54,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					bVar10 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(pWVar21);
					if (bVar10) {
						if (this.shown == null) break;
						pWVar50 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar54,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					}
				}
			}
			__this_07 = this.shown;
			iVar54 = iVar54 + 1;
			if (__this_07 == null) break;
		LAB_02c996c4:
			if (__this_07._size <= iVar54) goto LAB_02c997a0;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Equality(pWVar50,null);
			if (!bVar10) goto LAB_02c997a0;
			if (this.shown == null) break;
		}
		goto LAB_02c99818;
	}

	public static int TabId(ArsenalMirrorPanel.View v)
	{
		return v;
	}

	public static int SubId(int s)
	{
		return s + 0x1e;
	}

	public static int TileId(int i)
	{
		return i + 1000;
	}

	public int get_ShownCount()
	{
		undefined1 auVar1 [16];

		auVar1._8_8_ = method;
		auVar1._0_8_ = this;
		if (this.shown != null) {
			return this.shown._size;
		}
		ThrowNullReferenceException(auVar1._0_8_,auVar1._8_8_);
	}

	public ArsenalItemDefinition ShownItem(int i)
	{
		System_Collections_Generic_List_ArsenalItemDefinition__o *pSVar1;
		Wardraft_Arsenal_ArsenalItemDefinition_array *pWVar2;

		if (-1 < i) {
			pSVar1 = this.shown;
			if (i < pSVar1._size) {
				if ((uint)pSVar1._size <= (uint)i) {
					FUN_04b71db8(0,i,Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
				}
				pWVar2 = pSVar1._items;
				if (pWVar2 != null) {
					if ((uint)i < (uint)pWVar2.Length) {
						return pWVar2[i];
					}
					ThrowIndexOutOfRangeException();
				}
				ThrowNullReferenceException();
			}
		}
		return 0x0;
	}

	public ArsenalItemDefinition TileItem(int i)
	{
		System_Collections_Generic_List_ArsenalItemDefinition__o *pSVar1;
		System_Collections_Generic_List_ArsenalMirrorPanel_El__o *__this_00;
		Il2CppObject *pIVar2;
		Wardraft_Arsenal_ArsenalItemDefinition_array *pWVar3;

		if (-1 < i) {
			__this_00 = this.tiles;
			if (__this_00 == null) {
		LAB_02ca5e4c:
				ThrowNullReferenceException();
			}
			if (i < __this_00._size) {
				pIVar2 = System_Collections_Generic_List<object>.get_Item(__this_00,i,  Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__);
				if (pIVar2 == null) goto LAB_02ca5e4c;
				if (*(char *)((long)&pIVar2[1].monitor + 1) != '\0') {
					if (-1 < i) {
						pSVar1 = this.shown;
						if (i < pSVar1._size) {
							if ((uint)pSVar1._size <= (uint)i) {
								FUN_04b71db8(0,i, Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
							}
							pWVar3 = pSVar1._items;
							if (pWVar3 != null) {
								if ((uint)i < (uint)pWVar3.Length) {
									return pWVar3[i];
								}
								ThrowIndexOutOfRangeException();
							}
							ThrowNullReferenceException();
						}
					}
					return 0x0;
				}
			}
		}
		return 0x0;
	}

	public int RevealItem(int i)
	{
		int iVar1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		float fVar2;
		float fVar3;
		float fVar4;

		method_00 = (ulong)(uint)i;
		if (i < 0) {
			return -1;
		}
		if (this.shown._size <= i) {
			return -1;
		}
		fVar4 = this.scroll;
		fVar2 = (float)((uint)i >> 2) * 0.215;
		if (fVar4 <= fVar2) {
			fVar3 = fVar2 + 0.215;
			fVar2 = fVar4;
			if (fVar3 <= fVar4 + 0.43) goto LAB_02ca5ee8;
			fVar2 = fVar3 + -0.43;
		}
		this.scroll = fVar2;
		LAB_02ca5ee8:
		iVar1 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_00);
		fVar4 = (float)iVar1 * 0.215 + -0.43;
		if (fVar4 <= 0.0) {
			fVar4 = 0.0;
		}
		if (fVar2 <= fVar4) {
			fVar4 = fVar2;
		}
		if (fVar2 < 0.0) {
			fVar4 = 0.0;
		}
		this.scroll = fVar4;
		this.velocity = 0.0;
		Wardraft_CargoPlane_ArsenalMirrorPanel.ApplyScroll(this,true,method);
		return i;
	}

	public float TileVisibleFraction(int i)
	{
		System_Collections_Generic_List_ArsenalMirrorPanel_El__o *__this_00;
		Il2CppObject *pIVar1;
		float fVar2;
		float fVar3;
		float fVar4;

		if (i < 0) {
			return 0.0;
		}
		__this_00 = this.tiles;
		if (__this_00 != null) {
			if (__this_00._size <= i) {
				return 0.0;
			}
			pIVar1 = System_Collections_Generic_List<object>.get_Item(__this_00,i,  Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__);
			if (pIVar1 != null) {
				if (*(char *)((long)&pIVar1[1].monitor + 1) == '\0') {
					return 0.0;
				}
				if (((this.tiles != null) && (pIVar1 = System_Collections_Generic_List<object>.get_Item(this.tiles,i,  Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__), pIVar1 != null)) && (this.tiles != null)) {
					fVar3 = *(float *)&pIVar1[2].klass;
					fVar4 = this.scroll;
					pIVar1 = System_Collections_Generic_List<object>.get_Item(this.tiles,i,  Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__);
					if (pIVar1 != null) {
						fVar3 = fVar3 + fVar4;
						fVar2 = *(float *)&pIVar1[2].monitor * 0.5;
						fVar4 = fVar3 - fVar2;
						if (fVar4 <= -0.215) {
							fVar4 = -0.215;
						}
						fVar3 = (float)NEON_fminnm(fVar3 + fVar2,0x3e5c28f6);
						fVar3 = (fVar3 - fVar4) / *(float *)&pIVar1[2].monitor;
						if (fVar3 < 0.0) {
							return 0.0;
						}
						if (fVar3 <= 1.0) {
							return fVar3;
						}
						return 1.0;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void TestScrollTo(float s)
	{
		long lVar1;
		float fVar2;
		undefined1 auVar3 [12];
		bool bVar4;
		int iVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		System_Collections_Generic_List_Vector3__o *pSVar8;
		System_Collections_Generic_List_Vector4__o *pSVar9;
		System_Collections_Generic_List_Vector2__o *__this_00;
		UnityEngine_Mesh_o *pUVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar11;
		MethodInfo *method_00;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar12;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar13;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar14;
		UnityEngine_Transform_o *x;
		uint uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector4_o value_03;
		UnityEngine_Vector2_o value_04;

		iVar5 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method);
		this.velocity = 0.0;
		fVar17 = (float)iVar5 * 0.215 + -0.43;
		if (fVar17 <= 0.0) {
			fVar17 = 0.0;
		}
		if (s <= fVar17) {
			fVar17 = s;
		}
		if (s < 0.0) {
			fVar17 = 0.0;
		}
		this.scroll = fVar17;
		this.shownScroll = this.scroll;
		x = this.scrollRoot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(x,null);
		pMVar11 = extraout_x1;
		if (bVar4) {
			if (this.scrollRoot == null) goto LAB_02ca0bcc;
			auVar3._4_8_ = 0;
			auVar3._0_4_ = this.scroll;
			UnityEngine_Transform.set_localPosition(this.scrollRoot,(UnityEngine_Vector3_o)(auVar3 << 0x20));
			pMVar11 = extraout_x1_00;
		}
		iVar5 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,pMVar11);
		fVar17 = (float)iVar5 * 0.215 + -0.43;
		if (fVar17 <= 0.0) {
			fVar17 = 0.0;
		}
		if (fVar17 <= 0.001) {
			bVar4 = false;
		}
		else {
			bVar4 = this.popOpen == false;
		}
		pWVar12 = this.barTrack;
		if (pWVar12 == null) goto LAB_02ca0bcc;
		pWVar14 = this.barThumb;
		if (pWVar12.on == bVar4) {
			if (pWVar14 == null) goto LAB_02ca0bcc;
			if (pWVar14.on != bVar4) goto LAB_02ca093c;
		}
		else {
			if (pWVar14 == null) goto LAB_02ca0bcc;
		LAB_02ca093c:
			pWVar14.on = bVar4;
			pWVar12.on = bVar4;
			Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,method_00);
		}
		if (bVar4 == false) {
			return;
		}
		if (this.barThumb != null) {
			iVar5 = this.barThumb.v;
			if (iVar5 < 0) {
				return;
			}
			if ((this.main != null) && (pSVar8 = this.main.pos, pSVar8 != null)) {
				fVar18 = (0.43 / (fVar17 + 0.43)) * 0.43;
				if (fVar18 <= 0.04) {
					fVar18 = 0.04;
				}
				fVar19 = fVar18 * 0.5;
				fVar17 = (0.215 - fVar19) - (0.43 - fVar18) * (this.scroll / fVar17);
				value.y = fVar17 - fVar19;
				value.x = 0.395;
				value.z = -0.0015;
				System_Collections_Generic_List<Vector3>.set_Item(pSVar8,iVar5,value, Method_System_Collections_Generic_List<Vector3>_set_Item__);
				if ((this.main != null) && (pSVar8 = this.main.pos, pSVar8 != null))
				{
					value_00.y = fVar17 - fVar19;
					value_00.x = 0.405;
					value_00.z = -0.0015;
					System_Collections_Generic_List<Vector3>.set_Item(pSVar8,iVar5 + 1,value_00, Method_System_Collections_Generic_List<Vector3>_set_Item__);
					if ((this.main != null) && (pSVar8 = this.main.pos, pSVar8 != null)) {
						value_01.y = fVar19 + fVar17;
						value_01.x = 0.405;
						value_01.z = -0.0015;
						System_Collections_Generic_List<Vector3>.set_Item(pSVar8,iVar5 + 2,value_01,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
						if ((this.main != null) && (pSVar8 = this.main.pos, pSVar8 != null)) {
							value_02.y = fVar19 + fVar17;
							value_02.x = 0.395;
							value_02.z = -0.0015;
							System_Collections_Generic_List<Vector3>.set_Item(pSVar8,iVar5 + 3,value_02,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
							if (this.barThumb != null) {
								fVar19 = this.barThumb.edge;
								uVar15 = 0;
								do {
									if ((this.main == null) || (pSVar9 = this.main.rect, pSVar9 == null)) goto LAB_02ca0bcc;
									value_03.y = fVar18;
									value_03.x = 0.01;
									lVar1 = (ulong)(uint)fVar19 << 0x20;
									value_03.z = (float)(int)lVar1;
									value_03.w = (float)(int)((ulong)lVar1 >> 0x20);
									System_Collections_Generic_List<Vector4>.set_Item(pSVar9,iVar5 + uVar15,value_03,  Method_System_Collections_Generic_List<Vector4>_set_Item__);
									if ((this.main == null) || (__this_00 = this.main.uv, __this_00 == null)) goto LAB_02ca0bcc;
									fVar2 = fVar18;
									if (uVar15 < 2) {
										fVar2 = 0.0;
									}
									fVar16 = 0.01;
									if (1 < uVar15 - 1) {
										fVar16 = 0.0;
									}
									value_04.y = fVar2;
									value_04.x = fVar16;
									System_Collections_Generic_List<Vector2>.set_Item(__this_00,iVar5 + uVar15,value_04,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
									uVar15 = uVar15 + 1;
								} while (uVar15 != 4);
								pWVar12 = this.barThumb;
								if (pWVar12 != null) {
									(pWVar12.pos).x = 0.4;
									(pWVar12.pos).y = fVar17;
									pWVar12 = this.barThumb;
									if (pWVar12 != null) {
										(pWVar12.size).x = 0.01;
										(pWVar12.size).y = fVar18;
										pWVar13 = this.main;
										if ((pWVar13 != null) && (pWVar13.mesh != null)) {
											UnityEngine_Mesh.SetVertices(pWVar13.mesh,pWVar13.pos);
											pWVar13 = this.main;
											if ((pWVar13 != null) && (pWVar13.mesh != null)) {
												UnityEngine_Mesh.SetUVs(pWVar13.mesh,0,pWVar13.uv);
												pWVar13 = this.main;
												if ((pWVar13 != null) && (pUVar10 = pWVar13.mesh, pUVar10 != null)) {
													pSVar9 = pWVar13.rect;
													uVar7 = FUN_0323519c(pSVar9, Method_UnityEngine_NoAllocHelpers_SafeLength<Vector4>__);
													pMVar11 = Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__;
													if (*(long *)(Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__ + 0x38) == 0) {
														func_0x02600a0c(&UnityEngine_Debug_TypeInfo,1,4,pSVar9,0,uVar7,0);
														func_0x02600a0c(&"The uv index is invalid. Must be in the range 0 to 7.");
														if (*(long *)(pMVar11 + 0x38) == 0) {
															func_0x025e3510(pMVar11);
														}
													}
													uVar6 = FUN_05448fc0(1,0);
													FUN_03224c80(pUVar10,uVar6,0,4,pSVar9,0,uVar7,0, *(undefined8 *)(*(long *)(pMVar11 + 0x38) + 8));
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
		LAB_02ca0bcc:
		ThrowNullReferenceException();
	}

	public void TestFling(float v)
	{
		this.velocity = v;
		return;
	}

	public string TileSubText(int i)
	{
		bool bVar1;
		System_Collections_Generic_List_ArsenalMirrorPanel_El__o *__this_00;
		Il2CppObject *pIVar2;
		long *plVar3;
		System_String_o *pSVar4;
		UnityEngine_Object_o *x;

		if (i < 0) {
			return "";
		}
		__this_00 = this.tiles;
		if (__this_00 != null) {
			if (__this_00._size <= i) {
				return "";
			}
			pIVar2 = System_Collections_Generic_List<object>.get_Item(__this_00,i,  Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__);
			if (pIVar2 != null) {
				x = pIVar2[6].monitor;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (!bVar1) {
					return "";
				}
				if (((this.tiles != null) && (pIVar2 = System_Collections_Generic_List<object>.get_Item(this.tiles,i,  Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__), pIVar2 != null)) && (plVar3 = pIVar2[6].monitor, plVar3 != (long *)0x0)) {
					pSVar4 =  (**(code **)(*plVar3 + 0x548))(plVar3,*(undefined8 *)(*plVar3 + 0x550));
					return pSVar4;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public string TileLabelText(int i)
	{
		bool bVar1;
		System_Collections_Generic_List_ArsenalMirrorPanel_El__o *__this_00;
		Il2CppObject *pIVar2;
		System_String_o *pSVar3;
		void *pvVar4;
		Il2CppClass *pIVar5;

		if (i < 0) {
			return "";
		}
		__this_00 = this.tiles;
		if (__this_00 != null) {
			if (__this_00._size <= i) {
				return "";
			}
			pIVar2 = System_Collections_Generic_List<object>.get_Item(__this_00,i,  Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__);
			if (pIVar2 != null) {
				pIVar5 = pIVar2[6].klass;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pIVar5,null);
				if (!bVar1) {
					return "";
				}
				if (((this.tiles != null) && (pIVar2 = System_Collections_Generic_List<object>.get_Item(this.tiles,i,  Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>_get_Item__), pIVar2 != null)) && (pIVar5 = pIVar2[6].klass, pIVar5 != null)) {
					pvVar4 = (pIVar5._1).image;
					pSVar3 =  (**(code **)((long)pvVar4 + 0x548))(pIVar5,*(undefined8 *)((long)pvVar4 + 0x550));
					return pSVar3;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public string get_MessageText()
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		TMPro_TextMeshPro_o *pTVar3;

		pTVar3 = this.message;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pTVar3,null);
		if (!bVar1) {
			return "";
		}
		if ((this.message != null) && (__this_00 = UnityEngine_Component.get_gameObject(this.message), __this_00 != null)) {
			bVar1 = UnityEngine_GameObject.get_activeSelf(__this_00);
			if (!bVar1) {
				return "";
			}
			pTVar3 = this.message;
			if (pTVar3 != null) {
				pSVar2 =  (*(pTVar3.klass.vtable)._65_get_text.methodPtr) (pTVar3,(pTVar3.klass.vtable)._65_get_text.method);
				return pSVar2;
			}
		}
		ThrowNullReferenceException();
	}

	public string get_ActionText()
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar3;
		TMPro_TextMeshPro_o *pTVar4;

		pWVar3 = this.actionEl;
		if (pWVar3 == null) {
		LAB_02ca6484:
			ThrowNullReferenceException();
		}
		if (pWVar3.on != false) {
			pTVar4 = pWVar3.label;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pTVar4,null);
			if (bVar1) {
				if ((this.actionEl != null) && (pTVar4 = this.actionEl.label, pTVar4 != null)) {
					pSVar2 =  (*(pTVar4.klass.vtable)._65_get_text.methodPtr) (pTVar4,(pTVar4.klass.vtable)._65_get_text.method);
					return pSVar2;
				}
				goto LAB_02ca6484;
			}
		}
		return "";
	}

	public string get_PopupNoteText()
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		TMPro_TextMeshPro_o *pTVar3;

		if (this.popOpen != false) {
			pTVar3 = this.popNote;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pTVar3,null);
			if (bVar1) {
				pTVar3 = this.popNote;
				if (pTVar3 != null) {
					pSVar2 =  (*(pTVar3.klass.vtable)._65_get_text.methodPtr) (pTVar3,(pTVar3.klass.vtable)._65_get_text.method);
					return pSVar2;
				}
				ThrowNullReferenceException();
			}
		}
		return "";
	}

	public bool get_PopupHasConfirm()
	{
		bool bVar1;

		if (this.popOpen == false) {
			bVar1 = false;
		}
		else {
			bVar1 = this.popConfirm.on != false;
		}
		return bVar1;
	}

	private void Press(int button)
	{
		uint uVar1;
		uint uVar2;
		ushort uVar3;
		float fVar4;
		undefined1 auVar5 [12];
		undefined1 auVar6 [12];
		ulonglong uVar7;
		Wardraft_CargoPlane_ArsenalMirrorPanel_c *pWVar8;
		bool bVar9;
		bool bVar10;
		int iVar11;
		uint uVar12;
		undefined4 uVar13;
		Il2CppObject *pIVar14;
		undefined8 uVar15;
		Wardraft_Arsenal_PurchaseErrors_c *method_00;
		Wardraft_Arsenal_Economy_c *pWVar16;
		Wardraft_Arsenal_IConsumableStore_o *pWVar17;
		System_Action_T1__T2__T3__T4__o *__this_00;
		VirtualInvokeData *pVVar18;
		UnityEngine_Transform_o *pUVar19;
		UnityEngine_RectTransform_o *__this_01;
		UnityEngine_Object_o *pUVar20;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar21;
		System_Collections_Generic_List_Vector3__o *pSVar22;
		System_Collections_Generic_List_Vector4__o *pSVar23;
		System_Collections_Generic_List_Vector2__o *__this_02;
		UnityEngine_Mesh_o *pUVar24;
		Wardraft_Arsenal_ArsenalCatalog_o *__this_03;
		Wardraft_CargoPlane_ArsenalMirrorPanel___c__DisplayClass269_0_o *__this_04;
		System_Predicate_Achievements_Def__o *__this_05;
		UnityEngine_AudioClip_o *pUVar25;
		System_Action_T1__T2__o *__this_06;
		Wardraft_CargoPlane_MirrorSkinPreview_Copy_o *value;
		undefined8 uVar26;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *pMVar27;
		MethodInfo *extraout_x1;
		MethodInfo *method_06;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *method_09;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_10;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_11;
		Wardraft_Arsenal_ArsenalItemDefinition_o *extraout_x1_06;
		MethodInfo *method_12;
		MethodInfo *method_13;
		System_String_o *method_14;
		MethodInfo *pMVar28;
		undefined8 uVar29;
		code *UNRECOVERED_JUMPTABLE;
		MethodInfo *in_x5;
		void *pvVar30;
		Wardraft_Arsenal_DraftsStore_StaticFields *pWVar31;
		Wardraft_Arsenal_IConsumableStore_c *pWVar32;
		ulong uVar33;
		System_String_array *pSVar34;
		System_String_o **ppSVar35;
		Wardraft_CargoPlane_ArsenalMirrorPanel_StaticFields *pWVar36;
		Wardraft_Arsenal_ArsenalItemDefinition_o **ppWVar37;
		System_Collections_Generic_List_ArsenalItemDefinition__o *__this_07;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar38;
		System_String_o **ppSVar39;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar40;
		int *piVar41;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar42;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar43;
		Il2CppObject *pIVar44;
		Wardraft_CargoPlane_MirrorSkinPreview_o *pWVar45;
		Il2CppClass *pIVar46;
		void **ppvVar47;
		TMPro_TextMeshPro_o *pTVar48;
		UnityEngine_GameObject_o **ppUVar49;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar50;
		System_String_o *pSVar51;
		Wardraft_Arsenal_Achievements_Def_array *pWVar52;
		System_Single_array *pSVar53;
		int iVar54;
		UnityEngine_Object_o *y;
		long lVar55;
		uint uVar56;
		float fVar57;
		float fVar58;
		undefined4 uVar59;
		float fVar60;
		float fVar61;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o value_03;
		UnityEngine_Vector4_o value_04;
		UnityEngine_Vector2_o value_05;
		UnityEngine_Vector2_o value_06;

		if (this.popOpen == false) {
			if ((uint)button < 3) goto LAB_02ca5434;
			if (0x3b < button) {
				if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar52 = Wardraft_Arsenal_Achievements.All;
				if (pWVar52 == null) {
		LAB_02ca5770:
					ThrowNullReferenceException();
				}
				if (button < *(int *)(pWVar52 + 0x18) + 0x3c) {
					if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar52 = Wardraft_Arsenal_Achievements.All;
						if (pWVar52 == null) goto LAB_02ca5770;
					}
					pSVar51 = *(System_String_o **)(pWVar52 + (ulong)(button - 0x3cU) * 0x28 + 0x20);
					__this_03 = Wardraft_Arsenal_ArsenalCatalog.Get();
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar10 = UnityEngine_Object.op_Inequality(__this_03,null);
					pWVar50 = 0x0;
					if (bVar10) {
						pWVar50 = Wardraft_Arsenal_ArsenalCatalog.Find(__this_03,pSVar51);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method = 0x0;
					bVar10 = UnityEngine_Object.op_Equality(pWVar50,null);
					if (bVar10) {
						return;
					}
					if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = Wardraft_Arsenal_Achievements.Complete(pSVar51);
					if (!bVar10) {
						return;
					}
					if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = Wardraft_Arsenal_Achievements.IsClaimed(pSVar51);
					if (bVar10) {
						return;
					}
					this.popItem = pWVar50;
					func_0x026009b8(&this.popItem,pWVar50);
					this.popOpen = true;
					this.popBusy = false;
					this.popClaim = true;
					Wardraft_CargoPlane_ArsenalMirrorPanel.ResetDrags(this,method_08);
					this.velocity = 0.0;
					pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Tick();
					Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar25,0.45,method);
				}
				else {
					if (button < 1000) {
						return;
					}
					if (this.tiles == null) goto LAB_02ca5770;
					if (this.tiles._size + 1000 <= button) {
						return;
					}
					pWVar50 = Wardraft_CargoPlane_ArsenalMirrorPanel.TileItem(this,button + -1000,method);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					method = 0x0;
					bVar10 = UnityEngine_Object.op_Equality(pWVar50,null);
					if (bVar10) {
						return;
					}
					if (this.view == 1) {
						this.selected = pWVar50;
						func_0x026009b8(&this.selected,pWVar50);
						this.wantGetDrafts = false;
						if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar10 = Wardraft_Cosmetics_CosmeticPreview.TryOn(pWVar50);
						if ((!bVar10) && (bVar10 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(pWVar50), bVar10)) {
							pWVar45 = this.skinPreview;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							method = 0x0;
							bVar10 = UnityEngine_Object.op_Inequality(pWVar45,null);
							if (bVar10) {
								if (this.skinPreview == null) goto LAB_02ca5770;
								method = 0x0;
								Wardraft_CargoPlane_MirrorSkinPreview.Show(this.skinPreview,pWVar50);
							}
						}
						pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Tick();
						goto LAB_02ca5678;
					}
					if (this.view != 0) {
						if (0 < Wardraft_Arsenal_DraftsStore._Busy_k__BackingField) {
							return;
						}
						goto LAB_02ca56c0;
					}
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar11 = Wardraft_Arsenal_ArsenalStore.Toggle(pWVar50);
					if (iVar11 == 0) {
						pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Confirm();
					}
					else {
						pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Deny();
					}
					Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar25,0.4,method);
					if (pWVar50 == null) goto LAB_02ca5770;
					iVar11 = pWVar50.category;
					if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Cosmetics_CosmeticPreview.Forget(iVar11);
					bVar10 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(pWVar50);
					if (bVar10) {
						pWVar45 = this.skinPreview;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method = 0x0;
						bVar10 = UnityEngine_Object.op_Inequality(pWVar45,null);
						if (bVar10) {
							if (this.skinPreview == null) goto LAB_02ca5770;
							method = 0x0;
							Wardraft_CargoPlane_MirrorSkinPreview.Show(this.skinPreview,pWVar50);
						}
					}
				}
		code_r0x02c97c74:
				pWVar42 = this.tabs;
				if (pWVar42 == null) goto LAB_02c985bc;
				uVar7 = pWVar42.Length;
				uVar33 = 0;
				do {
					if ((uint)uVar7 <= uVar33) goto LAB_02c985c0;
					pWVar43 = pWVar42[uVar33];
					if (pWVar43 == null) goto LAB_02c985bc;
					uVar12 = this.view;
					bVar10 = uVar33 == uVar12;
					fVar60 = *(float *)(&UNK_01156600 /* constant table: float[] {0.05, 0.16, 0.05, 0.25} or int[] {1028443341, 1042536202, 1028443341, 1048576000} */ + (ulong)bVar10 * 4);
					uVar33 = uVar33 + 1;
					fVar58 = 1.25;
					if (!bVar10) {
						fVar58 = 0.6;
					}
					pWVar43.selected = bVar10;
					pWVar43.fill = fVar60;
					pWVar43.edge = fVar58;
				} while (uVar33 != 3);
				lVar55 = 4;
				do {
					uVar56 = (int)lVar55 - 4;
					bVar10 = uVar12 == 0;
					if (uVar12 == 1) {
						if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar34 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
						if (pSVar34 == null) goto LAB_02c985bc;
						bVar10 = (int)uVar56 < (int)pSVar34.Length;
					}
					pWVar42 = this.subs;
					if (pWVar42 == null) goto LAB_02c985bc;
					if ((uint)pWVar42.Length <= uVar56) goto LAB_02c985c0;
					pWVar43 = pWVar42[lVar55 + -4];
					if (pWVar43 == null) goto LAB_02c985bc;
					pWVar43.on = bVar10;
					if (bVar10 == false) {
						bVar9 = false;
					}
					else {
						bVar9 = uVar56 == this.sub;
					}
					fVar60 = *(float *)(&UNK_011579b0 /* constant table: float[] {0.18, 0.04, 0.22, 1.4} or int[] {1043878380, 1025758986, 1046562734, 1068708659} */ + (ulong)!bVar9 * 4);
					fVar58 = 0.5;
					if (bVar9) {
						fVar58 = 1.2;
					}
					pWVar43.selected = bVar9;
					pTVar48 = pWVar43.label;
					pWVar43.fill = fVar60;
					pWVar43.edge = fVar58;
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar48,bVar10,method);
					if (bVar10 != false) {
						pWVar42 = this.subs;
						if (pWVar42 == null) goto LAB_02c985bc;
						if ((uint)pWVar42.Length <= uVar56) goto LAB_02c985c0;
						if (pWVar42[lVar55 + -4] == null) goto LAB_02c985bc;
						pTVar48 = pWVar42[lVar55 + -4].label;
						if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (uVar12 == 1) {
							pSVar34 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
						}
						else {
							pSVar34 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
						}
						if (pSVar34 == null) goto LAB_02c985bc;
						if ((uint)pSVar34.Length <= uVar56) goto LAB_02c985c0;
						if (pTVar48 == null) goto LAB_02c985bc;
						method = 0x1;
						TMPro_TMP_Text.SetText(pTVar48,pSVar34[lVar55 + -4],true);
					}
					lVar55 = lVar55 + 1;
				} while ((int)lVar55 != 10);
				if (this.view == 1) {
					pTVar48 = this.title;
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar34 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
					if (pSVar34 == null) goto LAB_02c985bc;
					uVar56 = (uint)pSVar34.Length;
					uVar2 = this.sub;
					uVar12 = uVar56 - 1;
					if ((int)uVar2 <= (int)uVar12) {
						uVar12 = uVar2;
					}
					uVar1 = 0;
					if (-1 < (int)uVar2) {
						uVar1 = uVar12;
					}
					if (uVar56 <= uVar1) {
		LAB_02c985c0:
						ThrowIndexOutOfRangeException();
					}
					ppSVar35 = pSVar34.m_Items + (long)(int)uVar1 + -4;
					ppSVar39 = &"STORE  -  ";
		LAB_02c97fe8:
					pSVar51 = System_String.Concat(*ppSVar39,ppSVar35[4]);
				}
				else {
					if (this.view == 0) {
						pTVar48 = this.title;
						if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar34 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
						if (pSVar34 == null) goto LAB_02c985bc;
						if ((uint)pSVar34.Length <= (uint)this.sub) goto LAB_02c985c0;
						ppSVar35 = pSVar34.m_Items + (long)this.sub + -4;
						ppSVar39 = &"LOCKER  -  ";
						goto LAB_02c97fe8;
					}
					pTVar48 = this.title;
					pSVar51 = "DRAFTS";
				}
				if (pTVar48 == null) goto LAB_02c985bc;
				method_14 = 0x1;
				TMPro_TMP_Text.SetText(pTVar48,pSVar51,true);
				Wardraft_CargoPlane_ArsenalMirrorPanel.Fill(this,method_01);
				Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutTiles(this,method_02);
				Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutBadges(this,method_03);
				fVar60 = this.scroll;
				iVar11 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_04);
				fVar58 = (float)iVar11 * 0.215 + -0.43;
				if (fVar58 <= 0.0) {
					fVar58 = 0.0;
				}
				if (fVar60 <= fVar58) {
					fVar58 = fVar60;
				}
				if (fVar60 < 0.0) {
					fVar58 = 0.0;
				}
				this.scroll = fVar58;
				if ((this.status == null) || (fVar58 = UnityEngine_Time.get_unscaledTime(), this.statusUntil <= fVar58)) {
					if (this.shown == null) goto LAB_02c985bc;
					if (this.shown._size == 0) {
						if (this.view == 0) {
							ppSVar35 = &"NOTHING HERE YET";
						}
						else if (this.view == 1) {
							if (this.sub == 5) goto LAB_02c980bc;
							ppSVar35 = &"COMING SOON";
						}
						else {
							ppSVar35 = &"OPENING SOON";
						}
						goto LAB_02c98100;
					}
		LAB_02c980bc:
					pTVar48 = this.message;
		LAB_02c98194:
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar48,false,method_14);
				}
				else {
					ppSVar35 = &this.status;
		LAB_02c98100:
					pSVar51 = *ppSVar35;
					pTVar48 = this.message;
					if (pSVar51 == null) goto LAB_02c98194;
					bVar10 = this.popOpen;
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar48,bVar10 != true,method_14);
					if (this.message == null) goto LAB_02c985bc;
					method_14 = 0x1;
					TMPro_TMP_Text.SetText(this.message,pSVar51,true);
					if (this.message == null) goto LAB_02c985bc;
					pUVar19 = TMPro_TextMeshPro.get_transform(this.message);
					if (this.shown == null) goto LAB_02c985bc;
					bVar10 = this.view != 1;
					if (this.shown._size == 0) {
						if (bVar10) {
							uVar59 = 0x3ca3d70a;
						}
						else {
							uVar59 = *(undefined4 *)(&UNK_01156ec8 /* constant table: float[] {0.02, -0.229, -0.18, 0.18} or int[] {1017370378, -1100316934, -1103605268, 1043878380} */ + (ulong)(this.sub == 5) * 4);
						}
					}
					else if ((bVar10) || (this.sub != 5)) {
						uVar59 = 0xbe71a9fc;
					}
					else {
						uVar59 = 0xbe6a7efa;
					}
					if (pUVar19 == null) goto LAB_02c985bc;
					auVar6._4_4_ = 0xbb83126f;
					auVar6._0_4_ = uVar59;
					auVar6._8_4_ = 0;
					UnityEngine_Transform.set_localPosition(pUVar19,(UnityEngine_Vector3_o)(auVar6 << 0x20));
					if (this.shown == null) goto LAB_02c985bc;
					if (this.shown._size == 0) {
						if (this.view == 1) {
							bVar10 = this.sub == 5;
						}
						else {
							bVar10 = false;
						}
						bVar10 = (bool)(bVar10 ^ 1);
					}
					else {
						bVar10 = false;
					}
					if (this.message == null) goto LAB_02c985bc;
					__this_01 = TMPro_TMP_Text.get_rectTransform(this.message);
					if (__this_01 == null) goto LAB_02c985bc;
					fVar58 = *(float *)(&UNK_01156aa8 /* constant table: float[] {0.05, 0.03, -0.6, 0.56} or int[] {1028443341, 1022739087, -1088841318, 1057971241} */ + (ulong)!bVar10 * 4);
					value_05.y = fVar58;
					value_05.x = 0.78;
					UnityEngine_RectTransform.set_sizeDelta(__this_01,value_05);
					if (this.message == null) goto LAB_02c985bc;
					TMPro_TMP_Text.set_fontSizeMax(this.message,fVar58 * 7.2);
				}
				pSVar51 = "GET DRAFTS";
				if (this.wantGetDrafts == false) {
					if (this.view == 1) {
						pWVar50 = this.selected;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_14 = 0x0;
						bVar10 = UnityEngine_Object.op_Inequality(pWVar50,null);
						if ((bVar10) && ((this.view != 1 || (this.sub != 5)))) {
							if (this.selected == null) goto LAB_02c985bc;
							pSVar51 = this.selected.id;
							if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar10 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar51);
							pWVar50 = this.selected;
							if (bVar10) {
								if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar10 = Wardraft_Arsenal_ArsenalStore.IsEquipped(pWVar50);
								ppSVar35 = &"EQUIPPED";
								if (!bVar10) {
									ppSVar35 = &"EQUIP";
								}
								pSVar51 = *ppSVar35;
								goto LAB_02c982a0;
							}
							if (pWVar50 == null) goto LAB_02c985bc;
							pSVar51 = Wardraft_Arsenal_Wallet.Format((long)pWVar50.price);
							method_14 = " DRAFTS";
							pSVar51 = System_String.Concat("BUY  ",pSVar51," DRAFTS");
							bVar10 = true;
							goto LAB_02c982a4;
						}
					}
					pWVar43 = this.actionEl;
					bVar10 = false;
		LAB_02c9834c:
					if (pWVar43 == null) goto LAB_02c985bc;
					pWVar43.on = false;
				}
				else {
		LAB_02c982a0:
					bVar10 = false;
		LAB_02c982a4:
					pWVar43 = this.actionEl;
					if (pSVar51 == null) goto LAB_02c9834c;
					if (((pWVar43 == null) || (pWVar43.on = (bool)(this.popOpen ^ 1), pWVar43 == null)) || (pWVar43.label == null)) goto LAB_02c985bc;
					method_14 = 0x1;
					TMPro_TMP_Text.SetText(pWVar43.label,pSVar51,true);
					pWVar43 = this.actionEl;
					if (pWVar43 == null) goto LAB_02c985bc;
				}
				pTVar48 = pWVar43.label;
				bVar9 = pWVar43.on;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar48,bVar9 != false,method_14);
				pWVar43 = this.actionEl;
				if (pWVar43 == null) {
		LAB_02c985bc:
					ThrowNullReferenceException();
				}
				bVar9 = this.wantGetDrafts;
				pWVar43.tinted = bVar10;
				iVar11 = 10;
				if (bVar9 != false || bVar10) {
					iVar11 = 5;
				}
				pWVar43.cell = iVar11;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar8 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo;
				pWVar36 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields;
				fVar58 = (pWVar36.Green).a;
				fVar60 = (pWVar36.Green).r;
				fVar61 = (pWVar36.Green).g;
				(pWVar43.tint).b = (pWVar36.Green).b;
				(pWVar43.tint).a = fVar58;
				(pWVar43.tint).r = fVar60;
				(pWVar43.tint).g = fVar61;
				pWVar43 = this.actionEl;
				if (bVar10) {
					if ((pWVar43 == null) || (pWVar43.fill = 0.26, pWVar43 == null)) goto LAB_02c985bc;
					fVar58 = 1.3;
				}
				else {
					if (pWVar43 == null) goto LAB_02c985bc;
					uVar33 = (ulong)(this.wantGetDrafts == false);
					fVar58 = *(float *)(&UNK_01156c60 /* constant table: float[] {1.3, 0.6, 0.4, 0.55} or int[] {1067869798, 1058642330, 1053609165, 1057803469} */ + uVar33 * 4);
					pWVar43.fill = *(float *)(&UNK_01157b78 /* constant table: float[] {0.18, 0.08, 0.3, 1.5} or int[] {1043878380, 1034147594, 1050253722, 1069547520} */ + uVar33 * 4);
				}
				pWVar43.edge = fVar58;
				pWVar43 = this.creditsEl;
				if (pWVar43 == null) goto LAB_02c985bc;
				bVar10 = this.popOpen;
				pTVar48 = pWVar43.label;
				pWVar43.on = (bool)(bVar10 ^ 1);
				if ((pWVar8._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar48,bVar10 == false,method_14);
				Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(this.creditsAmount,this.popOpen == false, method_14);
				ppSVar35 = &"";
				if ((this.view == 2) && (ppSVar35 = &"PURCHASES GO THROUGH THE META STORE", this.popOpen != false)) {
					ppSVar35 = &"";
				}
				if (this.footer == null) goto LAB_02c985bc;
				pMVar28 = 0x1;
				TMPro_TMP_Text.SetText(this.footer,*ppSVar35,true);
				Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutPopup(this,method_05);
				uVar12 = this.hovered;
				pMVar27 = (ulong)uVar12;
				if ((-1 < (int)uVar12) && (pWVar43 = Wardraft_CargoPlane_ArsenalMirrorPanel.Find(this,uVar12,pMVar28), pMVar27 = extraout_x1, pWVar43 == null)) {
					this.hovered = -1;
				}
				Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,pMVar27);
				this.shownScroll = this.scroll;
				pUVar19 = this.scrollRoot;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = UnityEngine_Object.op_Inequality(pUVar19,null);
				pMVar27 = extraout_x1_00;
				if (bVar10) {
					if (this.scrollRoot == null) goto LAB_02ca0bcc;
					auVar5._4_8_ = 0;
					auVar5._0_4_ = this.scroll;
					UnityEngine_Transform.set_localPosition(this.scrollRoot,(UnityEngine_Vector3_o)(auVar5 << 0x20));
					pMVar27 = extraout_x1_01;
				}
				iVar11 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,pMVar27);
				fVar58 = (float)iVar11 * 0.215 + -0.43;
				if (fVar58 <= 0.0) {
					fVar58 = 0.0;
				}
				if (fVar58 <= 0.001) {
					bVar10 = false;
				}
				else {
					bVar10 = this.popOpen == false;
				}
				pWVar43 = this.barTrack;
				if (pWVar43 == null) goto LAB_02ca0bcc;
				pWVar40 = this.barThumb;
				if (pWVar43.on == bVar10) {
					if (pWVar40 == null) goto LAB_02ca0bcc;
					if (pWVar40.on != bVar10) goto LAB_02ca093c;
				}
				else {
					if (pWVar40 == null) goto LAB_02ca0bcc;
		LAB_02ca093c:
					pWVar40.on = bVar10;
					pWVar43.on = bVar10;
					Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,method_07);
				}
				if (bVar10 == false) {
					return;
				}
				if (this.barThumb != null) {
					iVar11 = this.barThumb.v;
					if (iVar11 < 0) {
						return;
					}
					if ((this.main != null) && (pSVar22 = this.main.pos, pSVar22 != null)) {
						fVar60 = (0.43 / (fVar58 + 0.43)) * 0.43;
						if (fVar60 <= 0.04) {
							fVar60 = 0.04;
						}
						fVar61 = fVar60 * 0.5;
						fVar58 = (0.215 - fVar61) - (0.43 - fVar60) * (this.scroll / fVar58);
						value_00.y = fVar58 - fVar61;
						value_00.x = 0.395;
						value_00.z = -0.0015;
						System_Collections_Generic_List<Vector3>.set_Item(pSVar22,iVar11,value_00,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
						if ((this.main != null) && (pSVar22 = this.main.pos, pSVar22 != null)) {
							value_01.y = fVar58 - fVar61;
							value_01.x = 0.405;
							value_01.z = -0.0015;
							System_Collections_Generic_List<Vector3>.set_Item(pSVar22,iVar11 + 1,value_01,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
							if ((this.main != null) && (pSVar22 = this.main.pos, pSVar22 != null)) {
								value_02.y = fVar61 + fVar58;
								value_02.x = 0.405;
								value_02.z = -0.0015;
								System_Collections_Generic_List<Vector3>.set_Item(pSVar22,iVar11 + 2,value_02,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
								if ((this.main != null) && (pSVar22 = this.main.pos, pSVar22 != null)) {
									value_03.y = fVar61 + fVar58;
									value_03.x = 0.395;
									value_03.z = -0.0015;
									System_Collections_Generic_List<Vector3>.set_Item(pSVar22,iVar11 + 3,value_03,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
									if (this.barThumb != null) {
										fVar61 = this.barThumb.edge;
										uVar12 = 0;
										do {
											if ((this.main == null) || (pSVar23 = this.main.rect, pSVar23 == null)) goto LAB_02ca0bcc;
											value_04.y = fVar60;
											value_04.x = 0.01;
											lVar55 = (ulong)(uint)fVar61 << 0x20;
											value_04.z = (float)(int)lVar55;
											value_04.w = (float)(int)((ulong)lVar55 >> 0x20);
											System_Collections_Generic_List<Vector4>.set_Item(pSVar23,iVar11 + uVar12,value_04,  Method_System_Collections_Generic_List<Vector4>_set_Item__);
											if ((this.main == null) || (__this_02 = this.main.uv, __this_02 == null)) goto LAB_02ca0bcc;
											fVar4 = fVar60;
											if (uVar12 < 2) {
												fVar4 = 0.0;
											}
											fVar57 = 0.01;
											if (1 < uVar12 - 1) {
												fVar57 = 0.0;
											}
											value_06.y = fVar4;
											value_06.x = fVar57;
											System_Collections_Generic_List<Vector2>.set_Item(__this_02,iVar11 + uVar12,value_06,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
											uVar12 = uVar12 + 1;
										} while (uVar12 != 4);
										pWVar43 = this.barThumb;
										if (pWVar43 != null) {
											(pWVar43.pos).x = 0.4;
											(pWVar43.pos).y = fVar58;
											pWVar43 = this.barThumb;
											if (pWVar43 != null) {
												(pWVar43.size).x = 0.01;
												(pWVar43.size).y = fVar60;
												pWVar38 = this.main;
												if ((pWVar38 != null) && (pWVar38.mesh != null)) {
													UnityEngine_Mesh.SetVertices(pWVar38.mesh,pWVar38.pos);
													pWVar38 = this.main;
													if ((pWVar38 != null) && (pWVar38.mesh != null)) {
														UnityEngine_Mesh.SetUVs(pWVar38.mesh,0,pWVar38.uv);
														pWVar38 = this.main;
														if ((pWVar38 != null) && (pUVar24 = pWVar38.mesh, pUVar24 != null)) {
															pSVar23 = pWVar38.rect;
															uVar59 = FUN_0323519c(pSVar23, Method_UnityEngine_NoAllocHelpers_SafeLength<Vector4>__);
															pMVar27 = Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__;
															if (*(long *)(Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__ + 0x38) == 0) {
																func_0x02600a0c(&UnityEngine_Debug_TypeInfo,1,4,pSVar23,0,uVar59,0);
																func_0x02600a0c(&"The uv index is invalid. Must be in the range 0 to 7.");
																if (*(long *)(pMVar27 + 0x38) == 0) {
																	func_0x025e3510(pMVar27);
																}
															}
															uVar13 = FUN_05448fc0(1,0);
															FUN_03224c80(pUVar24,uVar13,0,4,pSVar23,0,uVar59,0, *(undefined8 *)(*(long *)(pMVar27 + 0x38) + 8));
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
		LAB_02ca0bcc:
				ThrowNullReferenceException();
			}
			pMVar27 = (ulong)(button - 0x1eU);
			if (5 < button - 0x1eU) {
				if (button != 0x28) {
					return;
				}
				if (this.wantGetDrafts != false) goto LAB_02ca5428;
				if (this.view != 1) {
					return;
				}
				pWVar50 = this.selected;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method = 0x0;
				bVar10 = UnityEngine_Object.op_Inequality(pWVar50,null);
				if (!bVar10) {
					return;
				}
				if (this.selected == null) goto LAB_02ca5770;
				pSVar51 = this.selected.id;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar51);
				pWVar50 = this.selected;
				if (bVar10) {
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = Wardraft_Arsenal_ArsenalStore.IsEquipped(pWVar50);
					if (bVar10) {
						return;
					}
					pWVar50 = this.selected;
					pMVar27 = extraout_x1_02;
					if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar27 = extraout_x1_03;
					}
					Wardraft_CargoPlane_ArsenalMirrorPanel.EquipBought(pWVar50,pMVar27);
					pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Confirm();
		LAB_02ca5678:
					fVar58 = 0.4;
					goto LAB_02ca5470;
				}
		LAB_02ca56c0:
				this.popItem = pWVar50;
				func_0x026009b8(&this.popItem);
				this.popOpen = true;
				this.popBusy = false;
				this.popClaim = false;
				Wardraft_CargoPlane_ArsenalMirrorPanel.ResetDrags(this,method_11);
				this.velocity = 0.0;
				pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Tick();
				Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar25,0.45,method);
				goto code_r0x02c97c74;
			}
			button = (int)(this.view == 1);
		}
		else {
			if (button != 0x34) {
				if (button == 0x33) {
					this.popOpen = false;
					this.popItem = 0x0;
					func_0x026009b8(&this.popItem,0);
					this.popClaim = false;
					pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Tick();
					fVar58 = 0.35;
		LAB_02ca5470:
					Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar25,fVar58,method);
				}
				else {
					if (button != 0x32) {
						return;
					}
					if (this.popClaim == false) {
						pIVar46 = this.popItem;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method = 0x0;
						bVar10 = UnityEngine_Object.op_Equality(pIVar46,null);
						if ((bVar10) || (this.popBusy != false)) {
							return;
						}
						this.popOpen = false;
						this.popBusy = true;
						this.popItem = 0x0;
						func_0x026009b8(&this.popItem,0);
						if ((pIVar46._1).byval_arg.bits == 6) {
							this.status = "OPENING THE STORE...";
							func_0x026009b8(&this.status);
							fVar58 = UnityEngine_Time.get_unscaledTime();
							this.statusUntil = fVar58 + 30.0;
							Wardraft_CargoPlane_ArsenalMirrorPanel.Layout(this,method_10);
							__this_06 =  func_0x02600c80(System_Action<DraftsStore_Outcome,_long>_TypeInfo);
							System_Action<Int32Enum,_long>.ctor(__this_06,this, (longlong) Method_Wardraft_CargoPlane_ArsenalMirrorPanel_<ConfirmPurchase>b__343_0__, 0x0);
							pIVar14 =  func_0x02600c80(Wardraft_Arsenal_DraftsStore_<>c__DisplayClass14_0_TypeInfo);
							System_Object.ctor(pIVar14);
							if (pIVar14 == null) {
		LAB_02c8d1dc:
								ThrowNullReferenceException();
							}
							pIVar44 = pIVar14 + 1;
							pIVar44.klass = pIVar46;
							func_0x026009b8(pIVar44,pIVar46);
							ppvVar47 = &pIVar14[1].monitor;
							*ppvVar47 = __this_06;
							func_0x026009b8(ppvVar47,__this_06);
							pIVar46 = pIVar44.klass;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar10 = UnityEngine_Object.op_Equality(pIVar46,null);
							if (!bVar10) {
								if (pIVar44.klass == null) goto LAB_02c8d1dc;
								bVar10 = System_String.IsNullOrEmpty(*(System_String_o **)&(pIVar44.klass._1).this_arg.bits);
								if (!bVar10) {
									method_00 = Wardraft_Arsenal_PurchaseErrors_TypeInfo;
									if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
										method_00 = func_0x02600b6c();
									}
									Wardraft_Arsenal_PurchaseErrors.Clear(method_00);
									pWVar16 = Wardraft_Arsenal_Economy_TypeInfo;
									if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
										pWVar16 = func_0x02600b6c();
									}
									bVar10 = Wardraft_Arsenal_Economy.get_Active(pWVar16);
									if (!bVar10) {
										pWVar16 = Wardraft_Arsenal_Economy_TypeInfo;
										if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
											pWVar16 = func_0x02600b6c();
										}
										bVar9 = Wardraft_Arsenal_Economy.get_ServerBacked(pWVar16);
										bVar10 = false;
										if (bVar9) {
											if (pIVar44.klass == null) goto LAB_02c8d1dc;
											pSVar51 = *(System_String_o **)&(pIVar44.klass._1).this_arg.bits;
											if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Arsenal_PurchaseErrors.Set("checkout",pSVar51,0,0,"the DRAFTS server is unreachable, try again in a minute",in_x5);
											pvVar30 = *ppvVar47;
											if (pvVar30 == (void *)0x0) {
												return;
											}
											UNRECOVERED_JUMPTABLE = *(code **)((long)pvVar30 + 0x18);
											uVar15 = *(undefined8 *)((long)pvVar30 + 0x40);
											uVar29 = *(undefined8 *)((long)pvVar30 + 0x28);
											uVar26 = 2;
											goto LAB_02c8cfec;
										}
									}
									pMVar27 = (ulong)bVar10;
									pWVar31 = Wardraft_Arsenal_DraftsStore_TypeInfo.static_fields;
									iVar11 = pWVar31._Busy_k__BackingField;
									if (cRam0000000005e0b631 == '\0') {
										pMVar27 = func_0x02600a0c(&Wardraft_Arsenal_DraftsStore_TypeInfo);
										cRam0000000005e0b631 = '\x01';
										pWVar31 = Wardraft_Arsenal_DraftsStore_TypeInfo.static_fields;
									}
									pWVar31._Busy_k__BackingField = iVar11 + 1;
									pWVar17 = Wardraft_Arsenal_DraftsStore.get_Current(pMVar27);
									if (pIVar44.klass != null) {
										uVar15 = *(undefined8 *)&(pIVar44.klass._1).this_arg.bits;
										__this_00 =  func_0x02600c80(System_Action<bool,_string,_bool,_string>_TypeInfo);
										System_Action<bool,_object,_bool,_object>.ctor(__this_00,pIVar14, (longlong) Method_Wardraft_Arsenal_DraftsStore_<>c__DisplayClass14_0_<Buy>b__0__, 0x0);
										if (pWVar17 != null) {
											pWVar32 = pWVar17.klass;
											uVar3._0_1_ = (pWVar32._2).rank;
											uVar3._1_1_ = (pWVar32._2).minimumAlignment;
											uVar33 = (ulong)uVar3;
											if (uVar33 != 0) {
												piVar41 = &((pWVar32._1).interfaceOffsets).offset;
												do {
													if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar41 + -2)).interfaceType == Wardraft_Arsenal_IConsumableStore_TypeInfo) {
														pVVar18 = pWVar32.vtable + *piVar41;
														goto LAB_02c8d1bc;
													}
													uVar33 = uVar33 - 1;
													piVar41 = piVar41 + 4;
												} while (uVar33 != 0);
											}
											pVVar18 = (VirtualInvokeData *) func_0x025e35b8(pWVar17,Wardraft_Arsenal_IConsumableStore_TypeInfo,0);
		LAB_02c8d1bc:
											(*pVVar18.methodPtr)(pWVar17,uVar15,__this_00,pVVar18.method);
											return;
										}
									}
									goto LAB_02c8d1dc;
								}
							}
							pvVar30 = *ppvVar47;
							if (pvVar30 == (void *)0x0) {
								return;
							}
							UNRECOVERED_JUMPTABLE = *(code **)((long)pvVar30 + 0x18);
							uVar15 = *(undefined8 *)((long)pvVar30 + 0x40);
							uVar29 = *(undefined8 *)((long)pvVar30 + 0x28);
							uVar26 = 3;
		LAB_02c8cfec:
							(*UNRECOVERED_JUMPTABLE)(uVar15,uVar26,0,uVar29);
							return;
						}
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar11 = Wardraft_Arsenal_ArsenalStore.Purchase(pIVar46);
						this.popBusy = false;
						if (iVar11 == 3) {
							pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Tick();
							Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar25,0.3,method);
							this.status = "ALREADY IN YOUR LOCKER";
							func_0x026009b8(&this.status);
							fVar58 = UnityEngine_Time.get_unscaledTime();
							fVar60 = 2.6;
						}
						else if (iVar11 == 0) {
							if ((pIVar46._1).byval_arg.bits != 5) {
								pMVar27 = extraout_x1_04;
								if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar27 = extraout_x1_05;
								}
								Wardraft_CargoPlane_ArsenalMirrorPanel.EquipBought(pIVar46,pMVar27);
							}
							pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Confirm();
							Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar25,0.5,method);
							method = 0x0;
							pSVar51 = System_String.Concat((pIVar46._1).byval_arg.data," IS IN YOUR LOCKER");
							this.status = pSVar51;
							func_0x026009b8(&this.status);
							fVar58 = UnityEngine_Time.get_unscaledTime();
							fVar60 = 3.0;
						}
						else {
							pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Deny();
							Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar25,0.4,method);
							ppSVar35 = &"CONNECT TO THE INTERNET TO BUY";
							if (iVar11 != 7) {
								ppSVar35 = &"NOT AVAILABLE";
							}
							ppSVar39 = &"NOT ENOUGH DRAFTS";
							if (iVar11 != 4) {
								ppSVar39 = ppSVar35;
							}
							this.status = *ppSVar39;
							func_0x026009b8(&this.status);
							fVar58 = UnityEngine_Time.get_unscaledTime();
							fVar60 = 2.6;
							this.wantGetDrafts = iVar11 == 4;
						}
						this.statusUntil = fVar58 + fVar60;
					}
					else {
						__this_04 =  func_0x02600c80(Wardraft_CargoPlane_ArsenalMirrorPanel_<>c__DisplayClass269_0_TypeInfo);
						Wardraft_CargoPlane_ArsenalMirrorPanel_<>c__DisplayClass269_0.ctor(__this_04);
						if (__this_04 == null) {
		LAB_02ca3194:
							ThrowNullReferenceException();
						}
						ppWVar37 = &__this_04.it;
						*ppWVar37 = this.popItem;
						func_0x026009b8(ppWVar37);
						this.popOpen = false;
						this.popItem = 0x0;
						func_0x026009b8(&this.popItem,0);
						this.popClaim = false;
						pWVar50 = *ppWVar37;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method = 0x0;
						bVar10 = UnityEngine_Object.op_Inequality(pWVar50,null);
						if (bVar10) {
							if (*ppWVar37 == null) goto LAB_02ca3194;
							pSVar51 = (*ppWVar37).id;
							if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar10 = Wardraft_Arsenal_Achievements.Claim(pSVar51);
							if (bVar10) {
								if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar52 = Wardraft_Arsenal_Achievements.All;
								__this_05 =  func_0x02600c80(System_Predicate<Achievements_Def>_TypeInfo);
								System_Predicate<Achievements_Def>.ctor(__this_05,__this_04, (longlong) Method_Wardraft_CargoPlane_ArsenalMirrorPanel_<>c__DisplayClass269_0_<ConfirmClaim>b__0__,null);
								pMVar27 = Method_System_Array_FindIndex<Achievements_Def>__;
								uVar12 = System_Array.FindIndex<Achievements_Def>(pWVar52,__this_05,  Method_System_Array_FindIndex<Achievements_Def>__);
								if (-1 < (int)uVar12) {
									pSVar53 = this.badgePopAt;
									fVar58 = UnityEngine_Time.get_unscaledTime();
									if (pSVar53 == null) goto LAB_02ca3194;
									pSVar53[uVar12] = fVar58;
								}
								pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Reward();
								Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar25,0.7,pMVar27);
								if (*ppWVar37 == null) goto LAB_02ca3194;
								method = 0x0;
								pSVar51 = System_String.Concat((*ppWVar37).displayName," BADGE IS IN YOUR LOCKER");
								this.status = pSVar51;
								func_0x026009b8(&this.status);
								fVar58 = UnityEngine_Time.get_unscaledTime();
								this.statusUntil = fVar58 + 3.0;
								goto code_r0x02c97c74;
							}
						}
						pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Deny();
						Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar25,0.4,method);
					}
				}
				goto code_r0x02c97c74;
			}
			this.popOpen = false;
			this.popItem = 0x0;
			func_0x026009b8(&this.popItem,0);
		LAB_02ca5428:
			button = 2;
			this.wantGetDrafts = false;
		LAB_02ca5434:
			pMVar27 = 0x0;
		}
		pMVar28 = pMVar27;
		if ((this.view == button) && (this.sub == (int)pMVar27)) {
			return;
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.EndTryOn(this,true,pMVar28);
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.TryOnEnds = Wardraft_CargoPlane_ArsenalMirrorPanel.TryOnEnds + 1;
		this.view = button;
		this.sub = (int)pMVar27;
		this.scroll = 0.0;
		this.velocity = 0.0;
		fVar58 = UnityEngine_Time.get_unscaledTime();
		this.switchAt = fVar58;
		this.selected = 0x0;
		func_0x026009b8(&this.selected,0);
		if (button != 1) {
			this.wantGetDrafts = false;
		}
		pUVar25 = Wardraft_CargoPlane_HoloSfx.get_Tick();
		Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar25,0.35,pMVar28);
		Wardraft_CargoPlane_ArsenalMirrorPanel.Layout(this,method_09);
		pWVar45 = this.skinPreview;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar10 = UnityEngine_Object.op_Equality(pWVar45,null);
		if (bVar10) {
			return;
		}
		iVar11 = Wardraft_CargoPlane_ArsenalMirrorPanel.TabCategory(this,method_06);
		if (this.skinPreview == null) goto LAB_02c99818;
		bVar10 = Wardraft_CargoPlane_MirrorSkinPreview.get_Showing(this.skinPreview);
		if (bVar10) {
			if (this.skinPreview == null) goto LAB_02c99818;
			pWVar50 = this.skinPreview._Item_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar27 = 0x0;
			bVar10 = UnityEngine_Object.op_Equality(pWVar50,null);
			pWVar45 = this.skinPreview;
			if (bVar10) {
				if (pWVar45 == null) goto LAB_02c99818;
			}
			else {
				if ((pWVar45 == null) || (pWVar45._Item_k__BackingField == null)) goto LAB_02c99818;
				if (pWVar45._Item_k__BackingField.category == iVar11) goto LAB_02c99530;
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.Remember(this,pWVar45._Item_k__BackingField,pMVar27);
			if (this.skinPreview == null) goto LAB_02c99818;
			Wardraft_CargoPlane_MirrorSkinPreview.Hide(this.skinPreview);
		}
		LAB_02c99530:
		if (iVar11 == 4) {
			ppWVar37 = &this.lastGunSkin;
		LAB_02c9954c:
			pWVar50 = *ppWVar37;
		}
		else {
			if (iVar11 == 7) {
				ppWVar37 = &this.lastKnifeSkin;
				goto LAB_02c9954c;
			}
			pWVar50 = 0x0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar10 = UnityEngine_Object.op_Equality(pWVar50,null);
		if (bVar10) {
			if (iVar11 == 4) {
				pSVar51 = 0x0;
			}
			else {
				if (iVar11 != 7) goto LAB_02c997a0;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar51 = Wardraft_Arsenal_ArsenalStore.EquippedId(7);
			}
			__this_07 = this.shown;
			if (__this_07 != null) {
				iVar54 = 0;
				do {
					if (__this_07._size <= iVar54) {
		LAB_02c996c0:
						iVar54 = 0;
						goto LAB_02c996c4;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = UnityEngine_Object.op_Equality(pWVar50,null);
					__this_07 = this.shown;
					if (!bVar10) {
						if (__this_07 != null) goto LAB_02c996c0;
						break;
					}
					if (__this_07 == null) break;
					pUVar20 =  System_Collections_Generic_List<object>.get_Item(__this_07,iVar54,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar10 = UnityEngine_Object.op_Inequality(pUVar20,null);
					if (bVar10) {
						if ((this.shown == null) || (pIVar14 = System_Collections_Generic_List<object>.get_Item(this.shown,iVar54, Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar14 == null)) break;
						if (*(int *)&pIVar14[2].monitor == iVar11) {
							if ((this.shown == null) || (pIVar14 = System_Collections_Generic_List<object>.get_Item(this.shown, iVar54, Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar14 == null)) break;
							bVar10 = System_String.op_Equality(pIVar14[1].monitor,pSVar51);
							if (bVar10) {
								if (this.shown == null) break;
								pWVar50 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar54, Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
							}
						}
					}
					__this_07 = this.shown;
					iVar54 = iVar54 + 1;
					if (__this_07 == null) break;
				} while( true );
			}
		}
		else {
		LAB_02c997a0:
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Inequality(pWVar50,null);
			if (!bVar10) {
				return;
			}
			if (this.skinPreview != null) {
				bVar10 = Wardraft_CargoPlane_MirrorSkinPreview.get_Showing(this.skinPreview);
				if (bVar10) {
					return;
				}
				pWVar45 = this.skinPreview;
				if (pWVar45 != null) {
					pMVar27 = 0x0;
					pWVar21 = pWVar50;
					bVar10 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(pWVar50,pWVar21);
					if (!bVar10) {
						return;
					}
					Wardraft_CargoPlane_MirrorSkinPreview.EnsureLights(pWVar45,method_12);
					Wardraft_CargoPlane_MirrorSkinPreview.SetLights(pWVar45,true,pMVar27);
					if (pWVar50 != null) {
						ppSVar35 = &"Knife";
						if (pWVar50.category != 7) {
							ppSVar35 = &pWVar50.gunKey;
						}
						if (pWVar45.copies != null) {
							pSVar51 = *ppSVar35;
							pMVar27 = Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_TryGetValue__;
							System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pWVar45.copies, pSVar51,(Il2CppObject **)&stack0xffffffffffffffc8,  Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_TryGetValue__);
							value = Wardraft_CargoPlane_MirrorSkinPreview.Make(pWVar45,pSVar51,pWVar50.category == 7,pMVar27);
							if (value == null) {
								return;
							}
							if (pWVar45.copies != null) {
								System_Collections_Generic_Dictionary<object,_object>.set_Item(pWVar45.copies, pSVar51,value,  Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_set_Item__);
								pWVar45.shownCopy = value;
								func_0x026009b8();
								ppUVar49 = &pWVar45.shown;
								pUVar20 = *ppUVar49;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar10 = UnityEngine_Object.op_Inequality(pUVar20,null);
								if (bVar10) {
									if (value == null) goto LAB_02cb1a1c;
									pUVar20 = *ppUVar49;
									y = value.go;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar10 = UnityEngine_Object.op_Inequality(pUVar20,y);
									if (bVar10) {
										if (*ppUVar49 == null) goto LAB_02cb1a1c;
										UnityEngine_GameObject.SetActive(*ppUVar49,false);
									}
								}
								if (((value != null) && (value.skin != null)) && (Wardraft_Cosmetics_ItemSkin.SetSkin(value.skin,pWVar50.id), value != null)) {
									*ppUVar49 = value.go;
									func_0x026009b8(ppUVar49);
									if (*ppUVar49 != null) {
										bVar10 = UnityEngine_GameObject.get_activeSelf(*ppUVar49);
										if (!bVar10) {
											if (*ppUVar49 == null) goto LAB_02cb1a1c;
											UnityEngine_GameObject.SetActive(*ppUVar49,true);
											fVar58 = UnityEngine_Time.get_unscaledTime();
											pWVar45.shownAt = fVar58;
											pWVar45.angle = -35.0;
										}
										pWVar45._Item_k__BackingField = pWVar50;
										func_0x026009b8(&pWVar45._Item_k__BackingField,pWVar50);
										UnityEngine_Behaviour.set_enabled(pWVar45,true);
										Wardraft_CargoPlane_MirrorSkinPreview.Place(pWVar45,0.0,method_13);
										return;
									}
								}
							}
						}
					}
		LAB_02cb1a1c:
					ThrowNullReferenceException();
				}
			}
		}
		LAB_02c99818:
		ThrowNullReferenceException();
		while( true ) {
			pUVar20 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar54,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar10 = UnityEngine_Object.op_Inequality(pUVar20,null);
			if (bVar10) {
				if ((this.shown == null) || (pIVar14 = System_Collections_Generic_List<object>.get_Item(this.shown,iVar54,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__), pIVar14 == null)) break;
				if (*(int *)&pIVar14[2].monitor == iVar11) {
					if (this.shown == null) break;
					pWVar21 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar54,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					bVar10 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(pWVar21);
					if (bVar10) {
						if (this.shown == null) break;
						pWVar50 =  System_Collections_Generic_List<object>.get_Item(this.shown,iVar54,  Method_System_Collections_Generic_List<ArsenalItemDefinition>_get_Item__);
					}
				}
			}
			__this_07 = this.shown;
			iVar54 = iVar54 + 1;
			if (__this_07 == null) break;
		LAB_02c996c4:
			if (__this_07._size <= iVar54) goto LAB_02c997a0;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Equality(pWVar50,null);
			if (!bVar10) goto LAB_02c997a0;
			if (this.shown == null) break;
		}
		goto LAB_02c99818;
	}

	private void OpenPopup(ArsenalItemDefinition it)
	{
		uint uVar1;
		uint uVar2;
		float fVar3;
		undefined1 auVar4 [12];
		undefined1 auVar5 [12];
		ulonglong uVar6;
		Wardraft_CargoPlane_ArsenalMirrorPanel_c *pWVar7;
		bool bVar8;
		bool bVar9;
		int iVar10;
		undefined4 uVar11;
		System_String_o *pSVar12;
		UnityEngine_Transform_o *pUVar13;
		UnityEngine_RectTransform_o *__this_00;
		System_Collections_Generic_List_Vector3__o *pSVar14;
		System_Collections_Generic_List_Vector4__o *pSVar15;
		System_Collections_Generic_List_Vector2__o *__this_01;
		UnityEngine_Mesh_o *pUVar16;
		UnityEngine_AudioClip_o *c;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *pMVar17;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_05;
		MethodInfo *method_06;
		System_String_o *method_07;
		MethodInfo *method_08;
		ulong uVar18;
		System_String_array *pSVar19;
		System_String_o **ppSVar20;
		Wardraft_CargoPlane_ArsenalMirrorPanel_StaticFields *pWVar21;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar22;
		System_String_o **ppSVar23;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar24;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar25;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar26;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar27;
		TMPro_TextMeshPro_o *pTVar28;
		uint uVar29;
		long lVar30;
		uint uVar31;
		float fVar32;
		float fVar33;
		undefined4 uVar34;
		float fVar35;
		float fVar36;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector4_o value_03;
		UnityEngine_Vector2_o value_04;
		UnityEngine_Vector2_o value_05;

		this.popItem = it;
		func_0x026009b8(&this.popItem);
		this.popOpen = true;
		this.popBusy = false;
		this.popClaim = false;
		Wardraft_CargoPlane_ArsenalMirrorPanel.ResetDrags(this,method_06);
		this.velocity = 0.0;
		c = Wardraft_CargoPlane_HoloSfx.get_Tick();
		Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,c,0.45,method);
		pWVar25 = this.tabs;
		if (pWVar25 == null) goto LAB_02c985bc;
		uVar6 = pWVar25.Length;
		uVar18 = 0;
		do {
			if ((uint)uVar6 <= uVar18) goto LAB_02c985c0;
			pWVar26 = pWVar25[uVar18];
			if (pWVar26 == null) goto LAB_02c985bc;
			uVar29 = this.view;
			bVar8 = uVar18 == uVar29;
			fVar35 = *(float *)(&UNK_01156600 /* constant table: float[] {0.05, 0.16, 0.05, 0.25} or int[] {1028443341, 1042536202, 1028443341, 1048576000} */ + (ulong)bVar8 * 4);
			uVar18 = uVar18 + 1;
			fVar32 = 1.25;
			if (!bVar8) {
				fVar32 = 0.6;
			}
			pWVar26.selected = bVar8;
			pWVar26.fill = fVar35;
			pWVar26.edge = fVar32;
		} while (uVar18 != 3);
		lVar30 = 4;
		do {
			uVar31 = (int)lVar30 - 4;
			bVar8 = uVar29 == 0;
			if (uVar29 == 1) {
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar19 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
				if (pSVar19 == null) goto LAB_02c985bc;
				bVar8 = (int)uVar31 < (int)pSVar19.Length;
			}
			pWVar25 = this.subs;
			if (pWVar25 == null) goto LAB_02c985bc;
			if ((uint)pWVar25.Length <= uVar31) goto LAB_02c985c0;
			pWVar26 = pWVar25[lVar30 + -4];
			if (pWVar26 == null) goto LAB_02c985bc;
			pWVar26.on = bVar8;
			if (bVar8 == false) {
				bVar9 = false;
			}
			else {
				bVar9 = uVar31 == this.sub;
			}
			fVar35 = *(float *)(&UNK_011579b0 /* constant table: float[] {0.18, 0.04, 0.22, 1.4} or int[] {1043878380, 1025758986, 1046562734, 1068708659} */ + (ulong)!bVar9 * 4);
			fVar32 = 0.5;
			if (bVar9) {
				fVar32 = 1.2;
			}
			pWVar26.selected = bVar9;
			pTVar28 = pWVar26.label;
			pWVar26.fill = fVar35;
			pWVar26.edge = fVar32;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar28,bVar8,method);
			if (bVar8 != false) {
				pWVar25 = this.subs;
				if (pWVar25 == null) goto LAB_02c985bc;
				if ((uint)pWVar25.Length <= uVar31) goto LAB_02c985c0;
				if (pWVar25[lVar30 + -4] == null) goto LAB_02c985bc;
				pTVar28 = pWVar25[lVar30 + -4].label;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (uVar29 == 1) {
					pSVar19 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
				}
				else {
					pSVar19 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
				}
				if (pSVar19 == null) goto LAB_02c985bc;
				if ((uint)pSVar19.Length <= uVar31) goto LAB_02c985c0;
				if (pTVar28 == null) goto LAB_02c985bc;
				method = 0x1;
				TMPro_TMP_Text.SetText(pTVar28,pSVar19[lVar30 + -4],true);
			}
			lVar30 = lVar30 + 1;
		} while ((int)lVar30 != 10);
		if (this.view == 1) {
			pTVar28 = this.title;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar19 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
			if (pSVar19 == null) goto LAB_02c985bc;
			uVar31 = (uint)pSVar19.Length;
			uVar2 = this.sub;
			uVar29 = uVar31 - 1;
			if ((int)uVar2 <= (int)uVar29) {
				uVar29 = uVar2;
			}
			uVar1 = 0;
			if (-1 < (int)uVar2) {
				uVar1 = uVar29;
			}
			if (uVar31 <= uVar1) {
		LAB_02c985c0:
				ThrowIndexOutOfRangeException();
			}
			ppSVar20 = pSVar19.m_Items + (long)(int)uVar1 + -4;
			ppSVar23 = &"STORE  -  ";
		LAB_02c97fe8:
			pSVar12 = System_String.Concat(*ppSVar23,ppSVar20[4]);
		}
		else {
			if (this.view == 0) {
				pTVar28 = this.title;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar19 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
				if (pSVar19 == null) goto LAB_02c985bc;
				if ((uint)pSVar19.Length <= (uint)this.sub) goto LAB_02c985c0;
				ppSVar20 = pSVar19.m_Items + (long)this.sub + -4;
				ppSVar23 = &"LOCKER  -  ";
				goto LAB_02c97fe8;
			}
			pTVar28 = this.title;
			pSVar12 = "DRAFTS";
		}
		if (pTVar28 == null) goto LAB_02c985bc;
		method_07 = 0x1;
		TMPro_TMP_Text.SetText(pTVar28,pSVar12,true);
		Wardraft_CargoPlane_ArsenalMirrorPanel.Fill(this,method_00);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutTiles(this,method_01);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutBadges(this,method_02);
		fVar35 = this.scroll;
		iVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_03);
		fVar32 = (float)iVar10 * 0.215 + -0.43;
		if (fVar32 <= 0.0) {
			fVar32 = 0.0;
		}
		if (fVar35 <= fVar32) {
			fVar32 = fVar35;
		}
		if (fVar35 < 0.0) {
			fVar32 = 0.0;
		}
		this.scroll = fVar32;
		if ((this.status == null) || (fVar32 = UnityEngine_Time.get_unscaledTime(), this.statusUntil <= fVar32)) {
			if (this.shown == null) goto LAB_02c985bc;
			if (this.shown._size == 0) {
				if (this.view == 0) {
					ppSVar20 = &"NOTHING HERE YET";
				}
				else if (this.view == 1) {
					if (this.sub == 5) goto LAB_02c980bc;
					ppSVar20 = &"COMING SOON";
				}
				else {
					ppSVar20 = &"OPENING SOON";
				}
				goto LAB_02c98100;
			}
		LAB_02c980bc:
			pTVar28 = this.message;
		LAB_02c98194:
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar28,false,method_07);
		}
		else {
			ppSVar20 = &this.status;
		LAB_02c98100:
			pSVar12 = *ppSVar20;
			pTVar28 = this.message;
			if (pSVar12 == null) goto LAB_02c98194;
			bVar8 = this.popOpen;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar28,bVar8 != true,method_07);
			if (this.message == null) goto LAB_02c985bc;
			method_07 = 0x1;
			TMPro_TMP_Text.SetText(this.message,pSVar12,true);
			if (this.message == null) goto LAB_02c985bc;
			pUVar13 = TMPro_TextMeshPro.get_transform(this.message);
			if (this.shown == null) goto LAB_02c985bc;
			bVar8 = this.view != 1;
			if (this.shown._size == 0) {
				if (bVar8) {
					uVar34 = 0x3ca3d70a;
				}
				else {
					uVar34 = *(undefined4 *)(&UNK_01156ec8 /* constant table: float[] {0.02, -0.229, -0.18, 0.18} or int[] {1017370378, -1100316934, -1103605268, 1043878380} */ + (ulong)(this.sub == 5) * 4);
				}
			}
			else if ((bVar8) || (this.sub != 5)) {
				uVar34 = 0xbe71a9fc;
			}
			else {
				uVar34 = 0xbe6a7efa;
			}
			if (pUVar13 == null) goto LAB_02c985bc;
			auVar5._4_4_ = 0xbb83126f;
			auVar5._0_4_ = uVar34;
			auVar5._8_4_ = 0;
			UnityEngine_Transform.set_localPosition(pUVar13,(UnityEngine_Vector3_o)(auVar5 << 0x20));
			if (this.shown == null) goto LAB_02c985bc;
			if (this.shown._size == 0) {
				if (this.view == 1) {
					bVar8 = this.sub == 5;
				}
				else {
					bVar8 = false;
				}
				bVar8 = (bool)(bVar8 ^ 1);
			}
			else {
				bVar8 = false;
			}
			if (this.message == null) goto LAB_02c985bc;
			__this_00 = TMPro_TMP_Text.get_rectTransform(this.message);
			if (__this_00 == null) goto LAB_02c985bc;
			fVar32 = *(float *)(&UNK_01156aa8 /* constant table: float[] {0.05, 0.03, -0.6, 0.56} or int[] {1028443341, 1022739087, -1088841318, 1057971241} */ + (ulong)!bVar8 * 4);
			value_04.y = fVar32;
			value_04.x = 0.78;
			UnityEngine_RectTransform.set_sizeDelta(__this_00,value_04);
			if (this.message == null) goto LAB_02c985bc;
			TMPro_TMP_Text.set_fontSizeMax(this.message,fVar32 * 7.2);
		}
		pSVar12 = "GET DRAFTS";
		if (this.wantGetDrafts == false) {
			if (this.view == 1) {
				pWVar27 = this.selected;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_07 = 0x0;
				bVar8 = UnityEngine_Object.op_Inequality(pWVar27,null);
				if ((bVar8) && ((this.view != 1 || (this.sub != 5)))) {
					if (this.selected == null) goto LAB_02c985bc;
					pSVar12 = this.selected.id;
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar12);
					pWVar27 = this.selected;
					if (bVar8) {
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar8 = Wardraft_Arsenal_ArsenalStore.IsEquipped(pWVar27);
						ppSVar20 = &"EQUIPPED";
						if (!bVar8) {
							ppSVar20 = &"EQUIP";
						}
						pSVar12 = *ppSVar20;
						goto LAB_02c982a0;
					}
					if (pWVar27 == null) goto LAB_02c985bc;
					pSVar12 = Wardraft_Arsenal_Wallet.Format((long)pWVar27.price);
					method_07 = " DRAFTS";
					pSVar12 = System_String.Concat("BUY  ",pSVar12," DRAFTS");
					bVar8 = true;
					goto LAB_02c982a4;
				}
			}
			pWVar26 = this.actionEl;
			bVar8 = false;
		LAB_02c9834c:
			if (pWVar26 == null) goto LAB_02c985bc;
			pWVar26.on = false;
		}
		else {
		LAB_02c982a0:
			bVar8 = false;
		LAB_02c982a4:
			pWVar26 = this.actionEl;
			if (pSVar12 == null) goto LAB_02c9834c;
			if (((pWVar26 == null) || (pWVar26.on = (bool)(this.popOpen ^ 1), pWVar26 == null)) || (pWVar26.label == null)) goto LAB_02c985bc;
			method_07 = 0x1;
			TMPro_TMP_Text.SetText(pWVar26.label,pSVar12,true);
			pWVar26 = this.actionEl;
			if (pWVar26 == null) goto LAB_02c985bc;
		}
		pTVar28 = pWVar26.label;
		bVar9 = pWVar26.on;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar28,bVar9 != false,method_07);
		pWVar26 = this.actionEl;
		if (pWVar26 == null) {
		LAB_02c985bc:
			ThrowNullReferenceException();
		}
		bVar9 = this.wantGetDrafts;
		pWVar26.tinted = bVar8;
		iVar10 = 10;
		if (bVar9 != false || bVar8) {
			iVar10 = 5;
		}
		pWVar26.cell = iVar10;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo;
		pWVar21 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields;
		fVar32 = (pWVar21.Green).a;
		fVar35 = (pWVar21.Green).r;
		fVar36 = (pWVar21.Green).g;
		(pWVar26.tint).b = (pWVar21.Green).b;
		(pWVar26.tint).a = fVar32;
		(pWVar26.tint).r = fVar35;
		(pWVar26.tint).g = fVar36;
		pWVar26 = this.actionEl;
		if (bVar8) {
			if ((pWVar26 == null) || (pWVar26.fill = 0.26, pWVar26 == null)) goto LAB_02c985bc;
			fVar32 = 1.3;
		}
		else {
			if (pWVar26 == null) goto LAB_02c985bc;
			uVar18 = (ulong)(this.wantGetDrafts == false);
			fVar32 = *(float *)(&UNK_01156c60 /* constant table: float[] {1.3, 0.6, 0.4, 0.55} or int[] {1067869798, 1058642330, 1053609165, 1057803469} */ + uVar18 * 4);
			pWVar26.fill = *(float *)(&UNK_01157b78 /* constant table: float[] {0.18, 0.08, 0.3, 1.5} or int[] {1043878380, 1034147594, 1050253722, 1069547520} */ + uVar18 * 4);
		}
		pWVar26.edge = fVar32;
		pWVar26 = this.creditsEl;
		if (pWVar26 == null) goto LAB_02c985bc;
		bVar8 = this.popOpen;
		pTVar28 = pWVar26.label;
		pWVar26.on = (bool)(bVar8 ^ 1);
		if ((pWVar7._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar28,bVar8 == false,method_07);
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(this.creditsAmount,this.popOpen == false, method_07);
		ppSVar20 = &"";
		if ((this.view == 2) && (ppSVar20 = &"PURCHASES GO THROUGH THE META STORE", this.popOpen != false)) {
			ppSVar20 = &"";
		}
		if (this.footer == null) goto LAB_02c985bc;
		method_08 = 0x1;
		TMPro_TMP_Text.SetText(this.footer,*ppSVar20,true);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutPopup(this,method_04);
		uVar29 = this.hovered;
		pMVar17 = (ulong)uVar29;
		if ((-1 < (int)uVar29) && (pWVar26 = Wardraft_CargoPlane_ArsenalMirrorPanel.Find(this,uVar29,method_08), pMVar17 = extraout_x1, pWVar26 == null)) {
			this.hovered = -1;
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,pMVar17);
		this.shownScroll = this.scroll;
		pUVar13 = this.scrollRoot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Inequality(pUVar13,null);
		pMVar17 = extraout_x1_00;
		if (bVar8) {
			if (this.scrollRoot == null) goto LAB_02ca0bcc;
			auVar4._4_8_ = 0;
			auVar4._0_4_ = this.scroll;
			UnityEngine_Transform.set_localPosition(this.scrollRoot,(UnityEngine_Vector3_o)(auVar4 << 0x20));
			pMVar17 = extraout_x1_01;
		}
		iVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,pMVar17);
		fVar32 = (float)iVar10 * 0.215 + -0.43;
		if (fVar32 <= 0.0) {
			fVar32 = 0.0;
		}
		if (fVar32 <= 0.001) {
			bVar8 = false;
		}
		else {
			bVar8 = this.popOpen == false;
		}
		pWVar26 = this.barTrack;
		if (pWVar26 == null) goto LAB_02ca0bcc;
		pWVar24 = this.barThumb;
		if (pWVar26.on == bVar8) {
			if (pWVar24 == null) goto LAB_02ca0bcc;
			if (pWVar24.on != bVar8) goto LAB_02ca093c;
		}
		else {
			if (pWVar24 == null) goto LAB_02ca0bcc;
		LAB_02ca093c:
			pWVar24.on = bVar8;
			pWVar26.on = bVar8;
			Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,method_05);
		}
		if (bVar8 == false) {
			return;
		}
		if (this.barThumb != null) {
			iVar10 = this.barThumb.v;
			if (iVar10 < 0) {
				return;
			}
			if ((this.main != null) && (pSVar14 = this.main.pos, pSVar14 != null))
			{
				fVar35 = (0.43 / (fVar32 + 0.43)) * 0.43;
				if (fVar35 <= 0.04) {
					fVar35 = 0.04;
				}
				fVar36 = fVar35 * 0.5;
				fVar32 = (0.215 - fVar36) - (0.43 - fVar35) * (this.scroll / fVar32);
				value.y = fVar32 - fVar36;
				value.x = 0.395;
				value.z = -0.0015;
				System_Collections_Generic_List<Vector3>.set_Item(pSVar14,iVar10,value, Method_System_Collections_Generic_List<Vector3>_set_Item__);
				if ((this.main != null) && (pSVar14 = this.main.pos, pSVar14 != null)) {
					value_00.y = fVar32 - fVar36;
					value_00.x = 0.405;
					value_00.z = -0.0015;
					System_Collections_Generic_List<Vector3>.set_Item(pSVar14,iVar10 + 1,value_00, Method_System_Collections_Generic_List<Vector3>_set_Item__);
					if ((this.main != null) && (pSVar14 = this.main.pos, pSVar14 != null)) {
						value_01.y = fVar36 + fVar32;
						value_01.x = 0.405;
						value_01.z = -0.0015;
						System_Collections_Generic_List<Vector3>.set_Item(pSVar14,iVar10 + 2,value_01,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
						if ((this.main != null) && (pSVar14 = this.main.pos, pSVar14 != null)) {
							value_02.y = fVar36 + fVar32;
							value_02.x = 0.395;
							value_02.z = -0.0015;
							System_Collections_Generic_List<Vector3>.set_Item(pSVar14,iVar10 + 3,value_02,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
							if (this.barThumb != null) {
								fVar36 = this.barThumb.edge;
								uVar29 = 0;
								do {
									if ((this.main == null) || (pSVar15 = this.main.rect, pSVar15 == null)) goto LAB_02ca0bcc;
									value_03.y = fVar35;
									value_03.x = 0.01;
									lVar30 = (ulong)(uint)fVar36 << 0x20;
									value_03.z = (float)(int)lVar30;
									value_03.w = (float)(int)((ulong)lVar30 >> 0x20);
									System_Collections_Generic_List<Vector4>.set_Item(pSVar15,iVar10 + uVar29,value_03,  Method_System_Collections_Generic_List<Vector4>_set_Item__);
									if ((this.main == null) || (__this_01 = this.main.uv, __this_01 == null)) goto LAB_02ca0bcc;
									fVar3 = fVar35;
									if (uVar29 < 2) {
										fVar3 = 0.0;
									}
									fVar33 = 0.01;
									if (1 < uVar29 - 1) {
										fVar33 = 0.0;
									}
									value_05.y = fVar3;
									value_05.x = fVar33;
									System_Collections_Generic_List<Vector2>.set_Item(__this_01,iVar10 + uVar29,value_05,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
									uVar29 = uVar29 + 1;
								} while (uVar29 != 4);
								pWVar26 = this.barThumb;
								if (pWVar26 != null) {
									(pWVar26.pos).x = 0.4;
									(pWVar26.pos).y = fVar32;
									pWVar26 = this.barThumb;
									if (pWVar26 != null) {
										(pWVar26.size).x = 0.01;
										(pWVar26.size).y = fVar35;
										pWVar22 = this.main;
										if ((pWVar22 != null) && (pWVar22.mesh != null)) {
											UnityEngine_Mesh.SetVertices(pWVar22.mesh,pWVar22.pos);
											pWVar22 = this.main;
											if ((pWVar22 != null) && (pWVar22.mesh != null)) {
												UnityEngine_Mesh.SetUVs(pWVar22.mesh,0,pWVar22.uv);
												pWVar22 = this.main;
												if ((pWVar22 != null) && (pUVar16 = pWVar22.mesh, pUVar16 != null)) {
													pSVar15 = pWVar22.rect;
													uVar34 = FUN_0323519c(pSVar15, Method_UnityEngine_NoAllocHelpers_SafeLength<Vector4>__);
													pMVar17 = Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__;
													if (*(long *)(Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__ + 0x38) == 0) {
														func_0x02600a0c(&UnityEngine_Debug_TypeInfo,1,4,pSVar15,0,uVar34,0);
														func_0x02600a0c(&"The uv index is invalid. Must be in the range 0 to 7.");
														if (*(long *)(pMVar17 + 0x38) == 0) {
															func_0x025e3510(pMVar17);
														}
													}
													uVar11 = FUN_05448fc0(1,0);
													FUN_03224c80(pUVar16,uVar11,0,4,pSVar15,0,uVar34,0, *(undefined8 *)(*(long *)(pMVar17 + 0x38) + 8));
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
		LAB_02ca0bcc:
		ThrowNullReferenceException();
	}

	private void ConfirmPurchase()
	{
		uint uVar1;
		uint uVar2;
		ushort uVar3;
		float fVar4;
		undefined1 auVar5 [12];
		undefined1 auVar6 [12];
		ulonglong uVar7;
		Wardraft_CargoPlane_ArsenalMirrorPanel_c *pWVar8;
		bool bVar9;
		bool bVar10;
		int iVar11;
		undefined4 uVar12;
		Il2CppObject *__this_00;
		undefined8 uVar13;
		Wardraft_Arsenal_PurchaseErrors_c *method_00;
		Wardraft_Arsenal_Economy_c *pWVar14;
		Wardraft_Arsenal_IConsumableStore_o *pWVar15;
		System_Action_T1__T2__T3__T4__o *__this_01;
		VirtualInvokeData *pVVar16;
		UnityEngine_Transform_o *pUVar17;
		UnityEngine_RectTransform_o *__this_02;
		System_Collections_Generic_List_Vector3__o *pSVar18;
		System_Collections_Generic_List_Vector4__o *pSVar19;
		System_Collections_Generic_List_Vector2__o *__this_03;
		UnityEngine_Mesh_o *pUVar20;
		System_Action_T1__T2__o *__this_04;
		UnityEngine_AudioClip_o *pUVar21;
		undefined8 uVar22;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_06;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_07;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		System_String_o *method_08;
		MethodInfo *pMVar23;
		MethodInfo *pMVar24;
		undefined8 uVar25;
		code *UNRECOVERED_JUMPTABLE;
		MethodInfo *in_x5;
		void *pvVar26;
		Wardraft_Arsenal_DraftsStore_StaticFields *pWVar27;
		Wardraft_Arsenal_IConsumableStore_c *pWVar28;
		System_String_array *pSVar29;
		System_String_o **ppSVar30;
		Wardraft_CargoPlane_ArsenalMirrorPanel_StaticFields *pWVar31;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar32;
		ulong uVar33;
		System_String_o **ppSVar34;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar35;
		int *piVar36;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar37;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar38;
		System_String_o *pSVar39;
		Il2CppObject *pIVar40;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar41;
		Il2CppClass *pIVar42;
		void **ppvVar43;
		TMPro_TextMeshPro_o *pTVar44;
		uint uVar45;
		long lVar46;
		uint uVar47;
		float fVar48;
		float fVar49;
		undefined4 uVar50;
		float fVar51;
		float fVar52;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector4_o value_03;
		UnityEngine_Vector2_o value_04;
		UnityEngine_Vector2_o value_05;

		pIVar42 = this.popItem;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		pMVar24 = 0x0;
		bVar10 = UnityEngine_Object.op_Equality(pIVar42,null);
		if ((bVar10) || (this.popBusy != false)) {
			return;
		}
		this.popOpen = false;
		this.popBusy = true;
		this.popItem = 0x0;
		func_0x026009b8(&this.popItem,0);
		if ((pIVar42._1).byval_arg.bits == 6) {
			this.status = "OPENING THE STORE...";
			func_0x026009b8(&this.status);
			fVar49 = UnityEngine_Time.get_unscaledTime();
			this.statusUntil = fVar49 + 30.0;
			Wardraft_CargoPlane_ArsenalMirrorPanel.Layout(this,method_07);
			__this_04 =  func_0x02600c80(System_Action<DraftsStore_Outcome,_long>_TypeInfo);
			System_Action<Int32Enum,_long>.ctor(__this_04,this, (longlong)Method_Wardraft_CargoPlane_ArsenalMirrorPanel_<ConfirmPurchase>b__343_0__, 0x0);
			__this_00 =  func_0x02600c80(Wardraft_Arsenal_DraftsStore_<>c__DisplayClass14_0_TypeInfo);
			System_Object.ctor(__this_00);
			if (__this_00 == null) {
		LAB_02c8d1dc:
				ThrowNullReferenceException();
			}
			pIVar40 = __this_00 + 1;
			pIVar40.klass = pIVar42;
			func_0x026009b8(pIVar40,pIVar42);
			ppvVar43 = &__this_00[1].monitor;
			*ppvVar43 = __this_04;
			func_0x026009b8(ppvVar43,__this_04);
			pIVar42 = pIVar40.klass;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Equality(pIVar42,null);
			if (!bVar10) {
				if (pIVar40.klass == null) goto LAB_02c8d1dc;
				bVar10 = System_String.IsNullOrEmpty(*(System_String_o **)&(pIVar40.klass._1).this_arg.bits);
				if (!bVar10) {
					method_00 = Wardraft_Arsenal_PurchaseErrors_TypeInfo;
					if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					Wardraft_Arsenal_PurchaseErrors.Clear(method_00);
					pWVar14 = Wardraft_Arsenal_Economy_TypeInfo;
					if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
						pWVar14 = func_0x02600b6c();
					}
					bVar10 = Wardraft_Arsenal_Economy.get_Active(pWVar14);
					if (!bVar10) {
						pWVar14 = Wardraft_Arsenal_Economy_TypeInfo;
						if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
							pWVar14 = func_0x02600b6c();
						}
						bVar9 = Wardraft_Arsenal_Economy.get_ServerBacked(pWVar14);
						bVar10 = false;
						if (bVar9) {
							if (pIVar40.klass == null) goto LAB_02c8d1dc;
							pSVar39 = *(System_String_o **)&(pIVar40.klass._1).this_arg.bits;
							if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Arsenal_PurchaseErrors.Set("checkout",pSVar39,0,0,"the DRAFTS server is unreachable, try again in a minute",in_x5);
							pvVar26 = *ppvVar43;
							if (pvVar26 == (void *)0x0) {
								return;
							}
							UNRECOVERED_JUMPTABLE = *(code **)((long)pvVar26 + 0x18);
							uVar13 = *(undefined8 *)((long)pvVar26 + 0x40);
							uVar25 = *(undefined8 *)((long)pvVar26 + 0x28);
							uVar22 = 2;
							goto LAB_02c8cfec;
						}
					}
					pMVar24 = (ulong)bVar10;
					pWVar27 = Wardraft_Arsenal_DraftsStore_TypeInfo.static_fields;
					iVar11 = pWVar27._Busy_k__BackingField;
					if (cRam0000000005e0b631 == '\0') {
						pMVar24 = func_0x02600a0c(&Wardraft_Arsenal_DraftsStore_TypeInfo);
						cRam0000000005e0b631 = '\x01';
						pWVar27 = Wardraft_Arsenal_DraftsStore_TypeInfo.static_fields;
					}
					pWVar27._Busy_k__BackingField = iVar11 + 1;
					pWVar15 = Wardraft_Arsenal_DraftsStore.get_Current(pMVar24);
					if (pIVar40.klass != null) {
						uVar13 = *(undefined8 *)&(pIVar40.klass._1).this_arg.bits;
						__this_01 =  func_0x02600c80(System_Action<bool,_string,_bool,_string>_TypeInfo);
						System_Action<bool,_object,_bool,_object>.ctor(__this_01,__this_00, (longlong)Method_Wardraft_Arsenal_DraftsStore_<>c__DisplayClass14_0_<Buy>b__0__,null);
						if (pWVar15 != null) {
							pWVar28 = pWVar15.klass;
							uVar3._0_1_ = (pWVar28._2).rank;
							uVar3._1_1_ = (pWVar28._2).minimumAlignment;
							uVar33 = (ulong)uVar3;
							if (uVar33 != 0) {
								piVar36 = &((pWVar28._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar36 + -2)).interfaceType == Wardraft_Arsenal_IConsumableStore_TypeInfo) {
										pVVar16 = pWVar28.vtable + *piVar36;
										goto LAB_02c8d1bc;
									}
									uVar33 = uVar33 - 1;
									piVar36 = piVar36 + 4;
								} while (uVar33 != 0);
							}
							pVVar16 = (VirtualInvokeData *) func_0x025e35b8(pWVar15,Wardraft_Arsenal_IConsumableStore_TypeInfo,0);
		LAB_02c8d1bc:
							(*pVVar16.methodPtr)(pWVar15,uVar13,__this_01,pVVar16.method);
							return;
						}
					}
					goto LAB_02c8d1dc;
				}
			}
			pvVar26 = *ppvVar43;
			if (pvVar26 == (void *)0x0) {
				return;
			}
			UNRECOVERED_JUMPTABLE = *(code **)((long)pvVar26 + 0x18);
			uVar13 = *(undefined8 *)((long)pvVar26 + 0x40);
			uVar25 = *(undefined8 *)((long)pvVar26 + 0x28);
			uVar22 = 3;
		LAB_02c8cfec:
			(*UNRECOVERED_JUMPTABLE)(uVar13,uVar22,0,uVar25);
			return;
		}
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar11 = Wardraft_Arsenal_ArsenalStore.Purchase(pIVar42);
		this.popBusy = false;
		if (iVar11 == 3) {
			pUVar21 = Wardraft_CargoPlane_HoloSfx.get_Tick();
			Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar21,0.3,pMVar24);
			this.status = "ALREADY IN YOUR LOCKER";
			func_0x026009b8(&this.status);
			fVar49 = UnityEngine_Time.get_unscaledTime();
			fVar51 = 2.6;
		}
		else if (iVar11 == 0) {
			if ((pIVar42._1).byval_arg.bits != 5) {
				pMVar23 = extraout_x1_03;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar23 = extraout_x1_04;
				}
				Wardraft_CargoPlane_ArsenalMirrorPanel.EquipBought(pIVar42,pMVar23);
			}
			pUVar21 = Wardraft_CargoPlane_HoloSfx.get_Confirm();
			Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar21,0.5,pMVar24);
			pMVar24 = 0x0;
			pSVar39 = System_String.Concat((pIVar42._1).byval_arg.data," IS IN YOUR LOCKER");
			this.status = pSVar39;
			func_0x026009b8(&this.status);
			fVar49 = UnityEngine_Time.get_unscaledTime();
			fVar51 = 3.0;
		}
		else {
			pUVar21 = Wardraft_CargoPlane_HoloSfx.get_Deny();
			Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,pUVar21,0.4,pMVar24);
			ppSVar30 = &"CONNECT TO THE INTERNET TO BUY";
			if (iVar11 != 7) {
				ppSVar30 = &"NOT AVAILABLE";
			}
			ppSVar34 = &"NOT ENOUGH DRAFTS";
			if (iVar11 != 4) {
				ppSVar34 = ppSVar30;
			}
			this.status = *ppSVar34;
			func_0x026009b8(&this.status);
			fVar49 = UnityEngine_Time.get_unscaledTime();
			fVar51 = 2.6;
			this.wantGetDrafts = iVar11 == 4;
		}
		this.statusUntil = fVar49 + fVar51;
		pWVar37 = this.tabs;
		if (pWVar37 == null) goto LAB_02c985bc;
		uVar7 = pWVar37.Length;
		uVar33 = 0;
		do {
			if ((uint)uVar7 <= uVar33) goto LAB_02c985c0;
			pWVar38 = pWVar37[uVar33];
			if (pWVar38 == null) goto LAB_02c985bc;
			uVar45 = this.view;
			bVar10 = uVar33 == uVar45;
			fVar51 = *(float *)(&UNK_01156600 /* constant table: float[] {0.05, 0.16, 0.05, 0.25} or int[] {1028443341, 1042536202, 1028443341, 1048576000} */ + (ulong)bVar10 * 4);
			uVar33 = uVar33 + 1;
			fVar49 = 1.25;
			if (!bVar10) {
				fVar49 = 0.6;
			}
			pWVar38.selected = bVar10;
			pWVar38.fill = fVar51;
			pWVar38.edge = fVar49;
		} while (uVar33 != 3);
		lVar46 = 4;
		do {
			uVar47 = (int)lVar46 - 4;
			bVar10 = uVar45 == 0;
			if (uVar45 == 1) {
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar29 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
				if (pSVar29 == null) goto LAB_02c985bc;
				bVar10 = (int)uVar47 < (int)pSVar29.Length;
			}
			pWVar37 = this.subs;
			if (pWVar37 == null) goto LAB_02c985bc;
			if ((uint)pWVar37.Length <= uVar47) goto LAB_02c985c0;
			pWVar38 = pWVar37[lVar46 + -4];
			if (pWVar38 == null) goto LAB_02c985bc;
			pWVar38.on = bVar10;
			if (bVar10 == false) {
				bVar9 = false;
			}
			else {
				bVar9 = uVar47 == this.sub;
			}
			fVar51 = *(float *)(&UNK_011579b0 /* constant table: float[] {0.18, 0.04, 0.22, 1.4} or int[] {1043878380, 1025758986, 1046562734, 1068708659} */ + (ulong)!bVar9 * 4);
			fVar49 = 0.5;
			if (bVar9) {
				fVar49 = 1.2;
			}
			pWVar38.selected = bVar9;
			pTVar44 = pWVar38.label;
			pWVar38.fill = fVar51;
			pWVar38.edge = fVar49;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar44,bVar10,pMVar24);
			if (bVar10 != false) {
				pWVar37 = this.subs;
				if (pWVar37 == null) goto LAB_02c985bc;
				if ((uint)pWVar37.Length <= uVar47) goto LAB_02c985c0;
				if (pWVar37[lVar46 + -4] == null) goto LAB_02c985bc;
				pTVar44 = pWVar37[lVar46 + -4].label;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (uVar45 == 1) {
					pSVar29 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
				}
				else {
					pSVar29 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
				}
				if (pSVar29 == null) goto LAB_02c985bc;
				if ((uint)pSVar29.Length <= uVar47) goto LAB_02c985c0;
				if (pTVar44 == null) goto LAB_02c985bc;
				pMVar24 = 0x1;
				TMPro_TMP_Text.SetText(pTVar44,pSVar29[lVar46 + -4],true);
			}
			lVar46 = lVar46 + 1;
		} while ((int)lVar46 != 10);
		if (this.view == 1) {
			pTVar44 = this.title;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar29 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
			if (pSVar29 == null) goto LAB_02c985bc;
			uVar47 = (uint)pSVar29.Length;
			uVar2 = this.sub;
			uVar45 = uVar47 - 1;
			if ((int)uVar2 <= (int)uVar45) {
				uVar45 = uVar2;
			}
			uVar1 = 0;
			if (-1 < (int)uVar2) {
				uVar1 = uVar45;
			}
			if (uVar47 <= uVar1) {
		LAB_02c985c0:
				ThrowIndexOutOfRangeException();
			}
			ppSVar30 = pSVar29.m_Items + (long)(int)uVar1 + -4;
			ppSVar34 = &"STORE  -  ";
		LAB_02c97fe8:
			pSVar39 = System_String.Concat(*ppSVar34,ppSVar30[4]);
		}
		else {
			if (this.view == 0) {
				pTVar44 = this.title;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar29 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
				if (pSVar29 == null) goto LAB_02c985bc;
				if ((uint)pSVar29.Length <= (uint)this.sub) goto LAB_02c985c0;
				ppSVar30 = pSVar29.m_Items + (long)this.sub + -4;
				ppSVar34 = &"LOCKER  -  ";
				goto LAB_02c97fe8;
			}
			pTVar44 = this.title;
			pSVar39 = "DRAFTS";
		}
		if (pTVar44 == null) goto LAB_02c985bc;
		method_08 = 0x1;
		TMPro_TMP_Text.SetText(pTVar44,pSVar39,true);
		Wardraft_CargoPlane_ArsenalMirrorPanel.Fill(this,method_01);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutTiles(this,method_02);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutBadges(this,method_03);
		fVar51 = this.scroll;
		iVar11 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_04);
		fVar49 = (float)iVar11 * 0.215 + -0.43;
		if (fVar49 <= 0.0) {
			fVar49 = 0.0;
		}
		if (fVar51 <= fVar49) {
			fVar49 = fVar51;
		}
		if (fVar51 < 0.0) {
			fVar49 = 0.0;
		}
		this.scroll = fVar49;
		if ((this.status == null) || (fVar49 = UnityEngine_Time.get_unscaledTime(), this.statusUntil <= fVar49)) {
			if (this.shown == null) goto LAB_02c985bc;
			if (this.shown._size == 0) {
				if (this.view == 0) {
					ppSVar30 = &"NOTHING HERE YET";
				}
				else if (this.view == 1) {
					if (this.sub == 5) goto LAB_02c980bc;
					ppSVar30 = &"COMING SOON";
				}
				else {
					ppSVar30 = &"OPENING SOON";
				}
				goto LAB_02c98100;
			}
		LAB_02c980bc:
			pTVar44 = this.message;
		LAB_02c98194:
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar44,false,method_08);
		}
		else {
			ppSVar30 = &this.status;
		LAB_02c98100:
			pSVar39 = *ppSVar30;
			pTVar44 = this.message;
			if (pSVar39 == null) goto LAB_02c98194;
			bVar10 = this.popOpen;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar44,bVar10 != true,method_08);
			if (this.message == null) goto LAB_02c985bc;
			method_08 = 0x1;
			TMPro_TMP_Text.SetText(this.message,pSVar39,true);
			if (this.message == null) goto LAB_02c985bc;
			pUVar17 = TMPro_TextMeshPro.get_transform(this.message);
			if (this.shown == null) goto LAB_02c985bc;
			bVar10 = this.view != 1;
			if (this.shown._size == 0) {
				if (bVar10) {
					uVar50 = 0x3ca3d70a;
				}
				else {
					uVar50 = *(undefined4 *)(&UNK_01156ec8 /* constant table: float[] {0.02, -0.229, -0.18, 0.18} or int[] {1017370378, -1100316934, -1103605268, 1043878380} */ + (ulong)(this.sub == 5) * 4);
				}
			}
			else if ((bVar10) || (this.sub != 5)) {
				uVar50 = 0xbe71a9fc;
			}
			else {
				uVar50 = 0xbe6a7efa;
			}
			if (pUVar17 == null) goto LAB_02c985bc;
			auVar6._4_4_ = 0xbb83126f;
			auVar6._0_4_ = uVar50;
			auVar6._8_4_ = 0;
			UnityEngine_Transform.set_localPosition(pUVar17,(UnityEngine_Vector3_o)(auVar6 << 0x20));
			if (this.shown == null) goto LAB_02c985bc;
			if (this.shown._size == 0) {
				if (this.view == 1) {
					bVar10 = this.sub == 5;
				}
				else {
					bVar10 = false;
				}
				bVar10 = (bool)(bVar10 ^ 1);
			}
			else {
				bVar10 = false;
			}
			if (this.message == null) goto LAB_02c985bc;
			__this_02 = TMPro_TMP_Text.get_rectTransform(this.message);
			if (__this_02 == null) goto LAB_02c985bc;
			fVar49 = *(float *)(&UNK_01156aa8 /* constant table: float[] {0.05, 0.03, -0.6, 0.56} or int[] {1028443341, 1022739087, -1088841318, 1057971241} */ + (ulong)!bVar10 * 4);
			value_04.y = fVar49;
			value_04.x = 0.78;
			UnityEngine_RectTransform.set_sizeDelta(__this_02,value_04);
			if (this.message == null) goto LAB_02c985bc;
			TMPro_TMP_Text.set_fontSizeMax(this.message,fVar49 * 7.2);
		}
		pSVar39 = "GET DRAFTS";
		if (this.wantGetDrafts == false) {
			if (this.view == 1) {
				pWVar41 = this.selected;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_08 = 0x0;
				bVar10 = UnityEngine_Object.op_Inequality(pWVar41,null);
				if ((bVar10) && ((this.view != 1 || (this.sub != 5)))) {
					if (this.selected == null) goto LAB_02c985bc;
					pSVar39 = this.selected.id;
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar39);
					pWVar41 = this.selected;
					if (bVar10) {
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar10 = Wardraft_Arsenal_ArsenalStore.IsEquipped(pWVar41);
						ppSVar30 = &"EQUIPPED";
						if (!bVar10) {
							ppSVar30 = &"EQUIP";
						}
						pSVar39 = *ppSVar30;
						goto LAB_02c982a0;
					}
					if (pWVar41 == null) goto LAB_02c985bc;
					pSVar39 = Wardraft_Arsenal_Wallet.Format((long)pWVar41.price);
					method_08 = " DRAFTS";
					pSVar39 = System_String.Concat("BUY  ",pSVar39," DRAFTS");
					bVar10 = true;
					goto LAB_02c982a4;
				}
			}
			pWVar38 = this.actionEl;
			bVar10 = false;
		LAB_02c9834c:
			if (pWVar38 == null) goto LAB_02c985bc;
			pWVar38.on = false;
		}
		else {
		LAB_02c982a0:
			bVar10 = false;
		LAB_02c982a4:
			pWVar38 = this.actionEl;
			if (pSVar39 == null) goto LAB_02c9834c;
			if (((pWVar38 == null) || (pWVar38.on = (bool)(this.popOpen ^ 1), pWVar38 == null)) || (pWVar38.label == null)) goto LAB_02c985bc;
			method_08 = 0x1;
			TMPro_TMP_Text.SetText(pWVar38.label,pSVar39,true);
			pWVar38 = this.actionEl;
			if (pWVar38 == null) goto LAB_02c985bc;
		}
		pTVar44 = pWVar38.label;
		bVar9 = pWVar38.on;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar44,bVar9 != false,method_08);
		pWVar38 = this.actionEl;
		if (pWVar38 == null) {
		LAB_02c985bc:
			ThrowNullReferenceException();
		}
		bVar9 = this.wantGetDrafts;
		pWVar38.tinted = bVar10;
		iVar11 = 10;
		if (bVar9 != false || bVar10) {
			iVar11 = 5;
		}
		pWVar38.cell = iVar11;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar8 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo;
		pWVar31 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields;
		fVar49 = (pWVar31.Green).a;
		fVar51 = (pWVar31.Green).r;
		fVar52 = (pWVar31.Green).g;
		(pWVar38.tint).b = (pWVar31.Green).b;
		(pWVar38.tint).a = fVar49;
		(pWVar38.tint).r = fVar51;
		(pWVar38.tint).g = fVar52;
		pWVar38 = this.actionEl;
		if (bVar10) {
			if ((pWVar38 == null) || (pWVar38.fill = 0.26, pWVar38 == null)) goto LAB_02c985bc;
			fVar49 = 1.3;
		}
		else {
			if (pWVar38 == null) goto LAB_02c985bc;
			uVar33 = (ulong)(this.wantGetDrafts == false);
			fVar49 = *(float *)(&UNK_01156c60 /* constant table: float[] {1.3, 0.6, 0.4, 0.55} or int[] {1067869798, 1058642330, 1053609165, 1057803469} */ + uVar33 * 4);
			pWVar38.fill = *(float *)(&UNK_01157b78 /* constant table: float[] {0.18, 0.08, 0.3, 1.5} or int[] {1043878380, 1034147594, 1050253722, 1069547520} */ + uVar33 * 4);
		}
		pWVar38.edge = fVar49;
		pWVar38 = this.creditsEl;
		if (pWVar38 == null) goto LAB_02c985bc;
		bVar10 = this.popOpen;
		pTVar44 = pWVar38.label;
		pWVar38.on = (bool)(bVar10 ^ 1);
		if ((pWVar8._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar44,bVar10 == false,method_08);
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(this.creditsAmount,this.popOpen == false, method_08);
		ppSVar30 = &"";
		if ((this.view == 2) && (ppSVar30 = &"PURCHASES GO THROUGH THE META STORE", this.popOpen != false)) {
			ppSVar30 = &"";
		}
		if (this.footer == null) goto LAB_02c985bc;
		pMVar23 = 0x1;
		TMPro_TMP_Text.SetText(this.footer,*ppSVar30,true);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutPopup(this,method_05);
		uVar45 = this.hovered;
		pMVar24 = (ulong)uVar45;
		if ((-1 < (int)uVar45) && (pWVar38 = Wardraft_CargoPlane_ArsenalMirrorPanel.Find(this,uVar45,pMVar23), pMVar24 = extraout_x1, pWVar38 == null)) {
			this.hovered = -1;
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,pMVar24);
		this.shownScroll = this.scroll;
		pUVar17 = this.scrollRoot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar10 = UnityEngine_Object.op_Inequality(pUVar17,null);
		pMVar24 = extraout_x1_00;
		if (bVar10) {
			if (this.scrollRoot == null) goto LAB_02ca0bcc;
			auVar5._4_8_ = 0;
			auVar5._0_4_ = this.scroll;
			UnityEngine_Transform.set_localPosition(this.scrollRoot,(UnityEngine_Vector3_o)(auVar5 << 0x20));
			pMVar24 = extraout_x1_01;
		}
		iVar11 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,pMVar24);
		fVar49 = (float)iVar11 * 0.215 + -0.43;
		if (fVar49 <= 0.0) {
			fVar49 = 0.0;
		}
		if (fVar49 <= 0.001) {
			bVar10 = false;
		}
		else {
			bVar10 = this.popOpen == false;
		}
		pWVar38 = this.barTrack;
		if (pWVar38 == null) goto LAB_02ca0bcc;
		pWVar35 = this.barThumb;
		if (pWVar38.on == bVar10) {
			if (pWVar35 == null) goto LAB_02ca0bcc;
			if (pWVar35.on != bVar10) goto LAB_02ca093c;
		}
		else {
			if (pWVar35 == null) goto LAB_02ca0bcc;
		LAB_02ca093c:
			pWVar35.on = bVar10;
			pWVar38.on = bVar10;
			Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,method_06);
		}
		if (bVar10 == false) {
			return;
		}
		if (this.barThumb != null) {
			iVar11 = this.barThumb.v;
			if (iVar11 < 0) {
				return;
			}
			if ((this.main != null) && (pSVar18 = this.main.pos, pSVar18 != null))
			{
				fVar51 = (0.43 / (fVar49 + 0.43)) * 0.43;
				if (fVar51 <= 0.04) {
					fVar51 = 0.04;
				}
				fVar52 = fVar51 * 0.5;
				fVar49 = (0.215 - fVar52) - (0.43 - fVar51) * (this.scroll / fVar49);
				value.y = fVar49 - fVar52;
				value.x = 0.395;
				value.z = -0.0015;
				System_Collections_Generic_List<Vector3>.set_Item(pSVar18,iVar11,value, Method_System_Collections_Generic_List<Vector3>_set_Item__);
				if ((this.main != null) && (pSVar18 = this.main.pos, pSVar18 != null)) {
					value_00.y = fVar49 - fVar52;
					value_00.x = 0.405;
					value_00.z = -0.0015;
					System_Collections_Generic_List<Vector3>.set_Item(pSVar18,iVar11 + 1,value_00, Method_System_Collections_Generic_List<Vector3>_set_Item__);
					if ((this.main != null) && (pSVar18 = this.main.pos, pSVar18 != null)) {
						value_01.y = fVar52 + fVar49;
						value_01.x = 0.405;
						value_01.z = -0.0015;
						System_Collections_Generic_List<Vector3>.set_Item(pSVar18,iVar11 + 2,value_01,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
						if ((this.main != null) && (pSVar18 = this.main.pos, pSVar18 != null)) {
							value_02.y = fVar52 + fVar49;
							value_02.x = 0.395;
							value_02.z = -0.0015;
							System_Collections_Generic_List<Vector3>.set_Item(pSVar18,iVar11 + 3,value_02,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
							if (this.barThumb != null) {
								fVar52 = this.barThumb.edge;
								uVar45 = 0;
								do {
									if ((this.main == null) || (pSVar19 = this.main.rect, pSVar19 == null)) goto LAB_02ca0bcc;
									value_03.y = fVar51;
									value_03.x = 0.01;
									lVar46 = (ulong)(uint)fVar52 << 0x20;
									value_03.z = (float)(int)lVar46;
									value_03.w = (float)(int)((ulong)lVar46 >> 0x20);
									System_Collections_Generic_List<Vector4>.set_Item(pSVar19,iVar11 + uVar45,value_03,  Method_System_Collections_Generic_List<Vector4>_set_Item__);
									if ((this.main == null) || (__this_03 = this.main.uv, __this_03 == null)) goto LAB_02ca0bcc;
									fVar4 = fVar51;
									if (uVar45 < 2) {
										fVar4 = 0.0;
									}
									fVar48 = 0.01;
									if (1 < uVar45 - 1) {
										fVar48 = 0.0;
									}
									value_05.y = fVar4;
									value_05.x = fVar48;
									System_Collections_Generic_List<Vector2>.set_Item(__this_03,iVar11 + uVar45,value_05,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
									uVar45 = uVar45 + 1;
								} while (uVar45 != 4);
								pWVar38 = this.barThumb;
								if (pWVar38 != null) {
									(pWVar38.pos).x = 0.4;
									(pWVar38.pos).y = fVar49;
									pWVar38 = this.barThumb;
									if (pWVar38 != null) {
										(pWVar38.size).x = 0.01;
										(pWVar38.size).y = fVar51;
										pWVar32 = this.main;
										if ((pWVar32 != null) && (pWVar32.mesh != null)) {
											UnityEngine_Mesh.SetVertices(pWVar32.mesh,pWVar32.pos);
											pWVar32 = this.main;
											if ((pWVar32 != null) && (pWVar32.mesh != null)) {
												UnityEngine_Mesh.SetUVs(pWVar32.mesh,0,pWVar32.uv);
												pWVar32 = this.main;
												if ((pWVar32 != null) && (pUVar20 = pWVar32.mesh, pUVar20 != null)) {
													pSVar19 = pWVar32.rect;
													uVar50 = FUN_0323519c(pSVar19, Method_UnityEngine_NoAllocHelpers_SafeLength<Vector4>__);
													pMVar24 = Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__;
													if (*(long *)(Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__ + 0x38) == 0) {
														func_0x02600a0c(&UnityEngine_Debug_TypeInfo,1,4,pSVar19,0,uVar50,0);
														func_0x02600a0c(&"The uv index is invalid. Must be in the range 0 to 7.");
														if (*(long *)(pMVar24 + 0x38) == 0) {
															func_0x025e3510(pMVar24);
														}
													}
													uVar12 = FUN_05448fc0(1,0);
													FUN_03224c80(pUVar20,uVar12,0,4,pSVar19,0,uVar50,0, *(undefined8 *)(*(long *)(pMVar24 + 0x38) + 8));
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
		LAB_02ca0bcc:
		ThrowNullReferenceException();
	}

	private static void EquipBought(ArsenalItemDefinition it)
	{
		int iVar1;
		bool bVar2;
		Wardraft_Cosmetics_CosmeticPreview_c *method_00;
		System_String_o *slot;
		MethodInfo *extraout_x1;
		Wardraft_Cosmetics_CosmeticPreview_StaticFields *pWVar3;

		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo,method);
		}
		slot = Wardraft_Arsenal_ArsenalStore.SlotOf(it);
		if (it != null) {
			Wardraft_Arsenal_ArsenalStore.EquipSlot(slot,it.id);
			iVar1 = it.category;
			if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = Wardraft_Cosmetics_CosmeticPreview_TypeInfo;
			if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar2 = Wardraft_Cosmetics_CosmeticPreview.get_Active(method_00);
			if (iVar1 == 1) {
				if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Cosmetics_CosmeticPreview_TypeInfo);
				}
				Wardraft_Cosmetics_CosmeticPreview.mask = -1;
			}
			else if (iVar1 == 2) {
				if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Cosmetics_CosmeticPreview_TypeInfo);
				}
				Wardraft_Cosmetics_CosmeticPreview.outfit = -1;
			}
			else if (iVar1 == 0) {
				if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Cosmetics_CosmeticPreview_TypeInfo);
				}
				pWVar3 = Wardraft_Cosmetics_CosmeticPreview_TypeInfo.static_fields;
				pWVar3.helmetSet = false;
				pWVar3.helmet = 0x0;
				func_0x026009b8(Wardraft_Cosmetics_CosmeticPreview_TypeInfo.static_fields,0);
			}
			if (bVar2) {
				if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = Wardraft_Cosmetics_CosmeticPreview._Version_k__BackingField;
				if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Cosmetics_CosmeticPreview._Version_k__BackingField = iVar1 + 1;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public void TestOpenPopup(ArsenalItemDefinition it)
	{
		uint uVar1;
		uint uVar2;
		float fVar3;
		undefined1 auVar4 [12];
		undefined1 auVar5 [12];
		ulonglong uVar6;
		Wardraft_CargoPlane_ArsenalMirrorPanel_c *pWVar7;
		bool bVar8;
		bool bVar9;
		int iVar10;
		undefined4 uVar11;
		System_String_o *pSVar12;
		UnityEngine_Transform_o *pUVar13;
		UnityEngine_RectTransform_o *__this_00;
		System_Collections_Generic_List_Vector3__o *pSVar14;
		System_Collections_Generic_List_Vector4__o *pSVar15;
		System_Collections_Generic_List_Vector2__o *__this_01;
		UnityEngine_Mesh_o *pUVar16;
		UnityEngine_AudioClip_o *c;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *pMVar17;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_05;
		MethodInfo *method_06;
		System_String_o *method_07;
		MethodInfo *method_08;
		ulong uVar18;
		System_String_array *pSVar19;
		System_String_o **ppSVar20;
		Wardraft_CargoPlane_ArsenalMirrorPanel_StaticFields *pWVar21;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar22;
		System_String_o **ppSVar23;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar24;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar25;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar26;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar27;
		TMPro_TextMeshPro_o *pTVar28;
		uint uVar29;
		long lVar30;
		uint uVar31;
		float fVar32;
		float fVar33;
		undefined4 uVar34;
		float fVar35;
		float fVar36;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector2_o value_03;
		UnityEngine_Vector2_o value_04;
		UnityEngine_Vector4_o value_05;

		this.popItem = it;
		func_0x026009b8(&this.popItem);
		this.popOpen = true;
		this.popBusy = false;
		this.popClaim = false;
		Wardraft_CargoPlane_ArsenalMirrorPanel.ResetDrags(this,method_06);
		this.velocity = 0.0;
		c = Wardraft_CargoPlane_HoloSfx.get_Tick();
		Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,c,0.45,method);
		pWVar25 = this.tabs;
		if (pWVar25 == null) goto LAB_02c985bc;
		uVar6 = pWVar25.Length;
		uVar18 = 0;
		do {
			if ((uint)uVar6 <= uVar18) goto LAB_02c985c0;
			pWVar26 = pWVar25[uVar18];
			if (pWVar26 == null) goto LAB_02c985bc;
			uVar29 = this.view;
			bVar8 = uVar18 == uVar29;
			fVar35 = *(float *)(&UNK_01156600 /* constant table: float[] {0.05, 0.16, 0.05, 0.25} or int[] {1028443341, 1042536202, 1028443341, 1048576000} */ + (ulong)bVar8 * 4);
			uVar18 = uVar18 + 1;
			fVar32 = 1.25;
			if (!bVar8) {
				fVar32 = 0.6;
			}
			pWVar26.selected = bVar8;
			pWVar26.fill = fVar35;
			pWVar26.edge = fVar32;
		} while (uVar18 != 3);
		lVar30 = 4;
		do {
			uVar31 = (int)lVar30 - 4;
			bVar8 = uVar29 == 0;
			if (uVar29 == 1) {
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar19 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
				if (pSVar19 == null) goto LAB_02c985bc;
				bVar8 = (int)uVar31 < (int)pSVar19.Length;
			}
			pWVar25 = this.subs;
			if (pWVar25 == null) goto LAB_02c985bc;
			if ((uint)pWVar25.Length <= uVar31) goto LAB_02c985c0;
			pWVar26 = pWVar25[lVar30 + -4];
			if (pWVar26 == null) goto LAB_02c985bc;
			pWVar26.on = bVar8;
			if (bVar8 == false) {
				bVar9 = false;
			}
			else {
				bVar9 = uVar31 == this.sub;
			}
			fVar35 = *(float *)(&UNK_011579b0 /* constant table: float[] {0.18, 0.04, 0.22, 1.4} or int[] {1043878380, 1025758986, 1046562734, 1068708659} */ + (ulong)!bVar9 * 4);
			fVar32 = 0.5;
			if (bVar9) {
				fVar32 = 1.2;
			}
			pWVar26.selected = bVar9;
			pTVar28 = pWVar26.label;
			pWVar26.fill = fVar35;
			pWVar26.edge = fVar32;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar28,bVar8,method);
			if (bVar8 != false) {
				pWVar25 = this.subs;
				if (pWVar25 == null) goto LAB_02c985bc;
				if ((uint)pWVar25.Length <= uVar31) goto LAB_02c985c0;
				if (pWVar25[lVar30 + -4] == null) goto LAB_02c985bc;
				pTVar28 = pWVar25[lVar30 + -4].label;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (uVar29 == 1) {
					pSVar19 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
				}
				else {
					pSVar19 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
				}
				if (pSVar19 == null) goto LAB_02c985bc;
				if ((uint)pSVar19.Length <= uVar31) goto LAB_02c985c0;
				if (pTVar28 == null) goto LAB_02c985bc;
				method = 0x1;
				TMPro_TMP_Text.SetText(pTVar28,pSVar19[lVar30 + -4],true);
			}
			lVar30 = lVar30 + 1;
		} while ((int)lVar30 != 10);
		if (this.view == 1) {
			pTVar28 = this.title;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar19 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
			if (pSVar19 == null) goto LAB_02c985bc;
			uVar31 = (uint)pSVar19.Length;
			uVar2 = this.sub;
			uVar29 = uVar31 - 1;
			if ((int)uVar2 <= (int)uVar29) {
				uVar29 = uVar2;
			}
			uVar1 = 0;
			if (-1 < (int)uVar2) {
				uVar1 = uVar29;
			}
			if (uVar31 <= uVar1) {
		LAB_02c985c0:
				ThrowIndexOutOfRangeException();
			}
			ppSVar20 = pSVar19.m_Items + (long)(int)uVar1 + -4;
			ppSVar23 = &"STORE  -  ";
		LAB_02c97fe8:
			pSVar12 = System_String.Concat(*ppSVar23,ppSVar20[4]);
		}
		else {
			if (this.view == 0) {
				pTVar28 = this.title;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar19 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
				if (pSVar19 == null) goto LAB_02c985bc;
				if ((uint)pSVar19.Length <= (uint)this.sub) goto LAB_02c985c0;
				ppSVar20 = pSVar19.m_Items + (long)this.sub + -4;
				ppSVar23 = &"LOCKER  -  ";
				goto LAB_02c97fe8;
			}
			pTVar28 = this.title;
			pSVar12 = "DRAFTS";
		}
		if (pTVar28 == null) goto LAB_02c985bc;
		method_07 = 0x1;
		TMPro_TMP_Text.SetText(pTVar28,pSVar12,true);
		Wardraft_CargoPlane_ArsenalMirrorPanel.Fill(this,method_00);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutTiles(this,method_01);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutBadges(this,method_02);
		fVar35 = this.scroll;
		iVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_03);
		fVar32 = (float)iVar10 * 0.215 + -0.43;
		if (fVar32 <= 0.0) {
			fVar32 = 0.0;
		}
		if (fVar35 <= fVar32) {
			fVar32 = fVar35;
		}
		if (fVar35 < 0.0) {
			fVar32 = 0.0;
		}
		this.scroll = fVar32;
		if ((this.status == null) || (fVar32 = UnityEngine_Time.get_unscaledTime(), this.statusUntil <= fVar32)) {
			if (this.shown == null) goto LAB_02c985bc;
			if (this.shown._size == 0) {
				if (this.view == 0) {
					ppSVar20 = &"NOTHING HERE YET";
				}
				else if (this.view == 1) {
					if (this.sub == 5) goto LAB_02c980bc;
					ppSVar20 = &"COMING SOON";
				}
				else {
					ppSVar20 = &"OPENING SOON";
				}
				goto LAB_02c98100;
			}
		LAB_02c980bc:
			pTVar28 = this.message;
		LAB_02c98194:
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar28,false,method_07);
		}
		else {
			ppSVar20 = &this.status;
		LAB_02c98100:
			pSVar12 = *ppSVar20;
			pTVar28 = this.message;
			if (pSVar12 == null) goto LAB_02c98194;
			bVar8 = this.popOpen;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar28,bVar8 != true,method_07);
			if (this.message == null) goto LAB_02c985bc;
			method_07 = 0x1;
			TMPro_TMP_Text.SetText(this.message,pSVar12,true);
			if (this.message == null) goto LAB_02c985bc;
			pUVar13 = TMPro_TextMeshPro.get_transform(this.message);
			if (this.shown == null) goto LAB_02c985bc;
			bVar8 = this.view != 1;
			if (this.shown._size == 0) {
				if (bVar8) {
					uVar34 = 0x3ca3d70a;
				}
				else {
					uVar34 = *(undefined4 *)(&UNK_01156ec8 /* constant table: float[] {0.02, -0.229, -0.18, 0.18} or int[] {1017370378, -1100316934, -1103605268, 1043878380} */ + (ulong)(this.sub == 5) * 4);
				}
			}
			else if ((bVar8) || (this.sub != 5)) {
				uVar34 = 0xbe71a9fc;
			}
			else {
				uVar34 = 0xbe6a7efa;
			}
			if (pUVar13 == null) goto LAB_02c985bc;
			auVar5._4_4_ = 0xbb83126f;
			auVar5._0_4_ = uVar34;
			auVar5._8_4_ = 0;
			UnityEngine_Transform.set_localPosition(pUVar13,(UnityEngine_Vector3_o)(auVar5 << 0x20));
			if (this.shown == null) goto LAB_02c985bc;
			if (this.shown._size == 0) {
				if (this.view == 1) {
					bVar8 = this.sub == 5;
				}
				else {
					bVar8 = false;
				}
				bVar8 = (bool)(bVar8 ^ 1);
			}
			else {
				bVar8 = false;
			}
			if (this.message == null) goto LAB_02c985bc;
			__this_00 = TMPro_TMP_Text.get_rectTransform(this.message);
			if (__this_00 == null) goto LAB_02c985bc;
			fVar32 = *(float *)(&UNK_01156aa8 /* constant table: float[] {0.05, 0.03, -0.6, 0.56} or int[] {1028443341, 1022739087, -1088841318, 1057971241} */ + (ulong)!bVar8 * 4);
			value_03.y = fVar32;
			value_03.x = 0.78;
			UnityEngine_RectTransform.set_sizeDelta(__this_00,value_03);
			if (this.message == null) goto LAB_02c985bc;
			TMPro_TMP_Text.set_fontSizeMax(this.message,fVar32 * 7.2);
		}
		pSVar12 = "GET DRAFTS";
		if (this.wantGetDrafts == false) {
			if (this.view == 1) {
				pWVar27 = this.selected;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_07 = 0x0;
				bVar8 = UnityEngine_Object.op_Inequality(pWVar27,null);
				if ((bVar8) && ((this.view != 1 || (this.sub != 5)))) {
					if (this.selected == null) goto LAB_02c985bc;
					pSVar12 = this.selected.id;
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar12);
					pWVar27 = this.selected;
					if (bVar8) {
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar8 = Wardraft_Arsenal_ArsenalStore.IsEquipped(pWVar27);
						ppSVar20 = &"EQUIPPED";
						if (!bVar8) {
							ppSVar20 = &"EQUIP";
						}
						pSVar12 = *ppSVar20;
						goto LAB_02c982a0;
					}
					if (pWVar27 == null) goto LAB_02c985bc;
					pSVar12 = Wardraft_Arsenal_Wallet.Format((long)pWVar27.price);
					method_07 = " DRAFTS";
					pSVar12 = System_String.Concat("BUY  ",pSVar12," DRAFTS");
					bVar8 = true;
					goto LAB_02c982a4;
				}
			}
			pWVar26 = this.actionEl;
			bVar8 = false;
		LAB_02c9834c:
			if (pWVar26 == null) goto LAB_02c985bc;
			pWVar26.on = false;
		}
		else {
		LAB_02c982a0:
			bVar8 = false;
		LAB_02c982a4:
			pWVar26 = this.actionEl;
			if (pSVar12 == null) goto LAB_02c9834c;
			if (((pWVar26 == null) || (pWVar26.on = (bool)(this.popOpen ^ 1), pWVar26 == null)) || (pWVar26.label == null)) goto LAB_02c985bc;
			method_07 = 0x1;
			TMPro_TMP_Text.SetText(pWVar26.label,pSVar12,true);
			pWVar26 = this.actionEl;
			if (pWVar26 == null) goto LAB_02c985bc;
		}
		pTVar28 = pWVar26.label;
		bVar9 = pWVar26.on;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar28,bVar9 != false,method_07);
		pWVar26 = this.actionEl;
		if (pWVar26 == null) {
		LAB_02c985bc:
			ThrowNullReferenceException();
		}
		bVar9 = this.wantGetDrafts;
		pWVar26.tinted = bVar8;
		iVar10 = 10;
		if (bVar9 != false || bVar8) {
			iVar10 = 5;
		}
		pWVar26.cell = iVar10;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo;
		pWVar21 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields;
		fVar32 = (pWVar21.Green).a;
		fVar35 = (pWVar21.Green).r;
		fVar36 = (pWVar21.Green).g;
		(pWVar26.tint).b = (pWVar21.Green).b;
		(pWVar26.tint).a = fVar32;
		(pWVar26.tint).r = fVar35;
		(pWVar26.tint).g = fVar36;
		pWVar26 = this.actionEl;
		if (bVar8) {
			if ((pWVar26 == null) || (pWVar26.fill = 0.26, pWVar26 == null)) goto LAB_02c985bc;
			fVar32 = 1.3;
		}
		else {
			if (pWVar26 == null) goto LAB_02c985bc;
			uVar18 = (ulong)(this.wantGetDrafts == false);
			fVar32 = *(float *)(&UNK_01156c60 /* constant table: float[] {1.3, 0.6, 0.4, 0.55} or int[] {1067869798, 1058642330, 1053609165, 1057803469} */ + uVar18 * 4);
			pWVar26.fill = *(float *)(&UNK_01157b78 /* constant table: float[] {0.18, 0.08, 0.3, 1.5} or int[] {1043878380, 1034147594, 1050253722, 1069547520} */ + uVar18 * 4);
		}
		pWVar26.edge = fVar32;
		pWVar26 = this.creditsEl;
		if (pWVar26 == null) goto LAB_02c985bc;
		bVar8 = this.popOpen;
		pTVar28 = pWVar26.label;
		pWVar26.on = (bool)(bVar8 ^ 1);
		if ((pWVar7._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar28,bVar8 == false,method_07);
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(this.creditsAmount,this.popOpen == false, method_07);
		ppSVar20 = &"";
		if ((this.view == 2) && (ppSVar20 = &"PURCHASES GO THROUGH THE META STORE", this.popOpen != false)) {
			ppSVar20 = &"";
		}
		if (this.footer == null) goto LAB_02c985bc;
		method_08 = 0x1;
		TMPro_TMP_Text.SetText(this.footer,*ppSVar20,true);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutPopup(this,method_04);
		uVar29 = this.hovered;
		pMVar17 = (ulong)uVar29;
		if ((-1 < (int)uVar29) && (pWVar26 = Wardraft_CargoPlane_ArsenalMirrorPanel.Find(this,uVar29,method_08), pMVar17 = extraout_x1, pWVar26 == null)) {
			this.hovered = -1;
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,pMVar17);
		this.shownScroll = this.scroll;
		pUVar13 = this.scrollRoot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Inequality(pUVar13,null);
		pMVar17 = extraout_x1_00;
		if (bVar8) {
			if (this.scrollRoot == null) goto LAB_02ca0bcc;
			auVar4._4_8_ = 0;
			auVar4._0_4_ = this.scroll;
			UnityEngine_Transform.set_localPosition(this.scrollRoot,(UnityEngine_Vector3_o)(auVar4 << 0x20));
			pMVar17 = extraout_x1_01;
		}
		iVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,pMVar17);
		fVar32 = (float)iVar10 * 0.215 + -0.43;
		if (fVar32 <= 0.0) {
			fVar32 = 0.0;
		}
		if (fVar32 <= 0.001) {
			bVar8 = false;
		}
		else {
			bVar8 = this.popOpen == false;
		}
		pWVar26 = this.barTrack;
		if (pWVar26 == null) goto LAB_02ca0bcc;
		pWVar24 = this.barThumb;
		if (pWVar26.on == bVar8) {
			if (pWVar24 == null) goto LAB_02ca0bcc;
			if (pWVar24.on != bVar8) goto LAB_02ca093c;
		}
		else {
			if (pWVar24 == null) goto LAB_02ca0bcc;
		LAB_02ca093c:
			pWVar24.on = bVar8;
			pWVar26.on = bVar8;
			Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,method_05);
		}
		if (bVar8 == false) {
			return;
		}
		if (this.barThumb != null) {
			iVar10 = this.barThumb.v;
			if (iVar10 < 0) {
				return;
			}
			if ((this.main != null) && (pSVar14 = this.main.pos, pSVar14 != null))
			{
				fVar35 = (0.43 / (fVar32 + 0.43)) * 0.43;
				if (fVar35 <= 0.04) {
					fVar35 = 0.04;
				}
				fVar36 = fVar35 * 0.5;
				fVar32 = (0.215 - fVar36) - (0.43 - fVar35) * (this.scroll / fVar32);
				value.y = fVar32 - fVar36;
				value.x = 0.395;
				value.z = -0.0015;
				System_Collections_Generic_List<Vector3>.set_Item(pSVar14,iVar10,value, Method_System_Collections_Generic_List<Vector3>_set_Item__);
				if ((this.main != null) && (pSVar14 = this.main.pos, pSVar14 != null)) {
					value_00.y = fVar32 - fVar36;
					value_00.x = 0.405;
					value_00.z = -0.0015;
					System_Collections_Generic_List<Vector3>.set_Item(pSVar14,iVar10 + 1,value_00, Method_System_Collections_Generic_List<Vector3>_set_Item__);
					if ((this.main != null) && (pSVar14 = this.main.pos, pSVar14 != null)) {
						value_01.y = fVar36 + fVar32;
						value_01.x = 0.405;
						value_01.z = -0.0015;
						System_Collections_Generic_List<Vector3>.set_Item(pSVar14,iVar10 + 2,value_01,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
						if ((this.main != null) && (pSVar14 = this.main.pos, pSVar14 != null)) {
							value_02.y = fVar36 + fVar32;
							value_02.x = 0.395;
							value_02.z = -0.0015;
							System_Collections_Generic_List<Vector3>.set_Item(pSVar14,iVar10 + 3,value_02,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
							if (this.barThumb != null) {
								fVar36 = this.barThumb.edge;
								uVar29 = 0;
								do {
									if ((this.main == null) || (pSVar15 = this.main.rect, pSVar15 == null)) goto LAB_02ca0bcc;
									value_05.y = fVar35;
									value_05.x = 0.01;
									lVar30 = (ulong)(uint)fVar36 << 0x20;
									value_05.z = (float)(int)lVar30;
									value_05.w = (float)(int)((ulong)lVar30 >> 0x20);
									System_Collections_Generic_List<Vector4>.set_Item(pSVar15,iVar10 + uVar29,value_05,  Method_System_Collections_Generic_List<Vector4>_set_Item__);
									if ((this.main == null) || (__this_01 = this.main.uv, __this_01 == null)) goto LAB_02ca0bcc;
									fVar3 = fVar35;
									if (uVar29 < 2) {
										fVar3 = 0.0;
									}
									fVar33 = 0.01;
									if (1 < uVar29 - 1) {
										fVar33 = 0.0;
									}
									value_04.y = fVar3;
									value_04.x = fVar33;
									System_Collections_Generic_List<Vector2>.set_Item(__this_01,iVar10 + uVar29,value_04,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
									uVar29 = uVar29 + 1;
								} while (uVar29 != 4);
								pWVar26 = this.barThumb;
								if (pWVar26 != null) {
									(pWVar26.pos).x = 0.4;
									(pWVar26.pos).y = fVar32;
									pWVar26 = this.barThumb;
									if (pWVar26 != null) {
										(pWVar26.size).x = 0.01;
										(pWVar26.size).y = fVar35;
										pWVar22 = this.main;
										if ((pWVar22 != null) && (pWVar22.mesh != null)) {
											UnityEngine_Mesh.SetVertices(pWVar22.mesh,pWVar22.pos);
											pWVar22 = this.main;
											if ((pWVar22 != null) && (pWVar22.mesh != null)) {
												UnityEngine_Mesh.SetUVs(pWVar22.mesh,0,pWVar22.uv);
												pWVar22 = this.main;
												if ((pWVar22 != null) && (pUVar16 = pWVar22.mesh, pUVar16 != null)) {
													pSVar15 = pWVar22.rect;
													uVar34 = FUN_0323519c(pSVar15, Method_UnityEngine_NoAllocHelpers_SafeLength<Vector4>__);
													pMVar17 = Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__;
													if (*(long *)(Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__ + 0x38) == 0) {
														func_0x02600a0c(&UnityEngine_Debug_TypeInfo,1,4,pSVar15,0,uVar34,0);
														func_0x02600a0c(&"The uv index is invalid. Must be in the range 0 to 7.");
														if (*(long *)(pMVar17 + 0x38) == 0) {
															func_0x025e3510(pMVar17);
														}
													}
													uVar11 = FUN_05448fc0(1,0);
													FUN_03224c80(pUVar16,uVar11,0,4,pSVar15,0,uVar34,0, *(undefined8 *)(*(long *)(pMVar17 + 0x38) + 8));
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
		LAB_02ca0bcc:
		ThrowNullReferenceException();
	}

	private void Play(AudioClip c, float vol)
	{
		System_String_o *pSVar1;
		bool bVar2;
		UnityEngine_AudioSource_o *pUVar3;
		undefined8 *puVar4;
		undefined8 uVar5;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		UnityEngine_ILogger_o *pUVar9;
		UnityEngine_Object_o *x;
		undefined4 in_register_00005004;

		x = this.sfx;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(c,null);
			if (!bVar2) {
				pUVar3 = this.sfx;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(c,null);
				if (!bVar2) {
					if (pcRam0000000005e19730 == (code *)0x0) {
						pcRam0000000005e19730 = (code *)func_0x026009d0(&UNK_01179657 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
					}
					(*pcRam0000000005e19730)(CONCAT44(in_register_00005004,vol),pUVar3,c);
					return;
				}
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar1 = "PlayOneShot was called with a null AudioClip.";
				uVar5 = 0;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar5 = extraout_x1_00;
				}
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar9 = UnityEngine_Debug.s_Logger;
				lVar6 = *(long *)pUVar9;
				uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
				if (uVar7 != 0) {
					piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
					do {
						if (*(UnityEngine_ILogger_c **)(piVar8 + -2) == UnityEngine_ILogger_TypeInfo) {
							puVar4 = (undefined8 *)(lVar6 + (long)(*piVar8 + 3) * 0x10 + 0x138);
							goto LAB_05439808;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				puVar4 = (undefined8 *)func_0x025e35b8(pUVar9,UnityEngine_ILogger_TypeInfo,3);
		LAB_05439808:
				(*(code *)*puVar4)(pUVar9,2,pSVar1,puVar4[1]);
				return;
			}
		}
		return;
	}

	private void UpdateCredits()
	{
		uint uVar1;
		bool bVar2;
		uint uVar3;
		MethodInfo *extraout_x1;
		int iVar4;
		uint length;
		uint uVar5;
		TMPro_TextMeshPro_o *pTVar6;
		System_Char_array *array;

		pTVar6 = this.creditsAmount;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pTVar6,null);
		if (!bVar2) {
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar3 = Wardraft_Arsenal_ArsenalStore.get_Credits();
			if (uVar3 != this.shownCredits) {
				array = this.amountBuf;
				iVar4 = 0;
				length = 0;
				this.shownCredits = uVar3;
				uVar3 = uVar3 & ((int)uVar3 >> 0x1f ^ 0xffffffffU);
				do {
					if ((iVar4 < 1) || (iVar4 % 3 != 0)) {
						uVar5 = length;
						length = length + 1;
						if (array == null) goto LAB_02ca4ab0;
					}
					else {
						if (array == null) goto LAB_02ca4ab0;
						if ((uint)array.Length <= length) goto LAB_02ca4aac;
						array[(int)length] = 0x2c;
						uVar5 = length + 1;
						length = length + 2;
					}
					uVar1 = (uint)array.Length;
					if (uVar1 <= uVar5) {
		LAB_02ca4aac:
						ThrowIndexOutOfRangeException();
					}
					array[(int)uVar5] = (short)uVar3 + (short)((int)uVar3 / 10) * -10 + 0x30;
				} while ((9 < (int)uVar3) && (iVar4 = iVar4 + 1, uVar3 = (int)uVar3 / 10, (int)length < (int)(uVar1 - 1)));
				System_Array.Reverse<char>(array,0,length,Method_System_Array_Reverse<char>__);
				pTVar6 = this.creditsAmount;
				if (pTVar6 != null) {
					FUN_052f9dac(pTVar6,array,0,length,0);
					pTVar6.m_IsTextBackingStringDirty = true;
					pTVar6.m_preferredWidth = 2.8026e-45;
					FUN_052f911c(pTVar6);
					*(undefined1 *)&pTVar6.m_marginLeft = 1;
					(*(pTVar6.klass.vtable)._28_SetVerticesDirty.methodPtr) (pTVar6,(pTVar6.klass.vtable)._28_SetVerticesDirty.method);
					(*(pTVar6.klass.vtable)._27_SetLayoutDirty.methodPtr) (pTVar6,(pTVar6.klass.vtable)._27_SetLayoutDirty.method);
					return;
				}
		LAB_02ca4ab0:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void .ctor()
	{
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar1;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar2;
		System_Collections_Generic_List_ArsenalMirrorPanel_El__o *__this_00;
		System_Collections_Generic_List_Vector3__o *pSVar3;
		System_Collections_Generic_List_Vector2__o *pSVar4;
		System_Collections_Generic_List_int__o *pSVar5;
		System_Collections_Generic_List_Color__o *__this_01;
		System_Boolean_array *pSVar6;
		System_Single_array *pSVar7;
		System_Int32_array *pSVar8;
		System_Char_array *pSVar9;
		System_Collections_Generic_List_ArsenalItemDefinition__o *__this_02;
		TMPro_TextMeshPro_array *pTVar10;
		MethodInfo *extraout_x1;
		undefined1 auVar11 [16];

		(this.buttonLocal).z = 0.0;
		(this.buttonLocal).x = 0.0;
		(this.buttonLocal).y = -0.55;
		(this.textColor).b = 0.96;
		(this.textColor).a = 1.0;
		(this.textColor).r = 0.76;
		(this.textColor).g = 0.92;
		(this.dimTextColor).b = 0.71;
		(this.dimTextColor).a = 1.0;
		(this.dimTextColor).r = 0.47;
		(this.dimTextColor).g = 0.65;
		pWVar1 =  func_0x02600c80(Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_TypeInfo,method);
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch.ctor(pWVar1);
		this.main = pWVar1;
		func_0x026009b8(&this.main,pWVar1);
		pWVar1 =  func_0x02600c80(Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_TypeInfo);
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch.ctor(pWVar1);
		this.list = pWVar1;
		func_0x026009b8(&this.list,pWVar1);
		pWVar2 =  func_0x02600adc(Wardraft_CargoPlane_ArsenalMirrorPanel_El___TypeInfo,3);
		this.tabs = pWVar2;
		func_0x026009b8();
		pWVar2 =  func_0x02600adc(Wardraft_CargoPlane_ArsenalMirrorPanel_El___TypeInfo,6);
		this.subs = pWVar2;
		func_0x026009b8();
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<ArsenalMirrorPanel_El>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<ArsenalMirrorPanel_El>__ctor__);
		this.tiles = __this_00;
		func_0x026009b8(&this.tiles,__this_00);
		pSVar3 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(pSVar3,Method_System_Collections_Generic_List<Vector3>__ctor__);
		this.cPos = pSVar3;
		func_0x026009b8(&this.cPos,pSVar3);
		pSVar4 =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo);
		System_Collections_Generic_List<Vector2>.ctor(pSVar4,Method_System_Collections_Generic_List<Vector2>__ctor__);
		this.cUv = pSVar4;
		func_0x026009b8(&this.cUv,pSVar4);
		pSVar5 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(pSVar5,Method_System_Collections_Generic_List<int>__ctor__);
		this.cTris = pSVar5;
		func_0x026009b8(&this.cTris,pSVar5);
		pSVar3 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(pSVar3,0x40, Method_System_Collections_Generic_List<Vector3>__ctor__);
		this.tPos = pSVar3;
		func_0x026009b8(&this.tPos,pSVar3);
		pSVar4 =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo);
		System_Collections_Generic_List<Vector2>.ctor(pSVar4,0x40, Method_System_Collections_Generic_List<Vector2>__ctor__);
		this.tUv = pSVar4;
		func_0x026009b8(&this.tUv,pSVar4);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<Color>_TypeInfo);
		System_Collections_Generic_List<Color>.ctor(__this_01,0x40, Method_System_Collections_Generic_List<Color>__ctor__);
		this.tCol = __this_01;
		func_0x026009b8(&this.tCol,__this_01);
		auVar11 = NEON_fmov(0x3f800000,4);
		(this.thumbColor).b = (float)(int)auVar11._8_8_;
		(this.thumbColor).a = (float)(int)((ulong)auVar11._8_8_ >> 0x20);
		(this.thumbColor).r = (float)(int)auVar11._0_8_;
		(this.thumbColor).g = (float)(int)((ulong)auVar11._0_8_ >> 0x20);
		pSVar5 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(pSVar5,0x60,Method_System_Collections_Generic_List<int>__ctor__);
		this.tTris = pSVar5;
		func_0x026009b8(&this.tTris,pSVar5);
		pSVar6 = func_0x02600adc(bool___TypeInfo,2);
		this.held = pSVar6;
		func_0x026009b8(&this.held);
		pSVar6 = func_0x02600adc(bool___TypeInfo,2);
		this.dragging = pSVar6;
		func_0x026009b8(&this.dragging);
		pSVar7 = func_0x02600adc(float___TypeInfo,2);
		this.dragY = pSVar7;
		func_0x026009b8(&this.dragY);
		pSVar7 = func_0x02600adc(float___TypeInfo,2);
		this.dragScroll = pSVar7;
		func_0x026009b8(&this.dragScroll);
		pSVar7 = func_0x02600adc(float___TypeInfo,2);
		this.lastY = pSVar7;
		func_0x026009b8(&this.lastY);
		pSVar7 = func_0x02600adc(float___TypeInfo,2);
		this.moved = pSVar7;
		func_0x026009b8(&this.moved);
		pSVar8 = func_0x02600adc(int___TypeInfo,2);
		this.heldSince = pSVar8;
		func_0x026009b8(&this.heldSince);
		pSVar8 = func_0x02600adc(int___TypeInfo,2);
		this.lastScrollFrame = pSVar8;
		func_0x026009b8(&this.lastScrollFrame);
		this.pendingTile = -1;
		this.pendingHand = -1;
		this.shownScroll = NAN;
		this.shownVersion = -1;
		this.shownPrices = -1;
		this.hovered = -1;
		this.shownCredits = -0x80000000;
		this.switchAt = -10.0;
		this.statusUntil = -1.0;
		pSVar9 = func_0x02600adc(char___TypeInfo,0x10);
		this.amountBuf = pSVar9;
		func_0x026009b8(&this.amountBuf);
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<ArsenalItemDefinition>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_02,  Method_System_Collections_Generic_List<ArsenalItemDefinition>__ctor__);
		this.shown = __this_02;
		func_0x026009b8(&this.shown,__this_02);
		pWVar2 =  func_0x02600adc(Wardraft_CargoPlane_ArsenalMirrorPanel_El___TypeInfo,3);
		this.badgeCard = pWVar2;
		func_0x026009b8(&this.badgeCard);
		pWVar2 =  func_0x02600adc(Wardraft_CargoPlane_ArsenalMirrorPanel_El___TypeInfo,3);
		this.badgeTrack = pWVar2;
		func_0x026009b8(&this.badgeTrack);
		pWVar2 =  func_0x02600adc(Wardraft_CargoPlane_ArsenalMirrorPanel_El___TypeInfo,3);
		this.badgeFill = pWVar2;
		func_0x026009b8(&this.badgeFill);
		pWVar2 =  func_0x02600adc(Wardraft_CargoPlane_ArsenalMirrorPanel_El___TypeInfo,3);
		this.badgeClaim = pWVar2;
		func_0x026009b8(&this.badgeClaim);
		pTVar10 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,3);
		this.badgeName = pTVar10;
		func_0x026009b8(&this.badgeName);
		pTVar10 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,3);
		this.badgeLine = pTVar10;
		func_0x026009b8(&this.badgeLine);
		pTVar10 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,3);
		this.badgeNum = pTVar10;
		func_0x026009b8(&this.badgeNum);
		pTVar10 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,3);
		this.badgeClaimL = pTVar10;
		func_0x026009b8(&this.badgeClaimL);
		pTVar10 = func_0x02600adc(TMPro_TextMeshPro___TypeInfo,3);
		this.badgeTag = pTVar10;
		func_0x026009b8(&this.badgeTag);
		pSVar7 = func_0x02600adc(float___TypeInfo,3);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar7, _Field_<PrivateImplementationDetails>_3F7E8EEF5EA1BE63E316969EBE12E9E30B743813AB447F377DE879CCAD609C88);
		this.badgePopAt = pSVar7;
		func_0x026009b8(&this.badgePopAt,pSVar7);
		this.shownAchVersion = -1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		long lVar4;
		undefined8 *puVar5;

		lVar4 = func_0x02600adc(string___TypeInfo,6);
		if (lVar4 != 0) {
			if (*(int *)(lVar4 + 0x18) != 0) {
				puVar5 = (undefined8 *)(lVar4 + 0x20);
				*puVar5 = "HELMETS";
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

	[CompilerGenerated]
	private void <ConfirmPurchase>b__343_0(DraftsStore.Outcome outcome, long amount)
	{
		uint uVar1;
		uint uVar2;
		float fVar3;
		undefined1 auVar4 [12];
		undefined1 auVar5 [12];
		ulonglong uVar6;
		Wardraft_CargoPlane_ArsenalMirrorPanel_c *pWVar7;
		bool bVar8;
		bool bVar9;
		int iVar10;
		undefined4 uVar11;
		UnityEngine_Transform_o *pUVar12;
		UnityEngine_RectTransform_o *__this_00;
		System_Collections_Generic_List_Vector3__o *pSVar13;
		System_Collections_Generic_List_Vector4__o *pSVar14;
		System_Collections_Generic_List_Vector2__o *__this_01;
		UnityEngine_Mesh_o *pUVar15;
		UnityEngine_AudioClip_o *c;
		System_String_o *pSVar16;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *pMVar17;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_05;
		MethodInfo *method_06;
		System_String_o *pSVar18;
		ulong uVar19;
		System_String_array *pSVar20;
		System_String_o **ppSVar21;
		Wardraft_CargoPlane_ArsenalMirrorPanel_StaticFields *pWVar22;
		Wardraft_CargoPlane_ArsenalMirrorPanel_Batch_o *pWVar23;
		System_String_o **ppSVar24;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar25;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_array *pWVar26;
		Wardraft_CargoPlane_ArsenalMirrorPanel_El_o *pWVar27;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar28;
		TMPro_TextMeshPro_o *pTVar29;
		uint uVar30;
		long lVar31;
		uint uVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		undefined4 uVar36;
		float fVar37;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector4_o value_03;
		UnityEngine_Vector2_o value_04;
		UnityEngine_Vector2_o value_05;

		this.popBusy = false;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar18 = 0x0;
		bVar9 = UnityEngine_Object.op_Equality(this,null);
		if (bVar9) {
			return;
		}
		if (outcome == 1) {
			fVar33 = 2.5;
			pSVar16 = "PURCHASE CANCELLED";
		LAB_02ca79fc:
			this.status = pSVar16;
		}
		else {
			if (outcome != 0) {
				if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar9 = System_String.IsNullOrEmpty(Wardraft_Arsenal_PurchaseErrors. _Last_k__BackingField);
				pSVar16 = "STORE NOT AVAILABLE - TRY LATER";
				if (!bVar9) {
					if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar16 = Wardraft_Arsenal_PurchaseErrors.Short(0x38);
				}
				fVar33 = 6.0;
				goto LAB_02ca79fc;
			}
			c = Wardraft_CargoPlane_HoloSfx.get_Confirm();
			Wardraft_CargoPlane_ArsenalMirrorPanel.Play(this,c,0.55,pSVar18);
			pSVar16 = Wardraft_Arsenal_Wallet.Format(amount);
			pSVar18 = " DRAFTS";
			pSVar16 = System_String.Concat("+",pSVar16," DRAFTS");
			this.status = pSVar16;
			fVar33 = 3.5;
		}
		func_0x026009b8(&this.status);
		fVar35 = UnityEngine_Time.get_unscaledTime();
		this.statusUntil = fVar35 + fVar33;
		pWVar26 = this.tabs;
		if (pWVar26 == null) goto LAB_02c985bc;
		uVar6 = pWVar26.Length;
		uVar19 = 0;
		do {
			if ((uint)uVar6 <= uVar19) goto LAB_02c985c0;
			pWVar27 = pWVar26[uVar19];
			if (pWVar27 == null) goto LAB_02c985bc;
			uVar30 = this.view;
			bVar9 = uVar19 == uVar30;
			fVar35 = *(float *)(&UNK_01156600 /* constant table: float[] {0.05, 0.16, 0.05, 0.25} or int[] {1028443341, 1042536202, 1028443341, 1048576000} */ + (ulong)bVar9 * 4);
			uVar19 = uVar19 + 1;
			fVar33 = 1.25;
			if (!bVar9) {
				fVar33 = 0.6;
			}
			pWVar27.selected = bVar9;
			pWVar27.fill = fVar35;
			pWVar27.edge = fVar33;
		} while (uVar19 != 3);
		lVar31 = 4;
		do {
			uVar32 = (int)lVar31 - 4;
			bVar9 = uVar30 == 0;
			if (uVar30 == 1) {
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar20 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
				if (pSVar20 == null) goto LAB_02c985bc;
				bVar9 = (int)uVar32 < (int)pSVar20.Length;
			}
			pWVar26 = this.subs;
			if (pWVar26 == null) goto LAB_02c985bc;
			if ((uint)pWVar26.Length <= uVar32) goto LAB_02c985c0;
			pWVar27 = pWVar26[lVar31 + -4];
			if (pWVar27 == null) goto LAB_02c985bc;
			pWVar27.on = bVar9;
			if (bVar9 == false) {
				bVar8 = false;
			}
			else {
				bVar8 = uVar32 == this.sub;
			}
			fVar35 = *(float *)(&UNK_011579b0 /* constant table: float[] {0.18, 0.04, 0.22, 1.4} or int[] {1043878380, 1025758986, 1046562734, 1068708659} */ + (ulong)!bVar8 * 4);
			fVar33 = 0.5;
			if (bVar8) {
				fVar33 = 1.2;
			}
			pWVar27.selected = bVar8;
			pTVar29 = pWVar27.label;
			pWVar27.fill = fVar35;
			pWVar27.edge = fVar33;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar29,bVar9,pSVar18);
			if (bVar9 != false) {
				pWVar26 = this.subs;
				if (pWVar26 == null) goto LAB_02c985bc;
				if ((uint)pWVar26.Length <= uVar32) goto LAB_02c985c0;
				if (pWVar26[lVar31 + -4] == null) goto LAB_02c985bc;
				pTVar29 = pWVar26[lVar31 + -4].label;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (uVar30 == 1) {
					pSVar20 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
				}
				else {
					pSVar20 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
				}
				if (pSVar20 == null) goto LAB_02c985bc;
				if ((uint)pSVar20.Length <= uVar32) goto LAB_02c985c0;
				if (pTVar29 == null) goto LAB_02c985bc;
				pSVar18 = 0x1;
				TMPro_TMP_Text.SetText(pTVar29,pSVar20[lVar31 + -4],true);
			}
			lVar31 = lVar31 + 1;
		} while ((int)lVar31 != 10);
		if (this.view == 1) {
			pTVar29 = this.title;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar20 = Wardraft_CargoPlane_ArsenalMirrorPanel.StoreSubNames;
			if (pSVar20 == null) goto LAB_02c985bc;
			uVar32 = (uint)pSVar20.Length;
			uVar2 = this.sub;
			uVar30 = uVar32 - 1;
			if ((int)uVar2 <= (int)uVar30) {
				uVar30 = uVar2;
			}
			uVar1 = 0;
			if (-1 < (int)uVar2) {
				uVar1 = uVar30;
			}
			if (uVar32 <= uVar1) {
		LAB_02c985c0:
				ThrowIndexOutOfRangeException();
			}
			ppSVar21 = pSVar20.m_Items + (long)(int)uVar1 + -4;
			ppSVar24 = &"STORE  -  ";
		LAB_02c97fe8:
			pSVar18 = System_String.Concat(*ppSVar24,ppSVar21[4]);
		}
		else {
			if (this.view == 0) {
				pTVar29 = this.title;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar20 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubNames;
				if (pSVar20 == null) goto LAB_02c985bc;
				if ((uint)pSVar20.Length <= (uint)this.sub) goto LAB_02c985c0;
				ppSVar21 = pSVar20.m_Items + (long)this.sub + -4;
				ppSVar24 = &"LOCKER  -  ";
				goto LAB_02c97fe8;
			}
			pTVar29 = this.title;
			pSVar18 = "DRAFTS";
		}
		if (pTVar29 == null) goto LAB_02c985bc;
		pSVar16 = 0x1;
		TMPro_TMP_Text.SetText(pTVar29,pSVar18,true);
		Wardraft_CargoPlane_ArsenalMirrorPanel.Fill(this,method_00);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutTiles(this,method_01);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutBadges(this,method_02);
		fVar35 = this.scroll;
		iVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,method_03);
		fVar33 = (float)iVar10 * 0.215 + -0.43;
		if (fVar33 <= 0.0) {
			fVar33 = 0.0;
		}
		if (fVar35 <= fVar33) {
			fVar33 = fVar35;
		}
		if (fVar35 < 0.0) {
			fVar33 = 0.0;
		}
		this.scroll = fVar33;
		if ((this.status == null) || (fVar33 = UnityEngine_Time.get_unscaledTime(), this.statusUntil <= fVar33)) {
			if (this.shown == null) goto LAB_02c985bc;
			if (this.shown._size == 0) {
				if (this.view == 0) {
					ppSVar21 = &"NOTHING HERE YET";
				}
				else if (this.view == 1) {
					if (this.sub == 5) goto LAB_02c980bc;
					ppSVar21 = &"COMING SOON";
				}
				else {
					ppSVar21 = &"OPENING SOON";
				}
				goto LAB_02c98100;
			}
		LAB_02c980bc:
			pTVar29 = this.message;
		LAB_02c98194:
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar29,false,pSVar16);
		}
		else {
			ppSVar21 = &this.status;
		LAB_02c98100:
			pSVar18 = *ppSVar21;
			pTVar29 = this.message;
			if (pSVar18 == null) goto LAB_02c98194;
			bVar9 = this.popOpen;
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar29,bVar9 != true,pSVar16);
			if (this.message == null) goto LAB_02c985bc;
			pSVar16 = 0x1;
			TMPro_TMP_Text.SetText(this.message,pSVar18,true);
			if (this.message == null) goto LAB_02c985bc;
			pUVar12 = TMPro_TextMeshPro.get_transform(this.message);
			if (this.shown == null) goto LAB_02c985bc;
			bVar9 = this.view != 1;
			if (this.shown._size == 0) {
				if (bVar9) {
					uVar36 = 0x3ca3d70a;
				}
				else {
					uVar36 = *(undefined4 *)(&UNK_01156ec8 /* constant table: float[] {0.02, -0.229, -0.18, 0.18} or int[] {1017370378, -1100316934, -1103605268, 1043878380} */ + (ulong)(this.sub == 5) * 4);
				}
			}
			else if ((bVar9) || (this.sub != 5)) {
				uVar36 = 0xbe71a9fc;
			}
			else {
				uVar36 = 0xbe6a7efa;
			}
			if (pUVar12 == null) goto LAB_02c985bc;
			auVar5._4_4_ = 0xbb83126f;
			auVar5._0_4_ = uVar36;
			auVar5._8_4_ = 0;
			UnityEngine_Transform.set_localPosition(pUVar12,(UnityEngine_Vector3_o)(auVar5 << 0x20));
			if (this.shown == null) goto LAB_02c985bc;
			if (this.shown._size == 0) {
				if (this.view == 1) {
					bVar9 = this.sub == 5;
				}
				else {
					bVar9 = false;
				}
				bVar9 = (bool)(bVar9 ^ 1);
			}
			else {
				bVar9 = false;
			}
			if (this.message == null) goto LAB_02c985bc;
			__this_00 = TMPro_TMP_Text.get_rectTransform(this.message);
			if (__this_00 == null) goto LAB_02c985bc;
			fVar33 = *(float *)(&UNK_01156aa8 /* constant table: float[] {0.05, 0.03, -0.6, 0.56} or int[] {1028443341, 1022739087, -1088841318, 1057971241} */ + (ulong)!bVar9 * 4);
			value_04.y = fVar33;
			value_04.x = 0.78;
			UnityEngine_RectTransform.set_sizeDelta(__this_00,value_04);
			if (this.message == null) goto LAB_02c985bc;
			TMPro_TMP_Text.set_fontSizeMax(this.message,fVar33 * 7.2);
		}
		pSVar18 = "GET DRAFTS";
		if (this.wantGetDrafts == false) {
			if (this.view == 1) {
				pWVar28 = this.selected;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar16 = 0x0;
				bVar9 = UnityEngine_Object.op_Inequality(pWVar28,null);
				if ((bVar9) && ((this.view != 1 || (this.sub != 5)))) {
					if (this.selected == null) goto LAB_02c985bc;
					pSVar18 = this.selected.id;
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar9 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar18);
					pWVar28 = this.selected;
					if (bVar9) {
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar9 = Wardraft_Arsenal_ArsenalStore.IsEquipped(pWVar28);
						ppSVar21 = &"EQUIPPED";
						if (!bVar9) {
							ppSVar21 = &"EQUIP";
						}
						pSVar18 = *ppSVar21;
						goto LAB_02c982a0;
					}
					if (pWVar28 == null) goto LAB_02c985bc;
					pSVar18 = Wardraft_Arsenal_Wallet.Format((long)pWVar28.price);
					pSVar16 = " DRAFTS";
					pSVar18 = System_String.Concat("BUY  ",pSVar18," DRAFTS");
					bVar9 = true;
					goto LAB_02c982a4;
				}
			}
			pWVar27 = this.actionEl;
			bVar9 = false;
		LAB_02c9834c:
			if (pWVar27 == null) goto LAB_02c985bc;
			pWVar27.on = false;
		}
		else {
		LAB_02c982a0:
			bVar9 = false;
		LAB_02c982a4:
			pWVar27 = this.actionEl;
			if (pSVar18 == null) goto LAB_02c9834c;
			if (((pWVar27 == null) || (pWVar27.on = (bool)(this.popOpen ^ 1), pWVar27 == null)) || (pWVar27.label == null)) goto LAB_02c985bc;
			pSVar16 = 0x1;
			TMPro_TMP_Text.SetText(pWVar27.label,pSVar18,true);
			pWVar27 = this.actionEl;
			if (pWVar27 == null) goto LAB_02c985bc;
		}
		pTVar29 = pWVar27.label;
		bVar8 = pWVar27.on;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar29,bVar8 != false,pSVar16);
		pWVar27 = this.actionEl;
		if (pWVar27 == null) {
		LAB_02c985bc:
			ThrowNullReferenceException();
		}
		bVar8 = this.wantGetDrafts;
		pWVar27.tinted = bVar9;
		iVar10 = 10;
		if (bVar8 != false || bVar9) {
			iVar10 = 5;
		}
		pWVar27.cell = iVar10;
		if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo;
		pWVar22 = Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo.static_fields;
		fVar33 = (pWVar22.Green).a;
		fVar35 = (pWVar22.Green).r;
		fVar37 = (pWVar22.Green).g;
		(pWVar27.tint).b = (pWVar22.Green).b;
		(pWVar27.tint).a = fVar33;
		(pWVar27.tint).r = fVar35;
		(pWVar27.tint).g = fVar37;
		pWVar27 = this.actionEl;
		if (bVar9) {
			if ((pWVar27 == null) || (pWVar27.fill = 0.26, pWVar27 == null)) goto LAB_02c985bc;
			fVar33 = 1.3;
		}
		else {
			if (pWVar27 == null) goto LAB_02c985bc;
			uVar19 = (ulong)(this.wantGetDrafts == false);
			fVar33 = *(float *)(&UNK_01156c60 /* constant table: float[] {1.3, 0.6, 0.4, 0.55} or int[] {1067869798, 1058642330, 1053609165, 1057803469} */ + uVar19 * 4);
			pWVar27.fill = *(float *)(&UNK_01157b78 /* constant table: float[] {0.18, 0.08, 0.3, 1.5} or int[] {1043878380, 1034147594, 1050253722, 1069547520} */ + uVar19 * 4);
		}
		pWVar27.edge = fVar33;
		pWVar27 = this.creditsEl;
		if (pWVar27 == null) goto LAB_02c985bc;
		bVar9 = this.popOpen;
		pTVar29 = pWVar27.label;
		pWVar27.on = (bool)(bVar9 ^ 1);
		if ((pWVar7._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(pTVar29,bVar9 == false,pSVar16);
		Wardraft_CargoPlane_ArsenalMirrorPanel.SetActive(this.creditsAmount,this.popOpen == false, pSVar16);
		ppSVar21 = &"";
		if ((this.view == 2) && (ppSVar21 = &"PURCHASES GO THROUGH THE META STORE", this.popOpen != false)) {
			ppSVar21 = &"";
		}
		if (this.footer == null) goto LAB_02c985bc;
		method_06 = 0x1;
		TMPro_TMP_Text.SetText(this.footer,*ppSVar21,true);
		Wardraft_CargoPlane_ArsenalMirrorPanel.LayoutPopup(this,method_04);
		uVar30 = this.hovered;
		pMVar17 = (ulong)uVar30;
		if ((-1 < (int)uVar30) && (pWVar27 = Wardraft_CargoPlane_ArsenalMirrorPanel.Find(this,uVar30,method_06), pMVar17 = extraout_x1, pWVar27 == null)) {
			this.hovered = -1;
		}
		Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,pMVar17);
		this.shownScroll = this.scroll;
		pUVar12 = this.scrollRoot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar9 = UnityEngine_Object.op_Inequality(pUVar12,null);
		pMVar17 = extraout_x1_00;
		if (bVar9) {
			if (this.scrollRoot == null) goto LAB_02ca0bcc;
			auVar4._4_8_ = 0;
			auVar4._0_4_ = this.scroll;
			UnityEngine_Transform.set_localPosition(this.scrollRoot,(UnityEngine_Vector3_o)(auVar4 << 0x20));
			pMVar17 = extraout_x1_01;
		}
		iVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.Rows(this,pMVar17);
		fVar33 = (float)iVar10 * 0.215 + -0.43;
		if (fVar33 <= 0.0) {
			fVar33 = 0.0;
		}
		if (fVar33 <= 0.001) {
			bVar9 = false;
		}
		else {
			bVar9 = this.popOpen == false;
		}
		pWVar27 = this.barTrack;
		if (pWVar27 == null) goto LAB_02ca0bcc;
		pWVar25 = this.barThumb;
		if (pWVar27.on == bVar9) {
			if (pWVar25 == null) goto LAB_02ca0bcc;
			if (pWVar25.on != bVar9) goto LAB_02ca093c;
		}
		else {
			if (pWVar25 == null) goto LAB_02ca0bcc;
		LAB_02ca093c:
			pWVar25.on = bVar9;
			pWVar27.on = bVar9;
			Wardraft_CargoPlane_ArsenalMirrorPanel.RebuildMain(this,method_05);
		}
		if (bVar9 == false) {
			return;
		}
		if (this.barThumb != null) {
			iVar10 = this.barThumb.v;
			if (iVar10 < 0) {
				return;
			}
			if ((this.main != null) && (pSVar13 = this.main.pos, pSVar13 != null))
			{
				fVar35 = (0.43 / (fVar33 + 0.43)) * 0.43;
				if (fVar35 <= 0.04) {
					fVar35 = 0.04;
				}
				fVar37 = fVar35 * 0.5;
				fVar33 = (0.215 - fVar37) - (0.43 - fVar35) * (this.scroll / fVar33);
				value.y = fVar33 - fVar37;
				value.x = 0.395;
				value.z = -0.0015;
				System_Collections_Generic_List<Vector3>.set_Item(pSVar13,iVar10,value, Method_System_Collections_Generic_List<Vector3>_set_Item__);
				if ((this.main != null) && (pSVar13 = this.main.pos, pSVar13 != null)) {
					value_00.y = fVar33 - fVar37;
					value_00.x = 0.405;
					value_00.z = -0.0015;
					System_Collections_Generic_List<Vector3>.set_Item(pSVar13,iVar10 + 1,value_00, Method_System_Collections_Generic_List<Vector3>_set_Item__);
					if ((this.main != null) && (pSVar13 = this.main.pos, pSVar13 != null)) {
						value_01.y = fVar37 + fVar33;
						value_01.x = 0.405;
						value_01.z = -0.0015;
						System_Collections_Generic_List<Vector3>.set_Item(pSVar13,iVar10 + 2,value_01,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
						if ((this.main != null) && (pSVar13 = this.main.pos, pSVar13 != null)) {
							value_02.y = fVar37 + fVar33;
							value_02.x = 0.395;
							value_02.z = -0.0015;
							System_Collections_Generic_List<Vector3>.set_Item(pSVar13,iVar10 + 3,value_02,  Method_System_Collections_Generic_List<Vector3>_set_Item__);
							if (this.barThumb != null) {
								fVar37 = this.barThumb.edge;
								uVar30 = 0;
								do {
									if ((this.main == null) || (pSVar14 = this.main.rect, pSVar14 == null)) goto LAB_02ca0bcc;
									value_03.y = fVar35;
									value_03.x = 0.01;
									lVar31 = (ulong)(uint)fVar37 << 0x20;
									value_03.z = (float)(int)lVar31;
									value_03.w = (float)(int)((ulong)lVar31 >> 0x20);
									System_Collections_Generic_List<Vector4>.set_Item(pSVar14,iVar10 + uVar30,value_03,  Method_System_Collections_Generic_List<Vector4>_set_Item__);
									if ((this.main == null) || (__this_01 = this.main.uv, __this_01 == null)) goto LAB_02ca0bcc;
									fVar3 = fVar35;
									if (uVar30 < 2) {
										fVar3 = 0.0;
									}
									fVar34 = 0.01;
									if (1 < uVar30 - 1) {
										fVar34 = 0.0;
									}
									value_05.y = fVar3;
									value_05.x = fVar34;
									System_Collections_Generic_List<Vector2>.set_Item(__this_01,iVar10 + uVar30,value_05,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
									uVar30 = uVar30 + 1;
								} while (uVar30 != 4);
								pWVar27 = this.barThumb;
								if (pWVar27 != null) {
									(pWVar27.pos).x = 0.4;
									(pWVar27.pos).y = fVar33;
									pWVar27 = this.barThumb;
									if (pWVar27 != null) {
										(pWVar27.size).x = 0.01;
										(pWVar27.size).y = fVar35;
										pWVar23 = this.main;
										if ((pWVar23 != null) && (pWVar23.mesh != null)) {
											UnityEngine_Mesh.SetVertices(pWVar23.mesh,pWVar23.pos);
											pWVar23 = this.main;
											if ((pWVar23 != null) && (pWVar23.mesh != null)) {
												UnityEngine_Mesh.SetUVs(pWVar23.mesh,0,pWVar23.uv);
												pWVar23 = this.main;
												if ((pWVar23 != null) && (pUVar15 = pWVar23.mesh, pUVar15 != null)) {
													pSVar14 = pWVar23.rect;
													uVar36 = FUN_0323519c(pSVar14, Method_UnityEngine_NoAllocHelpers_SafeLength<Vector4>__);
													pMVar17 = Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__;
													if (*(long *)(Method_UnityEngine_Mesh_SetUvsImpl<Vector4>__ + 0x38) == 0) {
														func_0x02600a0c(&UnityEngine_Debug_TypeInfo,1,4,pSVar14,0,uVar36,0);
														func_0x02600a0c(&"The uv index is invalid. Must be in the range 0 to 7.");
														if (*(long *)(pMVar17 + 0x38) == 0) {
															func_0x025e3510(pMVar17);
														}
													}
													uVar11 = FUN_05448fc0(1,0);
													FUN_03224c80(pUVar15,uVar11,0,4,pSVar14,0,uVar36,0, *(undefined8 *)(*(long *)(pMVar17 + 0x38) + 8));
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
		LAB_02ca0bcc:
		ThrowNullReferenceException();
	}
}

