using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace TopView.Analyzers
{
    /// <summary>
    /// 싱글턴 컴포넌트(<c>~SingletonComponent</c>)가 엔티티 칸이 아니라 <c>World</c>·<c>App</c>에 있는지,
    /// <c>World</c>·<c>App</c>이 필드로 둔 컴포넌트 하나가 싱글턴 이름인지 검사한다.
    /// </summary>
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class SingletonComponentAnalyzer : DiagnosticAnalyzer
    {
        private static readonly DiagnosticDescriptor _rule = new DiagnosticDescriptor(
            DIAGNOSTIC_IDENTIFIER,
            "싱글턴 컴포넌트의 자리",
            "{0}",
            "Design",
            DiagnosticSeverity.Warning,
            isEnabledByDefault: true);

        private static readonly string[] SINGLETON_OWNER_NAMES = { "World", "App" };

        private const string ENTITY_NAME = "Entity";
        private const string SINGLETON_SUFFIX = "SingletonComponent";
        private const string COMPONENT_SUFFIX = "Component";

        public const string DIAGNOSTIC_IDENTIFIER = "TV0026";

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(_rule);

        /// <summary>
        /// 분석 동작을 등록한다.
        /// </summary>
        /// <param name="context">Roslyn이 넘기는 분석 등록 문맥</param>
        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();
            context.RegisterCompilationStartAction(OnCompilationStart);
        }

        private static void OnCompilationStart(CompilationStartAnalysisContext context)
        {
            if (!AnalyzerScopeUtility.IsProjectAssembly(context.Compilation))
            {
                return;
            }

            context.RegisterSymbolAction(AnalyzeField, SymbolKind.Field);
        }

        private static void AnalyzeField(SymbolAnalysisContext context)
        {
            IFieldSymbol field = (IFieldSymbol)context.Symbol;
            if (field.IsStatic || field.IsConst || field.IsImplicitlyDeclared)
            {
                return;
            }

            INamedTypeSymbol owner = field.ContainingType;
            if (owner.TypeKind == TypeKind.Struct && owner.Name == ENTITY_NAME)
            {
                AnalyzeEntityField(context, field);
                return;
            }

            if (owner.TypeKind == TypeKind.Class && IsSingletonOwner(owner.Name))
            {
                AnalyzeOwnerField(context, field, owner);
            }
        }

        private static void AnalyzeEntityField(SymbolAnalysisContext context, IFieldSymbol field)
        {
            ITypeSymbol type = GetElementType(field.Type);
            if (!IsSingletonComponent(type))
            {
                return;
            }

            string message = $"'{type.Name}'은(는) 싱글턴 컴포넌트라 엔티티 칸에 두지 않는다. World나 App의 필드로 둔다.";
            context.ReportDiagnostic(Diagnostic.Create(_rule, field.Locations[0], message));
        }

        private static void AnalyzeOwnerField(SymbolAnalysisContext context, IFieldSymbol field, INamedTypeSymbol owner)
        {
            ITypeSymbol type = field.Type;
            if (!AnalyzerScopeUtility.IsProjectStruct(type) || !type.Name.EndsWith(COMPONENT_SUFFIX, StringComparison.Ordinal))
            {
                return;
            }

            if (IsSingletonComponent(type))
            {
                return;
            }

            string message = $"{owner.Name}가 하나만 두는 '{type.Name}'은(는) 싱글턴이다. 이름을 '~{SINGLETON_SUFFIX}'로 짓는다.";
            context.ReportDiagnostic(Diagnostic.Create(_rule, field.Locations[0], message));
        }

        private static ITypeSymbol GetElementType(ITypeSymbol type)
        {
            if (type is IArrayTypeSymbol arrayType)
            {
                return arrayType.ElementType;
            }

            return type;
        }

        private static bool IsSingletonComponent(ITypeSymbol type)
        {
            return AnalyzerScopeUtility.IsProjectStruct(type) && type.Name.EndsWith(SINGLETON_SUFFIX, StringComparison.Ordinal);
        }

        private static bool IsSingletonOwner(string name)
        {
            foreach (string ownerName in SINGLETON_OWNER_NAMES)
            {
                if (name == ownerName)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
