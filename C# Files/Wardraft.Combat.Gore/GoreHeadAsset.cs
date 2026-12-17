// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat.Gore
public class GoreHeadAsset : ScriptableObject // TypeDefIndex: 1730
{
	// Fields
	public Mesh[] intact; // 0x18
	public Mesh[] damaged; // 0x20
	[Tooltip("(v39 update 3) the other 3 entry-wound shapes per region (R<r>_DamagedV1..3), index r * 3 + v - 1")]
	public Mesh[] damagedAlt; // 0x28
	public Mesh[] gone; // 0x30
	[Tooltip("(v39 A7, the knife_stripped reference) A region a KNIFE opened: SLICED = a chunk sliced off (flat layered cut face, scraped bone with score grooves); SLICEDGONE = the vault pried open (broken bone, cracks, torn dura over the brain). Null = the bullet look.")]
	public Mesh[] sliced; // 0x38
	[Tooltip("(v39 A7, the knife_stripped reference) A region a KNIFE opened: SLICED = a chunk sliced off (flat layered cut face, scraped bone with score grooves); SLICEDGONE = the vault pried open (broken bone, cracks, torn dura over the brain). Null = the bullet look.")]
	public Mesh[] slicedGone; // 0x40
	[Tooltip("(gore_1119b) A GONE region's torn fringe hanging on neighbour n: index r * 6 + n (null = none). Drawn only while n is not gone.")]
	public Mesh[] fringe; // 0x48
	public Mesh stumpBody; // 0x50
	public Mesh stumpHead; // 0x58
	[Tooltip("(gore_1119b) Closes the neck / collar gap when 3+ regions are gone.")]
	public Mesh collarSeal; // 0x60
	[Tooltip("(gore_1119c) THE POPPED HEAD (cranium blown off): neck up to the jaw, closed torn top, the lower jaw with teeth, the spine + brain stem sticking up, hanging flaps. Replaces the region pieces in the popped state.")]
	public Mesh popped; // 0x68
	[Tooltip("(playermodel_1121, BUGS 120) A closed wet-flesh plug INSIDE the head (the intact shells shrunk to 72 % toward the gore centre, flesh submesh): drawn behind every damaged / gone region, so no torn rim can show the background.")]
	public Mesh innerPlug; // 0x70
	[Tooltip("(overnight_1124 part 2, item 11.10) The GRENADE HALF-FACE variants (Blender: ArtSource/Gore/build_halfface.py): per region the piece that REPLACES that region's intact / damaged piece while the half-face is on (null = the region is not touched by that variant). A later hit that destroys a region shows its normal gone piece instead (stacking).")]
	public Mesh[] halfLeft; // 0x78
	[Tooltip("(overnight_1124 part 2, item 11.10) The GRENADE HALF-FACE variants (Blender: ArtSource/Gore/build_halfface.py): per region the piece that REPLACES that region's intact / damaged piece while the half-face is on (null = the region is not touched by that variant). A later hit that destroys a region shows its normal gone piece instead (stacking).")]
	public Mesh[] halfRight; // 0x80
	[Tooltip("(overnight_1124 part 2, item 11.10) The GRENADE HALF-FACE variants (Blender: ArtSource/Gore/build_halfface.py): per region the piece that REPLACES that region's intact / damaged piece while the half-face is on (null = the region is not touched by that variant). A later hit that destroys a region shows its normal gone piece instead (stacking).")]
	public Mesh[] halfJaw; // 0x88
	[Tooltip("(v39 p3_gore2, user update 5) The PRE-v39 INTACT pieces, drawn ONLY on a half-face head for the regions the variant does not touch: the pre-v39 half-face was built against them (its border meets them exactly). With the v39 intact pieces the intact half showed two mask shades (a duplicate / different-normal mask strip) and a mask flap over the intact eye.")]
	public Mesh[] halfIntact; // 0x90
	[Tooltip("(fixes_1126c) Head-bone space -> the player mesh's REST space (inverse head bind pose; the body's UV3). A head with a grenade half-face draws every piece with these rest positions (PlayerSkin's FAULTLINE eye window + wounds).")]
	public Matrix4x4 boneToRest; // 0x98
	public bool hasBoneToRest; // 0xD8
	[Tooltip("(v39 p3_gore3, user update 6) The BLAST FACE: the whole face blown off by a grenade in front (both eyes, nose, mouth / teeth, cheeks), the 4th variant of the approved half-face recipe (gore_build/scripts/build_blastface_v6.py, hero atlas top half). Drawn for a head whose first breaking hit was a BLAST (HeadGore.BlastFirst) and whose blown regions are the face (GoreHeadView.BlastSide), replacing those regions' gone / damaged pieces.")]
	public Mesh[] halfFront; // 0xE0
	[Tooltip("(splash_preview_1201 part 5) The LEFT face-off's intact half = the exact MIRROR of the right face-off's intact half (the left variant is the mirrored right variant: its border meets these exactly). Null = halfIntact.")]
	public Mesh[] halfIntactLeft; // 0xE8
	[Tooltip("(splash_preview_1201 part 5) A closed dark-flesh sleeve down the inside of the neck, head-bone space, drawn behind every grenade face-off: whatever the head / neck pose, a gap between the jaw and the collar shows flesh, never the world.")]
	public Mesh faceNeckSleeve; // 0xF0
	[Tooltip("(splash_preview_1201 part 5) Per face-off (index = side 1 / 2 / 3): dark strips from every OPEN edge of that head in the jaw / neck band radially in to the neck sleeve: the pocket under a torn flap never shows the world at the outline.")]
	public Mesh[] faceSeal; // 0xF8
	[Tooltip("(splash_preview_1201 part 5) Per face-off (index = side): its own neck sleeve, fitted to THAT head's drawn surfaces and out to the intact outline where the face-off leaves a gap under the jaw. Replaces faceNeckSleeve when set.")]
	public Mesh[] faceSleeve; // 0x100
	public Mesh[] gibs; // 0x108
	[Tooltip("The player body without the skull (same bones / bind poses as the full mesh).")]
	public Mesh goreBody; // 0x110
	public Material flesh; // 0x118
	public Material bloodParticle; // 0x120
	public Material bloodDecal; // 0x128
	public Texture2D mistTexture; // 0x130
	public Texture2D dropTexture; // 0x138
	public Texture2D splatTexture; // 0x140
	private static GoreHeadAsset cached; // 0x0
	private static bool searched; // 0x8

