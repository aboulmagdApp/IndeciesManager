using IndeciesManager.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using Lucene.Net.Analysis;
using Lucene.Net.Analysis.Standard;
using Lucene.Net.Documents;
using Lucene.Net.Index;
using Lucene.Net.Store;
using Lucene.Net.Util;
using IndeciesManager.Models;


namespace IndeciesManager.Services
{
    public sealed class LuceneIndexService : ILuceneIndexService<Person>, IDisposable
    {
        private static readonly LuceneVersion AppLuceneVersion = LuceneVersion.LUCENE_48;

        private readonly string _indexPath;
        private readonly Analyzer _analyzer;
        private readonly FSDirectory _directory;

        public LuceneIndexService(string indexPath, Analyzer? analyzer = null)
        {
            _indexPath = indexPath;
            System.IO.Directory.CreateDirectory(_indexPath);

            _analyzer = analyzer ?? new StandardAnalyzer(AppLuceneVersion);
            _directory = FSDirectory.Open(_indexPath);
        }

        // ------------- public API -------------

        // Recreate the entire index from scratch
        public void RebuildIndex(IEnumerable<Person> items)
        {
            var config = new IndexWriterConfig(AppLuceneVersion, _analyzer)
            {
                OpenMode = OpenMode.CREATE // wipe & build
            };

            using var writer = new IndexWriter(_directory, config);

            foreach (var p in items)
                writer.AddDocument(ToDocument(p));

            writer.Commit();
            // optional: compact segments
            // writer.ForceMerge(1);
        }

        // Add or update a single document by unique Id
        public void Upsert(Person item, string id)
        {
            var config = new IndexWriterConfig(AppLuceneVersion, _analyzer)
            {
                OpenMode = OpenMode.CREATE_OR_APPEND
            };
            using var writer = new IndexWriter(_directory, config);

            var doc = ToDocument(item);
            writer.UpdateDocument(new Term("Id", id), doc); // delete+add atomically
            writer.Commit();
        }

        public void DeleteById(string id)
        {
            var config = new IndexWriterConfig(AppLuceneVersion, _analyzer)
            {
                OpenMode = OpenMode.CREATE_OR_APPEND
            };
            using var writer = new IndexWriter(_directory, config);
            writer.DeleteDocuments(new Term("Id", id));
            writer.Commit();
        }

        public void Dispose()
        {
            _directory?.Dispose();
            _analyzer?.Dispose();
        }

        // ------------- mapping -------------

        private static Document ToDocument(Person p)
        {
            var doc = new Document
        {
            // Keyword (exact match) — stored so we can read it back
            new StringField("Id",   p.Id,   Field.Store.YES),

            // Full-text searchable fields
            new TextField("Name",   p.Name  ?? string.Empty, Field.Store.YES),
            new TextField("Email",  p.Email ?? string.Empty, Field.Store.YES),
            new TextField("City",   p.City  ?? string.Empty, Field.Store.YES),

            // Numeric field
            new Int32Field("Age", p.Age, Field.Store.YES)
        };
            return doc;
        }
    }
}
