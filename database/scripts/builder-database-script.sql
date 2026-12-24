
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
	FOREIGN KEY (role_id) REFERENCES roles (role_id),
	FOREIGN key (permission_id) REFERENCES permissions (permission_id)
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
	FOREIGN KEY (package_id) REFERENCES packages (package_id),
	FOREIGN KEY (user_id) REFERENCES users (user_id)
);