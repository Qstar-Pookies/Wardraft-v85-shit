// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
public class CctvMonitor : MonoBehaviour // TypeDefIndex: 573
{
	// Fields
	[Tooltip("0..3 = CAM 1..4, -1 = no signal.")]
	public int cam; // 0x20
	public MeshRenderer screen; // 0x28
	private MaterialPropertyBlock mpb; // 0x30
	private int shownState; // 0x38
	private Texture shownTex; // 0x40
	private static readonly int MainTexId; // 0x0
	private static readonly int RowId; // 0x4
	private static readonly int OfflineId; // 0x8
	private static readonly int SeedId; // 0xC

	// Properties
	public int State { get; }

	// Methods

	public int get_State()
	{
		return this.shownState;
	}

	internal void Show(Texture feed, int state)
	{
		int iVar1;
		int iVar2;
		bool bVar3;
		uint uVar4;
		UnityEngine_MeshRenderer_o *pUVar5;
		UnityEngine_MaterialPropertyBlock_o *pUVar6;
		UnityEngine_MeshRenderer_o **ppUVar7;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_Texture_o *y;
		UnityEngine_MaterialPropertyBlock_o **ppUVar9;
		float fVar10;

		ppUVar7 = &this.screen;
		pUVar8 = *ppUVar7;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar8,null);
		if (bVar3) {
			pUVar5 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
			this.screen = pUVar5;
			func_0x026009b8(ppUVar7,pUVar5);
		}
		pUVar8 = *ppUVar7;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar8,null);
		if (bVar3) {
			return;
		}
		if (this.shownState == state) {
			y = this.shownTex;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(feed,y);
			if (bVar3) {
				return;
			}
		}
		this.shownState = state;
		this.shownTex = feed;
		func_0x026009b8(&this.shownTex,feed);
		ppUVar9 = &this.mpb;
		if (*ppUVar9 == null) {
			pUVar6 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(pUVar6);
			*ppUVar9 = pUVar6;
			func_0x026009b8(ppUVar9,pUVar6);
		}
		if (*ppUVar7 != null) {
			UnityEngine_Renderer.GetPropertyBlock(*ppUVar7,*ppUVar9);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(feed,null);
			if (bVar3) {
				pUVar6 = *ppUVar9;
				if ((Wardraft_Maps_CctvMonitor_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar6 == null) goto LAB_02825040;
				UnityEngine_MaterialPropertyBlock.SetTexture(pUVar6,Wardraft_Maps_CctvMonitor.MainTexId,feed);
			}
			pUVar6 = *ppUVar9;
			if ((Wardraft_Maps_CctvMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar10 = 8.0;
			if ((state != 2) && (iVar2 = this.cam, -1 < iVar2)) {
				iVar1 = iVar2 + 4;
				if (state != 1) {
					iVar1 = iVar2;
				}
				fVar10 = (float)iVar1;
			}
			if (pUVar6 != null) {
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar6,Wardraft_Maps_CctvMonitor.RowId,fVar10);
				pUVar6 = *ppUVar9;
				if ((Wardraft_Maps_CctvMonitor_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar6 != null) {
					fVar10 = 0.0;
					if (state != 0) {
						fVar10 = 1.0;
					}
					UnityEngine_MaterialPropertyBlock.SetFloat(pUVar6,Wardraft_Maps_CctvMonitor.OfflineId,fVar10);
					pUVar6 = *ppUVar9;
					if ((Wardraft_Maps_CctvMonitor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar2 = Wardraft_Maps_CctvMonitor.SeedId;
					uVar4 = UnityEngine_Object.GetInstanceID(this);
					if (pUVar6 != null) {
						UnityEngine_MaterialPropertyBlock.SetFloat(pUVar6,iVar2,(float)(uVar4 & 0x3ff) * 0.37);
						pUVar5 = *ppUVar7;
						if (pUVar5 != null) {
							pUVar6 = *ppUVar9;
							if (pcRam0000000005e1a1c0 == (code *)0x0) {
								pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
							}
							(*pcRam0000000005e1a1c0)(pUVar5,pUVar6);
							return;
						}
					}
				}
			}
		}
		LAB_02825040:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.cam = -1;
		this.shownState = -99;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_MainTex");
		Wardraft_Maps_CctvMonitor.MainTexId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_Row");
		Wardraft_Maps_CctvMonitor.RowId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_Offline");
		Wardraft_Maps_CctvMonitor.OfflineId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_Seed");
		Wardraft_Maps_CctvMonitor.SeedId = iVar1;
		return;
	}
}

