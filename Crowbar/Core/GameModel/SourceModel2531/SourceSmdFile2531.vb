Imports System.IO

Public Class SourceSmdFile2531

#Region "Creation and Destruction"

	Public Sub New(ByVal outputFileStream As StreamWriter, ByVal mdlFileData As SourceMdlFileData2531)
		Me.theOutputFileStreamWriter = outputFileStream
		Me.theMdlFileData = mdlFileData
	End Sub

	Public Sub New(ByVal outputFileStream As StreamWriter, ByVal mdlFileData As SourceMdlFileData2531, ByVal phyFileData As SourcePhyFileData)
		Me.theOutputFileStreamWriter = outputFileStream
		Me.theMdlFileData = mdlFileData
		Me.thePhyFileData = phyFileData
	End Sub

#End Region

#Region "Methods"
	' Capture exact REF corner provenance without modifying ordinary SMD output.
	Public Property ClothReferenceTriangles As List(Of SourceVclothReferenceTriangle2531)
	Private theLastSourceVertexIndex As Integer
	Public Const CapsulePreviewMaterialPrefix As String = "__vtmb_capsule_"
	Public Const CapsulePreviewBodyName As String = "__vtmb_cloth_capsules"

	Public Shared Function CapsulePreviewFileName(ByVal referenceFileName As String) As String
		Return Path.Combine(If(Path.GetDirectoryName(referenceFileName), ""), Path.GetFileNameWithoutExtension(referenceFileName) + "_CAPSULES.smd")
	End Function

	Public Sub WriteHeaderComment()
		Common.WriteHeaderComment(Me.theOutputFileStreamWriter)
	End Sub

	Public Sub WriteHeaderSection()
		Dim line As String = ""

		'version 1
		line = "version 1"
		Me.theOutputFileStreamWriter.WriteLine(line)
	End Sub

	Public Sub WriteNodesSection()
		Dim line As String = ""
		Dim name As String

		'nodes
		line = "nodes"
		Me.theOutputFileStreamWriter.WriteLine(line)

		For boneIndex As Integer = 0 To Me.theMdlFileData.theBones.Count - 1
			name = Me.theMdlFileData.theBones(boneIndex).theName

			line = "  "
			line += boneIndex.ToString(TheApp.InternalNumberFormat)
			line += " """
			line += name
			line += """ "
			line += Me.theMdlFileData.theBones(boneIndex).parentBoneIndex.ToString(TheApp.InternalNumberFormat)
			Me.theOutputFileStreamWriter.WriteLine(line)
		Next

		line = "end"
		Me.theOutputFileStreamWriter.WriteLine(line)
	End Sub

	Public Sub WriteSkeletonSection()
		Dim line As String = ""

		Dim rotation As SourceVector

		'skeleton
		line = "skeleton"
		Me.theOutputFileStreamWriter.WriteLine(line)

		If TheApp.Settings.DecompileStricterFormatIsChecked Then
			line = "time 0"
		Else
			line = "  time 0"
		End If
		Me.theOutputFileStreamWriter.WriteLine(line)

		Dim carrier As Integer = -1
		If Me.thePhyFileData IsNot Nothing AndAlso Me.theMdlFileData.theBones.Count > 1 AndAlso FindIdentityPhysicsRoot(Me.theMdlFileData) < 0 Then
			carrier = FindModelSpacePhysicsBoneIndex(Me.theMdlFileData, Me.thePhyFileData)
		End If
		For boneIndex As Integer = 0 To Me.theMdlFileData.theBones.Count - 1
			Dim bone As SourceMdlBone2531 = Me.theMdlFileData.theBones(boneIndex)
			Dim position As SourceVector = bone.position
			rotation = MathModule.ToEulerAngles(bone.rotation)
			If boneIndex = carrier Then
				' ConvertToWorldSpace maps the collision SMD pose to clip zero.
				' Use that exact pose for this carrier so solid-space vertices
				' already transformed by TransformPhyVertex stay in model space.
				Dim record As SourceMdlAnimation2531 = Me.theMdlFileData.theAnimationDescs(0).theAnimations(boneIndex)
				Dim quat As New SourceQuaternion()
				position = Me.CalcBonePosition(0, 0, bone, record)
				rotation = Me.CalcBoneRotation(0, 0, bone, record, quat)
			End If

			line = "    "
			line += boneIndex.ToString(TheApp.InternalNumberFormat)
			line += " "
			line += position.x.ToString("0.000000", TheApp.InternalNumberFormat)
			line += " "
			line += position.y.ToString("0.000000", TheApp.InternalNumberFormat)
			line += " "
			line += position.z.ToString("0.000000", TheApp.InternalNumberFormat)
			line += " "
			line += rotation.x.ToString("0.000000", TheApp.InternalNumberFormat)
			line += " "
			line += rotation.y.ToString("0.000000", TheApp.InternalNumberFormat)
			line += " "
			line += rotation.z.ToString("0.000000", TheApp.InternalNumberFormat)
			Me.theOutputFileStreamWriter.WriteLine(line)
		Next

		line = "end"
		Me.theOutputFileStreamWriter.WriteLine(line)
	End Sub

	Public Sub WriteSkeletonSectionForAnimation(ByVal aSequenceDescBase As SourceMdlSequenceDescBase, ByVal anAnimationDescBase As SourceMdlAnimationDescBase)
		Dim line As String = ""
		Dim boneIndex As Integer
		Dim aFrameLine As AnimationFrameLine
		Dim position As New SourceVector()
		Dim rotation As New SourceVector()
		Dim aSequenceDesc As SourceMdlSequenceDesc2531
		Dim anAnimationDesc As SourceMdlAnimationDesc2531

		aSequenceDesc = CType(aSequenceDescBase, SourceMdlSequenceDesc2531)
		anAnimationDesc = CType(anAnimationDescBase, SourceMdlAnimationDesc2531)

		'skeleton
		line = "skeleton"
		Me.theOutputFileStreamWriter.WriteLine(line)

		Me.theAnimationFrameLines = New SortedList(Of Integer, AnimationFrameLine)()
		For frameIndex As Integer = 0 To anAnimationDesc.frameCount - 1
			Me.theAnimationFrameLines.Clear()
			Me.CalcAnimation(aSequenceDesc, anAnimationDesc, frameIndex)

			If TheApp.Settings.DecompileStricterFormatIsChecked Then
				line = "time "
			Else
				line = "  time "
			End If
			line += CStr(frameIndex)
			Me.theOutputFileStreamWriter.WriteLine(line)

			For i As Integer = 0 To Me.theAnimationFrameLines.Count - 1
				boneIndex = Me.theAnimationFrameLines.Keys(i)
				aFrameLine = Me.theAnimationFrameLines.Values(i)

				Me.AdjustPositionAndRotationByPiecewiseMovement(frameIndex, boneIndex, anAnimationDesc.theMovements, aFrameLine.position, aFrameLine.rotation, position, rotation)

				line = "    "
				line += boneIndex.ToString(TheApp.InternalNumberFormat)

				line += " "
				line += position.x.ToString("0.000000", TheApp.InternalNumberFormat)
				line += " "
				line += position.y.ToString("0.000000", TheApp.InternalNumberFormat)
				line += " "
				line += position.z.ToString("0.000000", TheApp.InternalNumberFormat)

				line += " "
				line += rotation.x.ToString("0.000000", TheApp.InternalNumberFormat)
				line += " "
				line += rotation.y.ToString("0.000000", TheApp.InternalNumberFormat)
				line += " "
				line += rotation.z.ToString("0.000000", TheApp.InternalNumberFormat)

				'If TheApp.Settings.DecompileDebugInfoFilesIsChecked Then
				'	line += "   # "
				'	line += "pos: "
				'	line += aFrameLine.position.debug_text
				'	line += "   "
				'	line += "rot: "
				'	line += aFrameLine.rotation.debug_text
				'End If

				Me.theOutputFileStreamWriter.WriteLine(line)
			Next
		Next

		line = "end"
		Me.theOutputFileStreamWriter.WriteLine(line)
	End Sub

	Public Sub WriteTrianglesSection(ByVal lodIndex As Integer, ByVal aVtxModel As SourceVtxModel107, ByVal aBodyModel As SourceMdlModel2531, ByVal bodyPartVertexIndexStart As Integer)
		Dim line As String = ""
		Dim materialLine As String = ""
		Dim vertex1Line As String = ""
		Dim vertex2Line As String = ""
		Dim vertex3Line As String = ""

		'triangles
		line = "triangles"
		Me.theOutputFileStreamWriter.WriteLine(line)

		Dim aVtxLod As SourceVtxModelLod107
		Dim aVtxMesh As SourceVtxMesh107
		Dim aStripGroup As SourceVtxStripGroup107
		Dim aStrip As SourceVtxStrip107
		Dim materialIndex As Integer
		Dim materialName As String
		Dim meshVertexIndexStart As Integer

		Try
			aVtxLod = aVtxModel.theVtxModelLods(lodIndex)

			If aVtxLod.theVtxMeshes IsNot Nothing Then
				For meshIndex As Integer = 0 To aVtxLod.theVtxMeshes.Count - 1
					aVtxMesh = aVtxLod.theVtxMeshes(meshIndex)
					materialIndex = aBodyModel.theMeshes(meshIndex).materialIndex
					materialName = Me.theMdlFileData.theTextures(materialIndex).theFileName
					'TODO: This was used in previous versions, but maybe should leave as above.
					'materialName = Path.GetFileName(Me.theSourceEngineModel.theMdlFileHeader.theTextures(materialIndex).theName)

					meshVertexIndexStart = aBodyModel.theMeshes(meshIndex).vertexIndexStart

					If aVtxMesh.theVtxStripGroups IsNot Nothing Then
						For groupIndex As Integer = 0 To aVtxMesh.theVtxStripGroups.Count - 1
							aStripGroup = aVtxMesh.theVtxStripGroups(groupIndex)

							If aStripGroup.theVtxStrips IsNot Nothing AndAlso aStripGroup.theVtxIndexes IsNot Nothing AndAlso (aStripGroup.theVtxVertexesForStaticProp IsNot Nothing OrElse aStripGroup.theVtxVertexes IsNot Nothing) Then
								For vtxStripIndex As Integer = 0 To aStripGroup.theVtxStrips.Count - 1
									aStrip = aStripGroup.theVtxStrips(vtxStripIndex)

									For vtxIndexIndex As Integer = 0 To aStrip.indexCount - 3 Step 3
										materialLine = materialName
										vertex1Line = Me.GetVertexLine(aBodyModel, aStripGroup, vtxIndexIndex + aStrip.indexMeshIndex, lodIndex, meshVertexIndexStart, bodyPartVertexIndexStart)
										Dim vertex1Index As Integer = Me.theLastSourceVertexIndex
										vertex2Line = Me.GetVertexLine(aBodyModel, aStripGroup, vtxIndexIndex + aStrip.indexMeshIndex + 2, lodIndex, meshVertexIndexStart, bodyPartVertexIndexStart)
										Dim vertex2Index As Integer = Me.theLastSourceVertexIndex
										vertex3Line = Me.GetVertexLine(aBodyModel, aStripGroup, vtxIndexIndex + aStrip.indexMeshIndex + 1, lodIndex, meshVertexIndexStart, bodyPartVertexIndexStart)
										If Me.ClothReferenceTriangles IsNot Nothing Then
											Me.ClothReferenceTriangles.Add(New SourceVclothReferenceTriangle2531 With {.material = materialName, .vertices = New Integer() {vertex1Index, vertex2Index, Me.theLastSourceVertexIndex}, .smdCorners = New String() {vertex1Line.Trim(), vertex2Line.Trim(), vertex3Line.Trim()}})
										End If
										If vertex1Line.StartsWith("// ") OrElse vertex2Line.StartsWith("// ") OrElse vertex3Line.StartsWith("// ") Then
											materialLine = "// " + materialLine
											If Not vertex1Line.StartsWith("// ") Then
												vertex1Line = "// " + vertex1Line
											End If
											If Not vertex2Line.StartsWith("// ") Then
												vertex2Line = "// " + vertex2Line
											End If
											If Not vertex3Line.StartsWith("// ") Then
												vertex3Line = "// " + vertex3Line
											End If
										End If
										Me.theOutputFileStreamWriter.WriteLine(materialLine)
										Me.theOutputFileStreamWriter.WriteLine(vertex1Line)
										Me.theOutputFileStreamWriter.WriteLine(vertex2Line)
										Me.theOutputFileStreamWriter.WriteLine(vertex3Line)
									Next
								Next
							End If
						Next
					End If
				Next
			End If
		Catch ex As Exception
			If Me.ClothReferenceTriangles IsNot Nothing Then Throw
		End Try

		line = "end"
		Me.theOutputFileStreamWriter.WriteLine(line)
	End Sub

	Public Sub WriteCapsulePreviewTrianglesSection(ByVal aModel As SourceMdlModel2531)
		Me.theOutputFileStreamWriter.WriteLine("triangles")
		Me.WriteClothCapsulePreviews(aModel)
		Me.theOutputFileStreamWriter.WriteLine("end")
	End Sub

	Private Sub WriteClothCapsulePreviews(ByVal aModel As SourceMdlModel2531)
		If aModel.theClothCollisionCapsules Is Nothing OrElse aModel.theClothCollisionCapsules.Count = 0 Then Return
		Me.theOutputFileStreamWriter.WriteLine("// VTMB cloth collision capsule previews, on the real REF skeleton, separate from render geometry.")
		Me.theOutputFileStreamWriter.WriteLine("// Requires studiomdl_vtmb capsule-helper support; do not compile this helper as render geometry.")
		Me.theOutputFileStreamWriter.WriteLine("// Same-bone helper geometry overrides QC collision capsules; split-bone and constraint records remain QC-only.")
		For capsuleIndex As Integer = 0 To aModel.theClothCollisionCapsules.Count - 1
			Dim capsule As SourceMdlClothCollisionCapsule2531 = aModel.theClothCollisionCapsules(capsuleIndex)
			Dim problem As String = Me.CapsulePreviewProblem(capsule)
			If problem <> "" Then
				Me.theOutputFileStreamWriter.WriteLine("// WARNING: Capsule preview " + capsuleIndex.ToString(TheApp.InternalNumberFormat) + " skipped: " + problem)
				Continue For
			End If
			Dim material As String = CapsulePreviewMaterialPrefix + capsuleIndex.ToString("D4", TheApp.InternalNumberFormat)
			Dim axis As Double() = {capsule.pt2.x - capsule.pt1.x, capsule.pt2.y - capsule.pt1.y, capsule.pt2.z - capsule.pt1.z}
			Dim length As Double = Math.Sqrt(axis(0) * axis(0) + axis(1) * axis(1) + axis(2) * axis(2))
			For k As Integer = 0 To 2
				axis(k) /= length
			Next
			' Choose the least parallel cardinal direction to form a stable orthonormal frame.
			Dim seed As Integer = 0
			For k As Integer = 1 To 2
				If Math.Abs(axis(k)) < Math.Abs(axis(seed)) Then seed = k
			Next
			Dim x As Double() = {0, 0, 0}
			x((seed + 1) Mod 3) = axis((seed + 2) Mod 3)
			x((seed + 2) Mod 3) = -axis((seed + 1) Mod 3)
			Dim xLength As Double = Math.Sqrt(x(0) * x(0) + x(1) * x(1) + x(2) * x(2))
			For k As Integer = 0 To 2
				x(k) /= xLength
			Next
			Dim y As Double() = {axis(1) * x(2) - axis(2) * x(1), axis(2) * x(0) - axis(0) * x(2), axis(0) * x(1) - axis(1) * x(0)}
			Dim vertices As New List(Of String)()
			Dim rings As New List(Of Integer())()
			Const segments As Integer = 24
			Const hemisphereSteps As Integer = 6
			Dim totalLength As Double = length + 2 * CDbl(capsule.radius)
			Dim start As Double() = {capsule.pt1.x, capsule.pt1.y, capsule.pt1.z}
			Dim finish As Double() = {capsule.pt2.x, capsule.pt2.y, capsule.pt2.z}
			Dim negativeAxis As Double() = {-axis(0), -axis(1), -axis(2)}
			Dim bottom As Double() = {start(0) - axis(0) * capsule.radius, start(1) - axis(1) * capsule.radius, start(2) - axis(2) * capsule.radius}
			vertices.Add(Me.CapsulePreviewVertexLine(bottom, negativeAxis, 0.5, 0, capsule.boneIndex1))
			For endIndex As Integer = 0 To 1
				Dim center As Double() = If(endIndex = 0, start, finish)
				For ringIndex As Integer = 0 To hemisphereSteps - 1
					Dim angle As Double = If(endIndex = 0, -Math.PI / 2 + (ringIndex + 1) * Math.PI / (2 * hemisphereSteps), ringIndex * Math.PI / (2 * hemisphereSteps))
					Dim ring(segments - 1) As Integer
					For segment As Integer = 0 To segments - 1
						Dim phi As Double = 2 * Math.PI * segment / segments
						Dim normal(2) As Double
						Dim point(2) As Double
						For k As Integer = 0 To 2
							normal(k) = axis(k) * Math.Sin(angle) + (x(k) * Math.Cos(phi) + y(k) * Math.Sin(phi)) * Math.Cos(angle)
							point(k) = center(k) + capsule.radius * normal(k)
						Next
						ring(segment) = vertices.Count
						Dim v As Double = (capsule.radius + endIndex * length + capsule.radius * Math.Sin(angle)) / totalLength
						vertices.Add(Me.CapsulePreviewVertexLine(point, normal, CDbl(segment) / segments, v, capsule.boneIndex1))
					Next
					rings.Add(ring)
				Next
			Next
			Dim pole As Integer = vertices.Count
			Dim top As Double() = {finish(0) + axis(0) * capsule.radius, finish(1) + axis(1) * capsule.radius, finish(2) + axis(2) * capsule.radius}
			vertices.Add(Me.CapsulePreviewVertexLine(top, axis, 0.5, 1, capsule.boneIndex1))
			For segment As Integer = 0 To segments - 1
				Dim following As Integer = (segment + 1) Mod segments
				Me.WriteCapsulePreviewTriangle(material, vertices, 0, rings(0)(following), rings(0)(segment))
				Me.WriteCapsulePreviewTriangle(material, vertices, rings(rings.Count - 1)(segment), rings(rings.Count - 1)(following), pole)
				For ringIndex As Integer = 0 To rings.Count - 2
					Me.WriteCapsulePreviewTriangle(material, vertices, rings(ringIndex)(segment), rings(ringIndex)(following), rings(ringIndex + 1)(following))
					Me.WriteCapsulePreviewTriangle(material, vertices, rings(ringIndex)(segment), rings(ringIndex + 1)(following), rings(ringIndex + 1)(segment))
				Next
			Next
		Next
	End Sub

	Private Function CapsulePreviewProblem(ByVal capsule As SourceMdlClothCollisionCapsule2531) As String
		If capsule Is Nothing OrElse capsule.pt1 Is Nothing OrElse capsule.pt2 Is Nothing Then Return "missing capsule data"
		If Me.theMdlFileData.theBones Is Nothing OrElse capsule.boneIndex1 < 0 OrElse capsule.boneIndex1 >= Me.theMdlFileData.theBones.Count OrElse capsule.boneIndex2 < 0 OrElse capsule.boneIndex2 >= Me.theMdlFileData.theBones.Count Then Return "invalid bone binding"
		If capsule.boneIndex1 <> capsule.boneIndex2 Then Return "two-bone capsule needs an independently moving endpoint preview; QC data is retained"
		For Each value As Double In New Double() {capsule.radius, capsule.pt1.x, capsule.pt1.y, capsule.pt1.z, capsule.pt2.x, capsule.pt2.y, capsule.pt2.z}
			If Double.IsNaN(value) OrElse Double.IsInfinity(value) Then Return "non-finite dimensions"
		Next
		If capsule.radius <= 0 Then Return "non-positive radius"
		Dim dx As Double = capsule.pt2.x - capsule.pt1.x
		Dim dy As Double = capsule.pt2.y - capsule.pt1.y
		Dim dz As Double = capsule.pt2.z - capsule.pt1.z
		If dx * dx + dy * dy + dz * dz <= 0 Then Return "zero-length axis"
		Return ""
	End Function

	Private Function CapsulePreviewVertexLine(ByVal point As Double(), ByVal normal As Double(), ByVal u As Double, ByVal v As Double, ByVal boneIndex As Integer) As String
		Dim bone As String = boneIndex.ToString(TheApp.InternalNumberFormat)
		Dim line As String = bone
		For Each value As Double In point
			line += " " + value.ToString("0.000000", TheApp.InternalNumberFormat)
		Next
		For Each value As Double In normal
			line += " " + value.ToString("0.000000", TheApp.InternalNumberFormat)
		Next
		Return line + " " + u.ToString("0.000000", TheApp.InternalNumberFormat) + " " + v.ToString("0.000000", TheApp.InternalNumberFormat) + " 1 " + bone + " 1"
	End Function

	Private Sub WriteCapsulePreviewTriangle(ByVal material As String, ByVal vertices As List(Of String), ByVal a As Integer, ByVal b As Integer, ByVal c As Integer)
		Me.theOutputFileStreamWriter.WriteLine(material)
		Me.theOutputFileStreamWriter.WriteLine(vertices(a))
		Me.theOutputFileStreamWriter.WriteLine(vertices(b))
		Me.theOutputFileStreamWriter.WriteLine(vertices(c))
	End Sub

	Public Sub WriteTrianglesSectionForPhysics()
		Dim line As String = ""

		'triangles
		line = "triangles"
		Me.theOutputFileStreamWriter.WriteLine(line)

		Dim collisionData As SourcePhyCollisionData
		Dim aBone As SourceMdlBone2531
		Dim boneIndex As Integer
		Dim aTriangle As SourcePhyFace
		Dim faceSection As SourcePhyConvexMesh
		Dim phyVertex As SourcePhyVertex
		Dim aVectorTransformed As SourceVector
		Dim aSourcePhysCollisionModel As SourcePhyPhysCollisionModel = Nothing
		Dim writtenTriangles As Integer = 0

		Try
			If Me.thePhyFileData.theSourcePhyCollisionDatas IsNot Nothing Then
				Dim joints As Dictionary(Of Integer, SourcePhyPhysCollisionModel) = RagdollSolids(Me.theMdlFileData, Me.thePhyFileData)
				For collisionDataIndex As Integer = 0 To Me.thePhyFileData.theSourcePhyCollisionDatas.Count - 1
					collisionData = Me.thePhyFileData.theSourcePhyCollisionDatas(collisionDataIndex)

					If joints IsNot Nothing Then
						If Not joints.TryGetValue(collisionDataIndex, aSourcePhysCollisionModel) Then Continue For
					ElseIf Me.thePhyFileData.theSourcePhyPhysCollisionModels IsNot Nothing AndAlso collisionDataIndex < Me.thePhyFileData.theSourcePhyPhysCollisionModels.Count Then
						aSourcePhysCollisionModel = Me.thePhyFileData.theSourcePhyPhysCollisionModels(collisionDataIndex)
					Else
						aSourcePhysCollisionModel = Nothing
					End If

					For faceSectionIndex As Integer = 0 To collisionData.theConvexMeshes.Count - 1
						faceSection = collisionData.theConvexMeshes(faceSectionIndex)

						' Match the shared modern PHY exporter: tree nodes are not
						' terminal collision hulls and must not be exported as faces.
						If (faceSection.flags And 3) <> 0 Then Continue For
						boneIndex = Me.ResolvePhysicsBoneIndex(faceSection, aSourcePhysCollisionModel)
						aBone = Me.theMdlFileData.theBones(boneIndex)
						'aBone = Me.theMdlFileData.theBones(faceSection.theBoneIndex)

						For triangleIndex As Integer = 0 To faceSection.theFaces.Count - 1
							aTriangle = faceSection.theFaces(triangleIndex)

							line = "phy"
							Me.theOutputFileStreamWriter.WriteLine(line)

							For vertexIndex As Integer = 0 To aTriangle.vertexIndex.Length - 1
								'phyVertex = collisionData.theVertices(aTriangle.vertexIndex(vertexIndex))
								phyVertex = faceSection.theVertices(aTriangle.vertexIndex(vertexIndex))

								aVectorTransformed = Me.TransformPhyVertex(aBone, phyVertex.vertex, aSourcePhysCollisionModel)
								'aVectorTransformed = Me.TransformPhyVertex(aBone, phyVertex.vertex)

								line = "    "
								line += boneIndex.ToString(TheApp.InternalNumberFormat)
								line += " "
								line += aVectorTransformed.x.ToString("0.000000", TheApp.InternalNumberFormat)
								line += " "
								line += aVectorTransformed.y.ToString("0.000000", TheApp.InternalNumberFormat)
								line += " "
								line += aVectorTransformed.z.ToString("0.000000", TheApp.InternalNumberFormat)

								line += " "
								line += phyVertex.Normal.x.ToString("0.000000", TheApp.InternalNumberFormat)
								line += " "
								line += phyVertex.Normal.y.ToString("0.000000", TheApp.InternalNumberFormat)
								line += " "
								line += phyVertex.Normal.z.ToString("0.000000", TheApp.InternalNumberFormat)

								line += " 0 0"
								Me.theOutputFileStreamWriter.WriteLine(line)
							Next
							writtenTriangles += 1
						Next
					Next
				Next
			End If
		Catch ex As Exception
			Throw New InvalidDataException("Could not export v2531 physics triangles: " + ex.Message, ex)
		End Try
		If writtenTriangles = 0 Then Throw New InvalidDataException("PHY export produced no terminal collision triangles; output was not published.")

		line = "end"
		Me.theOutputFileStreamWriter.WriteLine(line)
	End Sub

#End Region

#Region "Private Delegates"

#End Region

#Region "Private Methods"

	Friend Shared Function SolidBone(data As SourceMdlFileData2531, name As String) As Integer
		If String.IsNullOrEmpty(name) Then Return -1
		For i As Integer = 0 To data.theBones.Count - 1
			If String.Equals(data.theBones(i).theName, name, StringComparison.OrdinalIgnoreCase) Then Return i
		Next
		Return -1
	End Function

	' Keep original PHY indices for both writers. Only a named ragdoll
	' can lose a joint this way. A single solid need not name a bone.
	Friend Shared Function RagdollSolids(data As SourceMdlFileData2531, phy As SourcePhyFileData) As Dictionary(Of Integer, SourcePhyPhysCollisionModel)
		If phy.theSourcePhyCollisionDatas.Count <= 1 OrElse phy.theSourcePhyRagdollConstraintDescs Is Nothing OrElse phy.theSourcePhyRagdollConstraintDescs.Count = 0 Then Return Nothing
		If phy.theSourcePhyPhysCollisionModels Is Nothing OrElse phy.theSourcePhyPhysCollisionModels.Count <> phy.theSourcePhyCollisionDatas.Count Then Throw New InvalidDataException("Incomplete ragdoll solid table.")
		Dim result As New Dictionary(Of Integer, SourcePhyPhysCollisionModel)()
		Dim seen As New HashSet(Of Integer)()
		For Each solid As SourcePhyPhysCollisionModel In phy.theSourcePhyPhysCollisionModels
			If solid.theIndex < 0 OrElse solid.theIndex >= phy.theSourcePhyCollisionDatas.Count OrElse Not seen.Add(solid.theIndex) Then Throw New InvalidDataException("Invalid ragdoll solid index.")
			If SolidBone(data, solid.theName) >= 0 Then result.Add(solid.theIndex, solid)
		Next
		If result.Count = 0 Then Throw New InvalidDataException("No ragdoll solid matches the MDL skeleton.")
		Return result
	End Function

	Private Function ResolvePhysicsBoneIndex(ByVal hull As SourcePhyConvexMesh, ByVal solid As SourcePhyPhysCollisionModel) As Integer
		' Resolve explicit names before validating the optional hull index.
		If solid IsNot Nothing Then
			Dim named As Integer = SolidBone(Me.theMdlFileData, solid.theName)
			If named >= 0 Then Return named
		End If
		If hull.theBoneIndex >= 0 AndAlso hull.theBoneIndex < Me.theMdlFileData.theBones.Count Then Return hull.theBoneIndex
		' A one-bone prop has exactly one possible skinning target. Do not
		' guess a first/root bone for ambiguous multi-bone collision sources.
		If Me.theMdlFileData.theBones.Count = 1 Then Return 0
		' A -1 hull with an explicit solid pose can describe model-space
		' collision rather than an articulated bone. An identity-bind root is
		' a lossless SMD carrier for that space, only when uniquely determined.
		If hull.theBoneIndex = -1 AndAlso solid IsNot Nothing AndAlso solid.theOriginIsValid AndAlso solid.theAnglesAreValid Then
			Dim modelSpaceBone As Integer = FindModelSpacePhysicsBoneIndex(Me.theMdlFileData, Me.thePhyFileData)
			If modelSpaceBone >= 0 Then Return modelSpaceBone
		End If
		Throw New InvalidDataException("Cannot resolve PHY hull bone index " + hull.theBoneIndex.ToString(TheApp.InternalNumberFormat) + "; no matching solid bone name, unique one-bone target or unambiguous identity-bind model-space carrier.")
	End Function

	Public Shared Function FindModelSpacePhysicsBoneIndex(ByVal data As SourceMdlFileData2531, Optional phy As SourcePhyFileData = Nothing) As Integer
		Dim identity As Integer = FindIdentityPhysicsRoot(data)
		If identity >= 0 OrElse phy Is Nothing Then Return identity
		' A single unbound collision model is already transformed by the explicit
		' solid pose. Its SMD weight only transports these world-space coordinates
		' through the compiler's bind -> first-frame conversion. Never infer a joint.
		If phy.theSourcePhyCollisionDatas Is Nothing OrElse phy.theSourcePhyCollisionDatas.Count <> 1 Then Return -1
		If phy.theSourcePhyPhysCollisionModels Is Nothing OrElse phy.theSourcePhyPhysCollisionModels.Count <> 1 Then Return -1
		' Mod_VCollide does not gate loading on checksum equality. Keep the
		' existing mismatch warning and require structural evidence below.
		Dim solid As SourcePhyPhysCollisionModel = phy.theSourcePhyPhysCollisionModels(0)
		If solid Is Nothing OrElse Not solid.theOriginIsValid OrElse Not solid.theAnglesAreValid Then Return -1
		If SolidBone(data, solid.theName) >= 0 Then Return -1
		For Each hull As SourcePhyConvexMesh In phy.theSourcePhyCollisionDatas(0).theConvexMeshes
			If (hull.flags And 3) = 0 AndAlso hull.theBoneIndex <> -1 Then Return -1
		Next
		If data.theAnimationDescs Is Nothing OrElse data.theAnimationDescs.Count = 0 Then Return -1
		Dim records As List(Of SourceMdlAnimation2531) = data.theAnimationDescs(0).theAnimations
		If records Is Nothing OrElse records.Count <> data.theBones.Count Then Return -1
		Dim carrier As Integer = -1
		For i As Integer = 0 To records.Count - 1
			Dim bone As SourceMdlBone2531 = data.theBones(i)
			If bone.parentBoneIndex <> -1 OrElse String.IsNullOrWhiteSpace(bone.theName) OrElse bone.proceduralRuleType <> 0 OrElse records(i) Is Nothing Then Continue For
			If phy.theSourcePhyEditParamsSection IsNot Nothing AndAlso String.Equals(phy.theSourcePhyEditParamsSection.rootName, bone.theName, StringComparison.OrdinalIgnoreCase) Then Return i
			' For unbound geometry all eligible roots have the same net identity
			' transform after writing the collision pose. Choose reproducibly.
			If carrier < 0 OrElse String.CompareOrdinal(bone.theName, data.theBones(carrier).theName) < 0 Then carrier = i
		Next
		Return carrier
	End Function

	Private Shared Function FindIdentityPhysicsRoot(ByVal data As SourceMdlFileData2531) As Integer
		Dim candidate As Integer = -1
		For i As Integer = 0 To data.theBones.Count - 1
			Dim bone As SourceMdlBone2531 = data.theBones(i)
			If bone.parentBoneIndex <> -1 OrElse String.IsNullOrWhiteSpace(bone.theName) Then Continue For
			Dim values As Double() = {bone.poseToBoneColumn0.x, bone.poseToBoneColumn0.y, bone.poseToBoneColumn0.z,
			 bone.poseToBoneColumn1.x, bone.poseToBoneColumn1.y, bone.poseToBoneColumn1.z,
			 bone.poseToBoneColumn2.x, bone.poseToBoneColumn2.y, bone.poseToBoneColumn2.z,
			 bone.poseToBoneColumn3.x, bone.poseToBoneColumn3.y, bone.poseToBoneColumn3.z}
			Dim identity As Boolean = True
			For k As Integer = 0 To values.Length - 1
				Dim expected As Double = If(k = 0 OrElse k = 4 OrElse k = 8, 1.0R, 0.0R)
				' Exact identity: no tolerance-based attachment or pose repair.
				If values(k) <> expected Then identity = False
			Next
			If identity Then
				If candidate >= 0 Then Return -1
				candidate = i
			End If
		Next
		Return candidate
	End Function

	Private Function GetVertexLine(ByVal aBodyModel As SourceMdlModel2531, ByVal aStripGroup As SourceVtxStripGroup107, ByVal aVtxIndexIndex As Integer, ByVal lodIndex As Integer, ByVal meshVertexIndexStart As Integer, ByVal bodyPartVertexIndexStart As Integer) As String
		Dim line As String

		Dim aVtxVertexIndex As UShort
		Dim originalMeshVertexIndex As UInt16
		Dim vertexIndex As Integer
		Dim boneIndexes As New List(Of Integer)(4)
		Dim position As New SourceVector()
		Dim normal As New SourceVector()
		Dim texCoordU As Double
		Dim texCoordV As Double
		Dim weights As New List(Of Double)(4)

		line = ""
		Try
			aVtxVertexIndex = aStripGroup.theVtxIndexes(aVtxIndexIndex)
			If (aStripGroup.flags And SourceVtxStripGroup107.STRIPGROUP_USES_STATIC_PROP_VERTEXES) > 0 Then
				originalMeshVertexIndex = aStripGroup.theVtxVertexesForStaticProp(aVtxVertexIndex)
			Else
				originalMeshVertexIndex = aStripGroup.theVtxVertexes(aVtxVertexIndex).originalMeshVertexIndex
			End If
			'vertexIndex = originalMeshVertexIndex + bodyPartVertexIndexStart + meshVertexIndexStart
			vertexIndex = originalMeshVertexIndex + meshVertexIndexStart
			Me.theLastSourceVertexIndex = vertexIndex

			If aBodyModel.vertexListType = 0 Then
				For i As Integer = 0 To aBodyModel.theVertexesType0(vertexIndex).boneIndex.Length - 1
					Dim aWeight As Double = aBodyModel.theVertexesType0(vertexIndex).weight(i) / 255.0R
					If aWeight > 0 Then
						weights.Add(aWeight)
						boneIndexes.Add(aBodyModel.theVertexesType0(vertexIndex).boneIndex(i))
					End If
				Next
				If boneIndexes.Count = 0 Then
					boneIndexes.Add(0)
					weights.Add(1.0R)
				End If
				position.x = aBodyModel.theVertexesType0(vertexIndex).position.x
				position.y = aBodyModel.theVertexesType0(vertexIndex).position.y
				position.z = aBodyModel.theVertexesType0(vertexIndex).position.z
				normal.x = aBodyModel.theVertexesType0(vertexIndex).normal.x
				normal.y = aBodyModel.theVertexesType0(vertexIndex).normal.y
				normal.z = aBodyModel.theVertexesType0(vertexIndex).normal.z
				texCoordU = aBodyModel.theVertexesType0(vertexIndex).texCoordU
				texCoordV = aBodyModel.theVertexesType0(vertexIndex).texCoordV
			Else
				boneIndexes.Add(0)
				weights.Add(1.0R)
				position = aBodyModel.GetVertexPosition(vertexIndex)
				' Match the float node coordinates stored by the VCLOTH compiler before SMD rounding.
				If aBodyModel.theClothMesh IsNot Nothing AndAlso aBodyModel.theClothMesh.isDataReady Then
					position.x = CSng(position.x)
					position.y = CSng(position.y)
					position.z = CSng(position.z)
				End If
				normal = aBodyModel.GetVertexNormal(vertexIndex)
				aBodyModel.GetVertexTexCoord(vertexIndex, texCoordU, texCoordV)
			End If

			'Preserve UVs outside [0, 1]. Wrapping individual corners changes
			'texture interpolation across triangles and destroys texture tiling.

			line = "  "
			line += boneIndexes(0).ToString(TheApp.InternalNumberFormat)

			line += " "
			line += position.x.ToString("0.000000", TheApp.InternalNumberFormat)
			line += " "
			line += position.y.ToString("0.000000", TheApp.InternalNumberFormat)
			line += " "
			line += position.z.ToString("0.000000", TheApp.InternalNumberFormat)

			line += " "
			line += normal.x.ToString("0.000000", TheApp.InternalNumberFormat)
			line += " "
			line += normal.y.ToString("0.000000", TheApp.InternalNumberFormat)
			line += " "
			line += normal.z.ToString("0.000000", TheApp.InternalNumberFormat)

			line += " "
			line += texCoordU.ToString("0.000000", TheApp.InternalNumberFormat)
			line += " "
			line += (1 - texCoordV).ToString("0.000000", TheApp.InternalNumberFormat)

			If aBodyModel.vertexListType = 0 OrElse (aBodyModel.theClothMesh IsNot Nothing AndAlso aBodyModel.theClothMesh.isDataReady) Then
				line += " "
				line += boneIndexes.Count.ToString(TheApp.InternalNumberFormat)
				For i As Integer = 0 To boneIndexes.Count - 1
					line += " "
					line += boneIndexes(i).ToString(TheApp.InternalNumberFormat)
					line += " "
					line += weights(i).ToString("0.000000", TheApp.InternalNumberFormat)
				Next
			End If
		Catch ex As Exception
			If Me.ClothReferenceTriangles IsNot Nothing Then Throw
			line = "// " + line
		End Try

		Return line
	End Function

	'static void CalcAnimation( const CStudioHdr *pStudioHdr,	Vector *pos, Quaternion *q, 
	'	mstudioseqdesc_t &seqdesc,
	'	int sequence, int animation,
	'	float cycle, int boneMask )
	'{
	'	int					i;
	'
	'	mstudioanimdesc_t &animdesc = pStudioHdr->pAnimdesc( animation );
	'	mstudiobone_t *pbone = pStudioHdr->pBone( 0 );
	'	mstudioanim_t *panim = animdesc.pAnim( );
	'
	'	int					iFrame;
	'	float				s;
	'
	'	float fFrame = cycle * (animdesc.numframes - 1);
	'
	'	iFrame = (int)fFrame;
	'	s = (fFrame - iFrame);
	'
	'	float *pweight = seqdesc.pBoneweight( 0 );
	'
	'	for (i = 0; i < pStudioHdr->numbones(); i++, pbone++, pweight++)
	'	{
	'		if (panim && panim->bone == i)
	'		{
	'			if (*pweight > 0 && (pbone->flags & boneMask))
	'			{
	'				CalcBoneQuaternion( iFrame, s, pbone, panim, q[i] );
	'				CalcBonePosition  ( iFrame, s, pbone, panim, pos[i] );
	'			}
	'			panim = panim->pNext();
	'		}
	'		else if (*pweight > 0 && (pbone->flags & boneMask))
	'		{
	'			if (animdesc.flags & STUDIO_DELTA)
	'			{
	'				q[i].Init( 0.0f, 0.0f, 0.0f, 1.0f );
	'				pos[i].Init( 0.0f, 0.0f, 0.0f );
	'			}
	'			else
	'			{
	'				q[i] = pbone->quat;
	'				pos[i] = pbone->pos;
	'			}
	'		}
	'	}
	'}
	'======
	'FROM: SourceEngine2007_source\src_main\public\bone_setup.cpp
	'//-----------------------------------------------------------------------------
	'// Purpose: Find and decode a sub-frame of animation
	'//-----------------------------------------------------------------------------
	'
	'static void CalcAnimation( const CStudioHdr *pStudioHdr,	Vector *pos, Quaternion *q, 
	'	mstudioseqdesc_t &seqdesc,
	'	int sequence, int animation,
	'	float cycle, int boneMask )
	'{
	'#ifdef STUDIO_ENABLE_PERF_COUNTERS
	'	pStudioHdr->m_nPerfAnimationLayers++;
	'#endif
	'
	'	virtualmodel_t *pVModel = pStudioHdr->GetVirtualModel();
	'
	'	if (pVModel)
	'	{
	'		CalcVirtualAnimation( pVModel, pStudioHdr, pos, q, seqdesc, sequence, animation, cycle, boneMask );
	'		return;
	'	}
	'
	'	mstudioanimdesc_t &animdesc = pStudioHdr->pAnimdesc( animation );
	'	mstudiobone_t *pbone = pStudioHdr->pBone( 0 );
	'	const mstudiolinearbone_t *pLinearBones = pStudioHdr->pLinearBones();
	'
	'	int					i;
	'	int					iFrame;
	'	float				s;
	'
	'	float fFrame = cycle * (animdesc.numframes - 1);
	'
	'	iFrame = (int)fFrame;
	'	s = (fFrame - iFrame);
	'
	'	int iLocalFrame = iFrame;
	'	float flStall;
	'	mstudioanim_t *panim = animdesc.pAnim( &iLocalFrame, flStall );
	'
	'	float *pweight = seqdesc.pBoneweight( 0 );
	'
	'	// if the animation isn't available, look for the zero frame cache
	'	if (!panim)
	'	{
	'		// Msg("zeroframe %s\n", animdesc.pszName() );
	'		// pre initialize
	'		for (i = 0; i < pStudioHdr->numbones(); i++, pbone++, pweight++)
	'		{
	'			if (*pweight > 0 && (pStudioHdr->boneFlags(i) & boneMask))
	'			{
	'				if (animdesc.flags & STUDIO_DELTA)
	'				{
	'					q[i].Init( 0.0f, 0.0f, 0.0f, 1.0f );
	'					pos[i].Init( 0.0f, 0.0f, 0.0f );
	'				}
	'				else
	'				{
	'					q[i] = pbone->quat;
	'					pos[i] = pbone->pos;
	'				}
	'			}
	'		}
	'
	'		CalcZeroframeData( pStudioHdr, pStudioHdr->GetRenderHdr(), NULL, pStudioHdr->pBone( 0 ), animdesc, fFrame, pos, q, boneMask, 1.0 );
	'
	'		return;
	'	}
	'
	'	// BUGBUG: the sequence, the anim, and the model can have all different bone mappings.
	'	for (i = 0; i < pStudioHdr->numbones(); i++, pbone++, pweight++)
	'	{
	'		if (panim && panim->bone == i)
	'		{
	'			if (*pweight > 0 && (pStudioHdr->boneFlags(i) & boneMask))
	'			{
	'				CalcBoneQuaternion( iLocalFrame, s, pbone, pLinearBones, panim, q[i] );
	'				CalcBonePosition  ( iLocalFrame, s, pbone, pLinearBones, panim, pos[i] );
	'#ifdef STUDIO_ENABLE_PERF_COUNTERS
	'				pStudioHdr->m_nPerfAnimatedBones++;
	'				pStudioHdr->m_nPerfUsedBones++;
	'#endif
	'			}
	'			panim = panim->pNext();
	'		}
	'		else if (*pweight > 0 && (pStudioHdr->boneFlags(i) & boneMask))
	'		{
	'			if (animdesc.flags & STUDIO_DELTA)
	'			{
	'				q[i].Init( 0.0f, 0.0f, 0.0f, 1.0f );
	'				pos[i].Init( 0.0f, 0.0f, 0.0f );
	'			}
	'			else
	'			{
	'				q[i] = pbone->quat;
	'				pos[i] = pbone->pos;
	'			}
	'#ifdef STUDIO_ENABLE_PERF_COUNTERS
	'			pStudioHdr->m_nPerfUsedBones++;
	'#endif
	'		}
	'	}
	'
	'	// cross fade in previous zeroframe data
	'	if (flStall > 0.0f)
	'	{
	'		CalcZeroframeData( pStudioHdr, pStudioHdr->GetRenderHdr(), NULL, pStudioHdr->pBone( 0 ), animdesc, fFrame, pos, q, boneMask, flStall );
	'	}
	'
	'	if (animdesc.numlocalhierarchy)
	'	{
	'		matrix3x4_t *boneToWorld = g_MatrixPool.Alloc();
	'		CBoneBitList boneComputed;
	'
	'		int i;
	'		for (i = 0; i < animdesc.numlocalhierarchy; i++)
	'		{
	'			mstudiolocalhierarchy_t *pHierarchy = animdesc.pHierarchy( i );
	'
	'			if ( !pHierarchy )
	'				break;
	'
	'			if (pStudioHdr->boneFlags(pHierarchy->iBone) & boneMask)
	'			{
	'				if (pStudioHdr->boneFlags(pHierarchy->iNewParent) & boneMask)
	'				{
	'					CalcLocalHierarchyAnimation( pStudioHdr, boneToWorld, boneComputed, pos, q, pbone, pHierarchy, pHierarchy->iBone, pHierarchy->iNewParent, cycle, iFrame, s, boneMask );
	'				}
	'			}
	'		}
	'
	'		g_MatrixPool.Free( boneToWorld );
	'	}
	'
	'}
	Private Sub AdjustPositionAndRotationByPiecewiseMovement(ByVal frameIndex As Integer, ByVal boneIndex As Integer, ByVal movements As List(Of SourceMdlMovement), ByVal iPosition As SourceVector, ByVal iRotation As SourceVector, ByRef oPosition As SourceVector, ByRef oRotation As SourceVector)
		oPosition.x = iPosition.x
		oPosition.y = iPosition.y
		oPosition.z = iPosition.z
		oRotation.x = iRotation.x
		oRotation.y = iRotation.y
		oRotation.z = iRotation.z

		Dim aBone As SourceMdlBone2531 = Me.theMdlFileData.theBones(boneIndex)
		If aBone.parentBoneIndex <> -1 OrElse movements Is Nothing OrElse movements.Count = 0 OrElse frameIndex <= 0 Then
			Return
		End If

		Dim previousFrameIndex As Integer = 0
		Dim vecPos As New SourceVector()
		Dim yawRadians As Double = 0.0

		For Each aMovement As SourceMdlMovement In movements
			If aMovement.endframeIndex <= previousFrameIndex Then
				Continue For
			End If
			If frameIndex <= aMovement.endframeIndex Then
				Dim f As Double = CDbl(frameIndex - previousFrameIndex) / CDbl(aMovement.endframeIndex - previousFrameIndex)
				Dim d As Double = aMovement.v0 * f + 0.5 * (aMovement.v1 - aMovement.v0) * f * f
				vecPos.x += d * aMovement.vector.x
				vecPos.y += d * aMovement.vector.y
				vecPos.z += d * aMovement.vector.z
				yawRadians = yawRadians * (1.0 - f) + MathModule.DegreesToRadians(aMovement.angle) * f
				Exit For
			Else
				previousFrameIndex = aMovement.endframeIndex
				vecPos.x = aMovement.position.x
				vecPos.y = aMovement.position.y
				vecPos.z = aMovement.position.z
				yawRadians = MathModule.DegreesToRadians(aMovement.angle)
			End If
		Next

		If yawRadians <> 0.0 Then
			Dim cosYaw As Double = Math.Cos(yawRadians)
			Dim sinYaw As Double = Math.Sin(yawRadians)
			Dim rx As Double = iPosition.x * cosYaw - iPosition.y * sinYaw
			Dim ry As Double = iPosition.x * sinYaw + iPosition.y * cosYaw
			oPosition.x = rx + vecPos.x
			oPosition.y = ry + vecPos.y
			oPosition.z = iPosition.z + vecPos.z
			oRotation.z = iRotation.z + yawRadians
		Else
			oPosition.x = iPosition.x + vecPos.x
			oPosition.y = iPosition.y + vecPos.y
			oPosition.z = iPosition.z + vecPos.z
		End If
	End Sub

	Private Sub CalcAnimation(ByVal aSequenceDesc As SourceMdlSequenceDesc2531, ByVal anAnimationDesc As SourceMdlAnimationDesc2531, ByVal frameIndex As Integer)
		Dim s As Double
		Dim aBone As SourceMdlBone2531
		Dim anAnimation As SourceMdlAnimation2531
		Dim rot As SourceVector
		Dim pos As SourceVector
		Dim aFrameLine As AnimationFrameLine

		s = 0

		Dim worldRotations As New Dictionary(Of Integer, Double(,))()
		Dim identityMatrix(3, 3) As Double
		identityMatrix(0, 0) = 1.0 : identityMatrix(1, 1) = 1.0 : identityMatrix(2, 2) = 1.0
		worldRotations(-1) = identityMatrix

		For boneIndex As Integer = 0 To Me.theMdlFileData.theBones.Count - 1
			aBone = Me.theMdlFileData.theBones(boneIndex)
			anAnimation = anAnimationDesc.theAnimations(boneIndex)

			If anAnimation IsNot Nothing Then
				If Me.theAnimationFrameLines.ContainsKey(boneIndex) Then
					aFrameLine = Me.theAnimationFrameLines(boneIndex)
				Else
					aFrameLine = New AnimationFrameLine()
					Me.theAnimationFrameLines.Add(boneIndex, aFrameLine)
				End If

				aFrameLine.rotationQuat = New SourceQuaternion()
				rot = CalcBoneRotation(frameIndex, s, aBone, anAnimation, aFrameLine.rotationQuat)
				aFrameLine.rotation = New SourceVector()

				Dim parentWorldMatrix As Double(,) = identityMatrix
				If worldRotations.ContainsKey(aBone.parentBoneIndex) Then
					parentWorldMatrix = worldRotations(aBone.parentBoneIndex)
				End If

				If (aBone.flags And 2) <> 0 Then
					' Model-space rotation bone: the game builds its world rotation
					' as entity transform * stored rotation, skipping the parent
					' chain, so the stored rotation is in model space (R_mdl).
					' To write clean local Euler angles to SMD (which Blender expects):
					' R_local = inv(R_parent_world) * R_mdl
					Dim R_mdl As Double(,) = MathModule.EulerAnglesToMatrix2531(rot)
					Dim invParentWorld As Double(,) = MathModule.Matrix3x3Transpose(parentWorldMatrix)
					Dim R_local As Double(,) = MathModule.Matrix3x3Multiply(invParentWorld, R_mdl)
					Dim rotLocal As SourceVector = MathModule.MatrixToEulerAngles2531(R_local)

					aFrameLine.rotation.x = rotLocal.x
					aFrameLine.rotation.y = rotLocal.y
					aFrameLine.rotation.z = rotLocal.z
					aFrameLine.rotation.debug_text = rot.debug_text

					' Children of this bone inherit R_mdl as their parent world rotation
					worldRotations(boneIndex) = R_mdl
				Else
					aFrameLine.rotation.x = rot.x
					aFrameLine.rotation.y = rot.y
					aFrameLine.rotation.z = rot.z
					aFrameLine.rotation.debug_text = rot.debug_text

					' A root bone's world rotation is its own rotation (the entity
					' transform is identity in model space), so a model-space bone
					' below a rotated root must undo that rotation too.
					Dim R_local As Double(,) = MathModule.EulerAnglesToMatrix2531(rot)
					worldRotations(boneIndex) = MathModule.Matrix3x3Multiply(parentWorldMatrix, R_local)
				End If

				pos = Me.CalcBonePosition(frameIndex, s, aBone, anAnimation)
				aFrameLine.position = New SourceVector()
				aFrameLine.position.x = pos.x
				aFrameLine.position.y = pos.y
				aFrameLine.position.z = pos.z
				aFrameLine.position.debug_text = pos.debug_text
			End If
		Next
	End Sub

	'FROM: SourceEngine2007_source\public\bone_setup.cpp
	'//-----------------------------------------------------------------------------
	'// Purpose: return a sub frame rotation for a single bone
	'//-----------------------------------------------------------------------------
	'void CalcBoneQuaternion( int frame, float s, 
	'						const Quaternion &baseQuat, const RadianEuler &baseRot, const Vector &baseRotScale, 
	'						int iBaseFlags, const Quaternion &baseAlignment, 
	'						const mstudioanim_t *panim, Quaternion &q )
	'{
	'	if ( panim->flags & STUDIO_ANIM_RAWROT )
	'	{
	'		q = *(panim->pQuat48());
	'		Assert( q.IsValid() );
	'		return;
	'	} 

	'	if ( panim->flags & STUDIO_ANIM_RAWROT2 )
	'	{
	'		q = *(panim->pQuat64());
	'		Assert( q.IsValid() );
	'		return;
	'	}

	'	if ( !(panim->flags & STUDIO_ANIM_ANIMROT) )
	'	{
	'		if (panim->flags & STUDIO_ANIM_DELTA)
	'		{
	'			q.Init( 0.0f, 0.0f, 0.0f, 1.0f );
	'		}
	'		else
	'		{
	'			q = baseQuat;
	'		}
	'		return;
	'	}

	'	mstudioanim_valueptr_t *pValuesPtr = panim->pRotV();

	'	if (s > 0.001f)
	'	{
	'		QuaternionAligned	q1, q2;
	'		RadianEuler			angle1, angle2;

	'		ExtractAnimValue( frame, pValuesPtr->pAnimvalue( 0 ), baseRotScale.x, angle1.x, angle2.x );
	'		ExtractAnimValue( frame, pValuesPtr->pAnimvalue( 1 ), baseRotScale.y, angle1.y, angle2.y );
	'		ExtractAnimValue( frame, pValuesPtr->pAnimvalue( 2 ), baseRotScale.z, angle1.z, angle2.z );

	'		if (!(panim->flags & STUDIO_ANIM_DELTA))
	'		{
	'			angle1.x = angle1.x + baseRot.x;
	'			angle1.y = angle1.y + baseRot.y;
	'			angle1.z = angle1.z + baseRot.z;
	'			angle2.x = angle2.x + baseRot.x;
	'			angle2.y = angle2.y + baseRot.y;
	'			angle2.z = angle2.z + baseRot.z;
	'		}

	'		Assert( angle1.IsValid() && angle2.IsValid() );
	'		if (angle1.x != angle2.x || angle1.y != angle2.y || angle1.z != angle2.z)
	'		{
	'			AngleQuaternion( angle1, q1 );
	'			AngleQuaternion( angle2, q2 );

	'	#ifdef _X360
	'			fltx4 q1simd, q2simd, qsimd;
	'			q1simd = LoadAlignedSIMD( q1 );
	'			q2simd = LoadAlignedSIMD( q2 );
	'			qsimd = QuaternionBlendSIMD( q1simd, q2simd, s );
	'			StoreUnalignedSIMD( q.Base(), qsimd );
	'	#else
	'			QuaternionBlend( q1, q2, s, q );
	'#End If
	'		}
	'		else
	'		{
	'			AngleQuaternion( angle1, q );
	'		}
	'	}
	'	else
	'	{
	'		RadianEuler			angle;

	'		ExtractAnimValue( frame, pValuesPtr->pAnimvalue( 0 ), baseRotScale.x, angle.x );
	'		ExtractAnimValue( frame, pValuesPtr->pAnimvalue( 1 ), baseRotScale.y, angle.y );
	'		ExtractAnimValue( frame, pValuesPtr->pAnimvalue( 2 ), baseRotScale.z, angle.z );

	'		if (!(panim->flags & STUDIO_ANIM_DELTA))
	'		{
	'			angle.x = angle.x + baseRot.x;
	'			angle.y = angle.y + baseRot.y;
	'			angle.z = angle.z + baseRot.z;
	'		}

	'		Assert( angle.IsValid() );
	'		AngleQuaternion( angle, q );
	'	}

	'	Assert( q.IsValid() );

	'	// align to unified bone
	'	if (!(panim->flags & STUDIO_ANIM_DELTA) && (iBaseFlags & BONE_FIXED_ALIGNMENT))
	'	{
	'		QuaternionAlign( baseAlignment, q, q );
	'	}
	'}
	'
	'inline void CalcBoneQuaternion( int frame, float s, 
	'						const mstudiobone_t *pBone,
	'						const mstudiolinearbone_t *pLinearBones,
	'						const mstudioanim_t *panim, Quaternion &q )
	'{
	'	if (pLinearBones)
	'	{
	'		CalcBoneQuaternion( frame, s, pLinearBones->quat(panim->bone), pLinearBones->rot(panim->bone), pLinearBones->rotscale(panim->bone), pLinearBones->flags(panim->bone), pLinearBones->qalignment(panim->bone), panim, q );
	'	}
	'	else
	'	{
	'		CalcBoneQuaternion( frame, s, pBone->quat, pBone->rot, pBone->rotscale, pBone->flags, pBone->qAlignment, panim, q );
	'	}
	'}
	'Private Function CalcBoneQuaternion(ByVal frameIndex As Integer, ByVal s As Double, ByVal aBone As SourceMdlBone, ByVal anAnimation As SourceMdlAnimation) As SourceQuaternion
	'	Dim rot As New SourceQuaternion()
	'	Dim angleVector As New SourceVector()

	'	If (anAnimation.flags And SourceMdlAnimation.STUDIO_ANIM_RAWROT) > 0 Then
	'		rot.x = anAnimation.theRot48.x
	'		rot.y = anAnimation.theRot48.y
	'		rot.z = anAnimation.theRot48.z
	'		rot.w = anAnimation.theRot48.w
	'		Return rot
	'	ElseIf (anAnimation.flags And SourceMdlAnimation.STUDIO_ANIM_RAWROT2) > 0 Then
	'		rot.x = anAnimation.theRot64.x
	'		rot.y = anAnimation.theRot64.y
	'		rot.z = anAnimation.theRot64.z
	'		rot.w = anAnimation.theRot64.w
	'		Return rot
	'	End If

	'	If (anAnimation.flags And SourceMdlAnimation.STUDIO_ANIM_ANIMROT) = 0 Then
	'		If (anAnimation.flags And SourceMdlAnimation.STUDIO_ANIM_DELTA) > 0 Then
	'			rot.x = 0
	'			rot.y = 0
	'			rot.z = 0
	'			rot.w = 1
	'		Else
	'			rot.x = aBone.quat.x
	'			rot.y = aBone.quat.y
	'			rot.z = aBone.quat.z
	'			rot.w = aBone.quat.w
	'		End If
	'		Return rot
	'	End If

	'	Dim rotV As SourceMdlAnimationValuePointer

	'	rotV = anAnimation.theRotV

	'	If rotV.animValueOffset(0) <= 0 Then
	'		angleVector.x = 0
	'	Else
	'		angleVector.x = Me.ExtractAnimValue(frameIndex, rotV.theAnimValues(0), aBone.rotationScaleX)
	'	End If
	'	If rotV.animValueOffset(1) <= 0 Then
	'		angleVector.y = 0
	'	Else
	'		angleVector.y = Me.ExtractAnimValue(frameIndex, rotV.theAnimValues(1), aBone.rotationScaleY)
	'	End If
	'	If rotV.animValueOffset(2) <= 0 Then
	'		angleVector.z = 0
	'	Else
	'		angleVector.z = Me.ExtractAnimValue(frameIndex, rotV.theAnimValues(2), aBone.rotationScaleZ)
	'	End If

	'	If (anAnimation.flags And SourceMdlAnimation.STUDIO_ANIM_DELTA) = 0 Then
	'		angleVector.x += aBone.quat.x
	'		angleVector.y += aBone.quat.y
	'		angleVector.z += aBone.quat.z
	'	End If

	'	rot = MathModule.AngleQuaternion(angleVector)

	'	'	if (!(panim->flags & STUDIO_ANIM_DELTA) && (iBaseFlags & BONE_FIXED_ALIGNMENT))
	'	'	{
	'	'		QuaternionAlign( baseAlignment, q, q );
	'	'	}

	'	Return rot
	'End Function
	'Private Function CalcBoneRotation(ByVal frameIndex As Integer, ByVal s As Double, ByVal aBone As SourceMdlBone2531, ByVal anAnimation As SourceMdlAnimation2531, ByRef rotationQuat As SourceQuaternion) As SourceVector
	'	'Dim rot As New SourceQuaternion()
	'	Dim angleVector As New SourceVector()

	'	If anAnimation.theOffsets(3) <= 0 Then
	'		angleVector.x = aBone.rotation.x
	'	Else
	'		angleVector.x = Me.ExtractAnimValue(frameIndex, anAnimation.theRotationAnimationXValues, aBone.rotationScale.x, aBone.rotation.x)
	'	End If
	'	If anAnimation.theOffsets(4) <= 0 Then
	'		angleVector.y = aBone.rotation.y
	'	Else
	'		angleVector.y = Me.ExtractAnimValue(frameIndex, anAnimation.theRotationAnimationYValues, aBone.rotationScale.y, aBone.rotation.y)
	'	End If
	'	If anAnimation.theOffsets(5) <= 0 Then
	'		angleVector.z = aBone.rotation.z
	'	Else
	'		angleVector.z = Me.ExtractAnimValue(frameIndex, anAnimation.theRotationAnimationZValues, aBone.rotationScale.z, aBone.rotation.z)
	'	End If

	'	angleVector.debug_text = "anim"

	'	rotationQuat = MathModule.EulerAnglesToQuaternion(angleVector)
	'	Return angleVector
	'End Function
	Private Function CalcBoneRotation(ByVal frameIndex As Integer, ByVal s As Double, ByVal aBone As SourceMdlBone2531, ByVal anAnimation As SourceMdlAnimation2531, ByRef rotationQuat As SourceQuaternion) As SourceVector
		Dim rot As New SourceQuaternion()
		Dim angleVector As New SourceVector()

		If aBone.proceduralRuleType = SourceMdlBone2531.STUDIO_PROC_AXISINTERP Then
			angleVector.x = 0
			angleVector.y = 0
			angleVector.z = 0

			angleVector.debug_text = "anim"
		Else
			If anAnimation.theOffsets(3) <= 0 OrElse aBone.proceduralRuleType = SourceMdlBone2531.STUDIO_PROC_QUATINTERP Then
				rot.x = aBone.rotation.x
			Else
				'rot.x = Me.ExtractAnimValue(frameIndex, anAnimation.theRotationAnimationXValues, aBone.rotationScale.x, aBone.rotation.x)
				rot.x = Me.ExtractAnimValue(frameIndex, anAnimation.theRotationAnimationXValues, aBone.rotationScale.x, 0)
			End If
			If anAnimation.theOffsets(4) <= 0 OrElse aBone.proceduralRuleType = SourceMdlBone2531.STUDIO_PROC_QUATINTERP Then
				rot.y = aBone.rotation.y
			Else
				'rot.y = Me.ExtractAnimValue(frameIndex, anAnimation.theRotationAnimationYValues, aBone.rotationScale.y, aBone.rotation.y)
				rot.y = Me.ExtractAnimValue(frameIndex, anAnimation.theRotationAnimationYValues, aBone.rotationScale.y, 0)
			End If
			If anAnimation.theOffsets(5) <= 0 OrElse aBone.proceduralRuleType = SourceMdlBone2531.STUDIO_PROC_QUATINTERP Then
				rot.z = aBone.rotation.z
			Else
				'rot.z = Me.ExtractAnimValue(frameIndex, anAnimation.theRotationAnimationZValues, aBone.rotationScale.z, aBone.rotation.z)
				rot.z = Me.ExtractAnimValue(frameIndex, anAnimation.theRotationAnimationZValues, aBone.rotationScale.z, 0)
			End If
			If anAnimation.theOffsets(6) <= 0 OrElse aBone.proceduralRuleType = SourceMdlBone2531.STUDIO_PROC_QUATINTERP Then
				rot.w = aBone.rotation.w
			Else
				'rot.w = Me.ExtractAnimValue(frameIndex, anAnimation.theRotationAnimationWValues, aBone.rotationScale.w, aBone.rotation.w)
				rot.w = Me.ExtractAnimValue(frameIndex, anAnimation.theRotationAnimationWValues, aBone.rotationScale.w, 0)
			End If

			angleVector = MathModule.ToEulerAngles2531(rot)
			angleVector.debug_text = "anim"
		End If

		rotationQuat = rot
		Return angleVector
	End Function

	'FROM: SourceEngine2007_source\public\bone_setup.cpp
	'//-----------------------------------------------------------------------------
	'// Purpose: return a sub frame position for a single bone
	'//-----------------------------------------------------------------------------
	'void CalcBonePosition(	int frame, float s,
	'						const Vector &basePos, const Vector &baseBoneScale, 
	'						const mstudioanim_t *panim, Vector &pos	)
	'{
	'	if (panim->flags & STUDIO_ANIM_RAWPOS)
	'	{
	'		pos = *(panim->pPos());
	'		Assert( pos.IsValid() );

	'		return;
	'	}
	'	else if (!(panim->flags & STUDIO_ANIM_ANIMPOS))
	'	{
	'		if (panim->flags & STUDIO_ANIM_DELTA)
	'		{
	'			pos.Init( 0.0f, 0.0f, 0.0f );
	'		}
	'		else
	'		{
	'			pos = basePos;
	'		}
	'		return;
	'	}

	'	mstudioanim_valueptr_t *pPosV = panim->pPosV();
	'	int					j;

	'	if (s > 0.001f)
	'	{
	'		float v1, v2;
	'		for (j = 0; j < 3; j++)
	'		{
	'			ExtractAnimValue( frame, pPosV->pAnimvalue( j ), baseBoneScale[j], v1, v2 );
	'			//ZM: This is really setting pos.x when j = 0, pos.y when j = 1, and pos.z when j = 2.
	'			pos[j] = v1 * (1.0 - s) + v2 * s;
	'		}
	'	}
	'	else
	'	{
	'		for (j = 0; j < 3; j++)
	'		{
	'			//ZM: This is really setting pos.x when j = 0, pos.y when j = 1, and pos.z when j = 2.
	'			ExtractAnimValue( frame, pPosV->pAnimvalue( j ), baseBoneScale[j], pos[j] );
	'		}
	'	}

	'	if (!(panim->flags & STUDIO_ANIM_DELTA))
	'	{
	'		pos.x = pos.x + basePos.x;
	'		pos.y = pos.y + basePos.y;
	'		pos.z = pos.z + basePos.z;
	'	}

	'	Assert( pos.IsValid() );
	'}
	Private Function CalcBonePosition(ByVal frameIndex As Integer, ByVal s As Double, ByVal aBone As SourceMdlBone2531, ByVal anAnimation As SourceMdlAnimation2531) As SourceVector
		Dim pos As New SourceVector()

		If anAnimation.theOffsets(0) <= 0 Then
			'pos.x = 0
			pos.x = aBone.position.x
		Else
			pos.x = Me.ExtractAnimValue(frameIndex, anAnimation.thePositionAnimationXValues, aBone.positionScale.x, aBone.position.x)
		End If

		If anAnimation.theOffsets(1) <= 0 Then
			'pos.y = 0
			pos.y = aBone.position.y
		Else
			pos.y = Me.ExtractAnimValue(frameIndex, anAnimation.thePositionAnimationYValues, aBone.positionScale.y, aBone.position.y)
		End If

		If anAnimation.theOffsets(2) <= 0 Then
			'pos.z = 0
			pos.z = aBone.position.z
		Else
			pos.z = Me.ExtractAnimValue(frameIndex, anAnimation.thePositionAnimationZValues, aBone.positionScale.z, aBone.position.z)
		End If

		pos.debug_text = "anim"

		Return pos
	End Function

	'FROM: SourceEngine2007_source\public\bone_setup.cpp
	'void ExtractAnimValue( int frame, mstudioanimvalue_t *panimvalue, float scale, float &v1 )
	'{
	'	if ( !panimvalue )
	'	{
	'		v1 = 0;
	'		return;
	'	}

	'	int k = frame;

	'	while (panimvalue->num.total <= k)
	'	{
	'		k -= panimvalue->num.total;
	'		panimvalue += panimvalue->num.valid + 1;
	'		if ( panimvalue->num.total == 0 )
	'		{
	'			Assert( 0 ); // running off the end of the animation stream is bad
	'			v1 = 0;
	'			return;
	'		}
	'	}
	'	if (panimvalue->num.valid > k)
	'	{
	'		v1 = panimvalue[k+1].value * scale;
	'	}
	'	else
	'	{
	'		// get last valid data block
	'		v1 = panimvalue[panimvalue->num.valid].value * scale;
	'	}
	'}
	Public Function ExtractAnimValue(ByVal frameIndex As Integer, ByVal animValues As List(Of SourceMdlAnimationValue2531), ByVal scale As Double, ByVal adjustment As Double) As Double
		Dim v1 As Double
		' k is frameCountRemainingToBeChecked
		Dim k As Integer
		Dim animValueIndex As Integer

		Try
			k = frameIndex
			animValueIndex = 0
			While animValues(animValueIndex).total <= k
				k -= animValues(animValueIndex).total
				animValueIndex += animValues(animValueIndex).valid + 1
				If animValueIndex >= animValues.Count OrElse animValues(animValueIndex).total = 0 Then
					'NOTE: Bad if it reaches here. This means maybe a newer format of the anim data was used for the model.
					v1 = 0
					Return v1
				End If
			End While

			If animValues(animValueIndex).valid > k Then
				'NOTE: The animValues index needs to be offset from current animValues index to match the C++ code above in comment.
				' value[n] = ( sequence[i].panim[q]->pos[j][n][k] - bonetable[j].pos[k] ) / bonetable[j].posscale[k]; 
				'	v = ( sequence[i].panim[q]->rot[j][n][k-3] - bonetable[j].rot[k-3] ); 
				'	if (v >= Q_PI)
				'		v -= Q_PI * 2;
				'	if (v < -Q_PI)
				'		v += Q_PI * 2;
				'	value[n] = v / bonetable[j].rotscale[k-3]; 
				v1 = animValues(animValueIndex + k + 1).value * scale + adjustment
			Else
				'NOTE: The animValues index needs to be offset from current animValues index to match the C++ code above in comment.
				v1 = animValues(animValueIndex + animValues(animValueIndex).valid).value * scale + adjustment
			End If
		Catch ex As Exception
			Dim debug As Integer = 4242
		End Try

		Return v1
	End Function

	Private Function TransformPhyVertex(ByVal aBone As SourceMdlBone2531, ByVal vertex As SourceVector, ByVal aSourcePhysCollisionModel As SourcePhyPhysCollisionModel) As SourceVector
		'Private Function TransformPhyVertex(ByVal aBone As SourceMdlBone2531, ByVal vertex As SourceVector) As SourceVector
		Dim aVectorTransformed As New SourceVector
		Dim aVector As New SourceVector()

		'If Me.thePhyFileData.theSourcePhyIsCollisionModel Then
		'	aVectorTransformed.x = 1 / 0.0254 * vertex.z
		'	aVectorTransformed.y = 1 / 0.0254 * -vertex.x
		'	aVectorTransformed.z = 1 / 0.0254 * -vertex.y
		'Else
		'	aVector.x = 1 / 0.0254 * vertex.x
		'	aVector.y = 1 / 0.0254 * vertex.z
		'	aVector.z = 1 / 0.0254 * -vertex.y
		'	aVectorTransformed = MathModule.VectorITransform(aVector, aBone.poseToBoneColumn0, aBone.poseToBoneColumn1, aBone.poseToBoneColumn2, aBone.poseToBoneColumn3)
		'End If
		'------
		aVector.x = 1 / 0.0254 * vertex.x
		aVector.y = 1 / 0.0254 * vertex.z
		aVector.z = 1 / 0.0254 * -vertex.y
		If aSourcePhysCollisionModel IsNot Nothing Then
			' Experimental v2531 support: explicit PHY reference pose takes precedence
			' over the MDL bind, which can differ from the collision authoring pose.
			If aSourcePhysCollisionModel.theOriginIsValid OrElse aSourcePhysCollisionModel.theAnglesAreValid Then
				If Not aSourcePhysCollisionModel.theOriginIsValid OrElse Not aSourcePhysCollisionModel.theAnglesAreValid Then Throw New InvalidDataException("Incomplete PHY solid origin/angles reference pose.")
				Dim c0 As New SourceVector(), c1 As New SourceVector(), c2 As New SourceVector(), c3 As New SourceVector()
				Dim angles As SourceVector = aSourcePhysCollisionModel.theAngles
				MathModule.AngleMatrix(MathModule.DegreesToRadians(angles.x), MathModule.DegreesToRadians(angles.y), MathModule.DegreesToRadians(angles.z), c0, c1, c2, c3)
				c3 = aSourcePhysCollisionModel.theOrigin
				Return MathModule.VectorTransform(aVector, c0, c1, c2, c3)
			End If
			' ResolvePhysicsBoneIndex already selected the named bone.
			If Not String.Equals(aBone.theName, aSourcePhysCollisionModel.theName, StringComparison.OrdinalIgnoreCase) Then
				aVectorTransformed.x = 1 / 0.0254 * vertex.z
				aVectorTransformed.y = 1 / 0.0254 * -vertex.x
				aVectorTransformed.z = 1 / 0.0254 * -vertex.y
				Return aVectorTransformed
			End If
		End If
		aVectorTransformed = MathModule.VectorITransform(aVector, aBone.poseToBoneColumn0, aBone.poseToBoneColumn1, aBone.poseToBoneColumn2, aBone.poseToBoneColumn3)

		Return aVectorTransformed
	End Function

#End Region

#Region "Data"

	Private theOutputFileStreamWriter As StreamWriter
	Private theMdlFileData As SourceMdlFileData2531
	Private thePhyFileData As SourcePhyFileData

	Private theAnimationFrameLines As SortedList(Of Integer, AnimationFrameLine)

#End Region


End Class
