// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Arsenal
[CreateAssetMenu(menuName = "WARDRAFT/Bundle Definition", fileName = "Bundle")]
public class BundleDefinition : ScriptableObject // TypeDefIndex: 1939
{
	// Fields
	[Header("Shown")]
	public string title; // 0x18
	public string[] bullets; // 0x20
	[Tooltip("The price ON the buy button when the store has no localised price.")]
	public string priceText; // 0x28
	[Tooltip("The boot card line on the monitor.")]
	public string bootLine; // 0x30
	[Tooltip("(locker_1120) Hype lines the monitor cycles over its clips (must be TRUE: no timers, no stock numbers).")]
	public string[] hypeLines; // 0x38
	[Tooltip("(locker_1120) A 'coming soon' station: dimmed, no buy key, nothing sold.")]
	public bool comingSoon; // 0x40
	[Tooltip("(locker_1120) Title / accent colour on the panel.")]
	public Color accent; // 0x44
	[Tooltip("The entitlement this bundle unlocks (a DURABLE Meta add-on SKU).")]
	[Header("Store")]
	public string sku; // 0x58
	[Tooltip("DRAFTS granted ONCE per purchase (0 = none).")]
	public long coins; // 0x60
	[Tooltip("The soft currency's display name (unused: ArsenalStore.CurrencyName is THE name).")]
	public string currencyName; // 0x68
	[Tooltip("(locker_1120) Arsenal item ids that go into the LOCKER when owned (granted every time the bundle is seen owned: never lost).")]
	public string[] grantItems; // 0x70
	[Tooltip("(locker_1120) Of those, the ones switched ON the first time they are granted (badges, soundboard).")]
	public string[] onByDefault; // 0x78
	[Tooltip("(2026-11-23 overnight_1123, item 5.1) The ad the station's monitor shows (made by Tools > WARDRAFT > Shop > Compose Station Ads). Set = no video at all.")]
	[Header("Monitor AD (overnight_1123: replaces the clips)")]
	public Texture2D adImage; // 0x80
	[Tooltip("(item 5.4) The animated FAULTLINE ad: live contour lines behind (alpha of adImage = the foreground), the gun card cycling gunAtlas (5 x 2 tiles) inside gunRect (uv x, y, w, h).")]
	public bool animatedAd; // 0x88
	[Tooltip("(QA5 #2) Where the ad's price button is (uv x, y, w, h; z 0 = none): the monitor draws the LIVE store price there.")]
	public Vector4 adPriceRect; // 0x8C
	public TMP_FontAsset adPriceFont; // 0xA0
	public Texture2D gunAtlas; // 0xA8
	public Vector4 gunRect; // 0xB0
	[Header("Monitor clips (StreamingAssets/<clipFolder>/<file>)")]
	public string clipFolder; // 0xC0
	[Tooltip("(fixes_1122) The clips carry REAL game audio (gunshots, knife, blast, gore; never music): the station plays it through its 3D clip speaker on the game mixer. Off = silent clips (the plane's music is the only music).")]
	public bool clipsHaveAudio; // 0xC8
	public string[] clipFiles; // 0xD0
	[Header("(fixes_1126) VALUE label on the bundle tablet / station (0 / empty = none)")]
	[Tooltip("The big '285% VALUE' (0 = no % claim). Method: (the bundle's items at store DRAFTS prices + its DRAFTS) / (the DRAFTS its price buys in the 1,000 pack), see References/fixes_1126/REPORT.md.")]
	public int valuePercent; // 0xD8
	[Tooltip("The line under it, e.g. 'OVER 11,000 DRAFTS OF VALUE'.")]
	public string valueLine; // 0xE0
	public const string ValueFinePrint = "vs. buying DRAFTS in the 1,000 pack";

	// Properties
	public string CoinLine { get; }
	public string IncludesLine { get; }
	public string ValueBig { get; }

	// Methods

