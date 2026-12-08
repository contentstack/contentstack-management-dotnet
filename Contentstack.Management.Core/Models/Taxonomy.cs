using System;
using System.Linq;
using System.Threading.Tasks;
using Contentstack.Management.Core.Queryable;
using Contentstack.Management.Core.Services.Models;
using Contentstack.Management.Core.Utils;

namespace Contentstack.Management.Core.Models
{
    /// <summary>
    /// Taxonomy allows you to organize and categorize content using a hierarchical structure of terms.
    /// </summary>
    public class Taxonomy : BaseModel<TaxonomyModel>
    {
        private const string CollectionPath = "/taxonomies";

        internal Taxonomy(Stack stack, string? uid = null)
            : base(stack, "taxonomy", uid)
        {
            resourcePath = uid == null ? CollectionPath : $"{CollectionPath}/{uid}";
        }

        /// <summary>
        /// Query taxonomies. Fetches all taxonomies with optional filters.
        /// </summary>
        /// <example>
        /// <code>
        /// ContentstackResponse response = stack.Taxonomy().Query().Find();
        /// </code>
        /// </example>
        public Query Query()
        {
            ThrowIfUidNotEmpty();
            return new Query(stack, resourcePath);
        }

        /// <summary>
        /// Create a taxonomy.
        /// </summary>
        public override ContentstackResponse Create(TaxonomyModel model, ParameterCollection? collection = null)
        {
            return base.Create(model, collection);
        }

        /// <summary>
        /// Create a taxonomy asynchronously.
        /// </summary>
        public override Task<ContentstackResponse> CreateAsync(TaxonomyModel model, ParameterCollection? collection = null)
        {
            return base.CreateAsync(model, collection);
        }

        /// <summary>
        /// Update an existing taxonomy.
        /// </summary>
        public override ContentstackResponse Update(TaxonomyModel model, ParameterCollection? collection = null)
        {
            return base.Update(model, collection);
        }

        /// <summary>
        /// Update an existing taxonomy asynchronously.
        /// </summary>
        public override Task<ContentstackResponse> UpdateAsync(TaxonomyModel model, ParameterCollection? collection = null)
        {
            return base.UpdateAsync(model, collection);
        }

        /// <summary>
        /// Fetch a single taxonomy.
        /// </summary>
        public override ContentstackResponse Fetch(ParameterCollection? collection = null)
        {
            return base.Fetch(collection);
        }

        /// <summary>
        /// Fetch a single taxonomy asynchronously.
        /// </summary>
        public override Task<ContentstackResponse> FetchAsync(ParameterCollection? collection = null)
        {
            return base.FetchAsync(collection);
        }

        /// <summary>
        /// Delete a taxonomy.
        /// </summary>
        public override ContentstackResponse Delete(ParameterCollection? collection = null)
        {
            return base.Delete(collection);
        }

        /// <summary>
        /// Delete a taxonomy asynchronously.
        /// </summary>
        public override Task<ContentstackResponse> DeleteAsync(ParameterCollection? collection = null)
        {
            return base.DeleteAsync(collection);
        }

        /// <summary>
        /// Export taxonomy. GET {resourcePath}/export with optional query parameters.
        /// </summary>
        public ContentstackResponse Export(ParameterCollection? collection = null)
        {
            stack.ThrowIfNotLoggedIn();
            ThrowIfUidEmpty();
            var service = new FetchDeleteService(stack, resourcePath + "/export", "GET", collection);
            return stack.client.InvokeSync(service);
        }

        /// <summary>
        /// Export taxonomy asynchronously.
        /// </summary>
        public Task<ContentstackResponse> ExportAsync(ParameterCollection? collection = null)
        {
            stack.ThrowIfNotLoggedIn();
            ThrowIfUidEmpty();
            var service = new FetchDeleteService(stack, resourcePath + "/export", "GET", collection);
            return stack.client.InvokeAsync<FetchDeleteService, ContentstackResponse>(service);
        }

