Imports System.IO

Public Class SourceModel2531
	Inherits SourceModel10

#Region "Creation and Destruction"

	Public Sub New(ByVal mdlPathFileName As String, ByVal mdlVersion As Integer)
		MyBase.New(mdlPathFileName, mdlVersion)
	End Sub

#End Region

#Region "Properties"

	Public Overrides ReadOnly Property SequenceGroupMdlFilesAreUsed As Boolean
		Get
			Return False
		End Get
	End Property

	Public Overrides ReadOnly Property TextureMdlFileIsUsed As Boolean
		Get
			Return False
		End Get
	End Property

	Public Overrides ReadOnly Property PhyFileIsUsed As Boolean
		Get
			Return Not String.IsNullOrEmpty(Me.thePhyPathFileName) AndAlso File.Exists(Me.thePhyPathFileName)
		End Get
	End Property

	Public Overrides ReadOnly Property VtxFileIsUsed As Boolean
		Get
			Return Not String.IsNullOrEmpty(Me.theVtxPathFileName) AndAlso File.Exists(Me.theVtxPathFileName)
		End Get
	End Property

	Public Overrides ReadOnly Property HasTextureData As Boolean
		Get
			Return Not Me.theMdlFileDataGeneric.theMdlFileOnlyHasAnimations AndAlso Me.theMdlFileData.theTextures IsNot Nothing AndAlso Me.theMdlFileData.theTextures.Count > 0
		End Get
	End Property

	Public Overrides ReadOnly Property HasMeshData As Boolean
		Get
			'TODO: [HasMeshData] Should check more than theBones.
			If Not Me.theMdlFileDataGeneric.theMdlFileOnlyHasAnimations _
					 AndAlso Me.theMdlFileData.theBones IsNot Nothing _
					 AndAlso Me.theMdlFileData.theBones.Count > 0 _
					 AndAlso Me.theVtxFileData IsNot Nothing Then
				Return True
			Else
				Return False
			End If
		End Get
	End Property

	Public Overrides ReadOnly Property HasLodMeshData As Boolean
		Get
			If Not Me.theMdlFileData.theMdlFileOnlyHasAnimations _
					 AndAlso Me.theMdlFileData.theBones IsNot Nothing _
					 AndAlso Me.theMdlFileData.theBones.Count > 0 _
					 AndAlso Me.theVtxFileData IsNot Nothing _
					 AndAlso Me.theVtxFileData.lodCount > 0 Then
				Return True
			Else
				Return False
			End If
		End Get
	End Property

	Public Overrides ReadOnly Property HasProceduralBonesData As Boolean
		Get
			Return Me.theMdlFileData IsNot Nothing _
			 AndAlso Me.theMdlFileData.theProceduralBonesCommandIsUsed _
			 AndAlso Me.theMdlFileData.theBones IsNot Nothing
		End Get
	End Property

	Public Overrides ReadOnly Property HasPhysicsMeshData As Boolean
		Get
			If Me.thePhyFileDataGeneric IsNot Nothing _
			 AndAlso Me.thePhyFileDataGeneric.theSourcePhyCollisionDatas IsNot Nothing _
			 AndAlso Not Me.theMdlFileData.theMdlFileOnlyHasAnimations _
			 AndAlso Me.theMdlFileData.theBones IsNot Nothing _
			 AndAlso Me.theMdlFileData.theBones.Count > 0 Then
				Return True
			Else
				Return False
			End If
		End Get
	End Property

	Public Overrides ReadOnly Property HasBoneAnimationData As Boolean
		Get
			If Me.theMdlFileData.theSequences IsNot Nothing _
			 AndAlso Me.theMdlFileData.theSequences.Count > 0 _
			 AndAlso Me.theMdlFileData.theAnimationDescs IsNot Nothing _
			 AndAlso Me.theMdlFileData.theAnimationDescs.Count > 0 Then
				Return True
			Else
				Return False
			End If
		End Get
	End Property

	Public Overrides ReadOnly Property HasVertexAnimationData As Boolean
		Get
			If Not Me.theMdlFileData.theMdlFileOnlyHasAnimations _
			 AndAlso Me.theMdlFileData.theFlexDescs IsNot Nothing _
			 AndAlso Me.theMdlFileData.theFlexDescs.Count > 0 Then
				Return True
			Else
				Return False
			End If
		End Get
	End Property

	Public Overrides ReadOnly Property HasTextureFileData As Boolean
		Get
			Return False
		End Get
	End Property

