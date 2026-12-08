using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading.Tasks;
using AutoFixture;
using Contentstack.Management.Core.Models;
using Contentstack.Management.Core.Internal;
using Contentstack.Management.Core.Queryable;
using Contentstack.Management.Core.Utils;
using Contentstack.Management.Core.Runtime.Contexts;
using Contentstack.Management.Core.Runtime.Pipeline;
using Contentstack.Management.Core.Unit.Tests.Mokes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text.Json;

namespace Contentstack.Management.Core.Unit.Tests.Models
{
    [TestClass]
    public class TaxonomyTest
    {
        private Stack _stack;
        private readonly IFixture _fixture = new Fixture();
        private ContentstackResponse _contentstackResponse;

        [TestInitialize]
        public void Initialize()
        {
            var client = new ContentstackClient();
            _contentstackResponse = MockResponse.CreateContentstackResponse("MockResponse.txt");
            client.ContentstackPipeline.ReplaceHandler(new MockHttpHandler(_contentstackResponse));
            client.contentstackOptions.Authtoken = _fixture.Create<string>();
            _stack = new Stack(client, _fixture.Create<string>());
        }

        [TestMethod]
        public void Initialize_Taxonomy()
        {
            Taxonomy taxonomy = _stack.Taxonomy();

            Assert.IsNull(taxonomy.Uid);
            Assert.AreEqual("/taxonomies", taxonomy.resourcePath);
            Assert.ThrowsException<ArgumentException>(() => taxonomy.Fetch());
            Assert.ThrowsExceptionAsync<ArgumentException>(() => taxonomy.FetchAsync());
            Assert.ThrowsException<ArgumentException>(() => taxonomy.Update(_fixture.Create<TaxonomyModel>()));
            Assert.ThrowsExceptionAsync<ArgumentException>(() => taxonomy.UpdateAsync(_fixture.Create<TaxonomyModel>()));
            Assert.ThrowsException<ArgumentException>(() => taxonomy.Delete());
            Assert.ThrowsExceptionAsync<ArgumentException>(() => taxonomy.DeleteAsync());
            Assert.ThrowsException<ArgumentException>(() => taxonomy.Terms());
            Assert.AreEqual(typeof(Query), taxonomy.Query().GetType());
        }

        [TestMethod]
        public void Initialize_Taxonomy_With_Uid()
        {
            string uid = _fixture.Create<string>();
            Taxonomy taxonomy = _stack.Taxonomy(uid);

            Assert.AreEqual(uid, taxonomy.Uid);
            Assert.AreEqual($"/taxonomies/{uid}", taxonomy.resourcePath);
            Assert.ThrowsException<InvalidOperationException>(() => taxonomy.Create(_fixture.Create<TaxonomyModel>()));
            Assert.ThrowsExceptionAsync<InvalidOperationException>(() => taxonomy.CreateAsync(_fixture.Create<TaxonomyModel>()));
            Assert.ThrowsException<InvalidOperationException>(() => taxonomy.Query());
        }

        [TestMethod]
        public void Should_Create_Taxonomy()
        {
            ContentstackResponse response = _stack.Taxonomy().Create(_fixture.Create<TaxonomyModel>());

            Assert.AreEqual(_contentstackResponse.OpenResponse(), response.OpenResponse());
            Assert.AreEqual(_contentstackResponse.OpenJsonObjectResponse().ToString(), response.OpenJsonObjectResponse().ToString());
        }

        [TestMethod]
        public async System.Threading.Tasks.Task Should_Create_Taxonomy_Async()
        {
            ContentstackResponse response = await _stack.Taxonomy().CreateAsync(_fixture.Create<TaxonomyModel>());

            Assert.AreEqual(_contentstackResponse.OpenResponse(), response.OpenResponse());
            Assert.AreEqual(_contentstackResponse.OpenJsonObjectResponse().ToString(), response.OpenJsonObjectResponse().ToString());
        }

        [TestMethod]
        public void Should_Query_Taxonomy()
        {
            ContentstackResponse response = _stack.Taxonomy().Query().Find();

            Assert.AreEqual(_contentstackResponse.OpenResponse(), response.OpenResponse());
            Assert.AreEqual(_contentstackResponse.OpenJsonObjectResponse().ToString(), response.OpenJsonObjectResponse().ToString());
        }

        [TestMethod]
        public async System.Threading.Tasks.Task Should_Query_Taxonomy_Async()
        {
            ContentstackResponse response = await _stack.Taxonomy().Query().FindAsync();

            Assert.AreEqual(_contentstackResponse.OpenResponse(), response.OpenResponse());
            Assert.AreEqual(_contentstackResponse.OpenJsonObjectResponse().ToString(), response.OpenJsonObjectResponse().ToString());
        }

        [TestMethod]
        public void Should_Fetch_Taxonomy()
        {
            ContentstackResponse response = _stack.Taxonomy(_fixture.Create<string>()).Fetch();

            Assert.AreEqual(_contentstackResponse.OpenResponse(), response.OpenResponse());
            Assert.AreEqual(_contentstackResponse.OpenJsonObjectResponse().ToString(), response.OpenJsonObjectResponse().ToString());
        }

        [TestMethod]
        public async System.Threading.Tasks.Task Should_Fetch_Taxonomy_Async()
        {
            ContentstackResponse response = await _stack.Taxonomy(_fixture.Create<string>()).FetchAsync();

            Assert.AreEqual(_contentstackResponse.OpenResponse(), response.OpenResponse());
            Assert.AreEqual(_contentstackResponse.OpenJsonObjectResponse().ToString(), response.OpenJsonObjectResponse().ToString());
        }

        [TestMethod]
        public void Should_Get_Terms_From_Taxonomy()
        {
            string taxonomyUid = _fixture.Create<string>();
            Term terms = _stack.Taxonomy(taxonomyUid).Terms();

            Assert.IsNotNull(terms);
            Assert.IsNull(terms.Uid);
            Assert.AreEqual($"/taxonomies/{taxonomyUid}/terms", terms.resourcePath);
        }

        [TestMethod]
        public void Should_Get_Single_Term_From_Taxonomy()
        {
            string taxonomyUid = _fixture.Create<string>();
            string termUid = _fixture.Create<string>();
            Term term = _stack.Taxonomy(taxonomyUid).Terms(termUid);

            Assert.IsNotNull(term);
            Assert.AreEqual(termUid, term.Uid);
            Assert.AreEqual($"/taxonomies/{taxonomyUid}/terms/{termUid}", term.resourcePath);
        }

        [TestMethod]
        public void Export_Throws_When_Uid_Is_Empty()
        {
            Assert.ThrowsException<ArgumentException>(() => _stack.Taxonomy().Export());
            Assert.ThrowsExceptionAsync<ArgumentException>(() => _stack.Taxonomy().ExportAsync());
        }

        [TestMethod]
        public void Locales_Throws_When_Uid_Is_Empty()
        {
            Assert.ThrowsException<ArgumentException>(() => _stack.Taxonomy().Locales());
            Assert.ThrowsExceptionAsync<ArgumentException>(() => _stack.Taxonomy().LocalesAsync());
        }

        [TestMethod]
        public void Localize_Throws_When_Uid_Is_Empty()
        {
            Assert.ThrowsException<ArgumentException>(() => _stack.Taxonomy().Localize(_fixture.Create<TaxonomyModel>()));
            Assert.ThrowsExceptionAsync<ArgumentException>(() => _stack.Taxonomy().LocalizeAsync(_fixture.Create<TaxonomyModel>()));
        }

