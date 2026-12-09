using TacMesh.Core.database;

namespace TacMesh.Core.assets.node.packet
{
    /// <summary>
    /// Sender Counter class to provide the most up to date count
    /// to indicate the number of the packet which is sent
    /// </summary>
    public class SenderCounter
    {
        private long _COUNTER; // the counter state
        private readonly NodeDatabase _db; // the node database to save the counter state
        private readonly string _nodeId; // the source node's identifier

        private readonly object _counterLock = new();

        // constructor
        public SenderCounter(NodeDatabase nodeDatabase, string nodeId)
        {
            _COUNTER = -1; // init
            _db = nodeDatabase;
            _nodeId = nodeId;
        }

        /// <summary>
        /// Method to get the current counter and increment it safely.
        /// </summary>
        /// <returns>The current Sender Counter</returns>
        public long GetCurrent()
        {
            lock (_counterLock)
            {
                // the counter starts at -1, meaning the value returned
                // is allways the current and correct value of the counter
                // while being incremented
                //
                // for example: first value is 0, the counter start at -1, before being returned
                // it gets incremented to 0 and then returned.
                //
                _COUNTER++;

                // update database and return counter
                //
                _db.AddOrUpdateSecurityState(new SecurityStateUpsertRecord(_nodeId, Sender_counter: _COUNTER));
                return _COUNTER;
            }
        }

        /// <summary>
        /// Loader function used to load the counter state from the 
        /// node's database memory
        /// </summary>
        /// <param name="counter">The provided counter</param>
        public void LoadCounter(long counter)
        {
            lock (_counterLock)
            {
                _COUNTER = counter;
            }
        }
    }
}