	public string get_CoinLine()
	{
		int iVar1;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		MethodInfo *extraout_x1;
		bool bVar7;

		if (0 < this.coins) {
			pSVar3 = Wardraft_Arsenal_Wallet.Format(this.coins,method);
			pSVar2 = "+";
			pSVar4 = " DRAFTS";
			pSVar6 = pSVar3;
			pSVar5 = " DRAFTS";
			if ((((("+" != null) && ("+"._stringLength != 0)) && (pSVar6 = "+", pSVar3 != null)) && ((pSVar3._stringLength != 0 && (pSVar5 = pSVar3, " DRAFTS" != null)))) && (" DRAFTS"._stringLength != 0)) {
				pSVar5 =  func_0x026167fc(pSVar3._stringLength + "+"._stringLength + " DRAFTS"._stringLength);
				FUN_049b0c54(pSVar5,0,pSVar2);
				FUN_049b0c54(pSVar5,pSVar2._stringLength,pSVar3);
				FUN_049b0c54(pSVar5,pSVar3._stringLength + pSVar2._stringLength,pSVar4);
				return pSVar5;
			}
			if ((pSVar6 == null) || (pSVar6._stringLength == 0)) {
				bVar7 = true;
			}
			else {
				bVar7 = false;
			}
			if ((pSVar5 == null) || (pSVar5._stringLength == 0)) {
				pSVar5 = pSVar6;
				if (bVar7) {
					pSVar5 = string.Empty;
				}
			}
			else if (!bVar7) {
				iVar1 = pSVar6._stringLength;
				pSVar4 = func_0x026167fc(pSVar5._stringLength + iVar1);
				FUN_049b0c54(pSVar4,0,pSVar6);
				FUN_049b0c54(pSVar4,iVar1,pSVar5);
				pSVar5 = pSVar4;
			}
			return pSVar5;
		}
		return "";
	}

	public string get_IncludesLine()
	{
		int iVar1;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		MethodInfo *extraout_x1;
		bool bVar7;

		if (0 < this.coins) {
			pSVar3 = Wardraft_Arsenal_Wallet.Format(this.coins,method);
			pSVar2 = "INCLUDES ";
			pSVar4 = " DRAFTS";
			pSVar6 = pSVar3;
			pSVar5 = " DRAFTS";
			if ((((("INCLUDES " != null) && ("INCLUDES "._stringLength != 0)) && (pSVar6 = "INCLUDES ", pSVar3 != null)) && ((pSVar3._stringLength != 0 && (pSVar5 = pSVar3, " DRAFTS" != null)))) && (" DRAFTS"._stringLength != 0)) {
				pSVar5 =  func_0x026167fc(pSVar3._stringLength + "INCLUDES "._stringLength + " DRAFTS"._stringLength);
				FUN_049b0c54(pSVar5,0,pSVar2);
				FUN_049b0c54(pSVar5,pSVar2._stringLength,pSVar3);
				FUN_049b0c54(pSVar5,pSVar3._stringLength + pSVar2._stringLength,pSVar4);
				return pSVar5;
			}
			if ((pSVar6 == null) || (pSVar6._stringLength == 0)) {
				bVar7 = true;
			}
			else {
				bVar7 = false;
			}
			if ((pSVar5 == null) || (pSVar5._stringLength == 0)) {
				pSVar5 = pSVar6;
				if (bVar7) {
					pSVar5 = string.Empty;
				}
			}
			else if (!bVar7) {
				iVar1 = pSVar6._stringLength;
				pSVar4 = func_0x026167fc(pSVar5._stringLength + iVar1);
				FUN_049b0c54(pSVar4,0,pSVar6);
				FUN_049b0c54(pSVar4,iVar1,pSVar5);
				pSVar5 = pSVar4;
			}
			return pSVar5;
		}
		return "";
	}

	public string get_ValueBig()
	{
		int iVar1;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		bool bVar4;
		System_String_o *pSVar5;

		if (0 < this.valuePercent) {
			pSVar2 = System_Int32.ToString((int)&this.valuePercent);
			pSVar5 = "% VALUE";
			if ((pSVar2 == null) || (pSVar2._stringLength == 0)) {
				bVar4 = true;
			}
			else {
				bVar4 = false;
			}
			if ((pSVar5 == null) || (pSVar5._stringLength == 0)) {
				pSVar5 = pSVar2;
				if (bVar4) {
					pSVar5 = string.Empty;
				}
			}
			else if (!bVar4) {
				iVar1 = pSVar2._stringLength;
				pSVar3 = func_0x026167fc(pSVar5._stringLength + iVar1);
				FUN_049b0c54(pSVar3,0,pSVar2);
				FUN_049b0c54(pSVar3,iVar1,pSVar5);
				pSVar5 = pSVar3;
			}
			return pSVar5;
		}
		return "";
	}

