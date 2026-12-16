using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GetStream.Models;
using Moq;
using NUnit.Framework;

namespace GetStream.Tests
{
    [TestFixture]
    public class QueryParamsTests
    {
        private static object Request() => new
        {
            IDGte = "msg-1",
            UserID = "alice",
            UserIDs = new List<string> { "a", "b" },
            PinnedAtAfter = new DateTime(2026, 12, 4, 10, 30, 0, DateTimeKind.Utc),
            Filter = new Dictionary<string, object> { ["type"] = "messaging" },
            Limit = 10,
        };

        private static readonly Dictionary<string, string> Expected = new()
        {
            ["id_gte"] = "msg-1",
            ["user_id"] = "alice",
            ["user_ids"] = "a,b",
            ["pinned_at_after"] = "2026-12-04T10:30:00.0000000Z",
            ["filter"] = "{\"type\":\"messaging\"}",
            ["limit"] = "10",
        };

        [Test]
        public async Task ObjectTypedGet_SendsSnakeCaseNamesAndWireFormattedValues()
        {
            Dictionary<string, string>? query = null;
            var mock = new Mock<IClient>();
            mock.Setup(x => x.MakeRequestAsync<object, GetPinnedMessagesResponse>(
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<Dictionary<string, string>?>(),
                    It.IsAny<object>(),
                    It.IsAny<Dictionary<string, string>?>(),
                    It.IsAny<CancellationToken>()))
                .Callback<string, string, Dictionary<string, string>?, object, Dictionary<string, string>?, CancellationToken>(
                    (_, _, capturedQuery, _, _, _) => query = capturedQuery)
                .ReturnsAsync(new StreamResponse<GetPinnedMessagesResponse> { Data = new GetPinnedMessagesResponse() });

            await new ChatClient(mock.Object).GetPinnedMessagesAsync("messaging", "general", Request());

            Assert.That(query, Is.EqualTo(Expected));
        }

        [Test]
        public void QueryParamsHelper_BuildsTheSameQueryAsTheClients()
        {
            Assert.That(QueryParamsHelper.ExtractQueryParams(Request()), Is.EqualTo(Expected));
        }
    }
}
