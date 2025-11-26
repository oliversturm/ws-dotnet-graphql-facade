using HotChocolate.Types;
using QueryService.Data;
using QueryService.Services;

namespace QueryService.Queries;

[ExtendObjectType(OperationTypeNames.Query)]
public class SocialCommentQueries
{
    public async Task<List<SocialComment>> GetSocialCommentsByContext(
        string context,
        [Service] ArangoDbService arangoDb
    )
    {
        if (string.IsNullOrEmpty(context))
        {
            return new List<SocialComment>();
        }

        return await arangoDb.GetCommentsByContextAsync(context);
    }
}
