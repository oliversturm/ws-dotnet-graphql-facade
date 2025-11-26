using System.Linq.Expressions;
using System.Reflection;
using HotChocolate.Language;
using HotChocolate.Resolvers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

public static class EFGraphQLIncludePlanner
{
    public static IQueryable<T> WithIncludesFromGraphQL<T>(
        this IQueryable<T> query,
        IResolverContext context,
        DbContext dbContext
    )
        where T : class
    {
        var visitor = new GraphQLIncludeVisitor(typeof(T), dbContext);
        visitor.VisitSelections(context.Selection.SyntaxNode.SelectionSet);
        return visitor.ApplyIncludes(query);
    }

    private class GraphQLIncludeVisitor(Type rootType, DbContext dbContext)
    {
        private readonly List<List<string>> _includePaths = new();

        public void VisitSelections(SelectionSetNode? selectionSet, List<string>? prefix = null)
        {
            if (selectionSet == null)
                return;

            foreach (var selection in selectionSet.Selections.OfType<FieldNode>())
            {
                var name = selection.Name.Value;

                // Skip pagination wrappers
                if (name is "items" or "nodes")
                {
                    VisitSelections(selection.SelectionSet, prefix); // stay at same prefix level
                    continue;
                }

                var path =
                    prefix != null ? new List<string>(prefix) { name } : new List<string> { name };

                var nav = FindNavigation(rootType, path);
                if (nav != null)
                {
                    _includePaths.Add(path);
                    VisitSelections(selection.SelectionSet, path);
                }
            }
        }

        private INavigation? FindNavigation(Type root, List<string> path)
        {
            var type = root;
            INavigation? nav = null;

            foreach (var name in path)
            {
                var entity = dbContext.Model.FindEntityType(type);
                if (entity == null)
                    return null;

                nav = entity.FindNavigation(name);
                if (nav == null)
                    return null;

                type = nav.TargetEntityType.ClrType;
            }

            return nav;
        }

        public IQueryable<T> ApplyIncludes<T>(IQueryable<T> query)
            where T : class
        {
            foreach (var path in _includePaths)
            {
                query = query.Include(BuildIncludeExpression<T>(path));
            }

            return query;
        }

        private static Expression<Func<T, object?>> BuildIncludeExpression<T>(List<string> path)
        {
            ParameterExpression param = Expression.Parameter(typeof(T), "e");
            Expression body = param;

            foreach (var prop in path)
            {
                var propInfo = body.Type.GetProperty(
                    prop,
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase
                );
                if (propInfo == null)
                    throw new InvalidOperationException(
                        $"Property '{prop}' not found on type '{body.Type.Name}'"
                    );
                body = Expression.Property(body, propInfo);
            }

            Expression converted = Expression.Convert(body, typeof(object));
            return Expression.Lambda<Func<T, object?>>(converted, param);
        }
    }
}