#End Region

#Region "Methods"

	Public Overrides Function CheckForRequiredFiles() As FilesFoundFlags
		Dim status As AppEnums.FilesFoundFlags = FilesFoundFlags.AllFilesFound

		If Not Me.theMdlFileDataGeneric.theMdlFileOnlyHasAnimations Then
			Me.thePhyPathFileName = Path.ChangeExtension(Me.theMdlPathFileName, ".phy")

			Me.theVtxPathFileName = Path.ChangeExtension(Me.theMdlPathFileName, ".dx80.vtx")
			If Not File.Exists(Me.theVtxPathFileName) Then
				Me.theVtxPathFileName = Path.ChangeExtension(Me.theMdlPathFileName, ".dx7_2bone.vtx")
				If Not File.Exists(Me.theVtxPathFileName) Then
					Me.theVtxPathFileName = Path.ChangeExtension(Me.theMdlPathFileName, ".vtx")
					If Not File.Exists(Me.theVtxPathFileName) Then
						status = FilesFoundFlags.ErrorRequiredVtxFileNotFound
					End If
				End If
			End If
		End If

		Return status
	End Function

	Public Overrides Function ReadPhyFile() As AppEnums.StatusMessage
		Dim status As AppEnums.StatusMessage = StatusMessage.Success

		'If String.IsNullOrEmpty(Me.thePhyPathFileName) Then
		'	status = Me.CheckForRequiredFiles()
		'End If

		If status = StatusMessage.Success Then
			Try
				Me.ReadFile(Me.thePhyPathFileName, AddressOf Me.ReadPhyFile_Internal)
				If Me.thePhyFileDataGeneric.checksum <> Me.theMdlFileData.checksum Then
					'status = StatusMessage.WarningPhyChecksumDoesNotMatchMdl
					Me.NotifySourceModelProgress(ProgressOptions.WarningPhyFileChecksumDoesNotMatchMdlFileChecksum, "")
				End If
			Catch ex As Exception
				status = StatusMessage.Error
			End Try
		End If

		Return status
	End Function

	' Keep the temporary name short and on the same volume for atomic replacement.
	Private Shared Function OpenStagingFile(destination As String, ByRef stagingPath As String) As FileStream
		Dim candidate As String = Path.Combine(Path.GetDirectoryName(destination), Path.GetRandomFileName())
		Dim stream As New FileStream(candidate, FileMode.CreateNew, FileAccess.Write, FileShare.None)
		' Only mark the file for cleanup after we have created it ourselves.
		stagingPath = candidate
		Return stream
	End Function

	Public Overrides Function WriteQcFile(ByVal qcPathFileName As String) As AppEnums.StatusMessage
		Dim status As AppEnums.StatusMessage = StatusMessage.Success
		Dim stagingPath As String = Nothing
		Dim previousWriter As StreamWriter = Me.theOutputFileTextWriter
		Me.theQcPathFileName = qcPathFileName
		Me.NotifySourceModelProgress(ProgressOptions.WritingFileStarted, qcPathFileName)
		Try
			Using stream As FileStream = OpenStagingFile(qcPathFileName, stagingPath), writer As New StreamWriter(stream)
				Me.theOutputFileTextWriter = writer
				Me.WriteQcFile()
			End Using
			If File.Exists(qcPathFileName) Then
				File.Replace(stagingPath, qcPathFileName, Nothing)
			Else
				File.Move(stagingPath, qcPathFileName)
			End If
			Me.NotifySourceModelProgress(ProgressOptions.WritingFileFinished, qcPathFileName)
		Catch ex As Exception
			status = StatusMessage.Error
			Me.NotifySourceModelProgress(ProgressOptions.WritingFileFailed, qcPathFileName + ": " + ex.Message)
		Finally
			Me.theOutputFileTextWriter = previousWriter
			Try
				If File.Exists(stagingPath) Then File.Delete(stagingPath)
			Catch cleanupError As Exception
				System.Diagnostics.Debug.WriteLine("QC staging cleanup failed: " + cleanupError.Message)
			End Try
		End Try
		Return status
	End Function

	Public Overrides Function WritePhysicsMeshSmdFile(ByVal modelOutputPath As String) As AppEnums.StatusMessage
		Dim status As AppEnums.StatusMessage = StatusMessage.Success

		Dim physicsMeshPathFileName As String
		'Me.thePhysicsMeshSmdFileName = SourceFileNamesModule.CreatePhysicsSmdFileName(Me.thePhysicsMeshSmdFileName, Me.theName)
		'physicsMeshPathFileName = Path.Combine(modelOutputPath, Me.thePhysicsMeshSmdFileName)
		Me.thePhyFileDataGeneric.thePhysicsMeshSmdFileName = SourceFileNamesModule.CreatePhysicsSmdFileName(Me.thePhyFileDataGeneric.thePhysicsMeshSmdFileName, Me.theName)
		physicsMeshPathFileName = Path.Combine(modelOutputPath, Me.thePhyFileDataGeneric.thePhysicsMeshSmdFileName)
		Me.NotifySourceModelProgress(ProgressOptions.WritingFileStarted, physicsMeshPathFileName)
		Dim stagingPath As String = Nothing
		Dim previousWriter As StreamWriter = Me.theOutputFileTextWriter
		Try
			Using stream As FileStream = OpenStagingFile(physicsMeshPathFileName, stagingPath), writer As New StreamWriter(stream)
				Me.theOutputFileTextWriter = writer
				Me.WritePhysicsMeshSmdFile()
			End Using
			If File.Exists(physicsMeshPathFileName) Then
				File.Replace(stagingPath, physicsMeshPathFileName, Nothing)
			Else
				File.Move(stagingPath, physicsMeshPathFileName)
			End If
			Me.NotifySourceModelProgress(ProgressOptions.WritingFileFinished, physicsMeshPathFileName)
		Catch ex As Exception
			status = StatusMessage.Error
			Me.NotifySourceModelProgress(ProgressOptions.WritingFileFailed, physicsMeshPathFileName + ": " + ex.Message)
		Finally
			Me.theOutputFileTextWriter = previousWriter
			Try
				If File.Exists(stagingPath) Then File.Delete(stagingPath)
			Catch cleanupError As Exception
				System.Diagnostics.Debug.WriteLine("PHY staging cleanup failed: " + cleanupError.Message)
			End Try
		End Try

		Return status
	End Function

	Public Overrides Function WriteReferenceMeshFiles(ByVal modelOutputPath As String) As AppEnums.StatusMessage
		Dim status As AppEnums.StatusMessage = StatusMessage.Success

		status = Me.WriteMeshSmdFiles(modelOutputPath, 0, 0)

		Return status
	End Function

	Public Overrides Function WriteLodMeshFiles(ByVal modelOutputPath As String) As AppEnums.StatusMessage
		Dim status As AppEnums.StatusMessage = StatusMessage.Success

		status = Me.WriteMeshSmdFiles(modelOutputPath, 1, Me.theVtxFileData.lodCount - 1)

		Return status
	End Function

	Public Overloads Function WriteMeshSmdFile(ByVal smdPathFileName As String, ByVal lodIndex As Integer, ByVal aVtxModel As SourceVtxModel107, ByVal aModel As SourceMdlModel2531, ByVal bodyPartVertexIndexStart As Integer) As AppEnums.StatusMessage
		Dim status As AppEnums.StatusMessage = StatusMessage.Success

		Try
			Me.theOutputFileTextWriter = File.CreateText(smdPathFileName)
			Dim smdFile As New SourceSmdFile2531(Me.theOutputFileTextWriter, Me.theMdlFileData)

			If lodIndex = 0 AndAlso aModel.theClothMesh IsNot Nothing AndAlso aModel.theClothMesh.isDataReady Then
				smdFile.ClothReferenceTriangles = New List(Of SourceVclothReferenceTriangle2531)()
			End If
			smdFile.WriteHeaderComment()

			smdFile.WriteHeaderSection()
			smdFile.WriteNodesSection()
			smdFile.WriteSkeletonSection()
			smdFile.WriteTrianglesSection(lodIndex, aVtxModel, aModel, bodyPartVertexIndexStart)

			If lodIndex = 0 AndAlso aModel.theClothCollisionCapsules IsNot Nothing AndAlso aModel.theClothCollisionCapsules.Count > 0 Then
				Dim capsulesPath As String = SourceSmdFile2531.CapsulePreviewFileName(smdPathFileName)
				Me.NotifySourceModelProgress(ProgressOptions.WritingFileStarted, capsulesPath)
				Using capsulesWriter As StreamWriter = File.CreateText(capsulesPath)
					Dim capsulesFile As New SourceSmdFile2531(capsulesWriter, Me.theMdlFileData)
					capsulesFile.WriteHeaderComment()
					capsulesFile.WriteHeaderSection()
					capsulesFile.WriteNodesSection()
					capsulesFile.WriteSkeletonSection()
					capsulesFile.WriteCapsulePreviewTrianglesSection(aModel)
				End Using
				Me.NotifySourceModelProgress(ProgressOptions.WritingFileFinished, capsulesPath)
			End If

			If smdFile.ClothReferenceTriangles IsNot Nothing Then
				Dim clothPath As String = SourceMdlClothMesh2531.DataFileName(smdPathFileName)
				Me.NotifySourceModelProgress(ProgressOptions.WritingFileStarted, clothPath)
				Dim document As String = SourceVclothFile2531.Serialize(aModel, Me.theMdlFileData, smdFile.ClothReferenceTriangles)
				File.WriteAllText(clothPath, document, New System.Text.UTF8Encoding(False))
				Me.NotifySourceModelProgress(ProgressOptions.WritingFileFinished, clothPath)
			End If
		Catch ex As Exception
			status = StatusMessage.Error
			Me.NotifySourceModelProgress(ProgressOptions.WritingFileFailed, smdPathFileName + ": " + ex.Message)
		Finally
			If Me.theOutputFileTextWriter IsNot Nothing Then
				Me.theOutputFileTextWriter.Flush()
				Me.theOutputFileTextWriter.Close()
			End If
		End Try

		Return status
	End Function

	Public Overrides Function WriteBoneAnimationSmdFiles(ByVal modelOutputPath As String) As AppEnums.StatusMessage
		Dim status As AppEnums.StatusMessage = StatusMessage.Success

		Dim anAnimationDesc As SourceMdlAnimationDesc2531
		Dim smdPath As String
		'Dim smdFileName As String
		Dim smdPathFileName As String
		Dim writeStatus As String

		For anAnimDescIndex As Integer = 0 To Me.theMdlFileData.theAnimationDescs.Count - 1
			Try
				anAnimationDesc = Me.theMdlFileData.theAnimationDescs(anAnimDescIndex)

				anAnimationDesc.theSmdRelativePathFileName = SourceFileNamesModule.CreateAnimationSmdRelativePathFileName(anAnimationDesc.theSmdRelativePathFileName, Me.Name, anAnimationDesc.theName)
				smdPathFileName = Path.Combine(modelOutputPath, anAnimationDesc.theSmdRelativePathFileName)
				smdPath = FileManager.GetPath(smdPathFileName)
				Me.NotifySourceModelProgress(ProgressOptions.WritingFileStarted, smdPathFileName)
				'NOTE: Check here in case writing is canceled in the above event.
				If Me.theWritingIsCanceled Then
					status = StatusMessage.Canceled
					Return status
				ElseIf Me.theWritingSingleFileIsCanceled Then
					Me.theWritingSingleFileIsCanceled = False
					Continue For
				End If

				writeStatus = Me.WriteBoneAnimationSmdFile(smdPathFileName, Nothing, anAnimationDesc)

				If writeStatus = "Success" Then
					Me.NotifySourceModelProgress(ProgressOptions.WritingFileFinished, smdPathFileName)
				Else
					Me.NotifySourceModelProgress(ProgressOptions.WritingFileFailed, writeStatus)
				End If
			Catch ex As Exception
				Dim debug As Integer = 4242
			End Try
		Next

		Return status
	End Function

	Public Overrides Function WriteVrdFile(ByVal vrdPathFileName As String) As AppEnums.StatusMessage
		Dim status As AppEnums.StatusMessage = StatusMessage.Success

		Me.WriteTextFile(vrdPathFileName, AddressOf Me.WriteVrdFile)

		Return status
	End Function

	Protected Overrides Sub WriteVrdFile()
		Dim vrdFile As New SourceVrdFile2531(Me.theOutputFileTextWriter, Me.theMdlFileData)

		Try
			vrdFile.WriteCommands()
		Catch ex As Exception
			Dim debug As Integer = 4242
		Finally
		End Try
	End Sub

	'Public Overrides Function WriteVertexAnimationVtaFile(ByVal vtaPathFileName As String) As AppEnums.StatusMessage
	'	Dim status As AppEnums.StatusMessage = StatusMessage.Success

	'	Me.NotifySourceModelProgress(ProgressOptions.WritingFileStarted, vtaPathFileName)
	'	Me.WriteTextFile(vtaPathFileName, AddressOf Me.WriteVertexAnimationVtaFile)
	'	Me.NotifySourceModelProgress(ProgressOptions.WritingFileFinished, vtaPathFileName)

	'	Return status
	'End Function

	Public Overrides Function WriteVertexAnimationVtaFiles(ByVal modelOutputPath As String) As AppEnums.StatusMessage
		Dim status As AppEnums.StatusMessage = StatusMessage.Success
		Dim vtaFileName As String
		Dim vtaPathFileName As String

		vtaFileName = SourceFileNamesModule.GetVtaFileName(Me.Name, 0)
		vtaPathFileName = Path.Combine(modelOutputPath, vtaFileName)

		Me.NotifySourceModelProgress(ProgressOptions.WritingFileStarted, vtaPathFileName)
		Try
			Me.theOutputFileTextWriter = File.CreateText(vtaPathFileName)

			Me.WriteVertexAnimationVtaFile(Nothing)
		Catch ex As Exception
			Dim debug As Integer = 4242
		Finally
			If Me.theOutputFileTextWriter IsNot Nothing Then
				Me.theOutputFileTextWriter.Flush()
				Me.theOutputFileTextWriter.Close()
			End If
		End Try
		Me.NotifySourceModelProgress(ProgressOptions.WritingFileFinished, vtaPathFileName)

		Return status
	End Function

	Public Overrides Function WriteAccessedBytesDebugFiles(ByVal debugPath As String) As AppEnums.StatusMessage
		Dim status As AppEnums.StatusMessage = StatusMessage.Success

		Dim debugPathFileName As String

		If Me.theMdlFileData IsNot Nothing Then
			debugPathFileName = Path.Combine(debugPath, Me.theName + " " + My.Resources.Decompile_DebugMdlFileNameSuffix)
			Me.NotifySourceModelProgress(ProgressOptions.WritingFileStarted, debugPathFileName)
			Me.WriteAccessedBytesDebugFile(debugPathFileName, Me.theMdlFileData.theFileSeekLog)
			Me.NotifySourceModelProgress(ProgressOptions.WritingFileFinished, debugPathFileName)
		End If

		If Me.theVtxFileData IsNot Nothing Then
			debugPathFileName = Path.Combine(debugPath, Me.theName + " " + My.Resources.Decompile_DebugVtxFileNameSuffix)
			Me.NotifySourceModelProgress(ProgressOptions.WritingFileStarted, debugPathFileName)
			Me.WriteAccessedBytesDebugFile(debugPathFileName, Me.theVtxFileData.theFileSeekLog)
			Me.NotifySourceModelProgress(ProgressOptions.WritingFileFinished, debugPathFileName)
		End If

		If Me.thePhyFileDataGeneric IsNot Nothing Then
			debugPathFileName = Path.Combine(debugPath, Me.theName + " " + My.Resources.Decompile_DebugPhyFileNameSuffix)
			Me.NotifySourceModelProgress(ProgressOptions.WritingFileStarted, debugPathFileName)
			Me.WriteAccessedBytesDebugFile(debugPathFileName, Me.thePhyFileDataGeneric.theFileSeekLog)
			Me.NotifySourceModelProgress(ProgressOptions.WritingFileFinished, debugPathFileName)
		End If

		Return status
	End Function

	Public Overrides Function GetTextureFolders() As List(Of String)
		Dim textureFolders As New List(Of String)()

		For i As Integer = 0 To Me.theMdlFileData.theTexturePaths.Count - 1
			Dim aTextureFolder As String
			aTextureFolder = Me.theMdlFileData.theTexturePaths(i)

			textureFolders.Add(aTextureFolder)
		Next

		Return textureFolders
	End Function

	Public Overrides Function GetTextureFileNames() As List(Of String)
		Dim textureFileNames As New List(Of String)()

		For i As Integer = 0 To Me.theMdlFileData.theTextures.Count - 1
			Dim aTexture As SourceMdlTexture2531
			aTexture = Me.theMdlFileData.theTextures(i)

			textureFileNames.Add(aTexture.theFileName)
		Next

		Return textureFileNames
	End Function

