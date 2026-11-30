using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.MarkdownTableGenerator
{
    /// <summary>
    /// Query options for the Markdown Table Generator API
    /// </summary>
    public class MarkdownTableGeneratorQueryOptions
    {
        /// <summary>
        /// Array of column header names. Required when rows are arrays; with object rows it picks and orders the columns, and when omitted the headers come from the objects' keys
        /// </summary>
        [JsonProperty("headers")]
        public List<string>? Headers { get; set; }

        /// <summary>
        /// Array of row arrays, or an array of objects such as an API or database result (headers derived from the keys when omitted)
        /// </summary>
        [JsonProperty("rows")]
        public object Rows { get; set; }

        /// <summary>
        /// Column alignment: left, center, right, or array of alignments per column
        /// </summary>
        [JsonProperty("alignment")]
        public string Alignment { get; set; }
    }
}