        /// <summary>
        /// Get taxonomy locales. GET {resourcePath}/locales.
        /// </summary>
        public ContentstackResponse Locales(ParameterCollection? collection = null)
        {
            stack.ThrowIfNotLoggedIn();
            ThrowIfUidEmpty();
            var service = new FetchDeleteService(stack, resourcePath + "/locales", "GET", collection);
            return stack.client.InvokeSync(service);
        }

        /// <summary>
        /// Get taxonomy locales asynchronously.
        /// </summary>
        public Task<ContentstackResponse> LocalesAsync(ParameterCollection? collection = null)
        {
            stack.ThrowIfNotLoggedIn();
            ThrowIfUidEmpty();
            var service = new FetchDeleteService(stack, resourcePath + "/locales", "GET", collection);
            return stack.client.InvokeAsync<FetchDeleteService, ContentstackResponse>(service);
        }

        /// <summary>
        /// Localize taxonomy. POST to resourcePath with body { taxonomy: model } and query params (e.g. locale).
        /// </summary>
        public ContentstackResponse Localize(TaxonomyModel model, ParameterCollection? collection = null)
        {
            stack.ThrowIfNotLoggedIn();
            ThrowIfUidEmpty();
            var service = new CreateUpdateService<TaxonomyModel>(stack, resourcePath, model, "taxonomy", "POST", collection);
            return stack.client.InvokeSync(service);
        }

        /// <summary>
        /// Localize taxonomy asynchronously.
        /// </summary>
        public Task<ContentstackResponse> LocalizeAsync(TaxonomyModel model, ParameterCollection? collection = null)
        {
            stack.ThrowIfNotLoggedIn();
            ThrowIfUidEmpty();
            var service = new CreateUpdateService<TaxonomyModel>(stack, resourcePath, model, "taxonomy", "POST", collection);
            return stack.client.InvokeAsync<CreateUpdateService<TaxonomyModel>, ContentstackResponse>(service);
        }

        /// <summary>
        /// Publish taxonomies to the given environments and locales. POST /taxonomies/publish with a flat body
        /// { locales, environments, items: [{ uid }] }. Branch, when set on the model, is sent as the branch header.
        /// A 2xx response means the publish request was ACCEPTED for processing, not that publishing has completed.
        /// Monitor the publish queue and the publish-failure webhooks to learn the outcome.
        /// Must be called on the collection-level instance (stack.Taxonomy()); throws InvalidOperationException on a uid-bound instance.
        /// </summary>
        /// <example>
        /// <code>
        /// var model = new TaxonomyPublishModel
        /// {
        ///     Locales = new List&lt;string&gt; { "en-us" },
        ///     Environments = new List&lt;string&gt; { "production" },
        ///     Items = new List&lt;TaxonomyPublishItem&gt; { new TaxonomyPublishItem { Uid = "taxonomy_uid" } }
        /// };
        /// ContentstackResponse response = stack.Taxonomy().Publish(model);
        /// </code>
        /// </example>
        /// <param name="model">Locales, environments and taxonomy items to publish; an optional Branch is sent as the branch header.</param>
        /// <param name="collection">Optional additional query parameters.</param>
        public ContentstackResponse Publish(TaxonomyPublishModel model, ParameterCollection? collection = null)
        {
            stack.ThrowIfNotLoggedIn();
            ThrowIfNotCollectionLevel();
            ThrowIfBranchInvalid(model);
            var service = new TaxonomyPublishUnpublishService(stack, model, $"{resourcePath}/publish", collection);
            return stack.client.InvokeSync(service);
        }

        /// <summary>
        /// Publish taxonomies asynchronously. A 2xx response means the publish request was ACCEPTED, not that publishing has completed;
        /// monitor the publish queue and the publish-failure webhooks to learn the outcome.
        /// Must be called on the collection-level instance (stack.Taxonomy()); throws InvalidOperationException on a uid-bound instance.
        /// </summary>
        /// <param name="model">Locales, environments and taxonomy items to publish; an optional Branch is sent as the branch header.</param>
        /// <param name="collection">Optional additional query parameters.</param>
        public Task<ContentstackResponse> PublishAsync(TaxonomyPublishModel model, ParameterCollection? collection = null)
        {
            stack.ThrowIfNotLoggedIn();
            ThrowIfNotCollectionLevel();
            ThrowIfBranchInvalid(model);
            var service = new TaxonomyPublishUnpublishService(stack, model, $"{resourcePath}/publish", collection);
            return stack.client.InvokeAsync<TaxonomyPublishUnpublishService, ContentstackResponse>(service);
        }