#End Region

#Region "Private Methods"

	Protected Overrides Sub ReadMdlFileHeader_Internal()
		If Me.theMdlFileData Is Nothing Then
			Me.theMdlFileData = New SourceMdlFileData2531()
			Me.theMdlFileDataGeneric = Me.theMdlFileData
		End If

		Dim mdlFile As New SourceMdlFile2531(Me.theInputFileReader, Me.theMdlFileData)

		mdlFile.ReadMdlHeader()

		'If Me.theMdlFileData.fileSize <> Me.theMdlFileData.theActualFileSize Then
		'	status = StatusMessage.ErrorInvalidInternalMdlFileSize
		'End If
	End Sub

	Protected Overrides Sub ReadMdlFileForViewer_Internal()
		If Me.theMdlFileData Is Nothing Then
			Me.theMdlFileData = New SourceMdlFileData2531()
			Me.theMdlFileDataGeneric = Me.theMdlFileData
		End If

		Dim mdlFile As New SourceMdlFile2531(Me.theInputFileReader, Me.theMdlFileData)

		mdlFile.ReadMdlHeader()

		mdlFile.ReadTexturePaths()
		mdlFile.ReadTextures()
	End Sub

	Protected Overrides Sub ReadMdlFile_Internal()
		If Me.theMdlFileData Is Nothing Then
			Me.theMdlFileData = New SourceMdlFileData2531()
			Me.theMdlFileDataGeneric = Me.theMdlFileData
		End If

		Dim mdlFile As New SourceMdlFile2531(Me.theInputFileReader, Me.theMdlFileData)

		mdlFile.ReadMdlHeader()

		mdlFile.ReadBones()
		mdlFile.ReadBoneControllers()
		mdlFile.ReadAttachments()
		mdlFile.ReadHitboxSets()
		mdlFile.ReadSurfaceProp()

		mdlFile.ReadSequenceGroups()
		'NOTE: Must read sequences before reading animations.
		mdlFile.ReadSequences()
		'mdlFile.ReadTransitions()

		mdlFile.ReadLocalAnimationDescs()

		'NOTE: Read flex descs before body parts so that flexes (within body parts) can add info to flex descs.
		mdlFile.ReadFlexDescs()
		mdlFile.ReadBodyParts()
		mdlFile.ReadFlexControllers()
		'NOTE: This must be after flex descs are read so that flex desc usage can be saved in flex desc.
		mdlFile.ReadFlexRules()
		mdlFile.ReadPoseParamDescs()
		mdlFile.ReadMouths()

		mdlFile.ReadTextures()
		mdlFile.ReadTexturePaths()
		mdlFile.ReadSkins()

		mdlFile.ReadIncludeModels()
		mdlFile.ReadPhysicsChains()

		mdlFile.ReadUnreadBytes()

		' Post-processing.
		mdlFile.CreateFlexFrameList()
	End Sub

	Protected Overrides Sub ReadPhyFile_Internal()
		If Me.thePhyFileDataGeneric Is Nothing Then
			Me.thePhyFileDataGeneric = New SourcePhyFileData()
		End If

		Dim phyFile As New SourcePhyFile(Me.theInputFileReader, Me.thePhyFileDataGeneric)

		phyFile.ReadSourcePhyHeader()
		If Me.thePhyFileDataGeneric.solidCount > 0 Then
			phyFile.ReadSourceCollisionData()
			phyFile.CalculateVertexNormals()
			phyFile.ReadSourcePhysCollisionModels()
			phyFile.ReadSourcePhyRagdollConstraintDescs()
			phyFile.ReadSourcePhyCollisionRules()
			phyFile.ReadSourcePhyEditParamsSection()
			phyFile.ReadCollisionTextSection()
		End If
		phyFile.ReadUnreadBytes()
	End Sub

	Protected Overrides Sub ReadVtxFile_Internal()
		If Me.theVtxFileData Is Nothing Then
			Me.theVtxFileData = New SourceVtxFileData107()
		End If

		Dim vtxFile As New SourceVtxFile107(Me.theInputFileReader, Me.theVtxFileData)

		vtxFile.ReadSourceVtxHeader()
		vtxFile.ReadSourceVtxBodyParts()
		vtxFile.ReadUnreadBytes()
	End Sub

	Protected Overrides Sub WriteQcFile()
		Dim qcFile As New SourceQcFile2531(Me.theOutputFileTextWriter, Me.theQcPathFileName, Me.theMdlFileData, Me.theVtxFileData, Me.thePhyFileDataGeneric, Me.theName)

		Try
			qcFile.WriteHeaderComment()

			qcFile.WriteModelNameCommand()

			qcFile.WriteBodyGroupCommand()
			qcFile.WriteLodCommand()

			qcFile.WriteVtmbBoneRotationCommands()
			qcFile.WriteProceduralBonesCommand()

			qcFile.WriteStaticPropCommand()
			qcFile.WriteFlagsCommand()
			qcFile.WriteIllumPositionCommand()
			qcFile.WriteEyePositionCommand()
			qcFile.WriteSurfacePropCommand()
			qcFile.WritePhonemeFilterCommand()
			qcFile.WritePhysicsChainCommands()
			qcFile.WriteClothCommands()

			qcFile.WriteCdMaterialsCommand()
			qcFile.WriteTextureGroupCommand()
			'If TheApp.Settings.DecompileDebugInfoFilesIsChecked Then
			'	qcFile.WriteTextureFileNameComments()
			'End If

			qcFile.WriteAttachmentCommand()

			qcFile.WriteCBoxCommand()
			qcFile.WriteBBoxCommand()
			qcFile.WriteHBoxRelatedCommands()

			qcFile.WriteControllerCommand()
			qcFile.WritePoseParameterCommand()

			'qcFile.WriteSequenceGroupCommands()
			qcFile.WriteSequenceCommands()
			qcFile.WriteIncludeModelCommands()

			qcFile.WriteCollisionModelOrCollisionJointsCommand()
			qcFile.WriteCollisionTextCommand()
		Catch ex As Exception
			Throw New InvalidDataException("Unable to export v2531 QC: " + ex.Message, ex)
		End Try
	End Sub

	Protected Overrides Sub WritePhysicsMeshSmdFile()
		Dim physicsSmdFile As New SourceSmdFile2531(Me.theOutputFileTextWriter, Me.theMdlFileData, Me.thePhyFileDataGeneric)
		physicsSmdFile.WriteHeaderComment()
		physicsSmdFile.WriteHeaderSection()
		physicsSmdFile.WriteNodesSection()
		physicsSmdFile.WriteSkeletonSection()
		physicsSmdFile.WriteTrianglesSectionForPhysics()
	End Sub

	Protected Overridable Function WriteMeshSmdFiles(ByVal modelOutputPath As String, ByVal lodStartIndex As Integer, ByVal lodStopIndex As Integer) As AppEnums.StatusMessage
		Dim status As AppEnums.StatusMessage = StatusMessage.Success

		'Dim smdFileName As String
		Dim smdPathFileName As String
		Dim aBodyPart As SourceVtxBodyPart107
		Dim aVtxModel As SourceVtxModel107
		Dim aBodyModel As SourceMdlModel2531
		Dim bodyPartVertexIndexStart As Integer

		bodyPartVertexIndexStart = 0
		If Me.theVtxFileData.theVtxBodyParts IsNot Nothing AndAlso Me.theMdlFileData.theBodyParts IsNot Nothing Then
			For bodyPartIndex As Integer = 0 To Me.theVtxFileData.theVtxBodyParts.Count - 1
				aBodyPart = Me.theVtxFileData.theVtxBodyParts(bodyPartIndex)

				If aBodyPart.theVtxModels IsNot Nothing Then
					For modelIndex As Integer = 0 To aBodyPart.theVtxModels.Count - 1
						aVtxModel = aBodyPart.theVtxModels(modelIndex)

						If aVtxModel.theVtxModelLods IsNot Nothing Then
							aBodyModel = Me.theMdlFileData.theBodyParts(bodyPartIndex).theModels(modelIndex)
							If aBodyModel.name(0) = ChrW(0) AndAlso aVtxModel.theVtxModelLods(0).theVtxMeshes Is Nothing Then
								Continue For
							End If

							For lodIndex As Integer = lodStartIndex To lodStopIndex
								'TODO: Why would this count be different than the file header count?
								If lodIndex >= aVtxModel.theVtxModelLods.Count Then
									Exit For
								End If

								Try
									Dim bodyModelName As String
									'bodyModelName = Me.theMdlFileData.theSequenceGroups(0).theFileName
									'If String.IsNullOrEmpty(bodyModelName) OrElse FileManager.FilePathHasInvalidChars(bodyModelName) Then
									bodyModelName = Me.theMdlFileData.theBodyParts(bodyPartIndex).theModels(modelIndex).name
									'End If
									aBodyModel.theSmdFileNames(lodIndex) = SourceFileNamesModule.CreateBodyGroupSmdFileName(aBodyModel.theSmdFileNames(lodIndex), bodyPartIndex, modelIndex, lodIndex, Me.theName, bodyModelName)
									smdPathFileName = Path.Combine(modelOutputPath, aBodyModel.theSmdFileNames(lodIndex))

									Me.NotifySourceModelProgress(ProgressOptions.WritingFileStarted, smdPathFileName)
									'NOTE: Check here in case writing is canceled in the above event.
									If Me.theWritingIsCanceled Then
										status = StatusMessage.Canceled
										Return status
									ElseIf Me.theWritingSingleFileIsCanceled Then
										Me.theWritingSingleFileIsCanceled = False
										Continue For
									End If

									Dim meshStatus As StatusMessage = Me.WriteMeshSmdFile(smdPathFileName, lodIndex, aVtxModel, aBodyModel, bodyPartVertexIndexStart)
									If meshStatus <> StatusMessage.Success Then
										status = meshStatus
										Continue For
									End If

									Me.NotifySourceModelProgress(ProgressOptions.WritingFileFinished, smdPathFileName)
								Catch ex As Exception
									Dim debug As Integer = 4242
								End Try
							Next

							bodyPartVertexIndexStart += aBodyModel.vertexCount
						End If
					Next
				End If
			Next
		End If

		Return status
	End Function

	Protected Overrides Sub WriteBoneAnimationSmdFile(ByVal aSequenceDesc As SourceMdlSequenceDescBase, ByVal anAnimationDesc As SourceMdlAnimationDescBase)
		Dim smdFile As New SourceSmdFile2531(Me.theOutputFileTextWriter, Me.theMdlFileData)

		Try
			smdFile.WriteHeaderComment()

			smdFile.WriteHeaderSection()
			smdFile.WriteNodesSection()
			smdFile.WriteSkeletonSectionForAnimation(aSequenceDesc, anAnimationDesc)
		Catch ex As Exception
			Dim debug As Integer = 4242
		End Try
	End Sub

	Protected Overrides Sub WriteVertexAnimationVtaFile(ByVal bodyPart As SourceMdlBodyPart)
		Dim vertexAnimationVtaFile As New SourceVtaFile2531(Me.theOutputFileTextWriter, Me.theMdlFileData)

		Try
			vertexAnimationVtaFile.WriteHeaderComment()

			vertexAnimationVtaFile.WriteHeaderSection()
			vertexAnimationVtaFile.WriteNodesSection()
			vertexAnimationVtaFile.WriteSkeletonSectionForVertexAnimation()
			vertexAnimationVtaFile.WriteVertexAnimationSection()
		Catch ex As Exception
			Dim debug As Integer = 4242
		Finally
		End Try
	End Sub

	Protected Overrides Sub WriteMdlFileNameToMdlFile(ByVal internalMdlFileName As String)
		Dim mdlFile As New SourceMdlFile2531(Me.theOutputFileBinaryWriter, Me.theMdlFileData)

		mdlFile.WriteInternalMdlFileName(internalMdlFileName)
	End Sub

#End Region

#Region "Constants"

	''#define MAX_NUM_BONES_PER_VERT 4
	''#define MAX_NUM_BONES_PER_TRI ( MAX_NUM_BONES_PER_VERT * 3 )
	''#define MAX_NUM_BONES_PER_STRIP 16
	'Public Shared MAX_NUM_BONES_PER_VERT As Integer = 4
	'Public Shared MAX_NUM_BONES_PER_TRI As Integer = MAX_NUM_BONES_PER_VERT * 3
	'Public Shared MAX_NUM_BONES_PER_STRIP As Integer = 16
	'------
	'FROM: VAMPTools-master\MDLConverter\inc\external\studio.h
	'#define MAX_NUM_BONES_PER_VERT 3
	Public Shared MAX_NUM_BONES_PER_VERT As Integer = 3

#End Region

#Region "Data"

	Private theMdlFileData As SourceMdlFileData2531
	'Private thePhyFileData As SourcePhyFileData2531
	Private theVtxFileData As SourceVtxFileData107

#End Region

End Class