        [TestMethod]
        public void Import_Throws_When_Uid_Is_Set()
        {
            using (var stream = new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes("{}")))
            {
                var model = new TaxonomyImportModel(stream, "taxonomy.json");
                Assert.ThrowsException<InvalidOperationException>(() => _stack.Taxonomy("some_uid").Import(model));
                Assert.ThrowsExceptionAsync<InvalidOperationException>(() => _stack.Taxonomy("some_uid").ImportAsync(model));
            }
        }

        [TestMethod]
        public void Create_Throws_When_Uid_Is_Set()
        {
            Assert.ThrowsException<InvalidOperationException>(() => _stack.Taxonomy(_fixture.Create<string>()).Create(_fixture.Create<TaxonomyModel>()));
            Assert.ThrowsExceptionAsync<InvalidOperationException>(() => _stack.Taxonomy(_fixture.Create<string>()).CreateAsync(_fixture.Create<TaxonomyModel>()));
        }

        [TestMethod]
        public void Query_Throws_When_Uid_Is_Set()
        {
            Assert.ThrowsException<InvalidOperationException>(() => _stack.Taxonomy(_fixture.Create<string>()).Query());
        }

        [TestMethod]
        public void Localize_When_Api_Returns_400_Returns_Unsuccessful_Response()
        {
            var httpMsg = MockResponse.Create(HttpStatusCode.BadRequest, null, "{\"error_message\":\"Invalid locale\",\"error_code\":400}");
            var badResponse = new ContentstackResponse(httpMsg, new JsonSerializerOptions());
            var client = new ContentstackClient();
            client.ContentstackPipeline.ReplaceHandler(new MockHttpHandler(badResponse));
            client.contentstackOptions.Authtoken = _fixture.Create<string>();
            var stack = new Stack(client, _fixture.Create<string>());
            string uid = _fixture.Create<string>();

            ContentstackResponse response = stack.Taxonomy(uid).Localize(_fixture.Create<TaxonomyModel>());

            Assert.IsFalse(response.IsSuccessStatusCode);
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        #region Taxonomy publish / unlocalize

        private const string PublishAck = "{\"notice\":\"Your publish request is accepted.\",\"job_id\":\"job_1\"}";

        /// <summary>
        /// Records the method, URI, headers and body of every outgoing request (the shared
        /// MockHttpHandler keeps only the URI and headers) and answers with a canned response.
        /// </summary>
        private sealed class RecordingHandler : IPipelineHandler
        {
            private readonly ContentstackResponse _response;

            public RecordingHandler(ContentstackResponse response)
            {
                _response = response;
            }

            public ILogManager LogManager { get; set; }
            public IPipelineHandler InnerHandler { get; set; }
            public int RequestCount { get; private set; }
            public string Method { get; private set; }
            public Uri Uri { get; private set; }
            public IDictionary<string, string> Headers { get; private set; }
            public string Body { get; private set; }
            public List<KeyValuePair<string, string>> Query { get; private set; }

            public string Path
            {
                get { return Uri.AbsolutePath; }
            }

            private void Record(IExecutionContext executionContext)
            {
                var service = (Contentstack.Management.Core.Services.ContentstackService)executionContext.RequestContext.service;
                // The request the pipeline would really send: path and query come from its URI.
                var httpRequest = service.CreateHttpRequest(null, executionContext.RequestContext.config);
                RequestCount++;
                Method = service.HttpMethod;
                Uri = httpRequest.RequestUri;
                Headers = new Dictionary<string, string>(service.Headers, StringComparer.OrdinalIgnoreCase);
                Body = service.ByteContent == null ? null : System.Text.Encoding.UTF8.GetString(service.ByteContent);
                Query = ParseQuery(httpRequest.RequestUri.Query);
                executionContext.ResponseContext.httpResponse = _response;
                service.OnResponse(_response, executionContext.RequestContext.config);
            }

            private static List<KeyValuePair<string, string>> ParseQuery(string query)
            {
                var pairs = new List<KeyValuePair<string, string>>();
                foreach (var part in query.TrimStart('?').Split(new[] { '&' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    var kv = part.Split(new[] { '=' }, 2);
                    pairs.Add(new KeyValuePair<string, string>(System.Net.WebUtility.UrlDecode(kv[0]), kv.Length > 1 ? System.Net.WebUtility.UrlDecode(kv[1]) : string.Empty));
                }
                return pairs;
            }

            public void InvokeSync(IExecutionContext executionContext, bool addAcceptMediaHeader = false, string apiVersion = null)
            {
                Record(executionContext);
            }

            public Task<T> InvokeAsync<T>(IExecutionContext executionContext, bool addAcceptMediaHeader = false, string apiVersion = null)
            {
                Record(executionContext);
                return Task.FromResult((T)executionContext.ResponseContext.httpResponse);
            }
        }

        private Stack NewStack(HttpStatusCode status, string body, out RecordingHandler handler, string branchUid = null)
        {
            var httpMsg = MockResponse.Create(status, null, body);
            handler = new RecordingHandler(new ContentstackResponse(httpMsg, new JsonSerializerOptions()));
            var client = new ContentstackClient();
            client.ContentstackPipeline.ReplaceHandler(handler);
            client.contentstackOptions.Authtoken = _fixture.Create<string>();
            return new Stack(client, _fixture.Create<string>(), null, branchUid);
        }

        private static TaxonomyPublishModel PublishModel(string uid = "tax_1", string locale = "en-us", string environment = "production")
        {
            return new TaxonomyPublishModel
            {
                Locales = new List<string> { locale },
                Environments = new List<string> { environment },
                Items = new List<TaxonomyPublishItem> { new TaxonomyPublishItem { Uid = uid } }
            };
        }

        private static string QueryValue(RecordingHandler handler, string key)
        {
            return handler.Query.Where(p => p.Key == key).Select(p => p.Value).SingleOrDefault();
        }

        [TestMethod]
        public void Publish_Posts_Flat_Body_To_Taxonomies_Publish()
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler);

            ContentstackResponse response = stack.Taxonomy().Publish(PublishModel());

            Assert.AreEqual("POST", handler.Method);
            Assert.IsTrue(handler.Path.EndsWith("/taxonomies/publish"), handler.Path);
            using var doc = JsonDocument.Parse(handler.Body);
            var root = doc.RootElement;
            CollectionAssert.AreEquivalent(new[] { "locales", "environments", "items" }, root.EnumerateObject().Select(p => p.Name).ToArray());
            Assert.AreEqual("en-us", root.GetProperty("locales")[0].GetString());
            Assert.AreEqual("production", root.GetProperty("environments")[0].GetString());
            Assert.AreEqual("tax_1", root.GetProperty("items")[0].GetProperty("uid").GetString());
            Assert.IsTrue(response.IsSuccessStatusCode);
            Assert.AreEqual(PublishAck, response.OpenResponse());
        }

        [TestMethod]
        public async Task Publish_Posts_Flat_Body_To_Taxonomies_Publish_Async()
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler);

            ContentstackResponse response = await stack.Taxonomy().PublishAsync(PublishModel());

