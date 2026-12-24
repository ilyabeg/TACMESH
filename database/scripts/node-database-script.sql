
/* --- node database creating script --- */

/* NOTES: 

BLOB type = Byte Array. 
msg id must be exactly 16 bytes.
INTEGER type = 8 bytes.
REAL type = Double.
saving timestamp using Unix epoch time in ms.
node id max 16 chars

*/

-- pending messages table 
--
CREATE TABLE IF NOT EXISTS pending_messages (
	message_id BLOB PRIMARY KEY CHECK (length(message_id) = 16),
	priority INTEGER NOT NULL CHECK (priority BETWEEN 1 AND 10),
	ttl INTEGER NOT NULL CHECK (ttl >= 0),
	created_ms INTEGER NOT NULL CHECK (created_ms >= 0),
	copies_transferred INTEGER NOT NULL CHECK (copies_transferred >= 0) DEFAULT 0,
	raw_packet BLOB NOT NULL
);

-- locally forwarded messages table
--
CREATE TABLE IF NOT EXISTS forwarded_messages (
	message_id BLOB PRIMARY KEY CHECK (length(message_id) = 16),
	timestamp_ms INTEGER NOT NULL CHECK (timestamp_ms >= 0),
	hop_count INTEGER NOT NULL CHECK (hop_count BETWEEN 0 AND 255)	
);

-- remote node locations table
--
CREATE TABLE IF NOT EXISTS locations (
	source_id TEXT PRIMARY KEY CHECK (length(source_id) <= 16),
	location_x REAL NOT NULL,
	location_y REAL NOT NULL,
	digital_signature BLOB NOT NULL
);

-- wounded events table
--
CREATE TABLE IF NOT EXISTS wounded_events (
	event_id INTEGER PRIMARY KEY,
	location_x REAL NOT NULL,
	location_y REAL NOT NULL,
	urgency_level INTEGER NOT NULL CHECK (urgency_level BETWEEN 1 AND 10),
	timestamp_ms INTEGER NOT NULL CHECK (timestamp_ms >= 0),
	chosen_route BLOB
);

-- security state table
--
CREATE TABLE IF NOT EXISTS security_state (
	node_id TEXT PRIMARY KEY CHECK (length(node_id) <= 16),
	key_state BLOB,
	sender_counter INTEGER NOT NULL CHECK (sender_counter >= 0) DEFAULT 0
);