	public static BundleDefinition Load(string name)
	{
		MethodInfo *pMVar1;
		System_String_o *path;
		System_Type_o *systemTypeInstance;
		UnityEngine_Object_o *pUVar2;
		Wardraft_Arsenal_BundleDefinition_o *pWVar3;
		longlong *plVar4;
		long lVar5;
		System_RuntimeTypeHandle_o handle;

		path = System_String.Concat("Bundles/",name);
		pMVar1 = Method_UnityEngine_Resources_Load<BundleDefinition>__;
		plVar4 = *(longlong **)(Method_UnityEngine_Resources_Load<BundleDefinition>__ + 0x38);
		if (plVar4 == (longlong *)0x0) {
			func_0x02600a0c(&System_Type_TypeInfo);
			plVar4 = *(longlong **)(pMVar1 + 0x38);
			if (plVar4 == (longlong *)0x0) {
				func_0x025e3510(pMVar1);
				plVar4 = *(longlong **)(pMVar1 + 0x38);
			}
		}
		handle.value = *plVar4;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		systemTypeInstance = System_Type.GetTypeFromHandle(handle);
		pUVar2 = UnityEngine_Resources.Load(path,systemTypeInstance);
		lVar5 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if ((*(byte *)(lVar5 + 0x135) & 1) == 0) {
			lVar5 = func_0x025e34b4(lVar5);
		}
		if (pUVar2 == null) {
			pWVar3 = 0x0;
		}
		else {
			pWVar3 = func_0x02600b70(pUVar2,lVar5);
			if (pWVar3 == null) {
				ThrowInvalidCastException(pUVar2,lVar5);
			}
		}
		return pWVar3;
	}

	public void .ctor()
	{
		System_String_array *pSVar1;

		this.title = "GORE BUNDLE";
		func_0x026009b8();
		pSVar1 = func_0x02600adc(string___TypeInfo,3);
		if (pSVar1 != null) {
			if ((int)pSVar1.Length != 0) {
				pSVar1[0] = "HEADSHOTS BLOW HEADS APART";
				func_0x026009b8(pSVar1.m_Items);
				if (1 < (uint)pSVar1.Length) {
					pSVar1[1] = "KNIFE DECAPITATIONS";
					func_0x026009b8(pSVar1.m_Items + 1);
					if (2 < (uint)pSVar1.Length) {
						pSVar1[2] = "SHOOT BODIES FOR MORE GORE";
						func_0x026009b8();
						this.bullets = pSVar1;
						func_0x026009b8(&this.bullets,pSVar1);
						this.priceText = "$1.99";
						func_0x026009b8();
						this.bootLine = "WARDRAFT // GORE BUNDLE";
						func_0x026009b8();
						pSVar1 = func_0x02600adc(string___TypeInfo,0);
						this.hypeLines = pSVar1;
						func_0x026009b8();
						(this.accent).b = 0.07;
						(this.accent).a = 1.0;
						(this.accent).r = 0.7;
						(this.accent).g = 0.1;
						this.sku = "gore_bundle";
						func_0x026009b8();
						this.coins = 1000;
						this.currencyName = "DRAFTS";
						func_0x026009b8();
						pSVar1 = func_0x02600adc(string___TypeInfo,0);
						this.grantItems = pSVar1;
						func_0x026009b8();
						pSVar1 = func_0x02600adc(string___TypeInfo,0);
						this.onByDefault = pSVar1;
						func_0x026009b8();
						(this.gunRect).z = 0.25;
						(this.gunRect).w = 0.5;
						(this.gunRect).x = 0.7;
						(this.gunRect).y = 0.2;
						this.clipFolder = "Bundles";
						func_0x026009b8();
						pSVar1 = func_0x02600adc(string___TypeInfo,4);
						if (pSVar1 == null) goto LAB_02c8a52c;
						if ((int)pSVar1.Length != 0) {
							pSVar1[0] = "gore_clip_1.mp4";
							func_0x026009b8(pSVar1.m_Items);
							if (1 < (uint)pSVar1.Length) {
								pSVar1[1] = "gore_clip_2.mp4";
								func_0x026009b8(pSVar1.m_Items + 1);
								if (2 < (uint)pSVar1.Length) {
									pSVar1[2] = "gore_clip_3.mp4";
									func_0x026009b8(pSVar1.m_Items + 2);
									if (3 < (uint)pSVar1.Length) {
										pSVar1[3] = "gore_clip_4.mp4";
										func_0x026009b8();
										this.clipFiles = pSVar1;
										func_0x026009b8(&this.clipFiles,pSVar1);
										this.valueLine = "";
										func_0x026009b8();
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										System_Object.ctor(this);
										if (pcRam0000000005e1af20 == (code *)0x0) {
											pcRam0000000005e1af20 = (code *)func_0x026009d0(&UNK_0118d55e /* constant table: int[] {1953066581, 1735279993, 778399337, 1769104211} */);
										}
										(*pcRam0000000005e1af20)(this);
										return;
									}
								}
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_02c8a52c:
		ThrowNullReferenceException();
	}
}