        /// <summary>
        /// Unpublish taxonomies from the given environments and locales. POST /taxonomies/unpublish with the same flat body as Publish
        /// { locales, environments, items: [{ uid }] }. Branch, when set on the model, is sent as the branch header.
        /// Unpublish removes the taxonomy and its terms from the chosen environments and locales. Entries that reference its terms
        /// stay published, but the terms stop resolving in delivery responses.
        /// A 2xx response means the unpublish request was ACCEPTED for processing, not that unpublishing has completed.
        /// Monitor the publish queue and the publish-failure webhooks to learn the outcome.
        /// Must be called on the collection-level instance (stack.Taxonomy()); throws InvalidOperationException on a uid-bound instance.
        /// </summary>
        /// <example>
        /// <code>
        /// var model = new TaxonomyPublishModel
        /// {
        ///     Locales = new List&lt;string&gt; { "en-us" },
        ///     Environments = new List&lt;string&gt; { "production" },
        ///     Items = new List&lt;TaxonomyPublishItem&gt; { new TaxonomyPublishItem { Uid = "taxonomy_uid" } }
        /// };
        /// ContentstackResponse response = stack.Taxonomy().Unpublish(model);
        /// </code>
        /// </example>
        /// <param name="model">Locales, environments and taxonomy items to unpublish; an optional Branch is sent as the branch header.</param>
        /// <param name="collection">Optional additional query parameters.</param>
        public ContentstackResponse Unpublish(TaxonomyPublishModel model, ParameterCollection? collection = null)
        {
            stack.ThrowIfNotLoggedIn();
            ThrowIfNotCollectionLevel();
            ThrowIfBranchInvalid(model);
            var service = new TaxonomyPublishUnpublishService(stack, model, $"{resourcePath}/unpublish", collection);
            return stack.client.InvokeSync(service);
        }

        /// <summary>
        /// Unpublish taxonomies asynchronously. A 2xx response means the unpublish request was ACCEPTED, not that unpublishing has completed;
        /// monitor the publish queue and the publish-failure webhooks to learn the outcome. See <see cref="Unpublish"/> for what unpublish removes.
        /// Must be called on the collection-level instance (stack.Taxonomy()); throws InvalidOperationException on a uid-bound instance.
        /// </summary>
        /// <param name="model">Locales, environments and taxonomy items to unpublish; an optional Branch is sent as the branch header.</param>
        /// <param name="collection">Optional additional query parameters.</param>
        public Task<ContentstackResponse> UnpublishAsync(TaxonomyPublishModel model, ParameterCollection? collection = null)
        {
            stack.ThrowIfNotLoggedIn();
            ThrowIfNotCollectionLevel();
            ThrowIfBranchInvalid(model);
            var service = new TaxonomyPublishUnpublishService(stack, model, $"{resourcePath}/unpublish", collection);
            return stack.client.InvokeAsync<TaxonomyPublishUnpublishService, ContentstackResponse>(service);
        }

        /// <summary>
        /// Unlocalize taxonomy. DELETE {resourcePath} with the given locale as the locale query parameter.
        /// The API answers 204 No Content with an empty body, which is not parsed.
        /// </summary>
        /// <example>
        /// <code>
        /// ContentstackResponse response = stack.Taxonomy("taxonomy_uid").Unlocalize("hi-in");
        /// </code>
        /// </example>
        /// <param name="locale">Code of the locale to unlocalize the taxonomy from. Required: letters, digits, '-' or '_' only. Wins over a locale already in the collection.</param>
        /// <param name="collection">Optional additional query parameters.</param>
        public ContentstackResponse Unlocalize(string locale, ParameterCollection? collection = null)
        {
            // base.Delete repeats these two checks; they are explicit so the locale is checked after login and uid.
            stack.ThrowIfNotLoggedIn();
            ThrowIfUidEmpty();
            ThrowIfLocaleInvalid(locale);
            return base.Delete(WithLocale(locale, collection));
        }

