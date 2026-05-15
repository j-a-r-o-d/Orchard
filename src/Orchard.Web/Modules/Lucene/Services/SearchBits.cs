using System;
using Lucene.Net.Search;
using Lucene.Net.Util;
using Orchard.Indexing;

namespace Lucene.Services {
    public class SearchBits : ISearchBits {
        internal readonly FixedBitSet _fixedBitSet;

        public SearchBits(FixedBitSet fixedBitSet) {
            _fixedBitSet = fixedBitSet;
        }

        public ISearchBits And(ISearchBits other) {
            return Apply(other, (x, y) => x.And(y));
        }

        public ISearchBits Or(ISearchBits other) {
            return Apply(other, (x, y) => x.Or(y));
        }

        public ISearchBits Xor(ISearchBits other) {
            return Apply(other, (x, y) => x.Xor(y));
        }

        public long Count() {
            return _fixedBitSet.Cardinality();
        }

        private ISearchBits Apply(ISearchBits other, Action<FixedBitSet, FixedBitSet> operation) {
            var bitset = (FixedBitSet)_fixedBitSet.Clone();
            var otherBitSet = other as SearchBits;

            if (otherBitSet == null) {
                throw new InvalidOperationException("The other bitset must be of type FixedBitSet");
            }

            operation(bitset, otherBitSet._fixedBitSet);

            return new SearchBits(bitset);
        }
    }

    /// <summary>
    /// A Collector that records matching document IDs into a FixedBitSet.
    /// </summary>
    public class BitSetCollector : ICollector {
        private readonly FixedBitSet _bitSet;
        private int _docBase;

        public BitSetCollector(FixedBitSet bitSet) {
            _bitSet = bitSet;
        }

        public bool AcceptsDocsOutOfOrder => true;

        public void SetScorer(Scorer scorer) { }

        public void Collect(int doc) {
            _bitSet.Set(_docBase + doc);
        }

        public void SetNextReader(AtomicReaderContext context) {
            _docBase = context.DocBase;
        }
    }
}
