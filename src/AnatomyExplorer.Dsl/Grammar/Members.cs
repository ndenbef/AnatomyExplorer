using AnatomyExplorer.Metamodel.Source;

namespace AnatomyExplorer.Dsl.Grammar;

// ============================================================
// 1. Membres d'une structure anatomique
// ============================================================

internal abstract record StructureMember;

internal sealed record StructureDescriptionMember(string Value)
    : StructureMember;

internal sealed record CategoryMember(AnatomyCategory Value)
    : StructureMember;

internal sealed record ImageMember(string Value)
    : StructureMember;

internal sealed record StructureVisualizationMember(Visualization Value)
    : StructureMember;

internal sealed record ModelMember(AnatomicalModel Value)
    : StructureMember;


// ============================================================
// 2. Membres d'un bloc Visualization
// ============================================================

internal abstract record VisualizationBlockMember;

internal sealed record LabelMember(string Value)
    : VisualizationBlockMember;

internal sealed record ColorMember(string Value)
    : VisualizationBlockMember;

internal sealed record VisibleMember(bool Value)
    : VisualizationBlockMember;

internal sealed record ScaleMember(double Value)
    : VisualizationBlockMember;


// ============================================================
// 3. Membres d'un bloc Model
// ============================================================

internal abstract record ModelBlockMember;

internal sealed record FileMember(string Value)
    : ModelBlockMember;

internal sealed record FormatMember(string Value)
    : ModelBlockMember;

internal sealed record DimensionMember(string Value)
    : ModelBlockMember;


// ============================================================
// 4. Membres d'un système anatomique
// ============================================================

internal abstract record SystemBlockMember;

internal sealed record SystemDescriptionMember(string Value)
    : SystemBlockMember;

internal sealed record SystemStructureMember(AnatomicalStructure Value)
    : SystemBlockMember;


// ============================================================
// 5. Membres de la plateforme
// ============================================================

internal abstract record PlatformMember;

internal sealed record PlatformVersionMember(string Value)
    : PlatformMember;

internal sealed record PlatformDescriptionMember(string Value)
    : PlatformMember;

internal sealed record SystemMember(BodySystem Value)
    : PlatformMember;

internal sealed record RelationMember(AnatomicalRelation Value)
    : PlatformMember;