        /// <summary>
        /// Unlocalize taxonomy asynchronously. DELETE {resourcePath} with the given locale as the locale query parameter.
        /// The API answers 204 No Content with an empty body, which is not parsed.
        /// </summary>
        /// <param name="locale">Code of the locale to unlocalize the taxonomy from. Required: letters, digits, '-' or '_' only. Wins over a locale already in the collection.</param>
        /// <param name="collection">Optional additional query parameters.</param>
        public Task<ContentstackResponse> UnlocalizeAsync(string locale, ParameterCollection? collection = null)
        {
            // base.DeleteAsync repeats these two checks; they are explicit so the locale is checked after login and uid.
            stack.ThrowIfNotLoggedIn();
            ThrowIfUidEmpty();
            ThrowIfLocaleInvalid(locale);
            return base.DeleteAsync(WithLocale(locale, collection));
        }

        private static ParameterCollection WithLocale(string locale, ParameterCollection? collection)
        {
            var result = new ParameterCollection();
            if (collection != null)
            {
                foreach (var pair in collection)
                {
                    result[pair.Key] = pair.Value;
                }
            }
            result["locale"] = new StringParameterValue(locale);
            return result;
        }

        // The locale goes on the query string unencoded, so anything but a plain code could change the request.
        private static void ThrowIfLocaleInvalid(string locale)
        {
            if (string.IsNullOrEmpty(locale) || !locale.All(c => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-' || c == '_'))
            {
                throw new ArgumentException(CSConstants.LocaleRequired, "locale");
            }
        }

        // The branch value becomes a request header; a control character (CR, LF, TAB, ...) would inject another header line.
        private static void ThrowIfBranchInvalid(TaxonomyPublishModel model)
        {
            if (model?.Branch != null && model.Branch.Any(char.IsControl))
            {
                throw new ArgumentException(CSConstants.BranchInvalid, "Branch");
            }
        }

        // Stricter than BaseModel.ThrowIfUidNotEmpty on purpose: it also rejects Taxonomy(""), because
        // with the base guard Taxonomy("").Publish would POST to /taxonomies//publish.
        private void ThrowIfNotCollectionLevel()
        {
            if (resourcePath != CollectionPath)
            {
                throw new InvalidOperationException(CSConstants.OperationNotAllowedOnModel);
            }
        }

        /// <summary>
        /// Import taxonomy. POST /taxonomies/import with multipart form (taxonomy file).
        /// </summary>
        public ContentstackResponse Import(TaxonomyImportModel model, ParameterCollection? collection = null)
        {
            stack.ThrowIfNotLoggedIn();
            ThrowIfUidNotEmpty();
            var path = resourcePath + "/import";
            var service = new UploadService(stack, path, model, "POST", collection);
            return stack.client.InvokeSync(service);
        }

        /// <summary>
        /// Import taxonomy asynchronously.
        /// </summary>
        public Task<ContentstackResponse> ImportAsync(TaxonomyImportModel model, ParameterCollection? collection = null)
        {
            stack.ThrowIfNotLoggedIn();
            ThrowIfUidNotEmpty();
            var path = resourcePath + "/import";
            var service = new UploadService(stack, path, model, "POST", collection);
            return stack.client.InvokeAsync<UploadService, ContentstackResponse>(service);
        }

        /// <summary>
        /// Get Terms instance for this taxonomy. When termUid is provided, returns a single-term context; otherwise collection for query/create.
        /// </summary>
        /// <param name="termUid">Optional term UID. If null, returns Terms for querying all terms or creating.</param>
        /// <example>
        /// <code>
        /// stack.Taxonomy("taxonomy_uid").Terms().Query().Find();
        /// stack.Taxonomy("taxonomy_uid").Terms("term_uid").Fetch();
        /// </code>
        /// </example>
        public Term Terms(string? termUid = null)
        {
            ThrowIfUidEmpty();
            return new Term(stack, Uid, termUid);
        }
    }
}