            Assert.AreEqual("POST", handler.Method);
            Assert.IsTrue(handler.Path.EndsWith("/taxonomies/publish"), handler.Path);
            using var doc = JsonDocument.Parse(handler.Body);
            Assert.AreEqual("tax_1", doc.RootElement.GetProperty("items")[0].GetProperty("uid").GetString());
            Assert.IsFalse(doc.RootElement.TryGetProperty("taxonomy", out _));
            Assert.AreEqual(PublishAck, response.OpenResponse());
        }

        [TestMethod]
        public void Publish_Multiple_Locales_And_Environments_Sends_One_Request()
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler);
            var model = new TaxonomyPublishModel
            {
                Locales = new List<string> { "en-us", "fr-fr", "de-de" },
                Environments = new List<string> { "production", "staging" },
                Items = new List<TaxonomyPublishItem> { new TaxonomyPublishItem { Uid = "tax_1" }, new TaxonomyPublishItem { Uid = "tax_2" } }
            };

            stack.Taxonomy().Publish(model);

            Assert.AreEqual(1, handler.RequestCount);
            using var doc = JsonDocument.Parse(handler.Body);
            var root = doc.RootElement;
            CollectionAssert.AreEqual(new[] { "en-us", "fr-fr", "de-de" }, root.GetProperty("locales").EnumerateArray().Select(e => e.GetString()).ToArray());
            CollectionAssert.AreEqual(new[] { "production", "staging" }, root.GetProperty("environments").EnumerateArray().Select(e => e.GetString()).ToArray());
            CollectionAssert.AreEqual(new[] { "tax_1", "tax_2" }, root.GetProperty("items").EnumerateArray().Select(e => e.GetProperty("uid").GetString()).ToArray());
        }

        [TestMethod]
        public void Publish_Sends_Branch_As_Header_Only()
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler);
            var model = PublishModel();
            model.Branch = "feature_branch";

            stack.Taxonomy().Publish(model);

            Assert.AreEqual("feature_branch", handler.Headers["branch"]);
            Assert.IsFalse(handler.Body.Contains("branch"));
            Assert.AreEqual(0, handler.Query.Count);
        }

        [TestMethod]
        public async Task Publish_Sends_Branch_As_Header_Only_Async()
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler);
            var model = PublishModel();
            model.Branch = "feature_branch";

            await stack.Taxonomy().PublishAsync(model);

            Assert.AreEqual("feature_branch", handler.Headers["branch"]);
            Assert.IsFalse(handler.Body.Contains("branch"));
            Assert.AreEqual(0, handler.Query.Count);
        }

        // S3 with a stack that already has a branch: ContentstackService injects the stack's branch header
        [TestMethod]
        public void Publish_Model_Branch_Overrides_Stack_Branch_Header()
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler, "stack_branch");
            var model = PublishModel();
            model.Branch = "model_branch";

            stack.Taxonomy().Publish(model);

            Assert.AreEqual("model_branch", handler.Headers["branch"]);
            Assert.AreEqual(1, handler.Headers.Keys.Count(k => string.Equals(k, "branch", StringComparison.OrdinalIgnoreCase)));
            Assert.IsFalse(handler.Body.Contains("branch"));
        }

        [TestMethod]
        public void Publish_Keeps_Stack_Branch_Header_When_Model_Branch_Is_Null()
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler, "stack_branch");

            stack.Taxonomy().Publish(PublishModel());

            Assert.AreEqual("stack_branch", handler.Headers["branch"]);
            Assert.IsFalse(handler.Body.Contains("branch"));
        }

        [TestMethod]
        public void Publish_Surfaces_Taxonomy_Unauthorized_Untouched()
        {
            const string body = "{\"error_message\":\"Taxonomy publish is not authorized.\",\"error_code\":\"TAXONOMY_UNAUTHORIZED\"}";
            var stack = NewStack(HttpStatusCode.Forbidden, body, out _);

            ContentstackResponse response = stack.Taxonomy().Publish(PublishModel());

            Assert.IsFalse(response.IsSuccessStatusCode);
            Assert.AreEqual(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.AreEqual(body, response.OpenResponse());
        }

        [TestMethod]
        public async Task Publish_Surfaces_Taxonomy_Unauthorized_Untouched_Async()
        {
            const string body = "{\"error_message\":\"Taxonomy publish is not authorized.\",\"error_code\":\"TAXONOMY_UNAUTHORIZED\"}";
            var stack = NewStack(HttpStatusCode.Forbidden, body, out _);

            ContentstackResponse response = await stack.Taxonomy().PublishAsync(PublishModel());

            Assert.IsFalse(response.IsSuccessStatusCode);
            Assert.AreEqual(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.AreEqual(body, response.OpenResponse());
        }

        [TestMethod]
        public void Publish_Surfaces_Not_Localized_Untouched()
        {
            const string body = "{\"error_message\":\"Taxonomy is not localized in the requested locale.\",\"error_code\":\"NOT_LOCALIZED\"}";
            var stack = NewStack((HttpStatusCode)422, body, out _);

            ContentstackResponse response = stack.Taxonomy().Publish(PublishModel());

            Assert.IsFalse(response.IsSuccessStatusCode);
            Assert.AreEqual((HttpStatusCode)422, response.StatusCode);
            Assert.AreEqual(body, response.OpenResponse());
        }

        [TestMethod]
        public async Task Publish_Surfaces_Not_Localized_Untouched_Async()
        {
            const string body = "{\"error_message\":\"Taxonomy is not localized in the requested locale.\",\"error_code\":\"NOT_LOCALIZED\"}";
            var stack = NewStack((HttpStatusCode)422, body, out _);

            ContentstackResponse response = await stack.Taxonomy().PublishAsync(PublishModel());

            Assert.IsFalse(response.IsSuccessStatusCode);
            Assert.AreEqual((HttpStatusCode)422, response.StatusCode);
            Assert.AreEqual(body, response.OpenResponse());
        }

        [TestMethod]
        public void Unlocalize_Sends_Delete_With_Locale_Query_And_Does_Not_Parse_Empty_204()
        {
            var stack = NewStack(HttpStatusCode.NoContent, string.Empty, out var handler);

            ContentstackResponse response = stack.Taxonomy("tax_1").Unlocalize("fr-fr");

            Assert.AreEqual("DELETE", handler.Method);
            Assert.IsTrue(handler.Path.EndsWith("/taxonomies/tax_1"), handler.Path);
            Assert.AreEqual("fr-fr", QueryValue(handler, "locale"));
            Assert.AreEqual(HttpStatusCode.NoContent, response.StatusCode);
            Assert.IsTrue(response.IsSuccessStatusCode);
            Assert.AreEqual(string.Empty, response.OpenResponse());
        }

        [TestMethod]
        public async Task Unlocalize_Sends_Delete_With_Locale_Query_And_Does_Not_Parse_Empty_204_Async()
        {
            var stack = NewStack(HttpStatusCode.NoContent, string.Empty, out var handler);

            ContentstackResponse response = await stack.Taxonomy("tax_1").UnlocalizeAsync("fr-fr");

            Assert.AreEqual("DELETE", handler.Method);
            Assert.IsTrue(handler.Path.EndsWith("/taxonomies/tax_1"), handler.Path);
            Assert.AreEqual("fr-fr", QueryValue(handler, "locale"));
            Assert.AreEqual(HttpStatusCode.NoContent, response.StatusCode);
            Assert.AreEqual(string.Empty, response.OpenResponse());
        }

        // The locale is required and must be a plain code: a blank or unsafe one would put a different request
        // on the wire (the locale is not URL-encoded), e.g. a whole-taxonomy DELETE.
        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("   ")]
        [DataRow("#hi-in")]
        [DataRow("#")]
        [DataRow("&x")]
        [DataRow("x&force=true")]
        [DataRow(" fr-fr ")]
        [DataRow("hi in")]
        public void Unlocalize_Throws_When_Locale_Is_Blank(string locale)
        {
            var stack = NewStack(HttpStatusCode.NoContent, string.Empty, out var handler);

            var ex = Assert.ThrowsException<ArgumentException>(() => stack.Taxonomy("tax_1").Unlocalize(locale));

            Assert.AreEqual("locale", ex.ParamName);
            StringAssert.Contains(ex.Message, CSConstants.LocaleRequired);
            Assert.AreEqual(0, handler.RequestCount);
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("   ")]
        [DataRow("#hi-in")]
        [DataRow("#")]
        [DataRow("&x")]
        [DataRow("x&force=true")]
        [DataRow(" fr-fr ")]
        [DataRow("hi in")]
        public async Task Unlocalize_Throws_When_Locale_Is_Blank_Async(string locale)
        {
            var stack = NewStack(HttpStatusCode.NoContent, string.Empty, out var handler);

            var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(() => stack.Taxonomy("tax_1").UnlocalizeAsync(locale));

            Assert.AreEqual("locale", ex.ParamName);
            StringAssert.Contains(ex.Message, CSConstants.LocaleRequired);
            Assert.AreEqual(0, handler.RequestCount);
        }

        [TestMethod]
        [DataRow("hi-in")]
        [DataRow("en-us")]
        [DataRow("pt_BR")]
        [DataRow("zh-Hans")]
        public void Unlocalize_Sends_Valid_Locale_Codes(string locale)
        {
            var stack = NewStack(HttpStatusCode.NoContent, string.Empty, out var handler);

            stack.Taxonomy("tax_1").Unlocalize(locale);

            Assert.AreEqual(1, handler.RequestCount);
            Assert.AreEqual("DELETE", handler.Method);
            Assert.AreEqual(locale, QueryValue(handler, "locale"));
        }

        // Guard order matches the other methods: login first, then uid, then the arguments.
        [TestMethod]
        public void Unlocalize_Checks_Login_Before_Locale()
        {
            // Stack.Taxonomy() itself needs a login, so log out after building the model.
            var taxonomy = _stack.Taxonomy("tax_1");
            _stack.client.contentstackOptions.Authtoken = null;

            var ex = Assert.ThrowsException<InvalidOperationException>(() => taxonomy.Unlocalize(null));

            Assert.AreEqual(CSConstants.YouAreNotLoggedIn, ex.Message);
        }

        [TestMethod]
        public async Task Unlocalize_Checks_Login_Before_Locale_Async()
        {
            var taxonomy = _stack.Taxonomy("tax_1");
            _stack.client.contentstackOptions.Authtoken = null;

            var ex = await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => taxonomy.UnlocalizeAsync(null));

            Assert.AreEqual(CSConstants.YouAreNotLoggedIn, ex.Message);
        }

        [TestMethod]
        public void Unlocalize_Checks_Uid_Before_Locale()
        {
            var ex = Assert.ThrowsException<ArgumentException>(() => _stack.Taxonomy().Unlocalize(null));

            Assert.AreEqual("uid", ex.ParamName);
        }

        [TestMethod]
        public async Task Unlocalize_Checks_Uid_Before_Locale_Async()
        {
            var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(() => _stack.Taxonomy().UnlocalizeAsync(null));

            Assert.AreEqual("uid", ex.ParamName);
        }

        [TestMethod]
        public void Publish_Items_Carry_Uid_Only_Never_Term_Uid()
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler);

            stack.Taxonomy().Publish(PublishModel());

            using var doc = JsonDocument.Parse(handler.Body);
            foreach (var item in doc.RootElement.GetProperty("items").EnumerateArray())
            {
                CollectionAssert.AreEqual(new[] { "uid" }, item.EnumerateObject().Select(p => p.Name).ToArray());
            }
            Assert.IsFalse(handler.Body.Contains("term_uid"));
        }

        // A null element in Items must not become a NullReferenceException; it is sent as {"uid":null} and the API rejects it.
        [TestMethod]
        public void Publish_With_Null_Item_Sends_Null_Uid_And_Does_Not_Throw()
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler);
            var model = PublishModel();
            model.Items = new List<TaxonomyPublishItem> { null };

            stack.Taxonomy().Publish(model);

            Assert.AreEqual(1, handler.RequestCount);
            using var doc = JsonDocument.Parse(handler.Body);
            var item = doc.RootElement.GetProperty("items")[0];
            Assert.AreEqual(JsonValueKind.Null, item.GetProperty("uid").ValueKind);
        }

        // Guard order for Publish: login, then collection-level, then Branch, then the service's null-model check.
        // A uid-bound taxonomy with a bad Branch, logged out, trips every guard, so only the first one can be the answer.
        private static TaxonomyPublishModel PublishModelWithBadBranch()
        {
            var model = PublishModel();
            model.Branch = "a\nb";
            return model;
        }

        [TestMethod]
        public void Publish_Checks_Login_Before_Other_Guards()
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler);
            var taxonomy = stack.Taxonomy("tax_1");
            stack.client.contentstackOptions.Authtoken = null;

            var ex = Assert.ThrowsException<InvalidOperationException>(() => taxonomy.Publish(PublishModelWithBadBranch()));

            Assert.AreEqual(CSConstants.YouAreNotLoggedIn, ex.Message);
            Assert.AreEqual(0, handler.RequestCount);
        }

        [TestMethod]
        public async Task Publish_Checks_Login_Before_Other_Guards_Async()
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler);
            var taxonomy = stack.Taxonomy("tax_1");
            stack.client.contentstackOptions.Authtoken = null;

            var ex = await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => taxonomy.PublishAsync(PublishModelWithBadBranch()));

            Assert.AreEqual(CSConstants.YouAreNotLoggedIn, ex.Message);
            Assert.AreEqual(0, handler.RequestCount);
        }

        [TestMethod]
        public void Publish_Checks_Collection_Level_Before_Branch()
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler);

            var ex = Assert.ThrowsException<InvalidOperationException>(() => stack.Taxonomy("tax_1").Publish(PublishModelWithBadBranch()));

            Assert.AreEqual(CSConstants.OperationNotAllowedOnModel, ex.Message);
            Assert.AreEqual(0, handler.RequestCount);
        }

        [TestMethod]
        public async Task Publish_Checks_Collection_Level_Before_Branch_Async()
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler);

            var ex = await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => stack.Taxonomy("tax_1").PublishAsync(PublishModelWithBadBranch()));

            Assert.AreEqual(CSConstants.OperationNotAllowedOnModel, ex.Message);
            Assert.AreEqual(0, handler.RequestCount);
        }

        [TestMethod]
        public void Publish_Throws_When_Model_Is_Null()
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler);

            var ex = Assert.ThrowsException<ArgumentNullException>(() => stack.Taxonomy().Publish(null));

            Assert.AreEqual("model", ex.ParamName);
            StringAssert.StartsWith(ex.Message, CSConstants.PublishDetailsRequired);
            Assert.AreEqual(0, handler.RequestCount);
        }

        [TestMethod]
        public async Task Publish_Throws_When_Model_Is_Null_Async()
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler);

            var ex = await Assert.ThrowsExceptionAsync<ArgumentNullException>(() => stack.Taxonomy().PublishAsync(null));

            Assert.AreEqual("model", ex.ParamName);
            StringAssert.StartsWith(ex.Message, CSConstants.PublishDetailsRequired);
            Assert.AreEqual(0, handler.RequestCount);
        }

        // S10 (publish is collection-level only)
        [TestMethod]
        public void Publish_Throws_When_Taxonomy_Is_Uid_Bound()
        {
            var ex = Assert.ThrowsException<InvalidOperationException>(() => _stack.Taxonomy(_fixture.Create<string>()).Publish(PublishModel()));

            Assert.AreEqual(CSConstants.OperationNotAllowedOnModel, ex.Message);
        }

        [TestMethod]
        public async Task Publish_Throws_When_Taxonomy_Is_Uid_Bound_Async()
        {
            var ex = await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => _stack.Taxonomy(_fixture.Create<string>()).PublishAsync(PublishModel()));

            Assert.AreEqual(CSConstants.OperationNotAllowedOnModel, ex.Message);
        }

        // S12 (unlocalize is instance-level only)
        [TestMethod]
        public void Unlocalize_Throws_When_Uid_Is_Missing()
        {
            var ex = Assert.ThrowsException<ArgumentException>(() => _stack.Taxonomy().Unlocalize("fr-fr"));

            Assert.AreEqual("uid", ex.ParamName);
            StringAssert.StartsWith(ex.Message, CSConstants.MissingUID);
        }

        [TestMethod]
        public async Task Unlocalize_Throws_When_Uid_Is_Missing_Async()
        {
            var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(() => _stack.Taxonomy().UnlocalizeAsync("fr-fr"));

            Assert.AreEqual("uid", ex.ParamName);
            StringAssert.StartsWith(ex.Message, CSConstants.MissingUID);
        }

        // S13 (empty-string uid is rejected exactly like a missing uid)
        [TestMethod]
        public void Unlocalize_Throws_When_Uid_Is_Empty_String()
        {
            var ex = Assert.ThrowsException<ArgumentException>(() => _stack.Taxonomy("").Unlocalize("fr-fr"));

            Assert.AreEqual("uid", ex.ParamName);
            StringAssert.StartsWith(ex.Message, CSConstants.MissingUID);
        }

        [TestMethod]
        public async Task Unlocalize_Throws_When_Uid_Is_Empty_String_Async()
        {
            var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(() => _stack.Taxonomy("").UnlocalizeAsync("fr-fr"));

            Assert.AreEqual("uid", ex.ParamName);
            StringAssert.StartsWith(ex.Message, CSConstants.MissingUID);
        }

        // Pins the existing, already-shipped behaviour of the protected Localize (ThrowIfUidEmpty).
        // It compiles green once the types exist; that is intended for this one regression pin.
        [TestMethod]
        public void Localize_Throws_When_Uid_Is_Empty_String()
        {
            Assert.ThrowsException<ArgumentException>(() => _stack.Taxonomy("").Localize(_fixture.Create<TaxonomyModel>()));
        }

        [TestMethod]
        public async Task Localize_Throws_When_Uid_Is_Empty_String_Async()
        {
            await Assert.ThrowsExceptionAsync<ArgumentException>(() => _stack.Taxonomy("").LocalizeAsync(_fixture.Create<TaxonomyModel>()));
        }

        [TestMethod]
        public void Publish_Throws_When_Taxonomy_Uid_Is_Empty_String()
        {
            var ex = Assert.ThrowsException<InvalidOperationException>(() => _stack.Taxonomy("").Publish(PublishModel()));

            Assert.AreEqual(CSConstants.OperationNotAllowedOnModel, ex.Message);
        }

        [TestMethod]
        public async Task Publish_Throws_When_Taxonomy_Uid_Is_Empty_String_Async()
        {
            var ex = await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => _stack.Taxonomy("").PublishAsync(PublishModel()));

            Assert.AreEqual(CSConstants.OperationNotAllowedOnModel, ex.Message);
        }

        // S14 (no client-side validation: empty lists are sent as given)
        [TestMethod]
        public void Publish_With_Empty_Lists_Sends_Them_As_Given()
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler);
            var model = new TaxonomyPublishModel
            {
                Locales = new List<string>(),
                Environments = new List<string>(),
                Items = new List<TaxonomyPublishItem>()
            };

            stack.Taxonomy().Publish(model);

            Assert.AreEqual(1, handler.RequestCount);
            using var doc = JsonDocument.Parse(handler.Body);
            foreach (var name in new[] { "locales", "environments", "items" })
            {
                Assert.AreEqual(JsonValueKind.Array, doc.RootElement.GetProperty(name).ValueKind);
                Assert.AreEqual(0, doc.RootElement.GetProperty(name).GetArrayLength());
            }
        }

        // S15 (the locale argument wins over a locale already in the caller's collection)
        [TestMethod]
        public void Unlocalize_Locale_Argument_Wins_Over_Collection_Locale()
        {
            var stack = NewStack(HttpStatusCode.NoContent, string.Empty, out var handler);
            var collection = new ParameterCollection();
            collection.Add("locale", "en-us");
            collection.Add("x_param", "x");

            stack.Taxonomy("tax_1").Unlocalize("fr-fr", collection);

            Assert.AreEqual(1, handler.Query.Count(p => p.Key == "locale"));
            Assert.AreEqual("fr-fr", QueryValue(handler, "locale"));
            Assert.AreEqual("x", QueryValue(handler, "x_param"));
        }

        [TestMethod]
        public async Task Unlocalize_Locale_Argument_Wins_Over_Collection_Locale_Async()
        {
            var stack = NewStack(HttpStatusCode.NoContent, string.Empty, out var handler);
            var collection = new ParameterCollection();
            collection.Add("locale", "en-us");

            await stack.Taxonomy("tax_1").UnlocalizeAsync("fr-fr", collection);

            Assert.AreEqual(1, handler.Query.Count(p => p.Key == "locale"));
            Assert.AreEqual("fr-fr", QueryValue(handler, "locale"));
        }

        // A whitespace-only model Branch is ignored, so the stack branch header stays.
        [TestMethod]
        public void Publish_Keeps_Stack_Branch_Header_When_Model_Branch_Is_Whitespace()
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler, "stack_branch");
            var model = PublishModel();
            model.Branch = "   ";

            stack.Taxonomy().Publish(model);

            Assert.AreEqual("stack_branch", handler.Headers["branch"]);
            Assert.IsFalse(handler.Body.Contains("branch"));
        }

        // A Branch with a control character would inject a header line, so it is rejected before any request.
        [TestMethod]
        [DataRow("main\r\nX-Evil: 1")]
        [DataRow("a\nb")]
        [DataRow("a\tb")]
        [DataRow("a\0b")]
        [DataRow("a\rb")]
        [DataRow("a\u007fb")]
        [DataRow("a\u0085b")]
        public void Publish_Throws_When_Branch_Contains_Control_Character(string branch)
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler);
            var model = PublishModel();
            model.Branch = branch;

            var ex = Assert.ThrowsException<ArgumentException>(() => stack.Taxonomy().Publish(model));

            Assert.AreEqual("Branch", ex.ParamName);
            StringAssert.StartsWith(ex.Message, CSConstants.BranchInvalid);
            Assert.AreEqual(0, handler.RequestCount);
        }

        [TestMethod]
        [DataRow("main\r\nX-Evil: 1")]
        [DataRow("a\nb")]
        [DataRow("a\tb")]
        [DataRow("a\0b")]
        [DataRow("a\rb")]
        [DataRow("a\u007fb")]
        [DataRow("a\u0085b")]
        public async Task Publish_Throws_When_Branch_Contains_Control_Character_Async(string branch)
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler);
            var model = PublishModel();
            model.Branch = branch;

            var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(() => stack.Taxonomy().PublishAsync(model));

            Assert.AreEqual("Branch", ex.ParamName);
            StringAssert.StartsWith(ex.Message, CSConstants.BranchInvalid);
            Assert.AreEqual(0, handler.RequestCount);
        }

        [TestMethod]
        [DataRow("main")]
        [DataRow("feature-1")]
        [DataRow("dev_2")]
        public void Publish_Sends_Valid_Branch_Unchanged(string branch)
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler);
            var model = PublishModel();
            model.Branch = branch;

            stack.Taxonomy().Publish(model);

            Assert.AreEqual(1, handler.RequestCount);
            Assert.AreEqual(branch, handler.Headers["branch"]);
        }

        [TestMethod]
        [DataRow("main")]
        [DataRow("feature-1")]
        [DataRow("dev_2")]
        public async Task Publish_Sends_Valid_Branch_Unchanged_Async(string branch)
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler);
            var model = PublishModel();
            model.Branch = branch;

            await stack.Taxonomy().PublishAsync(model);

            Assert.AreEqual(1, handler.RequestCount);
            Assert.AreEqual(branch, handler.Headers["branch"]);
        }

        // S16 (isolation)
        [TestMethod]
        public void Publish_Branch_Header_And_Params_Do_Not_Leak_Into_The_Next_Call()
        {
            var stack = NewStack(HttpStatusCode.OK, PublishAck, out var handler);
            var first = PublishModel("tax_1");
            first.Branch = "feature_branch";
            var collection = new ParameterCollection();
            collection.Add("x_param", "x");

            stack.Taxonomy().Publish(first, collection);
            Assert.AreEqual("feature_branch", handler.Headers["branch"]);
            Assert.AreEqual("x", QueryValue(handler, "x_param"));

            stack.Taxonomy().Publish(PublishModel("tax_2"));

            Assert.AreEqual(2, handler.RequestCount);
            Assert.IsFalse(handler.Headers.ContainsKey("branch"));
            Assert.AreEqual(0, handler.Query.Count);
            using var doc = JsonDocument.Parse(handler.Body);
            Assert.AreEqual("tax_2", doc.RootElement.GetProperty("items")[0].GetProperty("uid").GetString());
            Assert.AreEqual(1, doc.RootElement.GetProperty("items").GetArrayLength());
        }

        // S17, S18 (absence: no api_version, no scheduled_at)
        [TestMethod]
        public void TaxonomyPublishModel_Exposes_Only_Locales_Environments_Items_And_Branch()
        {
            var names = typeof(TaxonomyPublishModel).GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(p => p.Name).ToArray();

            CollectionAssert.AreEquivalent(new[] { "Locales", "Environments", "Items", "Branch" }, names);
            Assert.AreEqual(0, typeof(TaxonomyPublishModel).GetFields(BindingFlags.Public | BindingFlags.Instance).Length);
            CollectionAssert.AreEquivalent(new[] { "Uid" }, typeof(TaxonomyPublishItem).GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(p => p.Name).ToArray());
        }

        [TestMethod]
        public void Publish_Methods_Accept_No_Api_Version_Or_Scheduled_At_Parameter()
        {
            foreach (var name in new[] { "Publish", "PublishAsync" })
            {
                MethodInfo method = typeof(Taxonomy).GetMethod(name);
                Assert.IsNotNull(method, name);
                CollectionAssert.AreEqual(new[] { "model", "collection" }, method.GetParameters().Select(p => p.Name).ToArray());
            }
        }

        // ---- Unpublish: same request shape as Publish, to /taxonomies/unpublish ----

        private const string UnpublishAck = "{\"notice\":\"Your unpublish request is accepted.\",\"job_id\":\"job_2\"}";

        [TestMethod]
        public void Unpublish_Posts_Flat_Body_To_Taxonomies_Unpublish()
        {
            var stack = NewStack(HttpStatusCode.OK, UnpublishAck, out var handler);

            ContentstackResponse response = stack.Taxonomy().Unpublish(PublishModel());

            Assert.AreEqual("POST", handler.Method);
            Assert.IsTrue(handler.Path.EndsWith("/taxonomies/unpublish"), handler.Path);
            using var doc = JsonDocument.Parse(handler.Body);
            var root = doc.RootElement;
            CollectionAssert.AreEquivalent(new[] { "locales", "environments", "items" }, root.EnumerateObject().Select(p => p.Name).ToArray());
            Assert.AreEqual("en-us", root.GetProperty("locales")[0].GetString());
            Assert.AreEqual("production", root.GetProperty("environments")[0].GetString());
            Assert.AreEqual("tax_1", root.GetProperty("items")[0].GetProperty("uid").GetString());
            Assert.IsTrue(response.IsSuccessStatusCode);
            Assert.AreEqual(UnpublishAck, response.OpenResponse());
        }

        [TestMethod]
        public async Task Unpublish_Posts_Flat_Body_To_Taxonomies_Unpublish_Async()
        {
            var stack = NewStack(HttpStatusCode.OK, UnpublishAck, out var handler);

            ContentstackResponse response = await stack.Taxonomy().UnpublishAsync(PublishModel());

            Assert.AreEqual("POST", handler.Method);
            Assert.IsTrue(handler.Path.EndsWith("/taxonomies/unpublish"), handler.Path);
            using var doc = JsonDocument.Parse(handler.Body);
            Assert.AreEqual("tax_1", doc.RootElement.GetProperty("items")[0].GetProperty("uid").GetString());
            Assert.IsFalse(doc.RootElement.TryGetProperty("taxonomy", out _));
            Assert.AreEqual(UnpublishAck, response.OpenResponse());
        }

        [TestMethod]
        public void Unpublish_Multiple_Locales_And_Environments_Sends_One_Request()
        {
            var stack = NewStack(HttpStatusCode.OK, UnpublishAck, out var handler);
            var model = new TaxonomyPublishModel
            {
                Locales = new List<string> { "en-us", "fr-fr", "de-de" },
                Environments = new List<string> { "production", "staging" },
                Items = new List<TaxonomyPublishItem> { new TaxonomyPublishItem { Uid = "tax_1" }, new TaxonomyPublishItem { Uid = "tax_2" } }
            };

            stack.Taxonomy().Unpublish(model);

            Assert.AreEqual(1, handler.RequestCount);
            using var doc = JsonDocument.Parse(handler.Body);
            var root = doc.RootElement;
            CollectionAssert.AreEqual(new[] { "en-us", "fr-fr", "de-de" }, root.GetProperty("locales").EnumerateArray().Select(e => e.GetString()).ToArray());
            CollectionAssert.AreEqual(new[] { "production", "staging" }, root.GetProperty("environments").EnumerateArray().Select(e => e.GetString()).ToArray());
            CollectionAssert.AreEqual(new[] { "tax_1", "tax_2" }, root.GetProperty("items").EnumerateArray().Select(e => e.GetProperty("uid").GetString()).ToArray());
        }

        [TestMethod]
        public void Unpublish_Sends_Branch_As_Header_Only()
        {
            var stack = NewStack(HttpStatusCode.OK, UnpublishAck, out var handler);
            var model = PublishModel();
            model.Branch = "feature_branch";

            stack.Taxonomy().Unpublish(model);

            Assert.AreEqual("feature_branch", handler.Headers["branch"]);
            Assert.IsFalse(handler.Body.Contains("branch"));
            Assert.AreEqual(0, handler.Query.Count);
        }

        [TestMethod]
        public async Task Unpublish_Sends_Branch_As_Header_Only_Async()
        {
            var stack = NewStack(HttpStatusCode.OK, UnpublishAck, out var handler);
            var model = PublishModel();
            model.Branch = "feature_branch";

            await stack.Taxonomy().UnpublishAsync(model);

            Assert.AreEqual("feature_branch", handler.Headers["branch"]);
            Assert.IsFalse(handler.Body.Contains("branch"));
            Assert.AreEqual(0, handler.Query.Count);
        }

        [TestMethod]
        public void Unpublish_Keeps_Stack_Branch_Header_When_Model_Branch_Is_Null()
        {
            var stack = NewStack(HttpStatusCode.OK, UnpublishAck, out var handler, "stack_branch");

            stack.Taxonomy().Unpublish(PublishModel());

            Assert.AreEqual("stack_branch", handler.Headers["branch"]);
        }

        [TestMethod]
        public void Unpublish_Model_Branch_Overrides_Stack_Branch_Header()
        {
            var stack = NewStack(HttpStatusCode.OK, UnpublishAck, out var handler, "stack_branch");
            var model = PublishModel();
            model.Branch = "model_branch";

            stack.Taxonomy().Unpublish(model);

            Assert.AreEqual("model_branch", handler.Headers["branch"]);
        }

        [TestMethod]
        public void Unpublish_Surfaces_Taxonomy_Unauthorized_Untouched()
        {
            const string body = "{\"error_message\":\"Taxonomy unpublish is not authorized.\",\"error_code\":\"TAXONOMY_UNAUTHORIZED\"}";
            var stack = NewStack(HttpStatusCode.Forbidden, body, out _);

            ContentstackResponse response = stack.Taxonomy().Unpublish(PublishModel());

            Assert.IsFalse(response.IsSuccessStatusCode);
            Assert.AreEqual(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.AreEqual(body, response.OpenResponse());
        }

        [TestMethod]
        public async Task Unpublish_Surfaces_Taxonomy_Unauthorized_Untouched_Async()
        {
            const string body = "{\"error_message\":\"Taxonomy unpublish is not authorized.\",\"error_code\":\"TAXONOMY_UNAUTHORIZED\"}";
            var stack = NewStack(HttpStatusCode.Forbidden, body, out _);

            ContentstackResponse response = await stack.Taxonomy().UnpublishAsync(PublishModel());

            Assert.IsFalse(response.IsSuccessStatusCode);
            Assert.AreEqual(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.AreEqual(body, response.OpenResponse());
        }

        [TestMethod]
        public void Unpublish_Items_Carry_Uid_Only_Never_Term_Uid()
        {
            var stack = NewStack(HttpStatusCode.OK, UnpublishAck, out var handler);

            stack.Taxonomy().Unpublish(PublishModel());

            using var doc = JsonDocument.Parse(handler.Body);
            foreach (var item in doc.RootElement.GetProperty("items").EnumerateArray())
            {
                CollectionAssert.AreEqual(new[] { "uid" }, item.EnumerateObject().Select(p => p.Name).ToArray());
            }
            Assert.IsFalse(handler.Body.Contains("term_uid"));
        }

        [TestMethod]
        public void Unpublish_With_Empty_Lists_Sends_Them_As_Given()
        {
            var stack = NewStack(HttpStatusCode.OK, UnpublishAck, out var handler);
            var model = new TaxonomyPublishModel
            {
                Locales = new List<string>(),
                Environments = new List<string>(),
                Items = new List<TaxonomyPublishItem>()
            };

            stack.Taxonomy().Unpublish(model);

            Assert.AreEqual(1, handler.RequestCount);
            using var doc = JsonDocument.Parse(handler.Body);
            foreach (var name in new[] { "locales", "environments", "items" })
            {
                Assert.AreEqual(JsonValueKind.Array, doc.RootElement.GetProperty(name).ValueKind);
                Assert.AreEqual(0, doc.RootElement.GetProperty(name).GetArrayLength());
            }
        }

        // Guard order for Unpublish matches Publish: login, then collection-level, then Branch, then the service's null-model check.
        [TestMethod]
        public void Unpublish_Checks_Login_Before_Other_Guards()
        {
            var stack = NewStack(HttpStatusCode.OK, UnpublishAck, out var handler);
            var taxonomy = stack.Taxonomy("tax_1");
            stack.client.contentstackOptions.Authtoken = null;

            var ex = Assert.ThrowsException<InvalidOperationException>(() => taxonomy.Unpublish(PublishModelWithBadBranch()));

            Assert.AreEqual(CSConstants.YouAreNotLoggedIn, ex.Message);
            Assert.AreEqual(0, handler.RequestCount);
        }

        [TestMethod]
        public async Task Unpublish_Checks_Login_Before_Other_Guards_Async()
        {
            var stack = NewStack(HttpStatusCode.OK, UnpublishAck, out var handler);
            var taxonomy = stack.Taxonomy("tax_1");
            stack.client.contentstackOptions.Authtoken = null;

            var ex = await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => taxonomy.UnpublishAsync(PublishModelWithBadBranch()));

            Assert.AreEqual(CSConstants.YouAreNotLoggedIn, ex.Message);
            Assert.AreEqual(0, handler.RequestCount);
        }

        [TestMethod]
        public void Unpublish_Checks_Collection_Level_Before_Branch()
        {
            var stack = NewStack(HttpStatusCode.OK, UnpublishAck, out var handler);

            var ex = Assert.ThrowsException<InvalidOperationException>(() => stack.Taxonomy("tax_1").Unpublish(PublishModelWithBadBranch()));

            Assert.AreEqual(CSConstants.OperationNotAllowedOnModel, ex.Message);
            Assert.AreEqual(0, handler.RequestCount);
        }

        [TestMethod]
        public async Task Unpublish_Checks_Collection_Level_Before_Branch_Async()
        {
            var stack = NewStack(HttpStatusCode.OK, UnpublishAck, out var handler);

            var ex = await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => stack.Taxonomy("tax_1").UnpublishAsync(PublishModelWithBadBranch()));

            Assert.AreEqual(CSConstants.OperationNotAllowedOnModel, ex.Message);
            Assert.AreEqual(0, handler.RequestCount);
        }

        [TestMethod]
        public void Unpublish_Throws_When_Model_Is_Null()
        {
            var stack = NewStack(HttpStatusCode.OK, UnpublishAck, out var handler);

            var ex = Assert.ThrowsException<ArgumentNullException>(() => stack.Taxonomy().Unpublish(null));

            Assert.AreEqual("model", ex.ParamName);
            StringAssert.StartsWith(ex.Message, CSConstants.PublishDetailsRequired);
            Assert.AreEqual(0, handler.RequestCount);
        }

        [TestMethod]
        public async Task Unpublish_Throws_When_Model_Is_Null_Async()
        {
            var stack = NewStack(HttpStatusCode.OK, UnpublishAck, out var handler);

            var ex = await Assert.ThrowsExceptionAsync<ArgumentNullException>(() => stack.Taxonomy().UnpublishAsync(null));

            Assert.AreEqual("model", ex.ParamName);
            StringAssert.StartsWith(ex.Message, CSConstants.PublishDetailsRequired);
            Assert.AreEqual(0, handler.RequestCount);
        }

        [TestMethod]
        public void Unpublish_Throws_When_Taxonomy_Is_Uid_Bound()
        {
            var ex = Assert.ThrowsException<InvalidOperationException>(() => _stack.Taxonomy(_fixture.Create<string>()).Unpublish(PublishModel()));

            Assert.AreEqual(CSConstants.OperationNotAllowedOnModel, ex.Message);
        }

        [TestMethod]
        public async Task Unpublish_Throws_When_Taxonomy_Is_Uid_Bound_Async()
        {
            var ex = await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => _stack.Taxonomy(_fixture.Create<string>()).UnpublishAsync(PublishModel()));

            Assert.AreEqual(CSConstants.OperationNotAllowedOnModel, ex.Message);
        }

        [TestMethod]
        public void Unpublish_Throws_When_Taxonomy_Uid_Is_Empty_String()
        {
            var ex = Assert.ThrowsException<InvalidOperationException>(() => _stack.Taxonomy("").Unpublish(PublishModel()));

            Assert.AreEqual(CSConstants.OperationNotAllowedOnModel, ex.Message);
        }

        [TestMethod]
        public async Task Unpublish_Throws_When_Taxonomy_Uid_Is_Empty_String_Async()
        {
            var ex = await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => _stack.Taxonomy("").UnpublishAsync(PublishModel()));

            Assert.AreEqual(CSConstants.OperationNotAllowedOnModel, ex.Message);
        }

        [TestMethod]
        [DataRow("main\r\nX-Evil: 1")]
        [DataRow("a\nb")]
        [DataRow("a\tb")]
        [DataRow("a\0b")]
        [DataRow("a\rb")]
        [DataRow("a\u007fb")]
        [DataRow("a\u0085b")]
        public void Unpublish_Throws_When_Branch_Contains_Control_Character(string branch)
        {
            var stack = NewStack(HttpStatusCode.OK, UnpublishAck, out var handler);
            var model = PublishModel();
            model.Branch = branch;

            var ex = Assert.ThrowsException<ArgumentException>(() => stack.Taxonomy().Unpublish(model));

            Assert.AreEqual("Branch", ex.ParamName);
            StringAssert.StartsWith(ex.Message, CSConstants.BranchInvalid);
            Assert.AreEqual(0, handler.RequestCount);
        }

        [TestMethod]
        [DataRow("main\r\nX-Evil: 1")]
        [DataRow("a\nb")]
        [DataRow("a\tb")]
        [DataRow("a\0b")]
        [DataRow("a\rb")]
        [DataRow("a\u007fb")]
        [DataRow("a\u0085b")]
        public async Task Unpublish_Throws_When_Branch_Contains_Control_Character_Async(string branch)
        {
            var stack = NewStack(HttpStatusCode.OK, UnpublishAck, out var handler);
            var model = PublishModel();
            model.Branch = branch;

            var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(() => stack.Taxonomy().UnpublishAsync(model));

            Assert.AreEqual("Branch", ex.ParamName);
            StringAssert.StartsWith(ex.Message, CSConstants.BranchInvalid);
            Assert.AreEqual(0, handler.RequestCount);
        }

        [TestMethod]
        public void Unpublish_Branch_Header_And_Params_Do_Not_Leak_Into_The_Next_Call()
        {
            var stack = NewStack(HttpStatusCode.OK, UnpublishAck, out var handler);
            var first = PublishModel("tax_1");
            first.Branch = "feature_branch";
            var collection = new ParameterCollection();
            collection.Add("x_param", "x");

            stack.Taxonomy().Unpublish(first, collection);
            Assert.AreEqual("feature_branch", handler.Headers["branch"]);
            Assert.AreEqual("x", QueryValue(handler, "x_param"));

            stack.Taxonomy().Unpublish(PublishModel("tax_2"));

            Assert.AreEqual(2, handler.RequestCount);
            Assert.IsFalse(handler.Headers.ContainsKey("branch"));
            Assert.AreEqual(0, handler.Query.Count);
            using var doc = JsonDocument.Parse(handler.Body);
            Assert.AreEqual("tax_2", doc.RootElement.GetProperty("items")[0].GetProperty("uid").GetString());
            Assert.AreEqual(1, doc.RootElement.GetProperty("items").GetArrayLength());
        }

        [TestMethod]
        public void Unpublish_Methods_Accept_No_Api_Version_Or_Scheduled_At_Parameter()
        {
            foreach (var name in new[] { "Unpublish", "UnpublishAsync" })
            {
                MethodInfo method = typeof(Taxonomy).GetMethod(name);
                Assert.IsNotNull(method, name);
                CollectionAssert.AreEqual(new[] { "model", "collection" }, method.GetParameters().Select(p => p.Name).ToArray());
            }
        }


        [TestMethod]
        public void Unpublish_Surfaces_Not_Localized_Untouched()
        {
            const string body = "{\"error_message\":\"Taxonomy is not localized in the requested locale.\",\"error_code\":\"NOT_LOCALIZED\"}";
            var stack = NewStack((HttpStatusCode)422, body, out _);

            ContentstackResponse response = stack.Taxonomy().Unpublish(PublishModel());

            Assert.IsFalse(response.IsSuccessStatusCode);
            Assert.AreEqual((HttpStatusCode)422, response.StatusCode);
            Assert.AreEqual(body, response.OpenResponse());
        }

        [TestMethod]
        public async Task Unpublish_Surfaces_Not_Localized_Untouched_Async()
        {
            const string body = "{\"error_message\":\"Taxonomy is not localized in the requested locale.\",\"error_code\":\"NOT_LOCALIZED\"}";
            var stack = NewStack((HttpStatusCode)422, body, out _);

            ContentstackResponse response = await stack.Taxonomy().UnpublishAsync(PublishModel());

            Assert.IsFalse(response.IsSuccessStatusCode);
            Assert.AreEqual((HttpStatusCode)422, response.StatusCode);
            Assert.AreEqual(body, response.OpenResponse());
        }

        // A null element in Items must not become a NullReferenceException; it is sent as {"uid":null} and the API rejects it.
        [TestMethod]
        public void Unpublish_With_Null_Item_Sends_Null_Uid_And_Does_Not_Throw()
        {
            var stack = NewStack(HttpStatusCode.OK, UnpublishAck, out var handler);
            var model = PublishModel();
            model.Items = new List<TaxonomyPublishItem> { null };

            stack.Taxonomy().Unpublish(model);

            Assert.AreEqual(1, handler.RequestCount);
            using var doc = JsonDocument.Parse(handler.Body);
            var item = doc.RootElement.GetProperty("items")[0];
            Assert.AreEqual(JsonValueKind.Null, item.GetProperty("uid").ValueKind);
        }

        // A whitespace-only model Branch is ignored, so the stack branch header stays.
        [TestMethod]
        public void Unpublish_Keeps_Stack_Branch_Header_When_Model_Branch_Is_Whitespace()
        {
            var stack = NewStack(HttpStatusCode.OK, UnpublishAck, out var handler, "stack_branch");
            var model = PublishModel();
            model.Branch = "   ";

            stack.Taxonomy().Unpublish(model);

            Assert.AreEqual("stack_branch", handler.Headers["branch"]);
            Assert.IsFalse(handler.Body.Contains("branch"));
        }

        #endregion
    }
}
