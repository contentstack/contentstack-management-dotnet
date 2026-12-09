using System.Collections.Generic;

namespace Contentstack.Management.Core.Models
{
    /// <summary>
    /// Model for publishing taxonomies to one or more environments and locales.
    /// </summary>
    public class TaxonomyPublishModel
    {
        /// <summary>
        /// Locale codes to publish to.
        /// </summary>
        public List<string> Locales { get; set; } = new List<string>();

        /// <summary>
        /// Environment names to publish to.
        /// </summary>
        public List<string> Environments { get; set; } = new List<string>();

        /// <summary>
        /// Taxonomies to publish, each identified by its uid.
        /// </summary>
        public List<TaxonomyPublishItem> Items { get; set; } = new List<TaxonomyPublishItem>();

        /// <summary>
        /// Optional branch to publish from. Sent as the branch header, never in the body.
        /// </summary>
        public string? Branch { get; set; }
    }

    /// <summary>
    /// A taxonomy to publish.
    /// </summary>
    public class TaxonomyPublishItem
    {
        /// <summary>
        /// Uid of the taxonomy to publish.
        /// </summary>
        public string? Uid { get; set; }
    }
}
