namespace PropertyData
{
    public static class HttpHandler
    {
        public static async Task<HttpResponseMessage> Request(HttpMethod method, string endpoint)
        {
            HttpClient client = new HttpClient();

            HttpRequestMessage request = new HttpRequestMessage(method, endpoint);

            HttpResponseMessage response = await client.SendAsync(request);

            return response;
        }
    }
}