	// Methods

	public Mesh[] HalfFacePieces(int side)
	{
		UnityEngine_Mesh_array **ppUVar1;

		if (side - 3U < 2) {
			ppUVar1 = &this.halfFront;
		}
		else if (side == 1) {
			ppUVar1 = &this.halfLeft;
		}
		else {
			if (side != 2) {
				return 0x0;
			}
			ppUVar1 = &this.halfRight;
		}
		return *ppUVar1;
	}

	public Mesh FaceIntactPiece(int side, int r)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Mesh_array *pUVar3;
		UnityEngine_Mesh_o **ppUVar4;
		UnityEngine_Object_o *pUVar5;

		if (((side == 1) && (pUVar3 = this.halfIntactLeft, pUVar3 != null)) && (uVar1 = (uint)pUVar3.Length, r < (int)uVar1)) {
			if (uVar1 <= (uint)r) goto LAB_02c34e34;
			pUVar5 = pUVar3[r];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if (!bVar2) goto LAB_02c34d94;
			pUVar3 = this.halfIntactLeft;
		joined_r0x02c34df0:
			if (pUVar3 == null) {
		LAB_02c34e38:
				ThrowNullReferenceException();
			}
			if ((uint)pUVar3.Length <= (uint)r) {
		LAB_02c34e34:
				ThrowIndexOutOfRangeException();
			}
			ppUVar4 = pUVar3.m_Items + (long)r + -4;
		}
		else {
		LAB_02c34d94:
			pUVar3 = this.halfIntact;
			if ((pUVar3 != null) && (uVar1 = (uint)pUVar3.Length, r < (int)uVar1)) {
				if (uVar1 <= (uint)r) goto LAB_02c34e34;
				pUVar5 = pUVar3[r];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
				if (bVar2) {
					pUVar3 = this.halfIntact;
					goto joined_r0x02c34df0;
				}
			}
			pUVar3 = this.intact;
			if (pUVar3 == null) goto LAB_02c34e38;
			if ((uint)pUVar3.Length <= (uint)r) goto LAB_02c34e34;
			ppUVar4 = pUVar3.m_Items + (long)r + -4;
		}
		return ppUVar4[4];
	}

	public static GoreHeadAsset Get()
	{
		bool bVar1;
		Wardraft_Combat_Gore_GoreHeadAsset_StaticFields *pWVar2;
		Wardraft_Combat_Gore_GoreHeadAsset_o *pWVar3;

		pWVar2 = Wardraft_Combat_Gore_GoreHeadAsset_TypeInfo.static_fields;
		if (pWVar2.searched != false) {
			pWVar3 = pWVar2.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
			if (!bVar1) goto LAB_02c34f18;
			pWVar2 = Wardraft_Combat_Gore_GoreHeadAsset_TypeInfo.static_fields;
		}
		pWVar2.searched = true;
		pWVar3 =  UnityEngine_Resources.Load<object>("GoreHead", Method_UnityEngine_Resources_Load<GoreHeadAsset>__);
		Wardraft_Combat_Gore_GoreHeadAsset.cached = pWVar3;
		func_0x026009b8(Wardraft_Combat_Gore_GoreHeadAsset_TypeInfo.static_fields,pWVar3);
		LAB_02c34f18:
		return Wardraft_Combat_Gore_GoreHeadAsset.cached;
	}

	public void .ctor()
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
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
		float fVar15;
		UnityEngine_Mesh_array *pUVar16;
		UnityEngine_Matrix4x4_StaticFields *pUVar17;

		pUVar16 = func_0x02600adc(UnityEngine_Mesh___TypeInfo,0x12);
		this.intact = pUVar16;
		func_0x026009b8();
		pUVar16 = func_0x02600adc(UnityEngine_Mesh___TypeInfo,0x12);
		this.damaged = pUVar16;
		func_0x026009b8();
		pUVar16 = func_0x02600adc(UnityEngine_Mesh___TypeInfo,0x36);
		this.damagedAlt = pUVar16;
		func_0x026009b8();
		pUVar16 = func_0x02600adc(UnityEngine_Mesh___TypeInfo,0x12);
		this.gone = pUVar16;
		func_0x026009b8();
		pUVar16 = func_0x02600adc(UnityEngine_Mesh___TypeInfo,0x12);
		this.sliced = pUVar16;
		func_0x026009b8();
		pUVar16 = func_0x02600adc(UnityEngine_Mesh___TypeInfo,0x12);
		this.slicedGone = pUVar16;
		func_0x026009b8();
		pUVar16 = func_0x02600adc(UnityEngine_Mesh___TypeInfo,0x144);
		this.fringe = pUVar16;
		func_0x026009b8();
		pUVar16 = func_0x02600adc(UnityEngine_Mesh___TypeInfo,0x12);
		this.halfLeft = pUVar16;
		func_0x026009b8();
		pUVar16 = func_0x02600adc(UnityEngine_Mesh___TypeInfo,0x12);
		this.halfRight = pUVar16;
		func_0x026009b8();
		pUVar16 = func_0x02600adc(UnityEngine_Mesh___TypeInfo,0x12);
		this.halfJaw = pUVar16;
		func_0x026009b8();
		pUVar16 = func_0x02600adc(UnityEngine_Mesh___TypeInfo,0x12);
		this.halfIntact = pUVar16;
		func_0x026009b8();
		pUVar17 = UnityEngine_Matrix4x4_TypeInfo.static_fields;
		fVar4 = (pUVar17.identityMatrix).m22;
		fVar5 = (pUVar17.identityMatrix).m32;
		fVar6 = (pUVar17.identityMatrix).m02;
		fVar7 = (pUVar17.identityMatrix).m12;
		fVar1 = (pUVar17.identityMatrix).m33;
		fVar2 = (pUVar17.identityMatrix).m03;
		fVar3 = (pUVar17.identityMatrix).m13;
		fVar12 = (pUVar17.identityMatrix).m20;
		fVar13 = (pUVar17.identityMatrix).m30;
		fVar14 = (pUVar17.identityMatrix).m00;
		fVar15 = (pUVar17.identityMatrix).m10;
		fVar8 = (pUVar17.identityMatrix).m21;
		fVar9 = (pUVar17.identityMatrix).m31;
		fVar10 = (pUVar17.identityMatrix).m01;
		fVar11 = (pUVar17.identityMatrix).m11;
		(this.boneToRest).m23 = (pUVar17.identityMatrix).m23;
		(this.boneToRest).m33 = fVar1;
		(this.boneToRest).m03 = fVar2;
		(this.boneToRest).m13 = fVar3;
		(this.boneToRest).m22 = fVar4;
		(this.boneToRest).m32 = fVar5;
		(this.boneToRest).m02 = fVar6;
		(this.boneToRest).m12 = fVar7;
		(this.boneToRest).m21 = fVar8;
		(this.boneToRest).m31 = fVar9;
		(this.boneToRest).m01 = fVar10;
		(this.boneToRest).m11 = fVar11;
		(this.boneToRest).m20 = fVar12;
		(this.boneToRest).m30 = fVar13;
		(this.boneToRest).m00 = fVar14;
		(this.boneToRest).m10 = fVar15;
		pUVar16 = func_0x02600adc(UnityEngine_Mesh___TypeInfo,0x12);
		this.halfFront = pUVar16;
		func_0x026009b8();
		pUVar16 = func_0x02600adc(UnityEngine_Mesh___TypeInfo,0x12);
		this.halfIntactLeft = pUVar16;
		func_0x026009b8();
		pUVar16 = func_0x02600adc(UnityEngine_Mesh___TypeInfo,4);
		this.faceSeal = pUVar16;
		func_0x026009b8();
		pUVar16 = func_0x02600adc(UnityEngine_Mesh___TypeInfo,4);
		this.faceSleeve = pUVar16;
		func_0x026009b8(&this.faceSleeve);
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

