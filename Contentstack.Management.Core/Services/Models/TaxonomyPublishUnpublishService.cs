using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Contentstack.Management.Core.Models;
using Contentstack.Management.Core.Queryable;
using Contentstack.Management.Core.Utils;

namespace Contentstack.Management.Core.Services.Models
{
    internal class TaxonomyPublishUnpublishService : ContentstackService
    {
        internal TaxonomyPublishModel model;

        internal TaxonomyPublishUnpublishService(Core.Models.Stack stack, TaxonomyPublishModel model, string resourcePath, ParameterCollection? collection = null, JsonSerializerOptions? stjOptions = null)
            : base(stjOptions ?? stack?.client?.SerializerOptions ?? new JsonSerializerOptions(), stack: stack, collection: collection)
        {
            if (stack!.APIKey == null)
            {
                throw new ArgumentNullException("stack", CSConstants.MissingAPIKey);
            }

            if (model == null)
            {
                throw new ArgumentNullException("model", CSConstants.PublishDetailsRequired);
            }

            if (resourcePath == null)
            {
                throw new ArgumentNullException("resourcePath", CSConstants.ResourcePathRequired);
            }

            this.ResourcePath = resourcePath;
            this.HttpMethod = "POST";
            this.model = model;

            if (!string.IsNullOrWhiteSpace(model.Branch))
            {
                this.Headers["branch"] = model.Branch!;
            }

            if (collection != null && collection.Count > 0)
            {
                this.UseQueryString = true;
            }
        }

        public override void ContentBody()
        {
            using var stream = new MemoryStream();
            using var writer = new Utf8JsonWriter(stream);

            writer.WriteStartObject();

            writer.WritePropertyName("locales");
            writer.WriteStartArray();
            foreach (string locale in model.Locales ?? new List<string>())
                writer.WriteStringValue(locale);
            writer.WriteEndArray();

            writer.WritePropertyName("environments");
            writer.WriteStartArray();
            foreach (string environment in model.Environments ?? new List<string>())
                writer.WriteStringValue(environment);
            writer.WriteEndArray();

            writer.WritePropertyName("items");
            writer.WriteStartArray();
            foreach (var item in model.Items ?? new List<TaxonomyPublishItem>())
            {
                writer.WriteStartObject();
                writer.WriteString("uid", item?.Uid);
                writer.WriteEndObject();
            }
            writer.WriteEndArray();

            writer.WriteEndObject();
            writer.Flush();

            ByteContent = stream.ToArray();
        }
    }
}
