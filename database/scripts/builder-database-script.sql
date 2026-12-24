
/* --- builder database script --- */

-- roles table
--
create table if not exists roles (
	role_id integer PRIMARY KEY,
	role_name text not null UNIQUE
);

-- permissions table 
-- 
create table if not exists permissions (
	permission_id INTEGER primary key,
	description text not null UNIQUE
);

-- roles X permissions
--
create table if not exists roles_permissions (
	role_id integer not null,
	permission_id integer not null,
	PRIMARY KEY (role_id, permission_id),
	FOREIGN KEY (role_id) REFERENCES roles (role_id) on DELETE CASCADE,
	FOREIGN key (permission_id) REFERENCES permissions (permission_id) on DELETE CASCADE
);

-- users table
--
create table if not exists users (
	user_id integer PRIMARY KEY,
	user_name text not null UNIQUE check (length(user_name) <= 16),
	role_id integer not null, -- FK -> roles
	ecdh_key blob not null,
	ecdsa_key blob not null,
	
	FOREIGN KEY (role_id) REFERENCES roles (role_id)
);

-- mission packages table
--
create table if not exists packages (
	package_id integer primary key,
	version real not null,
	dem_file text not null,
	signature blob not null
);

-- packages X users
--
create table if not exists packages_users (
	package_id integer not null,
	user_id integer not null,
	PRIMARY KEY (package_id, user_id),
	FOREIGN KEY (package_id) REFERENCES packages (package_id) on DELETE CASCADE,
	FOREIGN KEY (user_id) REFERENCES users (user_id) on DELETE CASCADE
);


/* --- static roles and permissions --- */

-- NOTE: insert or ignore -> ignores already existing rows.

insert or ignore into roles (role_id, role_name) values
	(0, 'Soldier'),
	(1, 'Medic'),
	(2, 'Commander');
	
insert or ignore into permissions (permission_id, description) values
	(0, 'Send and receive messages'),
	(1, 'Report casualty and determine urgency level'),
	(2, 'Review evacuation route alternatives and approve');
	
-- update roles_X_permissions too:

insert or ignore into roles_permissions (role_id, permission_id) values
	(0, 0),                 -- soldier -> send messages
	(1, 0), (1, 1),         -- medic -> +report casualty
	(2, 0), (2, 1), (2, 2); -- commander -> +review routes and approve







