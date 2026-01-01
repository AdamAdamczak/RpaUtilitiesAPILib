using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RpaUtilities.Http
{
    public interface IHttpClient
    {
        Task<ApiResult<T>> GetAsync<T>(
            string url,
            CancellationToken cancellationToken = default);
    }
}
