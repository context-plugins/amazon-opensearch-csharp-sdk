using System.Threading;
using System.Threading.Tasks;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
