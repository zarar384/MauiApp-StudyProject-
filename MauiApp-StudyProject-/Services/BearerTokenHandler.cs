using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp_StudyProject_.Services
{
    public sealed class BearerTokenHandler: DelegatingHandler
    {
        private readonly AuthSessionStore _sessions;

        public BearerTokenHandler(AuthSessionStore sessions)
        {
            _sessions = sessions;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, 
            CancellationToken cancellationToken)
        {
            // Beer queries and health checks are publicly accessible and do not require authentication.
            if (request.Method == HttpMethod.Get ||
                request.Method == HttpMethod.Head)
            {
                return await base.SendAsync(request, cancellationToken);
            }

            // Retrieve the current session before sending the request. 
            // If the session is invalid or expired, this will throw an exception.
            var session = await _sessions.GetValidSessionAsync();

            cancellationToken.ThrowIfCancellationRequested();

            if(session is not null)
            {
                // Attach the jwt to the current HTTP request as an Authorization header.
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", session.AccessToken);
            }

            // Forward the request to the next HTTP handler.
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
